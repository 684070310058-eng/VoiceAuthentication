/*
 * ============================================================
 *  Voice Authentication System
 *  ─────────────────────────────────────────────────────────
 *  Stack   : C# / Windows Forms (.NET 6+)
 *  Libs    : NAudio  (recording)
 *            NWaves  (MFCC feature extraction)
 *            System.Speech (TTS output)
 *  Method  : MFCC  →  Euclidean Distance  (DTW-length safe)
 * ============================================================
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Speech.Synthesis;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using NWaves.FeatureExtractors;
using NWaves.FeatureExtractors.Options;
using NWaves.Signals;

namespace VoiceAuthentication
{
    public partial class Form1 : Form
    {
        // ── Constants ────────────────────────────────────────────────
        private const int SAMPLE_RATE = 16000;   // Hz
        private const int RECORD_SECONDS = 5;       // recording duration
        private const int MFCC_COEFFS = 13;      // number of MFCC coefficients
        private const double MATCH_THRESHOLD = 500.0;   // lower = stricter
        private const string TEMP_WAV = "temp_verify.wav";

        // ── Fields ───────────────────────────────────────────────────
        private readonly string _dbPath = "VoiceDB";
        private readonly SpeechSynthesizer _tts = new SpeechSynthesizer();

        private WaveInEvent? _waveIn;
        private WaveFileWriter? _waveWriter;

        private bool _isRecording = false;
        private int _timerTick = 0;
        private int _timerMax = RECORD_SECONDS * 10; // 100 ms ticks

        // ── Constructor ──────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
            Directory.CreateDirectory(_dbPath);
            _tts.SelectVoiceByHints(VoiceGender.Female);
            SetStatus("พร้อมใช้งาน – ลงทะเบียนหรือพิสูจน์ตัวตนได้เลย");
        }

        // ─────────────────────────────────────────────────────────────
        //  RECORDING
        // ─────────────────────────────────────────────────────────────

        /// <summary>Start recording microphone input to <paramref name="filePath"/>.</summary>
        private void StartRecording(string filePath)
        {
            _waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat(SAMPLE_RATE, 1)
            };

            _waveWriter = new WaveFileWriter(filePath, _waveIn.WaveFormat);

            _waveIn.DataAvailable += (_, a) =>
                _waveWriter?.Write(a.Buffer, 0, a.BytesRecorded);

            _waveIn.RecordingStopped += (_, _) =>
            {
                _waveWriter?.Dispose();
                _waveWriter = null;
                _waveIn?.Dispose();
                _waveIn = null;
                _isRecording = false;
            };

            _waveIn.StartRecording();
            _isRecording = true;
        }

        /// <summary>Signal WaveInEvent to stop (async-safe).</summary>
        private void StopRecording()
        {
            _waveIn?.StopRecording();
        }

        // ─────────────────────────────────────────────────────────────
        //  MFCC FEATURE EXTRACTION
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        ///  Read a WAV file and return the flattened, mean-normalised MFCC vector.
        ///  Uses NWaves MfccExtractor with standard options.
        /// </summary>
        private double[] ExtractMfcc(string wavPath)
        {
            using var reader = new AudioFileReader(wavPath);

            // Read all PCM samples (32-bit float from NAudio)
            int totalSamples = (int)(reader.Length / sizeof(float));
            var floatBuf = new float[totalSamples];
            reader.Read(floatBuf, 0, totalSamples);

            // Wrap in NWaves DiscreteSignal
            var signal = new DiscreteSignal(SAMPLE_RATE, floatBuf);

            // Configure MFCC extractor
            var options = new MfccOptions
            {
                SamplingRate = SAMPLE_RATE,
                FeatureCount = MFCC_COEFFS,
                FrameDuration = 0.025,   // 25 ms frame
                HopDuration = 0.010,   // 10 ms hop
                FilterBankSize = 26,
                FftSize = 512
            };

            var extractor = new MfccExtractor(options);
            var frames = extractor.ComputeFrom(signal); // List<float[]>

            if (frames == null || frames.Count == 0)
                throw new InvalidOperationException("MFCC extraction returned empty frames.");

            // Flatten → double array
            double[] flat = frames.SelectMany(f => f.Select(v => (double)v)).ToArray();

            // Mean normalise (cepstral mean subtraction – simple version)
            double mean = flat.Average();
            for (int i = 0; i < flat.Length; i++)
                flat[i] -= mean;

            return flat;
        }

        // ─────────────────────────────────────────────────────────────
        //  DISTANCE COMPARISON
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        ///  Euclidean distance on the shorter vector length.
        ///  Divides by length to normalise for duration differences.
        /// </summary>
        private static double EuclideanDistance(double[] a, double[] b)
        {
            int len = Math.Min(a.Length, b.Length);
            double sum = 0;
            for (int i = 0; i < len; i++)
                sum += (a[i] - b[i]) * (a[i] - b[i]);
            return Math.Sqrt(sum / len);   // normalised
        }

        // ─────────────────────────────────────────────────────────────
        //  ENROLL  (Button click)
        // ─────────────────────────────────────────────────────────────

        private async void btnEnroll_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("กรุณากรอกชื่อก่อนลงทะเบียน", "แจ้งเตือน",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sanitise filename
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            string filePath = Path.Combine(_dbPath, name + ".wav");

            SetButtons(false);
            SetResult($"กำลังบันทึกเสียงของ '{name}'...", System.Drawing.Color.Orange);
            StartProgressTimer();

            StartRecording(filePath);
            await Task.Delay(RECORD_SECONDS * 1000);
            StopRecording();

            // Wait for file to flush
            await WaitUntilFileReady(filePath);

            StopProgressTimer();
            SetButtons(true);
            SetResult($"บันทึกเสียง '{name}' เข้าระบบเรียบร้อย!", System.Drawing.Color.LightGreen);
            SetStatus($"ไฟล์บันทึกที่: {filePath}");
        }

        // ─────────────────────────────────────────────────────────────
        //  VERIFY  (Button click)
        // ─────────────────────────────────────────────────────────────

        private async void btnVerify_Click(object sender, EventArgs e)
        {
            string[] dbFiles = Directory.GetFiles(_dbPath, "*.wav");
            if (dbFiles.Length == 0)
            {
                MessageBox.Show("ฐานข้อมูลว่างเปล่า กรุณาลงทะเบียนเสียงก่อน", "แจ้งเตือน",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetButtons(false);
            SetResult("กำลังบันทึกเสียงเพื่อพิสูจน์ตัวตน...", System.Drawing.Color.Cyan);
            StartProgressTimer();

            StartRecording(TEMP_WAV);
            await Task.Delay(RECORD_SECONDS * 1000);
            StopRecording();

            await WaitUntilFileReady(TEMP_WAV);
            StopProgressTimer();

            SetResult("กำลังวิเคราะห์เสียง...", System.Drawing.Color.Yellow);

            // Run feature extraction + matching on background thread
            (string bestName, double bestScore) = await Task.Run(() =>
                MatchVoice(TEMP_WAV, dbFiles));

            SetButtons(true);

            if (bestScore < MATCH_THRESHOLD)
            {
                SetResult($"คุณคือ: {bestName}  (score: {bestScore:F1})", System.Drawing.Color.LightGreen);
                SetStatus($"ความคล้ายคลึง (Euclidean distance) = {bestScore:F2}  – ต่ำกว่า threshold {MATCH_THRESHOLD}");
                _tts.SpeakAsync($"You are {bestName}. Access granted.");
            }
            else
            {
                SetResult($"ไม่พบข้อมูลตรงกัน  (score: {bestScore:F1})", System.Drawing.Color.Tomato);
                SetStatus($"ระยะห่างต่ำสุด = {bestScore:F2}  – สูงกว่า threshold {MATCH_THRESHOLD} → ปฏิเสธ");
                _tts.SpeakAsync("Identity not recognized. Access denied.");
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  LIST DATABASE
        // ─────────────────────────────────────────────────────────────

        private void btnListDB_Click(object sender, EventArgs e)
        {
            string[] files = Directory.GetFiles(_dbPath, "*.wav");
            if (files.Length == 0)
            {
                MessageBox.Show("ฐานข้อมูลว่างเปล่า ยังไม่มีผู้ลงทะเบียน", "รายชื่อในระบบ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var names = files
                .Select(f => "  • " + Path.GetFileNameWithoutExtension(f))
                .OrderBy(n => n);

            MessageBox.Show(
                $"รายชื่อในฐานข้อมูล ({files.Length} คน):\n\n" + string.Join("\n", names),
                "VoiceDB",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ─────────────────────────────────────────────────────────────
        //  MATCHING  (runs on background thread)
        // ─────────────────────────────────────────────────────────────

        private (string bestName, double bestScore) MatchVoice(string inputWav, string[] dbFiles)
        {
            double[] inputFeats;
            try
            {
                inputFeats = ExtractMfcc(inputWav);
            }
            catch (Exception ex)
            {
                return ($"Error extracting input: {ex.Message}", double.MaxValue);
            }

            string bestName = "";
            double bestScore = double.MaxValue;

            foreach (string file in dbFiles)
            {
                try
                {
                    double[] dbFeats = ExtractMfcc(file);
                    double score = EuclideanDistance(inputFeats, dbFeats);

                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestName = Path.GetFileNameWithoutExtension(file);
                    }
                }
                catch
                {
                    // Skip corrupted DB files
                }
            }

            return (bestName, bestScore);
        }

        // ─────────────────────────────────────────────────────────────
        //  PROGRESS BAR (timer-based, 100 ms tick)
        // ─────────────────────────────────────────────────────────────

        private void StartProgressTimer()
        {
            _timerTick = 0;
            progressBar1.Value = 0;
            progressBar1.Maximum = _timerMax;
            timerProgress.Start();
        }

        private void StopProgressTimer()
        {
            timerProgress.Stop();
            progressBar1.Value = progressBar1.Maximum;
        }

        private void timerProgress_Tick(object sender, EventArgs e)
        {
            if (_timerTick < _timerMax)
            {
                _timerTick++;
                progressBar1.Value = _timerTick;

                int secondsLeft = RECORD_SECONDS - (_timerTick / 10);
                SetStatus($"กำลังบันทึก... เหลือ {secondsLeft} วินาที");
            }
            else
            {
                timerProgress.Stop();
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────────────────────

        private void SetResult(string text, System.Drawing.Color color)
        {
            if (InvokeRequired) { Invoke(new Action(() => SetResult(text, color))); return; }
            lblResult.Text = text;
            lblResult.ForeColor = color;
        }

        private void SetStatus(string text)
        {
            if (InvokeRequired) { Invoke(new Action(() => SetStatus(text))); return; }
            lblStatus.Text = text;
        }

        private void SetButtons(bool enabled)
        {
            if (InvokeRequired) { Invoke(new Action(() => SetButtons(enabled))); return; }
            btnEnroll.Enabled = enabled;
            btnVerify.Enabled = enabled;
            btnListDB.Enabled = enabled;
        }

        /// <summary>Poll until the WAV file is written and unlocked (max 3 s).</summary>
        private static async Task WaitUntilFileReady(string path, int maxMs = 3000)
        {
            int waited = 0;
            while (waited < maxMs)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        using var fs = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None);
                        if (fs.Length > 0) break;
                    }
                    catch { /* still locked */ }
                }
                await Task.Delay(100);
                waited += 100;
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  FORM CLOSING
        // ─────────────────────────────────────────────────────────────

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerProgress.Stop();
            StopRecording();
            _tts.Dispose();

            // Clean up temp file
            try { if (File.Exists(TEMP_WAV)) File.Delete(TEMP_WAV); } catch { }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}

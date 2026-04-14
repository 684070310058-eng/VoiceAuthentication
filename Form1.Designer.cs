namespace VoiceAuthentication
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelTop = new System.Windows.Forms.Panel();
            lblSubtitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            panelCenter = new System.Windows.Forms.Panel();
            groupEnroll = new System.Windows.Forms.GroupBox();
            lblNameHint = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            btnEnroll = new System.Windows.Forms.Button();
            groupVerify = new System.Windows.Forms.GroupBox();
            btnVerify = new System.Windows.Forms.Button();
            btnListDB = new System.Windows.Forms.Button();
            panelBottom = new System.Windows.Forms.Panel();
            lblResult = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            progressBar1 = new System.Windows.Forms.ProgressBar();
            timerProgress = new System.Windows.Forms.Timer(components);
            panelTop.SuspendLayout();
            panelCenter.SuspendLayout();
            groupEnroll.SuspendLayout();
            groupVerify.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.SystemColors.HotTrack;
            panelTop.Controls.Add(lblSubtitle);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(817, 107);
            panelTop.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = System.Drawing.Color.LightSteelBlue;
            lblSubtitle.Location = new System.Drawing.Point(27, 69);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(332, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "MFCC + Euclidean Distance  |  NAudio + NWaves";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(23, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(312, 41);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Voice Authentication";
            // 
            // panelCenter
            // 
            panelCenter.BackColor = System.Drawing.Color.FromArgb(240, 242, 248);
            panelCenter.Controls.Add(groupEnroll);
            panelCenter.Controls.Add(groupVerify);
            panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            panelCenter.Location = new System.Drawing.Point(0, 107);
            panelCenter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelCenter.Name = "panelCenter";
            panelCenter.Padding = new System.Windows.Forms.Padding(23, 27, 23, 27);
            panelCenter.Size = new System.Drawing.Size(817, 303);
            panelCenter.TabIndex = 0;
            // 
            // groupEnroll
            // 
            groupEnroll.Controls.Add(lblNameHint);
            groupEnroll.Controls.Add(txtName);
            groupEnroll.Controls.Add(btnEnroll);
            groupEnroll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            groupEnroll.ForeColor = System.Drawing.Color.Black;
            groupEnroll.Location = new System.Drawing.Point(38, 40);
            groupEnroll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            groupEnroll.Name = "groupEnroll";
            groupEnroll.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            groupEnroll.Size = new System.Drawing.Size(389, 213);
            groupEnroll.TabIndex = 0;
            groupEnroll.TabStop = false;
            groupEnroll.Text = "    Enroll (บันทึกเสียงเข้าระบบ)";
            // 
            // lblNameHint
            // 
            lblNameHint.AutoSize = true;
            lblNameHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblNameHint.ForeColor = System.Drawing.Color.Gray;
            lblNameHint.Location = new System.Drawing.Point(16, 43);
            lblNameHint.Name = "lblNameHint";
            lblNameHint.Size = new System.Drawing.Size(235, 20);
            lblNameHint.TabIndex = 0;
            lblNameHint.Text = "ชื่อบุคคล (ภาษาอังกฤษ เช่น Somchai)";
            // 
            // txtName
            // 
            txtName.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtName.Location = new System.Drawing.Point(16, 72);
            txtName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "กรอกชื่อ...";
            txtName.Size = new System.Drawing.Size(354, 32);
            txtName.TabIndex = 0;
            // 
            // btnEnroll
            // 
            btnEnroll.BackColor = System.Drawing.Color.FromArgb(50, 130, 200);
            btnEnroll.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEnroll.FlatAppearance.BorderSize = 0;
            btnEnroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEnroll.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            btnEnroll.ForeColor = System.Drawing.Color.White;
            btnEnroll.Location = new System.Drawing.Point(16, 133);
            btnEnroll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new System.Drawing.Size(354, 56);
            btnEnroll.TabIndex = 1;
            btnEnroll.Text = "บันทึกเสียง 5 วินาที";
            btnEnroll.UseVisualStyleBackColor = false;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // groupVerify
            // 
            groupVerify.Controls.Add(btnVerify);
            groupVerify.Controls.Add(btnListDB);
            groupVerify.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            groupVerify.ForeColor = System.Drawing.Color.FromArgb(50, 140, 80);
            groupVerify.Location = new System.Drawing.Point(457, 40);
            groupVerify.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            groupVerify.Name = "groupVerify";
            groupVerify.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            groupVerify.Size = new System.Drawing.Size(320, 213);
            groupVerify.TabIndex = 1;
            groupVerify.TabStop = false;
            groupVerify.Text = "    Verify (พิสูจน์ตัวตน)";
            // 
            // btnVerify
            // 
            btnVerify.BackColor = System.Drawing.Color.FromArgb(40, 160, 80);
            btnVerify.Cursor = System.Windows.Forms.Cursors.Hand;
            btnVerify.FlatAppearance.BorderSize = 0;
            btnVerify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnVerify.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnVerify.ForeColor = System.Drawing.Color.White;
            btnVerify.Location = new System.Drawing.Point(16, 53);
            btnVerify.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new System.Drawing.Size(286, 61);
            btnVerify.TabIndex = 2;
            btnVerify.Text = "  พิสูจน์ตัวตน (5 วินาที)";
            btnVerify.UseVisualStyleBackColor = false;
            btnVerify.Click += btnVerify_Click;
            // 
            // btnListDB
            // 
            btnListDB.BackColor = System.Drawing.Color.FromArgb(100, 100, 120);
            btnListDB.Cursor = System.Windows.Forms.Cursors.Hand;
            btnListDB.FlatAppearance.BorderSize = 0;
            btnListDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnListDB.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnListDB.ForeColor = System.Drawing.Color.White;
            btnListDB.Location = new System.Drawing.Point(16, 133);
            btnListDB.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btnListDB.Name = "btnListDB";
            btnListDB.Size = new System.Drawing.Size(286, 48);
            btnListDB.TabIndex = 3;
            btnListDB.Text = "  แสดงรายชื่อในฐานข้อมูล";
            btnListDB.UseVisualStyleBackColor = false;
            btnListDB.Click += btnListDB_Click;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            panelBottom.Controls.Add(lblResult);
            panelBottom.Controls.Add(lblStatus);
            panelBottom.Controls.Add(progressBar1);
            panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelBottom.Location = new System.Drawing.Point(0, 410);
            panelBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new System.Drawing.Size(817, 216);
            panelBottom.TabIndex = 1;
            // 
            // lblResult
            // 
            lblResult.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
            lblResult.ForeColor = System.Drawing.Color.FromArgb(100, 220, 130);
            lblResult.Location = new System.Drawing.Point(38, 28);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(686, 39);
            lblResult.TabIndex = 1;
            lblResult.Text = "พร้อมใช้งาน...";
            // 
            // lblStatus
            // 
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatus.ForeColor = System.Drawing.Color.LightSteelBlue;
            lblStatus.Location = new System.Drawing.Point(38, 80);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(663, 27);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "กดปุ่ม Enroll เพื่อลงทะเบียน หรือ Verify เพื่อพิสูจน์ตัวตน";
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = System.Drawing.Color.FromArgb(50, 200, 120);
            progressBar1.Location = new System.Drawing.Point(38, 124);
            progressBar1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new System.Drawing.Size(739, 29);
            progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 0;
            // 
            // timerProgress
            // 
            timerProgress.Tick += timerProgress_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 242, 248);
            ClientSize = new System.Drawing.Size(817, 626);
            Controls.Add(panelCenter);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Voice Authentication System";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelCenter.ResumeLayout(false);
            groupEnroll.ResumeLayout(false);
            groupEnroll.PerformLayout();
            groupVerify.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.GroupBox groupEnroll;
        private System.Windows.Forms.Label lblNameHint;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnEnroll;
        private System.Windows.Forms.GroupBox groupVerify;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.Button btnListDB;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer timerProgress;
    }
}

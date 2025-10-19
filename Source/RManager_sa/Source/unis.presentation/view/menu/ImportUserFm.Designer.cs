namespace unis.presentation.view.menu
{
    partial class ImportUserFm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportUserFm));
            this.lsvUser = new unis.controls.ListViewEx();
            this.btnSave = new unis.controls.ColorButton();
            this.btnSetFormat = new unis.controls.ColorButton();
            this.btnGetFile = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.helpSample = new unis.controls.PopupHelpCtrl();
            this.SuspendLayout();
            // 
            // lsvUser
            // 
            this.lsvUser.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvUser.CheckBoxes = true;
            this.lsvUser.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvUser.FullRowSelect = true;
            this.lsvUser.GridLines = true;
            this.lsvUser.GridLinesColor = System.Drawing.Color.Gainsboro;
            this.lsvUser.Location = new System.Drawing.Point(40, 125);
            this.lsvUser.Message = null;
            this.lsvUser.Name = "lsvUser";
            this.lsvUser.Size = new System.Drawing.Size(847, 542);
            this.lsvUser.SortList = true;
            this.lsvUser.TabIndex = 8;
            this.lsvUser.UseCompatibleStateImageBehavior = false;
            this.lsvUser.View = System.Windows.Forms.View.Details;
            // 
            // btnSave
            // 
            this.btnSave.AccessibleDescription = "";
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonText = "#저장하기";
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSave.Location = new System.Drawing.Point(893, 197);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 57;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSetFormat
            // 
            this.btnSetFormat.AccessibleDescription = "";
            this.btnSetFormat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSetFormat.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSetFormat.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSetFormat.ButtonText = "#파일 포맷 설정";
            this.btnSetFormat.ButtonTextColor = System.Drawing.Color.White;
            this.btnSetFormat.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSetFormat.Location = new System.Drawing.Point(893, 135);
            this.btnSetFormat.Name = "btnSetFormat";
            this.btnSetFormat.Size = new System.Drawing.Size(90, 25);
            this.btnSetFormat.TabIndex = 56;
            this.btnSetFormat.Click += new System.EventHandler(this.btnSetFormat_Click);
            // 
            // btnGetFile
            // 
            this.btnGetFile.AccessibleDescription = "";
            this.btnGetFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGetFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGetFile.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGetFile.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnGetFile.ButtonText = "#가져오기";
            this.btnGetFile.ButtonTextColor = System.Drawing.Color.White;
            this.btnGetFile.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnGetFile.Location = new System.Drawing.Point(893, 166);
            this.btnGetFile.Name = "btnGetFile";
            this.btnGetFile.Size = new System.Drawing.Size(90, 25);
            this.btnGetFile.TabIndex = 55;
            this.btnGetFile.Click += new System.EventHandler(this.btnGetFile_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#종료";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(893, 228);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 55;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(38, 673);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(41, 12);
            this.lblStatus.TabIndex = 58;
            this.lblStatus.Text = "Ready";
            // 
            // helpSample
            // 
            this.helpSample.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.helpSample.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("helpSample.BackgroundImage")));
            this.helpSample.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.helpSample.F1HelpText = "";
            this.helpSample.Location = new System.Drawing.Point(987, 171);
            this.helpSample.MaximumSize = new System.Drawing.Size(25, 25);
            this.helpSample.MessageText = "Create sample file";
            this.helpSample.Name = "helpSample";
            this.helpSample.Size = new System.Drawing.Size(15, 15);
            this.helpSample.TabIndex = 70;
            this.helpSample.TextFontName = "Segoe UI";
            this.helpSample.TitleText = "Click!";
            this.helpSample.Click += new System.EventHandler(this.helpSample_Click);
            // 
            // ImportUserFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "파일에 저장된 사용자를 가져옵니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(944, 65);
            this.ClientSize = new System.Drawing.Size(1024, 700);
            this.Controls.Add(this.helpSample);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lsvUser);
            this.Controls.Add(this.btnSetFormat);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnGetFile);
            this.Controls.Add(this.btnSave);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "ImportUserFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ImportUserFm";
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnGetFile, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnSetFormat, 0);
            this.Controls.SetChildIndex(this.lsvUser, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.helpSample, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvUser;
        private unis.controls.ColorButton btnSave;
        private unis.controls.ColorButton btnSetFormat;
        private unis.controls.ColorButton btnGetFile;
        private unis.controls.ColorButton btnClose;
        private System.Windows.Forms.Label lblStatus;
        private controls.PopupHelpCtrl helpSample;
    }
}
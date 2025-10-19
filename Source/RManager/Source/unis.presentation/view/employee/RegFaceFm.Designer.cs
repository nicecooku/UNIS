namespace unis.presentation.view.employee
{
    partial class RegFaceFm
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
            this.components = new System.ComponentModel.Container();
            this.cbbTerminal = new System.Windows.Forms.ComboBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.pcbFace = new System.Windows.Forms.PictureBox();
            this.btnClose = new unis.controls.ColorButton();
            this.btnCancel = new unis.controls.ColorButton();
            this.btnStart = new unis.controls.ColorButton();
            this.timer_sync = new System.Windows.Forms.Timer(this.components);
            this.chkRegFaceCount = new unis.controls.CheckBoxEx();
            this.chkAllowSimilarFace = new unis.controls.CheckBoxEx();
            this.lblMsg = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pcbFace)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbTerminal
            // 
            this.cbbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTerminal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTerminal.FormattingEnabled = true;
            this.cbbTerminal.Location = new System.Drawing.Point(43, 356);
            this.cbbTerminal.Name = "cbbTerminal";
            this.cbbTerminal.Size = new System.Drawing.Size(362, 20);
            this.cbbTerminal.TabIndex = 9;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(40, 329);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(366, 15);
            this.progressBar1.TabIndex = 10;
            // 
            // pcbFace
            // 
            this.pcbFace.Image = global::unis.presentation.Properties.Resources.face_start;
            this.pcbFace.Location = new System.Drawing.Point(40, 125);
            this.pcbFace.Name = "pcbFace";
            this.pcbFace.Size = new System.Drawing.Size(366, 204);
            this.pcbFace.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbFace.TabIndex = 11;
            this.pcbFace.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.btnClose.ButtonText = "#Close";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(303, 437);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 31;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.AccessibleDescription = "";
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnCancel.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnCancel.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnCancel.ButtonText = "#Cancel";
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnCancel.Location = new System.Drawing.Point(197, 437);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 25);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnStart
            // 
            this.btnStart.AccessibleDescription = "";
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnStart.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnStart.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnStart.ButtonText = "#Start";
            this.btnStart.ButtonTextColor = System.Drawing.Color.White;
            this.btnStart.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnStart.Location = new System.Drawing.Point(91, 437);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 25);
            this.btnStart.TabIndex = 32;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // timer_sync
            // 
            this.timer_sync.Interval = 30000;
            this.timer_sync.Tick += new System.EventHandler(this.timer_sync_Tick);
            // 
            // chkRegFaceCount
            // 
            this.chkRegFaceCount.AutoSize = true;
            this.chkRegFaceCount.BackColor = System.Drawing.Color.Transparent;
            this.chkRegFaceCount.Checked = true;
            this.chkRegFaceCount.CheckedImg = null;
            this.chkRegFaceCount.CheckText = "#5 Face registration";
            this.chkRegFaceCount.Location = new System.Drawing.Point(43, 384);
            this.chkRegFaceCount.Name = "chkRegFaceCount";
            this.chkRegFaceCount.NotCheckedImg = null;
            this.chkRegFaceCount.Size = new System.Drawing.Size(137, 19);
            this.chkRegFaceCount.TabIndex = 33;
            // 
            // chkAllowSimilarFace
            // 
            this.chkAllowSimilarFace.AutoSize = true;
            this.chkAllowSimilarFace.BackColor = System.Drawing.Color.Transparent;
            this.chkAllowSimilarFace.Checked = false;
            this.chkAllowSimilarFace.CheckedImg = null;
            this.chkAllowSimilarFace.CheckText = "#Allows registration of similar faces";
            this.chkAllowSimilarFace.Location = new System.Drawing.Point(43, 409);
            this.chkAllowSimilarFace.Name = "chkAllowSimilarFace";
            this.chkAllowSimilarFace.NotCheckedImg = null;
            this.chkAllowSimilarFace.Size = new System.Drawing.Size(228, 19);
            this.chkAllowSimilarFace.TabIndex = 33;
            // 
            // lblMsg
            // 
            this.lblMsg.Location = new System.Drawing.Point(18, 466);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(410, 18);
            this.lblMsg.TabIndex = 34;
            // 
            // RegFaceFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "#얼굴을 등록합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(367, 65);
            this.ClientSize = new System.Drawing.Size(447, 499);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.chkAllowSimilarFace);
            this.Controls.Add(this.chkRegFaceCount);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pcbFace);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.cbbTerminal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegFaceFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegFaceFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegFaceFm_FormClosing);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.progressBar1, 0);
            this.Controls.SetChildIndex(this.pcbFace, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnStart, 0);
            this.Controls.SetChildIndex(this.chkRegFaceCount, 0);
            this.Controls.SetChildIndex(this.chkAllowSimilarFace, 0);
            this.Controls.SetChildIndex(this.lblMsg, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pcbFace)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbTerminal;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.PictureBox pcbFace;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnCancel;
        private unis.controls.ColorButton btnStart;
        private System.Windows.Forms.Timer timer_sync;
        public controls.CheckBoxEx chkRegFaceCount;
        public controls.CheckBoxEx chkAllowSimilarFace;
        private System.Windows.Forms.Label lblMsg;
    }
}
namespace unis.presentation.view.employee
{
    partial class RegIrisFm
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
            this.pcbIris = new System.Windows.Forms.PictureBox();
            this.btnClose = new unis.controls.ColorButton();
            this.btnCancel = new unis.controls.ColorButton();
            this.btnStart = new unis.controls.ColorButton();
            this.timer_sync = new System.Windows.Forms.Timer(this.components);
            this.chkAllowSimilarIris = new unis.controls.CheckBoxEx();
            this.lblMsg = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pcbIris)).BeginInit();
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
            // pcbIris
            // 
            this.pcbIris.Image = global::unis.presentation.Properties.Resources.iris;
            this.pcbIris.Location = new System.Drawing.Point(40, 125);
            this.pcbIris.Name = "pcbIris";
            this.pcbIris.Size = new System.Drawing.Size(366, 204);
            this.pcbIris.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbIris.TabIndex = 11;
            this.pcbIris.TabStop = false;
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
            // chkAllowSimilarIris
            // 
            this.chkAllowSimilarIris.AutoSize = true;
            this.chkAllowSimilarIris.BackColor = System.Drawing.Color.Transparent;
            this.chkAllowSimilarIris.Checked = false;
            this.chkAllowSimilarIris.CheckedImg = null;
            this.chkAllowSimilarIris.CheckText = "#Allows registration of similar iris";
            this.chkAllowSimilarIris.Location = new System.Drawing.Point(43, 392);
            this.chkAllowSimilarIris.Name = "chkAllowSimilarIris";
            this.chkAllowSimilarIris.NotCheckedImg = null;
            this.chkAllowSimilarIris.Size = new System.Drawing.Size(228, 19);
            this.chkAllowSimilarIris.TabIndex = 33;
            // 
            // lblMsg
            // 
            this.lblMsg.Location = new System.Drawing.Point(18, 466);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(410, 18);
            this.lblMsg.TabIndex = 34;
            // 
            // RegIrisFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "#홍채를 등록합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(367, 65);
            this.ClientSize = new System.Drawing.Size(447, 499);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.chkAllowSimilarIris);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pcbIris);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.cbbTerminal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegIrisFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegIrisFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegIrisFm_FormClosing);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.progressBar1, 0);
            this.Controls.SetChildIndex(this.pcbIris, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnStart, 0);
            this.Controls.SetChildIndex(this.chkAllowSimilarIris, 0);
            this.Controls.SetChildIndex(this.lblMsg, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pcbIris)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbTerminal;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.PictureBox pcbIris;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnCancel;
        private unis.controls.ColorButton btnStart;
        private System.Windows.Forms.Timer timer_sync;
        public controls.CheckBoxEx chkAllowSimilarIris;
        private System.Windows.Forms.Label lblMsg;
    }
}
namespace unis.presentation.view
{
    partial class BasicStyle3Fm_Basic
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
            this.pnlMsg = new System.Windows.Forms.Panel();
            this.lblTitleMsg = new System.Windows.Forms.Label();
            this.pnlNwse = new System.Windows.Forms.Panel();
            this.pnlNesw = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.ptbImg = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureClose = new System.Windows.Forms.PictureBox();
            this.btnMax = new unis.controls.PictureBoxEx();
            this.pnlMsg.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMax)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMsg
            // 
            this.pnlMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.pnlMsg.Controls.Add(this.lblTitleMsg);
            this.pnlMsg.Location = new System.Drawing.Point(16, 45);
            this.pnlMsg.Name = "pnlMsg";
            this.pnlMsg.Size = new System.Drawing.Size(319, 60);
            this.pnlMsg.TabIndex = 0;
            // 
            // lblTitleMsg
            // 
            this.lblTitleMsg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitleMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.lblTitleMsg.Location = new System.Drawing.Point(5, 10);
            this.lblTitleMsg.Name = "lblTitleMsg";
            this.lblTitleMsg.Size = new System.Drawing.Size(309, 44);
            this.lblTitleMsg.TabIndex = 0;
            this.lblTitleMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlNwse
            // 
            this.pnlNwse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlNwse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(90)))), ((int)(((byte)(180)))));
            this.pnlNwse.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.pnlNwse.Location = new System.Drawing.Point(344, 276);
            this.pnlNwse.Name = "pnlNwse";
            this.pnlNwse.Size = new System.Drawing.Size(7, 7);
            this.pnlNwse.TabIndex = 6;
            this.pnlNwse.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlNwse.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlNwse_MouseMove);
            this.pnlNwse.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlNwse_MouseUp);
            // 
            // pnlNesw
            // 
            this.pnlNesw.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlNesw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(67)))), ((int)(((byte)(173)))));
            this.pnlNesw.Cursor = System.Windows.Forms.Cursors.SizeNESW;
            this.pnlNesw.Location = new System.Drawing.Point(9, 276);
            this.pnlNesw.Name = "pnlNesw";
            this.pnlNesw.Size = new System.Drawing.Size(3, 3);
            this.pnlNesw.TabIndex = 7;
            this.pnlNesw.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlNesw.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlNesw_MouseMove);
            this.pnlNesw.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlNesw_MouseUp);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Control;
            this.pnlBottom.BackgroundImage = global::unis.presentation.Properties.Resources.form_bottombg;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(12, 276);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(329, 12);
            this.pnlBottom.TabIndex = 0;
            this.pnlBottom.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBottom_Paint);
            this.pnlBottom.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlBottom.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlBottom_MouseMove);
            this.pnlBottom.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlBottom_MouseUp);
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.SystemColors.Control;
            this.pnlRight.BackgroundImage = global::unis.presentation.Properties.Resources.form_rightbg;
            this.pnlRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(341, 29);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(12, 259);
            this.pnlRight.TabIndex = 0;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRight_Paint);
            this.pnlRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlRight.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlRight_MouseMove);
            this.pnlRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlRight_MouseUp);
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.SystemColors.Control;
            this.pnlLeft.BackgroundImage = global::unis.presentation.Properties.Resources.form_leftbg;
            this.pnlLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 29);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(12, 259);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeft_Paint);
            this.pnlLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlLeft.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlLeft_MouseMove);
            this.pnlLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlLeft_MouseUp);
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.Color.Transparent;
            this.pnlTitle.BackgroundImage = global::unis.presentation.Properties.Resources.form_topbg;
            this.pnlTitle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTitle.Controls.Add(this.btnMax);
            this.pnlTitle.Controls.Add(this.ptbImg);
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Controls.Add(this.pictureClose);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(353, 29);
            this.pnlTitle.TabIndex = 0;
            this.pnlTitle.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTitle_Paint);
            this.pnlTitle.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pnlTitle_MouseDoubleClick);
            this.pnlTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitle_MouseDown);
            this.pnlTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTitle_MouseMove);
            // 
            // ptbImg
            // 
            this.ptbImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ptbImg.Location = new System.Drawing.Point(11, 7);
            this.ptbImg.Name = "ptbImg";
            this.ptbImg.Size = new System.Drawing.Size(20, 20);
            this.ptbImg.TabIndex = 8;
            this.ptbImg.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(170)))), ((int)(((byte)(209)))));
            this.lblTitle.Location = new System.Drawing.Point(35, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 12);
            this.lblTitle.TabIndex = 1;
            // 
            // pictureClose
            // 
            this.pictureClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureClose.BackColor = System.Drawing.Color.Transparent;
            this.pictureClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_closewin;
            this.pictureClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureClose.Location = new System.Drawing.Point(291, 6);
            this.pictureClose.Name = "pictureClose";
            this.pictureClose.Size = new System.Drawing.Size(42, 22);
            this.pictureClose.TabIndex = 0;
            this.pictureClose.TabStop = false;
            this.pictureClose.Click += new System.EventHandler(this.pictureClose_Click);
            // 
            // btnMax
            // 
            this.btnMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMax.BackColor = System.Drawing.Color.Transparent;
            this.btnMax.BackgroundImage = global::unis.presentation.Properties.Resources.bt_maxwin;
            this.btnMax.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMax.ButtonDown = global::unis.presentation.Properties.Resources.bt_maxwin_enter;
            this.btnMax.ButtonEnter = null;
            this.btnMax.ButtonLeave = null;
            this.btnMax.ButtonText = "";
            this.btnMax.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMax.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnMax.ButtonTextSize = 1;
            this.btnMax.ButtonUp = global::unis.presentation.Properties.Resources.bt_maxwin;
            this.btnMax.Location = new System.Drawing.Point(257, 6);
            this.btnMax.Name = "btnMax";
            this.btnMax.Size = new System.Drawing.Size(33, 23);
            this.btnMax.TabIndex = 12;
            this.btnMax.TabStop = false;
            this.btnMax.Visible = false;
            this.btnMax.Click += new System.EventHandler(this.btnMax_Click);
            // 
            // BasicStyle3Fm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(353, 288);
            this.Controls.Add(this.pnlMsg);
            this.Controls.Add(this.pnlNwse);
            this.Controls.Add(this.pnlNesw);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlTitle);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BasicStyle3Fm";
            this.ShowInTaskbar = false;
            this.Text = "InfoEmployeeFm";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.BasicStyleFm_Paint);
            this.Move += new System.EventHandler(this.BasicStyle3Fm_Move);
            this.Resize += new System.EventHandler(this.BasicStyleFm_Resize);
            this.pnlMsg.ResumeLayout(false);
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMax)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlMsg;
        private System.Windows.Forms.Label lblTitleMsg;
        private System.Windows.Forms.PictureBox pictureClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlNwse;
        private System.Windows.Forms.Panel pnlNesw;
        private System.Windows.Forms.PictureBox ptbImg;
        private controls.PictureBoxEx btnMax;

    }
}
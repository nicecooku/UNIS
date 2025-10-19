namespace unis.presentation
{
    partial class MainFm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFm));
            this.pnlSlideTabMenu = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlNwse = new System.Windows.Forms.Panel();
            this.pnlNesw = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnMax = new unis.controls.PictureBoxEx();
            this.btnMin = new unis.controls.PictureBoxEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMin)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSlideTabMenu
            // 
            this.pnlSlideTabMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSlideTabMenu.BackColor = System.Drawing.Color.Transparent;
            this.pnlSlideTabMenu.Location = new System.Drawing.Point(1014, 26);
            this.pnlSlideTabMenu.Name = "pnlSlideTabMenu";
            this.pnlSlideTabMenu.Size = new System.Drawing.Size(0, 753);
            this.pnlSlideTabMenu.TabIndex = 0;
            this.pnlSlideTabMenu.Visible = false;
            this.pnlSlideTabMenu.MouseEnter += new System.EventHandler(this.pnlSlideTabMenu_MouseEnter);
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Location = new System.Drawing.Point(3, 25);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1012, 740);
            this.pnlMain.TabIndex = 7;
            // 
            // pnlNwse
            // 
            this.pnlNwse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlNwse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlNwse.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.pnlNwse.Location = new System.Drawing.Point(1025, 742);
            this.pnlNwse.Name = "pnlNwse";
            this.pnlNwse.Size = new System.Drawing.Size(3, 3);
            this.pnlNwse.TabIndex = 3;
            this.pnlNwse.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlNwse.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlSwresize_MouseMove);
            this.pnlNwse.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlSwresize_MouseUp);
            // 
            // pnlNesw
            // 
            this.pnlNesw.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlNesw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlNesw.Cursor = System.Windows.Forms.Cursors.SizeNESW;
            this.pnlNesw.Location = new System.Drawing.Point(12, 767);
            this.pnlNesw.Name = "pnlNesw";
            this.pnlNesw.Size = new System.Drawing.Size(3, 3);
            this.pnlNesw.TabIndex = 2;
            this.pnlNesw.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlNesw.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlNw_MouseMove);
            this.pnlNesw.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlNw_MouseUp);
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlRight.Cursor = System.Windows.Forms.Cursors.SizeWE;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(1021, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(3, 768);
            this.pnlRight.TabIndex = 5;
            this.pnlRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlRight.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlRight_MouseMove);
            this.pnlRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlRight_MouseUp);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlTop.Controls.Add(this.btnClose);
            this.pnlTop.Controls.Add(this.btnMax);
            this.pnlTop.Controls.Add(this.btnMin);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(3, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1018, 25);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDoubleClick);
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            this.pnlTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseMove);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_closewin;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_closewin;
            this.btnClose.ButtonEnter = global::unis.presentation.Properties.Resources.bt_closewin;
            this.btnClose.ButtonLeave = global::unis.presentation.Properties.Resources.bt_closewin;
            this.btnClose.ButtonText = "";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnClose.ButtonTextSize = 1;
            this.btnClose.ButtonUp = null;
            this.btnClose.Location = new System.Drawing.Point(973, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(42, 23);
            this.btnClose.TabIndex = 11;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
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
            this.btnMax.Location = new System.Drawing.Point(939, 0);
            this.btnMax.Name = "btnMax";
            this.btnMax.Size = new System.Drawing.Size(33, 23);
            this.btnMax.TabIndex = 11;
            this.btnMax.TabStop = false;
            this.btnMax.Click += new System.EventHandler(this.btnMax_Click);
            // 
            // btnMin
            // 
            this.btnMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMin.BackColor = System.Drawing.Color.Transparent;
            this.btnMin.BackgroundImage = global::unis.presentation.Properties.Resources.bt_minwin;
            this.btnMin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMin.ButtonDown = global::unis.presentation.Properties.Resources.bt_minwin_enter;
            this.btnMin.ButtonEnter = null;
            this.btnMin.ButtonLeave = null;
            this.btnMin.ButtonText = "";
            this.btnMin.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMin.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnMin.ButtonTextSize = 1;
            this.btnMin.ButtonUp = global::unis.presentation.Properties.Resources.bt_minwin;
            this.btnMin.Location = new System.Drawing.Point(905, 0);
            this.btnMin.Name = "btnMin";
            this.btnMin.Size = new System.Drawing.Size(33, 23);
            this.btnMin.TabIndex = 11;
            this.btnMin.TabStop = false;
            this.btnMin.Click += new System.EventHandler(this.btnMin_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(116)))), ((int)(((byte)(182)))));
            this.lblTitle.Location = new System.Drawing.Point(8, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(128, 12);
            this.lblTitle.TabIndex = 10;
            this.lblTitle.Text = "Remote Manager v4.0";
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            this.lblTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseMove);
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlLeft.Cursor = System.Windows.Forms.Cursors.SizeWE;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(3, 768);
            this.pnlLeft.TabIndex = 4;
            this.pnlLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlLeft.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlLeft_MouseMove);
            this.pnlLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlLeft_MouseUp);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlBottom.Cursor = System.Windows.Forms.Cursors.SizeNS;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(3, 765);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1018, 3);
            this.pnlBottom.TabIndex = 6;
            this.pnlBottom.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidePanel_MouseDown);
            this.pnlBottom.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlBottom_MouseMove);
            this.pnlBottom.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlBottom_MouseUp);
            // 
            // MainFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = global::unis.presentation.Properties.Resources.main_background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.pnlNesw);
            this.Controls.Add(this.pnlNwse);
            this.Controls.Add(this.pnlSlideTabMenu);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1024, 768);
            this.Name = "MainFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remote Manager";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFm_FormClosing);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.MainFm_Paint);
            this.Move += new System.EventHandler(this.MainFm_Move);
            this.Resize += new System.EventHandler(this.MainFm_Resize);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSlideTabMenu;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlNwse;
        private System.Windows.Forms.Panel pnlNesw;
        private unis.controls.PictureBoxEx btnMin;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnMax;
    }
}
namespace unis.presentation.popup
{
    partial class PicturePopupFm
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
            this.picLogPicture = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.txtTID = new System.Windows.Forms.Label();
            this.txtUID = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTID = new System.Windows.Forms.Label();
            this.lblUID = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.closeTimer = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new unis.controls.ColorButton();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmRegPicture = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.picLogPicture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            this.panel2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // picLogPicture
            // 
            this.picLogPicture.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picLogPicture.ContextMenuStrip = this.contextMenuStrip1;
            this.picLogPicture.Location = new System.Drawing.Point(3, 3);
            this.picLogPicture.Name = "picLogPicture";
            this.picLogPicture.Size = new System.Drawing.Size(314, 234);
            this.picLogPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogPicture.TabIndex = 0;
            this.picLogPicture.TabStop = false;
            this.picLogPicture.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.picLogPicture.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseMove);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.Location = new System.Drawing.Point(237, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(80, 90);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox2_MouseDown);
            this.pictureBox2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseMove);
            // 
            // txtTID
            // 
            this.txtTID.AutoSize = true;
            this.txtTID.ForeColor = System.Drawing.Color.Black;
            this.txtTID.Location = new System.Drawing.Point(87, 32);
            this.txtTID.Name = "txtTID";
            this.txtTID.Size = new System.Drawing.Size(36, 12);
            this.txtTID.TabIndex = 1;
            this.txtTID.Text = "[TID]";
            // 
            // txtUID
            // 
            this.txtUID.AutoSize = true;
            this.txtUID.ForeColor = System.Drawing.Color.Black;
            this.txtUID.Location = new System.Drawing.Point(87, 53);
            this.txtUID.Name = "txtUID";
            this.txtUID.Size = new System.Drawing.Size(36, 12);
            this.txtUID.TabIndex = 1;
            this.txtUID.Text = "[UID]";
            // 
            // txtName
            // 
            this.txtName.AutoSize = true;
            this.txtName.ForeColor = System.Drawing.Color.Black;
            this.txtName.Location = new System.Drawing.Point(87, 74);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(51, 12);
            this.txtName.TabIndex = 1;
            this.txtName.Text = "[Name]";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lblDate.ForeColor = System.Drawing.Color.Black;
            this.lblDate.Location = new System.Drawing.Point(9, 8);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(38, 12);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "label1";
            this.lblDate.Visible = false;
            // 
            // lblTID
            // 
            this.lblTID.AutoSize = true;
            this.lblTID.ForeColor = System.Drawing.Color.Black;
            this.lblTID.Location = new System.Drawing.Point(9, 32);
            this.lblTID.Name = "lblTID";
            this.lblTID.Size = new System.Drawing.Size(74, 12);
            this.lblTID.TabIndex = 1;
            this.lblTID.Text = "Terminal ID:";
            // 
            // lblUID
            // 
            this.lblUID.AutoSize = true;
            this.lblUID.ForeColor = System.Drawing.Color.Black;
            this.lblUID.Location = new System.Drawing.Point(9, 53);
            this.lblUID.Name = "lblUID";
            this.lblUID.Size = new System.Drawing.Size(50, 12);
            this.lblUID.TabIndex = 1;
            this.lblUID.Text = "User ID:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Location = new System.Drawing.Point(9, 74);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(43, 12);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name:";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.panel1.Controls.Add(this.lblTID);
            this.panel1.Controls.Add(this.txtTID);
            this.panel1.Controls.Add(this.txtUID);
            this.panel1.Controls.Add(this.lblDate);
            this.panel1.Controls.Add(this.lblUID);
            this.panel1.Controls.Add(this.lblName);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.txtName);
            this.panel1.Location = new System.Drawing.Point(21, 282);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(321, 98);
            this.panel1.TabIndex = 3;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseMove);
            // 
            // closeTimer
            // 
            this.closeTimer.Enabled = true;
            this.closeTimer.Interval = 1000;
            this.closeTimer.Tick += new System.EventHandler(this.closeTimer_Tick);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnClose.ButtonText = "#OK";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnClose.Location = new System.Drawing.Point(21, 386);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(321, 31);
            this.btnClose.TabIndex = 4;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackgroundImage = global::unis.presentation.Properties.Resources.form_topbg;
            this.pnlTitle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(362, 25);
            this.pnlTitle.TabIndex = 5;
            this.pnlTitle.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTitle_Paint);
            this.pnlTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseDown);
            this.pnlTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseMove);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Location = new System.Drawing.Point(11, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(41, 12);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "[Title]";
            // 
            // pnlRight
            // 
            this.pnlRight.BackgroundImage = global::unis.presentation.Properties.Resources.form_rightbg;
            this.pnlRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(352, 25);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(10, 409);
            this.pnlRight.TabIndex = 5;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRight_Paint);
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackgroundImage = global::unis.presentation.Properties.Resources.form_leftbg;
            this.pnlLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 25);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(10, 409);
            this.pnlLeft.TabIndex = 5;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeft_Paint);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackgroundImage = global::unis.presentation.Properties.Resources.form_bottombg;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(10, 424);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(342, 10);
            this.pnlBottom.TabIndex = 5;
            this.pnlBottom.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBottom_Paint);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.panel2.Controls.Add(this.picLogPicture);
            this.panel2.Location = new System.Drawing.Point(21, 36);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(320, 240);
            this.panel2.TabIndex = 6;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmRegPicture});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(188, 26);
            // 
            // ctmRegPicture
            // 
            this.ctmRegPicture.Name = "ctmRegPicture";
            this.ctmRegPicture.Size = new System.Drawing.Size(187, 22);
            this.ctmRegPicture.Text = "&Enroll Picture to User";
            this.ctmRegPicture.Click += new System.EventHandler(this.ctmRegPicture_Click);
            // 
            // PicturePopupFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.ClientSize = new System.Drawing.Size(362, 434);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PicturePopupFm";
            this.ShowInTaskbar = false;
            this.Text = "Picture Popup";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PicturePopupFm_FormClosed);
            this.Load += new System.EventHandler(this.PicturePopupFm_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PicturePopupFm_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.picLogPicture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picLogPicture;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label txtTID;
        private System.Windows.Forms.Label txtUID;
        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTID;
        private System.Windows.Forms.Label lblUID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Timer closeTimer;
        private unis.controls.ColorButton btnClose;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ctmRegPicture;
    }
}
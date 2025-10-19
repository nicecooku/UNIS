namespace unis.presentation.view.menu
{
    partial class AboutFm_Basic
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblProductVer = new System.Windows.Forms.Label();
            this.lblServerVer = new System.Windows.Forms.Label();
            this.lblClientVer = new System.Windows.Forms.Label();
            this.lblUDBVer = new System.Windows.Forms.Label();
            this.lblUCBioBSPVer = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::unis.presentation.Properties.Resources.info_basic;
            this.pictureBox1.Location = new System.Drawing.Point(3, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(304, 272);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // lblProductVer
            // 
            this.lblProductVer.AutoSize = true;
            this.lblProductVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblProductVer.Location = new System.Drawing.Point(155, 196);
            this.lblProductVer.Name = "lblProductVer";
            this.lblProductVer.Size = new System.Drawing.Size(47, 12);
            this.lblProductVer.TabIndex = 2;
            this.lblProductVer.Text = "#0.0.0.0";
            // 
            // lblServerVer
            // 
            this.lblServerVer.AutoSize = true;
            this.lblServerVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblServerVer.Location = new System.Drawing.Point(155, 234);
            this.lblServerVer.Name = "lblServerVer";
            this.lblServerVer.Size = new System.Drawing.Size(47, 12);
            this.lblServerVer.TabIndex = 2;
            this.lblServerVer.Text = "#0.0.0.0";
            // 
            // lblClientVer
            // 
            this.lblClientVer.AutoSize = true;
            this.lblClientVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblClientVer.Location = new System.Drawing.Point(155, 216);
            this.lblClientVer.Name = "lblClientVer";
            this.lblClientVer.Size = new System.Drawing.Size(47, 12);
            this.lblClientVer.TabIndex = 2;
            this.lblClientVer.Text = "#0.0.0.0";
            // 
            // lblUDBVer
            // 
            this.lblUDBVer.AutoSize = true;
            this.lblUDBVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblUDBVer.Location = new System.Drawing.Point(155, 252);
            this.lblUDBVer.Name = "lblUDBVer";
            this.lblUDBVer.Size = new System.Drawing.Size(51, 12);
            this.lblUDBVer.TabIndex = 2;
            this.lblUDBVer.Text = "#.0.0.0.0";
            // 
            // lblUCBioBSPVer
            // 
            this.lblUCBioBSPVer.AutoSize = true;
            this.lblUCBioBSPVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblUCBioBSPVer.Location = new System.Drawing.Point(212, 271);
            this.lblUCBioBSPVer.Name = "lblUCBioBSPVer";
            this.lblUCBioBSPVer.Size = new System.Drawing.Size(47, 12);
            this.lblUCBioBSPVer.TabIndex = 2;
            this.lblUCBioBSPVer.Text = "#0.0.0.0";
            // 
            // AboutFm_Basic
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(310, 300);
            this.Controls.Add(this.lblClientVer);
            this.Controls.Add(this.lblUCBioBSPVer);
            this.Controls.Add(this.lblUDBVer);
            this.Controls.Add(this.lblServerVer);
            this.Controls.Add(this.lblProductVer);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "AboutFm_Basic";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AboutFm";
            this.Load += new System.EventHandler(this.AboutFm_Load);
            this.Controls.SetChildIndex(this.pictureBox1, 0);
            this.Controls.SetChildIndex(this.lblProductVer, 0);
            this.Controls.SetChildIndex(this.lblServerVer, 0);
            this.Controls.SetChildIndex(this.lblUDBVer, 0);
            this.Controls.SetChildIndex(this.lblUCBioBSPVer, 0);
            this.Controls.SetChildIndex(this.lblClientVer, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblProductVer;
        private System.Windows.Forms.Label lblServerVer;
        private System.Windows.Forms.Label lblClientVer;
        private System.Windows.Forms.Label lblUDBVer;
        private System.Windows.Forms.Label lblUCBioBSPVer;
    }
}
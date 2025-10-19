namespace unis.presentation.view
{
    partial class ChangeRemotePwdFm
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
            this.txtPw1 = new System.Windows.Forms.TextBox();
            this.txtPw2 = new System.Windows.Forms.TextBox();
            this.lblPw1 = new System.Windows.Forms.Label();
            this.lblPw2 = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPw1
            // 
            this.txtPw1.Location = new System.Drawing.Point(190, 52);
            this.txtPw1.Name = "txtPw1";
            this.txtPw1.PasswordChar = '*';
            this.txtPw1.Size = new System.Drawing.Size(183, 21);
            this.txtPw1.TabIndex = 1;
            // 
            // txtPw2
            // 
            this.txtPw2.Location = new System.Drawing.Point(190, 81);
            this.txtPw2.Name = "txtPw2";
            this.txtPw2.PasswordChar = '*';
            this.txtPw2.Size = new System.Drawing.Size(183, 21);
            this.txtPw2.TabIndex = 2;
            // 
            // lblPw1
            // 
            this.lblPw1.AutoSize = true;
            this.lblPw1.Location = new System.Drawing.Point(79, 56);
            this.lblPw1.Name = "lblPw1";
            this.lblPw1.Size = new System.Drawing.Size(87, 12);
            this.lblPw1.TabIndex = 0;
            this.lblPw1.Text = "#비밀번호 입력";
            // 
            // lblPw2
            // 
            this.lblPw2.AutoSize = true;
            this.lblPw2.Location = new System.Drawing.Point(79, 85);
            this.lblPw2.Name = "lblPw2";
            this.lblPw2.Size = new System.Drawing.Size(87, 12);
            this.lblPw2.TabIndex = 0;
            this.lblPw2.Text = "#비밀번호 확인";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(280, 119);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 36;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#변경";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(174, 119);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 27);
            this.btnApply.TabIndex = 35;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::unis.presentation.Properties.Resources.key;
            this.pictureBox1.Location = new System.Drawing.Point(12, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(60, 60);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 37;
            this.pictureBox1.TabStop = false;
            // 
            // ChangeRemotePwdFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(399, 165);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblPw2);
            this.Controls.Add(this.lblPw1);
            this.Controls.Add(this.txtPw2);
            this.Controls.Add(this.txtPw1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ChangeRemotePwdFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ChangeRemotePwdFm";
            this.Load += new System.EventHandler(this.ChangeRemotePwdFm_Load);
            this.Controls.SetChildIndex(this.txtPw1, 0);
            this.Controls.SetChildIndex(this.txtPw2, 0);
            this.Controls.SetChildIndex(this.lblPw1, 0);
            this.Controls.SetChildIndex(this.lblPw2, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.pictureBox1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPw1;
        private System.Windows.Forms.TextBox txtPw2;
        private System.Windows.Forms.Label lblPw1;
        private System.Windows.Forms.Label lblPw2;
        private controls.PictureBoxEx btnClose;
        private controls.PictureBoxEx btnApply;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
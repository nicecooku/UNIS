namespace unis.presentation.view.monitor
{
    partial class ShowACUWebBrowserFm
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
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.txtUri = new System.Windows.Forms.TextBox();
            this.btnBack = new unis.controls.PictureBoxEx();
            this.btnForward = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnBack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnForward)).BeginInit();
            this.SuspendLayout();
            // 
            // webBrowser1
            // 
            this.webBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webBrowser1.Location = new System.Drawing.Point(40, 148);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(720, 431);
            this.webBrowser1.TabIndex = 0;
            this.webBrowser1.Navigated += new System.Windows.Forms.WebBrowserNavigatedEventHandler(this.webBrowser1_Navigated);
            // 
            // txtUri
            // 
            this.txtUri.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUri.Location = new System.Drawing.Point(92, 120);
            this.txtUri.Name = "txtUri";
            this.txtUri.Size = new System.Drawing.Size(669, 21);
            this.txtUri.TabIndex = 9;
            this.txtUri.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUri_KeyPress);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBack.ButtonDown = global::unis.presentation.Properties.Resources.web_left_dis;
            this.btnBack.ButtonEnter = global::unis.presentation.Properties.Resources.web_left_dis;
            this.btnBack.ButtonLeave = global::unis.presentation.Properties.Resources.web_left_dis;
            this.btnBack.ButtonText = "";
            this.btnBack.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBack.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnBack.ButtonTextSize = 1;
            this.btnBack.ButtonUp = null;
            this.btnBack.Image = global::unis.presentation.Properties.Resources.web_left_dis;
            this.btnBack.Location = new System.Drawing.Point(40, 121);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(20, 19);
            this.btnBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnBack.TabIndex = 10;
            this.btnBack.TabStop = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnForward
            // 
            this.btnForward.BackColor = System.Drawing.Color.Transparent;
            this.btnForward.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnForward.ButtonDown = global::unis.presentation.Properties.Resources.web_right_dis;
            this.btnForward.ButtonEnter = global::unis.presentation.Properties.Resources.web_right_dis;
            this.btnForward.ButtonLeave = global::unis.presentation.Properties.Resources.web_right_dis;
            this.btnForward.ButtonText = "";
            this.btnForward.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnForward.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnForward.ButtonTextSize = 1;
            this.btnForward.ButtonUp = null;
            this.btnForward.Image = global::unis.presentation.Properties.Resources.web_right_dis;
            this.btnForward.Location = new System.Drawing.Point(66, 121);
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(20, 19);
            this.btnForward.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnForward.TabIndex = 10;
            this.btnForward.TabStop = false;
            this.btnForward.Click += new System.EventHandler(this.btnForward_Click);
            // 
            // ShowACUWebBrowserFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(720, 60);
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.btnForward);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.txtUri);
            this.Controls.Add(this.webBrowser1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.Name = "ShowACUWebBrowserFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ShowACUWebBrowserFm";
            this.Load += new System.EventHandler(this.ShowACUWebBrowserFm_Load);
            this.Controls.SetChildIndex(this.webBrowser1, 0);
            this.Controls.SetChildIndex(this.txtUri, 0);
            this.Controls.SetChildIndex(this.btnBack, 0);
            this.Controls.SetChildIndex(this.btnForward, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnBack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnForward)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.TextBox txtUri;
        private controls.PictureBoxEx btnBack;
        private controls.PictureBoxEx btnForward;
    }
}
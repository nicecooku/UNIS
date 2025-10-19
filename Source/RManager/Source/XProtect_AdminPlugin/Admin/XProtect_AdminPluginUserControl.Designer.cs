namespace XProtect_AdminPlugin.Admin
{
    partial class XProtect_AdminPluginUserControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XProtect_AdminPluginUserControl));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnStart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "dot.png");
            this.imageList1.Images.SetKeyName(1, "select.png");
            this.imageList1.Images.SetKeyName(2, "state_disconnect_1.png");
            this.imageList1.Images.SetKeyName(3, "state_connect_1.png");
            this.imageList1.Images.SetKeyName(4, "state_tlock_1.png");
            this.imageList1.Images.SetKeyName(5, "state_shutdown_1.png");
            this.imageList1.Images.SetKeyName(6, "state_open_1.png");
            this.imageList1.Images.SetKeyName(7, "state_close_1.png");
            this.imageList1.Images.SetKeyName(8, "state_unlock_1.png");
            this.imageList1.Images.SetKeyName(9, "state_notclose_1.png");
            this.imageList1.Images.SetKeyName(10, "state_doorPick_1.png");
            this.imageList1.Images.SetKeyName(11, "state_lockError_1.png");
            this.imageList1.Images.SetKeyName(12, "state_cover_1.png");
            this.imageList1.Images.SetKeyName(13, "state_check_1.png");
            this.imageList1.Images.SetKeyName(14, "state_fire_1.png");
            this.imageList1.Images.SetKeyName(15, "state_panic_1.png");
            this.imageList1.Images.SetKeyName(16, "state_crisis_1.png");
            this.imageList1.Images.SetKeyName(17, "dot.png");
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(90, 61);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(215, 36);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Virdi Biometrics Management";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "Click the button to register users and terminals.";
            // 
            // XProtect_AdminPluginUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnStart);
            this.Name = "XProtect_AdminPluginUserControl";
            this.Size = new System.Drawing.Size(838, 493);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label1;

    }
}

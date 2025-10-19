namespace unis.presentation.view.employee
{
    partial class WebCamOptionFm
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
            this.btnAudiOption = new System.Windows.Forms.Button();
            this.btnCompreOption = new System.Windows.Forms.Button();
            this.btnDeviceOption = new System.Windows.Forms.Button();
            this.cbbAudDevice = new System.Windows.Forms.ComboBox();
            this.cbbCompressor = new System.Windows.Forms.ComboBox();
            this.cbbDevice = new System.Windows.Forms.ComboBox();
            this.lblAudDevice = new System.Windows.Forms.Label();
            this.lblCompressor = new System.Windows.Forms.Label();
            this.lblDevice = new System.Windows.Forms.Label();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnCapture = new unis.controls.PictureBoxEx();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCapture)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAudiOption
            // 
            this.btnAudiOption.Location = new System.Drawing.Point(389, 96);
            this.btnAudiOption.Name = "btnAudiOption";
            this.btnAudiOption.Size = new System.Drawing.Size(79, 23);
            this.btnAudiOption.TabIndex = 0;
            this.btnAudiOption.Text = "옵션설정";
            this.btnAudiOption.UseVisualStyleBackColor = true;
            this.btnAudiOption.Click += new System.EventHandler(this.btnAudiOption_Click);
            // 
            // btnCompreOption
            // 
            this.btnCompreOption.Location = new System.Drawing.Point(389, 67);
            this.btnCompreOption.Name = "btnCompreOption";
            this.btnCompreOption.Size = new System.Drawing.Size(79, 23);
            this.btnCompreOption.TabIndex = 0;
            this.btnCompreOption.Text = "옵션설정";
            this.btnCompreOption.UseVisualStyleBackColor = true;
            this.btnCompreOption.Click += new System.EventHandler(this.btnCompreOption_Click);
            // 
            // btnDeviceOption
            // 
            this.btnDeviceOption.Location = new System.Drawing.Point(389, 39);
            this.btnDeviceOption.Name = "btnDeviceOption";
            this.btnDeviceOption.Size = new System.Drawing.Size(79, 23);
            this.btnDeviceOption.TabIndex = 0;
            this.btnDeviceOption.Text = "옵션설정";
            this.btnDeviceOption.UseVisualStyleBackColor = true;
            this.btnDeviceOption.Click += new System.EventHandler(this.btnDeviceOption_Click);
            // 
            // cbbAudDevice
            // 
            this.cbbAudDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAudDevice.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbAudDevice.FormattingEnabled = true;
            this.cbbAudDevice.Location = new System.Drawing.Point(139, 97);
            this.cbbAudDevice.Name = "cbbAudDevice";
            this.cbbAudDevice.Size = new System.Drawing.Size(245, 20);
            this.cbbAudDevice.TabIndex = 0;
            this.cbbAudDevice.SelectedIndexChanged += new System.EventHandler(this.cbbAudDevice_SelectedIndexChanged);
            // 
            // cbbCompressor
            // 
            this.cbbCompressor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCompressor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbCompressor.FormattingEnabled = true;
            this.cbbCompressor.Location = new System.Drawing.Point(139, 69);
            this.cbbCompressor.Name = "cbbCompressor";
            this.cbbCompressor.Size = new System.Drawing.Size(246, 20);
            this.cbbCompressor.TabIndex = 0;
            this.cbbCompressor.SelectedIndexChanged += new System.EventHandler(this.cbbCompressor_SelectedIndexChanged);
            // 
            // cbbDevice
            // 
            this.cbbDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDevice.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbDevice.FormattingEnabled = true;
            this.cbbDevice.Location = new System.Drawing.Point(139, 41);
            this.cbbDevice.Name = "cbbDevice";
            this.cbbDevice.Size = new System.Drawing.Size(246, 20);
            this.cbbDevice.TabIndex = 0;
            this.cbbDevice.SelectedIndexChanged += new System.EventHandler(this.cbbDevice_SelectedIndexChanged);
            // 
            // lblAudDevice
            // 
            this.lblAudDevice.AutoSize = true;
            this.lblAudDevice.Location = new System.Drawing.Point(14, 101);
            this.lblAudDevice.Name = "lblAudDevice";
            this.lblAudDevice.Size = new System.Drawing.Size(111, 12);
            this.lblAudDevice.TabIndex = 0;
            this.lblAudDevice.Text = "#오디오 입력 장치 :";
            // 
            // lblCompressor
            // 
            this.lblCompressor.AutoSize = true;
            this.lblCompressor.Location = new System.Drawing.Point(15, 73);
            this.lblCompressor.Name = "lblCompressor";
            this.lblCompressor.Size = new System.Drawing.Size(71, 12);
            this.lblCompressor.TabIndex = 0;
            this.lblCompressor.Text = "#압축 코덱 :";
            // 
            // lblDevice
            // 
            this.lblDevice.AutoSize = true;
            this.lblDevice.Location = new System.Drawing.Point(14, 46);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(99, 12);
            this.lblDevice.TabIndex = 0;
            this.lblDevice.Text = "#영상 입력 장치 :";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#취소 ";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(351, 397);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 27);
            this.btnCancel.TabIndex = 24;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCapture
            // 
            this.btnCapture.BackColor = System.Drawing.Color.Transparent;
            this.btnCapture.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnCapture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCapture.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnCapture.ButtonEnter = null;
            this.btnCapture.ButtonLeave = null;
            this.btnCapture.ButtonText = "#캡쳐";
            this.btnCapture.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCapture.ButtonTextColor = System.Drawing.Color.White;
            this.btnCapture.ButtonTextSize = 9;
            this.btnCapture.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnCapture.Location = new System.Drawing.Point(245, 397);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(100, 27);
            this.btnCapture.TabIndex = 23;
            this.btnCapture.TabStop = false;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Location = new System.Drawing.Point(77, 136);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(320, 240);
            this.panel1.TabIndex = 0;
            // 
            // WebCamOptionFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(483, 441);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCapture);
            this.Controls.Add(this.btnAudiOption);
            this.Controls.Add(this.btnCompreOption);
            this.Controls.Add(this.btnDeviceOption);
            this.Controls.Add(this.cbbAudDevice);
            this.Controls.Add(this.cbbCompressor);
            this.Controls.Add(this.cbbDevice);
            this.Controls.Add(this.lblAudDevice);
            this.Controls.Add(this.lblCompressor);
            this.Controls.Add(this.lblDevice);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "WebCamOptionFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "WebCam Option";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WebCamOptionFm_FormClosing);
            this.Load += new System.EventHandler(this.WebCamOptionFm_Load);
            this.Controls.SetChildIndex(this.lblDevice, 0);
            this.Controls.SetChildIndex(this.lblCompressor, 0);
            this.Controls.SetChildIndex(this.lblAudDevice, 0);
            this.Controls.SetChildIndex(this.cbbDevice, 0);
            this.Controls.SetChildIndex(this.cbbCompressor, 0);
            this.Controls.SetChildIndex(this.cbbAudDevice, 0);
            this.Controls.SetChildIndex(this.btnDeviceOption, 0);
            this.Controls.SetChildIndex(this.btnCompreOption, 0);
            this.Controls.SetChildIndex(this.btnAudiOption, 0);
            this.Controls.SetChildIndex(this.btnCapture, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCapture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAudiOption;
        private System.Windows.Forms.Button btnCompreOption;
        private System.Windows.Forms.Button btnDeviceOption;
        private System.Windows.Forms.ComboBox cbbAudDevice;
        private System.Windows.Forms.ComboBox cbbCompressor;
        private System.Windows.Forms.ComboBox cbbDevice;
        private System.Windows.Forms.Label lblAudDevice;
        private System.Windows.Forms.Label lblCompressor;
        private System.Windows.Forms.Label lblDevice;
        private controls.PictureBoxEx btnCancel;
        private controls.PictureBoxEx btnCapture;
        private System.Windows.Forms.Panel panel1;
    }
}
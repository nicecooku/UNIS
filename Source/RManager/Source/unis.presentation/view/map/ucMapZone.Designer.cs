namespace unis.presentation.view.map
{
    partial class ucMapZone
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucMapZone));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.txtText = new System.Windows.Forms.TextBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.picIcon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // txtText
            // 
            this.txtText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(228)))), ((int)(((byte)(0)))));
            this.txtText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtText.Enabled = false;
            //this.txtText.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtText.Location = new System.Drawing.Point(0, 33);
            this.txtText.Name = "txtText";
            this.txtText.ReadOnly = true;
            this.txtText.Size = new System.Drawing.Size(50, 13);
            this.txtText.TabIndex = 2;
            this.txtText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icon_siren_red.png");
            this.imageList1.Images.SetKeyName(1, "icon_siren_green.png");
            this.imageList1.Images.SetKeyName(2, "icon_siren_yellow.png");
            // 
            // picIcon
            // 
            this.picIcon.BackColor = System.Drawing.Color.Transparent;
            this.picIcon.Location = new System.Drawing.Point(3, 3);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(20, 20);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picIcon.TabIndex = 3;
            this.picIcon.TabStop = false;
            this.picIcon.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucMapZone_MouseMove);
            this.picIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.picIcon_MouseDoubleClick);
            this.picIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.picIcon_MouseClick);
            this.picIcon.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMapZone_MouseDown);
            this.picIcon.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMapZone_MouseUp);
            // 
            // ucMapZone
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Controls.Add(this.picIcon);
            this.Controls.Add(this.txtText);
            this.Name = "ucMapZone";
            this.Size = new System.Drawing.Size(50, 46);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucMapZone_Paint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucMapZone_MouseMove);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMapZone_MouseDown);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMapZone_MouseUp);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ucMapZone_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox picIcon;
    }
}

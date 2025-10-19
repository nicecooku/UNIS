namespace unis.controls
{
    partial class CustomComboBox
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
            this.picClick = new System.Windows.Forms.PictureBox();
            this.txtText = new System.Windows.Forms.TextBox();
            this.ctmItems = new System.Windows.Forms.ContextMenuStrip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picClick)).BeginInit();
            this.SuspendLayout();
            // 
            // picClick
            // 
            this.picClick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picClick.Image = global::unis.controls.Resource.combo;
            this.picClick.Location = new System.Drawing.Point(52, 1);
            this.picClick.Name = "picClick";
            this.picClick.Size = new System.Drawing.Size(18, 18);
            this.picClick.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picClick.TabIndex = 0;
            this.picClick.TabStop = false;
            this.picClick.Click += new System.EventHandler(this.picClick_Click);
            this.picClick.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picClick_MouseDown);
            this.picClick.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picClick_MouseUp);
            // 
            // txtText
            // 
            this.txtText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtText.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtText.Location = new System.Drawing.Point(1, 3);
            this.txtText.Name = "txtText";
            this.txtText.Size = new System.Drawing.Size(50, 14);
            this.txtText.TabIndex = 1;
            this.txtText.Click += new System.EventHandler(this.txtText_Click);
            // 
            // ctmItems
            // 
            this.ctmItems.AutoSize = false;
            this.ctmItems.Name = "ctmItems";
            this.ctmItems.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.ctmItems.ShowImageMargin = false;
            this.ctmItems.Size = new System.Drawing.Size(61, 4);
            this.ctmItems.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.ctmItems_ItemClicked);
            // 
            // CustomComboBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtText);
            this.Controls.Add(this.picClick);
            this.Name = "CustomComboBox";
            this.Size = new System.Drawing.Size(70, 20);
            this.Load += new System.EventHandler(this.CustomComboBox_Load);
            this.Click += new System.EventHandler(this.txtText_Click);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.CustomComboBox_Paint);
            this.Resize += new System.EventHandler(this.CustomComboBox_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.picClick)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picClick;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.ContextMenuStrip ctmItems;
    }
}

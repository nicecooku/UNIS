namespace unis.presentation.view.monitor
{
    partial class ucListMenuPopup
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
            this.btnSetColumns = new unis.controls.ImageButton();
            this.btnClear = new unis.controls.ImageButton();
            this.SuspendLayout();
            // 
            // btnSetColumns
            // 
            this.btnSetColumns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnSetColumns.ButtonImage = global::unis.presentation.Properties.Resources.list_colset;
            this.btnSetColumns.ButtonText = "#컬럼설정";
            this.btnSetColumns.Location = new System.Drawing.Point(100, 0);
            this.btnSetColumns.Name = "btnSetColumns";
            this.btnSetColumns.Size = new System.Drawing.Size(100, 108);
            this.btnSetColumns.TabIndex = 2;
            this.btnSetColumns.Click += new System.EventHandler(this.btnSetColumns_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnClear.ButtonImage = global::unis.presentation.Properties.Resources.list_delete;
            this.btnClear.ButtonText = "#리스트청소";
            this.btnClear.Location = new System.Drawing.Point(0, 0);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 108);
            this.btnClear.TabIndex = 2;
            this.btnClear.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // ucListMenuPopup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.btnSetColumns);
            this.Controls.Add(this.btnClear);
            this.Name = "ucListMenuPopup";
            this.Size = new System.Drawing.Size(200, 108);
            this.Load += new System.EventHandler(this.ucListMenuPopup_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private controls.ImageButton btnClear;
        private controls.ImageButton btnSetColumns;
    }
}

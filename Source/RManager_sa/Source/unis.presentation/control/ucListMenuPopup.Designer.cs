namespace unis.presentation.view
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
            this.btnFind = new unis.controls.ImageButton();
            this.btnSetColumns = new unis.controls.ImageButton();
            this.btnRefresh = new unis.controls.ImageButton();
            this.btnSave = new unis.controls.ImageButton();
            this.SuspendLayout();
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnFind.ButtonImage = global::unis.presentation.Properties.Resources.list_search;
            this.btnFind.ButtonText = "#사용자검색";
            this.btnFind.Location = new System.Drawing.Point(0, 0);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(100, 108);
            this.btnFind.TabIndex = 2;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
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
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnRefresh.ButtonImage = global::unis.presentation.Properties.Resources.list_refresh;
            this.btnRefresh.ButtonText = "#새로고침";
            this.btnRefresh.Location = new System.Drawing.Point(200, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 108);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnSave.ButtonImage = global::unis.presentation.Properties.Resources.list_save;
            this.btnSave.ButtonText = "#파일저장";
            this.btnSave.Location = new System.Drawing.Point(300, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 108);
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ucListMenuPopup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnSetColumns);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRefresh);
            this.Name = "ucListMenuPopup";
            this.Size = new System.Drawing.Size(400, 108);
            this.Load += new System.EventHandler(this.ucListMenuPopup_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucListMenuPopup_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        private controls.ImageButton btnRefresh;
        private controls.ImageButton btnSetColumns;
        private controls.ImageButton btnFind;
        private controls.ImageButton btnSave;
    }
}

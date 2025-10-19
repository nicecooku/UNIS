namespace unis.presentation.view.map
{
    partial class ucRegTerminalDraw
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
            this.lsvData = new System.Windows.Forms.ListView();
            this.col_code = new System.Windows.Forms.ColumnHeader();
            this.col_name = new System.Windows.Forms.ColumnHeader();
            this.col_fileName = new System.Windows.Forms.ColumnHeader();
            this.ptbDrawing = new System.Windows.Forms.PictureBox();
            this.btnDelete = new unis.presentation.ucSubBtn();
            this.btnModify = new unis.presentation.ucSubBtn();
            this.btnRegist = new unis.presentation.ucSubBtn();
            ((System.ComponentModel.ISupportInitialize)(this.ptbDrawing)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name,
            this.col_fileName});
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.Location = new System.Drawing.Point(5, 67);
            this.lsvData.MultiSelect = false;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(169, 418);
            this.lsvData.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvData.TabIndex = 5;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Text = "#code";
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 99;
            // 
            // col_fileName
            // 
            this.col_fileName.Text = "#filename";
            // 
            // ptbDrawing
            // 
            this.ptbDrawing.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ptbDrawing.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ptbDrawing.Location = new System.Drawing.Point(180, 5);
            this.ptbDrawing.Name = "ptbDrawing";
            this.ptbDrawing.Size = new System.Drawing.Size(640, 480);
            this.ptbDrawing.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbDrawing.TabIndex = 14;
            this.ptbDrawing.TabStop = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnDelete.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDelete.Location = new System.Drawing.Point(94, 39);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 25);
            this.btnDelete.TabIndex = 24;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnModify
            // 
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnModify.ButtonText = "#수정";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnModify.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnModify.Location = new System.Drawing.Point(94, 8);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 25);
            this.btnModify.TabIndex = 23;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnRegist
            // 
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnRegist.ButtonText = "#추가";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnRegist.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRegist.Location = new System.Drawing.Point(6, 8);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(80, 25);
            this.btnRegist.TabIndex = 22;
            this.btnRegist.Load += new System.EventHandler(this.btnRegist_Load);
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // ucRegTerminalDraw
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.ptbDrawing);
            this.Name = "ucRegTerminalDraw";
            this.Size = new System.Drawing.Size(825, 490);
            ((System.ComponentModel.ISupportInitialize)(this.ptbDrawing)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_fileName;
        private System.Windows.Forms.PictureBox ptbDrawing;
        public System.Windows.Forms.ListView lsvData;
        private ucSubBtn btnDelete;
        private ucSubBtn btnModify;
        private ucSubBtn btnRegist;
    }
}

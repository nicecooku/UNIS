namespace unis.presentation.view.employee
{
    partial class SearchAuthTypeFm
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
            this.txtFind = new unis.controls.WaterMarkText();
            this.lblFind = new System.Windows.Forms.Label();
            this.lsvData = new unis.controls.ListViewEx();
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_socialid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_authType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_authPwd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_card = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_fp = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_face = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_iris = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSearch = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(97, 130);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(318, 21);
            this.txtFind.TabIndex = 8;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "";
            this.txtFind.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFind_KeyDown);
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(38, 133);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 10;
            this.lblFind.Text = "#찾기";
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_id,
            this.col_name,
            this.col_socialid,
            this.col_authType,
            this.col_authPwd,
            this.col_card,
            this.col_fp,
            this.col_face,
            this.col_iris});

            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lsvData.HideSelection = false;
            this.lsvData.Location = new System.Drawing.Point(40, 166);
            this.lsvData.Message = null;
            this.lsvData.MultiSelect = false;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(608, 399);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 11;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // col_id
            // 
            this.col_id.Width = 80;
            // 
            // col_name
            // 
            this.col_name.Width = 80;
            // 
            // col_socialid
            // 
            this.col_socialid.Width = 80;
            // 
            // col_face
            // 
            this.col_face.Text = "#얼굴";
            //
            // col_iris
            //
            this.col_iris.Text = "#홍채";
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
            this.btnClose.Location = new System.Drawing.Point(546, 126);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 18;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnSearch.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSearch.ButtonEnter = null;
            this.btnSearch.ButtonLeave = null;
            this.btnSearch.ButtonText = "#프로세스";
            this.btnSearch.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextSize = 9;
            this.btnSearch.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSearch.Location = new System.Drawing.Point(440, 126);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 27);
            this.btnSearch.TabIndex = 17;
            this.btnSearch.TabStop = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // SearchAuthTypeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "#사원 인증 수단을 조회합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(607, 65);
            this.ClientSize = new System.Drawing.Size(687, 599);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.lblFind);
            this.Controls.Add(this.txtFind);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SearchAuthTypeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchAuthTypeFm";
            this.Load += new System.EventHandler(this.SearchAuthTypeFm_Load);
            this.Controls.SetChildIndex(this.txtFind, 0);
            this.Controls.SetChildIndex(this.lblFind, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.WaterMarkText txtFind;
        private System.Windows.Forms.Label lblFind;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_socialid;
        private System.Windows.Forms.ColumnHeader col_authType;
        private System.Windows.Forms.ColumnHeader col_authPwd;
        private System.Windows.Forms.ColumnHeader col_card;
        private System.Windows.Forms.ColumnHeader col_fp;
        private System.Windows.Forms.ColumnHeader col_face;
        private System.Windows.Forms.ColumnHeader col_iris;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnSearch;
    }
}
namespace unis.presentation.view
{
    partial class FindUserFm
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
            this.lblFindContents = new System.Windows.Forms.Label();
            this.cbbFind = new System.Windows.Forms.ComboBox();
            this.grbOption = new System.Windows.Forms.GroupBox();
            this.btnReadCard = new unis.controls.PictureBoxEx();
            this.chkFullChar = new unis.controls.CheckBoxEx();
            this.chkUpperLopper = new unis.controls.CheckBoxEx();
            this.cbbClass = new System.Windows.Forms.ComboBox();
            this.lsvFind = new System.Windows.Forms.ListView();
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_card = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnFind = new unis.controls.PictureBoxEx();
            this.col_page = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnReadCard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFind)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFindContents
            // 
            this.lblFindContents.AutoSize = true;
            this.lblFindContents.Location = new System.Drawing.Point(40, 126);
            this.lblFindContents.Name = "lblFindContents";
            this.lblFindContents.Size = new System.Drawing.Size(63, 12);
            this.lblFindContents.TabIndex = 9;
            this.lblFindContents.Text = "#찾을 내용";
            // 
            // cbbFind
            // 
            this.cbbFind.FormattingEnabled = true;
            this.cbbFind.Location = new System.Drawing.Point(42, 142);
            this.cbbFind.Name = "cbbFind";
            this.cbbFind.Size = new System.Drawing.Size(266, 20);
            this.cbbFind.TabIndex = 10;
            this.cbbFind.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFind_KeyDown);
            // 
            // grbOption
            // 
            this.grbOption.Controls.Add(this.btnReadCard);
            this.grbOption.Controls.Add(this.chkFullChar);
            this.grbOption.Controls.Add(this.chkUpperLopper);
            this.grbOption.Controls.Add(this.cbbClass);
            this.grbOption.Location = new System.Drawing.Point(42, 176);
            this.grbOption.Name = "grbOption";
            this.grbOption.Size = new System.Drawing.Size(496, 96);
            this.grbOption.TabIndex = 12;
            this.grbOption.TabStop = false;
            this.grbOption.Text = "#찾기 옵션";
            // 
            // btnReadCard
            // 
            this.btnReadCard.BackColor = System.Drawing.Color.Transparent;
            this.btnReadCard.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnReadCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReadCard.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnReadCard.ButtonEnter = null;
            this.btnReadCard.ButtonLeave = null;
            this.btnReadCard.ButtonText = "#찾기";
            this.btnReadCard.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReadCard.ButtonTextColor = System.Drawing.Color.White;
            this.btnReadCard.ButtonTextSize = 9;
            this.btnReadCard.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnReadCard.Location = new System.Drawing.Point(290, 13);
            this.btnReadCard.Name = "btnReadCard";
            this.btnReadCard.Size = new System.Drawing.Size(100, 27);
            this.btnReadCard.TabIndex = 33;
            this.btnReadCard.TabStop = false;
            this.btnReadCard.Visible = false;
            this.btnReadCard.Click += new System.EventHandler(this.btnReadCard_Click);
            // 
            // chkFullChar
            // 
            this.chkFullChar.AutoSize = true;
            this.chkFullChar.BackColor = System.Drawing.Color.Transparent;
            this.chkFullChar.Checked = false;
            this.chkFullChar.CheckedImg = null;
            this.chkFullChar.CheckText = "#전체문으로 찾기";
            this.chkFullChar.Location = new System.Drawing.Point(15, 68);
            this.chkFullChar.Name = "chkFullChar";
            this.chkFullChar.NotCheckedImg = null;
            this.chkFullChar.Size = new System.Drawing.Size(121, 18);
            this.chkFullChar.TabIndex = 1;
            // 
            // chkUpperLopper
            // 
            this.chkUpperLopper.AutoSize = true;
            this.chkUpperLopper.BackColor = System.Drawing.Color.Transparent;
            this.chkUpperLopper.Checked = false;
            this.chkUpperLopper.CheckedImg = null;
            this.chkUpperLopper.CheckText = "#대/소문자 구분";
            this.chkUpperLopper.Location = new System.Drawing.Point(15, 46);
            this.chkUpperLopper.Name = "chkUpperLopper";
            this.chkUpperLopper.NotCheckedImg = null;
            this.chkUpperLopper.Size = new System.Drawing.Size(115, 18);
            this.chkUpperLopper.TabIndex = 1;
            // 
            // cbbClass
            // 
            this.cbbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbClass.FormattingEnabled = true;
            this.cbbClass.Location = new System.Drawing.Point(15, 20);
            this.cbbClass.Name = "cbbClass";
            this.cbbClass.Size = new System.Drawing.Size(184, 20);
            this.cbbClass.TabIndex = 0;
            this.cbbClass.SelectedIndexChanged += new System.EventHandler(this.cbbClass_SelectedIndexChanged);
            // 
            // lsvFind
            // 
            this.lsvFind.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_id,
            this.col_name,
            this.col_unique,
            this.col_card,
            this.col_type,
            this.col_page});
            this.lsvFind.FullRowSelect = true;
            this.lsvFind.Location = new System.Drawing.Point(40, 278);
            this.lsvFind.Name = "lsvFind";
            this.lsvFind.Size = new System.Drawing.Size(498, 190);
            this.lsvFind.TabIndex = 13;
            this.lsvFind.UseCompatibleStateImageBehavior = false;
            this.lsvFind.View = System.Windows.Forms.View.Details;
            this.lsvFind.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvFind_MouseClick);
            this.lsvFind.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvFind_MouseDoubleClick);
            // 
            // col_id
            // 
            this.col_id.Width = 80;
            // 
            // col_name
            // 
            this.col_name.Width = 100;
            // 
            // col_unique
            // 
            this.col_unique.Width = 100;
            // 
            // col_card
            // 
            this.col_card.DisplayIndex = 4;
            this.col_card.Width = 100;
            // 
            // col_type
            // 
            this.col_type.DisplayIndex = 3;
            this.col_type.Width = 100;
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
            this.btnClose.Location = new System.Drawing.Point(438, 139);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 34;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.Transparent;
            this.btnFind.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnFind.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFind.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnFind.ButtonEnter = null;
            this.btnFind.ButtonLeave = null;
            this.btnFind.ButtonText = "#찾기";
            this.btnFind.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFind.ButtonTextColor = System.Drawing.Color.White;
            this.btnFind.ButtonTextSize = 9;
            this.btnFind.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnFind.Location = new System.Drawing.Point(332, 139);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(100, 27);
            this.btnFind.TabIndex = 33;
            this.btnFind.TabStop = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // col_page
            // 
            this.col_page.Text = "ColumnHeader";
            this.col_page.Width = 0;
            // 
            // FindUserFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "# 아이디, 이름, 카드, 지문 등으로 사용자를 찾습니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(498, 65);
            this.ClientSize = new System.Drawing.Size(578, 501);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.cbbFind);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.lblFindContents);
            this.Controls.Add(this.grbOption);
            this.Controls.Add(this.lsvFind);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "FindUserFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FindUserFm";
            this.Load += new System.EventHandler(this.FindUserFm_Load);
            this.Controls.SetChildIndex(this.lsvFind, 0);
            this.Controls.SetChildIndex(this.grbOption, 0);
            this.Controls.SetChildIndex(this.lblFindContents, 0);
            this.Controls.SetChildIndex(this.btnFind, 0);
            this.Controls.SetChildIndex(this.cbbFind, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.grbOption.ResumeLayout(false);
            this.grbOption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnReadCard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFind)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFindContents;
        private System.Windows.Forms.ComboBox cbbFind;
        private System.Windows.Forms.GroupBox grbOption;
        private unis.controls.CheckBoxEx chkFullChar;
        private unis.controls.CheckBoxEx chkUpperLopper;
        private System.Windows.Forms.ComboBox cbbClass;
        private System.Windows.Forms.ListView lsvFind;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private System.Windows.Forms.ColumnHeader col_type;
        private System.Windows.Forms.ColumnHeader col_card;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnFind;
        private controls.PictureBoxEx btnReadCard;
        private System.Windows.Forms.ColumnHeader col_page;
    }
}
namespace unis.presentation.view.blacklist
{
    partial class InfoBlacklistFm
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
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtUnique = new System.Windows.Forms.TextBox();
            this.txtClass = new System.Windows.Forms.TextBox();
            this.cbbAccessGoup = new System.Windows.Forms.ComboBox();
            this.lblID = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblUnique = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblAccessGroup = new System.Windows.Forms.Label();
            this.lblRegDate = new System.Windows.Forms.Label();
            this.dtpRegDate = new System.Windows.Forms.DateTimePicker();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnRelease = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRelease)).BeginInit();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(144, 125);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(178, 21);
            this.txtID.TabIndex = 5;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(144, 152);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(178, 21);
            this.txtName.TabIndex = 5;
            // 
            // txtUnique
            // 
            this.txtUnique.Location = new System.Drawing.Point(144, 179);
            this.txtUnique.Name = "txtUnique";
            this.txtUnique.Size = new System.Drawing.Size(178, 21);
            this.txtUnique.TabIndex = 5;
            // 
            // txtClass
            // 
            this.txtClass.Location = new System.Drawing.Point(144, 206);
            this.txtClass.Name = "txtClass";
            this.txtClass.Size = new System.Drawing.Size(178, 21);
            this.txtClass.TabIndex = 5;
            // 
            // cbbAccessGoup
            // 
            this.cbbAccessGoup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAccessGoup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbAccessGoup.FormattingEnabled = true;
            this.cbbAccessGoup.Location = new System.Drawing.Point(144, 233);
            this.cbbAccessGoup.Name = "cbbAccessGoup";
            this.cbbAccessGoup.Size = new System.Drawing.Size(178, 20);
            this.cbbAccessGoup.TabIndex = 6;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(41, 128);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(47, 12);
            this.lblID.TabIndex = 7;
            this.lblID.Text = "#아이디";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(41, 155);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "#이름";
            // 
            // lblUnique
            // 
            this.lblUnique.AutoSize = true;
            this.lblUnique.Location = new System.Drawing.Point(41, 182);
            this.lblUnique.Name = "lblUnique";
            this.lblUnique.Size = new System.Drawing.Size(59, 12);
            this.lblUnique.TabIndex = 7;
            this.lblUnique.Text = "#사원번호";
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(41, 209);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(35, 12);
            this.lblClass.TabIndex = 7;
            this.lblClass.Text = "#구분";
            // 
            // lblAccessGroup
            // 
            this.lblAccessGroup.AutoSize = true;
            this.lblAccessGroup.Location = new System.Drawing.Point(39, 236);
            this.lblAccessGroup.Name = "lblAccessGroup";
            this.lblAccessGroup.Size = new System.Drawing.Size(59, 12);
            this.lblAccessGroup.TabIndex = 7;
            this.lblAccessGroup.Text = "#출입그룹";
            // 
            // lblRegDate
            // 
            this.lblRegDate.AutoSize = true;
            this.lblRegDate.Location = new System.Drawing.Point(38, 262);
            this.lblRegDate.Name = "lblRegDate";
            this.lblRegDate.Size = new System.Drawing.Size(59, 12);
            this.lblRegDate.TabIndex = 7;
            this.lblRegDate.Text = "#등록일시";
            // 
            // dtpRegDate
            // 
            this.dtpRegDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpRegDate.Enabled = false;
            this.dtpRegDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRegDate.Location = new System.Drawing.Point(144, 259);
            this.dtpRegDate.Name = "dtpRegDate";
            this.dtpRegDate.Size = new System.Drawing.Size(178, 21);
            this.dtpRegDate.TabIndex = 9;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기 ";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(222, 296);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 22;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRelease
            // 
            this.btnRelease.BackColor = System.Drawing.Color.Transparent;
            this.btnRelease.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnRelease.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRelease.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnRelease.ButtonEnter = null;
            this.btnRelease.ButtonLeave = null;
            this.btnRelease.ButtonText = "#블랙리스트 해제";
            this.btnRelease.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRelease.ButtonTextColor = System.Drawing.Color.White;
            this.btnRelease.ButtonTextSize = 9;
            this.btnRelease.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnRelease.Location = new System.Drawing.Point(91, 296);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(125, 27);
            this.btnRelease.TabIndex = 21;
            this.btnRelease.TabStop = false;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // InfoBlacklistFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(283, 65);
            this.ClientSize = new System.Drawing.Size(363, 351);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.dtpRegDate);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.cbbAccessGoup);
            this.Controls.Add(this.txtClass);
            this.Controls.Add(this.txtUnique);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblUnique);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.lblAccessGroup);
            this.Controls.Add(this.lblRegDate);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoBlacklistFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoBlacklistFm";
            this.Controls.SetChildIndex(this.lblRegDate, 0);
            this.Controls.SetChildIndex(this.lblAccessGroup, 0);
            this.Controls.SetChildIndex(this.lblClass, 0);
            this.Controls.SetChildIndex(this.lblUnique, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.lblID, 0);
            this.Controls.SetChildIndex(this.txtUnique, 0);
            this.Controls.SetChildIndex(this.txtClass, 0);
            this.Controls.SetChildIndex(this.cbbAccessGoup, 0);
            this.Controls.SetChildIndex(this.txtID, 0);
            this.Controls.SetChildIndex(this.dtpRegDate, 0);
            this.Controls.SetChildIndex(this.btnRelease, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRelease)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtUnique;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.ComboBox cbbAccessGoup;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblUnique;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblAccessGroup;
        private System.Windows.Forms.Label lblRegDate;
        private System.Windows.Forms.DateTimePicker dtpRegDate;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnRelease;
    }
}
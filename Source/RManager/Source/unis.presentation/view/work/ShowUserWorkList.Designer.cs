namespace unis.presentation.view.work
{
    partial class ShowUserWorkList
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
            this.lsvUsers = new unis.controls.ListViewEx();
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dept = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.picUser = new System.Windows.Forms.PictureBox();
            this.lblPicture = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.ColorButton();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnSave = new unis.controls.ColorButton();
            this.label1 = new System.Windows.Forms.Label();
            this.rdbNone = new System.Windows.Forms.RadioButton();
            this.rdbDept = new System.Windows.Forms.RadioButton();
            this.rdbID = new System.Windows.Forms.RadioButton();
            this.rdbName = new System.Windows.Forms.RadioButton();
            this.rdbUnique = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvUsers
            // 
            this.lsvUsers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_id,
            this.col_name,
            this.col_unique,
            this.col_dept});
            this.lsvUsers.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvUsers.FullRowSelect = true;
            this.lsvUsers.GridLines = true;
            this.lsvUsers.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvUsers.Location = new System.Drawing.Point(8, 60);
            this.lsvUsers.Message = null;
            this.lsvUsers.Name = "lsvUsers";
            this.lsvUsers.Size = new System.Drawing.Size(479, 460);
            this.lsvUsers.SortList = true;
            this.lsvUsers.TabIndex = 0;
            this.lsvUsers.UseCompatibleStateImageBehavior = false;
            this.lsvUsers.View = System.Windows.Forms.View.Details;
            this.lsvUsers.SelectedIndexChanged += new System.EventHandler(this.lsvUsers_SelectedIndexChanged);
            // 
            // col_id
            // 
            this.col_id.Text = "# ID";
            this.col_id.Width = 80;
            // 
            // col_name
            // 
            this.col_name.Text = "# 이름";
            this.col_name.Width = 120;
            // 
            // col_unique
            // 
            this.col_unique.Text = "# 사원번호";
            this.col_unique.Width = 120;
            // 
            // col_dept
            // 
            this.col_dept.Text = "#부서";
            this.col_dept.Width = 133;
            // 
            // picUser
            // 
            this.picUser.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picUser.Location = new System.Drawing.Point(493, 370);
            this.picUser.Name = "picUser";
            this.picUser.Size = new System.Drawing.Size(152, 150);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picUser.TabIndex = 1;
            this.picUser.TabStop = false;
            // 
            // lblPicture
            // 
            this.lblPicture.AutoSize = true;
            this.lblPicture.Location = new System.Drawing.Point(497, 355);
            this.lblPicture.Name = "lblPicture";
            this.lblPicture.Size = new System.Drawing.Size(39, 12);
            this.lblPicture.TabIndex = 2;
            this.lblPicture.Text = "# 사진";
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(506, 66);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(127, 27);
            this.btnClose.TabIndex = 31;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.AccessibleDescription = "";
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonText = "#인쇄";
            this.btnPrint.ButtonTextColor = System.Drawing.Color.White;
            this.btnPrint.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnPrint.Location = new System.Drawing.Point(506, 212);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(127, 27);
            this.btnPrint.TabIndex = 31;
            this.btnPrint.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.AccessibleDescription = "";
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonText = "#저장";
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSave.Location = new System.Drawing.Point(506, 179);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(127, 27);
            this.btnSave.TabIndex = 31;
            this.btnSave.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 12);
            this.label1.TabIndex = 32;
            this.label1.Text = "Group by : ";
            // 
            // rdbNone
            // 
            this.rdbNone.AutoSize = true;
            this.rdbNone.Checked = true;
            this.rdbNone.Location = new System.Drawing.Point(83, 35);
            this.rdbNone.Name = "rdbNone";
            this.rdbNone.Size = new System.Drawing.Size(53, 16);
            this.rdbNone.TabIndex = 33;
            this.rdbNone.TabStop = true;
            this.rdbNone.Text = "None";
            this.rdbNone.UseVisualStyleBackColor = true;
            this.rdbNone.Click += new System.EventHandler(this.rdbGroupBy_Click);
            // 
            // rdbDept
            // 
            this.rdbDept.AutoSize = true;
            this.rdbDept.Location = new System.Drawing.Point(363, 35);
            this.rdbDept.Name = "rdbDept";
            this.rdbDept.Size = new System.Drawing.Size(94, 16);
            this.rdbDept.TabIndex = 33;
            this.rdbDept.Text = "Departments";
            this.rdbDept.UseVisualStyleBackColor = true;
            this.rdbDept.Click += new System.EventHandler(this.rdbGroupBy_Click);
            // 
            // rdbID
            // 
            this.rdbID.AutoSize = true;
            this.rdbID.Location = new System.Drawing.Point(162, 35);
            this.rdbID.Name = "rdbID";
            this.rdbID.Size = new System.Drawing.Size(34, 16);
            this.rdbID.TabIndex = 33;
            this.rdbID.Text = "ID";
            this.rdbID.UseVisualStyleBackColor = true;
            this.rdbID.Click += new System.EventHandler(this.rdbGroupBy_Click);
            // 
            // rdbName
            // 
            this.rdbName.AutoSize = true;
            this.rdbName.Location = new System.Drawing.Point(204, 35);
            this.rdbName.Name = "rdbName";
            this.rdbName.Size = new System.Drawing.Size(57, 16);
            this.rdbName.TabIndex = 33;
            this.rdbName.Text = "Name";
            this.rdbName.UseVisualStyleBackColor = true;
            this.rdbName.Click += new System.EventHandler(this.rdbGroupBy_Click);
            // 
            // rdbUnique
            // 
            this.rdbUnique.AutoSize = true;
            this.rdbUnique.Location = new System.Drawing.Point(270, 35);
            this.rdbUnique.Name = "rdbUnique";
            this.rdbUnique.Size = new System.Drawing.Size(62, 16);
            this.rdbUnique.TabIndex = 33;
            this.rdbUnique.Text = "Unique";
            this.rdbUnique.UseVisualStyleBackColor = true;
            this.rdbUnique.Click += new System.EventHandler(this.rdbGroupBy_Click);
            // 
            // ShowUserWorkList
            // 
            this.Animation = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(656, 529);
            this.Controls.Add(this.rdbUnique);
            this.Controls.Add(this.rdbName);
            this.Controls.Add(this.rdbID);
            this.Controls.Add(this.rdbDept);
            this.Controls.Add(this.rdbNone);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblPicture);
            this.Controls.Add(this.picUser);
            this.Controls.Add(this.lsvUsers);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ShowUserWorkList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "# 근태 결과자";
            this.Controls.SetChildIndex(this.lsvUsers, 0);
            this.Controls.SetChildIndex(this.picUser, 0);
            this.Controls.SetChildIndex(this.lblPicture, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.rdbNone, 0);
            this.Controls.SetChildIndex(this.rdbDept, 0);
            this.Controls.SetChildIndex(this.rdbID, 0);
            this.Controls.SetChildIndex(this.rdbName, 0);
            this.Controls.SetChildIndex(this.rdbUnique, 0);
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvUsers;
        private System.Windows.Forms.PictureBox picUser;
        private System.Windows.Forms.Label lblPicture;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private System.Windows.Forms.ColumnHeader col_dept;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnPrint;
        private controls.ColorButton btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdbNone;
        private System.Windows.Forms.RadioButton rdbDept;
        private System.Windows.Forms.RadioButton rdbID;
        private System.Windows.Forms.RadioButton rdbName;
        private System.Windows.Forms.RadioButton rdbUnique;
    }
}
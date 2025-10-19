namespace unis.presentation.view.map
{
    partial class InfoTerminalMap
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
            this.grbBasic = new System.Windows.Forms.GroupBox();
            this.lblRegDate = new System.Windows.Forms.Label();
            this.lblRemark = new System.Windows.Forms.Label();
            this.lblPlace = new System.Windows.Forms.Label();
            this.lblOffice = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.dtpRegDate = new System.Windows.Forms.DateTimePicker();
            this.cbbOffice = new System.Windows.Forms.ComboBox();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.txtPlace = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.grbFunction = new System.Windows.Forms.GroupBox();
            this.chkSchool = new unis.controls.CheckBoxEx();
            this.chkMeal = new unis.controls.CheckBoxEx();
            this.chkWork = new unis.controls.CheckBoxEx();
            this.grbAntiPassback = new System.Windows.Forms.GroupBox();
            this.lblAreaOut = new System.Windows.Forms.Label();
            this.lblAreaIn = new System.Windows.Forms.Label();
            this.cbbAreaOut = new System.Windows.Forms.ComboBox();
            this.cbbAreaIn = new System.Windows.Forms.ComboBox();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.grbBasic.SuspendLayout();
            this.grbFunction.SuspendLayout();
            this.grbAntiPassback.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // grbBasic
            // 
            this.grbBasic.Controls.Add(this.lblRegDate);
            this.grbBasic.Controls.Add(this.lblRemark);
            this.grbBasic.Controls.Add(this.lblPlace);
            this.grbBasic.Controls.Add(this.lblOffice);
            this.grbBasic.Controls.Add(this.lblName);
            this.grbBasic.Controls.Add(this.lblID);
            this.grbBasic.Controls.Add(this.dtpRegDate);
            this.grbBasic.Controls.Add(this.cbbOffice);
            this.grbBasic.Controls.Add(this.txtRemark);
            this.grbBasic.Controls.Add(this.txtPlace);
            this.grbBasic.Controls.Add(this.txtName);
            this.grbBasic.Controls.Add(this.txtID);
            this.grbBasic.Location = new System.Drawing.Point(12, 33);
            this.grbBasic.Name = "grbBasic";
            this.grbBasic.Size = new System.Drawing.Size(334, 189);
            this.grbBasic.TabIndex = 0;
            this.grbBasic.TabStop = false;
            this.grbBasic.Text = "#기본정보";
            // 
            // lblRegDate
            // 
            this.lblRegDate.AutoSize = true;
            this.lblRegDate.Location = new System.Drawing.Point(16, 161);
            this.lblRegDate.Name = "lblRegDate";
            this.lblRegDate.Size = new System.Drawing.Size(59, 12);
            this.lblRegDate.TabIndex = 3;
            this.lblRegDate.Text = "#등록일시";
            // 
            // lblRemark
            // 
            this.lblRemark.AutoSize = true;
            this.lblRemark.Location = new System.Drawing.Point(16, 130);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(59, 12);
            this.lblRemark.TabIndex = 3;
            this.lblRemark.Text = "#기타사항";
            // 
            // lblPlace
            // 
            this.lblPlace.AutoSize = true;
            this.lblPlace.Location = new System.Drawing.Point(16, 103);
            this.lblPlace.Name = "lblPlace";
            this.lblPlace.Size = new System.Drawing.Size(59, 12);
            this.lblPlace.TabIndex = 3;
            this.lblPlace.Text = "#설치장소";
            // 
            // lblOffice
            // 
            this.lblOffice.AutoSize = true;
            this.lblOffice.Location = new System.Drawing.Point(16, 77);
            this.lblOffice.Name = "lblOffice";
            this.lblOffice.Size = new System.Drawing.Size(47, 12);
            this.lblOffice.TabIndex = 3;
            this.lblOffice.Text = "#사업장";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 50);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "#이름";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(16, 23);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(22, 12);
            this.lblID.TabIndex = 3;
            this.lblID.Text = "#ID";
            // 
            // dtpRegDate
            // 
            this.dtpRegDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpRegDate.Enabled = false;
            this.dtpRegDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRegDate.Location = new System.Drawing.Point(107, 155);
            this.dtpRegDate.Name = "dtpRegDate";
            this.dtpRegDate.ShowUpDown = true;
            this.dtpRegDate.Size = new System.Drawing.Size(215, 21);
            this.dtpRegDate.TabIndex = 2;
            // 
            // cbbOffice
            // 
            this.cbbOffice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbOffice.Enabled = false;
            this.cbbOffice.FormattingEnabled = true;
            this.cbbOffice.Location = new System.Drawing.Point(107, 74);
            this.cbbOffice.Name = "cbbOffice";
            this.cbbOffice.Size = new System.Drawing.Size(215, 20);
            this.cbbOffice.TabIndex = 1;
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(107, 127);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ReadOnly = true;
            this.txtRemark.Size = new System.Drawing.Size(215, 21);
            this.txtRemark.TabIndex = 0;
            // 
            // txtPlace
            // 
            this.txtPlace.Location = new System.Drawing.Point(107, 100);
            this.txtPlace.Name = "txtPlace";
            this.txtPlace.ReadOnly = true;
            this.txtPlace.Size = new System.Drawing.Size(215, 21);
            this.txtPlace.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(107, 47);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(215, 21);
            this.txtName.TabIndex = 0;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(107, 20);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(215, 21);
            this.txtID.TabIndex = 0;
            // 
            // grbFunction
            // 
            this.grbFunction.Controls.Add(this.chkSchool);
            this.grbFunction.Controls.Add(this.chkMeal);
            this.grbFunction.Controls.Add(this.chkWork);
            this.grbFunction.Location = new System.Drawing.Point(12, 228);
            this.grbFunction.Name = "grbFunction";
            this.grbFunction.Size = new System.Drawing.Size(334, 48);
            this.grbFunction.TabIndex = 1;
            this.grbFunction.TabStop = false;
            this.grbFunction.Text = "#기능구분";
            // 
            // chkSchool
            // 
            this.chkSchool.AutoSize = true;
            this.chkSchool.BackColor = System.Drawing.Color.Transparent;
            this.chkSchool.Checked = false;
            this.chkSchool.CheckedImg = null;
            this.chkSchool.CheckText = "#출결관리";
            this.chkSchool.Enabled = false;
            this.chkSchool.Location = new System.Drawing.Point(202, 21);
            this.chkSchool.Name = "chkSchool";
            this.chkSchool.NotCheckedImg = null;
            this.chkSchool.Size = new System.Drawing.Size(81, 18);
            this.chkSchool.TabIndex = 0;
            // 
            // chkMeal
            // 
            this.chkMeal.AutoSize = true;
            this.chkMeal.BackColor = System.Drawing.Color.Transparent;
            this.chkMeal.Checked = false;
            this.chkMeal.CheckedImg = null;
            this.chkMeal.CheckText = "#식수관리";
            this.chkMeal.Enabled = false;
            this.chkMeal.Location = new System.Drawing.Point(110, 21);
            this.chkMeal.Name = "chkMeal";
            this.chkMeal.NotCheckedImg = null;
            this.chkMeal.Size = new System.Drawing.Size(81, 18);
            this.chkMeal.TabIndex = 0;
            // 
            // chkWork
            // 
            this.chkWork.AutoSize = true;
            this.chkWork.BackColor = System.Drawing.Color.Transparent;
            this.chkWork.Checked = false;
            this.chkWork.CheckedImg = null;
            this.chkWork.CheckText = "#근태관리";
            this.chkWork.Enabled = false;
            this.chkWork.Location = new System.Drawing.Point(18, 21);
            this.chkWork.Name = "chkWork";
            this.chkWork.NotCheckedImg = null;
            this.chkWork.Size = new System.Drawing.Size(81, 18);
            this.chkWork.TabIndex = 0;
            // 
            // grbAntiPassback
            // 
            this.grbAntiPassback.Controls.Add(this.lblAreaOut);
            this.grbAntiPassback.Controls.Add(this.lblAreaIn);
            this.grbAntiPassback.Controls.Add(this.cbbAreaOut);
            this.grbAntiPassback.Controls.Add(this.cbbAreaIn);
            this.grbAntiPassback.Location = new System.Drawing.Point(12, 282);
            this.grbAntiPassback.Name = "grbAntiPassback";
            this.grbAntiPassback.Size = new System.Drawing.Size(334, 78);
            this.grbAntiPassback.TabIndex = 2;
            this.grbAntiPassback.TabStop = false;
            this.grbAntiPassback.Text = "#안티패스백";
            // 
            // lblAreaOut
            // 
            this.lblAreaOut.AutoSize = true;
            this.lblAreaOut.Location = new System.Drawing.Point(16, 49);
            this.lblAreaOut.Name = "lblAreaOut";
            this.lblAreaOut.Size = new System.Drawing.Size(59, 12);
            this.lblAreaOut.TabIndex = 3;
            this.lblAreaOut.Text = "#구역출구";
            // 
            // lblAreaIn
            // 
            this.lblAreaIn.AutoSize = true;
            this.lblAreaIn.Location = new System.Drawing.Point(16, 23);
            this.lblAreaIn.Name = "lblAreaIn";
            this.lblAreaIn.Size = new System.Drawing.Size(59, 12);
            this.lblAreaIn.TabIndex = 3;
            this.lblAreaIn.Text = "#구역입구";
            // 
            // cbbAreaOut
            // 
            this.cbbAreaOut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAreaOut.Enabled = false;
            this.cbbAreaOut.FormattingEnabled = true;
            this.cbbAreaOut.Location = new System.Drawing.Point(107, 46);
            this.cbbAreaOut.Name = "cbbAreaOut";
            this.cbbAreaOut.Size = new System.Drawing.Size(215, 20);
            this.cbbAreaOut.TabIndex = 0;
            // 
            // cbbAreaIn
            // 
            this.cbbAreaIn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAreaIn.Enabled = false;
            this.cbbAreaIn.FormattingEnabled = true;
            this.cbbAreaIn.Location = new System.Drawing.Point(107, 20);
            this.cbbAreaIn.Name = "cbbAreaIn";
            this.cbbAreaIn.Size = new System.Drawing.Size(215, 20);
            this.cbbAreaIn.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.Location = new System.Drawing.Point(245, 367);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 15;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // InfoTerminalMap
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(357, 401);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grbAntiPassback);
            this.Controls.Add(this.grbFunction);
            this.Controls.Add(this.grbBasic);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoTerminalMap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoTerminalMap";
            this.Controls.SetChildIndex(this.grbBasic, 0);
            this.Controls.SetChildIndex(this.grbFunction, 0);
            this.Controls.SetChildIndex(this.grbAntiPassback, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.grbBasic.ResumeLayout(false);
            this.grbBasic.PerformLayout();
            this.grbFunction.ResumeLayout(false);
            this.grbFunction.PerformLayout();
            this.grbAntiPassback.ResumeLayout(false);
            this.grbAntiPassback.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbBasic;
        private System.Windows.Forms.DateTimePicker dtpRegDate;
        private System.Windows.Forms.ComboBox cbbOffice;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblOffice;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.GroupBox grbFunction;
        private unis.controls.CheckBoxEx chkSchool;
        private unis.controls.CheckBoxEx chkMeal;
        private unis.controls.CheckBoxEx chkWork;
        private System.Windows.Forms.GroupBox grbAntiPassback;
        private System.Windows.Forms.ComboBox cbbAreaOut;
        private System.Windows.Forms.ComboBox cbbAreaIn;
        private System.Windows.Forms.Label lblRegDate;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.Label lblPlace;
        private System.Windows.Forms.Label lblAreaOut;
        private System.Windows.Forms.Label lblAreaIn;
        private unis.controls.PictureBoxEx btnClose;
    }
}
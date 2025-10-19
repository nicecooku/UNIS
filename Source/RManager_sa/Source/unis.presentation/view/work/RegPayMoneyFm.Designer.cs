namespace unis.presentation.view.work
{
    partial class RegPayMoneyFm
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
            this.grbInputInfo = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.grbPayUnit = new System.Windows.Forms.GroupBox();
            this.rdbPayUnit4 = new System.Windows.Forms.RadioButton();
            this.rdbPayUnit3 = new System.Windows.Forms.RadioButton();
            this.rdbPayUnit2 = new System.Windows.Forms.RadioButton();
            this.rdbPayUnit1 = new System.Windows.Forms.RadioButton();
            this.rdbPayUnit0 = new System.Windows.Forms.RadioButton();
            this.lsvData = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbMoney = new System.Windows.Forms.GroupBox();
            this.lblWorkTime6 = new System.Windows.Forms.Label();
            this.lblWorkTime5 = new System.Windows.Forms.Label();
            this.lblWorkTime4 = new System.Windows.Forms.Label();
            this.lblWorkTime3 = new System.Windows.Forms.Label();
            this.lblWorkTime2 = new System.Windows.Forms.Label();
            this.lblWorkTime1 = new System.Windows.Forms.Label();
            this.txtMoney6 = new unis.controls.TextBoxEx();
            this.txtMoney5 = new unis.controls.TextBoxEx();
            this.txtMoney4 = new unis.controls.TextBoxEx();
            this.txtMoney3 = new unis.controls.TextBoxEx();
            this.txtMoney2 = new unis.controls.TextBoxEx();
            this.txtMoney1 = new unis.controls.TextBoxEx();
            this.btnModify = new unis.controls.ColorButton();
            this.btnRegistry = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.grbInputInfo.SuspendLayout();
            this.grbPayUnit.SuspendLayout();
            this.grbMoney.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbInputInfo
            // 
            this.grbInputInfo.Controls.Add(this.lblName);
            this.grbInputInfo.Controls.Add(this.lblCode);
            this.grbInputInfo.Controls.Add(this.txtName);
            this.grbInputInfo.Controls.Add(this.txtCode);
            this.grbInputInfo.Location = new System.Drawing.Point(43, 130);
            this.grbInputInfo.Name = "grbInputInfo";
            this.grbInputInfo.Size = new System.Drawing.Size(208, 80);
            this.grbInputInfo.TabIndex = 8;
            this.grbInputInfo.TabStop = false;
            this.grbInputInfo.Text = "#입력 정보";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 50);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "#이름";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(15, 23);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "#코드";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(87, 47);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(110, 21);
            this.txtName.TabIndex = 1;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(87, 20);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(110, 21);
            this.txtCode.TabIndex = 0;
            // 
            // grbPayUnit
            // 
            this.grbPayUnit.Controls.Add(this.rdbPayUnit4);
            this.grbPayUnit.Controls.Add(this.rdbPayUnit3);
            this.grbPayUnit.Controls.Add(this.rdbPayUnit2);
            this.grbPayUnit.Controls.Add(this.rdbPayUnit1);
            this.grbPayUnit.Controls.Add(this.rdbPayUnit0);
            this.grbPayUnit.Location = new System.Drawing.Point(257, 130);
            this.grbPayUnit.Name = "grbPayUnit";
            this.grbPayUnit.Size = new System.Drawing.Size(200, 134);
            this.grbPayUnit.TabIndex = 9;
            this.grbPayUnit.TabStop = false;
            this.grbPayUnit.Text = "#지급액 정산 단위";
            // 
            // rdbPayUnit4
            // 
            this.rdbPayUnit4.AutoSize = true;
            this.rdbPayUnit4.Location = new System.Drawing.Point(14, 108);
            this.rdbPayUnit4.Name = "rdbPayUnit4";
            this.rdbPayUnit4.Size = new System.Drawing.Size(69, 16);
            this.rdbPayUnit4.TabIndex = 6;
            this.rdbPayUnit4.TabStop = true;
            this.rdbPayUnit4.Text = "1분 단위";
            this.rdbPayUnit4.UseVisualStyleBackColor = true;
            // 
            // rdbPayUnit3
            // 
            this.rdbPayUnit3.AutoSize = true;
            this.rdbPayUnit3.Location = new System.Drawing.Point(14, 86);
            this.rdbPayUnit3.Name = "rdbPayUnit3";
            this.rdbPayUnit3.Size = new System.Drawing.Size(81, 16);
            this.rdbPayUnit3.TabIndex = 5;
            this.rdbPayUnit3.TabStop = true;
            this.rdbPayUnit3.Text = "#10분 단위";
            this.rdbPayUnit3.UseVisualStyleBackColor = true;
            // 
            // rdbPayUnit2
            // 
            this.rdbPayUnit2.AutoSize = true;
            this.rdbPayUnit2.Location = new System.Drawing.Point(14, 64);
            this.rdbPayUnit2.Name = "rdbPayUnit2";
            this.rdbPayUnit2.Size = new System.Drawing.Size(81, 16);
            this.rdbPayUnit2.TabIndex = 4;
            this.rdbPayUnit2.TabStop = true;
            this.rdbPayUnit2.Text = "#15분 단위";
            this.rdbPayUnit2.UseVisualStyleBackColor = true;
            // 
            // rdbPayUnit1
            // 
            this.rdbPayUnit1.AutoSize = true;
            this.rdbPayUnit1.Location = new System.Drawing.Point(14, 42);
            this.rdbPayUnit1.Name = "rdbPayUnit1";
            this.rdbPayUnit1.Size = new System.Drawing.Size(81, 16);
            this.rdbPayUnit1.TabIndex = 3;
            this.rdbPayUnit1.TabStop = true;
            this.rdbPayUnit1.Text = "#30분 단위";
            this.rdbPayUnit1.UseVisualStyleBackColor = true;
            // 
            // rdbPayUnit0
            // 
            this.rdbPayUnit0.AutoSize = true;
            this.rdbPayUnit0.Checked = true;
            this.rdbPayUnit0.Location = new System.Drawing.Point(14, 20);
            this.rdbPayUnit0.Name = "rdbPayUnit0";
            this.rdbPayUnit0.Size = new System.Drawing.Size(81, 16);
            this.rdbPayUnit0.TabIndex = 2;
            this.rdbPayUnit0.TabStop = true;
            this.rdbPayUnit0.Text = "#시간 단위";
            this.rdbPayUnit0.UseVisualStyleBackColor = true;
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvData.FullRowSelect = true;
            this.lsvData.Location = new System.Drawing.Point(40, 216);
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(211, 242);
            this.lsvData.TabIndex = 10;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // grbMoney
            // 
            this.grbMoney.Controls.Add(this.lblWorkTime6);
            this.grbMoney.Controls.Add(this.lblWorkTime5);
            this.grbMoney.Controls.Add(this.lblWorkTime4);
            this.grbMoney.Controls.Add(this.lblWorkTime3);
            this.grbMoney.Controls.Add(this.lblWorkTime2);
            this.grbMoney.Controls.Add(this.lblWorkTime1);
            this.grbMoney.Controls.Add(this.txtMoney6);
            this.grbMoney.Controls.Add(this.txtMoney5);
            this.grbMoney.Controls.Add(this.txtMoney4);
            this.grbMoney.Controls.Add(this.txtMoney3);
            this.grbMoney.Controls.Add(this.txtMoney2);
            this.grbMoney.Controls.Add(this.txtMoney1);
            this.grbMoney.Location = new System.Drawing.Point(257, 270);
            this.grbMoney.Name = "grbMoney";
            this.grbMoney.Size = new System.Drawing.Size(200, 188);
            this.grbMoney.TabIndex = 11;
            this.grbMoney.TabStop = false;
            this.grbMoney.Text = "#근무시간 별 지급액";
            // 
            // lblWorkTime6
            // 
            this.lblWorkTime6.Location = new System.Drawing.Point(6, 158);
            this.lblWorkTime6.Name = "lblWorkTime6";
            this.lblWorkTime6.Size = new System.Drawing.Size(102, 16);
            this.lblWorkTime6.TabIndex = 1;
            this.lblWorkTime6.Text = "#초과 근무";
            // 
            // lblWorkTime5
            // 
            this.lblWorkTime5.Location = new System.Drawing.Point(6, 131);
            this.lblWorkTime5.Name = "lblWorkTime5";
            this.lblWorkTime5.Size = new System.Drawing.Size(102, 16);
            this.lblWorkTime5.TabIndex = 1;
            this.lblWorkTime5.Text = "#휴일 근무";
            // 
            // lblWorkTime4
            // 
            this.lblWorkTime4.Location = new System.Drawing.Point(6, 104);
            this.lblWorkTime4.Name = "lblWorkTime4";
            this.lblWorkTime4.Size = new System.Drawing.Size(102, 16);
            this.lblWorkTime4.TabIndex = 1;
            this.lblWorkTime4.Text = "#야간 근무";
            // 
            // lblWorkTime3
            // 
            this.lblWorkTime3.Location = new System.Drawing.Point(6, 77);
            this.lblWorkTime3.Name = "lblWorkTime3";
            this.lblWorkTime3.Size = new System.Drawing.Size(102, 16);
            this.lblWorkTime3.TabIndex = 1;
            this.lblWorkTime3.Text = "#연장 근무";
            // 
            // lblWorkTime2
            // 
            this.lblWorkTime2.Location = new System.Drawing.Point(6, 50);
            this.lblWorkTime2.Name = "lblWorkTime2";
            this.lblWorkTime2.Size = new System.Drawing.Size(102, 16);
            this.lblWorkTime2.TabIndex = 1;
            this.lblWorkTime2.Text = "#조기 근무";
            // 
            // lblWorkTime1
            // 
            this.lblWorkTime1.Location = new System.Drawing.Point(6, 23);
            this.lblWorkTime1.Name = "lblWorkTime1";
            this.lblWorkTime1.Size = new System.Drawing.Size(102, 16);
            this.lblWorkTime1.TabIndex = 1;
            this.lblWorkTime1.Text = "#기본 근무";
            // 
            // txtMoney6
            // 
            this.txtMoney6.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMoney6.ExceptChar = null;
            this.txtMoney6.Location = new System.Drawing.Point(114, 155);
            this.txtMoney6.MaxLength = 10;
            this.txtMoney6.Name = "txtMoney6";
            this.txtMoney6.Size = new System.Drawing.Size(78, 21);
            this.txtMoney6.TabIndex = 12;
            this.txtMoney6.Text = "0";
            this.txtMoney6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney6.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMoney6.WaterMarkContensText = "";
            // 
            // txtMoney5
            // 
            this.txtMoney5.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMoney5.ExceptChar = null;
            this.txtMoney5.Location = new System.Drawing.Point(114, 128);
            this.txtMoney5.MaxLength = 10;
            this.txtMoney5.Name = "txtMoney5";
            this.txtMoney5.Size = new System.Drawing.Size(78, 21);
            this.txtMoney5.TabIndex = 11;
            this.txtMoney5.Text = "0";
            this.txtMoney5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney5.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMoney5.WaterMarkContensText = "";
            // 
            // txtMoney4
            // 
            this.txtMoney4.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMoney4.ExceptChar = null;
            this.txtMoney4.Location = new System.Drawing.Point(114, 101);
            this.txtMoney4.MaxLength = 10;
            this.txtMoney4.Name = "txtMoney4";
            this.txtMoney4.Size = new System.Drawing.Size(78, 21);
            this.txtMoney4.TabIndex = 10;
            this.txtMoney4.Text = "0";
            this.txtMoney4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney4.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMoney4.WaterMarkContensText = "";
            // 
            // txtMoney3
            // 
            this.txtMoney3.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMoney3.ExceptChar = null;
            this.txtMoney3.Location = new System.Drawing.Point(114, 74);
            this.txtMoney3.MaxLength = 10;
            this.txtMoney3.Name = "txtMoney3";
            this.txtMoney3.Size = new System.Drawing.Size(78, 21);
            this.txtMoney3.TabIndex = 9;
            this.txtMoney3.Text = "0";
            this.txtMoney3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney3.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMoney3.WaterMarkContensText = "";
            // 
            // txtMoney2
            // 
            this.txtMoney2.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMoney2.ExceptChar = null;
            this.txtMoney2.Location = new System.Drawing.Point(114, 47);
            this.txtMoney2.MaxLength = 10;
            this.txtMoney2.Name = "txtMoney2";
            this.txtMoney2.Size = new System.Drawing.Size(78, 21);
            this.txtMoney2.TabIndex = 8;
            this.txtMoney2.Text = "0";
            this.txtMoney2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney2.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMoney2.WaterMarkContensText = "";
            // 
            // txtMoney1
            // 
            this.txtMoney1.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMoney1.ExceptChar = null;
            this.txtMoney1.Location = new System.Drawing.Point(114, 20);
            this.txtMoney1.MaxLength = 10;
            this.txtMoney1.Name = "txtMoney1";
            this.txtMoney1.Size = new System.Drawing.Size(78, 21);
            this.txtMoney1.TabIndex = 7;
            this.txtMoney1.Text = "0";
            this.txtMoney1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney1.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMoney1.WaterMarkContensText = "";
            // 
            // btnModify
            // 
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnModify.ForeColor = System.Drawing.Color.White;
            this.btnModify.Location = new System.Drawing.Point(205, 478);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 27);
            this.btnModify.TabIndex = 14;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnRegistry
            // 
            this.btnRegistry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegistry.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegistry.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegistry.ButtonText = "#등록";
            this.btnRegistry.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegistry.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnRegistry.ForeColor = System.Drawing.Color.White;
            this.btnRegistry.Location = new System.Drawing.Point(119, 478);
            this.btnRegistry.Name = "btnRegistry";
            this.btnRegistry.Size = new System.Drawing.Size(80, 27);
            this.btnRegistry.TabIndex = 13;
            this.btnRegistry.Click += new System.EventHandler(this.btnRegistry_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(291, 478);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 27);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(377, 478);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 27);
            this.btnClose.TabIndex = 14;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // RegPayMoneyFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "근무 시간별 지급액 및 정산 단위를 설정 합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(417, 65);
            this.ClientSize = new System.Drawing.Size(497, 534);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnRegistry);
            this.Controls.Add(this.grbInputInfo);
            this.Controls.Add(this.grbPayUnit);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.grbMoney);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegPayMoneyFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegPayMoneyFm";
            this.Controls.SetChildIndex(this.grbMoney, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.grbPayUnit, 0);
            this.Controls.SetChildIndex(this.grbInputInfo, 0);
            this.Controls.SetChildIndex(this.btnRegistry, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.grbInputInfo.ResumeLayout(false);
            this.grbInputInfo.PerformLayout();
            this.grbPayUnit.ResumeLayout(false);
            this.grbPayUnit.PerformLayout();
            this.grbMoney.ResumeLayout(false);
            this.grbMoney.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbInputInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.GroupBox grbPayUnit;
        private System.Windows.Forms.RadioButton rdbPayUnit0;
        private System.Windows.Forms.RadioButton rdbPayUnit4;
        private System.Windows.Forms.RadioButton rdbPayUnit3;
        private System.Windows.Forms.RadioButton rdbPayUnit2;
        private System.Windows.Forms.RadioButton rdbPayUnit1;
        private System.Windows.Forms.ListView lsvData;
        private System.Windows.Forms.GroupBox grbMoney;
        private unis.controls.TextBoxEx txtMoney1;
        private unis.controls.TextBoxEx txtMoney2;
        private unis.controls.TextBoxEx txtMoney3;
        private unis.controls.TextBoxEx txtMoney4;
        private System.Windows.Forms.Label lblWorkTime6;
        private System.Windows.Forms.Label lblWorkTime5;
        private System.Windows.Forms.Label lblWorkTime4;
        private System.Windows.Forms.Label lblWorkTime3;
        private System.Windows.Forms.Label lblWorkTime2;
        private System.Windows.Forms.Label lblWorkTime1;
        private unis.controls.TextBoxEx txtMoney6;
        private unis.controls.TextBoxEx txtMoney5;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnModify;
        private unis.controls.ColorButton btnRegistry;
    }
}
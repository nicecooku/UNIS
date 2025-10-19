namespace unis.presentation.view.menu.wiegand
{
    partial class ucWiegandOut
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
            this.lsvData = new unis.controls.ListViewEx();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbInput = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new unis.controls.TextBoxEx();
            this.btnRegist = new unis.controls.ColorButton();
            this.btnModify = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.grbBasic = new System.Windows.Forms.GroupBox();
            this.lblWidthTime = new System.Windows.Forms.Label();
            this.lblInterval = new System.Windows.Forms.Label();
            this.btnWriteToTerminal = new unis.controls.ColorButton();
            this.lblFailData = new System.Windows.Forms.Label();
            this.btnReadFromTerminal = new unis.controls.ColorButton();
            this.lblSiteCode = new System.Windows.Forms.Label();
            this.lblCustomSize = new System.Windows.Forms.Label();
            this.lblOutType = new System.Windows.Forms.Label();
            this.lblSendFail = new System.Windows.Forms.Label();
            this.lblPortStat = new System.Windows.Forms.Label();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.lblBitLen = new System.Windows.Forms.Label();
            this.txtWidhTime = new unis.controls.TextBoxEx();
            this.txtInterval = new unis.controls.TextBoxEx();
            this.txtFailData = new unis.controls.TextBoxEx();
            this.txtSiteCode = new unis.controls.TextBoxEx();
            this.cbbOutType = new System.Windows.Forms.ComboBox();
            this.cbbSendFail = new System.Windows.Forms.ComboBox();
            this.cbbPortStat = new System.Windows.Forms.ComboBox();
            this.cbbCustomSize = new System.Windows.Forms.ComboBox();
            this.cbbBitLen = new System.Windows.Forms.ComboBox();
            this.cbbTerminal = new System.Windows.Forms.ComboBox();
            this.grbSetField = new System.Windows.Forms.GroupBox();
            this.label39 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.grbSetParity = new System.Windows.Forms.GroupBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.grbFieldType = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFieldNone = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.btnFieldEventParity = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.btnFieldOddParity = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.btnFieldFixed1 = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.btnFieldFixed0 = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.btnFieldData = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.btnFieldSiteCode = new unis.presentation.view.menu.wiegand.ucWgSetField();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.lblStauts = new System.Windows.Forms.Label();
            this.grbInput.SuspendLayout();
            this.grbBasic.SuspendLayout();
            this.grbSetField.SuspendLayout();
            this.grbSetParity.SuspendLayout();
            this.grbFieldType.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvData.Location = new System.Drawing.Point(0, 3);
            this.lsvData.Message = null;
            this.lsvData.MultiSelect = false;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(233, 143);
            this.lsvData.SortList = false;
            this.lsvData.TabIndex = 0;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Width = 71;
            // 
            // col_name
            // 
            this.col_name.Width = 145;
            // 
            // grbInput
            // 
            this.grbInput.Controls.Add(this.lblName);
            this.grbInput.Controls.Add(this.lblCode);
            this.grbInput.Controls.Add(this.txtName);
            this.grbInput.Controls.Add(this.txtCode);
            this.grbInput.Location = new System.Drawing.Point(3, 152);
            this.grbInput.Name = "grbInput";
            this.grbInput.Size = new System.Drawing.Size(230, 85);
            this.grbInput.TabIndex = 0;
            this.grbInput.TabStop = false;
            this.grbInput.Text = "Input info";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(6, 50);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(43, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "#name";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(6, 23);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(39, 12);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "#code";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(103, 47);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(114, 21);
            this.txtName.TabIndex = 2;
            // 
            // txtCode
            // 
            this.txtCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtCode.ExceptChar = null;
            this.txtCode.Location = new System.Drawing.Point(103, 20);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(114, 21);
            this.txtCode.TabIndex = 1;
            this.txtCode.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtCode.WaterMarkContensText = "";
            // 
            // btnRegist
            // 
            this.btnRegist.AccessibleDescription = "";
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonText = "#regist";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegist.Location = new System.Drawing.Point(3, 243);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(70, 27);
            this.btnRegist.TabIndex = 3;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // btnModify
            // 
            this.btnModify.AccessibleDescription = "";
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#modify";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnModify.Location = new System.Drawing.Point(79, 243);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(70, 27);
            this.btnModify.TabIndex = 4;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#delete";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(155, 243);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 27);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // grbBasic
            // 
            this.grbBasic.Controls.Add(this.lblWidthTime);
            this.grbBasic.Controls.Add(this.lblInterval);
            this.grbBasic.Controls.Add(this.btnWriteToTerminal);
            this.grbBasic.Controls.Add(this.lblFailData);
            this.grbBasic.Controls.Add(this.btnReadFromTerminal);
            this.grbBasic.Controls.Add(this.lblSiteCode);
            this.grbBasic.Controls.Add(this.lblCustomSize);
            this.grbBasic.Controls.Add(this.lblOutType);
            this.grbBasic.Controls.Add(this.lblSendFail);
            this.grbBasic.Controls.Add(this.lblPortStat);
            this.grbBasic.Controls.Add(this.lblTerminal);
            this.grbBasic.Controls.Add(this.lblBitLen);
            this.grbBasic.Controls.Add(this.txtWidhTime);
            this.grbBasic.Controls.Add(this.txtInterval);
            this.grbBasic.Controls.Add(this.txtFailData);
            this.grbBasic.Controls.Add(this.txtSiteCode);
            this.grbBasic.Controls.Add(this.cbbOutType);
            this.grbBasic.Controls.Add(this.cbbSendFail);
            this.grbBasic.Controls.Add(this.cbbPortStat);
            this.grbBasic.Controls.Add(this.cbbCustomSize);
            this.grbBasic.Controls.Add(this.cbbBitLen);
            this.grbBasic.Controls.Add(this.cbbTerminal);
            this.grbBasic.Location = new System.Drawing.Point(241, 3);
            this.grbBasic.Name = "grbBasic";
            this.grbBasic.Size = new System.Drawing.Size(567, 190);
            this.grbBasic.TabIndex = 70;
            this.grbBasic.TabStop = false;
            this.grbBasic.Text = "Basic info";
            // 
            // lblWidthTime
            // 
            this.lblWidthTime.AutoSize = true;
            this.lblWidthTime.Location = new System.Drawing.Point(341, 162);
            this.lblWidthTime.Name = "lblWidthTime";
            this.lblWidthTime.Size = new System.Drawing.Size(92, 12);
            this.lblWidthTime.TabIndex = 2;
            this.lblWidthTime.Text = "Width Time(us)";
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(341, 136);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(103, 12);
            this.lblInterval.TabIndex = 2;
            this.lblInterval.Text = "Intervar Time(us)";
            // 
            // btnWriteToTerminal
            // 
            this.btnWriteToTerminal.AccessibleDescription = "";
            this.btnWriteToTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnWriteToTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnWriteToTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnWriteToTerminal.ButtonText = "#Write";
            this.btnWriteToTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnWriteToTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnWriteToTerminal.Location = new System.Drawing.Point(430, 18);
            this.btnWriteToTerminal.Name = "btnWriteToTerminal";
            this.btnWriteToTerminal.Size = new System.Drawing.Size(115, 24);
            this.btnWriteToTerminal.TabIndex = 69;
            this.btnWriteToTerminal.Click += new System.EventHandler(this.btnWriteToTerminal_Click);
            // 
            // lblFailData
            // 
            this.lblFailData.AutoSize = true;
            this.lblFailData.Location = new System.Drawing.Point(341, 110);
            this.lblFailData.Name = "lblFailData";
            this.lblFailData.Size = new System.Drawing.Size(54, 12);
            this.lblFailData.TabIndex = 2;
            this.lblFailData.Text = "Fail Data";
            // 
            // btnReadFromTerminal
            // 
            this.btnReadFromTerminal.AccessibleDescription = "";
            this.btnReadFromTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReadFromTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReadFromTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnReadFromTerminal.ButtonText = "#Read";
            this.btnReadFromTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnReadFromTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnReadFromTerminal.Location = new System.Drawing.Point(309, 18);
            this.btnReadFromTerminal.Name = "btnReadFromTerminal";
            this.btnReadFromTerminal.Size = new System.Drawing.Size(115, 24);
            this.btnReadFromTerminal.TabIndex = 69;
            this.btnReadFromTerminal.Click += new System.EventHandler(this.btnReadFromTerminal_Click);
            // 
            // lblSiteCode
            // 
            this.lblSiteCode.AutoSize = true;
            this.lblSiteCode.Location = new System.Drawing.Point(341, 84);
            this.lblSiteCode.Name = "lblSiteCode";
            this.lblSiteCode.Size = new System.Drawing.Size(60, 12);
            this.lblSiteCode.TabIndex = 2;
            this.lblSiteCode.Text = "Site Code";
            // 
            // lblCustomSize
            // 
            this.lblCustomSize.AutoSize = true;
            this.lblCustomSize.Location = new System.Drawing.Point(341, 58);
            this.lblCustomSize.Name = "lblCustomSize";
            this.lblCustomSize.Size = new System.Drawing.Size(78, 12);
            this.lblCustomSize.TabIndex = 2;
            this.lblCustomSize.Text = "Custom Size";
            // 
            // lblOutType
            // 
            this.lblOutType.AutoSize = true;
            this.lblOutType.Location = new System.Drawing.Point(27, 136);
            this.lblOutType.Name = "lblOutType";
            this.lblOutType.Size = new System.Drawing.Size(74, 12);
            this.lblOutType.TabIndex = 2;
            this.lblOutType.Text = "Output Type";
            // 
            // lblSendFail
            // 
            this.lblSendFail.AutoSize = true;
            this.lblSendFail.Location = new System.Drawing.Point(27, 110);
            this.lblSendFail.Name = "lblSendFail";
            this.lblSendFail.Size = new System.Drawing.Size(58, 12);
            this.lblSendFail.TabIndex = 2;
            this.lblSendFail.Text = "Send Fail";
            // 
            // lblPortStat
            // 
            this.lblPortStat.AutoSize = true;
            this.lblPortStat.Location = new System.Drawing.Point(27, 84);
            this.lblPortStat.Name = "lblPortStat";
            this.lblPortStat.Size = new System.Drawing.Size(59, 12);
            this.lblPortStat.TabIndex = 2;
            this.lblPortStat.Text = "Port State";
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(27, 24);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.Size = new System.Drawing.Size(55, 12);
            this.lblTerminal.TabIndex = 2;
            this.lblTerminal.Text = "Terminal";
            // 
            // lblBitLen
            // 
            this.lblBitLen.AutoSize = true;
            this.lblBitLen.Location = new System.Drawing.Point(27, 58);
            this.lblBitLen.Name = "lblBitLen";
            this.lblBitLen.Size = new System.Drawing.Size(61, 12);
            this.lblBitLen.TabIndex = 2;
            this.lblBitLen.Text = "Bit Length";
            // 
            // txtWidhTime
            // 
            this.txtWidhTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtWidhTime.ExceptChar = null;
            this.txtWidhTime.Location = new System.Drawing.Point(457, 158);
            this.txtWidhTime.Name = "txtWidhTime";
            this.txtWidhTime.Size = new System.Drawing.Size(86, 21);
            this.txtWidhTime.TabIndex = 15;
            this.txtWidhTime.Text = "0";
            this.txtWidhTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtWidhTime.WaterMarkContensText = "";
            // 
            // txtInterval
            // 
            this.txtInterval.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtInterval.ExceptChar = null;
            this.txtInterval.Location = new System.Drawing.Point(457, 132);
            this.txtInterval.Name = "txtInterval";
            this.txtInterval.Size = new System.Drawing.Size(86, 21);
            this.txtInterval.TabIndex = 14;
            this.txtInterval.Text = "0";
            this.txtInterval.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtInterval.WaterMarkContensText = "";
            // 
            // txtFailData
            // 
            this.txtFailData.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtFailData.ExceptChar = null;
            this.txtFailData.Location = new System.Drawing.Point(457, 106);
            this.txtFailData.Name = "txtFailData";
            this.txtFailData.Size = new System.Drawing.Size(86, 21);
            this.txtFailData.TabIndex = 13;
            this.txtFailData.Text = "0";
            this.txtFailData.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFailData.WaterMarkContensText = "";
            // 
            // txtSiteCode
            // 
            this.txtSiteCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtSiteCode.ExceptChar = null;
            this.txtSiteCode.Location = new System.Drawing.Point(457, 80);
            this.txtSiteCode.Name = "txtSiteCode";
            this.txtSiteCode.Size = new System.Drawing.Size(86, 21);
            this.txtSiteCode.TabIndex = 12;
            this.txtSiteCode.Text = "0";
            this.txtSiteCode.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtSiteCode.WaterMarkContensText = "";
            // 
            // cbbOutType
            // 
            this.cbbOutType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbOutType.FormattingEnabled = true;
            this.cbbOutType.Items.AddRange(new object[] {
            "UserID",
            "Card Serial",
            "UniqueID"});
            this.cbbOutType.Location = new System.Drawing.Point(150, 132);
            this.cbbOutType.Name = "cbbOutType";
            this.cbbOutType.Size = new System.Drawing.Size(137, 20);
            this.cbbOutType.TabIndex = 10;
            // 
            // cbbSendFail
            // 
            this.cbbSendFail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSendFail.FormattingEnabled = true;
            this.cbbSendFail.Items.AddRange(new object[] {
            "Not Anything",
            "Send Fail Data",
            "Invert Parity",
            "Card Serial"});
            this.cbbSendFail.Location = new System.Drawing.Point(150, 106);
            this.cbbSendFail.Name = "cbbSendFail";
            this.cbbSendFail.Size = new System.Drawing.Size(137, 20);
            this.cbbSendFail.TabIndex = 9;
            // 
            // cbbPortStat
            // 
            this.cbbPortStat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPortStat.FormattingEnabled = true;
            this.cbbPortStat.Items.AddRange(new object[] {
            "Active Low",
            "Active High"});
            this.cbbPortStat.Location = new System.Drawing.Point(150, 80);
            this.cbbPortStat.Name = "cbbPortStat";
            this.cbbPortStat.Size = new System.Drawing.Size(137, 20);
            this.cbbPortStat.TabIndex = 8;
            // 
            // cbbCustomSize
            // 
            this.cbbCustomSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCustomSize.FormattingEnabled = true;
            this.cbbCustomSize.Location = new System.Drawing.Point(457, 54);
            this.cbbCustomSize.Name = "cbbCustomSize";
            this.cbbCustomSize.Size = new System.Drawing.Size(86, 20);
            this.cbbCustomSize.TabIndex = 11;
            this.cbbCustomSize.SelectedIndexChanged += new System.EventHandler(this.cbbCustomSize_SelectedIndexChanged);
            // 
            // cbbBitLen
            // 
            this.cbbBitLen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBitLen.FormattingEnabled = true;
            this.cbbBitLen.Items.AddRange(new object[] {
            "Unused",
            "St. 26bit",
            "St. 34bit",
            "Customize"});
            this.cbbBitLen.Location = new System.Drawing.Point(150, 54);
            this.cbbBitLen.Name = "cbbBitLen";
            this.cbbBitLen.Size = new System.Drawing.Size(137, 20);
            this.cbbBitLen.TabIndex = 7;
            this.cbbBitLen.SelectedIndexChanged += new System.EventHandler(this.cbbBitLen_SelectedIndexChanged);
            // 
            // cbbTerminal
            // 
            this.cbbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTerminal.FormattingEnabled = true;
            this.cbbTerminal.Location = new System.Drawing.Point(150, 20);
            this.cbbTerminal.Name = "cbbTerminal";
            this.cbbTerminal.Size = new System.Drawing.Size(147, 20);
            this.cbbTerminal.Sorted = true;
            this.cbbTerminal.TabIndex = 6;
            // 
            // grbSetField
            // 
            this.grbSetField.Controls.Add(this.label39);
            this.grbSetField.Controls.Add(this.label20);
            this.grbSetField.Controls.Add(this.label38);
            this.grbSetField.Controls.Add(this.label19);
            this.grbSetField.Controls.Add(this.label37);
            this.grbSetField.Controls.Add(this.label36);
            this.grbSetField.Controls.Add(this.label18);
            this.grbSetField.Controls.Add(this.label35);
            this.grbSetField.Controls.Add(this.label17);
            this.grbSetField.Controls.Add(this.label34);
            this.grbSetField.Controls.Add(this.label16);
            this.grbSetField.Controls.Add(this.label33);
            this.grbSetField.Controls.Add(this.label15);
            this.grbSetField.Controls.Add(this.label32);
            this.grbSetField.Controls.Add(this.label14);
            this.grbSetField.Controls.Add(this.label13);
            this.grbSetField.Location = new System.Drawing.Point(241, 199);
            this.grbSetField.Name = "grbSetField";
            this.grbSetField.Size = new System.Drawing.Size(428, 196);
            this.grbSetField.TabIndex = 72;
            this.grbSetField.TabStop = false;
            this.grbSetField.Text = "Set Field";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(402, 170);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(23, 12);
            this.label39.TabIndex = 0;
            this.label39.Text = "128";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(7, 170);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(23, 12);
            this.label20.TabIndex = 0;
            this.label20.Text = "113";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(402, 149);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(23, 12);
            this.label38.TabIndex = 0;
            this.label38.Text = "112";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(7, 149);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(17, 12);
            this.label19.TabIndex = 0;
            this.label19.Text = "97";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(402, 128);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(17, 12);
            this.label37.TabIndex = 0;
            this.label37.Text = "96";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(402, 107);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(17, 12);
            this.label36.TabIndex = 0;
            this.label36.Text = "80";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(7, 128);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(17, 12);
            this.label18.TabIndex = 0;
            this.label18.Text = "81";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(402, 86);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(17, 12);
            this.label35.TabIndex = 0;
            this.label35.Text = "64";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(7, 107);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(17, 12);
            this.label17.TabIndex = 0;
            this.label17.Text = "65";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(402, 65);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(17, 12);
            this.label34.TabIndex = 0;
            this.label34.Text = "48";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(7, 86);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(17, 12);
            this.label16.TabIndex = 0;
            this.label16.Text = "49";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(402, 44);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(17, 12);
            this.label33.TabIndex = 0;
            this.label33.Text = "32";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(7, 65);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(17, 12);
            this.label15.TabIndex = 0;
            this.label15.Text = "33";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(402, 23);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(17, 12);
            this.label32.TabIndex = 0;
            this.label32.Text = "16";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(7, 44);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(17, 12);
            this.label14.TabIndex = 0;
            this.label14.Text = "17";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(7, 23);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(11, 12);
            this.label13.TabIndex = 0;
            this.label13.Text = "1";
            // 
            // grbSetParity
            // 
            this.grbSetParity.Controls.Add(this.label31);
            this.grbSetParity.Controls.Add(this.label23);
            this.grbSetParity.Controls.Add(this.label30);
            this.grbSetParity.Controls.Add(this.label22);
            this.grbSetParity.Controls.Add(this.label29);
            this.grbSetParity.Controls.Add(this.label2);
            this.grbSetParity.Controls.Add(this.label28);
            this.grbSetParity.Controls.Add(this.label21);
            this.grbSetParity.Controls.Add(this.label27);
            this.grbSetParity.Controls.Add(this.label8);
            this.grbSetParity.Controls.Add(this.label26);
            this.grbSetParity.Controls.Add(this.label11);
            this.grbSetParity.Controls.Add(this.label25);
            this.grbSetParity.Controls.Add(this.label9);
            this.grbSetParity.Controls.Add(this.label24);
            this.grbSetParity.Controls.Add(this.label10);
            this.grbSetParity.Location = new System.Drawing.Point(241, 401);
            this.grbSetParity.Name = "grbSetParity";
            this.grbSetParity.Size = new System.Drawing.Size(428, 196);
            this.grbSetParity.TabIndex = 72;
            this.grbSetParity.TabStop = false;
            this.grbSetParity.Text = "Set Parity";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(402, 169);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(23, 12);
            this.label31.TabIndex = 0;
            this.label31.Text = "128";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(7, 169);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(23, 12);
            this.label23.TabIndex = 0;
            this.label23.Text = "113";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(402, 148);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(23, 12);
            this.label30.TabIndex = 0;
            this.label30.Text = "112";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(7, 148);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(17, 12);
            this.label22.TabIndex = 0;
            this.label22.Text = "97";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(402, 22);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(17, 12);
            this.label29.TabIndex = 0;
            this.label29.Text = "16";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "1";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(402, 127);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(17, 12);
            this.label28.TabIndex = 0;
            this.label28.Text = "96";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(7, 127);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(17, 12);
            this.label21.TabIndex = 0;
            this.label21.Text = "81";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(402, 43);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(17, 12);
            this.label27.TabIndex = 0;
            this.label27.Text = "32";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(17, 12);
            this.label8.TabIndex = 0;
            this.label8.Text = "17";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(402, 106);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(17, 12);
            this.label26.TabIndex = 0;
            this.label26.Text = "80";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(7, 106);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(17, 12);
            this.label11.TabIndex = 0;
            this.label11.Text = "65";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(402, 64);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(17, 12);
            this.label25.TabIndex = 0;
            this.label25.Text = "48";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 64);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(17, 12);
            this.label9.TabIndex = 0;
            this.label9.Text = "33";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(402, 85);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(17, 12);
            this.label24.TabIndex = 0;
            this.label24.Text = "64";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(7, 85);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(17, 12);
            this.label10.TabIndex = 0;
            this.label10.Text = "49";
            // 
            // grbFieldType
            // 
            this.grbFieldType.Controls.Add(this.label1);
            this.grbFieldType.Controls.Add(this.label12);
            this.grbFieldType.Controls.Add(this.label7);
            this.grbFieldType.Controls.Add(this.label6);
            this.grbFieldType.Controls.Add(this.label5);
            this.grbFieldType.Controls.Add(this.label4);
            this.grbFieldType.Controls.Add(this.label3);
            this.grbFieldType.Controls.Add(this.btnFieldNone);
            this.grbFieldType.Controls.Add(this.btnFieldEventParity);
            this.grbFieldType.Controls.Add(this.btnFieldOddParity);
            this.grbFieldType.Controls.Add(this.btnFieldFixed1);
            this.grbFieldType.Controls.Add(this.btnFieldFixed0);
            this.grbFieldType.Controls.Add(this.btnFieldData);
            this.grbFieldType.Controls.Add(this.btnFieldSiteCode);
            this.grbFieldType.Location = new System.Drawing.Point(675, 199);
            this.grbFieldType.Name = "grbFieldType";
            this.grbFieldType.Size = new System.Drawing.Size(133, 196);
            this.grbFieldType.TabIndex = 73;
            this.grbFieldType.TabStop = false;
            this.grbFieldType.Text = "Field Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 162);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "Point";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(34, 139);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(72, 12);
            this.label12.TabIndex = 1;
            this.label12.Text = "Event Parity";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(34, 116);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 12);
            this.label7.TabIndex = 1;
            this.label7.Text = "Odd Parity";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(34, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 12);
            this.label6.TabIndex = 1;
            this.label6.Text = "Fixed 1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 12);
            this.label5.TabIndex = 1;
            this.label5.Text = "Fixed 0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 12);
            this.label4.TabIndex = 1;
            this.label4.Text = "Data(ID)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "Site Code";
            // 
            // btnFieldNone
            // 
            this.btnFieldNone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnFieldNone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFieldNone.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldNone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldNone.FieldIndex = 0;
            this.btnFieldNone.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.None;
            this.btnFieldNone.IsChecked = false;
            this.btnFieldNone.IsSelected = false;
            this.btnFieldNone.Location = new System.Drawing.Point(10, 160);
            this.btnFieldNone.Name = "btnFieldNone";
            this.btnFieldNone.ParityBuff = null;
            this.btnFieldNone.Size = new System.Drawing.Size(17, 17);
            this.btnFieldNone.TabIndex = 0;
            this.btnFieldNone.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // btnFieldEventParity
            // 
            this.btnFieldEventParity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(185)))), ((int)(((byte)(255)))));
            this.btnFieldEventParity.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldEventParity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldEventParity.FieldIndex = 0;
            this.btnFieldEventParity.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.EventParity;
            this.btnFieldEventParity.IsChecked = false;
            this.btnFieldEventParity.IsSelected = false;
            this.btnFieldEventParity.Location = new System.Drawing.Point(10, 137);
            this.btnFieldEventParity.Name = "btnFieldEventParity";
            this.btnFieldEventParity.ParityBuff = null;
            this.btnFieldEventParity.Size = new System.Drawing.Size(17, 17);
            this.btnFieldEventParity.TabIndex = 0;
            this.btnFieldEventParity.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // btnFieldOddParity
            // 
            this.btnFieldOddParity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(255)))), ((int)(((byte)(185)))));
            this.btnFieldOddParity.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldOddParity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldOddParity.FieldIndex = 0;
            this.btnFieldOddParity.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.OddParity;
            this.btnFieldOddParity.IsChecked = false;
            this.btnFieldOddParity.IsSelected = false;
            this.btnFieldOddParity.Location = new System.Drawing.Point(10, 114);
            this.btnFieldOddParity.Name = "btnFieldOddParity";
            this.btnFieldOddParity.ParityBuff = null;
            this.btnFieldOddParity.Size = new System.Drawing.Size(17, 17);
            this.btnFieldOddParity.TabIndex = 0;
            this.btnFieldOddParity.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // btnFieldFixed1
            // 
            this.btnFieldFixed1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnFieldFixed1.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldFixed1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldFixed1.FieldIndex = 0;
            this.btnFieldFixed1.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.Fixed1;
            this.btnFieldFixed1.IsChecked = false;
            this.btnFieldFixed1.IsSelected = false;
            this.btnFieldFixed1.Location = new System.Drawing.Point(10, 91);
            this.btnFieldFixed1.Name = "btnFieldFixed1";
            this.btnFieldFixed1.ParityBuff = null;
            this.btnFieldFixed1.Size = new System.Drawing.Size(17, 17);
            this.btnFieldFixed1.TabIndex = 0;
            this.btnFieldFixed1.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // btnFieldFixed0
            // 
            this.btnFieldFixed0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnFieldFixed0.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldFixed0.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldFixed0.FieldIndex = 0;
            this.btnFieldFixed0.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.Fixed0;
            this.btnFieldFixed0.IsChecked = false;
            this.btnFieldFixed0.IsSelected = false;
            this.btnFieldFixed0.Location = new System.Drawing.Point(10, 68);
            this.btnFieldFixed0.Name = "btnFieldFixed0";
            this.btnFieldFixed0.ParityBuff = null;
            this.btnFieldFixed0.Size = new System.Drawing.Size(17, 17);
            this.btnFieldFixed0.TabIndex = 0;
            this.btnFieldFixed0.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // btnFieldData
            // 
            this.btnFieldData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnFieldData.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldData.FieldIndex = 0;
            this.btnFieldData.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.Data;
            this.btnFieldData.IsChecked = false;
            this.btnFieldData.IsSelected = false;
            this.btnFieldData.Location = new System.Drawing.Point(10, 45);
            this.btnFieldData.Name = "btnFieldData";
            this.btnFieldData.ParityBuff = null;
            this.btnFieldData.Size = new System.Drawing.Size(17, 17);
            this.btnFieldData.TabIndex = 0;
            this.btnFieldData.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // btnFieldSiteCode
            // 
            this.btnFieldSiteCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnFieldSiteCode.ClassType = unis.presentation.view.menu.wiegand.ucWgSetField.WgClassType.Field;
            this.btnFieldSiteCode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFieldSiteCode.FieldIndex = 0;
            this.btnFieldSiteCode.FieldType = unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType.SiteCode;
            this.btnFieldSiteCode.IsChecked = false;
            this.btnFieldSiteCode.IsSelected = false;
            this.btnFieldSiteCode.Location = new System.Drawing.Point(10, 22);
            this.btnFieldSiteCode.Name = "btnFieldSiteCode";
            this.btnFieldSiteCode.ParityBuff = null;
            this.btnFieldSiteCode.Size = new System.Drawing.Size(17, 17);
            this.btnFieldSiteCode.TabIndex = 0;
            this.btnFieldSiteCode.Click += new System.EventHandler(this.btnFieldItemMenu_Click);
            // 
            // timer_event
            // 
            this.timer_event.Interval = 10000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // lblStauts
            // 
            this.lblStauts.AutoSize = true;
            this.lblStauts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStauts.Location = new System.Drawing.Point(0, 611);
            this.lblStauts.Name = "lblStauts";
            this.lblStauts.Size = new System.Drawing.Size(41, 12);
            this.lblStauts.TabIndex = 74;
            this.lblStauts.Text = "Ready";
            // 
            // ucWiegandOut
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.Controls.Add(this.lblStauts);
            this.Controls.Add(this.grbFieldType);
            this.Controls.Add(this.grbSetParity);
            this.Controls.Add(this.grbSetField);
            this.Controls.Add(this.grbBasic);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.grbInput);
            this.Controls.Add(this.lsvData);
            this.Name = "ucWiegandOut";
            this.Size = new System.Drawing.Size(821, 623);
            this.Load += new System.EventHandler(this.ucWiegandOut_Load);
            this.grbInput.ResumeLayout(false);
            this.grbInput.PerformLayout();
            this.grbBasic.ResumeLayout(false);
            this.grbBasic.PerformLayout();
            this.grbSetField.ResumeLayout(false);
            this.grbSetField.PerformLayout();
            this.grbSetParity.ResumeLayout(false);
            this.grbSetParity.PerformLayout();
            this.grbFieldType.ResumeLayout(false);
            this.grbFieldType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.ListViewEx lsvData;
        private System.Windows.Forms.GroupBox grbInput;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtName;
        private unis.controls.TextBoxEx txtCode;
        private controls.ColorButton btnRegist;
        private controls.ColorButton btnModify;
        private controls.ColorButton btnDelete;
        private System.Windows.Forms.GroupBox grbBasic;
        private System.Windows.Forms.Label lblWidthTime;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.Label lblFailData;
        private System.Windows.Forms.Label lblSiteCode;
        private System.Windows.Forms.Label lblCustomSize;
        private System.Windows.Forms.Label lblOutType;
        private System.Windows.Forms.Label lblSendFail;
        private System.Windows.Forms.Label lblPortStat;
        private System.Windows.Forms.Label lblBitLen;
        private controls.TextBoxEx txtWidhTime;
        private controls.TextBoxEx txtInterval;
        private controls.TextBoxEx txtFailData;
        private controls.TextBoxEx txtSiteCode;
        private System.Windows.Forms.ComboBox cbbOutType;
        private System.Windows.Forms.ComboBox cbbSendFail;
        private System.Windows.Forms.ComboBox cbbPortStat;
        private System.Windows.Forms.ComboBox cbbCustomSize;
        private System.Windows.Forms.ComboBox cbbBitLen;
        private System.Windows.Forms.ComboBox cbbTerminal;
        private controls.ColorButton btnWriteToTerminal;
        private controls.ColorButton btnReadFromTerminal;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.GroupBox grbSetField;
        private ucWgSetField btnFieldSiteCode;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.GroupBox grbSetParity;
        private System.Windows.Forms.GroupBox grbFieldType;
        private ucWgSetField btnFieldEventParity;
        private ucWgSetField btnFieldOddParity;
        private ucWgSetField btnFieldFixed1;
        private ucWgSetField btnFieldFixed0;
        private ucWgSetField btnFieldData;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Timer timer_event;
        private System.Windows.Forms.Label lblStauts;
        private ucWgSetField btnFieldNone;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
    }
}

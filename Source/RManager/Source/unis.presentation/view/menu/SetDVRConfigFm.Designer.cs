namespace unis.presentation.view.menu
{
    partial class SetDVRConfigFm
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
            this.lsvDVR = new System.Windows.Forms.ListView();
            this.col_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_IpAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_PortNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_LogID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_LogPwd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_PlayTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblPreTime = new System.Windows.Forms.Label();
            this.lblPwd = new System.Windows.Forms.Label();
            this.lblLoginID = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.txtPrevTime = new System.Windows.Forms.NumericUpDown();
            this.txtDvrPwd = new System.Windows.Forms.TextBox();
            this.txtDvrLogID = new unis.controls.TextBoxEx();
            this.txtDvrPort = new unis.controls.TextBoxEx();
            this.txtDvrIP = new System.Windows.Forms.TextBox();
            this.cbbDvrID = new System.Windows.Forms.ComboBox();
            this.btnModify = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnAdd = new unis.controls.ColorButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrevTime)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvDVR
            // 
            this.lsvDVR.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_No,
            this.col_IpAddress,
            this.col_PortNo,
            this.col_LogID,
            this.col_LogPwd,
            this.col_PlayTime});
            this.lsvDVR.FullRowSelect = true;
            this.lsvDVR.Location = new System.Drawing.Point(12, 37);
            this.lsvDVR.Name = "lsvDVR";
            this.lsvDVR.Size = new System.Drawing.Size(569, 221);
            this.lsvDVR.TabIndex = 0;
            this.lsvDVR.UseCompatibleStateImageBehavior = false;
            this.lsvDVR.View = System.Windows.Forms.View.Details;
            this.lsvDVR.SelectedIndexChanged += new System.EventHandler(this.lsvDVR_SelectedIndexChanged);
            // 
            // col_No
            // 
            this.col_No.Width = 80;
            // 
            // col_IpAddress
            // 
            this.col_IpAddress.Width = 80;
            // 
            // col_PortNo
            // 
            this.col_PortNo.Width = 80;
            // 
            // col_LogID
            // 
            this.col_LogID.Width = 80;
            // 
            // col_LogPwd
            // 
            this.col_LogPwd.Width = 80;
            // 
            // col_PlayTime
            // 
            this.col_PlayTime.Width = 80;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.lblPreTime);
            this.panel1.Controls.Add(this.lblPwd);
            this.panel1.Controls.Add(this.lblLoginID);
            this.panel1.Controls.Add(this.lblPort);
            this.panel1.Controls.Add(this.lblIP);
            this.panel1.Controls.Add(this.lblID);
            this.panel1.Controls.Add(this.txtPrevTime);
            this.panel1.Controls.Add(this.txtDvrPwd);
            this.panel1.Controls.Add(this.txtDvrLogID);
            this.panel1.Controls.Add(this.txtDvrPort);
            this.panel1.Controls.Add(this.txtDvrIP);
            this.panel1.Controls.Add(this.cbbDvrID);
            this.panel1.Location = new System.Drawing.Point(12, 264);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(479, 185);
            this.panel1.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(309, 156);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 12);
            this.label7.TabIndex = 5;
            this.label7.Text = "(0~1800 sec)";
            // 
            // lblPreTime
            // 
            this.lblPreTime.AutoSize = true;
            this.lblPreTime.Location = new System.Drawing.Point(13, 152);
            this.lblPreTime.Name = "lblPreTime";
            this.lblPreTime.Size = new System.Drawing.Size(121, 12);
            this.lblPreTime.TabIndex = 5;
            this.lblPreTime.Text = "#DVR Previous Time";
            // 
            // lblPwd
            // 
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(13, 126);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(96, 12);
            this.lblPwd.TabIndex = 5;
            this.lblPwd.Text = "#DVR Password";
            // 
            // lblLoginID
            // 
            this.lblLoginID.AutoSize = true;
            this.lblLoginID.Location = new System.Drawing.Point(13, 99);
            this.lblLoginID.Name = "lblLoginID";
            this.lblLoginID.Size = new System.Drawing.Size(85, 12);
            this.lblLoginID.TabIndex = 5;
            this.lblLoginID.Text = "#DVR Login ID";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(13, 72);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(61, 12);
            this.lblPort.TabIndex = 5;
            this.lblPort.Text = "#DVR Port";
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(13, 45);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(50, 12);
            this.lblIP.TabIndex = 5;
            this.lblIP.Text = "#DVR IP";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(13, 19);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(50, 12);
            this.lblID.TabIndex = 5;
            this.lblID.Text = "#DVR ID";
            // 
            // txtPrevTime
            // 
            this.txtPrevTime.Location = new System.Drawing.Point(183, 150);
            this.txtPrevTime.Maximum = new decimal(new int[] {
            1800,
            0,
            0,
            0});
            this.txtPrevTime.Name = "txtPrevTime";
            this.txtPrevTime.Size = new System.Drawing.Size(120, 21);
            this.txtPrevTime.TabIndex = 4;
            // 
            // txtDvrPwd
            // 
            this.txtDvrPwd.Location = new System.Drawing.Point(183, 123);
            this.txtDvrPwd.MaxLength = 50;
            this.txtDvrPwd.Name = "txtDvrPwd";
            this.txtDvrPwd.Size = new System.Drawing.Size(271, 21);
            this.txtDvrPwd.TabIndex = 3;
            // 
            // txtDvrLogID
            // 
            this.txtDvrLogID.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyChar;
            this.txtDvrLogID.ExceptChar = null;
            this.txtDvrLogID.Location = new System.Drawing.Point(183, 96);
            this.txtDvrLogID.MaxLength = 50;
            this.txtDvrLogID.Name = "txtDvrLogID";
            this.txtDvrLogID.Size = new System.Drawing.Size(271, 21);
            this.txtDvrLogID.TabIndex = 3;
            this.txtDvrLogID.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDvrLogID.WaterMarkContensText = "";
            // 
            // txtDvrPort
            // 
            this.txtDvrPort.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtDvrPort.ExceptChar = null;
            this.txtDvrPort.Location = new System.Drawing.Point(183, 69);
            this.txtDvrPort.MaxLength = 4;
            this.txtDvrPort.Name = "txtDvrPort";
            this.txtDvrPort.Size = new System.Drawing.Size(271, 21);
            this.txtDvrPort.TabIndex = 2;
            this.txtDvrPort.Text = "0";
            this.txtDvrPort.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDvrPort.WaterMarkContensText = "";
            // 
            // txtDvrIP
            // 
            this.txtDvrIP.Location = new System.Drawing.Point(183, 42);
            this.txtDvrIP.MaxLength = 50;
            this.txtDvrIP.Name = "txtDvrIP";
            this.txtDvrIP.Size = new System.Drawing.Size(271, 21);
            this.txtDvrIP.TabIndex = 1;
            // 
            // cbbDvrID
            // 
            this.cbbDvrID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDvrID.FormattingEnabled = true;
            this.cbbDvrID.Location = new System.Drawing.Point(183, 16);
            this.cbbDvrID.Name = "cbbDvrID";
            this.cbbDvrID.Size = new System.Drawing.Size(121, 20);
            this.cbbDvrID.TabIndex = 0;
            // 
            // btnModify
            // 
            this.btnModify.AccessibleDescription = "";
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnModify.Location = new System.Drawing.Point(501, 295);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 25);
            this.btnModify.TabIndex = 64;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#종료";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(501, 357);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 63;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(501, 326);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 25);
            this.btnDelete.TabIndex = 62;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleDescription = "";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnAdd.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnAdd.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnAdd.ButtonText = "#추가";
            this.btnAdd.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdd.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnAdd.Location = new System.Drawing.Point(501, 264);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 25);
            this.btnAdd.TabIndex = 65;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // SetDVRConfigFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(593, 461);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lsvDVR);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetDVRConfigFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetDVRConfigFm";
            this.Controls.SetChildIndex(this.lsvDVR, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.btnAdd, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrevTime)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lsvDVR;
        private System.Windows.Forms.ColumnHeader col_No;
        private System.Windows.Forms.ColumnHeader col_IpAddress;
        private System.Windows.Forms.ColumnHeader col_PortNo;
        private System.Windows.Forms.ColumnHeader col_LogID;
        private System.Windows.Forms.ColumnHeader col_LogPwd;
        private System.Windows.Forms.ColumnHeader col_PlayTime;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblPreTime;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.Label lblLoginID;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.NumericUpDown txtPrevTime;
        private System.Windows.Forms.TextBox txtDvrPwd;
        private unis.controls.TextBoxEx txtDvrLogID;
        private controls.TextBoxEx txtDvrPort;
        private System.Windows.Forms.TextBox txtDvrIP;
        private System.Windows.Forms.ComboBox cbbDvrID;
        private controls.ColorButton btnModify;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnDelete;
        private controls.ColorButton btnAdd;
    }
}
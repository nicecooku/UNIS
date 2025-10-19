namespace unis.presentation.view.terminal
{
    partial class SendUserFileToTerminalFm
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
            this.components = new System.ComponentModel.Container();
            this.cbbType = new System.Windows.Forms.ComboBox();
            this.txtFile = new unis.controls.WaterMarkText();
            this.lblType = new System.Windows.Forms.Label();
            this.lblFile = new System.Windows.Forms.Label();
            this.grbFind = new System.Windows.Forms.GroupBox();
            this.btnFind = new unis.controls.ColorButton();
            this.lsvTerminal = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbTerminal = new System.Windows.Forms.GroupBox();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new unis.controls.WaterMarkText();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnOk = new unis.controls.PictureBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSend = new unis.controls.ColorButton();
            this.grbFind.SuspendLayout();
            this.grbTerminal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnOk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbType
            // 
            this.cbbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbType.FormattingEnabled = true;
            this.cbbType.Location = new System.Drawing.Point(100, 20);
            this.cbbType.Name = "cbbType";
            this.cbbType.Size = new System.Drawing.Size(329, 20);
            this.cbbType.TabIndex = 5;
            this.cbbType.SelectedIndexChanged += new System.EventHandler(this.cbbType_SelectedIndexChanged);
            // 
            // txtFile
            // 
            this.txtFile.Location = new System.Drawing.Point(100, 47);
            this.txtFile.Name = "txtFile";
            this.txtFile.ReadOnly = true;
            this.txtFile.Size = new System.Drawing.Size(243, 21);
            this.txtFile.TabIndex = 6;
            this.txtFile.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFile.WaterMarkContensText = "";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(12, 23);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(63, 12);
            this.lblType.TabIndex = 8;
            this.lblType.Text = "#파일 구분";
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = true;
            this.lblFile.Location = new System.Drawing.Point(12, 50);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(63, 12);
            this.lblFile.TabIndex = 8;
            this.lblFile.Text = "#파일 지정";
            // 
            // grbFind
            // 
            this.grbFind.Controls.Add(this.btnFind);
            this.grbFind.Controls.Add(this.lblType);
            this.grbFind.Controls.Add(this.lblFile);
            this.grbFind.Controls.Add(this.cbbType);
            this.grbFind.Controls.Add(this.txtFile);
            this.grbFind.Location = new System.Drawing.Point(40, 125);
            this.grbFind.Name = "grbFind";
            this.grbFind.Size = new System.Drawing.Size(439, 84);
            this.grbFind.TabIndex = 9;
            this.grbFind.TabStop = false;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonText = "#찾기";
            this.btnFind.ButtonTextColor = System.Drawing.Color.White;
            this.btnFind.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(350, 47);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(79, 21);
            this.btnFind.TabIndex = 18;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_result});
            this.lsvTerminal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvTerminal.Location = new System.Drawing.Point(8, 47);
            this.lsvTerminal.Message = null;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(422, 363);
            this.lsvTerminal.SortList = true;
            this.lsvTerminal.TabIndex = 2;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 30;
            // 
            // col_id
            // 
            this.col_id.Width = 65;
            // 
            // col_name
            // 
            this.col_name.Width = 129;
            // 
            // col_result
            // 
            this.col_result.Width = 125;
            // 
            // grbTerminal
            // 
            this.grbTerminal.Controls.Add(this.lsvTerminal);
            this.grbTerminal.Controls.Add(this.lblFind);
            this.grbTerminal.Controls.Add(this.txtFind);
            this.grbTerminal.Location = new System.Drawing.Point(40, 237);
            this.grbTerminal.Name = "grbTerminal";
            this.grbTerminal.Size = new System.Drawing.Size(439, 423);
            this.grbTerminal.TabIndex = 11;
            this.grbTerminal.TabStop = false;
            this.grbTerminal.Text = "#Select terminal";
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(6, 23);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 1;
            this.lblFind.Text = "#Find";
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(55, 20);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(375, 21);
            this.txtFind.TabIndex = 0;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "";
            this.txtFind.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFind_KeyPress);
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.Transparent;
            this.btnOk.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnOk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnOk.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnOk.ButtonEnter = null;
            this.btnOk.ButtonLeave = null;
            this.btnOk.ButtonText = "#적용";
            this.btnOk.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnOk.ButtonTextColor = System.Drawing.Color.White;
            this.btnOk.ButtonTextSize = 9;
            this.btnOk.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnOk.Location = new System.Drawing.Point(485, 135);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 25);
            this.btnOk.TabIndex = 13;
            this.btnOk.TabStop = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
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
            this.btnClose.Location = new System.Drawing.Point(485, 165);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 12;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSend.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSend.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSend.ButtonText = "#전송";
            this.btnSend.ButtonTextColor = System.Drawing.Color.White;
            this.btnSend.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(485, 253);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(90, 27);
            this.btnSend.TabIndex = 18;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // SendUserFileToTerminalFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(536, 65);
            this.ClientSize = new System.Drawing.Size(616, 235);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grbTerminal);
            this.Controls.Add(this.grbFind);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SendUserFileToTerminalFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SendUserFileToTerminal";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SendUserFileToTerminalFm_FormClosing);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.SendUserFileToTerminalFm_Paint);
            this.Controls.SetChildIndex(this.grbFind, 0);
            this.Controls.SetChildIndex(this.grbTerminal, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnSend, 0);
            this.grbFind.ResumeLayout(false);
            this.grbFind.PerformLayout();
            this.grbTerminal.ResumeLayout(false);
            this.grbTerminal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnOk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbType;
        private unis.controls.WaterMarkText txtFile;
        //private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.GroupBox grbFind;
        private unis.controls.ListViewEx lsvTerminal;
        private System.Windows.Forms.GroupBox grbTerminal;
        private System.Windows.Forms.Label lblFind;
        private unis.controls.WaterMarkText txtFind;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_result;
        private System.Windows.Forms.Timer timer1;
        private unis.controls.PictureBoxEx btnOk;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.ColorButton btnSend;
        private unis.controls.ColorButton btnFind;
    }
}
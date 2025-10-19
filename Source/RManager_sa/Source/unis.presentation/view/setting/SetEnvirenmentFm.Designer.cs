namespace unis.presentation.view.setting
{
    partial class SetEnvirenmentFm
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
            this.trvSelectMenu = new System.Windows.Forms.TreeView();
            this.pnlControl = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.btnOk = new unis.presentation.ucSubBtn();
            this.btnApply = new unis.presentation.ucSubBtn();
            this.btnInit = new unis.presentation.ucSubBtn();
            this.btnCancel = new unis.presentation.ucSubBtn();
            this.btnDB = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // trvSelectMenu
            // 
            this.trvSelectMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.trvSelectMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.trvSelectMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trvSelectMenu.ForeColor = System.Drawing.Color.White;
            this.trvSelectMenu.Indent = 15;
            this.trvSelectMenu.ItemHeight = 20;
            this.trvSelectMenu.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(132)))), ((int)(((byte)(35)))));
            this.trvSelectMenu.Location = new System.Drawing.Point(40, 125);
            this.trvSelectMenu.Name = "trvSelectMenu";
            this.trvSelectMenu.ShowPlusMinus = false;
            this.trvSelectMenu.Size = new System.Drawing.Size(185, 550);
            this.trvSelectMenu.TabIndex = 0;
            this.trvSelectMenu.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvSelectMenu_AfterSelect);
            // 
            // pnlControl
            // 
            this.pnlControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlControl.Location = new System.Drawing.Point(230, 125);
            this.pnlControl.Name = "pnlControl";
            this.pnlControl.Size = new System.Drawing.Size(730, 550);
            this.pnlControl.TabIndex = 1;
            // 
            // pnlLeft
            // 
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(203, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(697, 313);
            this.pnlLeft.TabIndex = 1;
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(94)))));
            this.btnOk.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(94)))));
            this.btnOk.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(176)))), ((int)(((byte)(104)))));
            this.btnOk.ButtonText = "#확인";
            this.btnOk.ButtonTextColor = System.Drawing.Color.White;
            this.btnOk.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnOk.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnOk.Location = new System.Drawing.Point(648, 687);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(100, 27);
            this.btnOk.TabIndex = 20;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnApply
            // 
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(134)))), ((int)(((byte)(136)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnApply.Location = new System.Drawing.Point(860, 687);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 27);
            this.btnApply.TabIndex = 21;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnInit
            // 
            this.btnInit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnInit.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnInit.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(134)))), ((int)(((byte)(136)))));
            this.btnInit.ButtonText = "#초기값으로";
            this.btnInit.ButtonTextColor = System.Drawing.Color.White;
            this.btnInit.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnInit.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnInit.Location = new System.Drawing.Point(40, 687);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(110, 27);
            this.btnInit.TabIndex = 18;
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            this.btnCancel.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            this.btnCancel.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(128)))), ((int)(((byte)(146)))));
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnCancel.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnCancel.Location = new System.Drawing.Point(754, 687);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 27);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDB
            // 
            this.btnDB.Location = new System.Drawing.Point(18, 703);
            this.btnDB.Name = "btnDB";
            this.btnDB.Size = new System.Drawing.Size(13, 14);
            this.btnDB.TabIndex = 22;
            this.btnDB.DoubleClick += new System.EventHandler(this.btnDB_DoubleClick);
            // 
            // SetEnvirenmentFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleIconImage = global::unis.presentation.Properties.Resources.system;
            this.BasicStyleMessage = "로컬 환경 설정 및 서버 환경 설정을 할 수 있습니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(920, 65);
            this.ClientSize = new System.Drawing.Size(1000, 735);
            this.Controls.Add(this.btnDB);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnInit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.pnlControl);
            this.Controls.Add(this.trvSelectMenu);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "SetEnvirenmentFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetEnvirenmentFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetEnvirenmentFm_FormClosing);
            this.Load += new System.EventHandler(this.SetEnvirenmentFm_Load);
            this.Controls.SetChildIndex(this.trvSelectMenu, 0);
            this.Controls.SetChildIndex(this.pnlControl, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnInit, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnDB, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView trvSelectMenu;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlControl;
        private ucSubBtn btnOk;
        private ucSubBtn btnApply;
        private ucSubBtn btnInit;
        private ucSubBtn btnCancel;
        private System.Windows.Forms.Panel btnDB;
    }
}
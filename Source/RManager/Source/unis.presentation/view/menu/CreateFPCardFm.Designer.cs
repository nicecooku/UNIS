namespace unis.presentation.view.menu
{
    partial class CreateFPCardFm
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
            this.grbCardLayout = new System.Windows.Forms.GroupBox();
            this.lsvCardLayout = new System.Windows.Forms.ListView();
            this.col_sector = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_block = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_keyType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_keyValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbCardList = new System.Windows.Forms.GroupBox();
            this.lsvCardList = new System.Windows.Forms.ListView();
            this.col_cardSerial = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.timer_issue = new System.Windows.Forms.Timer(this.components);
            this.btnCreate = new unis.controls.ColorButton();
            this.btcClose = new unis.controls.ColorButton();
            this.grbCardLayout.SuspendLayout();
            this.grbCardList.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbCardLayout
            // 
            this.grbCardLayout.Controls.Add(this.lsvCardLayout);
            this.grbCardLayout.Location = new System.Drawing.Point(37, 125);
            this.grbCardLayout.Name = "grbCardLayout";
            this.grbCardLayout.Size = new System.Drawing.Size(450, 200);
            this.grbCardLayout.TabIndex = 8;
            this.grbCardLayout.TabStop = false;
            this.grbCardLayout.Text = "groupBox1";
            // 
            // lsvCardLayout
            // 
            this.lsvCardLayout.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_sector,
            this.col_block,
            this.col_keyType,
            this.col_keyValue});
            this.lsvCardLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvCardLayout.GridLines = true;
            this.lsvCardLayout.Location = new System.Drawing.Point(3, 17);
            this.lsvCardLayout.Name = "lsvCardLayout";
            this.lsvCardLayout.Size = new System.Drawing.Size(444, 180);
            this.lsvCardLayout.TabIndex = 0;
            this.lsvCardLayout.UseCompatibleStateImageBehavior = false;
            this.lsvCardLayout.View = System.Windows.Forms.View.Details;
            // 
            // col_sector
            // 
            this.col_sector.Text = "#섹터";
            this.col_sector.Width = 100;
            // 
            // col_block
            // 
            this.col_block.Text = "#블럭";
            this.col_block.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_block.Width = 100;
            // 
            // col_keyType
            // 
            this.col_keyType.Text = "#키타입";
            this.col_keyType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_keyType.Width = 100;
            // 
            // col_keyValue
            // 
            this.col_keyValue.Text = "#사이트키";
            this.col_keyValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_keyValue.Width = 100;
            // 
            // grbCardList
            // 
            this.grbCardList.Controls.Add(this.lsvCardList);
            this.grbCardList.Location = new System.Drawing.Point(37, 331);
            this.grbCardList.Name = "grbCardList";
            this.grbCardList.Size = new System.Drawing.Size(450, 200);
            this.grbCardList.TabIndex = 9;
            this.grbCardList.TabStop = false;
            this.grbCardList.Text = "groupBox2";
            // 
            // lsvCardList
            // 
            this.lsvCardList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_cardSerial,
            this.col_result});
            this.lsvCardList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvCardList.GridLines = true;
            this.lsvCardList.Location = new System.Drawing.Point(3, 17);
            this.lsvCardList.Name = "lsvCardList";
            this.lsvCardList.Size = new System.Drawing.Size(444, 180);
            this.lsvCardList.TabIndex = 0;
            this.lsvCardList.UseCompatibleStateImageBehavior = false;
            this.lsvCardList.View = System.Windows.Forms.View.Details;
            // 
            // col_cardSerial
            // 
            this.col_cardSerial.Text = "#카드 시리얼";
            this.col_cardSerial.Width = 100;
            // 
            // col_result
            // 
            this.col_result.Text = "#결과";
            this.col_result.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_result.Width = 100;
            // 
            // timer_issue
            // 
            this.timer_issue.Interval = 1000;
            this.timer_issue.Tick += new System.EventHandler(this.timer_issue_Tick);
            // 
            // btnCreate
            // 
            this.btnCreate.AccessibleDescription = "";
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnCreate.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnCreate.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnCreate.ButtonText = "#카드 발행";
            this.btnCreate.ButtonTextColor = System.Drawing.Color.White;
            this.btnCreate.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnCreate.Location = new System.Drawing.Point(289, 539);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(99, 25);
            this.btnCreate.TabIndex = 50;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btcClose
            // 
            this.btcClose.AccessibleDescription = "";
            this.btcClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btcClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btcClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btcClose.ButtonText = "#닫기";
            this.btcClose.ButtonTextColor = System.Drawing.Color.White;
            this.btcClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btcClose.Location = new System.Drawing.Point(394, 539);
            this.btcClose.Name = "btcClose";
            this.btcClose.Size = new System.Drawing.Size(90, 25);
            this.btcClose.TabIndex = 49;
            this.btcClose.Click += new System.EventHandler(this.btcClose_Click);
            // 
            // CreateFPCardFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "지문카드 사용시 카드 포멧을 미리 셋팅하는 기능입니다. 정해진 Sector, Block에 대한 Site Key값을 셋팅하여 향후 정해진 포멧에 따" +
    "라 카드를 Access할 수 있도록 카드를 발행하는 기능입니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(446, 65);
            this.ClientSize = new System.Drawing.Size(526, 592);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btcClose);
            this.Controls.Add(this.grbCardLayout);
            this.Controls.Add(this.grbCardList);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "CreateFPCardFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CreateFPCardFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CreateFPCardFm_FormClosing);
            this.Controls.SetChildIndex(this.grbCardList, 0);
            this.Controls.SetChildIndex(this.grbCardLayout, 0);
            this.Controls.SetChildIndex(this.btcClose, 0);
            this.Controls.SetChildIndex(this.btnCreate, 0);
            this.grbCardLayout.ResumeLayout(false);
            this.grbCardList.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbCardLayout;
        private System.Windows.Forms.GroupBox grbCardList;
        private System.Windows.Forms.ListView lsvCardLayout;
        private System.Windows.Forms.ListView lsvCardList;
        private System.Windows.Forms.ColumnHeader col_sector;
        private System.Windows.Forms.ColumnHeader col_keyType;
        private System.Windows.Forms.ColumnHeader col_keyValue;
        private System.Windows.Forms.ColumnHeader col_cardSerial;
        private System.Windows.Forms.ColumnHeader col_result;
        private System.Windows.Forms.Timer timer_issue;
        private System.Windows.Forms.ColumnHeader col_block;
        private unis.controls.ColorButton btnCreate;
        private unis.controls.ColorButton btcClose;

    }
}
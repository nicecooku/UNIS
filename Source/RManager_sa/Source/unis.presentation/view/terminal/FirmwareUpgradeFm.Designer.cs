namespace unis.presentation.view.terminal
{
    partial class FirmwareUpgradeFm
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
            this.grbTerminal = new System.Windows.Forms.GroupBox();
            this.lsvTerminal = new unis.controls.ListViewEx();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new unis.controls.WaterMarkText();
            this.timer_sync = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSend = new unis.controls.PictureBoxEx();
            this.grbTerminal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSend)).BeginInit();
            this.SuspendLayout();
            // 
            // grbTerminal
            // 
            this.grbTerminal.Controls.Add(this.lsvTerminal);
            this.grbTerminal.Controls.Add(this.lblFind);
            this.grbTerminal.Controls.Add(this.txtFind);
            this.grbTerminal.Location = new System.Drawing.Point(40, 127);
            this.grbTerminal.Name = "grbTerminal";
            this.grbTerminal.Size = new System.Drawing.Size(682, 423);
            this.grbTerminal.TabIndex = 5;
            this.grbTerminal.TabStop = false;
            this.grbTerminal.Text = "#Select terminal";
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvTerminal.Location = new System.Drawing.Point(8, 47);
            this.lsvTerminal.Message = null;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(668, 363);
            this.lsvTerminal.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvTerminal.SortList = false;
            this.lsvTerminal.TabIndex = 2;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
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
            this.txtFind.Size = new System.Drawing.Size(621, 21);
            this.txtFind.TabIndex = 0;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "";
            // 
            // timer_sync
            // 
            this.timer_sync.Interval = 20000;
            this.timer_sync.Tick += new System.EventHandler(this.timer_sync_Tick);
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
            this.btnClose.Location = new System.Drawing.Point(370, 556);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 30;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.Transparent;
            this.btnSend.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSend.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSend.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSend.ButtonEnter = null;
            this.btnSend.ButtonLeave = null;
            this.btnSend.ButtonText = "#전송";
            this.btnSend.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSend.ButtonTextColor = System.Drawing.Color.White;
            this.btnSend.ButtonTextSize = 9;
            this.btnSend.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSend.Location = new System.Drawing.Point(264, 556);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(100, 27);
            this.btnSend.TabIndex = 29;
            this.btnSend.TabStop = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // FirmwareUpgradeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(682, 65);
            this.ClientSize = new System.Drawing.Size(762, 602);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.grbTerminal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "FirmwareUpgradeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FirmwareUpgradeFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FirmwareUpgradeFm_FormClosing);
            this.Controls.SetChildIndex(this.grbTerminal, 0);
            this.Controls.SetChildIndex(this.btnSend, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.grbTerminal.ResumeLayout(false);
            this.grbTerminal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSend)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbTerminal;
        private unis.controls.ListViewEx lsvTerminal;
        private System.Windows.Forms.Label lblFind;
        private unis.controls.WaterMarkText txtFind;
        private System.Windows.Forms.Timer timer_sync;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnSend;

    }
}
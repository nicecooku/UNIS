namespace unis.presentation.view.menu
{
    partial class ExportUserToUSBFm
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
            this.lsvAdmin = new System.Windows.Forms.ListView();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblAdmin = new System.Windows.Forms.Label();
            this.cbbDrive = new System.Windows.Forms.ComboBox();
            this.lblUSB = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnSave = new unis.controls.PictureBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvAdmin
            // 
            this.lsvAdmin.CheckBoxes = true;
            this.lsvAdmin.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name});
            this.lsvAdmin.Location = new System.Drawing.Point(12, 55);
            this.lsvAdmin.Name = "lsvAdmin";
            this.lsvAdmin.Size = new System.Drawing.Size(389, 161);
            this.lsvAdmin.TabIndex = 0;
            this.lsvAdmin.UseCompatibleStateImageBehavior = false;
            this.lsvAdmin.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 96;
            // 
            // col_id
            // 
            this.col_id.Width = 133;
            // 
            // col_name
            // 
            this.col_name.Width = 115;
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Location = new System.Drawing.Point(12, 34);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(75, 12);
            this.lblAdmin.TabIndex = 1;
            this.lblAdmin.Text = "#관리자 선택";
            // 
            // cbbDrive
            // 
            this.cbbDrive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDrive.FormattingEnabled = true;
            this.cbbDrive.Location = new System.Drawing.Point(53, 224);
            this.cbbDrive.Name = "cbbDrive";
            this.cbbDrive.Size = new System.Drawing.Size(152, 20);
            this.cbbDrive.TabIndex = 2;
            // 
            // lblUSB
            // 
            this.lblUSB.AutoSize = true;
            this.lblUSB.Location = new System.Drawing.Point(12, 227);
            this.lblUSB.Name = "lblUSB";
            this.lblUSB.Size = new System.Drawing.Size(29, 12);
            this.lblUSB.TabIndex = 4;
            this.lblUSB.Text = "USB";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(3, 255);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(410, 15);
            this.progressBar1.TabIndex = 5;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSave.ButtonEnter = null;
            this.btnSave.ButtonLeave = null;
            this.btnSave.ButtonText = "#복사";
            this.btnSave.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextSize = 9;
            this.btnSave.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSave.Location = new System.Drawing.Point(215, 224);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 56;
            this.btnSave.TabStop = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.btnClose.Location = new System.Drawing.Point(311, 224);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 55;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ExportUserToUSBFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(415, 273);
            this.Controls.Add(this.lblUSB);
            this.Controls.Add(this.cbbDrive);
            this.Controls.Add(this.lblAdmin);
            this.Controls.Add(this.lsvAdmin);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.progressBar1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ExportUserToUSBFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ExportUserToUSBFm";
            this.Load += new System.EventHandler(this.ExportUserToUSBFm_Load);
            this.Controls.SetChildIndex(this.progressBar1, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.lsvAdmin, 0);
            this.Controls.SetChildIndex(this.lblAdmin, 0);
            this.Controls.SetChildIndex(this.cbbDrive, 0);
            this.Controls.SetChildIndex(this.lblUSB, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lsvAdmin;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.ComboBox cbbDrive;
        private System.Windows.Forms.Label lblUSB;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private unis.controls.PictureBoxEx btnSave;
        private unis.controls.PictureBoxEx btnClose;
    }
}
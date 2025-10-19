namespace unis.presentation.view.map
{
    partial class SelectItemMapFm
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
            this.lsvMapItem = new System.Windows.Forms.ListView();
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSelect = new unis.controls.PictureBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvMapItem
            // 
            this.lsvMapItem.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_id,
            this.col_name,
            this.col_type});
            this.lsvMapItem.FullRowSelect = true;
            this.lsvMapItem.GridLines = true;
            this.lsvMapItem.Location = new System.Drawing.Point(12, 31);
            this.lsvMapItem.Name = "lsvMapItem";
            this.lsvMapItem.Size = new System.Drawing.Size(221, 420);
            this.lsvMapItem.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvMapItem.TabIndex = 0;
            this.lsvMapItem.UseCompatibleStateImageBehavior = false;
            this.lsvMapItem.View = System.Windows.Forms.View.Details;
            this.lsvMapItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvTerminal_MouseDoubleClick);
            // 
            // col_id
            // 
            this.col_id.Text = "#아이디";
            this.col_id.Width = 54;
            // 
            // col_name
            // 
            this.col_name.Text = "#이름";
            this.col_name.Width = 89;
            // 
            // col_type
            // 
            this.col_type.Text = "#구분";
            this.col_type.Width = 71;
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.Transparent;
            this.btnSelect.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSelect.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSelect.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSelect.ButtonEnter = null;
            this.btnSelect.ButtonLeave = null;
            this.btnSelect.ButtonText = "#선택";
            this.btnSelect.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelect.ButtonTextColor = System.Drawing.Color.White;
            this.btnSelect.ButtonTextSize = 9;
            this.btnSelect.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSelect.Location = new System.Drawing.Point(17, 461);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(100, 25);
            this.btnSelect.TabIndex = 21;
            this.btnSelect.TabStop = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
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
            this.btnClose.Location = new System.Drawing.Point(123, 461);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 20;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // SelectItemMapFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(244, 500);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lsvMapItem);
            //this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SelectItemMapFm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SelectTerminalMapFm";
            this.Load += new System.EventHandler(this.SelectTerminalMapFm_Load);
            this.Controls.SetChildIndex(this.lsvMapItem, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnSelect, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lsvMapItem;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_type;
        private unis.controls.PictureBoxEx btnSelect;
        private unis.controls.PictureBoxEx btnClose;
    }
}
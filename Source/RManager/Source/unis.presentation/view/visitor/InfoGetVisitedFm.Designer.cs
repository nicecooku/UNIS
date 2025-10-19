namespace unis.presentation.view.visitor
{
    partial class InfoGetVisitedFm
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
            this.lsvVisited = new unis.controls.ListViewEx();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSelect = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new unis.controls.TextBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvVisited
            // 
            this.lsvVisited.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lsvVisited.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvVisited.FullRowSelect = true;
            this.lsvVisited.GridLines = true;
            this.lsvVisited.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lsvVisited.Location = new System.Drawing.Point(40, 129);
            this.lsvVisited.Message = null;
            this.lsvVisited.MultiSelect = false;
            this.lsvVisited.Name = "lsvVisited";
            this.lsvVisited.Size = new System.Drawing.Size(665, 350);
            this.lsvVisited.SortList = true;
            this.lsvVisited.TabIndex = 1;
            this.lsvVisited.UseCompatibleStateImageBehavior = false;
            this.lsvVisited.View = System.Windows.Forms.View.Details;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(21, 129);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.7931F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 86.20689F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(10, 10);
            this.tableLayoutPanel1.TabIndex = 5;
            this.tableLayoutPanel1.Visible = false;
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
            this.btnClose.Location = new System.Drawing.Point(605, 494);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 35;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.AccessibleDescription = "";
            this.btnSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSelect.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSelect.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSelect.ButtonText = "#선택";
            this.btnSelect.ButtonTextColor = System.Drawing.Color.White;
            this.btnSelect.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSelect.Location = new System.Drawing.Point(393, 494);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(100, 27);
            this.btnSelect.TabIndex = 34;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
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
            this.btnDelete.Location = new System.Drawing.Point(499, 494);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 27);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(39, 498);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 58;
            this.lblFind.Text = "#Find";
            // 
            // txtFind
            // 
            this.txtFind.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtFind.ExceptChar = null;
            this.txtFind.Location = new System.Drawing.Point(83, 494);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(176, 21);
            this.txtFind.TabIndex = 57;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "Press Enter Key";
            this.txtFind.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFind_KeyPress);
            // 
            // InfoGetVisitedFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(665, 65);
            this.ClientSize = new System.Drawing.Size(745, 543);
            this.Controls.Add(this.lblFind);
            this.Controls.Add(this.txtFind);
            this.Controls.Add(this.lsvVisited);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoGetVisitedFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoGetVisitedFm";
            this.Load += new System.EventHandler(this.InfoGetVisitedFm_Load);
            this.Controls.SetChildIndex(this.tableLayoutPanel1, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnSelect, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.lsvVisited, 0);
            this.Controls.SetChildIndex(this.txtFind, 0);
            this.Controls.SetChildIndex(this.lblFind, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvVisited;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.ColorButton btnSelect;
        private unis.controls.ColorButton btnDelete;
        private System.Windows.Forms.Label lblFind;
        private unis.controls.TextBoxEx txtFind;

    }
}
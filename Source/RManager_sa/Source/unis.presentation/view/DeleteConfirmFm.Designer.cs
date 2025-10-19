namespace unis.presentation.view
{
    partial class DeleteConfirmFm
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
            this.lsvDelete = new unis.controls.ListViewEx();
            this.btnDelete = new unis.controls.PictureBoxEx();
            this.btnCancel = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvDelete
            // 
            this.lsvDelete.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvDelete.GridLines = true;
            this.lsvDelete.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvDelete.Location = new System.Drawing.Point(40, 125);
            this.lsvDelete.Message = null;
            this.lsvDelete.MultiSelect = false;
            this.lsvDelete.Name = "lsvDelete";
            this.lsvDelete.Size = new System.Drawing.Size(449, 418);
            this.lsvDelete.SortList = true;
            this.lsvDelete.TabIndex = 5;
            this.lsvDelete.UseCompatibleStateImageBehavior = false;
            this.lsvDelete.View = System.Windows.Forms.View.Details;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnDelete.ButtonEnter = null;
            this.btnDelete.ButtonLeave = null;
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextSize = 9;
            this.btnDelete.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnDelete.Location = new System.Drawing.Point(283, 549);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 25);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.TabStop = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(389, 549);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 25);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // DeleteConfirmFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(449, 65);
            this.ClientSize = new System.Drawing.Size(529, 601);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lsvDelete);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "DeleteConfirmFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DeleteFm";
            this.Controls.SetChildIndex(this.lsvDelete, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.ListViewEx lsvDelete;
        private unis.controls.PictureBoxEx btnDelete;
        private unis.controls.PictureBoxEx btnCancel;
    }
}
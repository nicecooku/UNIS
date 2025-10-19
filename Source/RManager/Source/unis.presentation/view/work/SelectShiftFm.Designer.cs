namespace unis.presentation.view.work
{
    partial class SelectShiftFm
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
            this.lsvData = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvData.Location = new System.Drawing.Point(4, 27);
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(243, 361);
            this.lsvData.TabIndex = 0;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvData_MouseClick);
            // 
            // col_code
            // 
            this.col_code.Text = "#code";
            this.col_code.Width = 91;
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 147;
            // 
            // SelectShiftFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(251, 392);
            this.Controls.Add(this.lsvData);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SelectShiftFm";
            this.Text = "SelectShiftFm";
            this.Load += new System.EventHandler(this.SelectShiftFm_Load);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lsvData;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
    }
}
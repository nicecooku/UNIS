namespace unis.presentation.view.menu
{
    partial class InfoCompanyFm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_branch = new System.Windows.Forms.TabPage();
            this.tab_dept = new System.Windows.Forms.TabPage();
            this.tab_pos = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_branch);
            this.tabControl1.Controls.Add(this.tab_dept);
            this.tabControl1.Controls.Add(this.tab_pos);
            this.tabControl1.Location = new System.Drawing.Point(40, 125);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(405, 447);
            this.tabControl1.TabIndex = 8;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tab_branch
            // 
            this.tab_branch.Location = new System.Drawing.Point(4, 22);
            this.tab_branch.Name = "tab_branch";
            this.tab_branch.Padding = new System.Windows.Forms.Padding(3);
            this.tab_branch.Size = new System.Drawing.Size(397, 421);
            this.tab_branch.TabIndex = 0;
            this.tab_branch.Text = "#사업장";
            this.tab_branch.UseVisualStyleBackColor = true;
            // 
            // tab_dept
            // 
            this.tab_dept.Location = new System.Drawing.Point(4, 22);
            this.tab_dept.Name = "tab_dept";
            this.tab_dept.Padding = new System.Windows.Forms.Padding(3);
            this.tab_dept.Size = new System.Drawing.Size(427, 421);
            this.tab_dept.TabIndex = 1;
            this.tab_dept.Text = "#부서";
            this.tab_dept.UseVisualStyleBackColor = true;
            // 
            // tab_pos
            // 
            this.tab_pos.Location = new System.Drawing.Point(4, 22);
            this.tab_pos.Name = "tab_pos";
            this.tab_pos.Padding = new System.Windows.Forms.Padding(3);
            this.tab_pos.Size = new System.Drawing.Size(427, 421);
            this.tab_pos.TabIndex = 2;
            this.tab_pos.Text = "#직위";
            this.tab_pos.UseVisualStyleBackColor = true;
            // 
            // InfoCompanyFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(405, 65);
            this.ClientSize = new System.Drawing.Size(485, 601);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoCompanyFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoCoompanyFm";
            this.Controls.SetChildIndex(this.tabControl1, 0);
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_branch;
        private System.Windows.Forms.TabPage tab_dept;
        private System.Windows.Forms.TabPage tab_pos;
    }
}
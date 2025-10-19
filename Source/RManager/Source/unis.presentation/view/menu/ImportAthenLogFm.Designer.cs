namespace unis.presentation.view.menu
{
    partial class ImportAthenLogFm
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
            this.txtPath = new System.Windows.Forms.TextBox();
            this.lblFileName = new System.Windows.Forms.Label();
            this.prbProcess = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnMerge = new unis.controls.PictureBoxEx();
            this.btnFind = new unis.controls.ColorButton();
            ((System.ComponentModel.ISupportInitialize)(this.btnMerge)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(80, 34);
            this.txtPath.Name = "txtPath";
            this.txtPath.ReadOnly = true;
            this.txtPath.Size = new System.Drawing.Size(336, 21);
            this.txtPath.TabIndex = 0;
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(13, 35);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(41, 12);
            this.lblFileName.TabIndex = 2;
            this.lblFileName.Text = "파일명";
            // 
            // prbProcess
            // 
            this.prbProcess.Location = new System.Drawing.Point(3, 119);
            this.prbProcess.Name = "prbProcess";
            this.prbProcess.Size = new System.Drawing.Size(610, 20);
            this.prbProcess.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 12);
            this.label1.TabIndex = 7;
            this.label1.Text = "Log Count : ";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(94, 69);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(23, 12);
            this.lblCount.TabIndex = 7;
            this.lblCount.Text = "[0]";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(13, 90);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(25, 12);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "     ";
            // 
            // btnMerge
            // 
            this.btnMerge.BackColor = System.Drawing.Color.Transparent;
            this.btnMerge.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnMerge.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMerge.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnMerge.ButtonEnter = null;
            this.btnMerge.ButtonLeave = null;
            this.btnMerge.ButtonText = "#병합";
            this.btnMerge.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMerge.ButtonTextColor = System.Drawing.Color.White;
            this.btnMerge.ButtonTextSize = 9;
            this.btnMerge.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnMerge.Location = new System.Drawing.Point(514, 34);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(90, 24);
            this.btnMerge.TabIndex = 58;
            this.btnMerge.TabStop = false;
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);
            // 
            // btnFind
            // 
            this.btnFind.AccessibleDescription = "";
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonText = "#찾기";
            this.btnFind.ButtonTextColor = System.Drawing.Color.White;
            this.btnFind.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnFind.Location = new System.Drawing.Point(421, 34);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(90, 24);
            this.btnFind.TabIndex = 59;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // ImportAthenLogFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(616, 142);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnMerge);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.prbProcess);
            this.Controls.Add(this.lblFileName);
            this.Controls.Add(this.txtPath);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ImportAthenLogFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ImportAthenLogFm";
            this.Controls.SetChildIndex(this.txtPath, 0);
            this.Controls.SetChildIndex(this.lblFileName, 0);
            this.Controls.SetChildIndex(this.prbProcess, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.lblCount, 0);
            this.Controls.SetChildIndex(this.btnMerge, 0);
            this.Controls.SetChildIndex(this.btnFind, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnMerge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.ProgressBar prbProcess;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblStatus;
        private unis.controls.PictureBoxEx btnMerge;
        private unis.controls.ColorButton btnFind;
    }
}
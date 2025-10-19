namespace unis.presentation.view.access.wizard
{
    partial class WizardAccessFm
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
            this.btnFinish = new unis.presentation.ucSubBtn();
            this.btnNext = new unis.presentation.ucSubBtn();
            this.btnBefore = new unis.presentation.ucSubBtn();
            this.btnCancel = new unis.presentation.ucSubBtn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblMsg = new System.Windows.Forms.Label();
            this.lblHeadTitle = new System.Windows.Forms.Label();
            this.pnlPage = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblTree5 = new System.Windows.Forms.Label();
            this.lblTree4 = new System.Windows.Forms.Label();
            this.lblTree3 = new System.Windows.Forms.Label();
            this.lblTree2 = new System.Windows.Forms.Label();
            this.lblTree1 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnFinish
            // 
            this.btnFinish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(94)))));
            this.btnFinish.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(94)))));
            this.btnFinish.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnFinish.ButtonText = "#완료";
            this.btnFinish.ButtonTextColor = System.Drawing.Color.White;
            this.btnFinish.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnFinish.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnFinish.Location = new System.Drawing.Point(492, 512);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(90, 30);
            this.btnFinish.TabIndex = 27;
            this.btnFinish.Visible = false;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnNext.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnNext.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnNext.ButtonText = "#다음";
            this.btnNext.ButtonTextColor = System.Drawing.Color.White;
            this.btnNext.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnNext.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnNext.Location = new System.Drawing.Point(396, 512);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(90, 30);
            this.btnNext.TabIndex = 28;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnBefore
            // 
            this.btnBefore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnBefore.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnBefore.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnBefore.ButtonText = "#이전";
            this.btnBefore.ButtonTextColor = System.Drawing.Color.White;
            this.btnBefore.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnBefore.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnBefore.Location = new System.Drawing.Point(297, 512);
            this.btnBefore.Name = "btnBefore";
            this.btnBefore.Size = new System.Drawing.Size(90, 30);
            this.btnBefore.TabIndex = 25;
            this.btnBefore.Click += new System.EventHandler(this.btnBefore_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            this.btnCancel.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            this.btnCancel.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnCancel.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnCancel.Location = new System.Drawing.Point(588, 512);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 26;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(219)))), ((int)(((byte)(219)))));
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(28, 117);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(650, 70);
            this.panel2.TabIndex = 24;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.lblMsg);
            this.panel3.Controls.Add(this.lblHeadTitle);
            this.panel3.Location = new System.Drawing.Point(17, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(615, 70);
            this.panel3.TabIndex = 10;
            // 
            // lblMsg
            // 
            this.lblMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(56)))), ((int)(((byte)(56)))));
            this.lblMsg.Location = new System.Drawing.Point(20, 31);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(580, 29);
            this.lblMsg.TabIndex = 1;
            this.lblMsg.Text = "The first interior page subtitle will help a user complete a certain task in the " +
    "Sample wizard by clarifying the task in some way.";
            // 
            // lblHeadTitle
            // 
            this.lblHeadTitle.AutoSize = true;
            this.lblHeadTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(102)))), ((int)(((byte)(197)))));
            this.lblHeadTitle.Location = new System.Drawing.Point(12, 9);
            this.lblHeadTitle.Name = "lblHeadTitle";
            this.lblHeadTitle.Size = new System.Drawing.Size(202, 12);
            this.lblHeadTitle.TabIndex = 0;
            this.lblHeadTitle.Text = "Welcome to the Meal Setup Wizard";
            // 
            // pnlPage
            // 
            this.pnlPage.Location = new System.Drawing.Point(28, 196);
            this.pnlPage.Name = "pnlPage";
            this.pnlPage.Size = new System.Drawing.Size(650, 310);
            this.pnlPage.TabIndex = 23;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.White;
            this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_1;
            this.pnlStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlStatus.Controls.Add(this.lblTree5);
            this.pnlStatus.Controls.Add(this.lblTree4);
            this.pnlStatus.Controls.Add(this.lblTree3);
            this.pnlStatus.Controls.Add(this.lblTree2);
            this.pnlStatus.Controls.Add(this.lblTree1);
            this.pnlStatus.Location = new System.Drawing.Point(28, 32);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(650, 70);
            this.pnlStatus.TabIndex = 22;
            // 
            // lblTree5
            // 
            this.lblTree5.BackColor = System.Drawing.Color.Transparent;
            this.lblTree5.Location = new System.Drawing.Point(532, 45);
            this.lblTree5.Name = "lblTree5";
            this.lblTree5.Size = new System.Drawing.Size(110, 12);
            this.lblTree5.TabIndex = 1;
            this.lblTree5.Text = "#완료";
            this.lblTree5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree4
            // 
            this.lblTree4.BackColor = System.Drawing.Color.Transparent;
            this.lblTree4.Location = new System.Drawing.Point(401, 45);
            this.lblTree4.Name = "lblTree4";
            this.lblTree4.Size = new System.Drawing.Size(110, 12);
            this.lblTree4.TabIndex = 1;
            this.lblTree4.Text = "#출입그룹 생성";
            this.lblTree4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree3
            // 
            this.lblTree3.BackColor = System.Drawing.Color.Transparent;
            this.lblTree3.Location = new System.Drawing.Point(272, 45);
            this.lblTree3.Name = "lblTree3";
            this.lblTree3.Size = new System.Drawing.Size(110, 12);
            this.lblTree3.TabIndex = 0;
            this.lblTree3.Text = "#출입시간 설정";
            this.lblTree3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree2
            // 
            this.lblTree2.BackColor = System.Drawing.Color.Transparent;
            this.lblTree2.Location = new System.Drawing.Point(142, 45);
            this.lblTree2.Name = "lblTree2";
            this.lblTree2.Size = new System.Drawing.Size(110, 12);
            this.lblTree2.TabIndex = 0;
            this.lblTree2.Text = "#타임존 확인";
            this.lblTree2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree1
            // 
            this.lblTree1.BackColor = System.Drawing.Color.Transparent;
            this.lblTree1.Location = new System.Drawing.Point(10, 45);
            this.lblTree1.Name = "lblTree1";
            this.lblTree1.Size = new System.Drawing.Size(110, 12);
            this.lblTree1.TabIndex = 0;
            this.lblTree1.Text = "#단말기 선택";
            this.lblTree1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // WizardAccessFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(708, 555);
            this.Controls.Add(this.btnFinish);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnBefore);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlPage);
            this.Controls.Add(this.pnlStatus);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "WizardAccessFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "WizardAccessFm";
            this.Controls.SetChildIndex(this.pnlStatus, 0);
            this.Controls.SetChildIndex(this.pnlPage, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnBefore, 0);
            this.Controls.SetChildIndex(this.btnNext, 0);
            this.Controls.SetChildIndex(this.btnFinish, 0);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ucSubBtn btnFinish;
        private ucSubBtn btnNext;
        private ucSubBtn btnBefore;
        private ucSubBtn btnCancel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Label lblHeadTitle;
        private System.Windows.Forms.Panel pnlPage;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblTree4;
        private System.Windows.Forms.Label lblTree3;
        private System.Windows.Forms.Label lblTree2;
        private System.Windows.Forms.Label lblTree1;
        private System.Windows.Forms.Label lblTree5;
    }
}
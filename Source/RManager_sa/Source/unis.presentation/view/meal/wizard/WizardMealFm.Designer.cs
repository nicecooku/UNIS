namespace unis.presentation.view.meal.wizard
{
    partial class WizardMealFm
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
            this.pnlStatus = new unis.controls.PanelEx();
            this.lblTree4 = new System.Windows.Forms.Label();
            this.lblTree3 = new System.Windows.Forms.Label();
            this.lblTree2 = new System.Windows.Forms.Label();
            this.lblTree1 = new System.Windows.Forms.Label();
            this.pnlPage = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblMsg = new System.Windows.Forms.Label();
            this.lblHeadTitle = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.picMealInfo = new System.Windows.Forms.PictureBox();
            this.lblMealInfo = new System.Windows.Forms.Label();
            this.btnCancel = new unis.presentation.ucSubBtn();
            this.btnBack = new unis.presentation.ucSubBtn();
            this.btnNext = new unis.presentation.ucSubBtn();
            this.btnFinish = new unis.presentation.ucSubBtn();
            this.pnlStatus.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMealInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.Transparent;
            this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_1;
            this.pnlStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlStatus.Controls.Add(this.lblTree4);
            this.pnlStatus.Controls.Add(this.lblTree3);
            this.pnlStatus.Controls.Add(this.lblTree2);
            this.pnlStatus.Controls.Add(this.lblTree1);
            this.pnlStatus.DoubleBuffered = true;
            this.pnlStatus.Location = new System.Drawing.Point(15, 34);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.ShowScrollbar = false;
            this.pnlStatus.Size = new System.Drawing.Size(777, 70);
            this.pnlStatus.TabIndex = 8;
            // 
            // lblTree4
            // 
            this.lblTree4.Location = new System.Drawing.Point(631, 45);
            this.lblTree4.Name = "lblTree4";
            this.lblTree4.Size = new System.Drawing.Size(100, 15);
            this.lblTree4.TabIndex = 1;
            this.lblTree4.Text = "#식단가 설정";
            this.lblTree4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree3
            // 
            this.lblTree3.Location = new System.Drawing.Point(436, 45);
            this.lblTree3.Name = "lblTree3";
            this.lblTree3.Size = new System.Drawing.Size(100, 15);
            this.lblTree3.TabIndex = 0;
            this.lblTree3.Text = "#식수 코드";
            this.lblTree3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree2
            // 
            this.lblTree2.Location = new System.Drawing.Point(241, 45);
            this.lblTree2.Name = "lblTree2";
            this.lblTree2.Size = new System.Drawing.Size(100, 15);
            this.lblTree2.TabIndex = 0;
            this.lblTree2.Text = "#끼니 코드";
            this.lblTree2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTree1
            // 
            this.lblTree1.Location = new System.Drawing.Point(46, 45);
            this.lblTree1.Name = "lblTree1";
            this.lblTree1.Size = new System.Drawing.Size(100, 15);
            this.lblTree1.TabIndex = 0;
            this.lblTree1.Text = "#초기 화면";
            this.lblTree1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlPage
            // 
            this.pnlPage.Location = new System.Drawing.Point(28, 224);
            this.pnlPage.Name = "pnlPage";
            this.pnlPage.Size = new System.Drawing.Size(750, 230);
            this.pnlPage.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblMsg);
            this.panel1.Controls.Add(this.lblHeadTitle);
            this.panel1.Location = new System.Drawing.Point(14, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(750, 70);
            this.panel1.TabIndex = 10;
            // 
            // lblMsg
            // 
            this.lblMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(56)))), ((int)(((byte)(56)))));
            this.lblMsg.Location = new System.Drawing.Point(20, 31);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(710, 29);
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(219)))), ((int)(((byte)(219)))));
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Location = new System.Drawing.Point(15, 119);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(777, 70);
            this.panel2.TabIndex = 11;
            // 
            // picMealInfo
            // 
            this.picMealInfo.BackgroundImage = global::unis.presentation.Properties.Resources.spoon2;
            this.picMealInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picMealInfo.Location = new System.Drawing.Point(29, 203);
            this.picMealInfo.Name = "picMealInfo";
            this.picMealInfo.Size = new System.Drawing.Size(18, 18);
            this.picMealInfo.TabIndex = 15;
            this.picMealInfo.TabStop = false;
            this.picMealInfo.Visible = false;
            // 
            // lblMealInfo
            // 
            this.lblMealInfo.AutoSize = true;
            this.lblMealInfo.Location = new System.Drawing.Point(53, 209);
            this.lblMealInfo.Name = "lblMealInfo";
            this.lblMealInfo.Size = new System.Drawing.Size(63, 12);
            this.lblMealInfo.TabIndex = 14;
            this.lblMealInfo.Text = "#Meal Info";
            this.lblMealInfo.Visible = false;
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
            this.btnCancel.Location = new System.Drawing.Point(688, 467);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnBack.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnBack.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnBack.ButtonText = "#이전";
            this.btnBack.ButtonTextColor = System.Drawing.Color.White;
            this.btnBack.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnBack.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnBack.Location = new System.Drawing.Point(398, 467);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 30);
            this.btnBack.TabIndex = 17;
            this.btnBack.Click += new System.EventHandler(this.btnBefore_Click);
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
            this.btnNext.Location = new System.Drawing.Point(496, 467);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(90, 30);
            this.btnNext.TabIndex = 17;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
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
            this.btnFinish.Location = new System.Drawing.Point(592, 467);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(90, 30);
            this.btnFinish.TabIndex = 17;
            this.btnFinish.Visible = false;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // WizardMealFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(806, 515);
            this.Controls.Add(this.btnFinish);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.picMealInfo);
            this.Controls.Add(this.lblMealInfo);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlPage);
            this.Controls.Add(this.pnlStatus);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "WizardMealFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "#식수 설정 마법사";
            this.Controls.SetChildIndex(this.pnlStatus, 0);
            this.Controls.SetChildIndex(this.pnlPage, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.lblMealInfo, 0);
            this.Controls.SetChildIndex(this.picMealInfo, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnBack, 0);
            this.Controls.SetChildIndex(this.btnNext, 0);
            this.Controls.SetChildIndex(this.btnFinish, 0);
            this.pnlStatus.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMealInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.PanelEx pnlStatus;
        private System.Windows.Forms.Panel pnlPage;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Label lblHeadTitle;
        private System.Windows.Forms.Label lblTree4;
        private System.Windows.Forms.Label lblTree3;
        private System.Windows.Forms.Label lblTree2;
        private System.Windows.Forms.Label lblTree1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox picMealInfo;
        private System.Windows.Forms.Label lblMealInfo;
        private ucSubBtn btnCancel;
        private ucSubBtn btnBack;
        private ucSubBtn btnNext;
        private ucSubBtn btnFinish;
    }
}
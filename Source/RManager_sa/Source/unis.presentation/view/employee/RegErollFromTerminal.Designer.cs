namespace unis.presentation.view.employee
{
    partial class RegErollFromTerminal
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
            this.ptfpimage1 = new System.Windows.Forms.PictureBox();
            this.ptfpimage2 = new System.Windows.Forms.PictureBox();
            this.btnEnroll = new unis.controls.ColorButton();
            this.btnRemove = new unis.controls.ColorButton();
            this.btnBack = new unis.controls.ColorButton();
            this.btnNext = new unis.controls.ColorButton();
            this.btnFinish = new unis.controls.ColorButton();
            this.btnCancel = new unis.controls.ColorButton();
            this.lblMsg = new System.Windows.Forms.Label();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.cbbTerminal = new unis.controls.ComboBoxEx();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.txtFind = new unis.controls.TextBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.ptfpimage1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptfpimage2)).BeginInit();
            this.SuspendLayout();
            // 
            // ptfpimage1
            // 
            this.ptfpimage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ptfpimage1.Location = new System.Drawing.Point(25, 81);
            this.ptfpimage1.Name = "ptfpimage1";
            this.ptfpimage1.Size = new System.Drawing.Size(195, 174);
            this.ptfpimage1.TabIndex = 0;
            this.ptfpimage1.TabStop = false;
            // 
            // ptfpimage2
            // 
            this.ptfpimage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ptfpimage2.Location = new System.Drawing.Point(232, 81);
            this.ptfpimage2.Name = "ptfpimage2";
            this.ptfpimage2.Size = new System.Drawing.Size(195, 174);
            this.ptfpimage2.TabIndex = 0;
            this.ptfpimage2.TabStop = false;
            // 
            // btnEnroll
            // 
            this.btnEnroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnEnroll.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnEnroll.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnEnroll.ButtonText = "#등록";
            this.btnEnroll.ButtonTextColor = System.Drawing.Color.White;
            this.btnEnroll.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnEnroll.ForeColor = System.Drawing.Color.White;
            this.btnEnroll.Location = new System.Drawing.Point(448, 81);
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.Size = new System.Drawing.Size(100, 24);
            this.btnEnroll.TabIndex = 1;
            this.btnEnroll.Click += new System.EventHandler(this.btnEnroll_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRemove.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRemove.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRemove.ButtonText = "#삭제";
            this.btnRemove.ButtonTextColor = System.Drawing.Color.White;
            this.btnRemove.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(448, 111);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(100, 24);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnBack.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnBack.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnBack.ButtonText = "#이전";
            this.btnBack.ButtonTextColor = System.Drawing.Color.White;
            this.btnBack.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(448, 141);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 24);
            this.btnBack.TabIndex = 1;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnNext.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnNext.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnNext.ButtonText = "#다음";
            this.btnNext.ButtonTextColor = System.Drawing.Color.White;
            this.btnNext.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(448, 171);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 24);
            this.btnNext.TabIndex = 1;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFinish.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFinish.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnFinish.ButtonText = "#완료";
            this.btnFinish.ButtonTextColor = System.Drawing.Color.White;
            this.btnFinish.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnFinish.ForeColor = System.Drawing.Color.White;
            this.btnFinish.Location = new System.Drawing.Point(448, 201);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(100, 24);
            this.btnFinish.TabIndex = 1;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnCancel.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnCancel.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(448, 231);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 24);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMsg.Location = new System.Drawing.Point(3, 296);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(53, 12);
            this.lblMsg.TabIndex = 2;
            this.lblMsg.Text = "[Ready]";
            // 
            // timer_event
            // 
            this.timer_event.Interval = 10000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // cbbTerminal
            // 
            this.cbbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTerminal.FormattingEnabled = true;
            this.cbbTerminal.Location = new System.Drawing.Point(90, 43);
            this.cbbTerminal.Name = "cbbTerminal";
            this.cbbTerminal.Size = new System.Drawing.Size(168, 20);
            this.cbbTerminal.Sorted = true;
            this.cbbTerminal.TabIndex = 3;
            this.cbbTerminal.SelectedIndexChanged += new System.EventHandler(this.cbbTerminal_SelectedIndexChanged);
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(27, 46);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.Size = new System.Drawing.Size(47, 12);
            this.lblTerminal.TabIndex = 4;
            this.lblTerminal.Text = "#단말기";
            // 
            // txtFind
            // 
            this.txtFind.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtFind.ExceptChar = null;
            this.txtFind.Location = new System.Drawing.Point(264, 43);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(100, 21);
            this.txtFind.TabIndex = 5;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "Terminal Find";
            this.txtFind.TextChanged += new System.EventHandler(this.txtFind_TextChanged);
            // 
            // RegErollFromTerminal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(568, 311);
            this.Controls.Add(this.txtFind);
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.cbbTerminal);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnFinish);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnEnroll);
            this.Controls.Add(this.ptfpimage2);
            this.Controls.Add(this.ptfpimage1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegErollFromTerminal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Eroll from terminal";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegErollFromTerminal_FormClosing);
            this.Load += new System.EventHandler(this.RegErollFromTerminal_Load);
            this.Controls.SetChildIndex(this.ptfpimage1, 0);
            this.Controls.SetChildIndex(this.ptfpimage2, 0);
            this.Controls.SetChildIndex(this.btnEnroll, 0);
            this.Controls.SetChildIndex(this.btnRemove, 0);
            this.Controls.SetChildIndex(this.btnBack, 0);
            this.Controls.SetChildIndex(this.btnNext, 0);
            this.Controls.SetChildIndex(this.btnFinish, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.lblMsg, 0);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.lblTerminal, 0);
            this.Controls.SetChildIndex(this.txtFind, 0);
            ((System.ComponentModel.ISupportInitialize)(this.ptfpimage1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptfpimage2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ptfpimage1;
        private System.Windows.Forms.PictureBox ptfpimage2;
        private controls.ColorButton btnEnroll;
        private controls.ColorButton btnRemove;
        private controls.ColorButton btnBack;
        private controls.ColorButton btnNext;
        private controls.ColorButton btnFinish;
        private controls.ColorButton btnCancel;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Timer timer_event;
        private unis.controls.ComboBoxEx cbbTerminal;
        private System.Windows.Forms.Label lblTerminal;
        private unis.controls.TextBoxEx txtFind;
    }
}
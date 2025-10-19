namespace unis.presentation.view.access
{
    partial class InfoAccessGroupFm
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
            this.lsvAccessArea = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_door1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_door2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_door3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_door4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.gbAccessGroup = new System.Windows.Forms.GroupBox();
            this.lbCode = new System.Windows.Forms.Label();
            this.lbName = new System.Windows.Forms.Label();
            this.cbAccessGroup = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnLiftOption = new unis.controls.PictureBoxEx();
            this.gbAccessGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLiftOption)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvAccessArea
            // 
            this.lsvAccessArea.CheckBoxes = true;
            this.lsvAccessArea.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_door1,
            this.col_door2,
            this.col_door3,
            this.col_door4});
            this.lsvAccessArea.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvAccessArea.FullRowSelect = true;
            this.lsvAccessArea.GridLines = true;
            this.lsvAccessArea.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvAccessArea.Location = new System.Drawing.Point(9, 23);
            this.lsvAccessArea.Message = null;
            this.lsvAccessArea.Name = "lsvAccessArea";
            this.lsvAccessArea.Size = new System.Drawing.Size(846, 312);
            this.lsvAccessArea.SortList = true;
            this.lsvAccessArea.TabIndex = 0;
            this.lsvAccessArea.UseCompatibleStateImageBehavior = false;
            this.lsvAccessArea.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Text = "#체크";
            // 
            // col_id
            // 
            this.col_id.Text = "#아이디";
            this.col_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "#이름";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 100;
            // 
            // col_door1
            // 
            this.col_door1.Text = "#출입문1출입시간";
            this.col_door1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_door1.Width = 110;
            // 
            // col_door2
            // 
            this.col_door2.Text = "#출입문2출입시간";
            this.col_door2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_door2.Width = 110;
            // 
            // col_door3
            // 
            this.col_door3.Text = "#출입문3출입시간";
            this.col_door3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_door3.Width = 110;
            // 
            // col_door4
            // 
            this.col_door4.Text = "#출입문4출입시간";
            this.col_door4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_door4.Width = 110;
            // 
            // gbAccessGroup
            // 
            this.gbAccessGroup.Controls.Add(this.lsvAccessArea);
            this.gbAccessGroup.Location = new System.Drawing.Point(42, 160);
            this.gbAccessGroup.Name = "gbAccessGroup";
            this.gbAccessGroup.Size = new System.Drawing.Size(863, 347);
            this.gbAccessGroup.TabIndex = 1;
            this.gbAccessGroup.TabStop = false;
            this.gbAccessGroup.Text = "#출입구역 추가";
            // 
            // lbCode
            // 
            this.lbCode.AutoSize = true;
            this.lbCode.Location = new System.Drawing.Point(51, 128);
            this.lbCode.Name = "lbCode";
            this.lbCode.Size = new System.Drawing.Size(39, 12);
            this.lbCode.TabIndex = 2;
            this.lbCode.Text = "#코 드";
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Location = new System.Drawing.Point(238, 128);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(39, 12);
            this.lbName.TabIndex = 2;
            this.lbName.Text = "#이 름";
            // 
            // cbAccessGroup
            // 
            this.cbAccessGroup.FormattingEnabled = true;
            this.cbAccessGroup.Location = new System.Drawing.Point(90, 125);
            this.cbAccessGroup.MaxLength = 4;
            this.cbAccessGroup.Name = "cbAccessGroup";
            this.cbAccessGroup.Size = new System.Drawing.Size(118, 20);
            this.cbAccessGroup.TabIndex = 3;
            this.cbAccessGroup.SelectedIndexChanged += new System.EventHandler(this.cbAccessGroup_SelectedIndexChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(277, 124);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(154, 21);
            this.txtName.TabIndex = 4;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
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
            this.btnClose.Location = new System.Drawing.Point(797, 126);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 12;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(691, 126);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 25);
            this.btnApply.TabIndex = 11;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btOK_Click);
            // 
            // btnLiftOption
            // 
            this.btnLiftOption.BackColor = System.Drawing.Color.Transparent;
            this.btnLiftOption.BackgroundImage = global::unis.presentation.Properties.Resources.bt_green;
            this.btnLiftOption.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLiftOption.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnLiftOption.ButtonEnter = null;
            this.btnLiftOption.ButtonLeave = null;
            this.btnLiftOption.ButtonText = "#엘리베이터 옵션";
            this.btnLiftOption.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLiftOption.ButtonTextColor = System.Drawing.Color.White;
            this.btnLiftOption.ButtonTextSize = 9;
            this.btnLiftOption.ButtonUp = global::unis.presentation.Properties.Resources.bt_green;
            this.btnLiftOption.Location = new System.Drawing.Point(498, 126);
            this.btnLiftOption.Name = "btnLiftOption";
            this.btnLiftOption.Size = new System.Drawing.Size(129, 25);
            this.btnLiftOption.TabIndex = 11;
            this.btnLiftOption.TabStop = false;
            this.btnLiftOption.Click += new System.EventHandler(this.btnLiftOption_Click);
            // 
            // InfoAccessGroupFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "출입그룹에 포함될 출입구역을 설정한다. ";
            this.BasicStyleTopSize = new System.Drawing.Size(861, 65);
            this.ClientSize = new System.Drawing.Size(941, 535);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnLiftOption);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.cbAccessGroup);
            this.Controls.Add(this.lbName);
            this.Controls.Add(this.lbCode);
            this.Controls.Add(this.gbAccessGroup);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoAccessGroupFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoAccessGroupFm";
            this.Load += new System.EventHandler(this.InfoAccessGroupFm_Load);
            this.Controls.SetChildIndex(this.gbAccessGroup, 0);
            this.Controls.SetChildIndex(this.lbCode, 0);
            this.Controls.SetChildIndex(this.lbName, 0);
            this.Controls.SetChildIndex(this.cbAccessGroup, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnLiftOption, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.gbAccessGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLiftOption)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvAccessArea;
        private System.Windows.Forms.GroupBox gbAccessGroup;
        private System.Windows.Forms.Label lbCode;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.ComboBox cbAccessGroup;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_door1;
        private System.Windows.Forms.ColumnHeader col_door2;
        private System.Windows.Forms.ColumnHeader col_door3;
        private System.Windows.Forms.ColumnHeader col_door4;
        private System.Windows.Forms.ColumnHeader col_id;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnApply;
        private controls.PictureBoxEx btnLiftOption;
    }
}
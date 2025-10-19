namespace unis.presentation.view.setting
{
    partial class ucSetNecessityField
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_user = new System.Windows.Forms.TabPage();
            this.btnApplyUser = new unis.controls.RibbonButton();
            this.lblMsg1 = new System.Windows.Forms.Label();
            this.lsvUser = new unis.controls.ListViewEx();
            this.col_check1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_content1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_remark1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tab_visitor = new System.Windows.Forms.TabPage();
            this.btnApplyVisitor = new unis.controls.RibbonButton();
            this.lblMsg2 = new System.Windows.Forms.Label();
            this.lsvVisitor = new unis.controls.ListViewEx();
            this.col_check2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_content2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_remark2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tab_terminal = new System.Windows.Forms.TabPage();
            this.btnApplyTerminal = new unis.controls.RibbonButton();
            this.lblMsg3 = new System.Windows.Forms.Label();
            this.lsvTerminal = new unis.controls.ListViewEx();
            this.col_check3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_content3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_remark3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblMessage = new unis.controls.RibbonLabel();
            this.tabControl1.SuspendLayout();
            this.tab_user.SuspendLayout();
            this.tab_visitor.SuspendLayout();
            this.tab_terminal.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tab_user);
            this.tabControl1.Controls.Add(this.tab_visitor);
            this.tabControl1.Controls.Add(this.tab_terminal);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(674, 332);
            this.tabControl1.TabIndex = 9;
            // 
            // tab_user
            // 
            this.tab_user.Controls.Add(this.btnApplyUser);
            this.tab_user.Controls.Add(this.lblMsg1);
            this.tab_user.Controls.Add(this.lsvUser);
            this.tab_user.Location = new System.Drawing.Point(4, 22);
            this.tab_user.Name = "tab_user";
            this.tab_user.Padding = new System.Windows.Forms.Padding(3);
            this.tab_user.Size = new System.Drawing.Size(666, 306);
            this.tab_user.TabIndex = 0;
            this.tab_user.Text = "#사용자";
            this.tab_user.UseVisualStyleBackColor = true;
            // 
            // btnApplyUser
            // 
            this.btnApplyUser.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnApplyUser.BackColor = System.Drawing.Color.Transparent;
            this.btnApplyUser.ColorBase = System.Drawing.Color.Silver;
            this.btnApplyUser.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnApplyUser.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnApplyUser.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnApplyUser.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnApplyUser.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnApplyUser.FadingSpeed = 35;
            this.btnApplyUser.FlatAppearance.BorderSize = 0;
            this.btnApplyUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyUser.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnApplyUser.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnApplyUser.ImageOffset = 0;
            this.btnApplyUser.IsPressed = false;
            this.btnApplyUser.KeepPress = false;
            this.btnApplyUser.Location = new System.Drawing.Point(585, 11);
            this.btnApplyUser.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnApplyUser.MenuPos = new System.Drawing.Point(0, 0);
            this.btnApplyUser.Name = "btnApplyUser";
            this.btnApplyUser.Radius = 6;
            this.btnApplyUser.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnApplyUser.Size = new System.Drawing.Size(75, 23);
            this.btnApplyUser.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnApplyUser.SplitDistance = 0;
            this.btnApplyUser.TabIndex = 6;
            this.btnApplyUser.Text = "#적용";
            this.btnApplyUser.Title = "";
            this.btnApplyUser.UseVisualStyleBackColor = true;
            this.btnApplyUser.Click += new System.EventHandler(this.btnApplyUser_Click);
            this.btnApplyUser.MouseEnter += new System.EventHandler(this.btnApplyUser_MouseEnter);
            // 
            // lblMsg1
            // 
            this.lblMsg1.AutoSize = true;
            this.lblMsg1.Location = new System.Drawing.Point(9, 11);
            this.lblMsg1.Name = "lblMsg1";
            this.lblMsg1.Size = new System.Drawing.Size(223, 12);
            this.lblMsg1.TabIndex = 5;
            this.lblMsg1.Text = "#원하는 필수 입력 항목을 선택하십시오.";
            // 
            // lsvUser
            // 
            this.lsvUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvUser.CheckBoxes = true;
            this.lsvUser.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check1,
            this.col_content1,
            this.col_remark1});
            this.lsvUser.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvUser.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvUser.Location = new System.Drawing.Point(9, 45);
            this.lsvUser.Message = null;
            this.lsvUser.Name = "lsvUser";
            this.lsvUser.Size = new System.Drawing.Size(651, 250);
            this.lsvUser.SortList = true;
            this.lsvUser.TabIndex = 4;
            this.lsvUser.UseCompatibleStateImageBehavior = false;
            this.lsvUser.View = System.Windows.Forms.View.Details;
            // 
            // col_check1
            // 
            this.col_check1.Text = "ㅁ";
            this.col_check1.Width = 43;
            // 
            // col_content1
            // 
            this.col_content1.Text = "#항목 내용";
            this.col_content1.Width = 196;
            // 
            // col_remark1
            // 
            this.col_remark1.Text = "#비고";
            this.col_remark1.Width = 77;
            // 
            // tab_visitor
            // 
            this.tab_visitor.Controls.Add(this.btnApplyVisitor);
            this.tab_visitor.Controls.Add(this.lblMsg2);
            this.tab_visitor.Controls.Add(this.lsvVisitor);
            this.tab_visitor.Location = new System.Drawing.Point(4, 22);
            this.tab_visitor.Name = "tab_visitor";
            this.tab_visitor.Padding = new System.Windows.Forms.Padding(3);
            this.tab_visitor.Size = new System.Drawing.Size(666, 306);
            this.tab_visitor.TabIndex = 1;
            this.tab_visitor.Text = "#방문객";
            this.tab_visitor.UseVisualStyleBackColor = true;
            // 
            // btnApplyVisitor
            // 
            this.btnApplyVisitor.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnApplyVisitor.BackColor = System.Drawing.Color.Transparent;
            this.btnApplyVisitor.ColorBase = System.Drawing.Color.Silver;
            this.btnApplyVisitor.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnApplyVisitor.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnApplyVisitor.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnApplyVisitor.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnApplyVisitor.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnApplyVisitor.FadingSpeed = 35;
            this.btnApplyVisitor.FlatAppearance.BorderSize = 0;
            this.btnApplyVisitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyVisitor.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnApplyVisitor.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnApplyVisitor.ImageOffset = 0;
            this.btnApplyVisitor.IsPressed = false;
            this.btnApplyVisitor.KeepPress = false;
            this.btnApplyVisitor.Location = new System.Drawing.Point(585, 11);
            this.btnApplyVisitor.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnApplyVisitor.MenuPos = new System.Drawing.Point(0, 0);
            this.btnApplyVisitor.Name = "btnApplyVisitor";
            this.btnApplyVisitor.Radius = 6;
            this.btnApplyVisitor.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnApplyVisitor.Size = new System.Drawing.Size(75, 23);
            this.btnApplyVisitor.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnApplyVisitor.SplitDistance = 0;
            this.btnApplyVisitor.TabIndex = 7;
            this.btnApplyVisitor.Text = "#적용";
            this.btnApplyVisitor.Title = "";
            this.btnApplyVisitor.UseVisualStyleBackColor = true;
            this.btnApplyVisitor.Click += new System.EventHandler(this.btnApplyVisitor_Click);
            this.btnApplyVisitor.MouseEnter += new System.EventHandler(this.btnApplyVisitor_MouseEnter);
            // 
            // lblMsg2
            // 
            this.lblMsg2.AutoSize = true;
            this.lblMsg2.Location = new System.Drawing.Point(9, 11);
            this.lblMsg2.Name = "lblMsg2";
            this.lblMsg2.Size = new System.Drawing.Size(223, 12);
            this.lblMsg2.TabIndex = 3;
            this.lblMsg2.Text = "#원하는 필수 입력 항목을 선택하십시오.";
            // 
            // lsvVisitor
            // 
            this.lsvVisitor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvVisitor.CheckBoxes = true;
            this.lsvVisitor.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check2,
            this.col_content2,
            this.col_remark2});
            this.lsvVisitor.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvVisitor.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvVisitor.Location = new System.Drawing.Point(9, 45);
            this.lsvVisitor.Message = null;
            this.lsvVisitor.Name = "lsvVisitor";
            this.lsvVisitor.Size = new System.Drawing.Size(651, 250);
            this.lsvVisitor.SortList = true;
            this.lsvVisitor.TabIndex = 2;
            this.lsvVisitor.UseCompatibleStateImageBehavior = false;
            this.lsvVisitor.View = System.Windows.Forms.View.Details;
            // 
            // col_check2
            // 
            this.col_check2.Text = "ㅁ";
            this.col_check2.Width = 43;
            // 
            // col_content2
            // 
            this.col_content2.Text = "#항목 내용";
            this.col_content2.Width = 196;
            // 
            // col_remark2
            // 
            this.col_remark2.Text = "#비고";
            this.col_remark2.Width = 77;
            // 
            // tab_terminal
            // 
            this.tab_terminal.Controls.Add(this.btnApplyTerminal);
            this.tab_terminal.Controls.Add(this.lblMsg3);
            this.tab_terminal.Controls.Add(this.lsvTerminal);
            this.tab_terminal.Location = new System.Drawing.Point(4, 22);
            this.tab_terminal.Name = "tab_terminal";
            this.tab_terminal.Padding = new System.Windows.Forms.Padding(3);
            this.tab_terminal.Size = new System.Drawing.Size(666, 306);
            this.tab_terminal.TabIndex = 2;
            this.tab_terminal.Text = "#단말기";
            this.tab_terminal.UseVisualStyleBackColor = true;
            // 
            // btnApplyTerminal
            // 
            this.btnApplyTerminal.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnApplyTerminal.BackColor = System.Drawing.Color.Transparent;
            this.btnApplyTerminal.ColorBase = System.Drawing.Color.Silver;
            this.btnApplyTerminal.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnApplyTerminal.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnApplyTerminal.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnApplyTerminal.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnApplyTerminal.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnApplyTerminal.FadingSpeed = 35;
            this.btnApplyTerminal.FlatAppearance.BorderSize = 0;
            this.btnApplyTerminal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyTerminal.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnApplyTerminal.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnApplyTerminal.ImageOffset = 0;
            this.btnApplyTerminal.IsPressed = false;
            this.btnApplyTerminal.KeepPress = false;
            this.btnApplyTerminal.Location = new System.Drawing.Point(585, 11);
            this.btnApplyTerminal.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnApplyTerminal.MenuPos = new System.Drawing.Point(0, 0);
            this.btnApplyTerminal.Name = "btnApplyTerminal";
            this.btnApplyTerminal.Radius = 6;
            this.btnApplyTerminal.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnApplyTerminal.Size = new System.Drawing.Size(75, 23);
            this.btnApplyTerminal.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnApplyTerminal.SplitDistance = 0;
            this.btnApplyTerminal.TabIndex = 7;
            this.btnApplyTerminal.Text = "#적용";
            this.btnApplyTerminal.Title = "";
            this.btnApplyTerminal.UseVisualStyleBackColor = true;
            this.btnApplyTerminal.Click += new System.EventHandler(this.btnApplyTerminal_Click);
            this.btnApplyTerminal.MouseEnter += new System.EventHandler(this.btnApplyTerminal_MouseEnter);
            // 
            // lblMsg3
            // 
            this.lblMsg3.AutoSize = true;
            this.lblMsg3.Location = new System.Drawing.Point(9, 11);
            this.lblMsg3.Name = "lblMsg3";
            this.lblMsg3.Size = new System.Drawing.Size(223, 12);
            this.lblMsg3.TabIndex = 3;
            this.lblMsg3.Text = "#원하는 필수 입력 항목을 선택하십시오.";
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check3,
            this.col_content3,
            this.col_remark3});
            this.lsvTerminal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvTerminal.Location = new System.Drawing.Point(9, 45);
            this.lsvTerminal.Message = null;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(651, 250);
            this.lsvTerminal.SortList = true;
            this.lsvTerminal.TabIndex = 2;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            // 
            // col_check3
            // 
            this.col_check3.Text = "ㅁ";
            this.col_check3.Width = 43;
            // 
            // col_content3
            // 
            this.col_content3.Text = "#항목 내용";
            this.col_content3.Width = 196;
            // 
            // col_remark3
            // 
            this.col_remark3.Text = "#비고";
            this.col_remark3.Width = 77;
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 350);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(700, 50);
            this.lblMessage.TabIndex = 8;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // ucSetNecessityField
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblMessage);
            this.Name = "ucSetNecessityField";
            this.Size = new System.Drawing.Size(700, 400);
            this.tabControl1.ResumeLayout(false);
            this.tab_user.ResumeLayout(false);
            this.tab_user.PerformLayout();
            this.tab_visitor.ResumeLayout(false);
            this.tab_visitor.PerformLayout();
            this.tab_terminal.ResumeLayout(false);
            this.tab_terminal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.RibbonLabel lblMessage;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_user;
        private System.Windows.Forms.TabPage tab_visitor;
        private System.Windows.Forms.TabPage tab_terminal;
        private System.Windows.Forms.Label lblMsg1;
        private unis.controls.ListViewEx lsvUser;
        private System.Windows.Forms.ColumnHeader col_check1;
        private System.Windows.Forms.ColumnHeader col_content1;
        private System.Windows.Forms.ColumnHeader col_remark1;
        private System.Windows.Forms.Label lblMsg2;
        private unis.controls.ListViewEx lsvVisitor;
        private System.Windows.Forms.ColumnHeader col_check2;
        private System.Windows.Forms.ColumnHeader col_content2;
        private System.Windows.Forms.ColumnHeader col_remark2;
        private System.Windows.Forms.Label lblMsg3;
        private unis.controls.ListViewEx lsvTerminal;
        private System.Windows.Forms.ColumnHeader col_check3;
        private System.Windows.Forms.ColumnHeader col_content3;
        private System.Windows.Forms.ColumnHeader col_remark3;
        private unis.controls.RibbonButton btnApplyUser;
        private unis.controls.RibbonButton btnApplyVisitor;
        private unis.controls.RibbonButton btnApplyTerminal;
    }
}

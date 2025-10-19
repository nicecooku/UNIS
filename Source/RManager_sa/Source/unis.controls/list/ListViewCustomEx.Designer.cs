namespace unis.controls
{
    partial class ListViewCustomEx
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListViewCustomEx));
            this.btn_frist = new System.Windows.Forms.Button();
            this.btn_last = new System.Windows.Forms.Button();
            this.btn_prev = new System.Windows.Forms.Button();
            this.btn_next = new System.Windows.Forms.Button();
            this.txtPaging_text = new System.Windows.Forms.Label();
            this.updown_perpage = new System.Windows.Forms.NumericUpDown();
            this.txtPerPage_text = new System.Windows.Forms.Label();
            this.cbbNowPage = new unis.controls.ComboBoxEx();
            this.pnlList = new unis.controls.PanelEx();
            this.listview = new unis.controls.ListViewEx();
            this.hScrollbar = new unis.controls.CustomHorizontalScrollbar();
            this.vScrollbar = new unis.controls.CustomVerticalScrollbar();
            this.btn_rowapply = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.updown_perpage)).BeginInit();
            this.pnlList.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_frist
            // 
            this.btn_frist.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_frist.Location = new System.Drawing.Point(146, 275);
            this.btn_frist.Name = "btn_frist";
            this.btn_frist.Size = new System.Drawing.Size(34, 23);
            this.btn_frist.TabIndex = 4;
            this.btn_frist.Text = "|<";
            this.btn_frist.UseVisualStyleBackColor = true;
            this.btn_frist.Visible = false;
            this.btn_frist.Click += new System.EventHandler(this.btn_frist_Click);
            // 
            // btn_last
            // 
            this.btn_last.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_last.Location = new System.Drawing.Point(248, 275);
            this.btn_last.Name = "btn_last";
            this.btn_last.Size = new System.Drawing.Size(34, 23);
            this.btn_last.TabIndex = 5;
            this.btn_last.Text = ">|";
            this.btn_last.UseVisualStyleBackColor = true;
            this.btn_last.Visible = false;
            this.btn_last.Click += new System.EventHandler(this.btn_last_Click);
            // 
            // btn_prev
            // 
            this.btn_prev.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_prev.Location = new System.Drawing.Point(180, 275);
            this.btn_prev.Name = "btn_prev";
            this.btn_prev.Size = new System.Drawing.Size(34, 23);
            this.btn_prev.TabIndex = 6;
            this.btn_prev.Text = "<";
            this.btn_prev.UseVisualStyleBackColor = true;
            this.btn_prev.Visible = false;
            this.btn_prev.Click += new System.EventHandler(this.btn_prev_Click);
            // 
            // btn_next
            // 
            this.btn_next.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_next.Location = new System.Drawing.Point(214, 275);
            this.btn_next.Name = "btn_next";
            this.btn_next.Size = new System.Drawing.Size(34, 23);
            this.btn_next.TabIndex = 7;
            this.btn_next.Text = ">";
            this.btn_next.UseVisualStyleBackColor = true;
            this.btn_next.Visible = false;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click);
            // 
            // txtPaging_text
            // 
            this.txtPaging_text.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPaging_text.AutoSize = true;
            this.txtPaging_text.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.txtPaging_text.Location = new System.Drawing.Point(79, 280);
            this.txtPaging_text.Name = "txtPaging_text";
            this.txtPaging_text.Size = new System.Drawing.Size(29, 12);
            this.txtPaging_text.TabIndex = 8;
            this.txtPaging_text.Text = " to 1";
            this.txtPaging_text.Visible = false;
            // 
            // updown_perpage
            // 
            this.updown_perpage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.updown_perpage.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.updown_perpage.Location = new System.Drawing.Point(400, 277);
            this.updown_perpage.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.updown_perpage.Name = "updown_perpage";
            this.updown_perpage.Size = new System.Drawing.Size(78, 21);
            this.updown_perpage.TabIndex = 9;
            this.updown_perpage.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.updown_perpage.Visible = false;
            this.updown_perpage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.updown_perpage_KeyPress);
            // 
            // txtPerPage_text
            // 
            this.txtPerPage_text.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPerPage_text.AutoSize = true;
            this.txtPerPage_text.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.txtPerPage_text.Location = new System.Drawing.Point(306, 280);
            this.txtPerPage_text.Name = "txtPerPage_text";
            this.txtPerPage_text.Size = new System.Drawing.Size(86, 12);
            this.txtPerPage_text.TabIndex = 10;
            this.txtPerPage_text.Text = "Row Per Page";
            this.txtPerPage_text.Visible = false;
            // 
            // cbbNowPage
            // 
            this.cbbNowPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cbbNowPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbNowPage.FormattingEnabled = true;
            this.cbbNowPage.Location = new System.Drawing.Point(20, 276);
            this.cbbNowPage.Name = "cbbNowPage";
            this.cbbNowPage.Size = new System.Drawing.Size(57, 20);
            this.cbbNowPage.TabIndex = 33;
            this.cbbNowPage.Text = "1";
            this.cbbNowPage.Visible = false;
            this.cbbNowPage.SelectionChangeCommitted += new System.EventHandler(this.cbbNowPage_SelectionChangeCommitted);
            this.cbbNowPage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbbNowPage_KeyPress);
            // 
            // pnlList
            // 
            this.pnlList.AutoScroll = true;
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.pnlList.Controls.Add(this.listview);
            this.pnlList.DoubleBuffered = true;
            this.pnlList.Location = new System.Drawing.Point(1, 1);
            this.pnlList.Name = "pnlList";
            this.pnlList.ShowScrollbar = true;
            this.pnlList.Size = new System.Drawing.Size(467, 254);
            this.pnlList.TabIndex = 3;
            // 
            // listview
            // 
            this.listview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.listview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listview.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.listview.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listview.ForeColor = System.Drawing.Color.White;
            this.listview.FullRowSelect = true;
            this.listview.GridLines = true;
            this.listview.GridLinesColor = System.Drawing.SystemColors.ScrollBar;
            this.listview.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listview.HideScrollbar = true;
            this.listview.Location = new System.Drawing.Point(0, 37);
            this.listview.Message = null;
            this.listview.MultiSelect = false;
            this.listview.Name = "listview";
            this.listview.Size = new System.Drawing.Size(467, 217);
            this.listview.SortList = false;
            this.listview.TabIndex = 0;
            this.listview.UseCompatibleStateImageBehavior = false;
            this.listview.View = System.Windows.Forms.View.Details;
            this.listview.ColumnWidthChanging += new System.Windows.Forms.ColumnWidthChangingEventHandler(this.lsv_ColumnWidthChanging);
            this.listview.ItemMouseHover += new System.Windows.Forms.ListViewItemMouseHoverEventHandler(this.listview_ItemMouseHover);
            this.listview.SelectedIndexChanged += new System.EventHandler(this.listview_SelectedIndexChanged);
            this.listview.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listview_KeyDown);
            this.listview.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listview_MouseClick);
            this.listview.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listview_MouseDoubleClick);
            // 
            // hScrollbar
            // 
            this.hScrollbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.hScrollbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(47)))), ((int)(((byte)(61)))));
            this.hScrollbar.ChannelColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.hScrollbar.LargeChange = 10;
            this.hScrollbar.LeftArrowImage = ((System.Drawing.Image)(resources.GetObject("hScrollbar.LeftArrowImage")));
            this.hScrollbar.Location = new System.Drawing.Point(3, 256);
            this.hScrollbar.Maximum = 100;
            this.hScrollbar.Minimum = 0;
            this.hScrollbar.MinimumSize = new System.Drawing.Size(15, 15);
            this.hScrollbar.Name = "hScrollbar";
            this.hScrollbar.RightArrowImage = ((System.Drawing.Image)(resources.GetObject("hScrollbar.RightArrowImage")));
            this.hScrollbar.Size = new System.Drawing.Size(464, 20);
            this.hScrollbar.SmallChange = 1;
            this.hScrollbar.TabIndex = 2;
            this.hScrollbar.ThumbHighlightMiddleImage = global::unis.controls.Resource.scroll_hThumbLightMiddle;
            this.hScrollbar.ThumbMiddleImage = ((System.Drawing.Image)(resources.GetObject("hScrollbar.ThumbMiddleImage")));
            this.hScrollbar.Value = 0;
            this.hScrollbar.Scroll += new System.EventHandler(this.hScrollbar_Scroll);
            // 
            // vScrollbar
            // 
            this.vScrollbar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.vScrollbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(47)))), ((int)(((byte)(61)))));
            this.vScrollbar.ChannelColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.vScrollbar.DownArrowImage = ((System.Drawing.Image)(resources.GetObject("vScrollbar.DownArrowImage")));
            this.vScrollbar.LargeChange = 10;
            this.vScrollbar.Location = new System.Drawing.Point(470, 3);
            this.vScrollbar.Maximum = 100;
            this.vScrollbar.Minimum = 0;
            this.vScrollbar.MinimumSize = new System.Drawing.Size(15, 92);
            this.vScrollbar.Name = "vScrollbar";
            this.vScrollbar.RowItemHeight = 0;
            this.vScrollbar.Size = new System.Drawing.Size(20, 252);
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.TabIndex = 1;
            this.vScrollbar.ThumbHighlightMiddleImage = global::unis.controls.Resource.scroll_vThumbLightMiddle;
            this.vScrollbar.ThumbMiddleImage = ((System.Drawing.Image)(resources.GetObject("vScrollbar.ThumbMiddleImage")));
            this.vScrollbar.UpArrowImage = ((System.Drawing.Image)(resources.GetObject("vScrollbar.UpArrowImage")));
            this.vScrollbar.Value = 0;
            this.vScrollbar.Scroll += new System.EventHandler(this.vScrollbar_Scroll);
            // 
            // btn_rowapply
            // 
            this.btn_rowapply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_rowapply.Location = new System.Drawing.Point(484, 276);
            this.btn_rowapply.Name = "btn_rowapply";
            this.btn_rowapply.Size = new System.Drawing.Size(45, 23);
            this.btn_rowapply.TabIndex = 34;
            this.btn_rowapply.Text = "Apply";
            this.btn_rowapply.UseVisualStyleBackColor = true;
            this.btn_rowapply.Visible = false;
            this.btn_rowapply.Click += new System.EventHandler(this.btn_rowapply_Click);
            // 
            // ListViewCustomEx
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(59)))), ((int)(((byte)(70)))));
            this.Controls.Add(this.btn_rowapply);
            this.Controls.Add(this.cbbNowPage);
            this.Controls.Add(this.txtPerPage_text);
            this.Controls.Add(this.updown_perpage);
            this.Controls.Add(this.txtPaging_text);
            this.Controls.Add(this.btn_next);
            this.Controls.Add(this.btn_prev);
            this.Controls.Add(this.btn_last);
            this.Controls.Add(this.btn_frist);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.hScrollbar);
            this.Controls.Add(this.vScrollbar);
            this.DoubleBuffered = true;
            this.Name = "ListViewCustomEx";
            this.Size = new System.Drawing.Size(493, 298);
            this.Load += new System.EventHandler(this.ListViewCustomEx_Load);
            this.Resize += new System.EventHandler(this.listViewCustomEx_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.updown_perpage)).EndInit();
            this.pnlList.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomVerticalScrollbar vScrollbar;
        private CustomHorizontalScrollbar hScrollbar;
        private PanelEx pnlList;
        private ListViewEx listview;
        private System.Windows.Forms.Button btn_frist;
        private System.Windows.Forms.Button btn_last;
        private System.Windows.Forms.Button btn_prev;
        private System.Windows.Forms.Button btn_next;
        private System.Windows.Forms.Label txtPaging_text;
        private System.Windows.Forms.NumericUpDown updown_perpage;
        private System.Windows.Forms.Label txtPerPage_text;
        private ComboBoxEx cbbNowPage;
        private System.Windows.Forms.Button btn_rowapply;
    }
}

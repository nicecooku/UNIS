/* 2015-3-31 Created by kyc
 * 리스트 카운트가 화면(Height)을 넘어가지 않을 경우 List Vertical Scrollbar 보이지 않게 변경
 * Vertical Scrollbar Visibled에 따른 이미지 처리
 * Horizontal Scroll 마우스 이동 시 흔들림 현상 수정
 * Mouse 리스트뷰 Item over시 Ground Rectangle Draw
 *  
 * 2015-05-18 column sort
 * asc, desc "v" "^" display on columns

 **/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using unis.common;
using unis.common.file_IO;
using unis.datamodel;

namespace unis.controls
{
    public partial class ListViewCustomEx : UserControl
    {
        public delegate void SelectedIndexChangedDelegate(object sender, EventArgs e);
        public event SelectedIndexChangedDelegate onSelectedIndexChanged;

        public delegate void PageButtonClickDelegate(object sender, EventArgs e);
        public event PageButtonClickDelegate onPageChanged;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);


        private enum ScrollBarDirection
        {
            SB_HORZ = 0,
            SB_VERT = 1,
            SB_CTL = 2,
            SB_BOTH = 3
        }

        /// <summary>
        /// 수직 스크롤 넓이
        /// </summary>
        const int VSCROLL_WIDTH = 20;
        /// <summary>
        /// 수평 스크롤 높이
        /// </summary>
        const int HSCROLL_HEIGHT = 20;

        const int PAGE_BUTTON = 23;

        /// <summary>
        /// 현재 선택된 컬럼 헤더
        /// </summary>
        ColumnHeaderEx m_selectCtr;

        /// <summary>
        /// 마지막 헤더 컬럼
        /// </summary>
        ColumnHeaderEx m_lastHeadColumn = new ColumnHeaderEx();

        /// <summary>
        /// 전체 헤더컬럼 넓이
        /// </summary>
        private int m_TotalHeadColWidth;

        /// <summary>
        /// Column Header 높이
        /// </summary>
        int m_ColumnHeaderHeight = 20;

        /// <summary>
        /// 사용자 관리만 페이징들어갈것임으로 페이징UI 사용자관리 TRUE일떄만 보임
        /// </summary>
        bool m_bPaging = false;
        [Category("Paging")]
        [Description("Paging Use")]
        public bool Paging
        {
            get { return m_bPaging;  }
            set
            {
                m_bPaging = value;
                txtPerPage_text.Visible = m_bPaging;
                btn_frist.Visible = m_bPaging;
                btn_prev.Visible = m_bPaging;
                btn_next.Visible = m_bPaging;
                btn_last.Visible = m_bPaging;
                txtPaging_text.Visible = m_bPaging;
                updown_perpage.Visible = m_bPaging;
                cbbNowPage.Visible = m_bPaging;
                btn_rowapply.Visible = m_bPaging;
            }
        }

        bool m_bVisitor = false;
        public bool Visitor
        {
            get { return m_bVisitor; }
            set { m_bVisitor = value; }
        }

        int m_ListViewItemRectHeight;

        public static int m_TotalRec; //전체 개수
        public int m_PageRowCount = 1000; //페이지당 보여지는 개수 
        public int PageRowCount
        {
            get { return m_PageRowCount; }
            set
            {
                m_PageRowCount = value;
                updown_perpage.Value = value;
            }
        }
        public int m_Page = 1; //현재 페이지
        public int m_TotalPages; // 전체 페이지 개수
        public int m_RecStart; //Variable for Getting Every Page Starting Record Index
        public int m_RecEnd; //Variable for Getting Every Page End Record Index
        
        public int m_AllUserCount = 0;
        public int m_AllColumnCount= 0;


        /// <summary>
        /// List Columns
        /// </summary>
        private List<ColumnHeaderEx> m_columns = new List<ColumnHeaderEx>();

        
        [Category("ListViewCustomEx")]
        [Description("Column Headers")]
        public ColumnHeaderEx[] Columns
        {
            get { return m_columns.ToArray(); }
            set { m_columns = value.ToList(); }
        }

        [Category("ListViewCustomEx")]
        [Description("Column Header Size")]
        [DefaultValue(20)]
        public int ColumnHeaderHeight
        {
            get { return m_ColumnHeaderHeight; }
            set
            {
                if (value < 5)
                    ColumnHeaderHeight = 5;
                else
                    m_ColumnHeaderHeight = value;

                listview.Location = new Point(0, m_ColumnHeaderHeight + 1);
                listview.Size = new Size(this.pnlList.Width, this.pnlList.Height - m_ColumnHeaderHeight - 1);

                vScrollbar.Location = new Point(this.Width - VSCROLL_WIDTH - 1, 1);
                vScrollbar.Size = new Size(VSCROLL_WIDTH, this.Height - 2);

            }
        }

        [Category("ListViewCustomEx")]
        [Description("Back Color")]
        public Color ListBackColor
        {
            get { return listview.BackColor; }
            set
            {
                listview.BackColor = value;
            }
        }

        [Category("ListViewCustomEx")]
        [Description("GridLines Color")]
        public Color GridLinesColor
        {
            get { return listview.GridLinesColor; }
            set
            {
                listview.GridLinesColor = value;
            }
        }

        [Category("ListViewCustomEx")]
        [Description("Sort List")]
        public bool SortList
        {
            get { return listview.SortList; }
            set
            {
                listview.SortList = value;
            }
        }

        [Category("ListViewCustomEx")]
        [Description("CheckBoxes")]
        public bool CheckBoxes
        {
            get { return listview.CheckBoxes; }
            set
            {
                listview.CheckBoxes = value;
            }
        }

        [Category("ListViewCustomEx")]
        [Description("MultiSelect")]
        public bool MultiSelect
        {
            get { return listview.MultiSelect; }
            set { listview.MultiSelect = value; }
        }

        [Category("ListViewCustomEx")]
        [Description("ContextMenu")]
        public ContextMenuStrip ListContextMenu
        {
            get
            {
                return listview.ContextMenuStrip;
            }
            set
            {
                listview.ContextMenuStrip = value;
            }
        }

        [Category("ListViewCustomEx")]
        [Description("SmallImageList")]
        public ImageList SmallImageList
        {
            get { return listview.SmallImageList; }
            set { listview.SmallImageList = value; }
        }

        [Category("ListViewCustomEx")]
        [Description("Mouse Hover List Rectangle Event")]
        public bool MouseHoverRecEvent
        {
            get;
            set;
        }

        [Category("ListViewCustomEx")]
        [Description("Hide Selected")]
        public bool HideSelection
        {
            get { return listview.HideSelection; }
            set { listview.HideSelection = value; }
        }

        public bool SaveTextFile(string path, int startidx, bool ignoreCheckBox)
        {
            return listview.SaveTextFile(path, startidx, ignoreCheckBox);
        }

        public void AddColumn(ColumnHeaderEx ce)
        {
            m_columns.Add(ce);
        }

        public void ClearColumns()
        {
            if (m_columns == null) return;

            for (int i = pnlList.Controls.Count - 1; i >= 0; i--)
            {
                if (pnlList.Controls[i] is ColumnHeaderEx)
                {
                    //Control ctr = pnlList.Controls[i];
                    pnlList.Controls.RemoveAt(i);
                    //ctr.Dispose();
                }
            }

            m_columns.Clear();
            Array.Clear(Columns, 0, Columns.Length);
            listview.Columns.Clear();
            //Invalidate();
        }

        public ListView.ListViewItemCollection Items
        {
            get { return listview.Items; }
        }

        public void AddItem(ListViewItem item)
        {
            listview.Items.Add(item);

            this.vScrollbar.Minimum = 0;
            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1;
            this.vScrollbar.SmallChange = 10;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

            int nListViewHeight = m_ListViewItemRectHeight * listview.Items.Count;
            if (this.Height - ColumnHeaderHeight < nListViewHeight && this.vScrollbar.Visible == false)
            {
                //this.vScrollbar.Visible = true;
                UpdateSizeAndLocation();
            }
            else if (this.Height - ColumnHeaderHeight > nListViewHeight && this.vScrollbar.Visible == true)
            {
                UpdateSizeAndLocation();
            }

            // 테스트
            //listview.Height = nListViewHeight;
            //this.vScrollbar.Minimum = 0;
            //this.vScrollbar.Maximum = this.pnlList.DisplayRectangle.Height;
            //this.vScrollbar.LargeChange = vScrollbar.Maximum / vScrollbar.Height + this.pnlList.Height;
            //this.vScrollbar.SmallChange = 15;
            //this.vScrollbar.Value = Math.Abs(this.pnlList.AutoScrollPosition.Y);
        }

        public void AddRangeItem(ListViewItem[] lvis)
        {
            if (lvis == null || lvis.Length < 1) return;

            listview.BeginUpdate();
            listview.Items.AddRange(lvis);
            listview.EndUpdate();

            m_ListViewItemRectHeight = listview.GetItemRect(0).Height; 

            this.vScrollbar.Minimum = 0;
            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1; // vScrollbar.Maximum / listview.GetItemRect(0).Height + listview.Height;// 1;
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

            int nListViewHeight = m_ListViewItemRectHeight * listview.Items.Count;
            if (this.Height - ColumnHeaderHeight < nListViewHeight && this.vScrollbar.Visible == false)
            {
                //this.vScrollbar.Visible = true;
                UpdateSizeAndLocation();
            }
            else if (this.Height - ColumnHeaderHeight > nListViewHeight && this.vScrollbar.Visible == true)
            {
                UpdateSizeAndLocation();
            }

            // 테스트
            //listview.Height = nListViewHeight;
            //this.vScrollbar.Minimum = 0;
            //this.vScrollbar.Maximum = this.pnlList.DisplayRectangle.Height;
            //this.vScrollbar.LargeChange = vScrollbar.Maximum / vScrollbar.Height + this.pnlList.Height;
            //this.vScrollbar.SmallChange = 15;
            //this.vScrollbar.Value = Math.Abs(this.pnlList.AutoScrollPosition.Y);            
        }

        public void AddComboPage()
        {
            this.SafeInvoke(l =>
            {
                cbbNowPage.Items.Clear();
                for (int i = 1; i < m_TotalPages + 1; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Text = i.ToString();
                    item.Value = i;
                    cbbNowPage.Items.Add(item);
                }

                txtPaging_text.Text = " to " + m_TotalPages;
            });
        }
        //사용안함
        DataTable m_table = new DataTable();
        public void AddDatatable(ListViewItem lvi, int nIndex, int nTotalCount, bool visitor = false)
        {
            m_AllColumnCount = listview.Columns.Count;

            if (nIndex == 0)
            {
                m_table.Columns.Clear();
                m_table.Rows.Clear();
                m_table = new DataTable();
                foreach (ColumnHeader item in listview.Columns)
                {
                    m_table.Columns.Add(item.Text);
                }
            }

            var cells = new object[m_AllColumnCount];
            for (var i = 0; i < m_AllColumnCount; i++)
            {
                cells[i] = lvi.SubItems[i].Text;
            }

            m_table.Rows.Add(cells);

            //로딩 하다가 첫번째 페이지먼저 보여준 후 다음꺼 전체 로딩
            if ( nIndex == m_PageRowCount || nTotalCount == nIndex +1 )
            {
                this.SafeInvoke(l =>
                {
                    m_AllUserCount = nTotalCount;
                    m_TotalRec = m_AllUserCount;

                    m_TotalPages = m_TotalRec / m_PageRowCount;
                    if (m_TotalRec % m_PageRowCount > 0)
                        m_TotalPages++;

                    cbbNowPage.Items.Clear();
                    for (int i = 1; i < m_TotalPages + 1; i++)
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Text = i.ToString();
                        item.Value = i;
                        cbbNowPage.Items.Add(item);
                    }
                    //cbbNowPage.SelectedIndex = 0;
                    txtPaging_text.Text = " to " + m_TotalPages;

                    MovePage();
                });
            }
        }
        //사용안함
        public void AddRangeItemUserList(ListViewItem[] lvis, int nCount)  
        {
            if (lvis == null || lvis.Length < 1) return;

            m_table = new DataTable();

            m_AllColumnCount = listview.Columns.Count;
            ///DataTable 만들기
            foreach (ColumnHeader item in listview.Columns)
            {
                m_table.Columns.Add(item.Text);
            }
            foreach (ListViewItem item in lvis)
            {
                var cells = new object[m_AllColumnCount];
                for (var i = 0; i < m_AllColumnCount; i++)
                {
                    cells[i] = item.SubItems[i].Text;                    
                }
                
                m_table.Rows.Add(cells);
            }
            ///

            m_Page = 1; //이곳은 처음시작되는곳임으로 페이지 무조건 1
            m_AllUserCount = nCount;
            m_TotalRec = nCount;

            m_TotalPages = m_TotalRec / m_PageRowCount;
            if (m_TotalRec % m_PageRowCount > 0)
                m_TotalPages++;

            int l = (m_Page - 1) * m_PageRowCount;
            int k = m_Page * m_PageRowCount;
            m_RecStart = l + 1;
            if (k > m_TotalRec)
                m_RecEnd = m_TotalRec;
            else
                m_RecEnd = k;

            int m = 0;
            for(;l < k ; l++)
            {
                if (l >= m_TotalRec)
                    break;

                listview.Items.Add(m_table.Rows[l][0].ToString(), 0);
                for( int j = 1; j <= m_AllColumnCount - 1; j++)
                {
                    if(!System.Convert.IsDBNull(m_table.Rows[l][j]))
                    {
                        listview.Items[m].SubItems.Add(m_table.Rows[l][j].ToString());
                        //if( m_table.Rows[l][13].ToString() == "0" && m_table.Rows[l][14].ToString() == "0" && m_table.Rows[l][15].ToString() == "0")
                        //    listview.Items[m].ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);
                    }
                }
                m++;
            }          

            m_ListViewItemRectHeight = listview.GetItemRect(0).Height;

            this.vScrollbar.Minimum = 0;
            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1;
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

            int nListViewHeight = m_ListViewItemRectHeight * listview.Items.Count;
            if (this.Height - ColumnHeaderHeight < nListViewHeight && this.vScrollbar.Visible == false)
            {
                UpdateSizeAndLocation();
            }
            else if (this.Height - ColumnHeaderHeight > nListViewHeight && this.vScrollbar.Visible == true)
            {
                UpdateSizeAndLocation();
            }

            for (int i = 1; i < m_TotalPages + 1; i++)
            {
                ComboBoxItem item = new ComboBoxItem();
                item.Text = i.ToString();
                item.Value = i;
                cbbNowPage.Items.Add(item);                
            }
            cbbNowPage.SelectedIndex = 0;
            txtPaging_text.Text = " to "+ m_TotalPages;
        }
        //사용안함
        public void MovePage()
        {
            try
            {
                m_TotalRec = m_AllUserCount;

                listview.Items.Clear();

                m_TotalPages = m_TotalRec / m_PageRowCount;
                if (m_TotalRec % m_PageRowCount > 0)
                    m_TotalPages++;

                int l = (m_Page - 1) * m_PageRowCount;
                int k = m_Page * m_PageRowCount;
                m_RecStart = l + 1;
                if (k > m_TotalRec)
                    m_RecEnd = m_TotalRec;
                else
                    m_RecEnd = k;

                int m = 0;
                for (; l < k; l++)
                {
                    if (l >= m_TotalRec)
                        break;

                    listview.Items.Add(m_table.Rows[l][0].ToString(), 0);
                    for (int j = 1; j <= m_AllColumnCount - 1; j++)
                    {
                        if (!System.Convert.IsDBNull(m_table.Rows[l][j]))
                        {
                            
                            listview.Items[m].SubItems.Add(m_table.Rows[l][j].ToString());
                            //if (m_bVisitor)
                            //{
                            //    if (m_table.Rows[l][12].ToString() == "0" && m_table.Rows[l][13].ToString() == "0")
                            //        listview.Items[m].ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);
                            //}
                            //else
                            //{
                            //    if (m_table.Rows[l][13].ToString() == "0" && m_table.Rows[l][14].ToString() == "0" && m_table.Rows[l][15].ToString() == "0")
                            //        listview.Items[m].ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);
                            //}
                        }
                    }
                    m++;
                }

                m_ListViewItemRectHeight = listview.GetItemRect(0).Height;
                this.vScrollbar.Minimum = 0;
                this.vScrollbar.Maximum = listview.Items.Count;
                this.vScrollbar.LargeChange = 1;
                this.vScrollbar.SmallChange = 1;
                this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

                int nListViewHeight = m_ListViewItemRectHeight * listview.Items.Count;
                if (this.Height - ColumnHeaderHeight < nListViewHeight && this.vScrollbar.Visible == false)
                {
                    UpdateSizeAndLocation();
                }
                else if (this.Height - ColumnHeaderHeight > nListViewHeight && this.vScrollbar.Visible == true)
                {
                    UpdateSizeAndLocation();
                }

                cbbNowPage.SelectedIndex = m_Page - 1;
                txtPaging_text.Text = " to " + m_TotalPages;
            }
            catch
            {

            }
        }

        public void RefreshPage()
        {
            m_ListViewItemRectHeight = listview.GetItemRect(0).Height;
            this.vScrollbar.Minimum = 0;
            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1;
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

            int nListViewHeight = m_ListViewItemRectHeight * listview.Items.Count;
            if (this.Height - ColumnHeaderHeight < nListViewHeight && this.vScrollbar.Visible == false)
            {
                UpdateSizeAndLocation();
            }
            else if (this.Height - ColumnHeaderHeight > nListViewHeight && this.vScrollbar.Visible == true)
            {
                UpdateSizeAndLocation();
            }

            cbbNowPage.SelectedIndex = m_Page - 1;
            txtPaging_text.Text = " to " + m_TotalPages;
        }

        public void InsertItems(int idx, ListViewItem lvi)
        {
            listview.Items.Insert(idx, lvi);

            m_ListViewItemRectHeight = listview.GetItemRect(0).Height;
            this.vScrollbar.Minimum = 0;
            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1;
            this.vScrollbar.SmallChange = 10;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

            int nListViewHeight = m_ListViewItemRectHeight * listview.Items.Count;
            if (this.Height - ColumnHeaderHeight < nListViewHeight && this.vScrollbar.Visible == false)
            {
                UpdateSizeAndLocation();
            }
            else if (this.Height - ColumnHeaderHeight > nListViewHeight && this.vScrollbar.Visible == true)
            {
                UpdateSizeAndLocation();
            }
        }

        public void InsertItem(int idx, ListViewItem item)
        {
            if (idx < 0 || item == null) return;

            listview.Items.Insert(idx, item);

            m_ListViewItemRectHeight = listview.GetItemRect(0).Height;
            this.vScrollbar.Minimum = 0;
            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1;
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);
        }

        public void InsertItemUserList(int idx, ListViewItem item)
        {
            if (idx < 0 || item == null) return;

            DataRow dtRow = m_table.NewRow();
            var cells = new object[m_AllColumnCount];
            for (var i = 0; i < m_AllColumnCount; i++)
            {                                
                cells[i] = item.SubItems[i].Text;
                dtRow[i] = item.SubItems[i].Text;
            }

            m_table.Rows.InsertAt(dtRow, idx);
            listview.Items.Insert(idx, item);
            listview.Items[idx].ForeColor = item.ForeColor;
            m_AllUserCount = m_table.Rows.Count;

            //m_table.Rows.Add(cells);
            //m_table.DefaultView.Sort = "TDS_UNIQUEID ASC";

            this.vScrollbar.Maximum = listview.Items.Count;
            this.vScrollbar.LargeChange = 1;
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.Value = Math.Abs(this.listview.AutoScrollOffset.Y);

            m_TotalPages = m_TotalRec / m_PageRowCount;
            txtPaging_text.Text = " to " + m_TotalPages;
        }

        public void DeleteItemUserList(int nIndex)
        {
            m_table.Rows[nIndex].Delete();

            m_AllUserCount = m_table.Rows.Count;

            m_TotalPages = m_TotalRec / m_PageRowCount;
            txtPaging_text.Text = " to " + m_TotalPages;
        }

        public void ClearItems()
        {
            listview.Items.Clear();
            UpdateSizeAndLocation();
        }

        public ListView.CheckedListViewItemCollection CheckedItems
        {
            get { return listview.CheckedItems; }
        }

        public ListView.SelectedIndexCollection SelectedIndices
        {
            get { return listview.SelectedIndices; }
        }

        public ListView.SelectedListViewItemCollection SelectedItems
        {
            get { return listview.SelectedItems; }
        }


        public void BeginUpdate()
        {
            listview.BeginUpdate();
        }

        public void EndUpdate()
        {
            listview.EndUpdate();
        }

        public void Preview(string docName)
        {
            listview.Preview(docName);
        }

        public void PageSetup()
        {
            listview.PageSetup();
        }

        public void Print(string title)
        {
            listview.Print(title);
        }

        public void SortColumn(int idx)
        {
            listview.SortColumn(idx);
        }

        public void SortColumn(int idx, bool asc)
        {
            listview.SortColumn(idx, asc);
        }
        
        public ListViewCustomEx()
        {
            InitializeComponent();

            this.MouseWheel += new MouseEventHandler(listViewCustomEx_MouseWheel);
            this.listview.MouseWheel += new MouseEventHandler(listview_MouseWheel);


            //try
            //{
            //    Region = System.Drawing.Region.FromHrgn(WinAPI.CreateRoundRectRgn(0, 0, Width, Height, 5, 5));
            //}
            //catch { }
            //cbbNowPage.Items.Clear();
            //ComboBoxItem item = new ComboBoxItem();
            //item.Text = "1";
            //item.Value = "0";
            //cbbNowPage.Items.Add(item);

            //txtPaging_text.Text = " to 1";
        }


        private void ListViewCustomEx_Load(object sender, EventArgs e)
        {
            listview.Message = "There are no items to show in this view";

            UpdateSizeAndLocation();

            vScrollbar.RowItemHeight = listview.Items.Count > 0 ? listview.GetItemRect(0).Height : 31;

            if(m_bPaging)
            {
                txtPerPage_text.Visible = true;
                updown_perpage.Value = m_PageRowCount;
                btn_frist.Visible = true;
                btn_prev.Visible = true;
                btn_next.Visible = true;
                btn_last.Visible = true;
                txtPaging_text.Visible = true;
                updown_perpage.Visible = true;
                cbbNowPage.Visible = true;
            }
        }
        
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                //base.Font = new System.Drawing.Font(value.Name, listview.Font.Size, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
                base.Font = value;
            }
        }
        //[Category("ListViewCustomEx")]
        //[Description("Font Name")]
        //public string FontName
        //{
        //    get { return listview.Font.Name; }
        //    set { listview.Font = new System.Drawing.Font(FontName, listview.Font.Size, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129))); }
        //}

        public void UpdateColumns()
        {
            if (m_columns == null) return;

            m_TotalHeadColWidth = 0;
            for (int i = 0; i < m_columns.Count; i++)
            {
                ColumnHeader colHeader = new ColumnHeader();
                colHeader.Text = m_columns[i].ColumnText;
                colHeader.Width = m_columns[i].Width;
                colHeader.TextAlign = HorizontalAlignment.Center;
                listview.Columns.Add(colHeader);

                m_columns[i].BackColor = Color.FromArgb(55, 53, 67);
                m_columns[i].ColumnIndex = i;
                m_columns[i].Size = new Size(m_columns[i].Size.Width, ColumnHeaderHeight);
                m_columns[i].lblText.MouseClick += new MouseEventHandler(ListViewCustomEx_MouseClick);
                m_columns[i].lblText.MouseDown += new MouseEventHandler(ListViewCustomEx_MouseDown);
                m_columns[i].lblText.MouseMove += new MouseEventHandler(ListViewCustomEx_MouseMove);
                m_columns[i].lblText.MouseUp += new MouseEventHandler(ListViewCustomEx_MouseUp);
                m_columns[i].lblText.MouseLeave += new EventHandler(lblText_MouseLeave);
                m_columns[i].lblText.MouseDoubleClick += new MouseEventHandler(lblText_MouseDoubleClick);
                int nStartLocation = 0;
                if (i > 0)
                {
                    for (int j = 0; j < i; j++)
                    {
                        nStartLocation += m_columns[j].Width;
                    }
                }
                m_columns[i].Location = new Point(nStartLocation, 0);
                this.pnlList.Controls.Add(m_columns[i]);

                m_TotalHeadColWidth += m_columns[i].Width;
            }

            if (m_columns.Count > 0)
            {
                m_lastHeadColumn.BackColor = Color.FromArgb(55, 53, 67);
                m_lastHeadColumn.ColumnIndex = m_columns.Count;
                m_lastHeadColumn.Size = new Size(VSCROLL_WIDTH, ColumnHeaderHeight);
                if (this.Width > m_TotalHeadColWidth + VSCROLL_WIDTH)
                {
                    m_lastHeadColumn.Width = this.Width - m_TotalHeadColWidth;// m_lastHeadColumn.Location.X;
                    //m_TotalHeadColWidth += m_lastHeadColumn.Width;

                }
                else
                {
                    m_lastHeadColumn.Width = VSCROLL_WIDTH;
                    //m_TotalHeadColWidth += m_lastHeadColumn.Width;
                }

                m_lastHeadColumn.lblText.Text = "";
                m_lastHeadColumn.Name = "Empty";
                m_lastHeadColumn.lblText.MouseMove += new MouseEventHandler(ListViewCustomEx_MouseMove);

                int nStartLocation = 0;

                for (int j = 0; j < m_columns.Count; j++)
                {
                    nStartLocation += m_columns[j].Width;
                }

                m_lastHeadColumn.Location = new Point(nStartLocation, 0);
                this.pnlList.Controls.Add(m_lastHeadColumn);

                m_TotalHeadColWidth += m_lastHeadColumn.Width;
            }

            //UpdateSizeAndLocation();
        }

        void ListViewCustomEx_MouseClick(object sender, MouseEventArgs e)
        {
            if (m_selectCtr != null) return;
            ColumnHeaderEx ctr = (ColumnHeaderEx)(((Control)sender).Parent);
            string strAscend = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ASCEND);
            string strDescend = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_DESCEND);
            //int nAscend = strAscend.Length;
            //int nDescend = strDescend.Length;

            if (ctr.ColumnIndex == 0 && this.listview.CheckBoxes)
            {
                listview.CheckAllItems();

                if (listview.isAllCheck)
                    ctr.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLSELECT);//"▣";
                else
                    ctr.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);//"□";
            }
            else if (this.SortList)
            {
                bool isAsc;
                if ( this.Paging )
                {
                    isAsc = listview.SortColumnByPaging(ctr.ColumnIndex, m_table);
                    if (isAsc)
                    {
                        DataView dvDefault = m_table.DefaultView;
                        dvDefault.Sort = "ID DESC";
                        m_table = dvDefault.ToTable();
                        //m_table.DefaultView.Sort = "ID DESC";
                    }
                    else
                    {
                        DataView dvDefault = m_table.DefaultView;
                        dvDefault.Sort = "ID ASC";
                        m_table = dvDefault.ToTable();
                    }
                    MovePage();
                }
                else
                    isAsc = listview.SortColumn(ctr.ColumnIndex);

                if (isAsc) // 오름차순 정렬되어 있음
                {
                    /*
                    if (ctr.ColumnText.Substring(0, 1) == "▽")
                        ctr.ColumnText = string.Format("△{0}", ctr.ColumnText.Substring(1, ctr.ColumnText.Length - 1));
                    else
                        ctr.ColumnText = string.Format("△{0}", ctr.ColumnText);
                    */

                    //if (ctr.ColumnText.Substring(0, 1) == MultiLanguage.GetText(MultiLanUnique.TDS_MARK_DESCEND))

                    if (ctr.ColumnText.Length > strDescend.Length && ctr.ColumnText.Substring(0, strDescend.Length) == strDescend)
                        ctr.ColumnText = string.Format("{0}{1}", strAscend, ctr.ColumnText.Substring(strDescend.Length, ctr.ColumnText.Length - strDescend.Length));
                    else
                        ctr.ColumnText = string.Format("{0}{1}", strAscend, ctr.ColumnText);
                }
                else
                {
                    /*
                    if (ctr.ColumnText.Substring(0, 1) == "△")
                    {
                        ctr.ColumnText = string.Format("▽{0}", ctr.ColumnText.Substring(1, ctr.ColumnText.Length - 1));
                    }
                    else
                        ctr.ColumnText = string.Format("▽{0}", ctr.ColumnText);
                   */
                    //if (ctr.ColumnText.Substring(0, 1) == MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ASCEND))
                    if (ctr.ColumnText.Length > strAscend.Length && ctr.ColumnText.Substring(0, strAscend.Length) == strAscend)
                    {
                        ctr.ColumnText = string.Format("{0}{1}", strDescend, ctr.ColumnText.Substring(strAscend.Length, ctr.ColumnText.Length - strAscend.Length));
                    }
                    else
                        ctr.ColumnText = string.Format("{0}{1}", strDescend, ctr.ColumnText);

                }

                for (int nColumnIdx = listview.CheckBoxes ? 1 : 0; nColumnIdx < m_columns.Count; nColumnIdx++)
                {
                    if (ctr.ColumnIndex == nColumnIdx) continue;
                    /*
                    if (m_columns[i].ColumnText.Substring(0, 1) == "△" || m_columns[i].ColumnText.Substring(0, 1) == "▽")
                        m_columns[i].ColumnText = m_columns[i].ColumnText.Substring(1, m_columns[i].ColumnText.Length - 1);
                    */

                    if ((m_columns[nColumnIdx].ColumnText.Length > strAscend.Length && m_columns[nColumnIdx].ColumnText.Substring(0, strAscend.Length) == strAscend)
                        || (m_columns[nColumnIdx].ColumnText.Length > strDescend.Length && m_columns[nColumnIdx].ColumnText.Substring(0, strDescend.Length) == strDescend))
                        m_columns[nColumnIdx].ColumnText = m_columns[nColumnIdx].ColumnText.Substring(strAscend.Length, m_columns[nColumnIdx].ColumnText.Length - strAscend.Length);

                }
            }



        }

        void lblText_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (m_selectCtr == null) return;

            m_TotalHeadColWidth = 0;

            ColumnHeaderEx ctr = (ColumnHeaderEx)(((Control)sender).Parent);
            using (Graphics g = listview.CreateGraphics())
            {
                // Measure string.
                SizeF stringSize = g.MeasureString(ctr.ColumnText, listview.Font);
                ctr.Width = stringSize.Width > 5 ? (int)stringSize.Width + 5 : 5;
            }

            // 컬럼 사이즈 업데이트
            for (int i = 0; i < m_columns.Count; i++)
            {
                listview.Columns[i].Width = m_columns[i].Width;
                m_TotalHeadColWidth += m_columns[i].Width;
                if (i > 0)
                {
                    int nStartLocation = (m_columns[i - 1].Location.X + m_columns[i - 1].Width);
                    m_columns[i].Location = new Point(nStartLocation, 0);
                }
            }
            m_lastHeadColumn.Location = new Point(m_columns[m_columns.Count - 1].Location.X + m_columns[m_columns.Count - 1].Width, 0);
            if (this.Width > m_TotalHeadColWidth + VSCROLL_WIDTH)
            {
                m_lastHeadColumn.Width = this.Width - m_lastHeadColumn.Location.X;
                m_TotalHeadColWidth += m_lastHeadColumn.Width;
            }
            else
            {
                m_lastHeadColumn.Width = VSCROLL_WIDTH;
                m_TotalHeadColWidth += m_lastHeadColumn.Width;
            }
            UpdateSizeAndLocation();
        }

        void ListViewCustomEx_MouseUp(object sender, MouseEventArgs e)
        {
            if (m_selectCtr != null && bIsSelected)
            {
                m_selectCtr = null;
                bIsSelected = false;
            }
        }

        void lblText_MouseLeave(object sender, EventArgs e)
        {
            m_selectCtr = null;
            bIsSelected = false;
            this.Cursor = System.Windows.Forms.Cursors.Default;
        }

        void ListViewCustomEx_MouseMove(object sender, MouseEventArgs e)
        {
            if (m_selectCtr != null && bIsSelected)
            {
                bool bStart = false;
                m_TotalHeadColWidth = 0;
                for (int i = 0; i < m_columns.Count; i++)
                {
                    if (m_columns[i] == m_selectCtr)
                    {
                        int nX = e.X;
                        if (nX < 5)
                            nX = 5;

                        listview.Columns[i].Width = nX;
                        m_columns[i].Width = nX;
                        bStart = true;
                    }

                    if (bStart)
                    {
                        int nStartLocation = 0;
                        if (i > 0)
                        {
                            nStartLocation = m_columns[i - 1].Location.X + m_columns[i - 1].Width;
                            m_columns[i].Location = new Point(nStartLocation, 0);
                        }

                    }
                    m_TotalHeadColWidth += m_columns[i].Width;
                }

                m_lastHeadColumn.Location = new Point(m_columns[m_columns.Count - 1].Location.X + m_columns[m_columns.Count - 1].Width, 0);
                if (this.Width > m_TotalHeadColWidth + VSCROLL_WIDTH)
                {
                    m_lastHeadColumn.Width = this.Width - m_lastHeadColumn.Location.X;
                    m_TotalHeadColWidth += m_lastHeadColumn.Width;

                }
                else
                {
                    m_lastHeadColumn.Width = VSCROLL_WIDTH;
                    m_TotalHeadColWidth += m_lastHeadColumn.Width;
                }

                UpdateSizeAndLocation(); // 위치 및 사이즈 재 조정
            }
            else
            {
                ColumnHeaderEx ctr = (ColumnHeaderEx)(((Control)sender).Parent);

                //if ((ctr.Width - 5 < e.X || e.X < 5) && ctr.Name != "Empty")
                //{
                //    this.Cursor = System.Windows.Forms.Cursors.VSplit;
                //    if (ctr.Width - 5 < e.X)
                //    {
                //        m_selectCtr = ctr;
                //    }
                //    else if (e.X < 5)
                //    {
                //        if (ctr.ColumnIndex > 0)
                //            m_selectCtr = ColumnHeaders[ctr.ColumnIndex - 1];
                //    }
                //}
                if (ctr.Width - 5 < e.X && ctr.Name != "Empty")
                {
                    this.Cursor = System.Windows.Forms.Cursors.VSplit;
                    m_selectCtr = ctr;
                }
                else
                {
                    this.Cursor = System.Windows.Forms.Cursors.Default;
                    m_selectCtr = null;
                }
            }

            Invalidate();
        }

        bool bIsSelected = false;
        void ListViewCustomEx_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_selectCtr != null)
            {
                bIsSelected = true;
            }
        }



        private void lsv_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            // 중복 사용됨?
            for (int i = 0; i < listview.Columns.Count; i++)
            {
                m_columns[i].Size = new Size(listview.Columns[i].Width, 20);
                m_columns[i].BackColor = Color.FromArgb(100 + i * 10, 100 + i * 10, 100 + i * 10);
                int nStartLocation = 0;
                if (i > 0)
                {
                    for (int j = 0; j < i; j++)
                    {
                        nStartLocation += listview.Columns[j].Width;
                    }
                }
                m_columns[i].Location = new Point(nStartLocation, 0);
                m_columns[i].Invalidate();
            }
        }

        private void vScrollbar_Scroll(object sender, EventArgs e)
        {
            if (vScrollbar.Value < 0 || vScrollbar.Value >= listview.Items.Count)
                return;


            //int nIdx = vScrollbar.Value / m_ListViewItemRectHeight;

            listview.CurRectSize = new Rectangle();
            listview.EnsureVisible(vScrollbar.Value);

            System.Diagnostics.Trace.WriteLine(vScrollbar.Value.ToString());

            // test (rectangle method)
            //pnlList.AutoScrollPosition = new Point(0, vScrollbar.Value);
            //vScrollbar.Invalidate();
            //Application.DoEvents();

            //for (int i = 0; i < Columns.Length; i++)
            //{
            //    Columns[i].Location = new Point(Columns[i].Location.X, 0);
            //}
            // end test (rectangle method)

        }

        private void hScrollbar_Scroll(object sender, EventArgs e)
        {
            this.pnlList.AutoScrollPosition = new Point(hScrollbar.Value, 0);

            Point pHS = hScrollbar.Location;
            pHS.X = 1;// this.Width - hScrollbar.Size.Width - 20;
            hScrollbar.Location = pHS;

            //if (hScrollbar.GrabScroll || !m_isVScrollVisible)
            //    vScrollbar.Visible = false;
            //else
            //{
            //    Point pVS = vScrollbar.Location;
            //    pVS.X = this.Width - vScrollbar.Size.Width - 1;
            //    vScrollbar.Location = pVS; ;

            //    vScrollbar.Visible = true;
            //}

            listview.Focus(); // 마우스 클릭 시 리스트 처음 화면으로 이동을 방지하기 위해 포커스 넣어줌
        }

        void listViewCustomEx_MouseWheel(object sender, MouseEventArgs e)
        {
            if (vScrollbar.Value < 0 || vScrollbar.Value > listview.Items.Count)
                return;

            if (e.Delta >= 0)
                vScrollbar.Value -= 10;
            else
                vScrollbar.Value += 10;

            //int nIdx = vScrollbar.Value / listview.GetItemRect(0).Height;

            if (vScrollbar.Value > listview.Items.Count)
                vScrollbar.Value = listview.Items.Count - 1;
            else if (vScrollbar.Value < 0)
                vScrollbar.Value = 0;

            listview.CurRectSize = new Rectangle();
            if (vScrollbar.Value >= listview.Items.Count)
            {
                if (listview.Items.Count == 0)
                    listview.EnsureVisible(listview.Items.Count);
                else
                    listview.EnsureVisible(listview.Items.Count - 1);
            }
            else
                listview.EnsureVisible(vScrollbar.Value);

            System.Diagnostics.Trace.WriteLine(vScrollbar.Value.ToString());
            //UpdateSizeAndLocation();
        }

        void listview_MouseWheel(object sender, MouseEventArgs e)
        {
            if (vScrollbar.Value < 0 || vScrollbar.Value > listview.Items.Count)
                return;

            if (e.Delta >= 0)
                vScrollbar.Value -= 10;
            else
                vScrollbar.Value += 10;

            //int nIdx = vScrollbar.Value / listview.GetItemRect(0).Height;

            if (vScrollbar.Value > listview.Items.Count)
                vScrollbar.Value = listview.Items.Count - 1;
            else if (vScrollbar.Value < 0)
                vScrollbar.Value = 0;

            listview.CurRectSize = new Rectangle();
            if (vScrollbar.Value >= listview.Items.Count)
            {
                if( listview.Items.Count == 0 )
                    listview.EnsureVisible(listview.Items.Count);
                else
                    listview.EnsureVisible(listview.Items.Count - 1);
            }
            else
                listview.EnsureVisible(vScrollbar.Value);

            System.Diagnostics.Trace.WriteLine(vScrollbar.Value.ToString());
            return;

            //listview.Invalidate(PreRectSize);

            ////ListView lsv = (ListView)sender;
            ////if (e.Delta > 0)
            ////    listview.EnsureVisible(lsv.SelectedItems[0].Index + (e.Delta / 120));
            ////else
            ////    listview.EnsureVisible(lsv.SelectedItems[0].Index - (e.Delta / 120));
            ////listview.SelectedItems[8].EnsureVisible();

            //ListView lsv = (ListView)sender;
            //if (e.Delta > 0)
            //{
            //    int idx = lsv.SelectedItems[0].Index - (e.Delta / 120);
            //    if (0 > idx) return;

            //    listview.EnsureVisible(idx);
            //    listview.Items[idx].Selected = true;
            //}
            //else
            //{
            //    int idx = lsv.SelectedItems[0].Index - (e.Delta / 120);
            //    if (listview.Items.Count <= idx) return;

            //    listview.EnsureVisible(idx);
            //    listview.Items[idx].Selected = true;
            //}
        }

        private void listViewCustomEx_Resize(object sender, EventArgs e)
        {
            if (m_lastHeadColumn != null)
            {
                if (m_TotalHeadColWidth <= 0)
                    UpdateTotalColumnSize();
                if (this.Width > m_TotalHeadColWidth)
                {
                    m_TotalHeadColWidth -= m_lastHeadColumn.Width;
                    m_lastHeadColumn.Width = this.Width - m_lastHeadColumn.Location.X;
                    m_TotalHeadColWidth += m_lastHeadColumn.Width;

                }
                else
                {
                    UpdateTotalColumnSize();
                    if (this.Width > m_TotalHeadColWidth)
                    {
                        m_lastHeadColumn.Width = this.Width - m_lastHeadColumn.Location.X;
                        m_TotalHeadColWidth += m_lastHeadColumn.Width;
                    }
                    else
                    {
                        m_lastHeadColumn.Width = VSCROLL_WIDTH;
                        m_TotalHeadColWidth += m_lastHeadColumn.Width;
                        //m_TotalHeadColWidth -= m_lastHeadColumn.Width;
                        //m_lastHeadColumn.Width = this.Width - m_lastHeadColumn.Location.X; //VSCROLL_WIDTH;
                        //m_TotalHeadColWidth += m_lastHeadColumn.Width;
                    }
                }

                UpdateSizeAndLocation();
            }
        }

        private void UpdateSizeAndLocation()
        {
            //int nLastColumnWidth = m_lastHeadColumn.Location.X + m_lastHeadColumn.Width;
            int nListViewHeight = 0;
            if (listview.Items.Count > 0)
                nListViewHeight = m_ListViewItemRectHeight * (listview.Items.Count + 1);

            // 리스트 패널 위치 & 사이즈 변경
            //if (nLastColumnWidth > this.Width && this.Height - ColumnHeaderHeight < nListViewHeight)
            if (m_TotalHeadColWidth > this.Width && this.Height - ColumnHeaderHeight < nListViewHeight)
            {
                pnlList.Width = this.Width - VSCROLL_WIDTH - 2;
                if (m_bPaging)
                    pnlList.Height = this.Height - HSCROLL_HEIGHT - PAGE_BUTTON;
                else
                    pnlList.Height = this.Height - HSCROLL_HEIGHT;
            }
            //else if (nLastColumnWidth > this.Width)
            else if (m_TotalHeadColWidth > this.Width)
            {
                pnlList.Width = this.Width - 2;
                if (m_bPaging)
                    pnlList.Height = this.Height - HSCROLL_HEIGHT - PAGE_BUTTON;
                else
                    pnlList.Height = this.Height - HSCROLL_HEIGHT;
            }
            else if (this.Height - ColumnHeaderHeight < nListViewHeight)
            {
                pnlList.Width = this.Width - VSCROLL_WIDTH - 2;
                pnlList.Height = this.Height - 1;
            }
            else
            {
                pnlList.Width = this.Width - 2;
                pnlList.Height = this.Height - 2;

            }

            // 리스트 사이즈 변경
            listview.Size = new Size(m_TotalHeadColWidth, this.pnlList.Height - m_ColumnHeaderHeight - 2);

            //listview.Size = new Size(m_TotalHeadColWidth, listview.Height);

            //if (this.HorizontalScroll.Visible)
            //{
            //    listview.Width = (m_lastHeadColumn.Location.X + m_lastHeadColumn.Width - pnlList.AutoScrollPosition.X) - VSCROLL_WIDTH - 4;
            //    listview.Height = this.pnlList.Height - m_ColumnHeaderHeight - 2 - HSCROLL_HEIGHT;           
            //}
            //else
            //{
            //    listview.Width = (m_lastHeadColumn.Location.X + m_lastHeadColumn.Width - pnlList.AutoScrollPosition.X) - VSCROLL_WIDTH - 4;
            //    listview.Height = this.Height - m_ColumnHeaderHeight - 2;
            //}

            // 수직 스크롤 위치&사이즈 변경 
            if (this.pnlList.Height - ColumnHeaderHeight < nListViewHeight)
            {
                vScrollbar.Location = new Point(this.Width - VSCROLL_WIDTH - 1, 1);
                if(m_bPaging)
                    vScrollbar.Size = new Size(VSCROLL_WIDTH, pnlList.HorizontalScroll.Visible ? this.Height - HSCROLL_HEIGHT - 2 - PAGE_BUTTON : this.Height - 2);
                else
                    vScrollbar.Size = new Size(VSCROLL_WIDTH, pnlList.HorizontalScroll.Visible ? this.Height - HSCROLL_HEIGHT - 2 : this.Height - 2);

                this.vScrollbar.Visible = true;
            }
            else
            {
                this.vScrollbar.Visible = false;
            }

            //// 수평 스크롤 값 초기화
            if (this.pnlList.HorizontalScroll.Visible)
            {
                // 수평 스크롤 위치&사이즈 변경      
                if(m_bPaging)                  
                    hScrollbar.Location = new Point(1, this.Height - HSCROLL_HEIGHT - PAGE_BUTTON);
                else
                    hScrollbar.Location = new Point(1, this.Height - HSCROLL_HEIGHT);
                if (this.vScrollbar.Visible)
                    hScrollbar.Width = this.Width - VSCROLL_WIDTH - 2;
                else
                    hScrollbar.Width = this.Width - 2;

                this.hScrollbar.Visible = true;
                this.hScrollbar.Maximum = this.pnlList.DisplayRectangle.Width;
                this.hScrollbar.LargeChange = hScrollbar.Maximum / hScrollbar.Width + this.pnlList.Width;  //hScrollbar.Maximum / 15;
                this.hScrollbar.SmallChange = 15;
                this.hScrollbar.Value = Math.Abs(this.pnlList.AutoScrollPosition.X);
            }
            else
            {
                this.hScrollbar.Visible = false;
            }

            //Application.DoEvents();
            //Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            ShowScrollBar(this.Handle, (int)ScrollBarDirection.SB_BOTH, false);

            // 리스트 컨트롤에서 시행
            //if (m.Msg == 0x204) //WM_RBUTTONDOWN   // https://msdn.microsoft.com/ko-kr/library/windows/desktop/ms646242(v=vs.85).aspx
            //    if ((long)m.WParam == 0x0002 /*MK_RBUTTON*/)
            //    {
            //        OnMouseClick(new MouseEventArgs(System.Windows.Forms.MouseButtons.Right, 1, 0, 0, 0));
            //    }

        }

        private void listview_MouseClick(object sender, MouseEventArgs e)
        {
            this.OnMouseClick(e);
        }

        private void listview_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.OnMouseDoubleClick(e);
        }

        private void listview_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (onSelectedIndexChanged != null)
                onSelectedIndexChanged(sender, e);
        }



        private void listview_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyValue == 39) // >>
            //{
            //    if (hScrollbar.Maximum >= hScrollbar.Value + hScrollbar.Width + 15)
            //    {
            //        hScrollbar.Value += 15;
            //        this.AutoScrollPosition = new Point(hScrollbar.Value, 0);
            //    }
            //}
            //else if (e.KeyValue == 37) // <<
            //{
            //    if (0 <= hScrollbar.Value - 15)
            //    {
            //        hScrollbar.Value -= 15;
            //        this.AutoScrollPosition = new Point(hScrollbar.Value, 0);
            //    }
            //}
            //hScrollbar.Visible = false;


        }

        private void UpdateTotalColumnSize()
        {
            m_TotalHeadColWidth = 0;
            // 컬럼 사이즈 업데이트
            for (int i = 0; i < m_columns.Count; i++)
            {
                m_TotalHeadColWidth += m_columns[i].Width;
            }

            //m_TotalHeadColWidth += m_lastHeadColumn.Width;
        }

        private Rectangle PreRectSize { get; set; }
        private void listview_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
        {
            if (!MouseHoverRecEvent) return;

            listview.CurRectSize = new System.Drawing.Rectangle(e.Item.Position.X, e.Item.Position.Y, listview.GetItemRect(0).Width, listview.GetItemRect(0).Height);

            if (listview.CurRectSize.X != PreRectSize.X || listview.CurRectSize.Y != PreRectSize.Y)
            {
                listview.Invalidate(PreRectSize);
                PreRectSize = new Rectangle(listview.CurRectSize.X - 3, listview.CurRectSize.Y - 3, listview.CurRectSize.Width + 6, listview.CurRectSize.Height + 6);
            }
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            if (m_Page == m_TotalPages)
                return;

            if (m_Page < m_TotalPages)
                m_Page++;

            if (onPageChanged != null)
                onPageChanged(sender, e);
            //MovePage();
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            if (m_Page == 1)
                return;

            if (m_Page > 1)
                m_Page--;

            if (onPageChanged != null)
                onPageChanged(sender, e);
            //MovePage();
        }

        private void btn_frist_Click(object sender, EventArgs e)
        {
            if (m_Page == 1)
                return;

            m_Page = 1;

            if (onPageChanged != null)
                onPageChanged(sender, e);
            //MovePage();
        }

        private void btn_last_Click(object sender, EventArgs e)
        {
            if (m_Page == m_TotalPages)
                return;
            m_Page = m_TotalPages;

            if (onPageChanged != null)
                onPageChanged(sender, e);
            //MovePage();
        }

        private void cbbNowPage_KeyPress(object sender, KeyPressEventArgs e)
        {  
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back))) 
            {               
                if(e.KeyChar == Convert.ToChar(Keys.Enter))
                {
                    m_Page = int.Parse(cbbNowPage.Text);

                    if (onPageChanged != null)
                        onPageChanged(sender, e);
                    //MovePage();
                }
                else
                    e.Handled = true;
            }
            //int cbPage = int.Parse(cbbNowPage.Text);
            //if (m_TotalPages < cbPage)
            //    cbbNowPage.Text = m_TotalPages.ToString();
        }

        FileManager fileMgr = new FileManager();
        private void updown_perpage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back))) 
            {                
                if (e.KeyChar == Convert.ToChar(Keys.Enter))
                {
                    FileManager fileMgr = new FileManager();
                    m_PageRowCount = (int)updown_perpage.Value;
                    m_Page = 1;
                    if (onPageChanged != null)
                        onPageChanged(sender, e);
                    //MovePage();
                    if (m_bVisitor)
                        fileMgr.Write(string.Format(@"{0}\config\VisitorListPerPage.dat", Global.StartupPath), m_PageRowCount.ToString(), System.IO.FileMode.Create);
                    else
                        fileMgr.Write(string.Format(@"{0}\config\EmployeeListPerPage.dat", Global.StartupPath), m_PageRowCount.ToString(), System.IO.FileMode.Create);                    
                }
                else
                    e.Handled = true;
            }            
        }

        private void cbbNowPage_SelectionChangeCommitted(object sender, EventArgs e)
        {
            m_Page = int.Parse((cbbNowPage.SelectedItem as ComboBoxItem).Value.ToString());
            if (onPageChanged != null)
                onPageChanged(sender, e);
            //MovePage();
        }

        private void btn_rowapply_Click(object sender, EventArgs e)
        {
            FileManager fileMgr = new FileManager();
            m_PageRowCount = (int)updown_perpage.Value;
            m_Page = 0; // 다시계산

            if (onPageChanged != null)
                onPageChanged(sender, e);
            //MovePage();
            if (m_bVisitor)
                fileMgr.Write(string.Format(@"{0}\config\VisitorListPerPage.dat", Global.StartupPath), m_PageRowCount.ToString(), System.IO.FileMode.Create);
            else
                fileMgr.Write(string.Format(@"{0}\config\EmployeeListPerPage.dat", Global.StartupPath), m_PageRowCount.ToString(), System.IO.FileMode.Create);
        }
    }




}

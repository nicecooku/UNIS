/* created by kyc 
 * ListView with ComboBox & TextBox Reference : http://www.codeproject.com/Articles/18111/Reusable-ListView-in-C-with-textbox-and-combobox
 * Grid Line Color : http://stackoverflow.com/questions/18283781/changing-listview-header-and-grid-lines-colors
 * Scroll Color : http://www.codeproject.com/Articles/14801/How-to-skin-scrollbars-for-Panels-in-C
 * 2014-12-26 print option
 * Preview, PageSetup, Print
 * 
 * 2015-05-18 column sort
 * asc, desc "v" "^" display on columns
 * 
 * 2015-06-18 double-click  checkbox
 * prevent it from activating the ItemCheck 
 */

using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

//using Excel = Microsoft.Office.Interop.Excel;

namespace unis.controls
{
    public partial class ListViewEx : ListView
    {
        public delegate void UpdateMsgDelegate(int tCount, int cCount, string msg);
        public event UpdateMsgDelegate onUpdateMsg;

        public delegate void TextChangedDelegate(int row, int col, string txt);
        public event TextChangedDelegate onTextChanged;

        private const int WM_HSCROLL = 0x114;
        private const int WM_VSCROLL = 0x115;

        public bool isAllCheck;
        /// <summary>
        /// 마지막 정렬 컬럼
        /// </summary>
        private int m_columnIndex;
        /// <summary>
        /// 마지막 정렬 방식 true: asc false: desc
        /// </summary>
        private bool m_columnClick;

        private bool isHideScrollbar = false;

        [Category("ListViewEx"), Description("리스트 정렬")]
        public bool SortList { get; set; }

        [Category("ListViewEx"), Description("기본 스크롤바를 숨깁니다."), DefaultValue(false)]
        public bool HideScrollbar
        {
            get { return isHideScrollbar; }
            set { isHideScrollbar = value; }
        }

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

        // Print fields
        private PrintDocument m_printDoc = new PrintDocument();
        private PageSetupDialog m_setupDlg = new PageSetupDialog();
        private PrintPreviewDialog m_previewDlg = new PrintPreviewDialog();
        private PrintDialog m_printDlg = new PrintDialog();
        private int m_nPageNumber = 1;
        private int m_nStartRow = 0;
        private int m_nStartCol = 0;
        private float m_fListWidth = 0.0f;
        private float[] m_arColsWidth;

        private bool m_bPrintSel = false;
        private bool m_bFitToPage = false;

        private float m_fDpi = 96.0f;
        private string m_strTitle = "";
        //

        enum ExcelCols
        {
            A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z,
            AA, AB, AC, AD, AE, AF, AG, AH, AI, AJ, AK, AL, AM, AN, AO, AP, AQ, AR, AS, AT, AU, AV, AW, AX, AY, AZ
        };

        bool scrollDown;
        int lastScroll;
        public Color GridLinesColor { get; set; }
        [DllImport("user32")]
        private static extern int GetScrollPos(IntPtr hwnd, int nBar);



        public new bool GridLines { get; set; }



        public ListViewEx()
        {
            InitializeComponent();

            GridLinesColor = Color.FromArgb(62, 58, 72);
            DoubleBuffered = true;
            base.GridLines = false;//We should prevent the default drawing of gridlines.

            /// Initializes the text box and combo box
            // Text box
            this.textBox.Visible = false;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            this.textBox.Leave += new EventHandler(textBox_Leave);
            this.textBox.KeyPress += textBox_KeyPress;
            //this.textBox.KeyDown += textBox_KeyDown;
            this.textBox.KeyUp += new KeyEventHandler(textBox_KeyUp);
            //this.textBox.KeyUp += textBox_KeyUp;
            this.textBox.MouseClick += textBox_MouseClick;

            // Combo box
            this.combo.Visible = false;
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.combo);
            this.combo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.combo.SelectedIndexChanged += new EventHandler(combo_SelectedIndexChanged);

            // print 
            m_printDoc.BeginPrint += new PrintEventHandler(OnBeginPrint);
            m_printDoc.PrintPage += new PrintPageEventHandler(OnPrintPage);

            m_setupDlg.Document = m_printDoc;
            m_previewDlg.Document = m_printDoc;
            m_printDlg.Document = m_printDoc;

            m_printDlg.AllowSomePages = false;

            //SetStyle(ControlStyles.UserPaint, true);


        }

        

        




        public string Message { get; set; }
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            #region Empty Message
            if (m.Msg == 20)
            {
                //if (this.Items.Count == 0) // ListViewPaint 로 이동
                //{
                //    Graphics g = this.CreateGraphics();                    
                //    int w = (this.Width - g.MeasureString(Message, this.Font).ToSize().Width) / 2;
                //    //g.DrawString(Message, this.Font, SystemBrushes.ControlText, w, 30);
                //    g.DrawString(Message, this.Font, Brushes.DimGray, w, 30);
                //}
            }
            #endregion


            #region Grid Color
            if (m.Msg == 0x20a)
            {//WM_MOUSEWHEEL = 0x20a
                scrollDown = (m.WParam.ToInt64() >> 16) < 0;
            }
            if (m.Msg == 0x115)
            {//WM_VSCROLL = 0x115
                int n = (m.WParam.ToInt32() >> 16);
                scrollDown = n > lastScroll;
                lastScroll = n;
            }

            if (m.Msg == 0xf && GridLines && Items.Count > 0 && View == View.Details)//WM_PAINT = 0xf
            {
                using (Graphics g = CreateGraphics())
                {
                    using (Pen p = new Pen(GridLinesColor))
                    {
                        int w = -GetScrollPos(Handle, 0);
                        for (int i = 0; i < Columns.Count; i++)
                        {
                            w += Columns[i].Width;
                            g.DrawLine(p, new Point(w, 0), new Point(w, ClientSize.Height));
                        }
                        int a = Items[0].Bounds.Bottom - 1;
                        int b = Height - Items[0].Bounds.Y;
                        int c = Items[0].Bounds.Height;

                        int nLoofCheck = 0;
                        for (int i = scrollDown ? a + (b / c) * c : a; scrollDown ? i >= a : i < b; i += scrollDown ? -c : c)
                        {
                            g.DrawLine(p, new Point(0, i), new Point(ClientSize.Width, i));

                            if (++nLoofCheck > 1000) break;
                        }
                    }
                }
            }
            if (m.Msg == 0x114 && (int)m.WParam == 8) Invalidate();
            #endregion //Grid Color


            #region Show Scrollbar
            if (HideScrollbar)
                ShowScrollBar(this.Handle, (int)ScrollBarDirection.SB_BOTH, !HideScrollbar);


            #endregion

            switch (m.Msg)
            {
                case 0x0F: // WM_PAINT
                    ListViewPaint();
                    break;
                case 0x204: //WM_RBUTTONDOWN   // https://msdn.microsoft.com/ko-kr/library/windows/desktop/ms646242(v=vs.85).aspx
                    if ((long)m.WParam == 0x0002 /*MK_RBUTTON*/)
                    {
                        OnMouseClick(new MouseEventArgs(System.Windows.Forms.MouseButtons.Right, 1, 0, 0, 0));
                    }
                    break;
                default:
                    //base.WndProc(ref m);
                    break;
            }


        }

        public int GetItemIndex(int colIdx, string cmpText)
        {
            for (int i = 0; i < this.Items.Count; i++)
            {
                if (this.Items[i].SubItems[colIdx].Text == cmpText)
                    return i;
            }
            return -1;
        }

        #region // ------------------------------------------------------------------ List Sort Start  ------------------------------------------------------------------ //


        protected override void OnColumnClick(ColumnClickEventArgs e)
        {
            base.OnColumnClick(e);

            //□▣
            if (CheckBoxes && e.Column == 0)
            {
                CheckAllItems();

                return;
            }
            else if (SortList)
            {
                SortColumn(e.Column);
            }

        }

        public void CheckAllItems()
        {
            if (isAllCheck)
            {
                for (int i = 0; i < this.Items.Count; i++)
                {
                    this.Items[i].Checked = false;
                }
                isAllCheck = false;
                this.Columns[0].Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // "□";
            }
            else
            {
                for (int i = 0; i < this.Items.Count; i++)
                {
                    this.Items[i].Checked = true;
                }
                isAllCheck = true;
                this.Columns[0].Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLSELECT); // "▣";
            }
        }

        public bool SortColumnByPaging(int column, DataTable dt)
        {
            if (CheckBoxes && column == 0) return false;

            if (m_columnIndex == column && this.m_columnClick)  
            {
                this.m_columnClick = false;
                this.m_columnIndex = column;
            }
            else
            {
                this.m_columnClick = true;
                this.m_columnIndex = column;
            }
 
            return m_columnClick;
        }

        public bool SortColumn(int column)
        {
            if (CheckBoxes && column == 0) return false;

            if (m_columnIndex == column && this.m_columnClick)   // 여기서 this.click 는 bool click 입니다. 전역변수로 선언해 주세요.
            {
                this.ListViewItemSorter = new ListViewItemComparerDESC(column);
                this.Sort();
                this.m_columnClick = false;
                this.m_columnIndex = column;
            }
            else
            {
                this.ListViewItemSorter = new ListViewItemComparerASC(column);
                this.Sort();
                this.m_columnClick = true;
                this.m_columnIndex = column;
            }

            this.ListViewItemSorter = null; // 다시 정렬 안함으로 설정

            return m_columnClick;
        }

        public bool SortColumn(int column, bool asc)
        {
            if (CheckBoxes && column == 0) return false;

            if (asc)   // 여기서 this.click 는 bool click 입니다. 전역변수로 선언해 주세요.
            {
                this.ListViewItemSorter = new ListViewItemComparerASC(column);
                this.Sort();
                this.m_columnClick = true;
                this.m_columnIndex = column;
            }
            else
            {
                this.ListViewItemSorter = new ListViewItemComparerDESC(column);
                this.Sort();
                this.m_columnClick = false;
                this.m_columnIndex = column;
            }

            this.ListViewItemSorter = null; // 다시 정렬 안함으로 설정

            return m_columnClick;
        }

        class ListViewItemComparerASC : IComparer
        {
            private int col;
            public ListViewItemComparerASC()
            {
                col = 0;
            }

            public ListViewItemComparerASC(int column)
            {
                col = column;
            }

            public int Compare(object x, object y)
            {
                try
                {
                    string strLeft = ((ListViewItem)x).SubItems.Count <= col ? "" : ((ListViewItem)x).SubItems[col].Text;
                    string strRight = ((ListViewItem)y).SubItems.Count <= col ? "" : ((ListViewItem)y).SubItems[col].Text;

                    if (Common.IsNumeric(strLeft) && Common.IsNumeric(strRight))
                    {
                        // 숫자 비교
                        if (Convert.ToInt32(strLeft) > Convert.ToInt32(strRight))
                        {
                            return 1;
                        }
                        else
                            return -1;
                    }
                    else
                        return String.Compare(strLeft, strRight);
                }
                catch (Exception)
                {
                    // 텍스트 비교
                    //return String.Compare(((ListViewItem)x).SubItems[col].Text, ((ListViewItem)y).SubItems[col].Text);
                    return -1;
                }
            }
        }

        class ListViewItemComparerDESC : IComparer
        {
            private int col;
            public ListViewItemComparerDESC()
            {
                col = 0;
            }

            public ListViewItemComparerDESC(int column)
            {
                col = column;
            }

            public int Compare(object x, object y)
            {
                try
                {
                    string strLeft = ((ListViewItem)x).SubItems.Count <= col ? "" : ((ListViewItem)x).SubItems[col].Text;
                    string strRight = ((ListViewItem)y).SubItems.Count <= col ? "" : ((ListViewItem)y).SubItems[col].Text;

                    if (Common.IsNumeric(strLeft) && Common.IsNumeric(strRight))
                    {
                        if (Convert.ToInt32(strLeft) < Convert.ToInt32(strRight))
                        {
                            return 1;
                        }
                        else
                            return -1;
                    }
                    else
                    {
                        if (String.Compare(strLeft, strRight) == 1)
                        {
                            return -1;
                        }
                        else
                            return 1;
                    }
                }

                catch (Exception)
                {
                    //if (String.Compare(((ListViewItem)x).SubItems[col].Text, ((ListViewItem)y).SubItems[col].Text) == 1)
                    //{
                    //    return -1;
                    //}
                    //else
                    //    return 1;
                    return -1;
                }

            }
        }
        #endregion // ------------------------------------------------------------------ List Sort End  ------------------------------------------------------------------ //

        #region // ------------------------------------------------------------------ TextBox & ComboBox  ------------------------------------------------------------------ //
        /* Examples
        This will place a text box in the cell : 2 X 3
         Collapse | Copy Code
        this.listViewMain.AddEditableCell(1, 2); 
        This will place a text box in all the cells of 4th row
         Collapse | Copy Code
        this.listViewMain.AddEditableCell(3, -1); 
        This will place a text box in all the cells of 4th column
         Collapse | Copy Code
        this.listViewMain.AddEditableCell(-1, 3); 
        This will place a text box in all the cells of the ListView
         Collapse | Copy Code
        this.listViewMain.AddEditableCell(-1, -1); 
        Placing a combobox

        To place a combo box, use the method AddComboBoxCell.

         Collapse | Copy Code
        void AddComboBoxCell( int row, int col, StringCollection data )
        void AddComboBoxCell( int row, int col, string[] data )
        We have to pass the 0 based indices as well as the data to be displayed inside the combo box.

        Examples

        Create data for combobox
         Collapse | Copy Code
        StringCollection grades = new StringCollection();
        grades.AddRange(new string[]{ "A", "B", "C", "D", "E" });

        This will place a combo box in the cell: 2 X 3 
         Collapse | Copy Code
        this.listViewMain.AddComboBoxCell(1, 2, grades); 
        This will place a combo box in all the cells of 4th row
         Collapse | Copy Code
        this.listViewMain.AddComboBoxCell (3, -1, grades); 
        This will place a combo box in all the cells of 4th column
         Collapse | Copy Code
        this.listViewMain.AddComboBoxCell (-1, 3, grades); 
        This will place a combo box in all the cells of the ListView
         Collapse | Copy Code
        this.listViewMain.AddComboBoxCell (-1, -1, grades); 
        Configuring ListView to add subitems automatically

        If an item is not having many subitems as per the number of columns, this class will add subitems automatically, upon clicking on the item. We can configure this using the property AddSubItem.

        Example

        If subitem is not added, add it automatically on clicking an item.

         Collapse | Copy Code
        this.listViewMain.AddSubItem = true; 
        By default, this class will not add subitems automatically. So please set the value to true to make this feature enabled.
         * 
         * */

        #region The RECT structure
        /// <summary>
        /// This struct type will be used as the oupput 
        /// param of the SendMessage( GetSubItemRect ). 
        /// Actually it is a representation for the strucure 
        /// RECT in Win32
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct RECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }
        #endregion

        #region Win32 Class
        /// <summary>
        /// Summary description for Win32.
        /// </summary>
        internal class Win32
        {
            /// <summary>
            /// This is the number of the message for getting the sub item rect.
            /// </summary>
            public const int LVM_GETSUBITEMRECT = (0x1000) + 56;

            /// <summary>
            /// As we are using the detailed view for the list,
            /// LVIR_BOUNDS is the best parameters for RECT's 'left' member.
            /// </summary>
            public const int LVIR_BOUNDS = 0;

            /// <summary>
            /// Sending message to Win32
            /// </summary>
            /// <param name="hWnd">Handle to the control</param>
            /// <param name="messageID">ID of the message</param>
            /// <param name="wParam"></param>
            /// <param name="lParam"></param>
            /// <returns></returns>
            [DllImport("user32.dll", SetLastError = true)]
            public static extern int SendMessage(IntPtr hWnd, int messageID, int wParam, ref RECT lParam);
        }
        #endregion

        #region SubItem Class
        public enum SubItemType
        {
            None,
            TextBox,
            ComboBox,
            ComboBox_InputOnlyCode,
        }
        /// <summary>
        /// This class is used to represent 
        /// a listview subitem.
        /// </summary>
        internal class SubItem
        {
            /// <summary>
            /// Item index
            /// </summary>
            public readonly int row;

            /// <summary>
            /// Subitem index
            /// </summary>
            public readonly int col;

            public SubItemType type;

            /// <summary>
            /// Parameterized contructor
            /// </summary>
            /// <param name="row"></param>
            /// <param name="col"></param>
            public SubItem(int row, int col, SubItemType type)
            {
                this.row = row;
                this.col = col;
                this.type = type;
            }
        }
        #endregion

        #region Variables & Properties
        /// <summary>
        /// If this variable is true, then 
        /// subitems for an item is added 
        /// automatically, if not present.
        /// </summary>
        private bool addSubItem = false;
        public bool AddSubItem
        {
            set
            {
                this.addSubItem = value;
            }
        }

        /// <summary>
        /// This variable tells whether the combo box 
        /// is needed to be displayed after its selection
        /// is changed
        /// </summary>
        private bool hideComboAfterSelChange = false;
        public bool HideComboAfterSelChange
        {
            set
            {
                this.hideComboAfterSelChange = value;
            }
        }

        /// <summary>
        /// Represents current row
        /// </summary>
        private int row = -1;

        /// <summary>
        /// Represents current column
        /// </summary>
        private int col = -1;

        /// <summary>
        /// Textbox to display in the editable cells
        /// </summary>
        public TextBox textBox = new TextBox();

        /// <summary>
        /// Combo box to display in the associated cells
        /// </summary>
        private ComboBox combo = new ComboBox();

        /// <summary>
        /// This is a flag variable. This is used to determine whether
        /// Mousebutton is pressed within the listview
        /// </summary>
        private bool mouseDown = false;

        /// <summary>
        /// To store, subitems that contains comboboxes and text boxes
        /// </summary>
        private Hashtable customCells = new Hashtable();

        /// <summary>
        /// 텍스트박스 편집 시도
        /// </summary> 
        private bool isTextEnter = false;
        #endregion

        #region Methods

        /// <summary>
        /// This method will send LVM_GETSUBITEMRECT message to 
        /// get the current subitem bouds of the listview
        /// </summary>
        /// <param name="clickPoint"></param>
        /// <returns></returns>
        private RECT GetSubItemRect(Point clickPoint)
        {
            // Create output param
            RECT subItemRect = new RECT();

            // Reset the indices
            this.row = this.col = -1;

            // Check whether there is any item at the mouse point
            ListViewItem item = this.GetItemAt(clickPoint.X, clickPoint.Y);

            if (item != null)
            {
                for (int index = 0; index < this.Columns.Count; index++)
                {
                    // We need to pass the 1 based index of the subitem.
                    subItemRect.top = index + 1;

                    // To get the boudning rectangle, as we are using the report view
                    subItemRect.left = Win32.LVIR_BOUNDS;
                    try
                    {
                        // Send Win32 message for getting the subitem rect. 
                        // result = 0 means error occuured
                        int result = Win32.SendMessage(this.Handle, Win32.LVM_GETSUBITEMRECT, item.Index, ref subItemRect);
                        if (result != 0)
                        {
                            // This case happens when items in the first columnis selected.
                            // So we need to set the column number explicitly
                            if (clickPoint.X < subItemRect.left)
                            {
                                this.row = item.Index;
                                this.col = 0;
                                break;
                            }
                            if (clickPoint.X >= subItemRect.left & clickPoint.X <=
                                subItemRect.right)
                            {
                                this.row = item.Index;
                                // Add 1 because of the presence of above condition
                                this.col = index + 1;
                                break;
                            }
                        }
                        else
                        {
                            // This call will create a new Win32Exception with the last Win32 Error.
                            throw new Win32Exception();
                        }
                    }
                    catch (Win32Exception ex)
                    {
                        Trace.WriteLine(string.Format("Exception while getting subitem rect, {0}", ex.Message));
                    }
                }
            }
            return subItemRect;
        }

        /// <summary>
        /// Set a text box in a cell
        /// </summary>
        /// <param name="row">The 0-based index of the item.  Give -1 if you
        ///					  want to set a text box for every items for a
        ///					  given "col" variable.
        ///	</param>
        /// <param name="col">The 0-based index of the column. Give -1 if you
        ///					  want to set a text box for every subitems for a
        ///					  given "row" variable.
        ///	</param>
        public void AddEditableCell(int row, int col)
        {
            // Add the cell into the hashtable
            // Value is setting as null because it is an editable cell
            //this.customCells[new SubItem(row, col)] = null;
            this.customCells[new SubItem(row, col, SubItemType.TextBox)] = "Text";
        }

        public void RemoveEditableCell(int row, int col)
        {
            this.customCells.Remove(new SubItem(row, col, SubItemType.TextBox));
        }

        public void RemoveAllEditableCell()
        {
            Hashtable tmpCells = new Hashtable();

            foreach (SubItem key in this.customCells.Keys)
            {
                if (customCells[key] != "Text")
                    tmpCells.Add(key, customCells[key]);

            }

            customCells = tmpCells;
        }

        /// <summary>
        /// Set a combobox in a cell
        /// </summary>
        /// <param name="row"> The 0-based index of the item.  Give -1 if you
        ///					   want to set a combo box for every items for a
        ///					   given "col" variable.
        ///	</param>
        /// <param name="col"> The 0-based index of the column. Give -1 if you
        ///					   want to set a combo box for every subitems for a
        ///					   given "row" variable.
        ///	</param>
        /// <param name="data"> Items of the combobox 
        /// </param>
        public void AddComboBoxCell(int row, int col, StringCollection data, SubItemType type = SubItemType.ComboBox)
        {
            // Add the cell into the hashtable
            // Value for the hashtable is the combobox items
            this.customCells[new SubItem(row, col, type)] = data;
        }

        public void RemoveComboBoxCell(int row, int col)
        {
            this.customCells.Remove(new SubItem(row, col, SubItemType.ComboBox));
        }

        public void RemoveAllComboBoxCell()
        {
            Hashtable tmpCells = new Hashtable();

            foreach (SubItem key in this.customCells.Keys)
            {
                if (key.type != SubItemType.ComboBox && key.type != SubItemType.ComboBox_InputOnlyCode)
                    tmpCells.Add(key, customCells[key]);

            }

            customCells = tmpCells;
        }

        /// <summary>
        /// Set a combobox in a cell
        /// </summary>
        /// <param name="row"> The 0-based index of the item.  Give -1 if you
        ///					   want to set a combo box for every items for a
        ///					   given "col" variable.
        ///	</param>
        /// <param name="col"> The 0-based index of the column. Give -1 if you
        ///					   want to set a combo box for every subitems for a
        ///					   given "row" variable.
        ///	</param>
        /// <param name="data"> Items of the combobox 
        /// </param>
        public void AddComboBoxCell(int row, int col, string[] data, SubItemType type = SubItemType.ComboBox)
        {
            try
            {
                StringCollection param = new StringCollection();
                param.AddRange(data);
                this.AddComboBoxCell(row, col, param, type);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// This method will display the combobox
        /// </summary>
        /// <param name="location">Location of the combobox</param>
        /// <param name="sz">Size of the combobox</param>
        /// <param name="data">Combobox items</param>
        private void ShowComboBox(Point location, Size sz, StringCollection data)
        {
            try
            {
                // Initialize the combobox
                combo.Size = sz;
                combo.Location = location;
                // Add items
                combo.Items.Clear();
                foreach (string text in data)
                {
                    combo.Items.Add(text);
                }
                // Set the current text, take it from the current listview cell
                combo.Text = this.Items[row].SubItems[col].Text;
                // Calculate and set drop down width
                combo.DropDownWidth = this.GetDropDownWidth(data);
                // Show the combo
                combo.Show();
            }
            catch (ArgumentOutOfRangeException)
            {
                // Sink
            }
        }

        /// <summary>
        /// This method will display the textbox
        /// </summary>
        /// <param name="location">Location of the textbox</param>
        /// <param name="sz">Size of the textbox</param>
        private void ShowTextBox(Point location, Size sz)
        {
            try
            {
                // Initialize the textbox
                textBox.Size = sz;
                textBox.Location = location;
                // Set text, take it from the current listview cell
                textBox.Text = this.Items[row].SubItems[col].Text;
                // Shopw the text box
                textBox.Show();
                textBox.Focus();

//                textBox.SelectionStart = textBox.TextLength;

                isTextEnter = false; // 처음 진입 시 False
            }
            catch (ArgumentOutOfRangeException)
            {
                // Sink
            }
        }

        private void ShowTextBox2(Point location, Size sz)
        {
            try
            {
                // Initialize the textbox
                textBox.Size = sz;
                textBox.Location = location;
                // Set text, take it from the current listview cell
                textBox.Text = this.Items[row].SubItems[col].Text;
                // Shopw the text box
                textBox.Show();
                textBox.Focus();

                textBox.SelectionStart = textBox.TextLength;

                textBox.SelectAll();

                isTextEnter = false; // 처음 진입 시 False
            }
            catch (ArgumentOutOfRangeException)
            {
                // Sink
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            return;
            //try
            //{
            //    // Hide the controls
            //    this.textBox.Visible = this.combo.Visible = false;

            //    // If no mouse down happned in this listview, 
            //    // no need to show anything
            //    if (!mouseDown)
            //    {
            //        return;
            //    }

            //    // The listview should be having the following properties enabled
            //    // 1. FullRowSelect = true
            //    // 2. View should be Detail;
            //    if (!this.FullRowSelect || this.View != View.Details)
            //    {
            //        return;
            //    }

            //    // Reset the mouse down flag
            //    mouseDown = false;

            //    // Get the subitem rect at the mouse point.
            //    // Remeber that the current row index and column index will also be
            //    // Modified within the same method
            //    RECT rect = this.GetSubItemRect(new Point(e.X, e.Y));

            //    // If the above method is executed with any error,
            //    // The row index and column index will be -1;
            //    if (this.row != -1 && this.col != -1)
            //    {
            //        // Check whether combobox or text box is set for the current cell
            //        SubItem cell = GetKey(new SubItem(this.row, this.col, SubItemType.None));

            //        if (cell != null)
            //        {
            //            // Set the size of the control(combobox/editbox)
            //            // This should be composed of the height of the current items and
            //            // width of the current column
            //            Size sz = new Size(this.Columns[col].Width, Items[row].Bounds.Height);

            //            // Determine the location where the control(combobox/editbox) to be placed
            //            Point location = col == 0 ? new Point(0, rect.top) : new Point(rect.left, rect.top);

            //            ValidateAndAddSubItems();

            //            // Decide which conrol to be displayed.
            //            if (this.customCells[cell] == "Text")
            //            {
            //                this.ShowTextBox(location, sz);
            //            }
            //            else
            //            {
            //                this.ShowComboBox(location, sz, (StringCollection)this.customCells[cell]);
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Trace.WriteLine(ex.ToString());
            //}
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);

            try
            {
                // Hide the controls
                this.textBox.Visible = this.combo.Visible = false;

                // If no mouse down happned in this listview, 
                // no need to show anything
                if (!mouseDown)
                {
                    return;
                }

                // The listview should be having the following properties enabled
                // 1. FullRowSelect = true
                // 2. View should be Detail;
                if (!this.FullRowSelect || this.View != View.Details)
                {
                    return;
                }

                // Reset the mouse down flag
                mouseDown = false;

                // Get the subitem rect at the mouse point.
                // Remeber that the current row index and column index will also be
                // Modified within the same method
                RECT rect = this.GetSubItemRect(new Point(e.X, e.Y));

                // If the above method is executed with any error,
                // The row index and column index will be -1;
                if (this.row != -1 && this.col != -1)
                {
                    // Check whether combobox or text box is set for the current cell
                    SubItem cell = GetKey(new SubItem(this.row, this.col, SubItemType.None));

                    if (cell != null)
                    {
                        // Set the size of the control(combobox/editbox)
                        // This should be composed of the height of the current items and
                        // width of the current column
                        Size sz = new Size(this.Columns[col].Width, Items[row].Bounds.Height);

                        // Determine the location where the control(combobox/editbox) to be placed
                        Point location = col == 0 ? new Point(0, rect.top) : new Point(rect.left, rect.top);

                        ValidateAndAddSubItems();

                        // Decide which conrol to be displayed.
                        if (this.customCells[cell] == "Text")
                        {
                            this.ShowTextBox(location, sz);
                        }
                        else if (cell.type == SubItemType.ComboBox || cell.type == SubItemType.ComboBox_InputOnlyCode)
                        {
                            this.ShowComboBox(location, sz, (StringCollection)this.customCells[cell]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ValidateAndAddSubItems()
        {
            try
            {
                while (this.Items[this.row].SubItems.Count < this.Columns.Count && this.addSubItem)
                {
                    this.Items[this.row].SubItems.Add("");
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// This message will get the largest text from the given
        /// stringarray, and will calculate the width of a control which 
        /// will contain that text.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private int GetDropDownWidth(StringCollection data)
        {
            // If array is empty just return the combo box width
            if (data.Count == 0)
            {
                return this.combo.Width;
            }

            // Set the first text as the largest
            string maximum = data[0];

            // Now iterate thru each string, to findout the
            // largest
            foreach (string text in data)
            {
                if (maximum.Length < text.Length)
                {
                    maximum = text;
                }
            }
            // Calculate and return the width .
            return (int)(this.CreateGraphics().MeasureString(maximum, this.Font).Width);
        }

        /// <summary>
        /// For this method, we will get a Subitem. 
        /// Then we will iterate thru each of the keys and will 
        /// check whther any key contains the given cells row/column.
        /// If it is not found we will check for -1 in any one
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        private SubItem GetKey(SubItem cell)
        {
            try
            {
                foreach (SubItem key in this.customCells.Keys)
                {
                    // Case 1: Any particular cells is  enabled for a control(Textbox/combobox)
                    if (key.row == cell.row && key.col == cell.col)
                    {
                        return key;
                    }
                    // Case 2: Any particular column is  enabled for a control(Textbox/combobox)
                    else if (key.row == -1 && key.col == cell.col)
                    {
                        return key;
                    }
                    // Entire col for a row is is  enabled for a control(Textbox/combobox)
                    else if (key.row == cell.row && key.col == -1)
                    {
                        return key;
                    }
                    // All cells are enabled for a control(Textbox/combobox)
                    else if (key.row == -1 && key.col == -1)
                    {
                        return key;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            try
            {
                // Mouse down happened inside listview
                mouseDown = true;

                // Hide the controls
                this.textBox.Hide();
                this.combo.Hide();

                // 마우스 더블클릭 시 체크 방지
                if ((e.Button == MouseButtons.Left) && (e.Clicks > 1))
                {
                    this.checkFromDoubleClick = true;
                }
                base.OnMouseDown(e);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }

        void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                this.Focus();

            isTextEnter = true;
        }
        //void textBox_KeyDown(object sender, KeyEventArgs e)
        //{
            
        //}

        void textBox_KeyUp(object sender, KeyEventArgs e)
        {
            return;
            if (e.KeyValue != 0x26 && e.KeyValue != 0x28 && !e.Control && isTextEnter)
                return;

            Size sz = new Size(this.Columns[col].Width, Items[row].Bounds.Height);
            //Point location = col == 0 ? new Point(0, rect.top) : new Point(rect.left, rect.top);
            Point location = textBox.Location;

            ValidateAndAddSubItems();

            SetTextChangedToTextBox2();

            bool bArrow = false;

            if (!(e.KeyValue == 0x25 || e.KeyValue == 0x26 || e.KeyValue == 0x27 || e.KeyValue == 0x28))
            {
            }

            if (e.KeyValue == 0x25)
            {
                if (this.col <= 0) return;
                SubItem cell = GetKey(new SubItem(this.row, this.col - 1, SubItemType.None));
                if (cell == null || this.customCells[cell] != "Text") return;
                this.col = this.col - 1;
                location.X = location.X - Columns[col].Width;
                bArrow = true;
            }
            else if (e.KeyValue == 0x26)
            {
                if (this.row <= 0) return;
                SubItem cell = GetKey(new SubItem(this.row - 1, this.col, SubItemType.None));
                if (cell == null || this.customCells[cell] != "Text") return;
                this.row = this.row - 1;
                location.Y = location.Y - Items[row].Bounds.Height;
                bArrow = true;
            }
            else if (e.KeyValue == 0x27)
            {
                if (this.col + 1 >= this.Items[row].SubItems.Count) return;
                SubItem cell = GetKey(new SubItem(this.row, this.col + 1, SubItemType.None));
                if (cell == null || this.customCells[cell] != "Text") return;
                this.col = this.col + 1;
                location.X = location.X + Columns[col].Width;
                bArrow = true;
            }
            else if (e.KeyValue == 0x28)
            {
                if (this.row + 1 >= this.Items.Count) return;
                SubItem cell = GetKey(new SubItem(this.row + 1, this.col, SubItemType.None));
                if (cell == null || this.customCells[cell] != "Text") return;
                this.row = this.row + 1;
                location.Y = location.Y + Items[row].Bounds.Height;
                bArrow = true;
            }
            else if (e.KeyValue == 0x11) // CTRL키는 제외시킴(방향이동 후 복귀키임)
            {
            }
            else
            {
                isTextEnter = true; // Edit상태로 변경되었음.
            }

            if (bArrow)
            {
                this.ShowTextBox2(location, sz);
            }
        }

        //void textBox_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue != 0x26 && e.KeyValue != 0x28 && !e.Control && isTextEnter)
        //        return;

        //    Size sz = new Size(this.Columns[col].Width, Items[row].Bounds.Height);
        //    //Point location = col == 0 ? new Point(0, rect.top) : new Point(rect.left, rect.top);
        //    Point location = textBox.Location;

        //    ValidateAndAddSubItems();

        //    SetTextChangedToTextBox();

        //    if (e.KeyValue == 0x25)
        //    {
        //        if (this.col <= 0) return;
        //        SubItem cell = GetKey(new SubItem(this.row, this.col - 1, SubItemType.None));
        //        if (this.customCells[cell] != "Text") return;
        //        this.col = this.col - 1;
        //        location.X = location.X - Columns[col].Width;

        //    }
        //    else if (e.KeyValue == 0x26)
        //    {
        //        if (this.row <= 0) return;
        //        SubItem cell = GetKey(new SubItem(this.row - 1, this.col, SubItemType.None));
        //        if (this.customCells[cell] != "Text") return;
        //        this.row = this.row - 1;
        //        location.Y = location.Y - Items[row].Bounds.Height;

        //    }
        //    else if (e.KeyValue == 0x27)
        //    {
        //        if (this.col + 1 >= this.Items[row].SubItems.Count) return;
        //        SubItem cell = GetKey(new SubItem(this.row, this.col + 1, SubItemType.None));
        //        if (this.customCells[cell] != "Text") return;
        //        this.col = this.col + 1;
        //        location.X = location.X + Columns[col].Width;
        //    }
        //    else if (e.KeyValue == 0x28)
        //    {
        //        if (this.row + 1 >= this.Items.Count) return;
        //        SubItem cell = GetKey(new SubItem(this.row + 1, this.col, SubItemType.None));
        //        if (this.customCells[cell] != "Text") return;
        //        this.row = this.row + 1;
        //        location.Y = location.Y + Items[row].Bounds.Height;
        //    }


        //    this.ShowTextBox(location, sz);
        //}

        /// <summary>
        /// This event handler wll set the current text in the textbox
        /// as the listview's current cell's text, while the textbox 
        /// focus is lost
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox_Leave(object sender, EventArgs e)
        {
            SetTextChangedToTextBox();
        }

        void textBox_MouseClick(object sender, MouseEventArgs e)
        {
            isTextEnter = true;
        }

        private void SetTextChangedToTextBox()
        {
            try
            {
                if (this.row != -1 && this.col != -1)
                {
                    if (this.Items[row].SubItems[col].Text != this.textBox.Text)
                    {
                        this.Items[row].SubItems[col].Text = this.textBox.Text;
                        this.Items[row].SubItems[col].BackColor = Color.LightCyan;
                        this.Items[row].Tag = 1;
                        this.Items[row].SubItems[col].Tag = 1; // 수정
                        if (onTextChanged != null) onTextChanged(row, col, textBox.Text);
                    }
                    this.textBox.Hide();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }

        private void SetTextChangedToTextBox2()
        {
            try
            {
                if (this.row != -1 && this.col != -1)
                {
                    if (this.Items[row].SubItems[col].Text != this.textBox.Text)
                    {
                        this.Items[row].SubItems[col].Text = this.textBox.Text;
                        this.Items[row].SubItems[col].BackColor = Color.LightCyan;
                        this.Items[row].Tag = 1;
                        this.Items[row].SubItems[col].Tag = 1; // 수정
                        if (onTextChanged != null) onTextChanged(row, col, textBox.Text);
                    }
//                    this.textBox.Hide();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// This event handler wll set the current text in the combobox
        /// as the listview's current cell's text, while the combobox 
        /// selection is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.row != -1 && this.col != -1)
                {
                    SubItem cell = GetKey(new SubItem(this.row, this.col, SubItemType.None));
                    if (cell.type == SubItemType.ComboBox)
                    {
                        if (this.Items[row].SubItems[col].Text != this.combo.Text)
                        {
                            this.Items[row].SubItems[col].Text = this.combo.Text;
                            this.Items[row].SubItems[col].BackColor = Color.LightCyan;
                            this.Items[row].Tag = 1;
                            this.Items[row].SubItems[col].Tag = 1; // 수정

                            //this.combo.Visible = !this.hideComboAfterSelChange;
                            this.combo.Visible = false;
                        }
                    }
                    else if (cell.type == SubItemType.ComboBox_InputOnlyCode)
                    {
                        if (this.Items[row].SubItems[col].Text != Common.GetCode(this.combo.Text))
                        {
                            this.Items[row].SubItems[col].Text = Common.GetCode(this.combo.Text);
                            this.Items[row].SubItems[col].BackColor = Color.LightCyan;
                            this.Items[row].Tag = 1;
                            this.Items[row].SubItems[col].Tag = 1; // 수정

                            //this.combo.Visible = !this.hideComboAfterSelChange;
                            this.combo.Visible = false;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }
        #endregion




        #endregion// ------------------------------------------------------------------ List Sort  ------------------------------------------------------------------ //

        #region // ------------------------------------------------------------------ Save File  ------------------------------------------------------------------ //
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">full filename</param>
        /// <returns></returns>
        public bool SaveTextFile(string path)
        {
            return SaveTextFile(path, 0);
        }
        /// <summary>
        /// Save File
        /// </summary>
        /// <param name="path"></param>
        /// <param name="startColIdx">start column index</param>
        /// <returns></returns>
        public bool SaveTextFile(string path, int startColIdx)
        {
            return SaveTextFile(path, startColIdx, false);
        }

        public bool SaveTextFile(string path, int startColIdx, bool ignoreCheckBox, bool insertHeader = true, string separator = ",", string insertLastField = "")
        {
            try
            {
                Encoding encode = null;
                if (SystemConfig.RemoteConfig.General.Language == 1)
                    encode = System.Text.Encoding.GetEncoding("ks_c_5601-1987"); // code : 949
                else if (SystemConfig.RemoteConfig.General.Language == 2)
                    encode = System.Text.Encoding.GetEncoding("shift_jis"); // code : 932
                else
                    encode = Encoding.Default;


                System.IO.StreamWriter OutPut = new System.IO.StreamWriter(new System.IO.FileStream(@path, System.IO.FileMode.Create), encode);


                string[] headers = Columns.OfType<ColumnHeader>().Select(header => header.Text.Trim()).ToArray();
                string[][] items;
                if (!ignoreCheckBox && CheckBoxes)
                {
                    items = CheckedItems.OfType<ListViewItem>().Select(lvi => lvi.SubItems.OfType<ListViewItem.ListViewSubItem>()
                                   .Select(si => si.Text).ToArray()).ToArray();
                }
                else
                {
                    items = Items.OfType<ListViewItem>().Select(lvi => lvi.SubItems.OfType<ListViewItem.ListViewSubItem>()
                                   .Select(si => si.Text).ToArray()).ToArray();
                }

                if (insertHeader)
                {
                    string strHeader = string.Join(separator, headers, startColIdx, headers.Length - startColIdx);
                    OutPut.WriteLine(strHeader);
                }
                OutPut.Close();
                OutPut.Dispose();

                string strRow = "";

                //OutPut = new System.IO.StreamWriter(new System.IO.FileStream(@path, System.IO.FileMode.Append), Encoding.UTF8);
                OutPut = new System.IO.StreamWriter(new System.IO.FileStream(@path, System.IO.FileMode.Append), encode);
                int nCount = 0;
                foreach (string[] item in items)
                {
                    //a = a_loopVariable;
                    strRow += string.Join(separator, item, startColIdx, item.Length - startColIdx);
                    if (!string.IsNullOrEmpty(insertLastField))
                        strRow += string.Format("{0}{1}", separator, insertLastField);
                    strRow += Environment.NewLine;

                    nCount++;
                    if (strRow.Length > 10000)
                    {
                        OutPut.Write(strRow);
                        strRow = "";
                    }
                    if (onUpdateMsg != null) onUpdateMsg(items.Length, nCount, MultiLanguage.GetText(MultiLanUnique.TDS_COPYING_TOFILE));
                }
                strRow = strRow.TrimEnd('\r', '\n');
                OutPut.Write(strRow);

                OutPut.Close();
            }
            catch
            {
                return false;
            }

            return true;


            /*
            try
            {
                System.IO.StreamWriter OutPut = new System.IO.StreamWriter(new System.IO.FileStream(@path, System.IO.FileMode.Create), Encoding.UTF8);

                for (int c = startColIdx; c < Columns.Count; c++)
                {
                    OutPut.Write(Columns[c].Text);
                    if (c < Columns.Count - 1)
                        OutPut.Write(",");
                }
                OutPut.Write("\r\n");

                if (this.CheckBoxes)
                {
                    for (int i = 0; i < CheckedItems.Count; i++) //<--listView1.Items.Count; 이부분을 숫자루해도안돼더근요
                    {
                        string str = "";
                        for (int j = startColIdx; j < Columns.Count; j++)
                        {
                            //OutPut.Write(CheckedItems[i].SubItems[j].Text);
                            str += CheckedItems[i].SubItems[j].Text;
                            if (j < Columns.Count - 1)
                                str += ",";
                            //OutPut.Write(",");
                        }
                        str += "\r\n";
                        //OutPut.Write("\r\n");
                        OutPut.Write(str);
                    }
                }
                else
                {
                    for (int i = 0; i < Items.Count; i++) //<--listView1.Items.Count; 이부분을 숫자루해도안돼더근요
                    {
                        string str = "";
                        for (int j = startColIdx; j < Columns.Count; j++)
                        {
                            //OutPut.Write(Items[i].SubItems[j].Text);
                            str += CheckedItems[i].SubItems[j].Text;
                            if (j < Columns.Count - 1)
                                str += ",";
                            //OutPut.Write(",");
                        }
                        str += "\r\n";
                        //OutPut.Write("\r\n");
                        OutPut.Write(str);
                    }
                }
                OutPut.Close();

            }
            catch { return false; }
            return true;
             * */
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">full filename</param>
        /// <returns></returns>
        public bool SaveExcelFile(string path)
        {
            return SaveExcelFile(path, 0);
        }
        public bool SaveExcelFile(string path, int startColIdx)
        {

            //try
            //{               path = "C:\\Users\\joymrk\\Desktop\\aaa.xls";
            //    string connectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=Excel 8.0;", path);


            //    System.Data.OleDb.OleDbConnection MyConnection;
            //    System.Data.OleDb.OleDbCommand myCommand = new System.Data.OleDb.OleDbCommand();
            //    string sql = null;
            //    //MyConnection = new System.Data.OleDb.OleDbConnection("provider=Microsoft.Jet.OLEDB.4.0;Data Source='c:\\csharp.net-informations.xls';Extended Properties=Excel 8.0;");
            //    MyConnection = new System.Data.OleDb.OleDbConnection(connectionString);
            //    MyConnection.Open();
            //    myCommand.Connection = MyConnection;
            //    sql = "Insert into [Sheet1$] (id,name) values('5','e')";
            //    myCommand.CommandText = sql;
            //    myCommand.ExecuteNonQuery();
            //    MyConnection.Close();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}


            /*
            int loop_cols = 0;
            int loop_rows = 0;

            // 저장 파일명 설정
            //             path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            //             path += "\\Data\\Grid To Excel.xls";


            // Excel 로 저장 하기 
            Excel.Application app = new Excel.Application();
            Excel.Workbook Book = null;
            Excel.Worksheet sheet = null;
            Excel.Range range = null;

            Book = app.Workbooks.Add(Type.Missing);

            // 활성화 된 Sheet 얻기
            sheet = (Excel.Worksheet)Book.ActiveSheet;
            if (sheet.Name != "Event Histroy") sheet.Name = "Event History";
            
            // Cols 범위 설정 ( Title Names )
            ExcelCols enum_cols = new ExcelCols();

            string str_cols_index = null;

            for (loop_cols = startColIdx; loop_cols < Columns.Count; loop_cols++)
            {
                str_cols_index = enum_cols++.ToString() + "1"; //  Cols 형 + index string (ex) "A1"

                //if (cols_data[loop_cols] != null) 
                sheet.get_Range(str_cols_index, str_cols_index).Value2 = Columns[loop_cols].Text;
                sheet.get_Range(str_cols_index, str_cols_index).Interior.Color = ColorTranslator.ToOle(Color.WhiteSmoke);

                if (str_cols_index == "D1")
                    sheet.get_Range(str_cols_index, str_cols_index).ColumnWidth = 12;
                //else return;
            }


            //ListView 읽기
            // Grid Data 설정
            int rows_index = 2;
            int cols_index = 2;
            enum_cols = ExcelCols.A;

            for (loop_rows = 0; loop_rows < Items.Count; loop_rows++, rows_index++, cols_index++)
            {
                enum_cols = ExcelCols.A;

                for (loop_cols = startColIdx; loop_cols < Columns.Count; loop_cols++)
                {
                    str_cols_index = enum_cols++.ToString() + cols_index.ToString();
                    sheet.get_Range(str_cols_index, str_cols_index).Value2 = Items[loop_rows].SubItems[loop_cols].Text;
                }
            }
            app.DisplayAlerts = false; // AlertBox 안띄우기
            app.AlertBeforeOverwriting = false;

            // WorkSheet 로 저장
            Book.SaveAs(path, Excel.XlFileFormat.xlWorkbookNormal, Type.Missing, Type.Missing,
                    Type.Missing, Type.Missing, Excel.XlSaveAsAccessMode.xlNoChange,
                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            // Excel 종료 
            app.Quit();
            System.Diagnostics.Process[] pExcel;
            pExcel = System.Diagnostics.Process.GetProcessesByName("Excel");
            if (pExcel.Length != 0)
            {
                try { pExcel[0].Kill(); }
                catch { return false; }
            }
            */
            return true;
        }




        #endregion



        #region // ------------------------------------------------------------------ Print  ------------------------------------------------------------------ //
        public void Preview(string docName)
        {
            m_strTitle = docName;
            m_printDoc.DocumentName = docName;
            m_bFitToPage = true;
            m_nPageNumber = 1;
            m_bPrintSel = false;

            m_previewDlg.ShowDialog(this);
        }

        public void PageSetup()
        {
            m_setupDlg.ShowDialog();
        }

        public void Print(string title)
        {
            m_strTitle = title;
            m_bFitToPage = true;
            Print();
        }

        /// <summary>
        ///		Start the print process.
        /// </summary>
        private void Print()
        {
            m_printDlg.AllowSelection = SelectedItems.Count > 0 ? true : false;

            // Show the standard print dialog box, that lets the user select a printer
            // and change the settings for that printer.
            if (m_printDlg.ShowDialog(this) == DialogResult.OK)
            {
                m_printDoc.DocumentName = m_strTitle;

                m_bPrintSel = m_printDlg.PrinterSettings.PrintRange == PrintRange.Selection;

                m_nPageNumber = 1;

                // Start print
                m_printDoc.Print();
            }
        }

        #region Events Handlers
        private void OnBeginPrint(object sender, PrintEventArgs e)
        {
            PreparePrint();
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            int nNumItems = 0;
            if (this.CheckBoxes)
                nNumItems = CheckedItems.Count;
            else
                nNumItems = Items.Count;  // Number of items to print

            if (nNumItems == 0 || m_nStartRow >= nNumItems)
            {
                e.HasMorePages = false;
                return;
            }

            int nNextStartCol = 0; 			  // First column exeeding the page width
            float x = 0.0f;					  // Current horizontal coordinate
            float y = 0.0f;					  // Current vertical coordinate
            float cx = 4.0f;                  // The horizontal space, in hundredths of an inch,
            // of the padding between items text and
            // their cell boundaries.
            float fScale = 1.0f;              // Scale factor when fit to page is enabled
            float fRowHeight = 0.0f;		  // The height of the current row
            float fColWidth = 0.0f;		  // The width of the current column

            RectangleF rectFull;			  // The full available space
            RectangleF rectBody;			  // Area for the list items

            bool bUnprintable = false;

            Graphics g = e.Graphics;

            if (g.VisibleClipBounds.X < 0)	// Print preview
            {
                rectFull = e.MarginBounds;

                // Convert to hundredths of an inch
                rectFull = new RectangleF(rectFull.X / m_fDpi * 100.0f,
                    rectFull.Y / m_fDpi * 100.0f,
                    rectFull.Width / m_fDpi * 100.0f,
                    rectFull.Height / m_fDpi * 100.0f);
            }
            else							// Print
            {
                // Printable area (approximately) of the page, taking into account the user margins
                rectFull = new RectangleF(
                    e.MarginBounds.Left - (e.PageBounds.Width - g.VisibleClipBounds.Width) / 2,
                    e.MarginBounds.Top - (e.PageBounds.Height - g.VisibleClipBounds.Height) / 2,
                    e.MarginBounds.Width,
                    e.MarginBounds.Height);
            }

            rectBody = RectangleF.Inflate(rectFull, 0, -2 * Font.GetHeight(g));

            // Display title at top
            StringFormat sfmt = new StringFormat();
            sfmt.Alignment = StringAlignment.Center;
            g.DrawString(m_strTitle, Font, Brushes.Black, rectFull, sfmt);

            // Display page number at bottom
            sfmt.LineAlignment = StringAlignment.Far;
            g.DrawString("Page " + m_nPageNumber, Font, Brushes.Black, rectFull, sfmt);

            if (m_nStartCol == 0 && m_bFitToPage && m_fListWidth > rectBody.Width)
            {
                // Calculate scale factor
                fScale = rectBody.Width / m_fListWidth;
            }

            // Scale the printable area
            rectFull = new RectangleF(rectFull.X / fScale,
                                    rectFull.Y / fScale,
                                    rectFull.Width / fScale,
                                    rectFull.Height / fScale);

            rectBody = new RectangleF(rectBody.X / fScale,
                                      rectBody.Y / fScale,
                                      rectBody.Width / fScale,
                                      rectBody.Height / fScale);

            // Setting scale factor and unit of measure
            g.ScaleTransform(fScale, fScale);
            g.PageUnit = GraphicsUnit.Inch;
            g.PageScale = 0.01f;

            // Start print
            nNextStartCol = 0;
            y = rectBody.Top;

            // Columns headers ----------------------------------------
            Brush brushHeader = new SolidBrush(Color.LightGray);
            Font fontHeader = new Font(this.Font, FontStyle.Bold);
            fRowHeight = fontHeader.GetHeight(g) * 3.0f;
            x = rectBody.Left;

            if (CheckBoxes)
                m_nStartCol = 1;

            for (int i = m_nStartCol; i < Columns.Count; i++)
            {
                ColumnHeader ch = Columns[i];
                fColWidth = m_arColsWidth[i];

                if ((x + fColWidth) <= rectBody.Right)
                {
                    // Rectangle
                    g.FillRectangle(brushHeader, x, y, fColWidth, fRowHeight);
                    g.DrawRectangle(Pens.Black, x, y, fColWidth, fRowHeight);

                    // Text
                    StringFormat sf = new StringFormat();
                    if (ch.TextAlign == HorizontalAlignment.Left)
                        sf.Alignment = StringAlignment.Near;
                    else if (ch.TextAlign == HorizontalAlignment.Center)
                        sf.Alignment = StringAlignment.Center;
                    else
                        sf.Alignment = StringAlignment.Far;

                    sf.LineAlignment = StringAlignment.Center;
                    sf.FormatFlags = StringFormatFlags.NoWrap;
                    sf.Trimming = StringTrimming.EllipsisCharacter;

                    RectangleF rectText = new RectangleF(x + cx, y, fColWidth - 1 - 2 * cx, fRowHeight);
                    g.DrawString(ch.Text, fontHeader, Brushes.Black, rectText, sf);
                    x += fColWidth;
                }
                else
                {
                    if (i == m_nStartCol)
                        bUnprintable = true;

                    nNextStartCol = i;
                    break;
                }
            }
            y += fRowHeight;

            // Rows ---------------------------------------------------
            int nRow = m_nStartRow;
            bool bEndOfPage = false;
            while (!bEndOfPage && nRow < nNumItems)
            {
                ListViewItem item = null;
                if (this.CheckBoxes)
                    item = CheckedItems[nRow];
                else
                    item = Items[nRow];// GetItem(nRow);

                fRowHeight = item.Bounds.Height / m_fDpi * 100.0f + 5.0f;

                if (y + fRowHeight > rectBody.Bottom)
                {
                    bEndOfPage = true;
                }
                else
                {
                    x = rectBody.Left;

                    for (int i = m_nStartCol; i < Columns.Count; i++)
                    {
                        ColumnHeader ch = Columns[i];
                        fColWidth = m_arColsWidth[i];

                        if ((x + fColWidth) <= rectBody.Right)
                        {
                            // Rectangle
                            g.DrawRectangle(Pens.Black, x, y, fColWidth, fRowHeight);

                            // Text
                            StringFormat sf = new StringFormat();
                            if (ch.TextAlign == HorizontalAlignment.Left)
                                sf.Alignment = StringAlignment.Near;
                            else if (ch.TextAlign == HorizontalAlignment.Center)
                                sf.Alignment = StringAlignment.Center;
                            else
                                sf.Alignment = StringAlignment.Far;

                            sf.LineAlignment = StringAlignment.Center;
                            sf.FormatFlags = StringFormatFlags.NoWrap;
                            sf.Trimming = StringTrimming.EllipsisCharacter;

                            // Text
                            string strText = i == 0 ? item.Text : item.SubItems[i].Text;
                            Font font = i == 0 ? item.Font : item.SubItems[i].Font;

                            RectangleF rectText = new RectangleF(x + cx, y, fColWidth - 1 - 2 * cx, fRowHeight);
                            g.DrawString(strText, font, Brushes.Black, rectText, sf);
                            x += fColWidth;
                        }
                        else
                        {
                            nNextStartCol = i;
                            break;
                        }
                    }

                    y += fRowHeight;
                    nRow++;
                }
            }

            if (nNextStartCol == 0)
                m_nStartRow = nRow;

            m_nStartCol = nNextStartCol;

            m_nPageNumber++;

            e.HasMorePages = (!bUnprintable && (m_nStartRow > 0 && m_nStartRow < nNumItems) || m_nStartCol > 0);

            if (!e.HasMorePages)
            {
                m_nPageNumber = 1;
                m_nStartRow = 0;
                m_nStartCol = 0;
            }

            brushHeader.Dispose();
        }
        #endregion

        private void PreparePrint()
        {
            // Gets the list width and the columns width in units of hundredths of an inch.
            this.m_fListWidth = 0.0f;
            this.m_arColsWidth = new float[Columns.Count];

            Graphics g = CreateGraphics();
            m_fDpi = g.DpiX;
            g.Dispose();

            for (int i = 0; i < Columns.Count; i++)
            {
                ColumnHeader ch = Columns[i];
                float fWidth = ch.Width / m_fDpi * 100 + 1; // Column width + separator
                m_fListWidth += fWidth;
                m_arColsWidth[i] = fWidth;
            }
            m_fListWidth += 1; // separator
        }
        #endregion

        #region // ------------------------------------------------------------------ Paint  ------------------------------------------------------------------ //
        public Rectangle CurRectSize { get; set; }

        private void ListViewPaint()
        {
            if (this.Items.Count == 0)
            {
                Graphics g = this.CreateGraphics();
                int w = (this.Width - g.MeasureString(Message, this.Font).ToSize().Width) / 2;
                //g.DrawString(Message, this.Font, SystemBrushes.ControlText, w, 30);
                g.DrawString(Message, this.Font, Brushes.DimGray, w, 30);
            }

            if (CurRectSize.X != 0 || CurRectSize.Y != 0)
            {
                using (Graphics g = this.CreateGraphics())
                {
                    //GraphicsPath path1 = new GraphicsPath();
                    //int size = 150;
                    //path1.AddEllipse(10, 10, size, size);

                    //PathGradientBrush brush = new PathGradientBrush(path1);
                    //brush.WrapMode = WrapMode.TileFlipY;// .Tile;
                    //brush.SurroundColors = new Color[] { Color.DarkGray };
                    //brush.CenterColor = Color.Gray;

                    Pen p = new Pen(Color.FromArgb(195, 195, 255));
                    p.Width = 1;
                    GraphicsPath path = RoundedRectangle.Create(CurRectSize.X, CurRectSize.Y, CurRectSize.Width, CurRectSize.Height);
                    g.DrawPath(p, path);
                }
            }
        }

        public class RoundedRectangle
        {
            public enum RectangleCorners
            {
                None = 0, TopLeft = 1, TopRight = 2, BottomLeft = 4, BottomRight = 8,
                All = TopLeft | TopRight | BottomLeft | BottomRight
            }

            public static GraphicsPath Create(int x, int y, int width, int height,
                                              int radius, RectangleCorners corners)
            {
                int xw = x + width;
                int yh = y + height;
                int xwr = xw - radius;
                int yhr = yh - radius;
                int xr = x + radius;
                int yr = y + radius;
                int r2 = radius * 2;
                int xwr2 = xw - r2;
                int yhr2 = yh - r2;

                GraphicsPath p = new GraphicsPath();
                p.StartFigure();

                //Top Left Corner
                if ((RectangleCorners.TopLeft & corners) == RectangleCorners.TopLeft)
                {
                    p.AddArc(x, y, r2, r2, 180, 90);
                }
                else
                {
                    p.AddLine(x, yr, x, y);
                    p.AddLine(x, y, xr, y);
                }

                //Top Edge
                p.AddLine(xr, y, xwr, y);

                //Top Right Corner
                if ((RectangleCorners.TopRight & corners) == RectangleCorners.TopRight)
                {
                    p.AddArc(xwr2, y, r2, r2, 270, 90);
                }
                else
                {
                    p.AddLine(xwr, y, xw, y);
                    p.AddLine(xw, y, xw, yr);
                }

                //Right Edge
                p.AddLine(xw, yr, xw, yhr);

                //Bottom Right Corner
                if ((RectangleCorners.BottomRight & corners) == RectangleCorners.BottomRight)
                {
                    p.AddArc(xwr2, yhr2, r2, r2, 0, 90);
                }
                else
                {
                    p.AddLine(xw, yhr, xw, yh);
                    p.AddLine(xw, yh, xwr, yh);
                }

                //Bottom Edge
                p.AddLine(xwr, yh, xr, yh);

                //Bottom Left Corner
                if ((RectangleCorners.BottomLeft & corners) == RectangleCorners.BottomLeft)
                {
                    p.AddArc(x, yhr2, r2, r2, 90, 90);
                }
                else
                {
                    p.AddLine(xr, yh, x, yh);
                    p.AddLine(x, yh, x, yhr);
                }

                //Left Edge
                p.AddLine(x, yhr, x, yr);

                p.CloseFigure();
                return p;
            }

            public static GraphicsPath Create(Rectangle rect, int radius, RectangleCorners c)
            { return Create(rect.X, rect.Y, rect.Width, rect.Height, radius, c); }

            public static GraphicsPath Create(int x, int y, int width, int height, int radius)
            { return Create(x, y, width, height, radius, RectangleCorners.All); }

            public static GraphicsPath Create(Rectangle rect, int radius)
            { return Create(rect.X, rect.Y, rect.Width, rect.Height, radius); }

            public static GraphicsPath Create(int x, int y, int width, int height)
            { return Create(x, y, width, height, 5); }

            public static GraphicsPath Create(Rectangle rect)
            { return Create(rect.X, rect.Y, rect.Width, rect.Height); }
        }


        #endregion

        #region // --------------------------------------- Detect a DoubleClick to Prevent a Change in Checkstate -------------------------------------- //
        private bool checkFromDoubleClick = false;
        protected override void OnItemCheck(ItemCheckEventArgs ice)
        {
            if (this.checkFromDoubleClick)
            {
                ice.NewValue = ice.CurrentValue;
                this.checkFromDoubleClick = false;
            }
            else
                base.OnItemCheck(ice);
        }

        //protected override void OnMouseDown(MouseEventArgs e)
        //{
        //    // Is this a double-click?
        //    if ((e.Button == MouseButtons.Left) && (e.Clicks > 1))
        //    {
        //        this.checkFromDoubleClick = true;
        //    }
        //    base.OnMouseDown(e);
        //}

        protected override void OnKeyDown(KeyEventArgs e)
        {
            this.checkFromDoubleClick = false;
            base.OnKeyDown(e);
        }
        #endregion




    }
}

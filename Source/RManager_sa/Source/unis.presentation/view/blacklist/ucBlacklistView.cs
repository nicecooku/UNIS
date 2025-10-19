using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.controls;
using unis.common.file_IO;

namespace unis.presentation.view.blacklist
{
    public partial class ucBlacklistView : UserControl, IBasicStyle
    {
        public delegate void ChangeBlacklistHandler(int type, int uid);
        public event ChangeBlacklistHandler onChangeBlacklist;

        const string m_listColumn = "TDS_NAME/120/true,TDC_UNIQUE_NUMBER/120/true,TDS_CLASS/120/true,TDS_ACCESSGROUP/120/true,TDS_REGDATE/120/true";
        ColumnInfos m_colLst;

        ContextPopup m_lstMenu;
        LoadingCircle m_loadingCircle;
        ucListMenuPopup ctmPopup;

        enum COL
        {
            MARK = 0,
            ID,
            NAME,
            UNIQUE,
            CLASS,
            ACCESS,
            REGDATE,
        };

        public ucBlacklistView()
        {
            InitializeComponent();

            m_colLst = new ColumnInfos();
            FileManager fileMgr = new FileManager();
            string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\BlacklistListColumn.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strReadDat))
            {
                m_colLst.Set(m_listColumn.Split(','));
            }
            else
            {
                m_colLst.Set(strReadDat.Split(','));
                if (m_colLst.Count < 2)
                    m_colLst.Set(m_listColumn.Split(','));
            }

            m_loadingCircle = new LoadingCircle();
            m_loadingCircle.Location = new Point(21, 52);
            m_loadingCircle.Size = new System.Drawing.Size(50, 50);
            m_loadingCircle.Active = true;
            m_loadingCircle.InnerCircleRadius = 10;
            m_loadingCircle.OuterCircleRadius = 15;
            m_loadingCircle.SpokeThickness = 3;
            pnlMain.Controls.Add(m_loadingCircle);
            m_loadingCircle.BringToFront();

            //SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

            ctmPopup = new ucListMenuPopup();
            ctmPopup.onClick += ctmPopup_onClick;
            m_lstMenu = new ContextPopup(ctmPopup);
        }

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST);

            // View Text 변경
            //MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_INFO)

            // Text 변경
            //btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DELETE);
            //btnDownload.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DOWNLOAD);

            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSetColumns.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            btnRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);

            this.lsvBlacklist.ClearColumns();

            ColumnHeaderEx column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            column.Width = 25;
            this.lsvBlacklist.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // m_ResourceManager.GetString(item);
            column.Width = 80;
            this.lsvBlacklist.AddColumn(column);

            foreach (ColumnInfo item in m_colLst.Gets())
            {
                string name = item.Name;
                int size = item.Size;
                bool visible = item.Visible;

                if (visible)
                {
                    column = new ColumnHeaderEx();
                    column.ColumnText = MultiLanguage.GetText(name); // m_ResourceManager.GetString(item);
                    column.Width = size;
                    this.lsvBlacklist.AddColumn(column);
                }
                
            }
            lsvBlacklist.UpdateColumns();

            pophelpCtrl.TitleText = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_INFO);// "Employee List";


            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        #region IBasicStyle 멤버


        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            btnDelete.Font = font;
            btnDownload.Font = font;

            pophelpCtrl.TextFontName = font.Name;

            // 위치 지정
            //btnDownload.Location = new Point(pnlTop.Width - btnDownload.Size.Width - 60, 20);
            //btnDelete.Location = new Point(btnDownload.Location.X - btnDelete.Size.Width - 20, 20);

            btnSave.Location = new Point(pnlTop.Width - btnSave.Size.Width - 60, 20);
            btnRefresh.Location = new Point(btnSave.Location.X - btnRefresh.Size.Width - 20, 20);
            btnSetColumns.Location = new Point(btnRefresh.Location.X - btnSetColumns.Size.Width - 20, 20);
            btnFind.Location = new Point(btnSetColumns.Location.X - btnFind.Size.Width - 20, 20);

            pnlTop.Invalidate();
        }

        public void InitData()
        {
            this.SafeInvoke(l => m_loadingCircle.Visible = true);

            InitializeData();

            this.SafeInvoke(l =>
            {
                m_loadingCircle.Visible = false;
                
                //btnAdd.Enabled = true;
                btnDelete.Enabled = true;
                
                m_lstMenu.Hide();

                if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                    btnShwoSlideMenu.Visible = true;
                else
                    btnShwoSlideMenu.Visible = false;
            });

        }

        public void Destroy()
        { }
        #endregion

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command != (byte)SocketManager.CMD.BROADCAST_SYNCH_DATA) return;

            PACKET_HEADER ph = e.PacketHeader;

            if (ph.ClientID == SystemConfig.CID) return;

            if (ph.Param1 == (int)JOB.CLASS_BLACKLIST)
            {
                int uid = BitConverter.ToInt32(ph.Param3, 0);

                DBFunction dbFunction = new DBFunction();
                User usr = dbFunction.GetUser(uid);
                SystemConfig.UserInfo.Update(usr);

                if (ph.Param2 == (int)JOB.PROC_INSERT) // 블랙리스트 추가
                {
                    this.SafeInvoke(l => InsertViewItem(usr));
                }
                else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 블랙리스트 수정
                {
                    this.SafeInvoke(l => ModifyViewItemWithID(usr));
                }
                else if (ph.Param2 == (int)JOB.PROC_DELETE) // 블랙리스트 삭제
                {
                    this.SafeInvoke(l => DeleteViewItemWithID(usr.ID));

                }
                else if (ph.Param2 == (int)JOB.PROC_RELEASE) // 블랙리스트 해제
                {
                    this.SafeInvoke(l => ReleaseBlacklistWithID(usr.ID));
                }
            }
        }

        private void InitializeData()
        {
            // 일단 속 싹 비우고
            this.SafeInvoke(l => lsvBlacklist.ClearItems());

            if (SystemConfig.ServerConfig.Gerneral.blacklist == 0)
            {
                pophelpCtrl.MessageText = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_NOMANAGE);
                return; // 블랙리스트 관리시만 리스트 표시
            }

            // 블랙리스트는 모두 표시됨

            if (SystemConfig.UserInfo == null) return;
            List<User> blackUsers = SystemConfig.UserInfo.GetUsers(1);
            foreach (User user in blackUsers)
            {
                if (user.Type == Global.USER_EMPLOYE)
                {
                    Employee emp = SystemConfig.EmployeeInfo.GetEmployee(user.ID);
                    if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                    {
                        if (SystemConfig.LogonInfo.cOffice != emp.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                    }
                    else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                    {
                        if (SystemConfig.LogonInfo.cOffice != emp.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                        if (SystemConfig.LogonInfo.cPost != emp.Post && SystemConfig.LogonInfo.cPost != Global.NONE_DEFINED) continue;
                    }
                }
                else if (user.Type == Global.USER_VISITOR)
                {
                    Visitor vstor = SystemConfig.VisitorInfo.GetVisitor(user.ID);
                    if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                    {
                        if (SystemConfig.LogonInfo.cOffice != vstor.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                    }
                    else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                    {
                        if (SystemConfig.LogonInfo.cOffice != vstor.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                        if (SystemConfig.LogonInfo.cPost != vstor.Post && SystemConfig.LogonInfo.cPost != Global.NONE_DEFINED) continue;
                    }
                }


                InsertViewItem(user);
            }

            pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGBLACKLISTLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvBlacklist.Items.Count);
        }

        public void InsertViewItemWithID(int uid)
        {
            User usr = SystemConfig.UserInfo.GetUser(uid);
            if (usr == null)
            {
                DBFunction dbFunc = new DBFunction();
                usr = dbFunc.GetUser(uid);
                SystemConfig.UserInfo.Add(usr);
                if (usr.Type == 0)
                {
                    Employee emp = dbFunc.GetEmployee(uid);
                    SystemConfig.EmployeeInfo.Add(emp);
                }
                else if (usr.Type == 1)
                {
                    Visitor vst = dbFunc.GetVisitor(uid);
                    SystemConfig.VisitorInfo.Add(vst);
                }
            }

            InsertViewItem(usr);
        }

        private void InsertViewItem(User user)
        {
            int idx = -1;
            this.SafeInvoke(l => idx = GetListItemWithID(user.ID));
            if (idx >= 0) return;
            ListViewItem lvi = new ListViewItem();
            lvi.SubItems.Add(user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
            if (m_colLst.Visible("TDS_NAME"))
                lvi.SubItems.Add(user.Name);
            if (m_colLst.Visible("TDC_UNIQUE_NUMBER"))
                lvi.SubItems.Add(user.Unique);
            string str;
            if (user.Type == Global.USER_EMPLOYE)
                str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
            else if (user.Type == Global.USER_VISITOR)
                str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
            else
                str = "";
            if (m_colLst.Visible("TDS_CLASS"))
                lvi.SubItems.Add(str);
            if (m_colLst.Visible("TDS_ACCESSGROUP"))
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(user.AccessGroup)));

            str = string.Format("{0}-{1}-{2} {3}:{4}:{5}", user.RegDate.Remove(4), user.RegDate.Remove(6).Remove(0, 4), user.RegDate.Remove(8).Remove(0, 6),
                user.RegDate.Remove(10).Remove(0, 8), user.RegDate.Remove(12).Remove(0, 10), user.RegDate.Remove(0, 12));
            if (m_colLst.Visible("TDS_REGDATE"))
                lvi.SubItems.Add(str);


            this.SafeInvoke(l => lsvBlacklist.AddItem(lvi));

            this.SafeInvoke(l => pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {0}", MultiLanguage.GetText(MultiLanUnique.TDS_REGBLACKLISTLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvBlacklist.Items.Count));
        }

        public void ModifyViewItemWithID(int uid)
        {
            User usr = SystemConfig.UserInfo.GetUser(uid);
            ModifyViewItemWithID(usr);
        }
        private void ModifyViewItemWithID(User user)
        {
            int nidx = -1;
            this.SafeInvoke(l => nidx = GetListItemWithID(user.ID));

            if (nidx < 0)
            {
                InsertViewItem(user);
                return;
            }
            if (m_colLst.Visible("TDS_NAME"))
                lsvBlacklist.Items[nidx].SubItems[(int)COL.NAME].Text = user.Name;
            if (m_colLst.Visible("TDC_UNIQUE_NUMBER"))
                lsvBlacklist.Items[nidx].SubItems[(int)COL.UNIQUE].Text = user.Unique;

            if (m_colLst.Visible("TDS_CLASS"))
            {
                if (user.Type == Global.USER_EMPLOYE)
                    lsvBlacklist.Items[nidx].SubItems[(int)COL.CLASS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                if (user.Type == Global.USER_VISITOR)
                    lsvBlacklist.Items[nidx].SubItems[(int)COL.CLASS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                else
                    lsvBlacklist.Items[nidx].SubItems[(int)COL.CLASS].Text = "";
            }
            if (m_colLst.Visible("TDS_ACCESSGROUP"))
                lsvBlacklist.Items[nidx].SubItems[(int)COL.ACCESS].Text = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(user.AccessGroup));

            if (m_colLst.Visible("TDS_REGDATE"))
            {
                string strRegDate = string.Format("{0}-{1}-{2} {3}:{4}:{5}", user.RegDate.Remove(4), user.RegDate.Remove(6).Remove(0, 4), user.RegDate.Remove(8).Remove(0, 6),
                user.RegDate.Remove(10).Remove(0, 8), user.RegDate.Remove(12).Remove(0, 10), user.RegDate.Remove(0, 12));
                lsvBlacklist.Items[nidx].SubItems[(int)COL.REGDATE].Text = strRegDate;
            }
            
            //m_lclist.SetCheck(nItem, TRUE); // 정보 변경시 자동 체크
            lsvBlacklist.Items[nidx].Checked = true;
        }

        public bool DeleteViewItemWithID(int id)
        {
            dletefm_onDelete(id, true);

            //DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
            return true;
        }

        public bool ReleaseBlacklistWithID(int id)
        {
            // 블랙리스트 뷰에서 샂게하고 사원 및 방문객뷰에 살림
            bool bResult = true;

            string str;

            int nItem = GetListItemWithID(id);
            if (nItem >= 0)
            {
                str = lsvBlacklist.Items[nItem].SubItems[(int)COL.CLASS].Text;
                if (str == MultiLanguage.GetText(MultiLanUnique.TDS_USER))
                {
                    if (onChangeBlacklist != null)
                        onChangeBlacklist(Global.USER_EMPLOYE, id);
                }
                else if (str == MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR))
                {
                    if (onChangeBlacklist != null)
                        onChangeBlacklist(Global.USER_VISITOR, id);
                }
                dletefm_onDelete(id, true);
            }

            return bResult;
        }

        void DeleteCheckedBlacklist()
        {
            CodeNames cns = new CodeNames();
            for (int i = 0; i < lsvBlacklist.Items.Count; i++)
            {
                if (lsvBlacklist.Items[i].Checked)
                    cns.Add(lsvBlacklist.Items[i].SubItems[1].Text, "");
            }

            DeleteConfirmFm dletefm = new DeleteConfirmFm(MainClassType.Blacklist, cns);
            dletefm.onDelete += new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
            dletefm.ShowDialog(this);
        }

        void dletefm_onDelete(int id, bool isSucces)
        {
            for (int i = 0; i < lsvBlacklist.Items.Count; i++)
            {
                if (Convert.ToInt32(lsvBlacklist.Items[i].SubItems[1].Text) == id && isSucces)
                    lsvBlacklist.Items[i].Remove();

            }
            Global.BioAPI_fastSearch.RemoveUser((uint)id);
            //DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
            pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGBLACKLISTLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvBlacklist.Items.Count);
        }

        private int GetListItemWithID(int uid)
        {
            int nCount = lsvBlacklist.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (lsvBlacklist.Items[i].SubItems[(int)COL.ID].Text == uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'))
                    return i;
            }
            return -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Blacklist_del)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DELETE));
                return;
            }

            DeleteCheckedBlacklist();
            
        }

        private void lsvBlacklist_MouseClick(object sender, MouseEventArgs e)
        {
            //if (e.Button == System.Windows.Forms.MouseButtons.Right)
            //{              
            //        m_lstMenu.Show(lsvBlacklist);
            //}
        }

        private void lsvBlacklist_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int nID = Convert.ToInt32(lsvBlacklist.SelectedItems[0].SubItems[(int)COL.ID].Text);
            if (nID < 1) return;

            InfoBlacklistFm ibf = new InfoBlacklistFm(nID);
            ibf.onUpdate += new InfoBlacklistFm.UpdateDelegate(ibf_onUpdate);
            ibf.ShowDialog(this);
        }

        void ibf_onUpdate(JOB type, int id)
        {
            if (type == JOB.PROC_RELEASE)
                ReleaseBlacklistWithID(id);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.TerminalMgr || !SystemConfig.LogonInfo.auth.Blacklist_change)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST));
                return;
            }

            if (lsvBlacklist.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.Text = MultiLanguage.GetText(MultiLanUnique.TDT_BLACKLIST_DOWNLOAD);
            //dlg.m_ListView = lst;
            //dlg.m_ListViewItem = lsvBlacklist.CheckedItems;
            dlg.m_SelectList = lsvBlacklist.CheckedItems.Cast<ListViewItem>().Select(item => item.SubItems[1].Text).ToList();
            dlg.m_SendType = unis.socket.SocketManager.CMD.SEND_USER3;
            dlg.ShowDialog(this);

        }

        void ctmPopup_onClick(ClickType type)
        {
            m_lstMenu.Hide();
            if (type == ClickType.Refresh)
            {
                WaitDialog.Show(false);
                WaitDialog.Message(Global.strProcessing);
                InitializeData();
                WaitDialog.Close();
            }
            else if (type == ClickType.SetColumns)
            {
                MessageBoxEx.Show("This feature is not available in blacklist.");
            }
            else if (type == ClickType.Find)
            {
                FindUserFm dlg = new FindUserFm(Global.USER_BLACKLIST);
                dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick += dlg_onDoubleClick;
                dlg.ShowDialog(this);
                dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick -= dlg_onDoubleClick;
            }
            else if (type == ClickType.Save)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv) |*.csv";
                sfd.FileName = string.Format("BlacklistViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
                if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                    return;
                }

                WaitDialog.Show(true);
                WaitDialog.Message(Global.strProcessing);

                lsvBlacklist.SaveTextFile(sfd.FileName, 1, true);
                WaitDialog.Close();
            }

        }

        void dlg_onFind(int id, int page)
        {
            int idx = GetListItemWithID(id);
            if (idx > -1)
            {
                lsvBlacklist.SelectedItems.Clear();
                lsvBlacklist.Items[idx].EnsureVisible();
                lsvBlacklist.Items[idx].Selected = true;
                lsvBlacklist.Items[idx].Focused = true;
            }
        }

        void dlg_onDoubleClick(int uid, int page)
        {
            if (GetListItemWithID(uid) < 0) return;
            if (uid < 0) return;

            InfoBlacklistFm ibf = new InfoBlacklistFm(uid);
            ibf.onUpdate += new InfoBlacklistFm.UpdateDelegate(ibf_onUpdate);
            ibf.ShowDialog(this);

        }

        private void ucBlacklistView_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Size.Height - pnlTop.Height);

            if (m_loadingCircle != null)
                m_loadingCircle.Location = new Point(lsvBlacklist.Width / 2, lsvBlacklist.Height / 2);
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnDelete.Location.X + btnDelete.Size.Width + 10, 22, 1, 12));
            //e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnDelete.Location.X + btnDelete.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnFind.Location.X + btnFind.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnFind.Location.X + btnFind.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSetColumns.Location.X + btnSetColumns.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSetColumns.Location.X + btnSetColumns.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnRefresh.Location.X + btnRefresh.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnRefresh.Location.X + btnRefresh.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSave.Location.X + btnSave.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSave.Location.X + btnSave.Size.Width + 11, 22, 1, 12));

            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width+lblTitle.Width+15, this.pnlTop.Height));

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindUserFm dlg = new FindUserFm(Global.USER_BLACKLIST);
            dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick += dlg_onDoubleClick;
            dlg.ShowDialog(this);
            dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick -= dlg_onDoubleClick;
        }

        private void btnSetColumns_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Blacklist);
            if (setColumn.ShowDialog(this) == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\BlacklistListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(strReadDat))
                {
                    string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));
                }

                InitControlText();
                InitData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);
            InitializeData();
            WaitDialog.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("BlacklistViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvBlacklist.SaveTextFile(sfd.FileName, 1, true);
            //WaitDialog.Close();
        }

        




    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.controls;
using unis.datamodel;
using unis.presentation.control;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class InOutBoardFm : BasicStyle3Fm
    {
        List<TrackControl> m_trackList = new List<TrackControl>();
        bool m_isReverse = false;

        public InOutBoardFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            lblYear.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void InOutBoardFm_Load(object sender, EventArgs e)
        {
            List<CodeName> cns = SystemConfig.AntiPassbackInfo.GetCodeNames();
            foreach (CodeName item in cns)
            {
                string strQuery = string.Format("Where C_PassbackStatus = '{0}'", item.Code);
                int nCount = 0;
                byte retVal = SocketManager.UDBClient.dbGetRecordCount("tUser", strQuery, ref nCount);

                ListViewItem lvi = new ListViewItem();
                //lvi.Name = item.Code;
                lvi.SubItems.Add(item.Code);
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add(nCount.ToString());
                lsvAntiCode.Items.Add(lvi);

            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_INOUTBOARD);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            lblAnti.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONEINFO);
            lblMoveTrack.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOVETRACK);
            lblUsers.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERINAREA);

            lblSucess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
            lblSoftPass.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK);
            lblDuress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS);

            mnuPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            mnuPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            mnuPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_count.Text = MultiLanguage.GetText(MultiLanUnique.TDS_COUNT); // string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_COUNT));

            col_usrID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_usrName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_usrUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_location.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            col_usrBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            col_usrAccGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (lsvAntiCode.CheckedItems.Count == 0) return;

            lsvUsers.Items.Clear();

            WaitDialog.Show(true);

            for (int i = 0; i < lsvAntiCode.CheckedItems.Count; i++)
            {
                string strLocation = lsvAntiCode.CheckedItems[i].SubItems[1].Text;

                List<User> usrList = SystemConfig.UserInfo.GetUsers(-1, strLocation);
                int tCount = usrList.Count;
                int cCount = 0;
                foreach (User usr in usrList)
                {
                    try
                    {
                        string strOffice;
                        if (usr.Type == 0)
                        {
                            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
                            strOffice = emp.Office;
                        }
                        else
                        {
                            Visitor vst = SystemConfig.VisitorInfo.GetVisitor(usr.ID);
                            strOffice = vst.Office;
                        }
                        ListViewItem lvi = new ListViewItem();
                        lvi.Name = usr.ID.ToString();
                        lvi.SubItems.Add(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                        lvi.SubItems.Add(usr.Name);
                        lvi.SubItems.Add(usr.Unique);
                        lvi.SubItems.Add(usr.Type == 0 ? MultiLanguage.GetText(MultiLanUnique.TDS_USER) : MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo.GetCodeName(usr.PassbackStatus)));
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(strOffice)));
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup)));
                        lsvUsers.Items.Add(lvi);
                        cCount++;
                        WaitDialog.Message(string.Format("{0} [{1}]", Global.strProcessing, strLocation), cCount, tCount);
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            lsvUsers.SortColumn(0);

            WaitDialog.Close();
        }

        private void btnImgSave_Click(object sender, EventArgs e)
        {
            if (lsvUsers.SelectedItems.Count == 0) return;
            string strUID = lsvUsers.SelectedItems[0].SubItems[1].Text;
            string strName = lsvUsers.SelectedItems[0].SubItems[2].Text;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP Files (*.bmp) |*.bmp";
            sfd.FileName = string.Format("InOutBoard_{0}_{1}_{2}.bmp", strUID, strName, lblYear.Text);
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            int width = pnlMoveTrack.Size.Width;
            int height = pnlMoveTrack.Size.Height;

            Bitmap bm = new Bitmap(width, height);
            pnlMoveTrack.DrawToBitmap(bm, new Rectangle(0, 0, width, height));

            bm.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Bmp);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindUserFm dlg = new FindUserFm(Global.USER_ALL);
            dlg.onFind += dlg_onFind;
            dlg.onClick += dlg_onClick;
            dlg.onDoubleClick += dlg_onDoubleClick;
            dlg.ShowDialog(this);
            dlg.onFind -= dlg_onFind;
            dlg.onClick -= dlg_onClick;
            dlg.onDoubleClick -= dlg_onDoubleClick;

            lsvUsers.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvUsers.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("InOutBoard_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvUsers.SaveTextFile(sfd.FileName, 1);
            WaitDialog.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lsvUsers.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            ctmPrint.Show(btnPrint, new Point());
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvUsers.Preview(MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvUsers.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvUsers.Print(MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD));
        }

        void dlg_onClick(int id, int page)
        {
            int nidx = lsvUsers.Items.IndexOfKey(id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
            lsvUsers.EnsureVisible(nidx);
            lsvUsers.Items[nidx].Selected = true;
        }

        void dlg_onDoubleClick(int id, int page)
        {
            int nidx = lsvUsers.Items.IndexOfKey(id.ToString());
            lsvUsers.EnsureVisible(nidx);
            lsvUsers.Items[nidx].Selected = true;
        }

        bool dlg_onFind(int id)
        {
            int nidx = lsvUsers.Items.IndexOfKey(id.ToString());
            if (nidx >= 0) return true;
            return false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrevYoil_Click(object sender, EventArgs e)
        {
            DateTime dt = Convert.ToDateTime(lblYear.Text);
            dt = dt.AddDays(-1);
            lblYear.Text = dt.ToString("yyyy-MM-dd");
            monthCalendar1.Visible = false;

            SearchUserMoveTrack();
        }

        private void btnNextYoil_Click(object sender, EventArgs e)
        {
            DateTime dt = Convert.ToDateTime(lblYear.Text);
            dt = dt.AddDays(1);
            lblYear.Text = dt.ToString("yyyy-MM-dd");
            monthCalendar1.Visible = false;

            SearchUserMoveTrack();
        }

        private void lsvUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchUserMoveTrack();
        }

        private void lsvUser_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvUsers.SelectedItems.Count == 0) return;

            SearchUserMoveTrack();
        }

        private void SearchUserMoveTrack()
        {
            if (lsvUsers.SelectedItems.Count == 0) return;

            m_trackList.Clear();
            pnlMoveTrack.Controls.Clear();
            pnlMoveTrack.Invalidate();
            m_isReverse = false;

            string strUID = lsvUsers.SelectedItems[0].SubItems[1].Text;

            DateTime dt = Convert.ToDateTime(lblYear.Text);

            string strQuery = string.Format(" Where L_UID={0} and C_Date = '{1}' and (L_Result = 0 or L_Result= 32 or L_Result= 33) order by C_Date, C_Time", strUID, dt.ToString("yyyyMMdd"));

            byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];

            byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter", 5, strQuery,
                            "distinct C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                            "C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                            "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result
                            );
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                    string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                    int nTid = BitConverter.ToInt32(d_tid, 0);
                    int nUid = BitConverter.ToInt32(d_uid, 0);
                    int nResult = BitConverter.ToInt32(d_result, 0);

                    Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);
                    string strZone = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo.GetCodeName(t.AreaIn));

                    TrackControl tc = new TrackControl(nResult); //120, 80 
                    tc.TID = nTid;
                    tc.onDoubleClick += tc_onDoubleClick;

                    string strDateTime = string.Format("{0} {1}", strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));
                    tc.SetInfo(strDateTime, strZone, string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), SystemConfig.TerminalInfo.GetTerminal(nTid).Name));

                    int nMargin = 12;

                    using (Graphics g = CreateGraphics())
                    {
                        SizeF sf = g.MeasureString(strDateTime, this.Font);
                        tc.Width = (int)sf.Width + nMargin;
                    }

                    if (m_trackList.Count == 0)
                        tc.Location = new Point(5, 5);
                    else
                    {
                        if (!m_isReverse)
                        {
                            if (m_trackList[m_trackList.Count - 1].Location.X + tc.Width * 2.2 > pnlMoveTrack.Width + nMargin)
                            {
                                tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X, m_trackList[m_trackList.Count - 1].Location.Y + tc.Height + 20);
                                m_isReverse = !m_isReverse;
                            }
                            else
                                tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X + tc.Width + 20, m_trackList[m_trackList.Count - 1].Location.Y);
                        }
                        else
                        {
                            if (m_trackList[m_trackList.Count - 1].Location.X - tc.Width < 0)
                            {
                                tc.Location = new Point(5, m_trackList[m_trackList.Count - 1].Location.Y + tc.Height + 20);
                                m_isReverse = !m_isReverse;
                            }
                            else
                                tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X - tc.Width - 20, m_trackList[m_trackList.Count - 1].Location.Y);
                        }
                    }
                    m_trackList.Add(tc);
                    pnlMoveTrack.Controls.Add(tc);

                }
            }
            SocketManager.UDBClient.dbFetchEnd();
        }

        void tc_onDoubleClick(int tid)
        {
            unis.presentation.view.map.InfoTerminalMap infoTMap = new unis.presentation.view.map.InfoTerminalMap(tid);
            infoTMap.ShowDialog();
        }

        private void lblYear_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            lblYear.Text = e.Start.ToString("yyyy-MM-dd");
            monthCalendar1.Visible = false;
            SearchUserMoveTrack();
        }

        private void pnlMoveTrack_Paint(object sender, PaintEventArgs e)
        {
            if (m_trackList.Count < 2) return;


            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Black, 2);
            Pen ArrowPen = new Pen(Color.Black, 5);

            ArrowPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            ArrowPen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;

            for (int i = 1; i < m_trackList.Count; i++)
            {
                TrackControl startCtrl = m_trackList[i - 1];
                TrackControl endCtrl = m_trackList[i];

                if (startCtrl.Location.Y + startCtrl.Size.Height / 2 < endCtrl.Location.Y + endCtrl.Size.Height / 2) // ↓
                {
                    g.DrawLine(ArrowPen, new Point(startCtrl.Location.X + startCtrl.Size.Width / 2, startCtrl.Location.Y + startCtrl.Size.Height),
                                   new Point(endCtrl.Location.X + endCtrl.Size.Width / 2, endCtrl.Location.Y));
                }
                else if (startCtrl.Location.X < endCtrl.Location.X) // ->
                {
                    g.DrawLine(ArrowPen, new Point(startCtrl.Location.X + startCtrl.Size.Width, startCtrl.Location.Y + startCtrl.Size.Height / 2),
                       new Point(endCtrl.Location.X, endCtrl.Location.Y + endCtrl.Size.Height / 2));
                }
                else // <-
                {
                    g.DrawLine(ArrowPen, new Point(startCtrl.Location.X, startCtrl.Location.Y + startCtrl.Size.Height / 2),
                       new Point(endCtrl.Location.X + endCtrl.Width, endCtrl.Location.Y + endCtrl.Size.Height / 2));

                }
            }
        }

        private void InOutBoardFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void InOutBoardFm_Resize(object sender, EventArgs e)
        {
            //lsvAntiCode.Size = new Size(splitContainer1.Panel1.Width - 20, splitContainer1.Panel1.Height - 45);
            lsvUsers.Size = new Size(splitContainer_main.Panel2.Width - 20, splitContainer_main.Panel2.Height - 45);
            Global.ParentDlgSize = this.Size;

            //pnlSoftPass.Location = new Point(lblSucess.Location.X + lblSucess.Width + 10, pnlSoftPass.Location.Y);
            //lblSoftPass.Location = new Point(pnlSoftPass.Location.X + pnlSoftPass.Width + 5, lblSoftPass.Location.Y);
            //pnlDuress.Location = new Point(lblSoftPass.Location.X + lblSoftPass.Width + 10, pnlDuress.Location.Y);
            //lblDuress.Location = new Point(pnlDuress.Location.X + pnlDuress.Width + 5, lblDuress.Location.Y);
        }










        //private void SearchUserMoveTrack()
        //{
        //    if (lsvUsers.SelectedItems.Count == 0) return;

        //    m_trackList.Clear();
        //    pnlMoveTrack.Controls.Clear();
        //    pnlMoveTrack.Invalidate();
        //    m_isReverse = false;

        //    string strUID = lsvUsers.SelectedItems[0].SubItems[1].Text;

        //    DateTime dt = Convert.ToDateTime(lblYear.Text);

        //    string strQuery = string.Format(" Where L_UID={0} and C_Date = '{1}' and (L_Result = 0 or L_Result= 32 or L_Result= 33) order by C_Date, C_Time", strUID, dt.ToString("yyyyMMdd"));

        //    byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
        //    byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
        //    byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
        //    byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
        //    //byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
        //    //byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
        //    //byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
        //    //byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
        //    //byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
        //    //byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
        //    byte[] d_result = new byte[4]; byte[] l_result = new byte[4];

        //    byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter", 5, strQuery,
        //                    "distinct C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
        //                    "C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
        //                    "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
        //                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
        //        //"C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
        //        //"C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
        //        //"C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
        //        //"L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
        //        //"L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
        //        //"L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
        //                    "L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result
        //                    );
        //    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        retVal = SocketManager.UDBClient.dbFetchGet();
        //        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //        {
        //            string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
        //            string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
        //            int nTid = BitConverter.ToInt32(d_tid, 0);
        //            int nUid = BitConverter.ToInt32(d_uid, 0);
        //            //string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
        //            //string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
        //            //string strCard = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
        //            //int nUserType = BitConverter.ToInt32(d_user, 0);
        //            //int nMode = BitConverter.ToInt32(d_mode, 0);
        //            //int nMatchingType = BitConverter.ToInt32(d_type, 0);
        //            int nResult = BitConverter.ToInt32(d_result, 0);

        //            string strZone = "";
        //            Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);

        //            strZone = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo.GetCodeName(t.AreaOut));

        //            /*
        //            TrackControl tc = null;
        //            tc = new TrackControl(nResult); //120, 80                    

        //            string strDateTime = string.Format("{0} {1}", strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));
        //            tc.SetInfo(strDateTime, strZone, string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), SystemConfig.TerminalInfo.GetTerminal(nTid).Name));
        //            using (Graphics g = CreateGraphics())
        //            {
        //                SizeF sf = g.MeasureString(strDateTime, this.Font);
        //                tc.Width = (int)sf.Width + 10;
        //            }

        //            if (m_trackList.Count == 0)
        //                tc.Location = new Point(5, 5);
        //            else
        //            {
        //                if (!m_isReverse)
        //                {
        //                    if (m_trackList[m_trackList.Count - 1].Location.X + tc.Width + tc.Width > pnlMoveTrack.Width)
        //                    {
        //                        tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X, m_trackList[m_trackList.Count - 1].Location.Y + tc.Height + 20);
        //                        m_isReverse = !m_isReverse;
        //                    }
        //                    else
        //                        tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X + tc.Width + 20, m_trackList[m_trackList.Count - 1].Location.Y);
        //                }
        //                else
        //                {
        //                    if (m_trackList[m_trackList.Count - 1].Location.X - tc.Width < 0)
        //                    {
        //                        tc.Location = new Point(5, m_trackList[m_trackList.Count - 1].Location.Y + tc.Height + 20);
        //                        m_isReverse = !m_isReverse;
        //                    }
        //                    else
        //                        tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X - tc.Width - 20, m_trackList[m_trackList.Count - 1].Location.Y);
        //                }
        //            }
        //            m_trackList.Add(tc);
        //            pnlMoveTrack.Controls.Add(tc);
        //            */

        //            for (int i = 0; i < 2; i++)
        //            {
        //                if (i == 0)
        //                    if (m_trackList.Count > 0 && m_trackList[m_trackList.Count - 1].Zone.Substring(4, t.AreaIn.Length) == t.AreaIn)
        //                        continue;
        //                    else
        //                        strZone = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo.GetCodeName(t.AreaIn));
        //                else
        //                    strZone = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo.GetCodeName(t.AreaOut));

        //                TrackControl tc = null;
        //                /*
        //                if (nResult == 0)
        //                    tc = new TrackControl(true); //120, 80                    
        //                else
        //                    tc = new TrackControl(false); //120, 80                    
        //                */
        //                tc = new TrackControl(nResult); //120, 80 
        //                tc.TID = nTid;
        //                tc.onDoubleClick += tc_onDoubleClick;

        //                string strDateTime = string.Format("{0} {1}", strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));
        //                tc.SetInfo(strDateTime, strZone, string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), SystemConfig.TerminalInfo.GetTerminal(nTid).Name));

        //                int nMargin = 12;

        //                using (Graphics g = CreateGraphics())
        //                {
        //                    SizeF sf = g.MeasureString(strDateTime, this.Font);
        //                    tc.Width = (int)sf.Width + nMargin;
        //                }

        //                if (m_trackList.Count == 0)
        //                    tc.Location = new Point(5, 5);
        //                else
        //                {
        //                    if (!m_isReverse)
        //                    {
        //                        //if (m_trackList[m_trackList.Count - 1].Location.X + tc.Width + tc.Width > pnlMoveTrack.Width)
        //                        if (m_trackList[m_trackList.Count - 1].Location.X + tc.Width * 2.2 > pnlMoveTrack.Width + nMargin)
        //                        {
        //                            tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X, m_trackList[m_trackList.Count - 1].Location.Y + tc.Height + 20);
        //                            m_isReverse = !m_isReverse;
        //                        }
        //                        else
        //                            tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X + tc.Width + 20, m_trackList[m_trackList.Count - 1].Location.Y);
        //                    }
        //                    else
        //                    {
        //                        if (m_trackList[m_trackList.Count - 1].Location.X - tc.Width < 0)
        //                        {
        //                            tc.Location = new Point(5, m_trackList[m_trackList.Count - 1].Location.Y + tc.Height + 20);
        //                            m_isReverse = !m_isReverse;
        //                        }
        //                        else
        //                            tc.Location = new Point(m_trackList[m_trackList.Count - 1].Location.X - tc.Width - 20, m_trackList[m_trackList.Count - 1].Location.Y);
        //                    }
        //                }
        //                m_trackList.Add(tc);
        //                pnlMoveTrack.Controls.Add(tc);

        //            }

        //        }
        //    }
        //    SocketManager.UDBClient.dbFetchEnd();
        //}

        //private void cbbType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SetComboBox();
        //}

        //private void cbbBranch_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SetComboBox();
        //}

        //private void cbbDept_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SetComboBox();
        //}

        //private void cbbUser_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}

        //private void RefreshContent()
        //{
        // 권한에 따른 소속정보 리스트 작업
        //if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
        //{
        //    cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
        //    cbbBranch.SelectedIndex = 0;
        //    cbbBranch.Enabled = false;

        //    cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
        //    cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));
        //    cbbDept.SelectedIndex = 1;
        //}
        //else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
        //{
        //    // 자기사업장 & 미지정만 표시
        //    cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
        //    cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
        //    cbbBranch.SelectedIndex = 1;

        //    foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
        //    {
        //        cbbDept.Items.Add(Common.GetCodeNameString(cn));
        //    }
        //    cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

        //}
        //else // 전체 관리자
        //{
        //    CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
        //    for (int i = 0; i < cnArr.Length; i++)
        //    {
        //        cbbBranch.Items.Add(Common.GetCodeNameString(cnArr[i]));
        //    }
        //    cbbBranch.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

        //    cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
        //    for (int j = 0; j < cnArr.Length; j++)
        //    {
        //        cbbDept.Items.Add(Common.GetCodeNameString(cnArr[j]));
        //    }
        //    cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));
        //}

        //}

        //private void SetComboBox()
        //{
        //    cbbUser.Items.Clear();

        //    cbbUser.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE)));
        //    foreach (User usr in SystemConfig.UserInfo.GetUsers(cbbType.SelectedIndex, 1))
        //    {
        //        string strOffice, strPost;
        //        if (cbbType.SelectedIndex == 0)
        //        {
        //            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
        //            strOffice = emp.Office;
        //            strPost = emp.Post;
        //        }
        //        else
        //        {
        //            Visitor vst = SystemConfig.VisitorInfo.GetVisitor(usr.ID);
        //            strOffice = vst.Office;
        //            strPost = vst.Post;
        //        }

        //        string strBranchCode = Common.GetCode(cbbBranch.Text);
        //        if (!string.IsNullOrEmpty(strBranchCode) && strBranchCode != Global.NONE_DEFINED)
        //        {
        //            if (strOffice != strBranchCode)
        //                continue;
        //        }
        //        string strDeptCode = Common.GetCode(cbbDept.Text);
        //        if (!string.IsNullOrEmpty(strDeptCode) && strDeptCode != Global.NONE_DEFINED)
        //        {
        //            if (strPost != strDeptCode)
        //                continue;
        //        }

        //        cbbUser.Items.Add(string.Format("{0} : {1}", usr.ID, usr.Name));
        //    }
        //}

        //private void txtUser_TextChanged(object sender, EventArgs e)
        //{
        //    for (int i = 0; i < cbbUser.Items.Count; i++)
        //    {
        //        if (cbbUser.Items[i].ToString().IndexOf(txtUser.Text) >= 0)
        //        {
        //            cbbUser.SelectedIndex = i;
        //            break;
        //        }
        //    }
        //}







    }
}

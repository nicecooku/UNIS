using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.file_IO;
using unis.datamodel;
using System.IO;
using unis.socket;
using unis.socket.client;
using System.Runtime.InteropServices;
using unis.controls;
using unis.presentation.view.access.wizard;


namespace unis.presentation.view.access
{
    public partial class ucAccess : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(JOB info, int uid);
        public event UpdateDelegate onUpdate;

        string[] m_listColumnTimeZone = { "TDS_ID", "TDS_NAME" };
        string[] m_listColumnAccessTime = { "TDS_ID", "TDS_NAME" };
        string[] m_listColumnAccessArea = { "TDS_ID", "TDS_NAME", "TDS_ACCESSTIME" };
        string[] m_listColumnAccessGroup = { "TDS_ID", "TDS_NAME", "TDS_ACCESSAREA" };
        //   List<string> m_colLst;

        DBFunction m_dbFunc = new DBFunction();

        public ucAccess()
        {
            InitializeComponent();

            customTabControl1.Items.Add(tlpTimeZone);
            customTabControl1.Items.Add(tlpAccessSchedule);
            customTabControl1.Items.Add(tlpAccessArea);
            customTabControl1.Items.Add(tlpAccessGroup);
        }

        #region IBasicStyle 멤버
        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS);

            btnWizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnSendToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL);



            lblTitleMsg1.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_TIMEZONE);
            lblTitleMsg2.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ACCTIME);
            lblTitleMsg3.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ACCAREA);
            lblTitleMsg4.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ACCGROUP);

            customTabControl1.Text(0, MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE));
            customTabControl1.Text(1, MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME));
            customTabControl1.Text(2, MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSAREA));
            customTabControl1.Text(3, MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            customTabControl1.SelectedIndex = 0; // 초기탭

            btnTimeZoneAdd.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_TIMEZONE);
            btnTimeZoneDelete.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
            btnScheduleAdd.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSTIME);
            btnScheduleDelete.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
            btnAreaAdd.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSAREA);
            btnAreaDelete.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
            btnGroupAdd.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSGROUP);
            btnGroupDelete.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            //타임존
            this.lsvTimeZone.ClearColumns();
            ColumnHeaderEx columnTimeZone = new ColumnHeaderEx();
            columnTimeZone.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            columnTimeZone.Width = 25;
            this.lsvTimeZone.AddColumn(columnTimeZone);
            int i = 0;
            for (i = 0; i < m_listColumnTimeZone.Length; i++)
            //foreach (string item in m_listColumnTimeZone)
            {
                columnTimeZone = new ColumnHeaderEx();
                columnTimeZone.ColumnText = MultiLanguage.GetText(m_listColumnTimeZone[i]); // m_ResourceManager.GetString(item);                    
                columnTimeZone.Width = i == 1 ? 500 : 100;
                this.lsvTimeZone.AddColumn(columnTimeZone);
            }
            lsvTimeZone.UpdateColumns();

            //스케줄
            this.lsvSchedule.ClearColumns();
            ColumnHeaderEx columnSchedule = new ColumnHeaderEx();
            columnSchedule.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            columnSchedule.Width = 25;
            this.lsvSchedule.AddColumn(columnSchedule);
            for (i = 0; i < m_listColumnAccessTime.Length; i++)
            //foreach (string item in m_listColumnAccessTime)
            {
                columnSchedule = new ColumnHeaderEx();
                columnSchedule.ColumnText = MultiLanguage.GetText(m_listColumnAccessTime[i]);
                columnSchedule.Width = i == 1 ? 500 : 100;
                this.lsvSchedule.AddColumn(columnSchedule);
            }
            this.lsvSchedule.UpdateColumns();

            //출입구역
            this.lsvAccessArea.ClearColumns();
            ColumnHeaderEx columnArea = new ColumnHeaderEx();
            columnArea.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            columnArea.Width = 25;
            this.lsvAccessArea.AddColumn(columnArea);
            for (i = 0; i < m_listColumnAccessArea.Length; i++)
            //foreach (string item in m_listColumnAccessArea)
            {
                columnArea = new ColumnHeaderEx();
                columnArea.ColumnText = MultiLanguage.GetText(m_listColumnAccessArea[i]);
                columnArea.Width = i == 2 ? 500 : 100;
                this.lsvAccessArea.AddColumn(columnArea);
            }
            this.lsvAccessArea.UpdateColumns();

            //출입그룹
            this.lsvAccessGroup.ClearColumns();
            ColumnHeaderEx columnGroup = new ColumnHeaderEx();
            columnGroup.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            columnGroup.Width = 25;
            this.lsvAccessGroup.AddColumn(columnGroup);
            for (i = 0; i < m_listColumnAccessGroup.Length; i++)
            //foreach (string item in m_listColumnAccessGroup)
            {
                columnGroup = new ColumnHeaderEx();
                columnGroup.ColumnText = MultiLanguage.GetText(m_listColumnAccessGroup[i]);
                columnGroup.Width = i == 2 ? 500 : 100;
                this.lsvAccessGroup.AddColumn(columnGroup);
            }
            this.lsvAccessGroup.UpdateColumns();
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            btnWizard.Font = font;
            btnSendToTerminal.Font = font;

            btnTimeZoneAdd.Font = font;
            btnTimeZoneDelete.Font = font;
            btnScheduleAdd.Font = font;
            btnScheduleDelete.Font = font;
            btnAreaAdd.Font = font;
            btnAreaDelete.Font = font;
            btnGroupAdd.Font = font;
            btnGroupDelete.Font = font;

            // 위치 지정
            btnSendToTerminal.Location = new Point(pnlTop.Width - btnSendToTerminal.Width - 60, 20);
            btnWizard.Location = new Point(btnSendToTerminal.Location.X - btnWizard.Width - 20, 20);

            pnlTop.Invalidate();
        }

        public void InitData()
        {
            //SocketManager.UDBClient.dbExecuteQuery("delete from cTimezone ");
            //SocketManager.UDBClient.dbExecuteQuery("delete from iTimezone ");
            //SocketManager.UDBClient.dbExecuteQuery("delete from cAccessTime ");
            // 기본 값 등록
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE];
            byte[] l_code = new byte[4];
            byte retVal = SocketManager.UDBClient.dbRecordRead("cTimezone", 1, "where c_code ='0001'",
                          "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                //string strQuery = "INSERT Into cTimezone (C_Code, C_Name, L_AuthValue, C_Remark) VALUES ('0000', 'Default', 1, '001000000000000000000000000000000000')";
                string strQuery = "INSERT Into cTimezone (C_Code, C_Name, L_AuthValue, C_Remark) VALUES ('0001', 'Default', 1, '999000000000000000000000000000000000')";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            retVal = SocketManager.UDBClient.dbRecordRead("iTimezone", 1, "where c_code ='0001'",
                          "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                string strQuery = "INSERT Into iTimezone (C_Code, C_Timezone) VALUES ('0001', '00002359')";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            retVal = SocketManager.UDBClient.dbRecordRead("cAccessTime", 1, "where c_code ='0001'",
                           "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                string strQuery = "INSERT Into cAccessTime (C_Code,C_Name,L_Flag,C_Holiday, C_Sun, C_Mon, C_The, C_Wed, C_Thu, C_Fri, C_Sat, C_Hol, C_Remark) VALUES ('0001', 'Default', 1, '****', '0001', '0001', '0001', '0001', '0001', '0001', '0001', '****', '')";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }

            GetDataFromDB(3);
            GetDataFromDB(2);
            GetDataFromDB(1);
            GetDataFromDB(0);

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void Destroy()
        {
        }

        #endregion

        //uint CallbackMethod1(IntPtr pSendBuf, uint RecvLen)
        //{
        //    MessageBoxEx.Show("Callback 함수 호출1");

        //    byte[] array = new byte[RecvLen];
        //    Marshal.Copy(pSendBuf, array, 0, (int)RecvLen);

        //    return 1;
        //}

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnWizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }

            WizardAccessFm dlg = new WizardAccessFm();
            dlg.onAccessTimeUpdate += accTimeDlg_onUpdate;
            dlg.onAccesAreaUpdate += accAreaDlg_onUpdate;
            dlg.onAccessGroupUpdate += accGroupDlg_onUpdate;
            //dlg.onAccessTimeUpdate += new InfoAccessTimeFm.UpdateDelegate(accTimeDlg_onUpdate);
            dlg.ShowDialog(this);
        }

        private void btnSendToTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }

            SyncTerminalFm syncTerminal = new SyncTerminalFm();
            syncTerminal.m_SendType = SocketManager.CMD.SEND_ACCESSINFO;
            syncTerminal.ShowDialog(this);
        }

        private void btnShowSiledMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        #region ------------------------------------ TimeZone ------------------------------------
        private void btnTimeZoneAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            //if(lsvTimeZone.Items.Count >= 123)  //modify 2019.06.11
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT));
            //    return;
            //}

            InfoTimeZoneFm upDlg = new InfoTimeZoneFm();
            upDlg.onUpdate += new InfoTimeZoneFm.UpdateDelegate(timezoneDlg_onUpdate);
            upDlg.m_strCode = "";
            upDlg.ShowDialog(this);
        }

        void timezoneDlg_onUpdate(string code, string name)
        {
            if (lsvTimeZone.Items.ContainsKey(code))
            {
                int idx = lsvTimeZone.Items.IndexOfKey(code);
                lsvTimeZone.Items[idx].SubItems[2].Text = name;
            }
            else
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Name = code;
                lvi.SubItems.Add(code);
                lvi.SubItems.Add(name);
                lsvTimeZone.Items.Add(lvi);

            }
        }

        private void btnTimeZoneDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            string strMsg;

            int nCheckCount = lsvTimeZone.CheckedItems.Count;
            int nCount = lsvTimeZone.Items.Count;

            if (nCheckCount == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (nCheckCount == 1 && lsvTimeZone.CheckedItems[0].SubItems[1].Text == "0000")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DEFAULTCODE_NOTDELETE), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            strMsg = string.Format("[{0}: {1}] {2}", MultiLanguage.GetText(MultiLanUnique.TDS_SELECTEDTIMEZONE), nCheckCount, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_ACCESS));
            if (MessageBoxEx.Show(strMsg, "", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                return;

            bool bResult = true;
            string sCode = "";

            for (int i = nCount - 1; i >= 0; i--)
            {
                if (lsvTimeZone.Items[i].Checked)
                {
                    sCode = lsvTimeZone.Items[i].SubItems[1].Text;

                    if (sCode == "0000")
                    {
                        //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DEFAULTCODE_NOTDELETE), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        continue;
                    }

                    //Database 삭제
                    if (DBDeleteCode(0, sCode))
                    {
                        lsvTimeZone.Items[i].Remove();
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
            }

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SocketFunction m_socFunc = new SocketFunction();
                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        private void lsvTimeZone_DoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvTimeZone.SelectedItems.Count < 1) return;

            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }

            string sCode = lsvTimeZone.SelectedItems[0].SubItems[1].Text;
            if (sCode.Length <= 0) return;

            InfoTimeZoneFm upDlg = new InfoTimeZoneFm();
            upDlg.onUpdate += new InfoTimeZoneFm.UpdateDelegate(timezoneDlg_onUpdate);
            upDlg.m_strCode = sCode;
            upDlg.ShowDialog(this);
        }
        #endregion

        #region ------------------------------------ Access Time ------------------------------------
        private void btnScheduleAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            //if (lsvSchedule.Items.Count >= 123)  //modify 2019.06.11
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT));
            //    return;
            //}
            InfoAccessTimeFm upDlg = new InfoAccessTimeFm();
            upDlg.onUpdate += new InfoAccessTimeFm.UpdateDelegate(accTimeDlg_onUpdate);
            upDlg.ShowDialog(this);
        }

        private void btnScheduleDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            string strMsg;

            int nCheckCount = lsvSchedule.CheckedItems.Count;
            int nCount = lsvSchedule.Items.Count;

            if (nCheckCount == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (nCheckCount == 1 && lsvSchedule.CheckedItems[0].SubItems[1].Text == "0000")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DEFAULTCODE_NOTDELETE), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            strMsg = string.Format("[{0}: {1}] {2}", MultiLanguage.GetText(MultiLanUnique.TDS_SELECTEDACCTIME), nCheckCount, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_ACCESS));
            if (MessageBoxEx.Show(strMsg, "", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                return;

            bool bResult = true;
            string sCode = "";

            for (int i = nCount - 1; i >= 0; i--)
            {
                sCode = lsvSchedule.Items[i].SubItems[1].Text;
                if (sCode == "0000")
                {
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DEFAULTCODE_NOTDELETE), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    continue;
                }

                if (lsvSchedule.Items[i].Checked)
                {
                    if (DBDeleteCode(1, sCode))
                    {
                        lsvSchedule.Items[i].Remove();
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
            }

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SocketFunction m_socFunc = new SocketFunction();
                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void lsvSchedule_DoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvSchedule.SelectedItems.Count < 1) return;

            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }

            string sCode = lsvSchedule.SelectedItems[0].SubItems[1].Text;
            if (sCode.Length <= 0) return;

            InfoAccessTimeFm upDlg = new InfoAccessTimeFm();
            upDlg.onUpdate += new InfoAccessTimeFm.UpdateDelegate(accTimeDlg_onUpdate);
            upDlg.m_strCode = sCode;
            upDlg.ShowDialog(this);
        }

        void accTimeDlg_onUpdate(string code, string name)
        {
            if (lsvSchedule.Items.ContainsKey(code))
            {
                int idx = lsvSchedule.Items.IndexOfKey(code);
                lsvSchedule.Items[idx].SubItems[2].Text = name;
            }
            else
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Name = code;
                lvi.SubItems.Add(code);
                lvi.SubItems.Add(name);
                lsvSchedule.Items.Add(lvi);

            }
        }
        #endregion

        #region ------------------------------------ Access Area ------------------------------------
        private void btnAreaAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            //if (lsvAccessArea.Items.Count > 123)  //modify 2019.06.11
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT));
            //    return;
            //}
            InfoAccessAreaFm upDlg = new InfoAccessAreaFm();
            upDlg.onUpdate += new InfoAccessAreaFm.UpdateDelegate(accAreaDlg_onUpdate);
            upDlg.ShowDialog(this);
        }

        private void lsvAccessArea_DoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvAccessArea.SelectedItems.Count < 1) return;

            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }

            string sCode = lsvAccessArea.SelectedItems[0].SubItems[1].Text;
            if (sCode.Length <= 0) return;

            InfoAccessAreaFm upDlg = new InfoAccessAreaFm();
            upDlg.onUpdate += new InfoAccessAreaFm.UpdateDelegate(accAreaDlg_onUpdate);
            upDlg.m_strCode = sCode;
            upDlg.ShowDialog(this);
        }

        void accAreaDlg_onUpdate(string code, string name, string remark)
        {
            if (lsvAccessArea.Items.ContainsKey(code))
            {
                int idx = lsvAccessArea.Items.IndexOfKey(code);
                lsvAccessArea.Items[idx].SubItems[2].Text = name;
                lsvAccessArea.Items[idx].SubItems[3].Text = remark;
            }
            else
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Name = code;
                lvi.SubItems.Add(code);
                lvi.SubItems.Add(name);
                lvi.SubItems.Add(remark);
                lsvAccessArea.Items.Add(lvi);
            }
        }

        private void btnAreaDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            int nCount = lsvAccessArea.Items.Count;
            int nCheckCount = lsvAccessArea.CheckedItems.Count;

            if (nCheckCount == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string strMsg;
            strMsg = string.Format("[{0}: {1}] {2}", MultiLanguage.GetText(MultiLanUnique.TDS_SELECTEDACCAREA), nCheckCount, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_ACCESS));
            if (MessageBoxEx.Show(strMsg, "", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                return;

            bool bResult = true;
            string strQ = "";
            string sAreaCode = "";
            byte[] d_tid = new byte[4];
            byte[] l_tid = new byte[4];
            List<int> lstTerminal = new List<int>();

            byte retVal;
            for (int i = nCount - 1; i >= 0; i--)
            {
                sAreaCode = lsvAccessArea.Items[i].SubItems[1].Text;

                if (lsvAccessArea.Items[i].Checked)
                {
                    strQ = string.Format("where C_Code = '{0}'", sAreaCode);
                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("iAccessArea", 1, strQ,
                            "L_Tid", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid);

                        int nCnt = 0;
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                nCnt = 0;
                                foreach (int val in lstTerminal)
                                {
                                    nCnt++;
                                    if (val == Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)))
                                    {
                                        break;
                                    }
                                }

                                if (nCnt == lstTerminal.Count)
                                {
                                    lstTerminal.Add(Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)));
                                }
                            }
                        }

                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            bResult = false;
                        }
                    }
                    catch { }
                    finally
                    {
                        SocketManager.UDBClient.dbFetchEnd();
                    }

                    if (!bResult) break;


                    //Database 삭제
                    if (DBDeleteCode(2, sAreaCode))
                    {
                        lsvAccessArea.Items[i].Remove();
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
            }

            foreach (int tid in lstTerminal)
            {
                m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, tid, Global.NONE_DEFINED, Global.NONE_DEFINED);
            }

            lstTerminal.Clear();

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SocketFunction m_socFunc = new SocketFunction();
                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region ------------------------------------ Access Group ------------------------------------
        private void btnGroupAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            //if (lsvAccessGroup.Items.Count > 123)  //modify 2019.06.11
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT));
            //    return;
            //}
            InfoAccessGroupFm upDlg = new InfoAccessGroupFm();
            upDlg.onUpdate += new InfoAccessGroupFm.UpdateDelegate(accGroupDlg_onUpdate);
            upDlg.onGetScheduleCode += new InfoAccessGroupFm.AccessGroupDelegate(upDlg_onUpdate_GetListItemWithCode2);
            upDlg.ShowDialog(this);
        }

        private void lsvAccessGroup_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvAccessGroup.SelectedItems.Count < 1) return;

            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }

            string sCode = lsvAccessGroup.SelectedItems[0].SubItems[1].Text;
            if (sCode.Length <= 0) return;

            InfoAccessGroupFm upDlg = new InfoAccessGroupFm();
            upDlg.onUpdate += new InfoAccessGroupFm.UpdateDelegate(accGroupDlg_onUpdate);
            upDlg.onGetScheduleCode += new InfoAccessGroupFm.AccessGroupDelegate(upDlg_onUpdate_GetListItemWithCode2);
            upDlg.m_strCode = sCode;
            upDlg.ShowDialog(this);
        }

        void accGroupDlg_onUpdate(string code, string name, string remark)
        {
            if (lsvAccessGroup.Items.ContainsKey(code))
            {
                int idx = lsvAccessGroup.Items.IndexOfKey(code);
                lsvAccessGroup.Items[idx].SubItems[2].Text = name;
                lsvAccessGroup.Items[idx].SubItems[3].Text = remark;
            }
            else
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Name = code;
                lvi.SubItems.Add(code);
                lvi.SubItems.Add(name);
                lvi.SubItems.Add(remark);
                lsvAccessGroup.Items.Add(lvi);
            }
        }

        private void btnGroupDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS));
                return;
            }
            int nCount = lsvAccessGroup.Items.Count;
            int nCheckCount = lsvAccessGroup.CheckedItems.Count;

            if (nCheckCount == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string strMsg;
            strMsg = string.Format("[{0}: {1}] {2}", MultiLanguage.GetText(MultiLanUnique.TDS_SELECTEDACCGROUP), nCheckCount, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_ACCESS));
            if (MessageBoxEx.Show(strMsg, "", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                return;


            bool bResult = true;
            string strQ = "";
            string sGroupCode = "";
            string sAreaCode = "";
            string sOneAreaCode = "";
            byte[] d_tid = new byte[4];
            byte[] l_tid = new byte[4];
            List<int> lstTerminal = new List<int>();
            Dictionary<int, int> usrList = new Dictionary<int, int>();

            byte retVal;
            for (int i = nCount - 1; i >= 0; i--)
            {
                sGroupCode = lsvAccessGroup.Items[i].SubItems[1].Text;
                sAreaCode = lsvAccessGroup.Items[i].SubItems[3].Text;

                if (lsvAccessGroup.Items[i].Checked)
                {
                    for (int j = 0; j < sOneAreaCode.Length; j++)
                    {
                        sOneAreaCode = sAreaCode.Substring(i, 4);
                        strQ = string.Format("where C_Code = '{0}'", sOneAreaCode);
                        try
                        {
                            retVal = SocketManager.UDBClient.dbFetchRead("iAccessArea", 1, strQ,
                                "L_Tid", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid);

                            int nCnt = 0;
                            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                retVal = SocketManager.UDBClient.dbFetchGet();
                                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    nCnt = 0;
                                    foreach (int val in lstTerminal)
                                    {
                                        nCnt++;
                                        if (val == Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)))
                                        {
                                            break;
                                        }
                                    }

                                    if (nCnt == lstTerminal.Count)
                                    {
                                        lstTerminal.Add(Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)));
                                    }
                                }
                            }

                            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                            {
                                bResult = false;
                            }
                        }
                        catch { }
                        finally
                        {
                            SocketManager.UDBClient.dbFetchEnd();
                        }

                        if (!bResult) break;

                        j += 5; //Code 4자리씩 끊어서

                    }

                    //Database 삭제
                    if (DBDeleteCode(3, sGroupCode))
                    {
                        lsvAccessGroup.Items[i].Remove();

                        byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
                        byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
                        string wq = string.Format("Where C_AccessGroup = '{0}'", sGroupCode);

                        retVal = SocketManager.UDBClient.dbFetchRead("tUser", 2, wq,
                           "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                           "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type
                           );
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                int nUid = BitConverter.ToInt32(d_id, 0);
                                int nType = BitConverter.ToInt32(d_type, 0);
                                //
                                usrList.Add(nUid, nType);

                            }
                            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                            {
                                bResult = false;
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            bResult = false;
                        }
                        SocketManager.UDBClient.dbFetchEnd();

                        SocketManager.UDBClient.dbExecuteQuery(string.Format("Update tUser Set C_AccessGroup = '{0}'  Where C_AccessGroup = '{1}'", Global.NONE_DEFINED, sGroupCode));
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
            }


            foreach (int tid in lstTerminal)
            {
                m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, tid, Global.NONE_DEFINED, Global.NONE_DEFINED);
            }

            lstTerminal.Clear();

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                // 사용자 동기화                                                
                foreach (KeyValuePair<int, int> item in usrList)
                {
                    if (onUpdate != null)
                        onUpdate(JOB.PROC_MODIFY, item.Key);

                    if (item.Value == Global.USER_EMPLOYE)
                        socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, item.Key, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                    else if (item.Value == Global.USER_VISITOR)
                        socFunc.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_MODIFY, item.Key, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                    System.Threading.Thread.Sleep(50); 

                }

            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SystemConfig.AccessInfo = m_dbFunc.CreateRestrictAccessGroupList();
        }

        int upDlg_onUpdate_GetListItemWithCode2(string strCode, int nCol, ref string str)
        {
            str = "";
            int nItem = FindItemWithColumnID(1, strCode);
            if (nItem >= 0)
            {
                str = lsvSchedule.Items[nItem].SubItems[2].Text;
            }
            return nItem;
        }

        #endregion


        private void tabAccess_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nSel = tabAccess.SelectedIndex;

            GetDataFromDB(nSel);
        }

        private void GetDataFromDB(int nTabIndex)
        {
            byte retVal;
            int nCount = 0;

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE];
            byte[] l_code = new byte[4];

            byte[] d_name = new byte[SIZE.VAR_CODE30];
            byte[] l_name = new byte[4];

            byte[] d_accesstimecode = new byte[SIZE.MAX_ACU_DOOR + 1]; byte[] l_accesstimecode = new byte[4];
            byte[] d_accesstimecode2 = new byte[SIZE.MAX_ACU_DOOR + 1]; byte[] l_accesstimecode2 = new byte[4];
            byte[] d_accesstimecode3 = new byte[SIZE.MAX_ACU_DOOR + 1]; byte[] l_accesstimecode3 = new byte[4];
            byte[] d_accesstimecode4 = new byte[SIZE.MAX_ACU_DOOR + 1]; byte[] l_accesstimecode4 = new byte[4];

            byte[] d_accessname = new byte[SIZE.VAR_CODE30];
            byte[] l_accessname = new byte[4];

            switch (nTabIndex)
            {
                case 0:    // 타임존
                    {
                        lsvTimeZone.Items.Clear();
                        nCount = 0;
                        try
                        {
                            retVal = SocketManager.UDBClient.dbFetchRead("cTimezone", 2, "order by c_code",
                                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    if (Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)).Equals(Global.NONE_DEFINED))
                                    {
                                        nCount++;
                                    }
                                    else
                                    {
                                        string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                                        ListViewItem lsv = new ListViewItem();
                                        lsv.Name = strCode;
                                        lsv.SubItems.Add(strCode);
                                        lsv.SubItems.Add(Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));
                                        lsvTimeZone.Items.Add(lsv);
                                    }
                                }
                            }
                        }
                        catch { }
                        finally
                        {
                            SocketManager.UDBClient.dbFetchEnd();
                        }
                    }
                    break;
                case 1:     //출입 스케줄
                    {
                        lsvSchedule.Items.Clear();
                        nCount = 0;
                        try
                        {
                            retVal = SocketManager.UDBClient.dbFetchRead("cAccessTime", 2, "order by c_code",
                                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    if (Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)).Equals(Global.NONE_DEFINED))
                                    {
                                        nCount++;
                                    }
                                    else
                                    {
                                        string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                                        ListViewItem lsv = new ListViewItem();
                                        lsv.Name = strCode;
                                        lsv.SubItems.Add(strCode);
                                        lsv.SubItems.Add(Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));
                                        lsvSchedule.Items.Add(lsv);
                                    }
                                }
                            }
                        }
                        catch { }
                        finally
                        { SocketManager.UDBClient.dbFetchEnd(); }
                    }
                    break;
                case 2:     //출입 구역
                    {
                        lsvAccessArea.Items.Clear();
                        nCount = 0;

                        try
                        {
                            retVal = SocketManager.UDBClient.dbFetchRead("cAccessArea a left outer join cAccessTime b on a.C_AccessTime = b.C_Code", 7, "order by a.C_Code",
                                "a.C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                                "a.C_AccessTime", UDBClient.DefColType.COL_VCHAR, d_accesstimecode, d_accesstimecode.Length, l_accesstimecode,
                                "a.C_AccessTime2", UDBClient.DefColType.COL_CHAR, d_accesstimecode2, d_accesstimecode2.Length, l_accesstimecode2,
                                "a.C_AccessTime3", UDBClient.DefColType.COL_CHAR, d_accesstimecode3, d_accesstimecode3.Length, l_accesstimecode3,
                                "a.C_AccessTime4", UDBClient.DefColType.COL_CHAR, d_accesstimecode4, d_accesstimecode4.Length, l_accesstimecode4,
                                "b.C_Name", UDBClient.DefColType.COL_VCHAR, d_accessname, d_accessname.Length, l_accessname);
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    if (Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)).Equals(Global.NONE_DEFINED))
                                    {
                                        nCount++;
                                    }
                                    else
                                    {
                                        string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                                        ListViewItem lsv = new ListViewItem();
                                        lsv.Name = strCode;
                                        lsv.SubItems.Add(strCode);
                                        lsv.SubItems.Add(Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));

                                        //strAccessTimeCode = Common.GetString(d_accesstimecode, 0, BitConverter.ToInt32(l_accesstimecode, 0));
                                        //if (strAccessTimeCode.Length == 0 || strAccessTimeCode.Equals(Global.NONE_DEFINED))                                       
                                        //    strAccessTimeName = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));                                       
                                        //else                                       
                                        //    strAccessTimeName = string.Format("{0} : {1}", strAccessTimeCode, Common.GetString(d_accessname, 0, BitConverter.ToInt32(l_accessname, 0)));

                                        string strAccessTimeCode = Common.GetString(d_accesstimecode, 0, BitConverter.ToInt32(l_accesstimecode, 0));
                                        string strAccessTimeCode2 = Common.GetString(d_accesstimecode2, 0, BitConverter.ToInt32(l_accesstimecode2, 0));
                                        string strAccessTimeCode3 = Common.GetString(d_accesstimecode3, 0, BitConverter.ToInt32(l_accesstimecode3, 0));
                                        string strAccessTimeCode4 = Common.GetString(d_accesstimecode4, 0, BitConverter.ToInt32(l_accesstimecode4, 0));

                                        lsv.SubItems.Add(string.Format("{0},{1},{2},{3}", strAccessTimeCode, strAccessTimeCode2, strAccessTimeCode3, strAccessTimeCode4));

                                        lsvAccessArea.Items.Add(lsv);
                                    }
                                }
                            }
                        }
                        catch { }
                        finally
                        { SocketManager.UDBClient.dbFetchEnd(); }

                    }
                    break;
                case 3:     //출입 그룹
                    {
                        lsvAccessGroup.Items.Clear();

                        List<CodeName> codeList = SystemConfig.AccessInfo.GetCodeNames();
                        foreach (CodeName cn in codeList)
                        {
                            if (!cn.Code.Equals(Global.NONE_DEFINED))
                            {
                                byte[] d_AccessCode = new byte[SIZE.CODE4 + 1];
                                byte[] l_AccessCode = new byte[4];
                                string strAccessCode = "";
                                string strQ = string.Format("where C_Code = '{0}' and L_Type=1 order by C_Code, C_AccessCode", cn.Code);
                                try
                                {
                                    byte retVal2 = SocketManager.UDBClient.dbFetchRead("iAccessGroup", 1, strQ,
                                     "C_AccessCode", UDBClient.DefColType.COL_CHAR, d_AccessCode, d_AccessCode.Length, l_AccessCode);
                                    while (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                                    {
                                        retVal2 = SocketManager.UDBClient.dbFetchGet();
                                        if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                                        {
                                            strAccessCode += Common.GetString(d_AccessCode, 0, (int)BitConverter.ToInt32(l_AccessCode, 0));
                                            strAccessCode += ",";
                                        }
                                    }
                                }
                                finally
                                {
                                    SocketManager.UDBClient.dbFetchEnd();
                                }

                                ListViewItem lsv = new ListViewItem();
                                lsv.Name = cn.Code;
                                lsv.SubItems.Add(cn.Code);
                                lsv.SubItems.Add(cn.Name);
                                lsv.SubItems.Add(strAccessCode);
                                lsvAccessGroup.Items.Add(lsv);
                            }
                        }


                        //    lsvAccessGroup.Items.Clear();
                        //    string Version = "";

                        //    byte[] d_Code = new byte[SIZE.CODE4 + 1];
                        //    byte[] l_Code = new byte[4];
                        //    byte[] d_Name = new byte[SIZE.NAME + 1];
                        //    byte[] l_Name = new byte[4];
                        //    byte[] d_AccessCode = new byte[SIZE.CODE4 + 1];
                        //    byte[] l_AccessCode = new byte[4];

                        //    string strQ;
                        //    string strCode;
                        //    string strName;
                        //    string strAccessCode = "";

                        //    UDBClient udb2 = new UDBClient("AccessGroup Temp");
                        //    byte retVal2 = udb2.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                        //    if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                        //    {
                        //        retVal2 = udb2.dbConnect(UNIS_Name, UNIS_User, UNIS_Pwd);
                        //        if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                        //        {
                        //            try
                        //            {
                        //                retVal = SocketManager.UDBClient.dbFetchRead("cAccessGroup", 2, "order by C_Code",
                        //                    "C_Code", UDBClient.DefColType.COL_CHAR, d_Code, d_Code.Length, l_Code,
                        //                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_Name, d_Name.Length, l_Name);

                        //                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        //                {
                        //                    retVal = SocketManager.UDBClient.dbFetchGet();
                        //                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        //                    {
                        //                        strCode = Common.GetString(d_Code, 0, (int)BitConverter.ToInt32(l_Code, 0));
                        //                        strName = Common.GetString(d_Name, 0, (int)BitConverter.ToInt32(l_Name, 0));
                        //                        strAccessCode = "";

                        //                        if (!strCode.Equals(Global.NONE_DEFINED))
                        //                        {
                        //                            strQ = string.Format("where C_Code = '{0}' and L_Type=1 order by C_Code, C_AccessCode", strCode);
                        //                            retVal2 = udb2.dbFetchRead("iAccessGroup", 1, strQ,
                        //                                "C_AccessCode", UDBClient.DefColType.COL_CHAR, d_AccessCode, d_AccessCode.Length, l_AccessCode);
                        //                            while (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                        //                            {
                        //                                retVal2 = udb2.dbFetchGet();
                        //                                if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                        //                                {
                        //                                    strAccessCode += Common.GetString(d_AccessCode, 0, (int)BitConverter.ToInt32(l_AccessCode, 0));
                        //                                    strAccessCode += ",";
                        //                                }
                        //                            }
                        //                            udb2.dbFetchEnd();

                        //                            ListViewItem lsv = new ListViewItem();
                        //                            lsv.Name = strCode;
                        //                            lsv.SubItems.Add(strCode);
                        //                            lsv.SubItems.Add(strName);
                        //                            lsv.SubItems.Add(strAccessCode);
                        //                            lsvAccessGroup.Items.Add(lsv);
                        //                        }
                        //                    }
                        //                }
                        //            }
                        //            catch { }
                        //            finally
                        //            { SocketManager.UDBClient.dbFetchEnd(); }
                        //        }
                        //        else
                        //        {
                        //            udb2.svrDisconnect();
                        //            return;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        return;
                        //    }

                        //    udb2.dbDisconnect();
                        //    udb2.svrDisconnect();
                        //}
                        break;
                    }
            }
        }

        private bool DBDeleteCode(string sTable, string sCode)
        {
            string query = string.Format("where C_Code = '{0}", sCode);
            byte retVal = SocketManager.UDBClient.dbRecordDelete(sTable, query);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                return true;
            }
            else
            {
                return false;
            }
        }







        //int upDlg_onUpdate(string code, string name)
        //{
        //for (int i = 0; i < lsvAccessArea.Items.Count; i++)
        //{
        //    if (lsvAccessArea.Items[i].SubItems[1].Text.Equals(strAreaCode))
        //    {
        //        str = lsvAccessArea.Items[i].SubItems[2].Text;
        //        return i;
        //    }
        //}
        //return -1;
        //}

        void upDlg_onUpdate_GetDataFromDB(int nTab)
        {
            GetDataFromDB(nTab);
        }

        void upDlg_onUpdate_AccessGroupInitialize()
        {
            GetDataFromDB(3);
        }

        private int FindItemWithColumnID(int nCol, string strText)
        {
            for (int i = 0; i < lsvSchedule.Items.Count; i++)
            {
                if (lsvSchedule.Items[i].SubItems[nCol].Text.Equals(strText))
                {
                    return i;
                }
            }

            return -1;
        }

        private bool DBDeleteCode(int nTabIndex, string strCode)
        {
            string strInfoTable = "";
            string strCodeTable = "";

            LOG detailLog = LOG.DETAIL_INFOMATION;
            switch (nTabIndex)
            {
                case 0:
                    strInfoTable = "iTimeZone";
                    strCodeTable = "cTimeZone";
                    detailLog = LOG.DETAIL_TIMEZONE;
                    break;
                case 1:
                    //strInfoTable = "iAccessTime";
                    strCodeTable = "cAccessTime";
                    detailLog = LOG.DETAIL_ACCESSTIME;
                    break;
                case 2:
                    strInfoTable = "iAccessArea";
                    strCodeTable = "cAccessArea";
                    detailLog = LOG.DETAIL_ACCESSAREA;
                    break;
                case 3:
                    strInfoTable = "iAccessGroup";
                    strCodeTable = "cAccessGroup";
                    detailLog = LOG.DETAIL_ACCESSGROUP;
                    break;
            }

            byte retVal;
            string strQ = "";
            if (nTabIndex == 0 || nTabIndex == 2 || nTabIndex == 3) // 1하지 않는 이유:iAccessTime 은 DB 존재하지 않음
            {
                strQ = string.Format("where C_Code = '{0}'", strCode);
                retVal = SocketManager.UDBClient.dbRecordDelete(strInfoTable, strQ);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    return false;
                }
            }

            if (nTabIndex == 0 || nTabIndex == 1 || nTabIndex == 2 || nTabIndex == 3)
            {
                retVal = SocketManager.UDBClient.dbRecordDelete(strCodeTable, strQ);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    return false;
                }
                else
                {
                    if (nTabIndex == 3) SystemConfig.AccessInfo.Remove(strCode); // 출입그룹 삭제일 경우
                }

                //#Elevator
                if(nTabIndex == 3)
                {
                    retVal = SocketManager.UDBClient.dbRecordDelete("cAccessLiftOption", strQ);
                }
                //~#Elevator
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, detailLog, LOG.PROC_DELETE, strCode);
            
            return true;
        }

        private void ucAccess_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Height - pnlTop.Height);
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));


            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnWizard.Location.X + btnWizard.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnWizard.Location.X + btnWizard.Size.Width + 11, 22, 1, 12));

        }





    }
}

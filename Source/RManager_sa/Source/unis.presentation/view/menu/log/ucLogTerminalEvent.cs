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
using unis.socket.client;
using unis.socket;

namespace unis.presentation.view.menu
{
    public partial class ucLogTerminalEvent : UserControl, IBasicStyle
    {
        public ucLogTerminalEvent()
        {
            InitializeComponent();

            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                btnDelete.Enabled = false;
            }

            DateTime sDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            dtpStartDate.Value = sDate;
            DateTime eDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            dtpEndDate.Value = eDate;

            lsvData.onUpdateMsg += onUpdateMsg;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_MAP_EVENT_LOG));

            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //GetDlgItem(IDC_BT_CLOSE)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE));
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            //GetDlgItem(IDC_BT_PAPER)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_PAPER));
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_COLUMN));

            mnuPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            mnuPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            mnuPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // Check Column
            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            col_tid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_tname.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALNAME);
            col_partition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            col_account.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXCONTROL_ACCOUNT);
            col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_event.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EVENT);
            col_qualifier.Text = MultiLanguage.GetText(MultiLanUnique.TDS_QUALIFIER);
            col_targetid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);

            cbbTarget.Items.Clear();
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS1));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS2));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS3));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS4));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS5));
            cbbTarget.SelectedIndex = 0;
            //m_status = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_SEARCH_CONDITION);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.TerminalMgr) // 단말기 관리자 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                return;
            }

            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                return;
            }

            string strQuery = "";
            string str = "";

            if (dtpStartDate.Checked)
            {
                if (strQuery == "") strQuery += " where";
                str = string.Format(" C_EventTime > '{0}00' ", dtpStartDate.Value.ToString("yyyyMMddHHmm"));
                strQuery += str;
            }
            if (dtpEndDate.Checked)
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";

                str = string.Format(" C_EventTime <= '{0}59' ", dtpEndDate.Value.ToString("yyyyMMddHHmm"));
                strQuery += str;
            }

            int codeClass = 0, codeDetail = 0;
            MapFunc mFunc = new MapFunc();
            mFunc.GetMapEventCode(cbbTarget.Text, cbbDetail.Text, ref codeClass, ref codeDetail);
            if (codeClass != 0) // 조건 부여
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";

                str = string.Format(" L_Class = {0}", codeClass);
                strQuery += str;
            }
            if (codeDetail != 0) // 상세 코드
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";

                str = string.Format(" L_Detail = {0}", codeDetail);
                strQuery += str;
            }

            int nCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("tTerminalStateLog", strQuery, ref nCount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (nCount < 1)
                {
                    lsvData.Items.Clear();
                    toolTip.SetToolTip(lsvData, string.Format("Count: 0"));
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                    return;
                }
                else if (nCount > SystemConfig.RemoteConfig.General.SearchLstMaxCnt)
                {
                    MessageBoxEx.Show(string.Format("{0} Count: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT), nCount));
                    return;
                }
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvData.Items.Clear();


            strQuery += " order by C_EventTime desc";

            int index = 0;
            byte[] d_etime = new byte[15];
            byte[] d_EventInfo = new byte[SIZE.ACU_ALARM_DATA + 1];

            byte[] d_tid = new byte[4];
            byte[] d_uid = new byte[4];
            byte[] d_class = new byte[4];
            byte[] d_detail = new byte[4];
            byte[] d_SensorNo = new byte[4];
            byte[] d_Account = new byte[4];
            byte[] d_TargetID = new byte[4];
            byte[] d_Partition = new byte[4];
            byte[] d_Qualifier = new byte[4];
            byte[] l_etime = new byte[4];
            byte[] l_eventinfo = new byte[4];
            byte[] l_tid = new byte[4];
            byte[] l_uid = new byte[4];
            byte[] l_class = new byte[4];
            byte[] l_detail = new byte[4];
            byte[] l_SensorNo = new byte[4];
            byte[] l_long = new byte[4];

            string strClass = "", strEvent = "";

            // 모든 기록 받기
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("tTerminalStateLog", 11, strQuery,
                "C_EventTime", UDBClient.DefColType.COL_CHAR, d_etime, d_etime.Length, l_etime,
                "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                "L_Class", UDBClient.DefColType.COL_LONG, d_class, d_class.Length, l_class,
                "L_Detail", UDBClient.DefColType.COL_LONG, d_detail, d_detail.Length, l_detail,
                "L_SensorNo", UDBClient.DefColType.COL_LONG, d_SensorNo, d_SensorNo.Length, l_SensorNo,
                "L_Account", UDBClient.DefColType.COL_LONG, d_Account, d_Account.Length, l_long,
                "L_TargetID", UDBClient.DefColType.COL_LONG, d_TargetID, d_TargetID.Length, l_long,
                "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_long,
                "L_Qualifier", UDBClient.DefColType.COL_LONG, d_Qualifier, d_Qualifier.Length, l_long,
                "C_EventInfo", UDBClient.DefColType.COL_VCHAR, d_EventInfo, d_EventInfo.Length, l_eventinfo);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK && index < SystemConfig.RemoteConfig.General.SearchLstMaxCnt)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strTime = Common.GetString(d_etime, 0, BitConverter.ToInt32(l_etime, 0));
                        string strEventInfo = Common.GetString(d_EventInfo, 0, BitConverter.ToInt32(l_eventinfo, 0));
                        int nTid = BitConverter.ToInt32(d_tid, 0);
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        int nClass = BitConverter.ToInt32(d_class, 0);
                        int nDetail = BitConverter.ToInt32(d_detail, 0);
                        int nSensorNo = BitConverter.ToInt32(d_SensorNo, 0);
                        int nAccount = BitConverter.ToInt32(d_Account, 0);
                        int nTargetID = BitConverter.ToInt32(d_TargetID, 0);
                        int nPartition = BitConverter.ToInt32(d_Partition, 0);
                        int nQualifier = BitConverter.ToInt32(d_Qualifier, 0);

                        try
                        {
                            AddListControl(mFunc, d_EventInfo, l_eventinfo, ref strClass, ref strEvent, strTime, nTid, nUid, nClass, nDetail, nAccount, nTargetID, nPartition, nQualifier);
                        }
                        catch (Exception) { }
                        index++;
                        WaitDialog.Message(  Global.strProcessing, index, nCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    MessageBoxEx.Show("[FR:tTerminalStateLog] Fail to get event log.!!!");
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();

                //MessageBoxEx.Show(string.Format("{0},{1},MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), m_lcList.GetItemCount()));

                WaitDialog.Close();

                toolTip.SetToolTip(lsvData, string.Format("Count: {0}", lsvData.Items.Count));
            }
        }

        private void AddListControl(MapFunc mFunc, byte[] d_EventInfo, byte[] l_eventinfo, ref string strClass, ref string strEvent, string strTime, int nTid, int nUid, int nClass, int nDetail, int nAccount, int nTargetID, int nPartition, int nQualifier)
        {
            // 권한 있는 단말기에 한해서만 표시
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);
            if (t != null)
            {
                ListViewItem lvi = new ListViewItem();
                // 인증 시각
                string str = strTime.Remove(8, 6).Insert(6, "/").Insert(4, "/");
                lvi.SubItems.Add(str);
                str = strTime.Remove(0, 8).Insert(2, ":").Insert(5, ":");
                lvi.SubItems.Add(str);

                lvi.SubItems.Add(nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lvi.SubItems.Add(t.Name);

                // 파티션
                if (nPartition <= 0)
                    str = "";
                else
                    str = string.Format("{0}", nPartition);
                lvi.SubItems.Add(str);

                // 계정                        
                if (nAccount <= 0)
                    str = "";
                else
                    str = string.Format("{0:d4}", nAccount);
                lvi.SubItems.Add(str);

                mFunc.GetMapEventString(nClass, nDetail, ref strClass, ref strEvent, d_EventInfo, BitConverter.ToInt32(l_eventinfo, 0));
                // 구분
                lvi.SubItems.Add(strClass);
                // 이벤트
                lvi.SubItems.Add(strEvent);

                // 규정 상세
                if (nQualifier == 1)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_ALARM);
                else if (nQualifier == 3)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESTORE);
                else str = "";
                lvi.SubItems.Add(str);


                if (nTargetID < 0) str = "";
                else
                    str = string.Format("{0}", nTargetID);

                // Target ID
                lvi.SubItems.Add(str);
                // Remark                              
                if (nClass == 3 || (nClass == 4 && nDetail == 48)) // 사용자 조작
                {
                    lvi.SubItems.Add(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                }
                else
                    lvi.SubItems.Add(Common.GetString(d_EventInfo, 0, BitConverter.ToInt32(l_eventinfo, 0)));

                lvi.Tag = Common.MAKELONG((ushort)nDetail, (ushort)nClass);
                lsvData.Items.Add(lvi);


            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string str;

            // 권한 체크
            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            bool isChecked = false; int nCheckCount = 0;
            for (int i = 0; i < lsvData.Items.Count; i++)
            {
                if (lsvData.Items[i].Checked)
                {
                    isChecked = true;
                    nCheckCount++;
                }
            }

            if (isChecked)
            {
                str = string.Format("[{0} {1}] {2}", nCheckCount, MultiLanguage.GetText(MultiLanUnique.TDS_TOTAL_COUNT), MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_LOG));
                if (MessageBoxEx.Show(str, "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }

            WaitDialog.Show(true);
            //lsvData.SaveTextFile(string.Format("{0}\\log\\UNIS_RManager_TerminalEvent_del_{1}.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")), 1);

            WaitDialog.Message(Global.strProcessing);


            string strQ;

            int nCount = lsvData.CheckedItems.Count;

            if (lsvData.Items.Count == lsvData.CheckedItems.Count)
            {
                if (SocketManager.UDBClient.dbRecordDelete("tTerminalStateLog", "") == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvData.Items.Clear();
                }
                else
                {
                    MessageBoxEx.Show("[D:tTerminalStateLog] Fail to delete event log.!!!");
                }

            }
            else
            {
                string d_etime = "";
                int d_tid, d_value = 0, d_class, d_detail;

                int idx = 0;
                for (int i = lsvData.Items.Count - 1; i >= 0; i--)
                {
                    if (lsvData.Items[i].Checked)
                    {
                        str = lsvData.Items[i].SubItems[1].Text;
                        d_etime = string.Format("{0}{1}", lsvData.Items[i].SubItems[1].Text.Replace("/", "").Replace(" ", ""), lsvData.Items[i].SubItems[2].Text.Replace(":", "").Replace(" ", ""));
                        d_tid = Convert.ToInt32(lsvData.Items[i].SubItems[3].Text);

                        d_value = (int)lsvData.Items[i].Tag;
                        d_class = Common.HIWORD(d_value);
                        d_detail = Common.LOWORD(d_value);

                        strQ = string.Format("where C_EventTime = '{0}' and L_TID = {1} and L_Class = {2} and L_Detail = {3}", d_etime, d_tid, d_class, d_detail);
                        if (SocketManager.UDBClient.dbRecordDelete("tTerminalStateLog", strQ) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBoxEx.Show("[D:tTerminalStateLog] Fail to delete event log.!!!");
                        }
                        lsvData.Items.RemoveAt(i);
                        idx++;

                        WaitDialog.Message(  Global.strProcessing, idx, nCount);
                    }
                }
            }


            WaitDialog.Close();

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_TEMP_RECORD, LOG.PROC_DELETE, dtpStartDate.Value.ToString("yyyyMMdd") + dtpEndDate.Value.ToString("yyyyMMdd"));

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));//MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));

            return;
        }

        void onUpdateMsg(int tCount, int cCount, string msg)
        {
            //string str = string.Format("{0} ({1}/{2})", msg, cCount, tCount);
            WaitDialog.Message(msg, cCount, tCount);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.InitialDirectory = @"C:\";
            //sfd.Filter = "Excel File(*.xls)|*.xls|Text File(*.txt)|*.txt|All File(*.*)|*.*";
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("TerminalEventLog_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            sfd.FilterIndex = 1;
            sfd.RestoreDirectory = true;
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                WaitDialog.Show(true);
                WaitDialog.Message(Global.strProcessing);

                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                    return;
                }
                //if (sfd.FileName.EndsWith("txt") || sfd.FileName.EndsWith("csv"))
                {
                    if (lsvData.SaveTextFile(sfd.FileName, 1))
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                WaitDialog.Close();

                /*
                else if (sfd.FileName.EndsWith("xls"))
                {
                    if (lsvData.SaveExcelFile(sfd.FileName))
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            ctmPrint.Show(btnPrint, new Point());
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvData.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvData.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvData.Print(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL));
        }

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL))
            {
                cbbDetail.Items.Clear();
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cbbDetail.SelectedIndex = 0;
                cbbDetail.Enabled = false;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS1))
            {
                cbbDetail.Items.Clear();
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL11));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL12));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL13));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL14));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL15));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL16));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL17));
                cbbDetail.SelectedIndex = 0;
                cbbDetail.Enabled = true;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS2))
            {
                cbbDetail.Items.Clear();
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL23));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL24));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL27));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL29));
                cbbDetail.SelectedIndex = 0;
                cbbDetail.Enabled = true;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS3))
            {
                cbbDetail.Items.Clear();
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL31));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL32));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL33));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT));
                cbbDetail.SelectedIndex = 0;
                cbbDetail.Enabled = true;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS4))
            {
                cbbDetail.Items.Clear();
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL41));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL42));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL43));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL44));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL45));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL46));
                cbbDetail.SelectedIndex = 0;
                cbbDetail.Enabled = true;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS5))
            {
                cbbDetail.Items.Clear();
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL51));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL52));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL53));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL54));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL55));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL56));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL57));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL58));
                cbbDetail.SelectedIndex = 0;
                cbbDetail.Enabled = true;
            }
        }




    }
}

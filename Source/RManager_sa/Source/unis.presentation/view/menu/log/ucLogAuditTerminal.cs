using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class ucLogAuditTerminal : UserControl, IBasicStyle
    {
        public ucLogAuditTerminal()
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
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnUploadLogToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDM_RECEIVE_FROM_TERMIAL);

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_tID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_adminID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINID);
            col_adminName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINNAME);
            col_content.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTENT);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        { }

        public void Destroy()
        { }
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

            try
            {
                string strSql = "";
                strSql = MakeConditionQuery();

                int nCount = 0;
                byte retVal = SocketManager.UDBClient.dbGetRecordCount("tAuditTerminal", strSql, ref nCount);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (nCount < 1)
                    {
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

                lsvData.Items.Clear();  // 기존 정보 삭제

                WaitDialog.Show(true);
                //WaitDialog.Message( MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

                string str;

                byte[] d_Eventtime = new byte[15]; byte[] l_Eventtime = new byte[4];
                byte[] d_Type = new byte[4];
                byte[] d_TerminalID = new byte[4];
                byte[] d_AdminID = new byte[4];
                byte[] d_AdminName = new byte[SIZE.NAME + 1]; byte[] l_AdminName = new byte[4];
                byte[] d_UserID = new byte[4];
                byte[] d_UserName = new byte[SIZE.NAME + 1]; byte[] l_UserName = new byte[4];
                byte[] dwLen = new byte[4];

                byte[] tFormat = new byte[30];
                int nIdx = 0;

                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tAuditTerminal", 7, strSql,
                    "C_EventTime", UDBClient.DefColType.COL_CHAR, d_Eventtime, d_Eventtime.Length, l_Eventtime,
                    "L_TID", UDBClient.DefColType.COL_LONG, d_TerminalID, d_TerminalID.Length, dwLen,
                    "L_AdminID", UDBClient.DefColType.COL_LONG, d_AdminID, d_AdminID.Length, dwLen,
                    "C_AdminName", UDBClient.DefColType.COL_VCHAR, d_AdminName, d_AdminName.Length, l_AdminName,
                    "L_Type", UDBClient.DefColType.COL_LONG, d_Type, d_Type.Length, dwLen,
                    "L_UserID", UDBClient.DefColType.COL_LONG, d_UserID, d_UserID.Length, dwLen,
                    "C_UserName", UDBClient.DefColType.COL_VCHAR, d_UserName, d_UserName.Length, l_UserName);

                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strEventTime = Common.GetString(d_Eventtime, 0, BitConverter.ToInt32(l_Eventtime, 0));
                            int nTID = BitConverter.ToInt32(d_TerminalID, 0);
                            int nAdminID = BitConverter.ToInt32(d_AdminID, 0);
                            string strAdminName = Common.GetString(d_AdminName, 0, BitConverter.ToInt32(l_AdminName, 0));
                            int nType = BitConverter.ToInt32(d_Type, 0);
                            int nUserID = BitConverter.ToInt32(d_UserID, 0);
                            string strUserName = Common.GetString(d_UserName, 0, BitConverter.ToInt32(l_UserName, 0));

                            // 리스트 추가
                            // Event Time
                            str = strEventTime.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "/").Insert(4, "/");
                            ListViewItem lvi = new ListViewItem(str);
                            //Terminal ID
                            lvi.SubItems.Add(nTID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                            // Admin ID
                            if (nAdminID > 0)
                                str = nAdminID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher);
                            else
                                str = Global.NONE_DEFINED;
                            lvi.SubItems.Add(str);
                            // Admin Name
                            lvi.SubItems.Add(strAdminName);
                            // Log Type
                            switch (nType)
                            {
                                case 1:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_USERADD));
                                    break;
                                case 2:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_USERDELETE));
                                    break;
                                case 3:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_FPADD));
                                    break;
                                case 4:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_FPDELETE));
                                    break;
                                case 5:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_BASICCONFIG));
                                    break;
                                case 6:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_ACCESSINFO));
                                    break;
                                case 7:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_ALLINIT));
                                    break;
                                case 8:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_CONFIGINIT));
                                    break;
                                case 9:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_ACCESSLOGINIT));
                                    break;
                                case 10:
                                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_USERINIT));
                                    break;

                            }
                            // User ID
                            if (nUserID >= 0)
                                str = nUserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher);
                            else
                                str = Global.NONE_DEFINED;
                            lvi.SubItems.Add(str);
                            // Admin Name
                            lvi.SubItems.Add(strUserName);
                            lsvData.Items.Add(lvi);

                            nIdx++;
                            WaitDialog.Message(  Global.strProcessing, nIdx, nCount);
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBoxEx.Show("[FR:tAuditTerminal] Fail to get Log");

                    }
                }
                finally
                {
                    retVal = SocketManager.UDBClient.dbFetchEnd();

                    WaitDialog.Close();
                    toolTip.SetToolTip(lsvData, string.Format("Count: {0}", lsvData.Items.Count));
                }
            }
            catch
            {
            }
        }
        void onUpdateMsg(int tCount, int cCount, string msg)
        {
            //string str = string.Format("{0} ({1}/{2})", msg, cCount, tCount);
            WaitDialog.Message(msg, cCount, tCount);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            if (lsvData.Items.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOTEXIST_DELETELIST));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            WaitDialog.Show(true);
            //lsvData.SaveTextFile(string.Format("{0}\\log\\UNIS_RManager_TerminalAuditLog_del_{1}.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")), 0);

            string strSql = "";
            strSql = MakeConditionQuery();

            byte retVal = SocketManager.UDBClient.dbRecordDelete("tAuditTerminal", strSql);
            WaitDialog.Close();
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.Clear();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_TERMINAL_AUDIT_LOG, LOG.PROC_DELETE, dtpStartDate.Value.ToString("yyyyMMdd") + dtpEndDate.Value.ToString("yyyyMMdd"));
            }
            else
            {
                MessageBoxEx.Show("[D:tAuditTerminal] Fail to delete AuditServer");
            }
        }

        private string MakeConditionQuery()
        {
            string strSql = "";
            string strFilter = "";

            if (dtpStartDate.Checked)
            {
                strFilter = string.Format(" C_EventTime >= '{0}00'", dtpStartDate.Value.ToString("yyyyMMddHHmm"));
                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                strSql += strFilter;
            }

            if (dtpEndDate.Checked)
            {
                strFilter = string.Format(" C_EventTime <= '{0}59'", dtpEndDate.Value.ToString("yyyyMMddHHmm"));
                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                else
                    strSql += " and ";
                strSql += strFilter;
            }

            return strSql;
        }

        private void btnUploadLogToTerminal_Click(object sender, EventArgs e)
        {
            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_LogType = 0;
            dlg.m_SendType = unis.socket.SocketManager.CMD.NOTIFY_AUDITLOG;
            dlg.m_ProcessCount = 0;
            dlg.ShowDialog();
        }
    }
}

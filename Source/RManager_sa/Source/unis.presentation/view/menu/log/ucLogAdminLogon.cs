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
    public partial class ucLogAdminLogon : UserControl, IBasicStyle
    {

        public ucLogAdminLogon()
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
            // MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE));

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOGONTYPE);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            col_ip.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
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
            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }

            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                return;
            }

            string strSql = "";
            strSql = MakeConditionQuery();

            int nCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("tClientLog", strSql, ref nCount);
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

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvData.Items.Clear();  // 기존 정보 삭제

            string str, strName;
            byte[] d_eventtime = new byte[15]; byte[] l_eventtime = new byte[4];
            byte[] d_logonid = new byte[4]; byte[] l_logonid = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
            byte[] d_ipAddre = new byte[15]; byte[] l_ipAddre = new byte[4];

            int nIdx = 0;
            try
            {
                strSql += " order by C_EventTime Desc";

                retVal = SocketManager.UDBClient.dbFetchRead("tClientLog", 5, strSql,
                "C_EventTime", UDBClient.DefColType.COL_CHAR, d_eventtime, d_eventtime.Length, l_eventtime,
                "L_LogonID", UDBClient.DefColType.COL_LONG, d_logonid, d_logonid.Length, l_logonid,
                "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                "L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                "C_IPAddr", UDBClient.DefColType.COL_CHAR, d_ipAddre, d_ipAddre.Length, l_ipAddre);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {

                        string strEventTime = Common.GetString(d_eventtime, 0, BitConverter.ToInt32(l_eventtime, 0));
                        int nLogonID = BitConverter.ToInt32(d_logonid, 0);
                        int nType = BitConverter.ToInt32(d_type, 0);
                        int nResult = BitConverter.ToInt32(d_result, 0);
                        string strIpAddre = Common.GetString(d_ipAddre, 0, BitConverter.ToInt32(l_ipAddre, 0));

                        // 리스트 추가

                        str = strEventTime.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "/").Insert(4, "/");
                        ListViewItem lvi = new ListViewItem(str);

                        // Logon ID, 이름 얻기
                        if (nLogonID < 0)
                            strName = "Global Master";
                        else if (nLogonID == 0)
                            strName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN); // 마스타 로그온
                        else
                        {
                            User usr = SystemConfig.UserInfo.GetUser(nLogonID);
                            if (usr == null)
                                strName = "";
                            else
                                strName = SystemConfig.UserInfo.GetUser(nLogonID).Name;
                        }
                        str = string.Format("{0} : {1}", nLogonID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName);
                        lvi.SubItems.Add(str);

                        if (nType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT);		// Connect
                        else if (nType == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_DISCONNECT);	// Disconnect
                        else if (nType == 3) str = MultiLanguage.GetText(MultiLanUnique.TDS_ICON);	// ICON
                        else if (nType == 4) str = MultiLanguage.GetText(MultiLanUnique.TDS_ACTIVE);	// Active
                        else str = Global.NONE_DEFINED;
                        lvi.SubItems.Add(str);

                        if (nResult == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                        else if (nResult == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        else str = Global.NONE_DEFINED;
                        lvi.SubItems.Add(str);
                        lvi.SubItems.Add(strIpAddre);
                        lsvData.Items.Add(lvi);
                        nIdx++;
                        WaitDialog.Message(  Global.strProcessing, nIdx, nCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    MessageBoxEx.Show("[FR:tClientLog] Fail to get Log");
                }
            }
            finally
            { retVal = SocketManager.UDBClient.dbFetchEnd(); }

            WaitDialog.Close();
            toolTip.SetToolTip(lsvData, string.Format("Count: {0}/{1}", lsvData.Items.Count, nCount));            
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

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), MultiLanguage.GetText(MultiLanUnique.TDS_OK),
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            WaitDialog.Show(true);
            //lsvData.SaveTextFile(string.Format("{0}\\log\\UNIS_RManager_AdminLogon_del_{1}.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")), 0);
            WaitDialog.Message(Global.strProcessing);

            string strSql = "";

            strSql = MakeConditionQuery();

            byte retVal = SocketManager.UDBClient.dbRecordDelete("tClientLog", strSql);
            WaitDialog.Close();
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.Clear();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_ADMINLOGON_AUDIT_LOG, LOG.PROC_DELETE, dtpStartDate.Value.ToString("yyyyMMdd") + dtpEndDate.Value.ToString("yyyyMMdd"));
            }
            else
            {
                MessageBoxEx.Show("[D:tClientLog] Fail to delete Log");
            }
            return;
        }


        private string MakeConditionQuery()
        {
            string strTemp, strQuery = "";

            if (dtpStartDate.Checked)
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                strTemp = string.Format(" C_EventTime >='{0}00'", dtpStartDate.Value.ToString("yyyyMMddHHmm"));
                strQuery += strTemp;
            }

            if (dtpEndDate.Checked)
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                strTemp = string.Format(" C_EventTime <='{0}59'", dtpEndDate.Value.ToString("yyyyMMddHHmm"));
                strQuery += strTemp;
            }
            return strQuery;
        }
    }
}

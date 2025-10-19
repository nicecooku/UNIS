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
using unis.socket.client;
using unis.socket;
using System.Threading;

namespace unis.presentation.view.menu
{
    public partial class ucLogTerminalCmd : UserControl, IBasicStyle
    {
        public delegate void TabLockDelegate(bool isLock);
        public event TabLockDelegate onTabLock;

        /// <summary>
        /// 비동기 조회 델리게이트
        /// </summary>
        /// <param name="table">테이블</param>
        /// <param name="query">쿼리</param>
        /// <param name="count">전체 카운드</param>
        public delegate void SearchLogDelegate(int count);

        /// <summary>
        /// 1만건 이상일 경우 새로 연결해서 조회
        /// </summary>
        UDBClient m_udbClient = null;
        bool stopFlag = false;

        private LogManager log = new common.LogManager(LogType.Manager);


        public ucLogTerminalCmd()
        {
            InitializeComponent();

            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                btnDelete.Enabled = false;
            }

            lsvData.onUpdateMsg += onUpdateMsg;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_COLUMN));

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);
            col_clientID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLIENTID);
            col_terminalID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_index.Text = "Index";
            col_userID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            col_command.Text = "Command";
            col_type.Text = "DataType";
            col_dataLen.Text = "DataLen";
            col_retry.Text = "Retry";
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
            stopFlag = true;
        }
        #endregion

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }

            lsvData.Items.Clear();

            int nCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("tCommandDown", "", ref nCount);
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
                    //MessageBoxEx.Show(string.Format("리스트 카운트가 최대 범위를 넘었습니다. Count: {0}", nCount));
                    //return;
                }
            }

            btnSearch.Enabled = false;
            btnDelete.Enabled = false;

            SearchLogDelegate setEmpListDelegate = new SearchLogDelegate(SearchLog);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(nCount, null, null);
        }

        private void SearchLog(int nCount)
        {
            if (onTabLock != null)
                onTabLock(true);

            WaitDialog.Show(true);
            WaitDialog.Message ( Global.strProcessing);

            if (nCount > 10000)
            {
                m_udbClient = new UDBClient("SearchTerminalCmdLog");
                string Version = "";
                byte retVal = m_udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //log.Info(string.Format("User Thread UDB Version : {0}", Version));

                    string dest = "";
                    if (m_udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (m_udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                            m_udbClient.svrDisconnect();
                            return;
                        }
                    }
                    if (m_udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (m_udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[C:UDB] Fail to connect UNIS_Database");
                            m_udbClient.svrDisconnect();
                            return;
                        }

                    }
                }
                else
                {
                    log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return;
                }
            }
            else
            {
                m_udbClient = SocketManager.UDBClient;
            }


            // 실제 데이타 조회
            this.SafeInvoke(s => lsvData.BeginUpdate());

            string str = "order by C_RegTime";

            byte[] d_regtime = new byte[SIZE.DATETIME + 1]; byte[] l_regtime = new byte[4];
            byte[] d_cid = new byte[4]; byte[] l_cid = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_idx = new byte[4]; byte[] l_idx = new byte[4];
            byte[] d_cmd = new byte[4]; byte[] l_cmd = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_len = new byte[4]; byte[] l_len = new byte[4];
            byte[] d_retry = new byte[4]; byte[] l_retry = new byte[4];

            int idx = 0;
            try
            {
                byte retVal = m_udbClient.dbFetchRead("tCommandDown", 9, str,
                                "C_RegTime", UDBClient.DefColType.COL_CHAR, d_regtime, d_regtime.Length, l_regtime,
                                "L_CID", UDBClient.DefColType.COL_LONG, d_cid, d_cid.Length, l_cid,
                                "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                                "L_Index", UDBClient.DefColType.COL_LONG, d_idx, d_idx.Length, l_idx,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                                "L_CMD", UDBClient.DefColType.COL_LONG, d_cmd, d_cmd.Length, l_cmd,
                                "L_DataType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                                "L_DataLen", UDBClient.DefColType.COL_LONG, d_len, d_len.Length, l_len,
                                "L_RetryCount", UDBClient.DefColType.COL_LONG, d_retry, d_retry.Length, l_retry);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (stopFlag == true) break;

                    retVal = m_udbClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strDate = Common.GetString(d_regtime, 0, BitConverter.ToInt32(l_regtime, 0));
                        int nCid = BitConverter.ToInt32(d_cid, 0);
                        int nTid = BitConverter.ToInt32(d_tid, 0);
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        int nIdx = BitConverter.ToInt32(d_idx, 0);
                        int nCmd = BitConverter.ToInt32(d_cmd, 0);
                        int nType = BitConverter.ToInt32(d_type, 0);
                        int nLen = BitConverter.ToInt32(d_len, 0);
                        int nRetry = BitConverter.ToInt32(d_retry, 0);


                        // 리스트 추가
                        // 등록일시 List에 아이템을 Insert한다                   
                        // 인증 시각
                        str = strDate.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "/").Insert(4, "/");
                        ListViewItem lvi = new ListViewItem(str);

                        // CID
                        lvi.SubItems.Add(nCid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                        // TID
                        lvi.SubItems.Add(nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                        // Index
                        lvi.SubItems.Add(nIdx.ToString().PadLeft(4, '0'));
                        // UID
                        lvi.SubItems.Add(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                        // CMD
                        str = string.Format("0x{0:X}", nCmd);
                        lvi.SubItems.Add(str);
                        // Type                    
                        lvi.SubItems.Add(nType.ToString());
                        // Data Len                    
                        lvi.SubItems.Add(nLen.ToString());
                        // Retry Count
                        lvi.SubItems.Add(nRetry.ToString());

                        this.SafeInvoke(s => lsvData.Items.Add(lvi));
                        idx++;

                        WaitDialog.Message(  Global.strProcessing, idx, nCount);

                        //if (idx % 500 == 0)
                        {
                            Application.DoEvents();
                        }
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    MessageBoxEx.Show("[FR:tCommandDown] Fail to get command.!!!");
                }

            }
            finally
            {
                m_udbClient.dbFetchEnd();

                this.SafeInvoke(s =>
               {
                   lsvData.EndUpdate();

                   btnSearch.Enabled = true;
                   btnDelete.Enabled = true;

                   toolTip.SetToolTip(lsvData, string.Format("Count: {0}", idx));
               });

                if (nCount > 10000)
                {
                    m_udbClient.dbDisconnect();
                    m_udbClient.svrDisconnect();
                
                }

                WaitDialog.Close();
                //m_status.Format(MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), m_lclist.GetItemCount());                
               
                if (onTabLock != null)
                    onTabLock(false);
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
            //lsvData.SaveTextFile(string.Format("{0}\\log\\UNIS_RManager_Command_del_{1}.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")), 0);
            WaitDialog.Message(Global.strProcessing);

            string str = "delete from tCommandDown";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(str);
            WaitDialog.Close();
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.Clear();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_TERMINAL_COMMAND, LOG.PROC_DELETE, "");
            }
            else
            {
                MessageBoxEx.Show("[D:tCommandDown] Fail to delete command data.!!!");
            }

        }
    }
}

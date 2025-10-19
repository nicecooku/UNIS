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

namespace unis.presentation.view.menu
{
    public partial class ucLogTempRecord : UserControl, IBasicStyle
    {
        public ucLogTempRecord()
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

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            col_tid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_uid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_uniqueID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_mode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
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

            // UNIS_Temp Database 연결
            UDBClient udbTemp = new UDBClient("Temp Log Record");
            bool bConnectTemp = true;
            byte retVal;

            string Version = "";
            if (udbTemp.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version) == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //retVal = udbTemp.dbGetsource(Global.UNIS_Temp, Global.UNIS_User, Global.UNIS_Pwd, ref Version);
                //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                //{
                if (udbTemp.dbConnect(Global.UNIS_Temp, Global.UNIS_Temp_User, Global.UNIS_Temp_Pwd) == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bConnectTemp = true;
                }
                else
                {
                    MessageBoxEx.Show("[UNIS_Work] Fail to connect Database.!!!");
                    bConnectTemp = false;
                }
                //}
                //else
                //{
                //    MessageBoxEx.Show("[UNIS_Temp] Not registed at ODBC Management.!!!");
                //    bConnectTemp = false;
                //}
            }
            else
            {
                MessageBoxEx.Show("[C:UDB] Fail to connect UDB_Server");
                bConnectTemp = false;
            }

            if (!bConnectTemp)
            {
                udbTemp.dbDisconnect();
                udbTemp.svrDisconnect();
                return;
            }

            lsvData.Items.Clear();

            // 실제 데이타 조회
            int nCount = 0;
            retVal = udbTemp.dbGetRecordCount("tEnter", "", ref nCount);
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

            //m_status = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);
            
            string str = "order by C_Date, C_Time";

            byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            //byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_userName = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            //byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_userUnique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_card = new byte[SIZE.CARDNUM + 1]; byte[] l_card = new byte[4];
            byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
            byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];

            int idx = 0;
            retVal = udbTemp.dbFetchRead("tEnter", 11, str,
                                "C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                                "C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                                "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_userName, d_userName.Length, l_name,
                                "C_Unique", UDBClient.DefColType.COL_VCHAR, d_userUnique, d_userUnique.Length, l_unique,
                                "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                                "L_UserType", UDBClient.DefColType.COL_LONG, d_user, 4, l_user,
                                "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, 4, l_mode,
                                "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, 4, l_type,
                                "L_Result", UDBClient.DefColType.COL_LONG, d_result, 4, l_result);
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbTemp.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                    string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                    int nTid = BitConverter.ToInt32(d_tid, 0);
                    int nUid = BitConverter.ToInt32(d_uid, 0);
                    string strName = Common.GetString(d_userName, 0, BitConverter.ToInt32(l_name, 0));
                    string strUnique = Common.GetString(d_userUnique, 0, BitConverter.ToInt32(l_unique, 0));
                    string strCard = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                    int nUser = BitConverter.ToInt32(d_user, 0);
                    int nMode = BitConverter.ToInt32(d_mode, 0);
                    int nType = BitConverter.ToInt32(d_type, 0);
                    int nResult = BitConverter.ToInt32(d_result, 0);


                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                        strName = Common.GetString(tmpArr);
                        strName = strName.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                        strUnique = Common.GetString(tmpArr);
                        strUnique = strUnique.Replace("\0", "");
                    }


                    // 리스트 추가

                    // 인증 시각
                    string strEventTime = string.Format("{0} {1}",
                        strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));
                    ListViewItem lvi = new ListViewItem(strEventTime);

                    //출입문 ID
                    lvi.SubItems.Add(nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher));
                    //출입자 ID
                    if (nUid < 0)
                        str = Global.NONE_DEFINED;
                    else
                        str = nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher);
                    lvi.SubItems.Add(str);
                    //출입자 NAME
                    lvi.SubItems.Add(strName);
                    //출입자 주민번호
                    lvi.SubItems.Add(strUnique);

                    //출입자 Class(User or Visitor)
                    if (nUser == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                    else if (nUser == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                    else str = Global.NONE_DEFINED;
                    lvi.SubItems.Add(str);

                    // 메뉴구분                    
                    lvi.SubItems.Add(nMode.ToString());

                    //출입 Type
                    if (nType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                    else if (nType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                    else if (nType == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
                    else if (nType == 3) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
                    else if (nType == 4) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE4);
                    else if (nType == 16) str = "RFID";  // RFID for People Count
                    else str = Global.NONE_DEFINED;
                    lvi.SubItems.Add(str);
                    //출입 Result
                    switch (nResult)
                    {
                        case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                        case 0x01: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER)); break;
                        case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); break;
                        case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); break;
                        case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); break;
                        case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); break;
                        case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); break;
                        case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); break;
                        case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); break;
                        case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); break;
                        case 0x21: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DURESS)); break;
                        default:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                            break;
                    }

                    lsvData.Items.Add(lvi);
                    idx++;
                    WaitDialog.Message( Global.strProcessing, idx, nCount);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[UNIS_TEMP FR:tEnter] Fail to get unis_temp record");
            }
            retVal = udbTemp.dbFetchEnd();

            udbTemp.dbDisconnect();
            udbTemp.svrDisconnect();
            WaitDialog.Close();
            //m_status.Format(MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), m_lclist.GetItemCount());
            toolTip.SetToolTip(lsvData, string.Format("Count: {0}", idx));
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
            //lsvData.SaveTextFile(string.Format("{0}\\log\\UNIS_RManager_TempRecord_del_{1}.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")), 0);

            // UNIS_Temp Database 연결
            UDBClient udbTemp = new UDBClient("Temp log record");
            bool bConnectTemp = true;
            byte retVal;

            string Version = "";
            if (udbTemp.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version) == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //retVal = udbTemp.dbGetsource(Global.UNIS_Temp, Global.UNIS_User, Global.UNIS_Pwd, ref Version);
                //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                //{
                if (udbTemp.dbConnect(Global.UNIS_Temp, Global.UNIS_Temp_User, Global.UNIS_Temp_Pwd) == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bConnectTemp = true;
                }
                else
                {
                    MessageBoxEx.Show("[UNIS_Work] Fail to connect Database.!!!");
                    bConnectTemp = false;
                }
                //}
                //else
                //{
                //    MessageBoxEx.Show("[UNIS_Temp] Not registed at ODBC Management.!!!");
                //    bConnectTemp = false;
                //}
            }
            else
            {
                MessageBoxEx.Show("[C:UDB] Fail to connect UDB_Server");
                bConnectTemp = false;
            }

            if (!bConnectTemp)
            {
                udbTemp.dbDisconnect();
                udbTemp.svrDisconnect();
                return;
            }

            string str = "delete from tEnter";
            retVal = udbTemp.dbExecuteQuery(str);
            WaitDialog.Close();
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_TEMP_RECORD, LOG.PROC_DELETE, "");


                lsvData.Items.Clear();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));

            }
            else
            {
                MessageBoxEx.Show("[UNIS_TEMP D:tEnter] Fail to delete unis_temp record");
                //m_status = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS);
            }

            udbTemp.dbDisconnect();
            udbTemp.svrDisconnect();

        }
    }
}

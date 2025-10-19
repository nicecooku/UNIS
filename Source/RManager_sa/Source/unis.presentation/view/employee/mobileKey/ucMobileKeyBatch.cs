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
using unis.socket.client;
using System.Runtime.InteropServices;
using unis.common.converter;

namespace unis.presentation.view.employee.mobileKey
{
    public partial class ucMobileKeyBatch : UserControl, IBasicStyle
    {
        enum IDX_MKEY
        {
            BATCH_MARK = 0,
            BATCH_ID,
            BATCH_NAME,
            BATCH_UNIQUE,
            BATCH_COUNTRYCODE,
            BATCH_PHONE,
            BATCH_PERIOD,
            BATCH_STATUS,
            BATCH_KEYNO
        }

        public ucMobileKeyBatch()
        {
            InitializeComponent();

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;
        }

        public void InitControlText()
        {
            rdbLimit1Month.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_LIMIT_1MONTH);
            rdbNewImKey.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_NOT_ISSUED);
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            lblCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblLimitDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_UPDATE_1YEAR);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDS_APPLY);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COUNTRY_CODE);
            col_phone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            col_period.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        {

        }

        public void Destroy()
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {            
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_NOWISSUE)
            {
                string strResult = Common.GetMkeyErrorCode(e.PacketHeader.Param2);
                this.SafeInvoke(s => lsvUser.CheckedItems[e.PacketHeader.Param1].SubItems[(int)IDX_MKEY.BATCH_STATUS].Text = strResult);

                this.SafeInvoke(s =>
                {
                    if (lsvUser.CheckedItems.Count <= e.PacketHeader.Param1 + 1)
                    {
                        SyncUserTerminal();
                    }
                });
            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_MANUAL_RENEWAL)
            {
                string strResult = Common.GetMkeyErrorCode(e.PacketHeader.Param2);
                this.SafeInvoke(s => lsvUser.CheckedItems[e.PacketHeader.Param1].SubItems[(int)IDX_MKEY.BATCH_STATUS].Text = strResult);

                this.SafeInvoke(s =>
                {
                    if (lsvUser.CheckedItems.Count <= e.PacketHeader.Param1 + 1)
                    {
                        SyncUserTerminal();
                    }
                });
            }





        }

        private void SyncUserTerminal()
        {
            DBFunction dbFunc = new DBFunction();
            for (int i = 0; i < lsvUser.CheckedItems.Count; i++)
            {
                if (lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_STATUS].Text == MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
                {
                    string strUid = lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_ID].Text;
                    int nUid = Convert.ToInt32(strUid);
                    User usr = SystemConfig.UserInfo.GetUser(nUid);

                    dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, nUid, usr.AccessGroup, Global.NONE_DEFINED);

                    string d_period = string.Format("{0}{1}", dtpStart.Value.ToString("yyyyMMddHHmm"), dtpStart.Value.AddYears(1).ToString("yyyyMMddHHmm"));
                    string strQuery = string.Format("where L_UID = {0}", nUid);
                    byte retVal = SocketManager.UDBClient.dbRecordUpdate("iUserMobileKey", 1, strQuery,
                       "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_period, d_period.Length
                     );
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lsvUser.Items.Clear();


            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_countrycode = new byte[SIZE.COUNTRYCODE + 1]; byte[] l_countrycode = new byte[4];
            byte[] d_mobilephone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_mobilephone = new byte[4];
            byte[] d_imkeyperiod = new byte[12 * 2 + 1]; byte[] l_imkeyperiod = new byte[4];
            byte[] d_keyno = new byte[SIZE.LEN_KEYNO + 1]; byte[] l_keyno = new byte[4];

            byte[] auth_ex = new byte[2];
            USER_PROPERTY up;
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();

            //long nRow = 0;
            //char tFormat[30];
            //char sTemp[1024];
            string strQ, strFilter;
            strQ = string.Format("On (a.L_ID = b.L_UID) where a.L_Type = 0 and LEN(b.C_MobilePhone) > 0");

            //검색조건: //1달 이내
            if (rdbLimit1Month.Checked)
            {
                DateTime nowTime = DateTime.Now;
                nowTime.AddMonths(-1);		//한달 앞의 날짜로 설정

                string strNowTime = nowTime.ToString("yyyyMMddHHmm");

                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                {
                    strFilter = string.Format(" and Mid(b.C_ImkeyPeriod, 13, 12) < '{0}'", strNowTime);
                    strQ += strFilter;
                }
                else if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_MSSQL)
                {
                    strFilter = string.Format(" and substring(b.C_ImkeyPeriod, 13, 12) < '{0}'", strNowTime);
                    strQ += strFilter;
                }
                else if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ORACLE || SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_MYSQL)  
                {
                    strFilter = string.Format(" and substr(b.C_ImkeyPeriod, 13, 12) < '{0}'", strNowTime);
                    strQ += strFilter;
                }
            }
            else		//신규발급 사용자
            {
                strFilter = " AND ( LEN(b.C_KeyNo) <= 0 or b.C_KeyNo is NULL )";
                strQ += strFilter;
            }

            byte retVal = SocketManager.UDBClient.dbFetchRead("tUser a Left outer join iUserMobileKey b", 8, strQ,
                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
                "b.C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, d_countrycode.Length, l_countrycode,
                "b.C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, d_mobilephone.Length, l_mobilephone,
                "b.C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_imkeyperiod, d_imkeyperiod.Length, l_imkeyperiod,
                "b.C_KeyNo", UDBClient.DefColType.COL_VCHAR, d_keyno, d_keyno.Length, l_keyno);

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //memset(&auth_ex, 0x00, sizeof(auth_ex));	
                //memset(&d_name, 0x00, sizeof(d_name));
                //memset(&d_unique, 0x00, sizeof(d_unique));
                //memset(&d_countrycode, 0x00, sizeof(d_countrycode));
                //memset(&d_mobilephone, 0x00, sizeof(d_mobilephone));
                //memset(&d_imkeyperiod, 0x00, sizeof(d_imkeyperiod));

                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int nID = BitConverter.ToInt32(d_id, 0);
                    string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    int nAuthValue = BitConverter.ToInt32(d_authvalue, 0);
                    string strCountryCode = Common.GetString(d_countrycode, 0, BitConverter.ToInt32(l_countrycode, 0));
                    string strMobilePhone = Common.GetString(d_mobilephone, 0, BitConverter.ToInt32(l_mobilephone, 0));
                    string strImKeyPeriod = Common.GetString(d_imkeyperiod, 0, BitConverter.ToInt32(l_imkeyperiod, 0));
                    string strKeyNo = Common.GetString(d_keyno, 0, BitConverter.ToInt32(l_keyno, 0));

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

                    Common.memcpy(auth_ex, 0, nAuthValue);
                    up_ex.SetByte(auth_ex[1]);
                    if (up_ex.mobilekey == false)
                    {
                        continue;
                    }

                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    lvi.SubItems.Add(strName);
                    lvi.SubItems.Add(strUnique);
                    lvi.SubItems.Add(strCountryCode);
                    lvi.SubItems.Add(strMobilePhone);
                    lvi.SubItems.Add(strImKeyPeriod);
                    lvi.SubItems.Add("");
                    lvi.SubItems.Add(strKeyNo);

                    lsvUser.Items.Add(lvi);
                    //nRow++;
                }
            }

            SocketManager.UDBClient.dbFetchEnd();

            lblstatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), lsvUser.Items.Count);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            //COleDateTime dtStart;
            //COleDateTimeSpan tSpan(365, 0, 0, 0);

            int nCheckedCount = lsvUser.CheckedItems.Count;

            //if (nTotalCount <= 0)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_NOT_RESULT));
            //    return;
            //}

            if (nCheckedCount <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }


            string strPeriod, strUid, strCountryCode, strPhone, strKeyNo;

            strPeriod = dtpStart.Value.ToString("yyyyMMddHHmm");

            for (int i = 0; i < nCheckedCount; i++)
            {
                strUid = lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_ID].Text;
                strCountryCode = lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_COUNTRYCODE].Text;
                strPhone = lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_PHONE].Text;
                strKeyNo = lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_KEYNO].Text;

                SendMobileKeyInfo sendMKUserInfo = new SendMobileKeyInfo();
                sendMKUserInfo.nType = 1;	//일반키 (고정)
                byte[] tmpArr = Common.GetBytes(strCountryCode);
                Common.memcpy(sendMKUserInfo.szCountryCode, 0, tmpArr, 0, sendMKUserInfo.szCountryCode.Length > tmpArr.Length ? tmpArr.Length : sendMKUserInfo.szCountryCode.Length);	//국가코드			
                tmpArr = Common.GetBytes(strPhone);
                Common.memcpy(sendMKUserInfo.szPhoneNo, 0, tmpArr, 0, sendMKUserInfo.szPhoneNo.Length > tmpArr.Length ? tmpArr.Length : sendMKUserInfo.szPhoneNo.Length);			//전화번호
                tmpArr = Common.GetBytes(strUid);
                Common.memcpy(sendMKUserInfo.szUserid, 0, tmpArr, 0, sendMKUserInfo.szUserid.Length > tmpArr.Length ? tmpArr.Length : sendMKUserInfo.szUserid.Length);	//사용자 ID
                                
                DateTime dt;
                if (rdbLimit1Month.Checked) //수동갱신
                {
                    strPeriod = lsvUser.CheckedItems[i].SubItems[(int)IDX_MKEY.BATCH_PERIOD].Text;
                    tmpArr = Common.GetBytes(strPeriod.Substring(0, 12));

                    MobileKeyManualUpdate mkey_manual_update = new MobileKeyManualUpdate();
                    Common.memcpy(mkey_manual_update.keyno, 0, Common.GetBytes(strKeyNo), 0, mkey_manual_update.keyno.Length > Common.GetLength(strKeyNo) ? Common.GetLength(strKeyNo) : mkey_manual_update.keyno.Length);
                    Common.memcpy(mkey_manual_update.bvaliddt, 0, tmpArr, 0, mkey_manual_update.bvaliddt.Length > tmpArr.Length ? tmpArr.Length : mkey_manual_update.bvaliddt.Length);

                    dt = new DateTime(Convert.ToInt32(strPeriod.Substring(12, 4)), Convert.ToInt32(strPeriod.Substring(16, 2)), Convert.ToInt32(strPeriod.Substring(18, 2)),
                                                Convert.ToInt32(strPeriod.Substring(20, 2)), Convert.ToInt32(strPeriod.Substring(22, 2)), 0);

                    dt = dt.AddYears(1);
                    tmpArr = Common.GetBytes(dt.ToString("yyyyMMddHHmm"));
                    Common.memcpy(mkey_manual_update.evaliddt, 0, tmpArr, 0, mkey_manual_update.evaliddt.Length > tmpArr.Length ? tmpArr.Length : mkey_manual_update.evaliddt.Length);

                    SendManualRenewal(mkey_manual_update, i);
                }
                else
                {
                    //기간
                    tmpArr = Common.GetBytes(strPeriod);
                    Common.memcpy(sendMKUserInfo.szStartDay, 0, tmpArr, 0, sendMKUserInfo.szStartDay.Length > tmpArr.Length ? tmpArr.Length : sendMKUserInfo.szStartDay.Length);

                    dt = new DateTime(Convert.ToInt32(strPeriod.Substring(0, 4)), Convert.ToInt32(strPeriod.Substring(4, 2)), Convert.ToInt32(strPeriod.Substring(6, 2)),
                                                Convert.ToInt32(strPeriod.Substring(8, 2)), Convert.ToInt32(strPeriod.Substring(10, 2)), 0);

                    dt = dt.AddYears(1);
                    tmpArr = Common.GetBytes(dt.ToString("yyyyMMddHHmm"));
                    Common.memcpy(sendMKUserInfo.szEndDay, 0, tmpArr, 0, sendMKUserInfo.szEndDay.Length > tmpArr.Length ? tmpArr.Length : sendMKUserInfo.szEndDay.Length);

                    SendImkeyNowIssue(sendMKUserInfo, i);
                }
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_MOBILECARD, LOG.PROC_APPLY, "");
        }


        private void SendImkeyNowIssue(SendMobileKeyInfo sendMKUserInfo, int nRow)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_NOWISSUE;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = nRow;
            ph.Param2 = 0;
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(sendMKUserInfo);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(sendMKUserInfo));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(sendMKUserInfo), false);
        }

        private void SendManualRenewal(MobileKeyManualUpdate mkey_manual_update, int nRow)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_MANUAL_RENEWAL;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = nRow;
            ph.Param2 = 0;
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(mkey_manual_update);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(mkey_manual_update));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(mkey_manual_update), false);
        }

    }


}

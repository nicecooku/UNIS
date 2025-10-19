using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class SetmobileKeyRenewalListFm : BasicStyle3Fm
    {
        int nSelectIndex;

        public SetmobileKeyRenewalListFm()
        {
            InitializeComponent();

            cbbUpdate.Items.Add("Y");
            cbbUpdate.Items.Add("N");
            cbbUpdate.SelectedIndex = 0;

            nSelectIndex = -1;

            //dtpStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth, 0, 0, 0);
            //dtpEnd.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth, 23,59, 59);

            dtpEnd.Value = DateTime.Now.AddDays(1);

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;


        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RENEWAL_LIST);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MOBILEKEY_RENEWALLIST);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_tel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            col_issueCnt.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ISSUE_COUNT);
            col_period.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AC_DATE_RANGE);
            col_autoRenewal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTOMATIC_RENEWAL);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
            col_keyNo.Text = "KeyNo";
            col_uuid.Text = "UUID";	//숨김

            lblSearchInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXPIRATION_DATE_RANGE);
            lblRenewal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTOMATIC_RENEWAL);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            lblSetting.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTOMATIC_RENEWAL);
            //GetDlgItem(IDC_GB_SETTING2)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_MANUAL_RENEWAL));
            //GetDlgItem(IDC_BTN_MANUAL_APPLY)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_APPLY));
            btnManualSync.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_MANUAL_SYNC);
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            lblRenewal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblTel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            chkAutoUpdate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTOMATIC_RENEWAL);

            txtTel.MaxLength = SIZE.MOBILEPHONE;
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        void Client_onSocketReceive(object sender, datamodel.SocketReceivedInfoEvent e)
        {

            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_AUTORENEW_LIST)
            {
                this.SafeInvoke(s => AutoRenewList(e));
            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_AUTORENEW_SET)
            {
                this.SafeInvoke(s => SetAutoRenew(e));
            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_MANUAL_RENEWAL)
            {
                this.SafeInvoke(s => ManualRenewal(e));
            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_MANUAL_SYNC)
            {
                this.SafeInvoke(s => ManualSync(e));
            }

        }

        private void SetAutoRenew(datamodel.SocketReceivedInfoEvent e)
        {
            string strResult;

            if (e.PacketHeader.Param2 == 0)
            {
                strResult = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
            }
            else
            {
                strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
            }

            int nTotalCount = lsvRenewal.CheckedItems.Count;

            for (int i = 0; i < nTotalCount; i++)
            {
                lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_STATUS].Text = strResult;
            }
        }

        private void ManualRenewal(datamodel.SocketReceivedInfoEvent e)
        {
            lsvRenewal.EnsureVisible(nSelectIndex);
            lsvRenewal.Items[nSelectIndex].SubItems[(int)IDX.MKEY_STATUS].Text = Common.GetMkeyErrorCode(e.PacketHeader.Param2);
            //m_lclist.UpdateWindow();
        }

        private void ManualSync(datamodel.SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;
            MobileKeyManualUpdate imkeyInfo = new MobileKeyManualUpdate();
            int nManualUpdate = Marshal.SizeOf(imkeyInfo);
            byte[] tmpArr = new byte[nManualUpdate];
            Common.memcpy(tmpArr, 0, e.ExtraData, 0, e.ExtraData.Length >= nManualUpdate ? nManualUpdate : e.ExtraData.Length);
            DataManager.ByteToStruct(tmpArr, imkeyInfo);

            lsvRenewal.Items[e.PacketHeader.Param2].SubItems[(int)IDX.MKEY_STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FINISHED);

            if(lsvRenewal.Items.Count > ph.Param2 + 1)
            {
                SendManualSynch(ph.Param2 + 1);
            }
        }

        private void AutoRenewList(datamodel.SocketReceivedInfoEvent e)
        {
            MobileKeyAutoRenewList mkey_autorenew_list = new MobileKeyAutoRenewList();
            int nListCnt = Marshal.SizeOf(mkey_autorenew_list);
            byte[] tmpArr = new byte[nListCnt];
            Common.memcpy(tmpArr, 0, e.ExtraData, 0, e.ExtraData.Length >= nListCnt ? nListCnt : e.ExtraData.Length);
            DataManager.ByteToStruct(tmpArr, mkey_autorenew_list);
            if (e.PacketHeader.Param2 < e.PacketHeader.Param1)
            {
                //char sTemp[1024] = {0,};
                //char tFormat[100];
                string str;
                //m_lclist.InsertItem(e.PacketHeader.Param2, "");

                ListViewItem lvi = new ListViewItem();

                //UserID			
                str = mkey_autorenew_list.userid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                lvi.SubItems.Add(str);

                //Name
                //lvi.SubItems[(int)IDX.MKEY_NAME].Text = str;
                lvi.SubItems.Add(GetUserName(int.Parse(str)));

                //Phone
                //lvi.SubItems[(int)IDX.MKEY_TEL].Text = Common.GetString(mkey_autorenew_list.mobile);
                lvi.SubItems.Add(Common.GetString(mkey_autorenew_list.mobile));

                //IssueCount
                //lvi.SubItems[(int)IDX.MKEY_ISSUECOUNT].Text = mkey_autorenew_list.issuecnt.ToString();
                lvi.SubItems.Add(mkey_autorenew_list.issuecnt.ToString());

                //Period
                //lvi.SubItems[(int)IDX.MKEY_PERIOD].Text = string.Format("{0}-{1}", mkey_autorenew_list.bvaliddt, mkey_autorenew_list.evaliddt);
                lvi.SubItems.Add(string.Format("{0}-{1}", Common.GetString(mkey_autorenew_list.bvaliddt), Common.GetString(mkey_autorenew_list.evaliddt)));

                //autorenew
                //lvi.SubItems[(int)IDX.MKEY_AUTO].Text = Common.GetString(mkey_autorenew_list.autorenew);
                lvi.SubItems.Add(Common.GetString(mkey_autorenew_list.autorenew, 0, 1));

                //Status
                lvi.SubItems.Add("");

                //keyno
                //lvi.SubItems[(int)IDX.MKEY_KEYNO].Text = Common.GetString(mkey_autorenew_list.keyno);
                lvi.SubItems.Add(Common.GetString(mkey_autorenew_list.keyno));

                //UUID
                lvi.SubItems.Add("");

                //lsvRenewal.Items.Insert(e.PacketHeader.Param2, lvi);
                lsvRenewal.Items.Add(lvi);



                lblStatus.Text = string.Format("{0} ( {1} / {2} )", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_FOUND_COUNT), e.PacketHeader.Param2 + 1, e.PacketHeader.Param1);

            }
            else
            {
                lblStatus.Text = string.Format("{0} ( {1} / {2} )", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_FOUND_COUNT), e.PacketHeader.Param2 , e.PacketHeader.Param1);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpStart.Value > dtpEnd.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            lsvRenewal.Items.Clear();
            lblStatus.Text = "";
            nSelectIndex = -1;

            MobileKeyAutorenewSearch mkey_autorenew_search = new MobileKeyAutorenewSearch();

            //만료일 검색범위
            string strPeriod = string.Format("{0}{1}", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"));
            Common.memcpy(mkey_autorenew_search.period, 0, Common.GetBytes(strPeriod), 0, Common.GetLength(strPeriod));

            //자동갱신 여부
            if (chkAutoUpdate.Checked)
            {
                Common.memcpy(mkey_autorenew_search.autorenew, 0, Common.GetBytes("Y"), 0, Common.GetLength("Y"));
            }
            else
            {
                Common.memcpy(mkey_autorenew_search.autorenew, 0, Common.GetBytes("N"), 0, Common.GetLength("N"));
            }

            //전화번호 검색            
            Common.memcpy(mkey_autorenew_search.phone, 0, Common.GetBytes(txtTel.Text), 0, Common.GetLength(txtTel.Text));

            //검색 옵션 저장
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_AUTORENEW_SEARCH;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = 0;
            ph.Param2 = 0;
            ph.Param3[0] = 0x00; //Regist
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(mkey_autorenew_search);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(mkey_autorenew_search));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(mkey_autorenew_search), false);

        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            int nTotalCount = lsvRenewal.Items.Count;

            if (nTotalCount <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }

            int nCheckCount = lsvRenewal.CheckedItems.Count;
            if (nCheckCount <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }

            //char sAutoUpdate[2] = {0,};
            //m_cbAutoUpdate.GetLBText(m_nAutoUpdate, sAutoUpdate);

            for (int i = 0; i < nCheckCount; i++)
            {
                lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_AUTO].Text = cbbUpdate.Text;
                lsvRenewal.EnsureVisible(i);
                lsvRenewal.CheckedItems[i].Focused = true;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (lsvRenewal.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }

            string strKeyNo, strAutoRenew, strDate;
            int nTotalCount = lsvRenewal.Items.Count;

            int nSelectCount = lsvRenewal.CheckedItems.Count;
            int nNowCount = 0;
            PACKET_HEADER ph;

            string strNowDate = DateTime.Now.ToString("yyyyMMdd");
            string strNowEndDate = DateTime.Now.AddDays(365).ToString("yyyyMMdd");
            
            //당일일 경우 수동갱신을 하기 위해 체크한다.
            for (int i = 0; i < nSelectCount; i++ )
            {
                strAutoRenew = lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_AUTO].Text;
                strKeyNo = lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_KEYNO].Text;
                strDate = lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_PERIOD].Text.Substring(13, 8);                

                if(strKeyNo.Length > 0 && strAutoRenew.Equals("Y") == true && strNowDate.Equals(strDate) == true)  //당일이라면 수동 갱신처리함.
                {
                    MobileKeyManualUpdate mkey_manual_update = new MobileKeyManualUpdate();
                    Common.memcpy(mkey_manual_update.keyno, 0, Common.GetBytes(strKeyNo), 0, mkey_manual_update.keyno.Length > Common.GetLength(strKeyNo) ? Common.GetLength(strKeyNo) : mkey_manual_update.keyno.Length);
                    Common.memcpy(mkey_manual_update.bvaliddt, 0, Common.GetBytes(strNowDate + "0000"), 0, mkey_manual_update.bvaliddt.Length > Common.GetLength(strNowDate + "0000") ? Common.GetLength(strNowDate + "0000") : mkey_manual_update.bvaliddt.Length);
                    Common.memcpy(mkey_manual_update.evaliddt, 0, Common.GetBytes(strNowEndDate + "2359"), 0, mkey_manual_update.evaliddt.Length > Common.GetLength(strNowEndDate + "2359") ? Common.GetLength(strNowEndDate + "2359") : mkey_manual_update.evaliddt.Length);

                    ph = new PACKET_HEADER();
                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_MANUAL_RENEWAL;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = 0; //m_TerminalID;
                    ph.Param1 = 0;
                    ph.Param2 = 0;
                    ph.ExtraDataLen = (ushort)Marshal.SizeOf(mkey_manual_update);
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(mkey_manual_update));
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(mkey_manual_update), false);                 
                }
            }

            for (int i = 0; i < nSelectCount; i++)
            {
                strAutoRenew = lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_AUTO].Text;
                strKeyNo = lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_KEYNO].Text;
                strDate = lsvRenewal.CheckedItems[i].SubItems[(int)IDX.MKEY_PERIOD].Text.Substring(13, 8);

                MobileKeyUpdateList mkey_updatelist = new MobileKeyUpdateList();

                Common.memcpy(mkey_updatelist.keyno, 0, Common.GetBytes(strKeyNo), 0, mkey_updatelist.keyno.Length > Common.GetLength(strKeyNo) ? Common.GetLength(strKeyNo) : mkey_updatelist.keyno.Length);
                Common.memcpy(mkey_updatelist.autorenew, 0, Common.GetBytes(strAutoRenew), 0, mkey_updatelist.autorenew.Length > Common.GetLength(strAutoRenew) ? Common.GetLength(strAutoRenew) : mkey_updatelist.autorenew.Length);

                ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_AUTORENEW_SET;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = 0; //m_TerminalID;
                ph.Param1 = nSelectCount;
                ph.Param2 = nNowCount;
                ph.ExtraDataLen = (ushort)Marshal.SizeOf(mkey_updatelist);
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(mkey_updatelist));
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(mkey_updatelist), false);

                nNowCount++;
            }
        }

        private void lsvRenewal_MouseClick(object sender, MouseEventArgs e)
        {
            //if (lsvRenewal.SelectedItems.Count < 0) return;

            //string strPeriod, strStart, strEnd;
            //strPeriod = lsvRenewal.SelectedItems[0].SubItems[(int)IDX.MKEY_PERIOD].Text;

            //int nIdx = strPeriod.IndexOf("-");
            //if (nIdx >= 0)
            //{
            //    strStart = strPeriod.Substring(0, nIdx);
            //    strEnd = strPeriod.Remove(nIdx + 1);

            //    DateTime dt = new DateTime(Convert.ToInt32(strStart.Substring(0, 4)), Convert.ToInt32(strStart.Substring(4, 2)), Convert.ToInt32(strStart.Substring(6, 2)), Convert.ToInt32(strStart.Substring(8, 2)), Convert.ToInt32(strStart.Substring(10, 2)), 0);
            //    dtpStart.Value = dt;
            //    dt = new DateTime(Convert.ToInt32(strEnd.Substring(0, 4)), Convert.ToInt32(strEnd.Substring(4, 2)), Convert.ToInt32(strEnd.Substring(6, 2)), Convert.ToInt32(strEnd.Substring(8, 2)), Convert.ToInt32(strEnd.Substring(10, 2)), 0);
            //    dtpEnd.Value = dt;

            //}

        }

        //void CSetMKeyRenewalListDlg::OnBtnManualApply() 
        //{
        //    // TODO: Add your control notification handler code here

        //    if(nSelectIndex >= 0)
        //    {		
        //        UpdateData(TRUE);

        //        CString strToday, strEndDate;
        //        strEndDate.Format("%04d%02d%02d", m_Manual_dtEnd.GetYear(), m_Manual_dtEnd.GetMonth(), m_Manual_dtEnd.GetDay());
        //        COleDateTimeSpan tSpan(31, 0, 0, 0);	

        //        COleDateTime today = COleDateTime::GetCurrentTime();
        //        today += tSpan;	//오늘로부터 31일 후로 설정하여 한달이 지난 기간이 만료일보다 작아야 설정이 가능함.
        //        strToday.Format("%04d%02d%02d", today.GetYear(), today.GetMonth(), today.GetDay());

        //        if(strcmp(strEndDate, strToday) > 0)
        //        {
        //            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXPIRATION_ONE_MONTH));
        //            return ;
        //        }		

        //        long uid = 0;

        //        char sStartDate[12 + 1];
        //        char sEndDate[12 + 1];

        //        CString strUID, strKeyNo;
        //        strKeyNo = m_lclist.GetItemText(nSelectIndex, IDX_MKEY_KEYNO);

        //        strUID = m_lclist.GetItemText(nSelectIndex, IDX_MKEY_UID);
        //        uid = atol(strUID);		

        //        sprintf(sStartDate, "%04d%02d%02d%02d%02d", m_Manual_dtStart.GetYear(), 
        //                                                    m_Manual_dtStart.GetMonth(),
        //                                                    m_Manual_dtStart.GetDay(),
        //                                                    m_Manual_dtStart.GetHour(),
        //                                                    m_Manual_dtStart.GetMinute());

        //        sprintf(sEndDate, "%04d%02d%02d%02d%02d", m_Manual_dtEnd.GetYear(), 
        //                                                  m_Manual_dtEnd.GetMonth(),
        //                                                  m_Manual_dtEnd.GetDay(),
        //                                                  m_Manual_dtEnd.GetHour(),
        //                                                  m_Manual_dtEnd.GetMinute());

        //        PK_MKEY_MANUAL_UPDATE mkey_manual_update;	
        //        memset(&mkey_manual_update, 0x00, sizeof(PK_MKEY_MANUAL_UPDATE));

        //        memcpy(&mkey_manual_update.uid, &uid, sizeof(LONG));
        //        memcpy(&mkey_manual_update.keyno, strKeyNo, sizeof(mkey_manual_update.keyno));
        //        memcpy(&mkey_manual_update.bvaliddt, &sStartDate, sizeof(mkey_manual_update.bvaliddt));
        //        memcpy(&mkey_manual_update.evaliddt, &sEndDate, sizeof(mkey_manual_update.evaliddt));


        //        PACKET_HEADER ph;		
        //        memset(&ph, 0x00, sizeof(PACKET_HEADER));
        //        ph.Start = START_MARK;
        //        ph.Command = CMD_MOBILEKEY_MANUAL_RENEWAL;
        //        ph.ClientID = sc.cid;
        //        ph.ExtraDataLen = sizeof(PK_MKEY_MANUAL_UPDATE);
        //        ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
        //        ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&mkey_manual_update, ph.ExtraDataLen);
        //        theApp.pSocket->SendPacket(ph, &mkey_manual_update);
        //    }
        //    else
        //    {
        //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
        //    }

        //}

        private void btnManualSync_Click(object sender, EventArgs e)
        {
            lsvRenewal.Items.Clear();


            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            byte[] d_phone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_issuecount = new byte[4]; byte[] l_issuecount = new byte[4];
            byte[] d_period = new byte[12 * 2 + 1]; byte[] l_period = new byte[4];
            byte[] d_keyno = new byte[18 + 1]; byte[] l_keyno = new byte[4];
            byte[] d_uuid = new byte[SIZE.UUID]; byte[] l_uuid = new byte[4];

            int nRow = 0;
            //char sTemp[100];
            //char tFormat[30];
            bool bModify = false;

            byte[] byData = new byte[2];
            USER_PROPERTY up;
            USER_PROPERTY_EX up_ex;

            string strQ = string.Format(" On (a.L_ID = b.L_UID) where b.B_UUID is not NULL");
            byte retVal = SocketManager.UDBClient.dbFetchRead("tUser a left outer join iUserMobileKey b", 8, strQ,
                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "b.C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_phone, d_phone.Length, l_phone,
                "b.L_IssueCount", UDBClient.DefColType.COL_LONG, d_issuecount, d_issuecount.Length, l_issuecount,
                "b.C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_period, d_period.Length, l_period,
                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
                "b.C_KeyNo", UDBClient.DefColType.COL_VCHAR, d_keyno, d_keyno.Length, l_keyno,
                "b.B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length, l_uuid);

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                bModify = false;

                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int nID = BitConverter.ToInt32(d_id, 0);
                    string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    string strPhone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    int nIssueCount = BitConverter.ToInt32(d_issuecount, 0);
                    string strImKeyPeriod = Common.GetString(d_period, 0, BitConverter.ToInt32(l_period, 0));
                    int nAuthValue = BitConverter.ToInt32(d_authvalue, 0);
                    string strKeyNo = Common.GetString(d_keyno, 0, BitConverter.ToInt32(l_keyno, 0));

                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                        strName = Common.GetString(tmpArr);
                        strName = strName.Replace("\0", "");
                    }

                    Common.memcpy(byData, 0, nAuthValue);
                    up_ex = new USER_PROPERTY_EX();
                    up_ex.SetByte(byData[1]);

                    string strUuid = Common.GetString(d_uuid, 0, BitConverter.ToInt32(l_uuid, 0));
                    if (up_ex.mobilekey == true && !string.IsNullOrEmpty(strUuid))
                    {
                        ListViewItem lvi = new ListViewItem();
                        //lvi.SubItems[(int)IDX.MKEY_UID].Text = nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        //lvi.SubItems[(int)IDX.MKEY_NAME].Text = strName;
                        //lvi.SubItems[(int)IDX.MKEY_TEL].Text = strPhone;
                        //lvi.SubItems[(int)IDX.MKEY_ISSUECOUNT].Text = nIssueCount.ToString();
                        //lvi.SubItems[(int)IDX.MKEY_PERIOD].Text = strImKeyPeriod;
                        //lvi.SubItems[(int)IDX.MKEY_KEYNO].Text = strKeyNo;

                        lvi.SubItems.Add(nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                        lvi.SubItems.Add(strName);
                        lvi.SubItems.Add(strPhone);
                        lvi.SubItems.Add(nIssueCount.ToString());
                        lvi.SubItems.Add(strImKeyPeriod);
                        lvi.SubItems.Add("");               //Auto
                        lvi.SubItems.Add("");               //Status
                        lvi.SubItems.Add(strKeyNo);                       

                        byte[] tmpArr = new byte[100];
                        Common.HexToStr(tmpArr, d_uuid, SIZE.UUID);
                        //lvi.SubItems[(int)IDX.MKEY_UUID].Text = Common.GetString(tmpArr);
                        lvi.SubItems.Add(Common.GetString(tmpArr));
                        //lsvRenewal.Items.Insert(nRow, lvi);
                        lsvRenewal.Items.Add(lvi);
                        nRow++;
                    }
                }
            }
            SocketManager.UDBClient.dbFetchEnd();

            lblStatus.Text = "";

            if (nRow > 0)
            {
                SendManualSynch(0);
            }
        }

        private void SendManualSynch(int nIdx)
        {

            string strUID = lsvRenewal.Items[nIdx].SubItems[(int)IDX.MKEY_UID].Text;
            string strUUID = lsvRenewal.Items[nIdx].SubItems[(int)IDX.MKEY_UUID].Text;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_MANUAL_SYNC;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = Convert.ToInt32(strUID);
            ph.Param2 = nIdx;
            ph.ExtraDataLen = (ushort)Common.GetLength(strUUID);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(Common.GetBytes(strUUID));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), Common.GetBytes(strUUID), false);
        }

        private void SetmobileKeyRenewalListFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }


        private string GetUserName(long uid)
        {
            string strQ = string.Format("where L_ID = {0}", uid);
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            string strName = "";

            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQ,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // 이름
                    byte[] tmpArr = new byte[65];
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                    strName = Common.GetString(tmpArr);
                    strName = strName.Replace("\0", "");
                }
            }

            return strName;
        }





    }

    enum IDX : int
    {
        MKEY_MARK,
        MKEY_UID,
        MKEY_NAME,
        MKEY_TEL,
        MKEY_ISSUECOUNT,
        MKEY_PERIOD,
        MKEY_AUTO,
        MKEY_STATUS,
        MKEY_KEYNO,
        MKEY_UUID,
    };
}

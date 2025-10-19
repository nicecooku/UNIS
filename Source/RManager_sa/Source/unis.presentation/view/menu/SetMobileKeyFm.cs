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
    public partial class SetMobileKeyFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        const string _CLIENT_ID = "unis";
        const string _CLIENT_SECRET = "22652132BA184FBFB1F3E24CB8FC8122";

        const int STATUS_MOBILE_KEY_NORMAL = 0;
        const int STATUS_MOBILE_KEY_NOT_LOGIN = (0x00000001);
        const int STATUS_MOBILE_KEY_FAIL_LOGIN = (0x00000002);
        const int STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO = (0x00000004);
        const int STATUS_MOBILE_KEY_NOT_GET_SERVERKEY = (0x00000008);
        const int STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY = (0x00000010);
        const uint STATUS_MOBILE_KEY_NOT_REGIST = (0xF0000000);

        //const int ACSERVER_ERROR_NONE = 0;
        //const int ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT = 1;
        //const int ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL = 2;
        //const int ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL = 3;
        //const int ACSERVER_ERROR_MOBILEKEY = 4;
        //const int ACSERVER_ERROR_MOBILEKEY_INIT_FAIL = 5;

        MobileKeySetupInfo mks;
        TimeZoneInfo m_timeZoneinfo;

        Countries m_contryCodes;

        int m_nTimeZoneBias;
        int m_nTimeZoneIndex;
        string m_strTimeZoneKeyName;

        public SetMobileKeyFm()
        {
            InitializeComponent();

            txtSecurityKey.Text = _CLIENT_SECRET;

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;


            m_contryCodes = XmlManager.XMLDeserialize(string.Format(@"{0}\config\CountryPhoneCodes.xml", Global.StartupPath), typeof(Countries)) as Countries;

        }

        private void SetMobileKeyFm_Load(object sender, EventArgs e)
        {
            GetDataFromDB();

            foreach (CountriesItem item in m_contryCodes.country)
            {
                cbbCountries.Items.Add(item.name);

                if (txtCountryCode.Text.Trim().ToUpper() == item.phoneCode.Trim().ToUpper())
                    cbbCountries.Text = item.name;
            }

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SET_MANAGER);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MOBILEKEY);

            lblServerDns.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY_SERVER_DNS);
            lblSecurityKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY_SECRET_KEY);
            lblEmail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);

            string str = string.Format("{0} / {1}", MultiLanguage.GetText(MultiLanUnique.TDC_COUNTRY_CODE), MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER));
            lblPhone.Text = str;

            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);

            lblSiteCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MKEY_SITECODE);
            lblTimezone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);
            //lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnRetry.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONNECTION_RETRY);
            btnRenewalList.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RENEWAL_LIST);


            //((CEdit*)GetDlgItem(IDC_ED_SERVER_DNS))->SetLimitText(ACDB_MAX_DNS_NAME_LEN);
            //((CEdit*)GetDlgItem(IDC_ED_SECRET))->SetLimitText(ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN);
            //((CEdit*)GetDlgItem(IDC_ED_EMAIL))->SetLimitText(ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN);
            //((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(ACDB_MAX_MOBILEKEY_USER_NAME_LEN);
            //((CEdit*)GetDlgItem(IDC_ED_PASSWORD))->SetLimitText(ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN);
            //((CEdit*)GetDlgItem(IDC_ED_SITECODE))->SetLimitText(SIZE_SITECODE);
            //((CEdit*)GetDlgItem(IDC_ED_COUNTRY_CODE))->SetLimitText(SIZE_COUNTRYCODE);
            //((CEdit*)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_MOBILEPHONE);


            //버튼 숨김
            //GetDlgItem(IDC_BTN_UNREGIST)->ShowWindow(SW_HIDE);
            //GetDlgItem(IDC_BTN_MOD)->ShowWindow(SW_HIDE);
            //GetDlgItem(IDC_ST_MAC_ADDRESS)->ShowWindow(SW_HIDE);
            //GetDlgItem(IDC_CB_MAC)->ShowWindow(SW_HIDE);

            var infos = TimeZoneInfo.GetSystemTimeZones();
            foreach (var info in infos)
            {
                cbbTimezone.Items.Add(info.DisplayName);
            }

            cbbTimezone.SelectedIndex = cbbTimezone.FindString(TimeZoneInfo.Local.DisplayName); // 참조 : http://www.c-sharpcorner.com/UploadFile/c25b6d/various-operations-performed-on-timezoneinfo-using-C-Sharp/
            m_timeZoneinfo = TimeZoneInfo.Local;

        }

        public override void InitFont()
        {
            base.InitFont();
        }



        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.SET_MOBILEKEY)
            {
                this.SafeInvoke(s => SetMobileKey(e));
            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_STATUS)
            {
                this.SafeInvoke(s => MobileKeyStatus(e));
            }
        }

        private void SetMobileKey(SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Param3[0] == 0x00)	//관리자 및 단말기 등록
            {
                if (Common.GetString(e.PacketHeader.ErrorCode) == "0000" || Common.GetString(e.PacketHeader.ErrorCode) == "")	//성공
                {
                    RequestStatus();
                    txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_REGISTER);
                }
                else
                {
                    //string strMsg = "";
                    //switch (BitConverter.ToInt32(e.PacketHeader.ErrorCode, 0))
                    //{
                    //    case ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT:
                    //        strMsg = "ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT";
                    //        break;
                    //    case ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL:
                    //        strMsg = "ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL";
                    //        break;
                    //    case ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL:
                    //        strMsg = "ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL";
                    //        break;
                    //    case ACSERVER_ERROR_MOBILEKEY:
                    //        strMsg = "ACSERVER_ERROR_MOBILEKEY";
                    //        break;
                    //    case ACSERVER_ERROR_MOBILEKEY_INIT_FAIL:
                    //        strMsg = "ACSERVER_ERROR_MOBILEKEY_INIT_FAIL";  //서버와 연결이 실패되었습니다.
                    //        break;
                    //}
                    txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOGON_FAILED);
                }
            }
            else if (e.PacketHeader.Param3[0] == 0x01)	//관리자 및 단말기 삭제
            {
                if (Common.GetString(e.PacketHeader.ErrorCode) == "0000" || Common.GetString(e.PacketHeader.ErrorCode) == "")	//성공
                {
                    SocketManager.UDBClient.dbRecordDelete("iMobileKeyAdmin", "");
                    InitData();
                }
                else
                {
                }
            }
        }

        private void MobileKeyStatus(SocketReceivedInfoEvent e)
        {
            byte dwStatus = e.PacketHeader.Param3[0];

            if ((dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN) == 1)
            {
                txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOGON_FAILED);
            }
            else if ((dwStatus & STATUS_MOBILE_KEY_NOT_GET_SERVERKEY) == 1)
            {
                txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_GETSERVERKEY_FAILED);
            }
            else
            {
                txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            GetAdminInfo();

            txtServerDns.Text = txtServerDns.Text.Replace("http://", "");

            if (!CheckValidation()) return;

            UpdateDBMobileKeyRegAdmin();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.SET_MOBILEKEY;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = 0;
            ph.Param2 = 0;
            ph.Param3[0] = 0x00; //Regist
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(mks);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(mks));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(mks), false);
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            GetAdminInfo();

            if (!CheckValidation()) return;

            if (UpdateDBMobileKeyRegAdmin() == (byte)UDBClient.DefRsp.RSP_OK)
            {
                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_STATUS;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = 0; //m_TerminalID;
                ph.Param1 = 0;
                ph.Param2 = 0;
                ph.Param3[0] = 0x00; //Regist
                ph.ExtraDataLen = 0;
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = 0;
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                txtStatus.Text = "";
            }
        }

        private void btnRenewalList_Click(object sender, EventArgs e)
        {
            SetmobileKeyRenewalListFm dlg = new SetmobileKeyRenewalListFm();
            dlg.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void GetAdminInfo()
        {
            mks = new MobileKeySetupInfo();
            byte[] tmpArr = Common.GetBytes(txtServerDns.Text);
            Common.memcpy(mks.szServerDNS, 0, tmpArr, 0, mks.szServerDNS.Length >= tmpArr.Length ? tmpArr.Length : mks.szServerDNS.Length);
            tmpArr = Common.GetBytes(_CLIENT_ID);
            Common.memcpy(mks.szClientID, 0, tmpArr, 0, mks.szClientID.Length >= tmpArr.Length ? tmpArr.Length : mks.szClientID.Length);
            tmpArr = Common.GetBytes(_CLIENT_SECRET);
            Common.memcpy(mks.szClientSecret, 0, tmpArr, 0, mks.szClientSecret.Length >= tmpArr.Length ? tmpArr.Length : mks.szClientSecret.Length);
            tmpArr = Common.GetBytes(txtEmail.Text);
            Common.memcpy(mks.szUserEMail, 0, tmpArr, 0, mks.szUserEMail.Length >= tmpArr.Length ? tmpArr.Length : mks.szUserEMail.Length);
            tmpArr = Common.GetBytes(txtCountryCode.Text);
            Common.memcpy(mks.szCountryCode, 0, tmpArr, 0, mks.szCountryCode.Length >= tmpArr.Length ? tmpArr.Length : mks.szCountryCode.Length);
            tmpArr = Common.GetBytes(txtPhone.Text);
            Common.memcpy(mks.szPhoneNo, 0, tmpArr, 0, mks.szPhoneNo.Length >= tmpArr.Length ? tmpArr.Length : mks.szPhoneNo.Length);
            tmpArr = Common.GetBytes(txtName.Text);
            Common.memcpy(mks.szUserName, 0, tmpArr, 0, mks.szUserName.Length >= tmpArr.Length ? tmpArr.Length : mks.szUserName.Length);
            tmpArr = Common.GetBytes(txtPassword.Text);
            Common.memcpy(mks.szUserPassword, 0, tmpArr, 0, mks.szUserPassword.Length >= tmpArr.Length ? tmpArr.Length : mks.szUserPassword.Length);
            tmpArr = Common.GetBytes(txtSiteCode.Text);
            Common.memcpy(mks.szSiteCode, 0, tmpArr, 0, mks.szSiteCode.Length >= tmpArr.Length ? tmpArr.Length : mks.szSiteCode.Length);
            int nidx = m_timeZoneinfo.DisplayName.IndexOf(")");
            string str = m_timeZoneinfo.DisplayName.Remove(nidx);
            str = str.Substring(1, str.Length - 1);
            tmpArr = Common.GetBytes(str);
            Common.memcpy(mks.szTimeZone, 0, tmpArr, 0, mks.szTimeZone.Length >= tmpArr.Length ? tmpArr.Length : mks.szTimeZone.Length);
        }

        private void cbbTimezone_SelectedIndexChanged(object sender, EventArgs e)
        {
            TimezoneSelectedIndex();
        }

        private void TimezoneSelectedIndex()
        {
            foreach (TimeZoneInfo zone in TimeZoneInfo.GetSystemTimeZones())
            {
                if (cbbTimezone.Text == zone.DisplayName || cbbTimezone.Text == zone.Id)
                {
                    m_timeZoneinfo = zone;
                    cbbTimezone.SelectedIndex = cbbTimezone.FindString(zone.DisplayName);
                    m_nTimeZoneBias = (int)-m_timeZoneinfo.BaseUtcOffset.TotalMinutes; ; // 참조 : http://stackoverflow.com/questions/948091/timezoneinfo-to-time-zone-information-structure
                    //double daylightBias = adjustmentRule == null ? -60 : -adjustmentRule.DaylightDelta.TotalMinutes; // Not sure why default is -60, or why this number needs to be negated, but it does.

                    m_nTimeZoneIndex = 0;
                    m_strTimeZoneKeyName = zone.Id;
                    return;
                }
            }
            m_timeZoneinfo = TimeZoneInfo.Local;
            cbbTimezone.SelectedIndex = cbbTimezone.FindString(m_timeZoneinfo.DisplayName);
            m_nTimeZoneBias = (int)-m_timeZoneinfo.BaseUtcOffset.TotalMinutes;
            m_nTimeZoneIndex = 0;
            m_strTimeZoneKeyName = m_timeZoneinfo.Id;
        }

        private bool CheckValidation()
        {
            if (string.IsNullOrEmpty(txtServerDns.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SERVER_URL));
                txtServerDns.Focus();
                return false;
            }
            //if (txtServerDns.Text.Remove(4) != "http")
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_DOMAIN));
            //    return false;
            //}
            if (string.IsNullOrEmpty(txtSecurityKey.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SECRET_ID));
                txtSecurityKey.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtEmail.Text) || txtEmail.Text.IndexOf("@") < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_EMAIL));
                txtEmail.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtCountryCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_COUNTRY_CODE));
                txtCountryCode.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PHONE_NUMBER));
                txtPhone.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                txtPassword.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtSiteCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SITE_CODE));
                txtSiteCode.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(cbbTimezone.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE));
                return false;
            }

            return true;
        }

        private void GetDataFromDB()
        {
            MobileKeySetupInfo mks = new MobileKeySetupInfo();
            byte[] d_tzBias = new byte[4]; byte[] l_tzBias = new byte[4];
            byte[] d_tzIndex = new byte[4]; byte[] l_tzIndex = new byte[4];
            byte[] d_tzKeyName = new byte[100]; byte[] l_tzKeyName = new byte[4];

            byte[] l_serverdns = new byte[4];
            byte[] l_clientID = new byte[4];
            byte[] l_secret = new byte[4];
            byte[] l_email = new byte[4];
            byte[] l_username = new byte[4];
            byte[] l_password = new byte[4];
            byte[] l_countrycode = new byte[4];
            byte[] l_phone = new byte[4];
            byte[] l_servername = new byte[4];
            byte[] l_macaddr = new byte[4];
            byte[] l_timezone = new byte[4];
            byte[] l_sitecode = new byte[4];


            // 	d_tzBias = 0xFFFFFFFF;
            // 	d_tzIndex = 0xFFFFFFFF;

            byte retVal = SocketManager.UDBClient.dbRecordRead("iMobileKeyAdmin", 13, "",
                "C_ServerDNS", UDBClient.DefColType.COL_VCHAR, mks.szServerDNS, mks.szServerDNS.Length, l_serverdns,
                "C_ClientID", UDBClient.DefColType.COL_VCHAR, mks.szClientID, mks.szClientID.Length, l_clientID,
                "C_Secret", UDBClient.DefColType.COL_VCHAR, mks.szClientSecret, mks.szClientSecret.Length, l_secret,
                "C_EMail", UDBClient.DefColType.COL_VCHAR, mks.szUserEMail, mks.szUserEMail.Length, l_email,
                "C_UserName", UDBClient.DefColType.COL_VCHAR, mks.szUserName, mks.szUserName.Length, l_username,
                "C_Password", UDBClient.DefColType.COL_VCHAR, mks.szUserPassword, mks.szUserPassword.Length, l_password,
                "C_CountryCode", UDBClient.DefColType.COL_VCHAR, mks.szCountryCode, mks.szCountryCode.Length, l_countrycode,
                "C_PhoneNo", UDBClient.DefColType.COL_VCHAR, mks.szPhoneNo, mks.szPhoneNo.Length, l_phone,
                //		"C_ServerName", UDBClient.DefColType.COL_VCHAR, d_servername, sizeof(d_servername), l_servername,
                //		"C_MacAddr", UDBClient.DefColType.COL_VCHAR, d_macaddr, sizeof(d_macaddr), l_macaddr,
                "L_tzBias", UDBClient.DefColType.COL_LONG, d_tzBias, d_tzBias.Length, l_tzBias,
                "L_tzIndex", UDBClient.DefColType.COL_LONG, d_tzIndex, d_tzIndex.Length, l_tzIndex,
                "C_tzKeyName", UDBClient.DefColType.COL_VCHAR, d_tzKeyName, d_tzKeyName.Length, l_tzKeyName,
                "C_SiteCode", UDBClient.DefColType.COL_VCHAR, mks.szSiteCode, mks.szSiteCode.Length, l_sitecode,
                "C_TimeZone", UDBClient.DefColType.COL_VCHAR, mks.szTimeZone, mks.szTimeZone.Length, l_timezone);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtServerDns.Text = Common.GetString(mks.szServerDNS);
                txtEmail.Text = Common.GetString(mks.szUserEMail);
                txtName.Text = Common.GetString(mks.szUserName);
                txtPassword.Text = Common.GetString(mks.szUserPassword);
                txtCountryCode.Text = Common.GetString(mks.szCountryCode);
                txtPhone.Text = Common.GetString(mks.szPhoneNo);
                //		m_ServerName = d_servername;
                txtSiteCode.Text = Common.GetString(mks.szSiteCode);
                //		m_TimeZone = d_tzIndex;

                cbbTimezone.SelectedIndex = BitConverter.ToInt32(d_tzIndex, 0);
                string strtzKeyName = Common.GetString(d_tzKeyName, 0, BitConverter.ToInt32(l_tzKeyName, 0));

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(strtzKeyName);
                m_timeZoneinfo = tzi;
                if (cbbTimezone.FindString(tzi.DisplayName) >= 0)
                    cbbTimezone.SelectedIndex = cbbTimezone.FindString(tzi.DisplayName);
                else
                {
                    m_timeZoneinfo = TimeZoneInfo.Local;
                    cbbTimezone.SelectedIndex = cbbTimezone.FindString(m_timeZoneinfo.DisplayName);
                    m_nTimeZoneBias = (int)-m_timeZoneinfo.BaseUtcOffset.TotalMinutes;
                    m_nTimeZoneIndex = 0;
                    m_strTimeZoneKeyName = m_timeZoneinfo.Id;
                }

            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("IMobileKeyAdmin Read Fail");
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK && !string.IsNullOrEmpty(txtServerDns.Text))	//저장된 정보가 있을경우 연결상태값 가져옴
            {
                RequestStatus();
                //OnBtnRetry();
            }

#if _DEBUG
	        txtServerDns.Text = "www.mobilekeyservice.com";
	        //m_ServerDNS = "192.168.1.31";
        //	m_ClientID = "unis";
	        txtSecurityKey.Text = "22652132BA184FBFB1F3E24CB8FC8122";
	        txtEmail.Text = "hsee11@nate.com";
	        txtPassword.Text = "1111";
	        txtCountryCode.Text = "82";
	        txtPhone.Text = "01026538988";
	        txtName.Text = "hwang";
	        txtName.Text = "황덕하";
	        txtSiteCode.Text = "AEF37G";
#endif	//_DEBUG

        }

        private byte UpdateDBMobileKeyRegAdmin()
        {
            byte retVal = SocketManager.UDBClient.dbRecordDelete("iMobileKeyAdmin", "");


            retVal = SocketManager.UDBClient.dbRecordWrite("iMobileKeyAdmin", 13,
                "C_ServerDNS", UDBClient.DefColType.COL_VCHAR, txtServerDns.Text, Common.GetLength(txtServerDns.Text),
                "C_ClientID", UDBClient.DefColType.COL_VCHAR, mks.szClientID, Common.GetLength(mks.szClientID),
                "C_Secret", UDBClient.DefColType.COL_VCHAR, mks.szClientSecret, Common.GetLength(mks.szClientSecret),
                "C_EMail", UDBClient.DefColType.COL_VCHAR, txtEmail.Text, Common.GetLength(txtEmail.Text),
                "C_UserName", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                "C_Password", UDBClient.DefColType.COL_VCHAR, txtPassword.Text, Common.GetLength(txtPassword.Text),
                "C_CountryCode", UDBClient.DefColType.COL_VCHAR, txtCountryCode.Text, Common.GetLength(txtCountryCode.Text),
                "C_PhoneNo", UDBClient.DefColType.COL_VCHAR, txtPhone.Text, Common.GetLength(txtPhone.Text),
                "C_SiteCode", UDBClient.DefColType.COL_VCHAR, txtSiteCode.Text, Common.GetLength(txtSiteCode.Text),
                "L_tzBias", UDBClient.DefColType.COL_LONG, m_nTimeZoneBias, 4,
                "L_tzIndex", UDBClient.DefColType.COL_LONG, m_nTimeZoneIndex, 4,
                "C_tzKeyName", UDBClient.DefColType.COL_VCHAR, m_strTimeZoneKeyName, Common.GetLength(m_strTimeZoneKeyName),
                "C_TimeZone", UDBClient.DefColType.COL_VCHAR, mks.szTimeZone, Common.GetLength(mks.szTimeZone));

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("CSetMobileKeyDlg::UpdateDBMobileKeyRegAdmin() Write Fail!");
            }

            return retVal;
        }

        private void RequestStatus()
        {
            //상태정보도 요청
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_STATUS;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = 0;
            ph.Param2 = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            txtStatus.Text = "";
        }

        private void cbbCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (CountriesItem item in m_contryCodes.country)
            {
                if (cbbCountries.Text.Trim().ToUpper() == item.name.Trim().ToUpper())
                {
                    txtCountryCode.Text = item.phoneCode.Trim();
                }
            }


        }

        private void InitData()
        {
            txtCountryCode.Text = "";
            txtEmail.Text = "";
            txtName.Text = "";
            txtPassword.Text = "";
            txtPhone.Text = "";
            txtSecurityKey.Text = _CLIENT_SECRET;
            txtServerDns.Text = "";

        }



        private void SetMobileKeyFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

    }
}

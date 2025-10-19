// SetMobileKeyDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMobileKeyDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#include <Iphlpapi.h>
#pragma comment(lib, "iphlpapi.lib")

#include "SetMKeyRenewalListDlg.h"

/////////////////////////////////////////////////////////////////////////////
// CSetMobileKeyDlg dialog


CSetMobileKeyDlg::CSetMobileKeyDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMobileKeyDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMobileKeyDlg)
	m_CountryCode = _T("");
	m_EMail = _T("");
	m_Name = _T("");
	m_Password = _T("");
	m_Phone = _T("");
	m_ServerDNS = _T("");
	m_SiteCode = _T("");
	m_Secret = _T("");
	//}}AFX_DATA_INIT

	memset(&d_serverdns, 0x00, sizeof(d_serverdns));
	memset(&d_clientID, 0x00, sizeof(d_clientID));
	memset(&d_secret, 0x00, sizeof(d_clientID));
	memset(&d_email, 0x00, sizeof(d_email));
//	memset(&d_username, 0x00, sizeof(d_username));
	memset(&d_password, 0x00, sizeof(d_password));
	memset(&d_countrycode, 0x00, sizeof(d_countrycode));
	memset(&d_phone, 0x00, sizeof(d_phone));
//	memset(&d_servername, 0x00, sizeof(d_servername));
	memset(&d_macaddr, 0x00, sizeof(d_macaddr));

}


void CSetMobileKeyDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMobileKeyDlg)
	DDX_Control(pDX, IDC_CB_TIMEZONE, m_cbTimeZone);
	DDX_Text(pDX, IDC_ED_COUNTRY_CODE, m_CountryCode);
	DDX_Text(pDX, IDC_ED_EMAIL, m_EMail);
	DDX_Text(pDX, IDC_ED_NAME, m_Name);
	DDX_Text(pDX, IDC_ED_PASSWORD, m_Password);
	DDX_Text(pDX, IDC_ED_PHONE, m_Phone);
	DDX_Text(pDX, IDC_ED_SERVER_DNS, m_ServerDNS);
	DDX_Text(pDX, IDC_ED_SITECODE, m_SiteCode);
	DDX_Text(pDX, IDC_ED_SECRET, m_Secret);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMobileKeyDlg, CDialog)
	//{{AFX_MSG_MAP(CSetMobileKeyDlg)
	ON_BN_CLICKED(IDC_BTN_REQ, OnBtnReq)
	ON_WM_DESTROY()
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_BTN_CLOSE, OnBtnClose)
	ON_BN_CLICKED(IDC_BTN_UNREGIST, OnBtnUnregist)
	ON_BN_CLICKED(IDC_BTN_RETRY, OnBtnRetry)
	ON_CBN_SELCHANGE(IDC_CB_TIMEZONE, OnSelchangeCbTimezone)
	ON_BN_CLICKED(IDC_BTN_RENEWAL_LIST, OnBtnRenewalList)
	ON_BN_CLICKED(IDC_BTN_MOD, OnBtnMod)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMobileKeyDlg message handlers

void CSetMobileKeyDlg::OnBtnReq() 
{
	// TODO: Add your control notification handler code here

	l_tzBias = 4;
	l_tzIndex = 4;
	GetAdminInfo();

	OnSelchangeCbTimezone();

	CString strDisplayName;
	m_cbTimeZone.GetWindowText(strDisplayName);
	int nFindIdx = strDisplayName.Find(")");	
	if(nFindIdx >= 0)
	{
		strDisplayName = strDisplayName.Left(nFindIdx);
		strDisplayName.Replace("(", "");
		memcpy(mks.szTimeZone, strDisplayName, sizeof(mks.szTimeZone));
	}

	if(CheckValidation() == FALSE)
	{
		return ;
	}


	UpdateDBMobileKeyRegAdmin();

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_SET_MOBILEKEY;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0; //m_TerminalID;
	ph.Param1 = 0;
	ph.Param2 = 0;
	ph.Param3[0] = 0x00; //Regist
	ph.ExtraDataLen = sizeof(MOBILE_KEY_SETUP);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&mks, sizeof(MOBILE_KEY_SETUP));
	theApp.pSocket->SendPacket(ph, &mks);

//	RequestStatus();	
}

BOOL CSetMobileKeyDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	RefreshControls();
	InitData();

	GetDataFromDB();	

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMobileKeyDlg::InitData()
{
	memset(&mks, 0x00, sizeof(mks));
//	m_ClientID = "unis";								//고정값
	m_CountryCode = "";
	m_EMail = "";
	m_Name = "";
	m_Password = "";
	m_Phone = "";
	m_Secret = "22652132BA184FBFB1F3E24CB8FC8122";	//고정값
	m_ServerDNS = "www.mobilekeyservice.com";
//	m_ServerName = "";

	UpdateData(FALSE);
}

void CSetMobileKeyDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);	
}


LRESULT CSetMobileKeyDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);


	CString strMsg;
	if(ph.Command == CMD_SET_MOBILEKEY)
	{
		if(ph.Param3[0] == 0x00)	//관리자 및 단말기 등록
		{
			if(strcmp((char *)ph.ErrorCode, "0000") == 0 || strcmp((char *)ph.ErrorCode, "") == 0)	//성공
			{		
				//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_REGISTER));
				RequestStatus();	
				GetDlgItem(IDC_ST_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_REGISTER));
			}
			else
			{
				switch(atoi((char *)ph.ErrorCode))
				{
				case ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT:
					strMsg.Format("ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT");
					break;
				case ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL:
					strMsg.Format("ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL");
					break;
				case ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL:
					strMsg.Format("ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL");
					break;
				case ACSERVER_ERROR_MOBILEKEY:
					strMsg.Format("ACSERVER_ERROR_MOBILEKEY");
					break;
				case ACSERVER_ERROR_MOBILEKEY_INIT_FAIL:
					strMsg.Format("ACSERVER_ERROR_MOBILEKEY_INIT_FAIL");
					break;
				}
				GetDlgItem(IDC_ST_MESSAGE)->SetWindowText(strMsg);
//				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_SETTING));
			}
		}
		else if(ph.Param3[0] == 0x01)	//관리자 및 단말기 삭제
		{
			if(strcmp((char *)ph.ErrorCode, "0000") == 0 || strcmp((char *)ph.ErrorCode, "") == 0)	//성공
			{
				theApp.udb.dbRecordDelete("iMobileKeyAdmin", "");
				InitData();
//				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
			}
			else
			{
//				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_REMOVE));
			}
		}
	}
	else if(ph.Command == CMD_MOBILEKEY_STATUS)
	{
		DWORD dwStatus = ph.Param3[0];

		if(dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN)
		{
			GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Not Login");
		}
// 		else if(dwStatus & STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO)
// 		{
// 			GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Not Get TerminalInfo");
// 		}
		else if(dwStatus & STATUS_MOBILE_KEY_NOT_GET_SERVERKEY)
		{
			GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Not Get ServerKey");
		}
// 		else if(dwStatus & STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY)
// 		{
// 			GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Not Make MobileKey");
// 		}	
		else
		{
			GetDlgItem(IDC_ST_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
	}

	return 0L;
}

void CSetMobileKeyDlg::OnBtnClose() 
{
	// TODO: Add your control notification handler code here

	CDialog::OnOK();
}

BYTE CSetMobileKeyDlg::UpdateDBMobileKeyRegAdmin()
{
	strcpy(d_serverdns, (char *)mks.szServerDNS);
	strcpy(d_clientID, (char *)mks.szClientID);
	strcpy(d_secret, (char *)mks.szClientSecret);
	strcpy(d_email, (char *)mks.szUserEMail);
//	strcpy(d_username, (char *)mks.szUserName);
	strcpy(d_password, (char *)mks.szUserPassword);
	strcpy(d_countrycode, (char *)mks.szCountryCode);
	strcpy(d_phone, (char *)mks.szPhoneNo);
	strcpy(d_sitecode, (char *)mks.szSiteCode);
	strcpy(d_timezone, (char *)mks.szTimeZone);

	

	BYTE retVal = theApp.udb.dbRecordDelete("iMobileKeyAdmin", "");

	retVal = theApp.udb.dbRecordWrite("iMobileKeyAdmin", 12, 
		"C_ServerDNS", COL_VCHAR, d_serverdns, strlen(d_serverdns),
		"C_ClientID", COL_VCHAR, d_clientID, strlen(d_clientID),
		"C_Secret", COL_VCHAR, d_secret, strlen(d_secret),
		"C_EMail", COL_VCHAR, d_email, strlen(d_email),
//		"C_UserName", COL_VCHAR, d_username, strlen(d_username),
		"C_Password", COL_VCHAR, d_password, strlen(d_password),
		"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode),
		"C_PhoneNo", COL_VCHAR, d_phone, strlen(d_phone),
//		"C_ServerName", COL_VCHAR, mks.szRegServerName, strlen(mks.szRegServerName),
		"C_SiteCode", COL_VCHAR, d_sitecode, strlen(d_sitecode),
//		"C_MacAddr", COL_VCHAR, mks.szMacAddress, strlen(mks.szMacAddress),
		"L_tzBias", COL_LONG, &d_tzBias, l_tzBias,
		"L_tzIndex", COL_LONG, &d_tzIndex, l_tzIndex,
		"C_tzKeyName", COL_VCHAR, d_tzKeyName, l_tzKeyName,
		"C_TimeZone", COL_VCHAR, d_timezone, strlen(d_timezone));

	if(retVal != RSP_OK)
	{
		message_output("CSetMobileKeyDlg::UpdateDBMobileKeyRegAdmin() Write Fail!");
	}

	return retVal;
}

void CSetMobileKeyDlg::OnBtnUnregist() 
{
	// TODO: Add your control notification handler code here

	GetAdminInfo();	
	
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_SET_MOBILEKEY;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0; //m_TerminalID;
	ph.Param1 = 0;
	ph.Param2 = 0;
	ph.Param3[0] = 0x02; //UnRegist
	ph.ExtraDataLen = sizeof(MOBILE_KEY_SETUP);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&mks, sizeof(MOBILE_KEY_SETUP));
	theApp.pSocket->SendPacket(ph, &mks);	

}

void CSetMobileKeyDlg::GetAdminInfo()
{	
	memset(&mks, 0x00, sizeof(mks));
	
	UpdateData(TRUE);

	m_SiteCode.MakeUpper();
	
	memcpy(&mks.szServerDNS, m_ServerDNS, strlen(m_ServerDNS));
	memcpy(&mks.szClientID, "unis", strlen("unis"));
	memcpy(&mks.szClientSecret, "22652132BA184FBFB1F3E24CB8FC8122", strlen("22652132BA184FBFB1F3E24CB8FC8122"));
	memcpy(&mks.szUserEMail, m_EMail, m_EMail.GetLength());
	memcpy(&mks.szCountryCode, m_CountryCode, m_CountryCode.GetLength());
	memcpy(&mks.szPhoneNo, m_Phone, m_Phone.GetLength());
//	memcpy(&mks.szUserName, m_Name, m_Name.GetLength());
	memcpy(&mks.szUserPassword, m_Password, m_Password.GetLength());
	memcpy(&mks.szSiteCode, m_SiteCode, m_SiteCode.GetLength());	

}

void CSetMobileKeyDlg::GetDataFromDB()
{
#if 1
// 	d_tzBias = 0xFFFFFFFF;
// 	d_tzIndex = 0xFFFFFFFF;
	memset(d_tzKeyName, 0x00, sizeof(d_tzKeyName));
	
	BYTE retVal = theApp.udb.dbRecordRead("iMobileKeyAdmin", 12, "",
		"C_ServerDNS", COL_VCHAR, d_serverdns, sizeof(d_serverdns), &l_serverdns,
		"C_ClientID", COL_VCHAR, d_clientID, sizeof(d_clientID), &l_clientID,
		"C_Secret", COL_VCHAR, d_secret, sizeof(d_secret), &l_secret,
		"C_EMail", COL_VCHAR, d_email, sizeof(d_email), &l_email,
//		"C_UserName", COL_VCHAR, d_username, sizeof(d_username), &l_username,
		"C_Password", COL_VCHAR, d_password, sizeof(d_password), &l_password,
		"C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,
		"C_PhoneNo", COL_VCHAR, d_phone, sizeof(d_phone), &l_phone,
//		"C_ServerName", COL_VCHAR, d_servername, sizeof(d_servername), &l_servername,
//		"C_MacAddr", COL_VCHAR, d_macaddr, sizeof(d_macaddr), &l_macaddr,
		"L_tzBias", COL_LONG, &d_tzBias, sizeof d_tzBias, &l_tzBias,
		"L_tzIndex", COL_LONG, &d_tzIndex, sizeof d_tzIndex, &l_tzIndex,
		"C_tzKeyName", COL_VCHAR, d_tzKeyName, sizeof d_tzKeyName, &l_tzKeyName,
		"C_SiteCode", COL_VCHAR, d_sitecode, sizeof(d_sitecode), &l_sitecode,
		"C_TimeZone", COL_VCHAR, d_timezone, sizeof(d_timezone), &l_timezone);
	
	if(retVal == RSP_OK)
	{
//		OnSelchangeCbTimezone();

		m_ServerDNS = d_serverdns;
//		m_Secret = d_secret;
		m_EMail = d_email;
//		m_Name = d_username;
		m_Password = d_password;
		m_CountryCode = d_countrycode;
		m_Phone = d_phone;
//		m_ServerName = d_servername;
		m_SiteCode = d_sitecode;	

//		m_TimeZone = d_tzIndex;
		m_cbTimeZone.SetCurSel(d_tzIndex);		

		TimeZoneInfo tzi; memset(&tzi, 0, sizeof(TimeZoneInfo));
		//if(m_objTzi.FindTimeZoneFromIndex(d_tzIndex, d_tzBias, tzi) == TRUE)
		if(m_objTzi.FindTimeZoneFromKeyName(d_tzKeyName, d_tzBias, tzi) == TRUE)
		{
			int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
			m_cbTimeZone.SetCurSel(nItem);
			m_tziNative = tzi.TziNative();
		}
		else
		{
			if(m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
			{
				int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
				m_cbTimeZone.SetCurSel(nItem);
				m_tziNative = tzi.TziNative();
			}
		}
	}
	else if(retVal == RSP_ERROR)
	{
		message_output("IMobileKeyAdmin Read Fail");
	}	


	UpdateData(FALSE);

 	if(retVal == RSP_OK && strlen(d_serverdns) > 0)	//저장된 정보가 있을경우 연결상태값 가져옴
 	{	
		RequestStatus();
 		//OnBtnRetry();
 	}

	
#else
	
#ifdef _DEBUG
	m_ServerDNS = "www.mobilekeyservice.com";
	//m_ServerDNS = "192.168.1.31";
//	m_ClientID = "unis";
	m_Secret = "22652132BA184FBFB1F3E24CB8FC8122";
	m_EMail = "hsee11@nate.com";
	m_Password = "1111";
	m_CountryCode = "82";
	m_Phone = "01026538988";
	m_ServerName = "hwang";
	m_Name = "황덕하";
	m_SiteCode = "AEF37G";
#endif	//_DEBUG
	
	
#endif
	
}


void CSetMobileKeyDlg::RefreshControls()
{
// 	int ret;
// 	CALID calid;
// 	DWORD value;
// 	GetLocaleInfo(LOCALE_USER_DEFAULT,
// 				  LOCALE_ICALENDARTYPE | LOCALE_RETURN_NUMBER,
// 				  (LPTSTR)&value,
// 				  sizeof(value) / sizeof(char));
// 
// 	calid = value;
// 	LOCALESIGNATURE LocSig;
// 	GetLocaleInfo(LOCALE_USER_DEFAULT,
// 				 LOCALE_FONTSIGNATURE,
// 				 (LPSTR)&LocSig,
// 				 sizeof(LocSig) / sizeof(char));


	this->SetWindowText(theApp.multiLang->GetTextItem(TDS_MOBILEKEY_SET_MANAGER));

	GetDlgItem(IDC_ST_SERVER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY_SERVER_DNS));	
	GetDlgItem(IDC_ST_SECRETKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY_SECRET_KEY));
	GetDlgItem(IDC_ST_EMAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EMAIL));
	CString str;
	str.Format(_T("%s / %s"), theApp.multiLang->GetTextItem(TDC_COUNTRY_CODE), theApp.multiLang->GetTextItem(TDC_MOBILE_NUMBER));
	GetDlgItem(IDC_ST_ETC)->SetWindowText(str);

	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_PASSWORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));

	GetDlgItem(IDC_ST_SITECODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MKEY_SITECODE));
//	GetDlgItem(IDC_ST_SERVER_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINALNAME));
//	GetDlgItem(IDC_ST_MAC_ADDRESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MACADDR));
	GetDlgItem(IDC_ST_TIMEZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIMEZONE));

	GetDlgItem(IDC_BTN_REQ)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BTN_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_STATUS));
	GetDlgItem(IDC_BTN_RETRY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONNECTION_RETRY));
	GetDlgItem(IDC_BTN_RENEWAL_LIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RENEWAL_LIST));

	m_ServerDNS = "www.mobilekeyservice.com";
	GetDlgItem(IDC_ED_SERVER_DNS)->EnableWindow(FALSE);
	GetDlgItem(IDC_ED_SECRET)->EnableWindow(FALSE);

	((CEdit *)GetDlgItem(IDC_ED_SERVER_DNS))->SetLimitText(ACDB_MAX_DNS_NAME_LEN);
	((CEdit *)GetDlgItem(IDC_ED_SECRET))->SetLimitText(ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN);
	((CEdit *)GetDlgItem(IDC_ED_EMAIL))->SetLimitText(ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN);
//	((CEdit *)GetDlgItem(IDC_ED_NAME))->SetLimitText(ACDB_MAX_MOBILEKEY_USER_NAME_LEN);
	((CEdit *)GetDlgItem(IDC_ED_PASSWORD))->SetLimitText(ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN);
	((CEdit *)GetDlgItem(IDC_ED_SITECODE))->SetLimitText(SIZE_SITECODE);
	((CEdit *)GetDlgItem(IDC_ED_COUNTRY_CODE))->SetLimitText(SIZE_COUNTRYCODE);
	((CEdit *)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_MOBILEPHONE);
//	((CEdit *)GetDlgItem(IDC_ED_SERVER_NAME))->SetLimitText(13);


	//버튼 숨김
	GetDlgItem(IDC_BTN_UNREGIST)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_BTN_MOD)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_MAC_ADDRESS)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_CB_MAC)->ShowWindow(SW_HIDE);


	m_objTzi.SetTimeZoneToCombo(GetDlgItem(IDC_CB_TIMEZONE));

	m_cbTimeZone.SetCurSel(0);
		
	TimeZoneInfo tzi;
	if(m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
	{
		int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
		m_cbTimeZone.SetCurSel(nItem);
		m_tziNative = tzi.TziNative();
	}
	else
	{
		m_cbTimeZone.SetCurSel(0);
		m_tziNative = tzi.TziNative();
	}
}

void CSetMobileKeyDlg::OnBtnRetry() 
{
	// TODO: Add your control notification handler code here

	l_tzBias = 4;
	l_tzIndex = 4;
	GetAdminInfo();

	OnSelchangeCbTimezone();
	
	CString strDisplayName;
	m_cbTimeZone.GetWindowText(strDisplayName);
	int nFindIdx = strDisplayName.Find(")");	
	if(nFindIdx >= 0)
	{
		strDisplayName = strDisplayName.Left(nFindIdx);
		strDisplayName.Replace("(", "");
		
		memcpy(&mks.szTimeZone, strDisplayName, strDisplayName.GetLength());
		
	}

	if(UpdateDBMobileKeyRegAdmin() == RSP_OK)
	{	
		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof(PACKET_HEADER));
		ph.Start = START_MARK;
		ph.Command = CMD_MOBILEKEY_STATUS;
		ph.ClientID = sc.cid;
		ph.TerminalID = 0; //m_TerminalID;
		ph.Param1 = 0;
		ph.Param2 = 0;	
		ph.ExtraDataLen = 0;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = 0;	
		theApp.pSocket->SendPacket(ph);		
		
		GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("");
	}
}

BOOL CSetMobileKeyDlg::CheckValidation()
{
	
	if(strlen((char *)mks.szServerDNS) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SERVER_URL));
		GetDlgItem(IDC_ED_SERVER_DNS)->SetFocus();
		return FALSE;
	}

	if(strncmp("http", (char *)mks.szServerDNS, 4) == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_WRONG_DOMAIN));
		return FALSE;
	}

// 	if(strlen(mks.szClientID) <= 0)
// 	{
// 		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CLIENT_ID)));
// 		GetDlgItem(IDC_ED_CLIENT_ID)->SetFocus();
// 		return FALSE;
// 	}

	if(strlen((char *)mks.szClientSecret) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SECRET_ID));
		GetDlgItem(IDC_ED_SECRET_KEY)->SetFocus();
		return FALSE;
	}

	if(strlen((char *)mks.szUserEMail) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_EMAIL));
		GetDlgItem(IDC_ED_EMAIL)->SetFocus();
		return FALSE;
	}
	if( m_EMail.Find("@") < 0 )
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_EMAIL));
		GetDlgItem(IDC_ED_EMAIL)->SetFocus();
		return FALSE;
	}

	if(strlen((char *)mks.szCountryCode) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_COUNTRY_CODE));
		GetDlgItem(IDC_ED_COUNTRY_CODE)->SetFocus();
		return FALSE;
	}

	if(strlen((char *)mks.szPhoneNo) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PHONE_NUMBER));
		GetDlgItem(IDC_ED_PHONE)->SetFocus();
		return FALSE;
	}

// 	if(strlen((char *)mks.szUserName) <= 0)
// 	{
// 		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
// 		GetDlgItem(IDC_ED_NAME)->SetFocus();
// 		return FALSE;
// 	}

	if(strlen((char *)mks.szUserPassword) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
		GetDlgItem(IDC_ED_PASSWORD)->SetFocus();
		return FALSE;
	}

	
	if(strlen((char *)mks.szSiteCode) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SITE_CODE));
		GetDlgItem(IDC_ED_SITECODE)->SetFocus();
		return FALSE;
	}
	

	if(strlen((char *)mks.szTimeZone) <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_TIMEZONE));		
		return FALSE;
	}
	
	
// 	if(strlen(mks.szRegServerName) <= 0)
// 	{
// 		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SERVER_NAME));
// 		GetDlgItem(IDC_ED_SERVER_NAME)->SetFocus();
// 		return FALSE;
// 	}
// 
// 	if(strlen(mks.szMacAddress) <= 0)
// 	{ 
// 		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_MACADDRESS));
// 		GetDlgItem(IDC_CB_MAC)->SetFocus();
// 		return FALSE;
// 	}

	return TRUE;
}

void CSetMobileKeyDlg::OnSelchangeCbTimezone() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	CString strDisplayName;
	TimeZoneInfo tziNative; memset(&tziNative, 0, sizeof(TimeZoneInfo));
	m_cbTimeZone.GetWindowText(strDisplayName);
	if(m_objTzi.FindTimeZoneFromDisplayName(strDisplayName.GetBuffer(0), tziNative) == TRUE)
	{
		m_tziNative = tziNative.TziNative();
		d_tzBias = tziNative.tzi.Bias;
		d_tzIndex = tziNative.index;
		l_tzKeyName = sprintf(d_tzKeyName, tziNative.szName);
	}
	else 
	{
		if(m_objTzi.GetCurrentTimeZone(tziNative) == TRUE)
		{
			d_tzBias = tziNative.tzi.Bias;
			d_tzIndex = tziNative.index;
			l_tzKeyName = sprintf(d_tzKeyName, tziNative.szName);
		}
	}
	
// 	int nFindIdx = strDisplayName.Find(")");	
// 	if(nFindIdx >= 0)
// 	{
// 		strDisplayName = strDisplayName.Left(nFindIdx);
// 		strDisplayName.Replace("(", "");
// 		strcpy(d_tzKeyName, strDisplayName);
// 		l_tzKeyName = strlen(d_tzKeyName);
// 		
// 		strcpy(mks.szTimeZone, d_tzKeyName);
// 	}	

}

void CSetMobileKeyDlg::OnBtnRenewalList() 
{
	// TODO: Add your control notification handler code here
	

	//원인은 알 수 없으나 CMD_MOBILEKEY_AUTORENEW_LIST 를 ExtraData 싣어서 보내면 죽는 현상으로
	// 우선 부모다이얼로그의 SocketReceive 이벤트 수신 해제시킴.
	
//	theApp.pSocket->UnRegisterWnd(this->m_hWnd);	
	CSetMKeyRenewalListDlg dlg;
	dlg.DoModal();
//	theApp.pSocket->RegisterWnd(this->m_hWnd);	
}

void CSetMobileKeyDlg::OnBtnMod() 
{
	// TODO: Add your control notification handler code here
	GetAdminInfo();	
	
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_SET_MOBILEKEY;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0; //m_TerminalID;
	ph.Param1 = 0;
	ph.Param2 = 0;
	ph.Param3[0] = 0x01; //Modify
	ph.ExtraDataLen = sizeof(MOBILE_KEY_SETUP);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&mks, sizeof(MOBILE_KEY_SETUP));
	theApp.pSocket->SendPacket(ph, &mks);	
}

void CSetMobileKeyDlg::RequestStatus()
{
	//상태정보도 요청
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_MOBILEKEY_STATUS;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0; //m_TerminalID;
	ph.Param1 = 0;
	ph.Param2 = 0;	
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;	
	theApp.pSocket->SendPacket(ph);		
	
	GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("");
}

BOOL CSetMobileKeyDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_ESCAPE || pMsg->wParam == VK_RETURN)
		{
			return TRUE;
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}

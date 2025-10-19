// MobileKeyBatchDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MobileKeyBatchDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyBatchDlg dialog


CMobileKeyBatchDlg::CMobileKeyBatchDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMobileKeyBatchDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMobileKeyBatchDlg)
	m_dtStart = COleDateTime::GetCurrentTime();
	//}}AFX_DATA_INIT
}


void CMobileKeyBatchDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMobileKeyBatchDlg)
	DDX_Control(pDX, IDC_DT_START, m_odtStart);
	DDX_Control(pDX, IDC_LIST_USER, m_lcUser);
	DDX_DateTimeCtrl(pDX, IDC_DT_START, m_dtStart);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMobileKeyBatchDlg, CDialog)
	//{{AFX_MSG_MAP(CMobileKeyBatchDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_BTN_SEARCH, OnBtnSearch)
	ON_BN_CLICKED(IDC_RD_LIMIT_1MONTH, OnRdLimit1month)
	ON_BN_CLICKED(IDC_RD_NEW_IMKEY, OnRdNewImkey)
	ON_BN_CLICKED(IDC_BTN_ALLAPPLY, OnBtnAllapply)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyBatchDlg message handlers

BOOL CMobileKeyBatchDlg::PreTranslateMessage(MSG* pMsg) 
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

BOOL CMobileKeyBatchDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	RefreshControls();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CMobileKeyBatchDlg::RefreshControls()
{	
//	SetWindowText(theApp.multiLang->GetTextItem(TDS_RENEWAL_LIST));	
	
	m_lcUser.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);	
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_MARK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT);
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_ID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_UNIQUE, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);	
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_COUNTRYCODE, theApp.multiLang->GetTextItem(TDC_COUNTRY_CODE), LVCFMT_CENTER);
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_PHONE, theApp.multiLang->GetTextItem(TDS_PHONE), LVCFMT_CENTER);	
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_PERIOD, theApp.multiLang->GetTextItem(TDS_PERIOD), LVCFMT_CENTER);
	m_lcUser.InsertColumn(IDX_MKEY_BATCH_STATUS, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER);

	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_MARK, 25);
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_ID, 80);
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_NAME, 100);
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_UNIQUE, 100);	
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_COUNTRYCODE, 100);
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_PHONE, 100);	
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_PERIOD, 200);
	m_lcUser.SetColumnWidth(IDX_MKEY_BATCH_STATUS, 100);
	
	((CButton *)GetDlgItem(IDC_RD_LIMIT_1MONTH))->SetCheck(1);
	((CButton *)GetDlgItem(IDC_RD_NEW_IMKEY))->SetCheck(0);

	GetDlgItem(IDC_RD_LIMIT_1MONTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MKEY_LIMIT_1MONTH));
	GetDlgItem(IDC_RD_NEW_IMKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MKEY_NOT_ISSUED));
	GetDlgItem(IDC_BTN_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_GB_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONDITION_SETTING));
	GetDlgItem(IDC_ED_LIMITDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MKEY_UPDATE_1YEAR));
	GetDlgItem(IDC_BTN_ALLAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));

	m_odtStart.SetFormat("yyyy-MM-dd HH:mm");
	m_dtStart = COleDateTime::GetCurrentTime();	
	m_dtStart.SetDateTime( m_dtStart.GetYear(), m_dtStart.GetMonth(), m_dtStart.GetDay(), m_dtStart.GetHour(), 0, 0);
	UpdateData(FALSE);
}

void CMobileKeyBatchDlg::OnBtnSearch() 
{
	// TODO: Add your control notification handler code here
	
	m_lcUser.DeleteAllItems();

	UpdateData(TRUE);

	long d_authvalue;									long l_authvalue;
	long d_id;											long l_id;
	char d_name[SIZE_NAME + 1];							long l_name;
	char d_unique[SIZE_UNIQUEID + 1];					long l_unique;
	char d_countrycode[SIZE_COUNTRYCODE + 1];			long l_countrycode;
	char d_mobilephone[SIZE_MOBILEPHONE + 1];			long l_mobilephone;
	char d_imkeyperiod[12*2 + 1];						long l_imkeyperiod;

	BYTE auth_ex[2];
	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	
	long nRow = 0;
	char tFormat[30];
	char sTemp[1024];
	CString strQ, strFilter;
	strQ.Format("On (a.L_ID = b.L_UID) where a.L_Type = 0 and LEN(b.C_MobilePhone) > 0");

	//검색조건: //1달 이내
	if( ((CButton *)GetDlgItem(IDC_RD_LIMIT_1MONTH))->GetCheck() )
	{
		COleDateTime nowTime = COleDateTime::GetCurrentTime();
		COleDateTimeSpan tSpan(31, 0, 0, 0);
		nowTime += tSpan;	//한달 앞의 날짜로 설정

		CString strNowTime;
		strNowTime.Format("%04d%02d%02d%02d%02d", nowTime.GetYear(), nowTime.GetMonth(), nowTime.GetDay(),
										          nowTime.GetHour(), nowTime.GetMinute());
		
		if(theApp.udb.dbType == DB_ACCESS)
		{
			strFilter.Format(" and Mid(b.C_ImkeyPeriod, 13, 12) < '%s'", strNowTime);
			strQ += strFilter;
		}
		else if(theApp.udb.dbType == DB_MSSQL)
		{
			strFilter.Format(" and substring(b.C_ImkeyPeriod, 13, 12) < '%s'", strNowTime);
			strQ += strFilter;
		}
		else if(theApp.udb.dbType == DB_ORACLE)
		{
			strFilter.Format(" and substr(b.C_ImkeyPeriod, 13, 12) < '%s'", strNowTime);
			strQ += strFilter;
		}		
	}
	else		//신규발급 사용자
	{
		strFilter = " AND ( LEN(b.C_KeyNo) <= 0 or b.C_KeyNo is NULL )";
		strQ += strFilter;
	}

	BYTE retVal = theApp.udb.dbFetchRead("tUser a Left outer join iUserMobileKey b", 7, strQ,
		"a.L_ID", COL_LONG, &d_id, sizeof(LONG), &l_id,
		"a.C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
		"a.C_Unique", COL_VCHAR, d_unique, sizeof(d_unique), &l_unique,
		"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG), &l_authvalue,
		"b.C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,
		"b.C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone,
		"b.C_ImkeyPeriod", COL_VCHAR, d_imkeyperiod, sizeof(d_imkeyperiod), &l_imkeyperiod);				
	while(retVal == RSP_OK)
	{
		memset(&auth_ex, 0x00, sizeof(auth_ex));	
		memset(&d_name, 0x00, sizeof(d_name));
		memset(&d_unique, 0x00, sizeof(d_unique));
		memset(&d_countrycode, 0x00, sizeof(d_countrycode));
		memset(&d_mobilephone, 0x00, sizeof(d_mobilephone));
	    memset(&d_imkeyperiod, 0x00, sizeof(d_imkeyperiod));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{					
			memcpy(&auth_ex, &d_authvalue, sizeof(auth_ex));
			memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));

			if(up_ex.mobilekey == FALSE)
			{
				continue;
			}
			
			m_lcUser.InsertItem(nRow, "");

			sprintf(tFormat, "%%0%dd", sc.uidCipher);
			sprintf(sTemp, tFormat, d_id);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_ID, sTemp);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_NAME, d_name);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_UNIQUE, d_unique);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_COUNTRYCODE, d_countrycode);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_PHONE, d_mobilephone);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_PERIOD, d_imkeyperiod);
			m_lcUser.SetItemText(nRow, IDX_MKEY_BATCH_STATUS, "");

			nRow++;
		}
	}

	theApp.udb.dbFetchEnd();

	CString strMsg;
	strMsg.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), nRow);
	GetDlgItem(IDC_ST_RESULT)->SetWindowText(strMsg);
}

void CMobileKeyBatchDlg::OnRdLimit1month() 
{
	// TODO: Add your control notification handler code here
	
}

void CMobileKeyBatchDlg::OnRdNewImkey() 
{
	// TODO: Add your control notification handler code here
	
}

void CMobileKeyBatchDlg::OnBtnAllapply() 
{
	// TODO: Add your control notification handler code here

	
	SEND_MOBILEKEY_TO_USER_INFO stSendMobileKeyUserInfo;
	memset(&stSendMobileKeyUserInfo, 0x00, sizeof(SEND_MOBILEKEY_TO_USER_INFO));

	COleDateTime dtStart;
	COleDateTimeSpan tSpan(365, 0, 0, 0);
	
	int nTotalCount = m_lcUser.GetItemCount();

	if(nTotalCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MKEY_NOT_RESULT));
		return ;
	}

	if(m_lcUser.GetCheckedItemCount() <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return ;	
	}


	CString strPeriod, strUid, strCountryCode, strPhone;

	strPeriod.Format("%04d%02d%02d%02d%02d", m_dtStart.GetYear(), m_dtStart.GetMonth(), m_dtStart.GetDay(),
		                                     m_dtStart.GetHour(), m_dtStart.GetMinute());

	for(int i = 0; i < nTotalCount; i++)
	{
		if(m_lcUser.GetCheck(i))
		{
			
			strUid = m_lcUser.GetItemText(i, IDX_MKEY_BATCH_ID);
			strCountryCode = m_lcUser.GetItemText(i, IDX_MKEY_BATCH_COUNTRYCODE);
			strPhone = m_lcUser.GetItemText(i, IDX_MKEY_BATCH_PHONE);

			stSendMobileKeyUserInfo.nType = 1;	//일반키 (고정)
			strcpy(stSendMobileKeyUserInfo.szCountryCode, strCountryCode);	//국가코드			
			strcpy(stSendMobileKeyUserInfo.szPhoneNo, strPhone);			//전화번호
			sprintf(stSendMobileKeyUserInfo.szUserid, "%d", atoi(strUid));	//사용자 ID
			
			//기간
			sprintf(stSendMobileKeyUserInfo.szStartDay, "%s", strPeriod.Mid(0, 12));

			dtStart.SetDateTime( atoi(strPeriod.Mid(0, 4)), atoi(strPeriod.Mid(4, 2)), atoi(strPeriod.Mid(6, 2)), 
				                 atoi(strPeriod.Mid(8, 2)), atoi(strPeriod.Mid(10, 2)), 0);
			
			dtStart += tSpan;
			sprintf(stSendMobileKeyUserInfo.szEndDay, "%04d%02d%02d%02d%02d", dtStart.GetYear(), dtStart.GetMonth(), dtStart.GetDay(), dtStart.GetHour(), dtStart.GetMinute());

			SendImkeyNowIssue(stSendMobileKeyUserInfo, i);
		}
	}
}

void CMobileKeyBatchDlg::SendImkeyNowIssue(SEND_MOBILEKEY_TO_USER_INFO stSendMobileKeyUserInfo, long nRow)
{
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;	
	ph.Command = CMD_MOBILEKEY_NOWISSUE;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0; //m_TerminalID;
	ph.Param1 = nRow;	//현재 Row 인덱스값
	ph.Param2 = 0;	
	ph.ExtraDataLen = sizeof(SEND_MOBILEKEY_TO_USER_INFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);	
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&stSendMobileKeyUserInfo, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, (BYTE*)&stSendMobileKeyUserInfo);	
}


LRESULT CMobileKeyBatchDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;
	
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);


	if(ph.Command == CMD_MOBILEKEY_NOWISSUE)
	{
		CString strResult;
		strResult = GetMkeyErrorCode(ph.Param2);

		m_lcUser.SetItemText(ph.Param1, IDX_MKEY_BATCH_STATUS, strResult);
	}

	return 0L;
}

void CMobileKeyBatchDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
}

HBRUSH CMobileKeyBatchDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


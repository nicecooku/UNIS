// AccessTypeTab_MOBILEKEY.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "AccessTypeTab_MOBILEKEY.h"

#include "InfoEmployeDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_MOBILEKEY dialog


CAccessTypeTab_MOBILEKEY::CAccessTypeTab_MOBILEKEY(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTypeTab_MOBILEKEY::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTypeTab_MOBILEKEY)
	m_countrycode = _T("");
	m_mobilephone = _T("");
	m_dtStart = COleDateTime::GetCurrentTime();
	m_dtEnd = COleDateTime::GetCurrentTime();
	m_IsNowIssue = FALSE;
	//}}AFX_DATA_INIT
}


void CAccessTypeTab_MOBILEKEY::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTypeTab_MOBILEKEY)
	DDX_Control(pDX, IDC_DATETIMEPICKER2, m_dtcEnd);
	DDX_Control(pDX, IDC_DATETIMEPICKER1, m_dtcStart);
	DDX_Text(pDX, IDC_ED_COUNTRY_CODE, m_countrycode);
	DDX_Text(pDX, IDC_ED_MOBILE_PHONE, m_mobilephone);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER1, m_dtStart);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER2, m_dtEnd);
	DDX_Check(pDX, IDC_CH_NOWISSUE, m_IsNowIssue);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTypeTab_MOBILEKEY, CDialog)
	//{{AFX_MSG_MAP(CAccessTypeTab_MOBILEKEY)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_RD_ONCE, OnRdOnce)
	ON_BN_CLICKED(IDC_RD_PERIOD, OnRdPeriod)
	ON_BN_CLICKED(IDC_BTN_DISCARD, OnBtnDiscard)
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_MOBILEKEY message handlers

BOOL CAccessTypeTab_MOBILEKEY::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	pDlg = (CInfoEmployeDlg *)GetParent()->GetParent();
	RefreshControls();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTypeTab_MOBILEKEY::RefreshControls()
{
	((CButton *)GetDlgItem(IDC_RD_ONCE))->SetCheck(FALSE);
	((CButton *)GetDlgItem(IDC_RD_PERIOD))->SetCheck(TRUE);

	GetDlgItem(IDC_ST_COUNTRY_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_COUNTRY_CODE));
	GetDlgItem(IDC_ST_MOBILE_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILE_NUMBER));
	GetDlgItem(IDC_BTN_DISCARD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DISCARD));

	((CEdit *)GetDlgItem(IDC_ED_COUNTRY_CODE))->SetLimitText(SIZE_COUNTRYCODE);
	((CEdit *)GetDlgItem(IDC_ED_MOBILE_PHONE))->SetLimitText(SIZE_MOBILEPHONE);

	m_dtcStart.EnableWindow(FALSE);
	m_dtcEnd.EnableWindow(FALSE);

	m_dtcStart.SetFormat("yyyy-MM-dd HH:mm");
	m_dtcEnd.SetFormat("yyyy-MM-dd HH:mm");

	m_dtStart = COleDateTime::GetCurrentTime();	
	
	COleDateTime oneYearTime;
	oneYearTime.SetDateTime(m_dtStart.GetYear(), m_dtStart.GetMonth(),m_dtStart.GetDay(), m_dtStart.GetHour(), m_dtStart.GetMinute(), m_dtStart.GetSecond());
	oneYearTime += COleDateTimeSpan(366, 0, 0, 0);
	
	//	m_dtcEnd.SetTime(oneYearTime);	
	
	m_dtEnd = oneYearTime;

	//일시적으로 숨김 : 
	GetDlgItem(IDC_RD_ONCE)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_RD_PERIOD)->ShowWindow(SW_HIDE);

	UpdateData(FALSE);
}

void CAccessTypeTab_MOBILEKEY::SetDataToView()
{
	UpdateData(TRUE);

	CString strDate;
//	if( ((CInfoEmployeDlg *)pDlg)->d_mobile_keytype)
//	{

		//UUID가 있으면(이미 키를 발급받았으면) 폐기전까지는 재발급 안되도록 함.		

		
		if( ((CInfoEmployeDlg *)pDlg)->m_IsMobileKey == TRUE)
		{
			if( ((CInfoEmployeDlg *)pDlg)->d_uuid == NULL || strlen((char *)((CInfoEmployeDlg *)pDlg)->d_uuid) <= 0 )
			{
				m_dtcStart.EnableWindow(TRUE);
				m_dtcEnd.EnableWindow(FALSE);					
				GetDlgItem(IDC_ED_COUNTRY_CODE)->EnableWindow(TRUE);
				GetDlgItem(IDC_ED_MOBILE_PHONE)->EnableWindow(TRUE);				
				GetDlgItem(IDC_CH_NOWISSUE)->EnableWindow(TRUE);
			}
			else
			{
				m_dtcStart.EnableWindow(FALSE);
				m_dtcEnd.EnableWindow(FALSE);
				GetDlgItem(IDC_ED_COUNTRY_CODE)->EnableWindow(FALSE);
				GetDlgItem(IDC_ED_MOBILE_PHONE)->EnableWindow(FALSE);
				GetDlgItem(IDC_CH_NOWISSUE)->EnableWindow(FALSE);
			}
		}
		else
		{
			m_dtcStart.EnableWindow(TRUE);
			m_dtcEnd.EnableWindow(FALSE);					
			GetDlgItem(IDC_ED_COUNTRY_CODE)->EnableWindow(TRUE);
			GetDlgItem(IDC_ED_MOBILE_PHONE)->EnableWindow(TRUE);
			GetDlgItem(IDC_CH_NOWISSUE)->EnableWindow(TRUE);
		}

		//추후 발급여부 정보 저장
		m_IsNowIssue = ((CInfoEmployeDlg *)pDlg)->d_nowissue;	
	
		((CButton *)GetDlgItem(IDC_RD_ONCE))->SetCheck(FALSE);
		((CButton *)GetDlgItem(IDC_RD_PERIOD))->SetCheck(TRUE);	

		strDate.Format("%s", ((CInfoEmployeDlg *)pDlg)->d_imkeyperiod);
		
		if(strDate.GetLength() == 24)
		{
			m_dtStart = COleDateTime(atol(strDate.Mid(0, 4)), atol(strDate.Mid(4, 2)), atol(strDate.Mid(6, 2)), atol(strDate.Mid(8, 2)), atol(strDate.Mid(10, 2)), 0);
			m_dtEnd.SetDateTime(atol(strDate.Mid(12, 4)), atol(strDate.Mid(16, 2)), atol(strDate.Mid(18, 2)), atol(strDate.Mid(20, 2)), atol(strDate.Mid(22, 2)), 0);
		}
		else
		{
			m_dtStart = COleDateTime::GetCurrentTime();

			COleDateTime oneYearTime;
			oneYearTime.SetDateTime(m_dtStart.GetYear(), m_dtStart.GetMonth(),m_dtStart.GetDay(), m_dtStart.GetHour(), m_dtStart.GetMinute(), m_dtStart.GetSecond());
			oneYearTime += COleDateTimeSpan(366, 0, 0, 0);
			
			m_dtEnd.SetDateTime(oneYearTime.GetYear(), oneYearTime.GetMonth(), oneYearTime.GetDay(), oneYearTime.GetHour(), oneYearTime.GetMinute(), oneYearTime.GetSecond());
		}
//	}
// 	else
// 	{
// 		((CButton *)GetDlgItem(IDC_RD_ONCE))->SetCheck(TRUE);
// 		((CButton *)GetDlgItem(IDC_RD_PERIOD))->SetCheck(FALSE);
// 		m_dtcStart.EnableWindow(FALSE);
// 		m_dtcEnd.EnableWindow(FALSE);	
// 		
// 		if(strDate.GetLength() == 24)
// 		{
// 			m_dtStart = COleDateTime(atol(strDate.Mid(0, 4)), atol(strDate.Mid(4, 2)), atol(strDate.Mid(6, 2)), atol(strDate.Mid(8, 2)), atol(strDate.Mid(10, 2)), 0);
// 			m_dtEnd.SetDateTime(atol(strDate.Mid(12, 4)), atol(strDate.Mid(16, 2)), atol(strDate.Mid(18, 2)), atol(strDate.Mid(20, 2)), atol(strDate.Mid(22, 2)), 0);
// 		}
// 		else
// 		{
// 			m_dtEnd.SetDateTime(m_dtStart.GetYear(), m_dtStart.GetMonth(), m_dtStart.GetDay(), m_dtStart.GetHour(), m_dtStart.GetMinute(), m_dtStart.GetSecond());
// 		}
// 	}
	
	m_mobilephone = ((CInfoEmployeDlg *)pDlg)->d_mobilephone;
	m_countrycode = ((CInfoEmployeDlg *)pDlg)->d_countrycode;
	

	UpdateData(FALSE);
}

void CAccessTypeTab_MOBILEKEY::GetDataFromView()
{
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_RD_ONCE))->GetCheck() )
	{
		((CInfoEmployeDlg *)pDlg)->d_mobile_keytype = 0;
	}
	else
	{
		((CInfoEmployeDlg *)pDlg)->d_mobile_keytype = 1;
	}	
	
	((CInfoEmployeDlg *)pDlg)->l_mobilephone = sprintf(((CInfoEmployeDlg *)pDlg)->d_mobilephone, m_mobilephone);
	((CInfoEmployeDlg *)pDlg)->l_countrycode = sprintf(((CInfoEmployeDlg *)pDlg)->d_countrycode, m_countrycode);

	sprintf(((CInfoEmployeDlg *)pDlg)->d_imkeyperiod, "%04d%02d%02d%02d%02d%04d%02d%02d%02d%02d", 
		m_dtStart.GetYear(), m_dtStart.GetMonth(), m_dtStart.GetDay(), m_dtStart.GetHour(), m_dtStart.GetMinute(),
		m_dtEnd.GetYear(), m_dtEnd.GetMonth(), m_dtEnd.GetDay(), m_dtEnd.GetHour(), m_dtEnd.GetMinute());

	((CInfoEmployeDlg *)pDlg)->d_nowissue = m_IsNowIssue;
	
}

HBRUSH CAccessTypeTab_MOBILEKEY::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CAccessTypeTab_MOBILEKEY::OnRdOnce() 
{
	// TODO: Add your control notification handler code here
//	m_dtcStart.EnableWindow(FALSE);
//	m_dtcEnd.EnableWindow(FALSE);
	
	((CInfoEmployeDlg *)pDlg)->d_mobile_keytype = 0;	
}

void CAccessTypeTab_MOBILEKEY::OnRdPeriod() 
{
	// TODO: Add your control notification handler code here
//	m_dtcStart.EnableWindow(TRUE);
//	m_dtcEnd.EnableWindow(TRUE);
	
	((CInfoEmployeDlg *)pDlg)->d_mobile_keytype = 1;	
}

void CAccessTypeTab_MOBILEKEY::Initialize()
{
	m_dtStart = COleDateTime::GetCurrentTime();
	
	COleDateTime oneYearTime;
	oneYearTime.SetDateTime(m_dtStart.GetYear(), m_dtStart.GetMonth(),m_dtStart.GetDay(), m_dtStart.GetHour(), m_dtStart.GetMinute(), m_dtStart.GetSecond());
	oneYearTime += COleDateTimeSpan(366, 0, 0, 0);
	
//	m_dtcEnd.SetTime(oneYearTime);	

	m_dtEnd = oneYearTime;

	UpdateData(FALSE);
}

void CAccessTypeTab_MOBILEKEY::OnBtnDiscard() 
{
	// TODO: Add your control notification handler code here
	
	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MOBILEKEY_DISCARD), MB_OKCANCEL) == IDOK)
	{
		long nUid = ((CInfoEmployeDlg *)pDlg)->d_id;
		CString strQ;
		//char d_keyno[18 + 1] = {0,};				long l_keyno;

		BYTE d_uuid[SIZE_UUID];						long l_uuid;
		char keycode[SIZE_UUID*2 + 1] = {0,};	
		memset(d_uuid, 0x00, sizeof(d_uuid));
		strQ.Format("where L_UID = %d", nUid);
		BYTE retVal = theApp.udb.dbRecordRead("iUserMobileKey", 1, strQ,
			"B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);
			//"C_KeyNo", COL_VCHAR, d_keyno, sizeof(d_keyno), &l_keyno);

		if(retVal == RSP_OK && l_uuid == 16 && d_uuid != NULL)
		//if(retVal == RSP_OK && strlen(d_keyno) > 0)
		{
// 			BYTE mkey[48];
// 			memset(&mkey, 0x00, sizeof(mkey));
// 			memcpy(&mkey, d_keyno, sizeof(mkey));


			HexToStr((BYTE *)&keycode, d_uuid, SIZE_UUID);
			
			PACKET_HEADER ph;
			memset(&ph, 0x00, sizeof(PACKET_HEADER));
			ph.Start = START_MARK;
			ph.Command = CMD_MOBILEKEY_DISCARD;
			ph.ClientID = sc.cid;
			ph.TerminalID = 0; //m_TerminalID;
			ph.Param1 = nUid;		//UserID
			ph.Param2 = 0;	
			ph.ExtraDataLen = sizeof(keycode);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = 0;
			ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)keycode, ph.ExtraDataLen);
			theApp.pSocket->SendPacket(ph, &keycode);			
		}
		else	//모바일키가 없는 경우 폐기 처리 안함.
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NOT_EXIST_MOBILE_KEY));	
		}
	}
}

BOOL CAccessTypeTab_MOBILEKEY::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);

	return CDialog::DestroyWindow();
}


LRESULT CAccessTypeTab_MOBILEKEY::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	if(ph.Command == CMD_MOBILEKEY_DISCARD)
	{
		if(ph.Param2 == 0)		//폐기 처리가 정상이라면
		{
			m_dtcStart.EnableWindow(TRUE);
			m_dtcEnd.EnableWindow(FALSE);
			GetDlgItem(IDC_ED_COUNTRY_CODE)->EnableWindow(TRUE);
			GetDlgItem(IDC_ED_MOBILE_PHONE)->EnableWindow(TRUE);
			
			//KeyNo와 UUID를 삭제함
			RemoveMobileKeyInfo(ph.Param1);

			Initialize();
		}

		
//		AfxMessageBox(strMsg);

// 		CString strMsg;
// 		if(strcmp((char *)ph.ErrorCode, "0000") == 0 || strcmp((char *)ph.ErrorCode, "") == 0)	//성공
// 		{	
// 			CString strQ;
// 			BYTE d_uuid[SIZE_UUID];		memset(d_uuid, 0x00, sizeof(d_uuid));
// 			strQ.Format("where L_ID = %d", ph.Param1);
// 			BYTE retVal = theApp.udb.dbRecordUpdate("tUser", 1, strQ,
// 				"B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid));
// 						
// 			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
// 		}
// 		else
// 		{
// 			strMsg.Format("Error Code : %s", (char *)ph.ErrorCode);
// 			AfxMessageBox(strMsg);
// 		}
	}
	
	return 0L;
}

void CAccessTypeTab_MOBILEKEY::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
//	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
}

BYTE CAccessTypeTab_MOBILEKEY::RemoveMobileKeyInfo(long uid)
{
	//모바일키 정보 초기화
	m_IsNowIssue = FALSE;
	GetDlgItem(IDC_CH_NOWISSUE)->EnableWindow(TRUE);

	
	m_mobilephone = "";
	m_countrycode = "";
	strcpy( ((CInfoEmployeDlg *)pDlg)->d_mobilephone, m_mobilephone);
	strcpy( ((CInfoEmployeDlg *)pDlg)->d_countrycode, m_countrycode);
	strcpy( ((CInfoEmployeDlg *)pDlg)->d_keyno, "");

	char d_keyno[18 + 1] = {0,};
	byte d_uuid[SIZE_UUID];
	char d_mobilephone[SIZE_MOBILEPHONE + 1] = {0,};
	char d_countrycode[SIZE_COUNTRYCODE + 1] = {0,};
	memset(&d_uuid, 0x00, sizeof(d_uuid));

	char d_accessgroup[SIZE_CODE4 + 1] = {0,};			long l_accessgroup;
	char d_office[SIZE_CODE4 + 1] = {0,};				long l_office;

	CString strQ;
	strQ.Format("where u.L_ID = e.L_UID and u.L_ID = %d", uid);
	BYTE retVal = theApp.udb.dbRecordRead("tUser u, tEmploye e", 2, strQ,
		"u.C_AccessGroup", COL_VCHAR, d_accessgroup, sizeof(d_accessgroup), &l_accessgroup,
		"e.C_Office", COL_VCHAR, d_office, sizeof(d_office), &l_office);

	if(retVal == RSP_OK)
	{
// 		strQ.Format("where L_ID = %d", uid);
//  		retVal = theApp.udb.dbRecordUpdate("iUserMobileKey", strQ,
//  			"C_KeyNo", COL_VCHAR, d_keyno, strlen(d_keyno),
//  			"B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid),
//  			"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
//  			"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode));
 		strQ.Format("where L_UID = %d", uid);
		retVal = theApp.udb.dbRecordDelete("iUserMobileKey", strQ);
		if(retVal != RSP_OK)
		{
			message_output("RemoveMobileKeyInfo() Fail", uid);
		}

		((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(uid);

		BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, uid, NULL, 0);	
		InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, uid, d_accessgroup, d_office);	
	}

	UpdateData(FALSE);
	
	return retVal;
}

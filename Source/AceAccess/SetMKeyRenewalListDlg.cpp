// SetMKeyRenewalListDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMKeyRenewalListDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMKeyRenewalListDlg dialog


CSetMKeyRenewalListDlg::CSetMKeyRenewalListDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMKeyRenewalListDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMKeyRenewalListDlg)
	m_odtStart = COleDateTime::GetCurrentTime();
	m_odtEnd = COleDateTime::GetCurrentTime();
	m_IsAutoUpdate = FALSE;
	m_nAutoUpdate = -1;
	m_Manual_dtStart = COleDateTime::GetCurrentTime();
	m_Manual_dtEnd = COleDateTime::GetCurrentTime();
	
	//}}AFX_DATA_INIT

	nSelectIndex = -1;
	m_hWait = NULL;
}


void CSetMKeyRenewalListDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMKeyRenewalListDlg)
	DDX_Control(pDX, IDC_MANUAL_ET, m_Manual_dtcEnd);
	DDX_Control(pDX, IDC_MANUAL_ST, m_Manual_dtcStart);
	DDX_Control(pDX, IDC_CB_UPDATE, m_cbAutoUpdate);
	DDX_Control(pDX, IDC_DATETIMEPICKER2, m_dtcEnd);
	DDX_Control(pDX, IDC_DATETIMEPICKER1, m_dtcStart);
	DDX_Control(pDX, IDC_LIST_RENEWAL, m_lclist);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER1, m_odtStart);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER2, m_odtEnd);
	DDX_Check(pDX, IDC_CH_AUTO_UPDATE, m_IsAutoUpdate);
	DDX_CBIndex(pDX, IDC_CB_UPDATE, m_nAutoUpdate);
	DDX_DateTimeCtrl(pDX, IDC_MANUAL_ST, m_Manual_dtStart);
	DDX_DateTimeCtrl(pDX, IDC_MANUAL_ET, m_Manual_dtEnd);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMKeyRenewalListDlg, CDialog)
	//{{AFX_MSG_MAP(CSetMKeyRenewalListDlg)
	ON_BN_CLICKED(IDC_BTN_SEARCH, OnBtnSearch)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BTN_UPDATESET, OnBtnUpdateset)
	ON_BN_CLICKED(IDC_BTN_MODIFY, OnBtnModify)
	ON_NOTIFY(NM_CLICK, IDC_LIST_RENEWAL, OnClickListRenewal)
	ON_BN_CLICKED(IDC_BTN_MANUAL_APPLY, OnBtnManualApply)
	ON_BN_CLICKED(IDC_BTN_SAVE_KEYNO, OnBtnSaveKeyno)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMKeyRenewalListDlg message handlers

BOOL CSetMKeyRenewalListDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class

	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}
	}
	
	return CDialog::PreTranslateMessage(pMsg);
}


LRESULT CSetMKeyRenewalListDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);	
	
	if(ph.Command == CMD_MOBILEKEY_AUTORENEW_LIST)
	{	
		PK_MKEY_AUTORENEW_LIST mkey_autorenew_list;
		memcpy(&mkey_autorenew_list, &rcvBuf[LEN_HEADER], sizeof(mkey_autorenew_list));

		if(ph.Param2 < ph.Param1)
		{
			char sTemp[1024] = {0,};
			char tFormat[100];
			CString str;
			m_lclist.InsertItem(ph.Param2, "");
			
			//UserID
			sprintf(tFormat, "%%0%dd", sc.uidCipher);	
			sprintf(sTemp, tFormat, mkey_autorenew_list.userid);
			m_lclist.SetItemText(ph.Param2, IDX_MKEY_UID, sTemp);
			
			//Name
			//m_lclist.SetItemText(ph.Param2, IDX_MKEY_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
			InsertName(ph.Param2, atoi(sTemp));
			
			//Phone
			memcpy(&sTemp, &mkey_autorenew_list.mobile, sizeof(mkey_autorenew_list.mobile));
			m_lclist.SetItemText(ph.Param2, IDX_MKEY_TEL, sTemp);	
			
			//IssueCount
			sprintf(sTemp, "%d", mkey_autorenew_list.issuecnt);
			m_lclist.SetItemText(ph.Param2, IDX_MKEY_ISSUECOUNT, sTemp);
			
			//Period
			memcpy(&sTemp, &mkey_autorenew_list.bvaliddt, sizeof(mkey_autorenew_list.bvaliddt));
			str += sTemp;
			str += "-";
			memcpy(&sTemp, &mkey_autorenew_list.evaliddt, sizeof(mkey_autorenew_list.evaliddt));
			str += sTemp;
			m_lclist.SetItemText(ph.Param2, IDX_MKEY_PERIOD, str);
			
			//autorenew
			memcpy(&sTemp, mkey_autorenew_list.autorenew, sizeof(mkey_autorenew_list.autorenew));
			m_lclist.SetItemText(ph.Param2, IDX_MKEY_AUTO, sTemp);
			
			//keyno
			memcpy(&sTemp, &mkey_autorenew_list.keyno, sizeof(mkey_autorenew_list.keyno));
			m_lclist.SetItemText(ph.Param2, IDX_MKEY_KEYNO, sTemp);			

			CString strStatus;
			strStatus.Format("%s ( %d / %d )", theApp.multiLang->GetTextItem(TDS_MEAL_FOUND_COUNT), ph.Param2 + 1, ph.Param1);
			GetDlgItem(IDC_ST_RESULT)->SetWindowText(strStatus);		
		}
	}
	else if(ph.Command == CMD_MOBILEKEY_AUTORENEW_SET)
	{
		CString strResult;
		
		if(ph.Param2 == 0)
		{
			strResult = theApp.multiLang->GetTextItem(TDS_SUCCESS);
		}
		else
		{
			strResult = theApp.multiLang->GetTextItem(TDS_FAIL);
		}			
		
		unsigned int nTotalCount = m_lclist.GetItemCount();
		
		for(unsigned int i = 0; i < nTotalCount; i++)
		{
			if( m_lclist.GetCheck(i) )
			{			
				m_lclist.SetItemText(i, IDX_MKEY_STATUS, strResult);
			}
		}
	}
	else if(ph.Command == CMD_MOBILEKEY_MANUAL_RENEWAL)
	{
		m_lclist.EnsureVisible(nSelectIndex, FALSE);
		m_lclist.SetItemText(nSelectIndex, IDX_MKEY_STATUS, GetMkeyErrorCode(ph.Param2));
		//m_lclist.UpdateWindow();
	}
	else if(ph.Command == CMD_MOBILEKEY_MANUAL_SYNC)
	{
		PK_MKEY_MANUAL_UPDATE imkeyInfo;
		memset(&imkeyInfo, 0x00, sizeof(PK_MKEY_MANUAL_UPDATE));

		memcpy(&imkeyInfo, &rcvBuf[LEN_HEADER], sizeof(PK_MKEY_MANUAL_UPDATE));
		
		m_lclist.SetItemText(ph.Param2, IDX_MKEY_STATUS, theApp.multiLang->GetTextItem(TDS_FINISHED));		

		if(m_lclist.GetItemCount() > ph.Param2 + 1)
		{
			SendManualSynch(ph.Param2 + 1);
		}
	}

	return 0L;
}


BOOL CSetMKeyRenewalListDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	RefreshControls();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMKeyRenewalListDlg::RefreshControls()
{	
	SetWindowText(theApp.multiLang->GetTextItem(TDS_RENEWAL_LIST));


	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
		
	m_lclist.InsertColumn(IDX_MKEY_MARK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25);
	m_lclist.InsertColumn(IDX_MKEY_UID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(IDX_MKEY_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(IDX_MKEY_TEL, theApp.multiLang->GetTextItem(TDS_PHONE), LVCFMT_CENTER, 100);	
	m_lclist.InsertColumn(IDX_MKEY_ISSUECOUNT, theApp.multiLang->GetTextItem(TDS_ISSUE_COUNT), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(IDX_MKEY_PERIOD, theApp.multiLang->GetTextItem(TDS_AC_DATE_RANGE), LVCFMT_CENTER, 200);
	m_lclist.InsertColumn(IDX_MKEY_AUTO, theApp.multiLang->GetTextItem(TDC_AUTOMATIC_RENEWAL), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(IDX_MKEY_STATUS, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(IDX_MKEY_KEYNO, _T("KeyNo"), LVCFMT_CENTER, 0);	//숨김
	m_lclist.InsertColumn(IDX_MKEY_UUID, _T("UUID"), LVCFMT_CENTER, 0);	//숨김

	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXPIRATION_DATE_RANGE));
	GetDlgItem(IDC_ST_RENEWAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTOMATIC_RENEWAL));
	GetDlgItem(IDC_BTN_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BTN_UPDATESET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_GB_SETTING)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTOMATIC_RENEWAL));
	GetDlgItem(IDC_GB_SETTING2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MANUAL_RENEWAL));
	GetDlgItem(IDC_BTN_MANUAL_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BTN_SAVE_KEYNO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MKEY_MANUAL_SYNC));
	GetDlgItem(IDC_BTN_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_GB_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_ST_TEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PHONE));
	GetDlgItem(IDC_CH_AUTO_UPDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTOMATIC_RENEWAL));

	((CEdit *)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_MOBILEPHONE);

	m_dtcStart.SetFormat("yyyy-MM-dd");
	m_dtcEnd.SetFormat("yyyy-MM-dd");

	m_Manual_dtcStart.SetFormat("yyyy-MM-dd HH:mm");
	m_Manual_dtcEnd.SetFormat("yyyy-MM-dd HH:mm");


	m_cbAutoUpdate.AddString("Y");
	m_cbAutoUpdate.AddString("N");
	m_cbAutoUpdate.SetCurSel(0);

	//수동 업데이트 숨김
	GetDlgItem(IDC_GB_SETTING2)->ShowWindow(SW_HIDE);
	m_Manual_dtcStart.ShowWindow(SW_HIDE);
	m_Manual_dtcEnd.ShowWindow(SW_HIDE);
	GetDlgItem(IDC_BTN_MANUAL_APPLY)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_MANUAL_BAR)->ShowWindow(SW_HIDE);



// 	CString str;
// 	//테스트 데이터
// 	for(int i = 0; i < 10; i++)
// 	{
// 		m_lclist.InsertItem(i, "");
// 
// 		str.Format("%04d", i);
// 		m_lclist.SetItemText(i, IDX_MKEY_UID, str);
// 
// 		str.Format("NAME_%04d", i);
// 		m_lclist.SetItemText(i, IDX_MKEY_NAME, str);
// 
// 		str.Format("%d%d%d%d", i, i, i, i);
// 		m_lclist.SetItemText(i, IDX_MKEY_TEL, str);
// 
// 		str.Format("%d", 0);
// 		m_lclist.SetItemText(i, IDX_MKEY_ISSUECOUNT, str);
// 
// 		str.Format("20150924 20160824");
// 		m_lclist.SetItemText(i, IDX_MKEY_PERIOD, str);
// 
// 		str.Format("N");
// 		m_lclist.SetItemText(i, IDX_MKEY_AUTO, str);
// 
// 		m_lclist.SetItemText(i, IDX_MKEY_KEYNO, "1234567890ABCDEFGH");		
// 	}
	

	//~테스트 데이터

}

void CSetMKeyRenewalListDlg::OnBtnSearch() 
{
	// TODO: Add your control notification handler code here

	m_lclist.DeleteAllItems();
	GetDlgItem(IDC_ST_RESULT)->SetWindowText("");
	nSelectIndex = -1;
	
	UpdateData(TRUE);

	PK_MKEY_AUTORENEW_SEARCH mkey_autorenew_search;
	memset(&mkey_autorenew_search, 0x00, sizeof(mkey_autorenew_search));

	//만료일 검색범위
	sprintf(mkey_autorenew_search.period, "%04d%02d%02d%04d%02d%02d", 
		m_odtStart.GetYear(), m_odtStart.GetMonth(), m_odtStart.GetDay(),
		m_odtEnd.GetYear(), m_odtEnd.GetMonth(), m_odtEnd.GetDay());

	if(m_odtStart > m_odtEnd)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return ;
	}

	
	//자동갱신 여부
	if(m_IsAutoUpdate == TRUE)
	{
		strcpy(mkey_autorenew_search.autorenew, "Y");
	}
	else
	{
		strcpy(mkey_autorenew_search.autorenew, "N");
	}

	//전화번호 검색
	CString strPhone;
	GetDlgItem(IDC_ED_PHONE)->GetWindowText(strPhone);
	strcpy(mkey_autorenew_search.phone, strPhone);
	
	//검색 옵션 저장
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_MOBILEKEY_AUTORENEW_SEARCH;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0; //m_TerminalID;
	ph.Param1 = 0;
	ph.Param2 = 0;
	ph.Param3[0] = 0x00; //Regist
	ph.ExtraDataLen = sizeof(PK_MKEY_AUTORENEW_SEARCH);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&mkey_autorenew_search, sizeof(PK_MKEY_AUTORENEW_SEARCH));
	theApp.pSocket->SendPacket(ph, &mkey_autorenew_search);	
}

void CSetMKeyRenewalListDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);	
}

void CSetMKeyRenewalListDlg::OnBtnUpdateset() 
{
	// TODO: Add your control notification handler code here
	
	if(m_lclist.GetCheckedItemCount() <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
		return ;
	}

	CString strKeyNo, strAutoRenew;
	unsigned int nTotalCount = m_lclist.GetItemCount();

	long nSelectCount = m_lclist.GetCheckedItemCount();
	long nNowCount = 0;
	PACKET_HEADER ph;
	
	for(unsigned int i = 0; i < nTotalCount; i++)
	{
		if( m_lclist.GetCheck(i) )
		{			
			strAutoRenew = m_lclist.GetItemText(i, IDX_MKEY_AUTO);
			strKeyNo = m_lclist.GetItemText(i, IDX_MKEY_KEYNO);			
			PK_MKEY_UPDATELIST mkey_updatelist;
			memset(&mkey_updatelist, 0x00, sizeof(PK_MKEY_UPDATELIST));			
			
			memcpy(&mkey_updatelist.keyno, strKeyNo, strlen(strKeyNo));
			memcpy(&mkey_updatelist.autorenew, strAutoRenew, strlen(strAutoRenew));
			
			memset(&ph, 0x00, sizeof(PACKET_HEADER));
			ph.Start = START_MARK;
			ph.ClientID = sc.cid;
			ph.Command = CMD_MOBILEKEY_AUTORENEW_SET;
			ph.Param1 = nSelectCount;
			ph.Param2 = nNowCount;
			ph.ExtraDataLen = sizeof(PK_MKEY_UPDATELIST);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE *)&mkey_updatelist, ph.ExtraDataLen);
			theApp.pSocket->SendPacket(ph, &mkey_updatelist);	
			
			nNowCount++;
		}
	}
}

void CSetMKeyRenewalListDlg::OnBtnModify() 
{
	// TODO: Add your control notification handler code here
	
	UpdateData(TRUE);

	int nTotalCount = m_lclist.GetItemCount();

	if(nTotalCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
		return ;
	}

	int nCheckCount = m_lclist.GetCheckedItemCount();
	if(nCheckCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
		return ;
	}

	char sAutoUpdate[2] = {0,};
	m_cbAutoUpdate.GetLBText(m_nAutoUpdate, sAutoUpdate);
	
	for(int i = 0; i < nTotalCount; i++)
	{
		if(m_lclist.GetCheck(i))
		{
			m_lclist.SetItemText(i, IDX_MKEY_AUTO, sAutoUpdate);
			m_lclist.EnsureVisible(i, FALSE);
			m_lclist.SetItemState(i, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
		}
	}
}

void CSetMKeyRenewalListDlg::OnClickListRenewal(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	NM_LISTVIEW*  pNMListView = (NM_LISTVIEW*)pNMHDR;	
	int nItem = pNMListView->iItem;

	if(nItem < 0)
	{
		return ;
	}

	nSelectIndex = nItem;

	CString strPeriod, strStart, strEnd;
	strPeriod = m_lclist.GetItemText(nItem, IDX_MKEY_PERIOD);
	
	int nIdx = strPeriod.Find("-");
	if(nIdx >= 0)
	{
		strStart = strPeriod.Left(nIdx);
		strEnd = strPeriod.Mid(nIdx + 1);

		m_Manual_dtStart.SetDateTime(atol(strStart.Mid(0,4)), atol(strStart.Mid(4,2)), atol(strStart.Mid(6,2)), atol(strStart.Mid(8,2)), atol(strStart.Mid(10, 2)), 0);
		m_Manual_dtEnd.SetDateTime(atol(strEnd.Mid(0,4)), atol(strEnd.Mid(4,2)), atol(strEnd.Mid(6,2)), atol(strEnd.Mid(8,2)), atol(strEnd.Mid(10, 2)), 0);

		UpdateData(FALSE);
	}
		


	*pResult = 0;
}

void CSetMKeyRenewalListDlg::OnBtnManualApply() 
{
	// TODO: Add your control notification handler code here
	
	if(nSelectIndex >= 0)
	{		
		UpdateData(TRUE);

		CString strToday, strEndDate;
		strEndDate.Format("%04d%02d%02d", m_Manual_dtEnd.GetYear(), m_Manual_dtEnd.GetMonth(), m_Manual_dtEnd.GetDay());
		COleDateTimeSpan tSpan(31, 0, 0, 0);	
		
		COleDateTime today = COleDateTime::GetCurrentTime();
		today += tSpan;	//오늘로부터 31일 후로 설정하여 한달이 지난 기간이 만료일보다 작아야 설정이 가능함.
		strToday.Format("%04d%02d%02d", today.GetYear(), today.GetMonth(), today.GetDay());

		if(strcmp(strEndDate, strToday) > 0)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXPIRATION_ONE_MONTH));
			return ;
		}		
		
		long uid = 0;

		char sStartDate[12 + 1];
		char sEndDate[12 + 1];
		
		CString strUID, strKeyNo;
		strKeyNo = m_lclist.GetItemText(nSelectIndex, IDX_MKEY_KEYNO);

		strUID = m_lclist.GetItemText(nSelectIndex, IDX_MKEY_UID);
		uid = atol(strUID);		

		sprintf(sStartDate, "%04d%02d%02d%02d%02d", m_Manual_dtStart.GetYear(), 
												    m_Manual_dtStart.GetMonth(),
													m_Manual_dtStart.GetDay(),
													m_Manual_dtStart.GetHour(),
													m_Manual_dtStart.GetMinute());

		sprintf(sEndDate, "%04d%02d%02d%02d%02d", m_Manual_dtEnd.GetYear(), 
												  m_Manual_dtEnd.GetMonth(),
												  m_Manual_dtEnd.GetDay(),
												  m_Manual_dtEnd.GetHour(),
												  m_Manual_dtEnd.GetMinute());

		PK_MKEY_MANUAL_UPDATE mkey_manual_update;	
		memset(&mkey_manual_update, 0x00, sizeof(PK_MKEY_MANUAL_UPDATE));

		memcpy(&mkey_manual_update.uid, &uid, sizeof(LONG));
		memcpy(&mkey_manual_update.keyno, strKeyNo, sizeof(mkey_manual_update.keyno));
		memcpy(&mkey_manual_update.bvaliddt, &sStartDate, sizeof(mkey_manual_update.bvaliddt));
		memcpy(&mkey_manual_update.evaliddt, &sEndDate, sizeof(mkey_manual_update.evaliddt));


		PACKET_HEADER ph;		
		memset(&ph, 0x00, sizeof(PACKET_HEADER));
		ph.Start = START_MARK;
		ph.Command = CMD_MOBILEKEY_MANUAL_RENEWAL;
		ph.ClientID = sc.cid;
		ph.ExtraDataLen = sizeof(PK_MKEY_MANUAL_UPDATE);
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&mkey_manual_update, ph.ExtraDataLen);
		theApp.pSocket->SendPacket(ph, &mkey_manual_update);
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
	}

}

void CSetMKeyRenewalListDlg::OnBtnSaveKeyno() 
{
	// TODO: Add your control notification handler code here
	
	m_lclist.DeleteAllItems();
	

	long d_id;							long l_id;
	char d_name[SIZE_NAME + 1];			long l_name;
	long d_authvalue;					long l_authvalue;
	char d_phone[SIZE_MOBILEPHONE + 1];	long l_phone;
	long d_issuecount;					long l_issuecount;
	char d_period[12*2 + 1];			long l_period;
	char d_keyno[18 + 1];				long l_keyno;
	BYTE d_uuid[SIZE_UUID];				long l_uuid;
	
	long nRow = 0;
	char sTemp[100];
	char tFormat[30];
	BOOL bModify = FALSE;

	BYTE byData[2];
	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;

	CString strQ;
	strQ.Format(" On (a.L_ID = b.L_UID) where b.B_UUID is not NULL");
	BYTE retVal = theApp.udb.dbFetchRead("tUser a left outer join iUserMobileKey b", 8, strQ,
		"a.L_ID", COL_LONG, &d_id, sizeof(LONG), &l_id,
		"a.C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
		"b.C_MobilePhone", COL_VCHAR, d_phone, sizeof(d_phone), &l_phone,
		"b.L_IssueCount", COL_LONG, &d_issuecount, sizeof(LONG), &l_issuecount,
		"b.C_ImkeyPeriod", COL_VCHAR, d_period, sizeof(d_period), &l_period,
		"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG), &l_authvalue,
		"b.C_KeyNo", COL_VCHAR, d_keyno, sizeof(d_keyno), &l_keyno,
		"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);
		
	while(retVal == RSP_OK)
	{
		memset(&byData, 0x00, sizeof(byData));
		memset(&up, 0x00, sizeof(up));
		memset(&up_ex, 0x00, sizeof(up_ex));

		memset(&sTemp, 0x00, sizeof(sTemp));
		memset(&d_name, 0x00, sizeof(d_name));
		memset(&d_phone, 0x00, sizeof(d_phone));
		memset(&d_keyno, 0x00, sizeof(d_keyno));
		memset(&d_uuid, 0x00, sizeof(d_uuid));
		memset(&d_period, 0x00, sizeof(d_period));
		bModify = false;

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			memcpy(&byData, &d_authvalue, sizeof(byData));
			memcpy(&up_ex, &byData[1], sizeof(up_ex));

			if(up_ex.mobilekey == 1 && (strlen((char *)d_uuid) > 0 || d_uuid != NULL))
			{
				m_lclist.InsertItem(nRow, "");
				
				sprintf(tFormat, "%%0%dd", sc.uidCipher);
				sprintf(sTemp, tFormat, d_id);
				m_lclist.SetItemText(nRow, IDX_MKEY_UID, sTemp);	//ID
				
				m_lclist.SetItemText(nRow, IDX_MKEY_NAME, d_name);	//name
				
				m_lclist.SetItemText(nRow, IDX_MKEY_TEL, d_phone);	//Phone

				sprintf(sTemp, "%d", d_issuecount);
				m_lclist.SetItemText(nRow, IDX_MKEY_ISSUECOUNT, sTemp);	//IssueCount
				
				m_lclist.SetItemText(nRow, IDX_MKEY_PERIOD, d_period);	//Period
				
				m_lclist.SetItemText(nRow, IDX_MKEY_KEYNO, d_keyno);	//KeyNo
				
				HexToStr((BYTE *)&sTemp, d_uuid, SIZE_UUID);
				m_lclist.SetItemText(nRow, IDX_MKEY_UUID, sTemp);	//UUID

				nRow++;
			}
		}
	}
	theApp.udb.dbFetchEnd();
	
	if(nRow > 0)
	{
		SendManualSynch(0);
	}



	

	

// 	int nTotalCount = m_lclist.GetItemCount();
// 	if(nTotalCount < 0)
// 	{
// 		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
// 		return ;
// 	}
// 
// 
// //	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
// 	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
// 
// 	
// 	if(nTotalCount > 0)
// 	{
// 		CString strQ;
// 		CString strUid;
// 		CString strKeyNo;
// 		CString strPeriod;
// 
// 		BYTE retVal = NULL;
// 		for(int i = 0; i < nTotalCount; i++)
// 		{			
// 			strUid = m_lclist.GetItemText(i, IDX_MKEY_UID);
// 			strKeyNo = m_lclist.GetItemText(i, IDX_MKEY_KEYNO);
// 			strPeriod = m_lclist.GetItemText(i, IDX_MKEY_PERIOD);
// 			strPeriod.Replace("-", "");
// 
// 			strQ.Format("where L_ID = %d", atol(strUid));
// 
// 			retVal = theApp.udb.dbRecordUpdate("tUser", 2, strQ,
// 				"C_KeyNo", COL_VCHAR, strKeyNo, strlen(strKeyNo),
// 				"C_ImkeyPeriod", COL_VCHAR, strPeriod, strlen(strPeriod));
// 		}
// 	}
// 
// 	if(m_hWait) ::EndDialog(m_hWait, TRUE);
// 	m_hWait = NULL;
// 
// 	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_SETTING));
}



void CSetMKeyRenewalListDlg::InsertName(long nSelectIdx, long uid)
{
	char d_name[SIZE_NAME + 1] = {0,};				long l_name;
	CString strQ;
	strQ.Format("where L_ID = %d", uid);
	BYTE retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
		"C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name);
	
	m_lclist.SetItemText(nSelectIdx, IDX_MKEY_NAME, d_name);
}

void CSetMKeyRenewalListDlg::SendManualSynch(long nIdx)
{
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));

	CString sUID;
	char sUUID[SIZE_UUID*2 + 1] = {0,};
	sUID = m_lclist.GetItemText(nIdx, IDX_MKEY_UID);
	m_lclist.GetItemText(nIdx, IDX_MKEY_UUID, sUUID, sizeof(sUUID));
	
	ph.Start = START_MARK;
	ph.Command = CMD_MOBILEKEY_MANUAL_SYNC;
	ph.ClientID = sc.cid;
	ph.Param1 = atol(sUID);
	ph.Param2 = nIdx;
	ph.ExtraDataLen = sizeof(sUUID);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&sUUID, ph.ExtraDataLen);
	
	theApp.pSocket->SendPacket(ph, (BYTE*)&sUUID);
}

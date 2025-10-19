// MobileKeyHistoryDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MobileKeyHistoryDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyHistoryDlg dialog


CMobileKeyHistoryDlg::CMobileKeyHistoryDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMobileKeyHistoryDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMobileKeyHistoryDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CMobileKeyHistoryDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMobileKeyHistoryDlg)
	DDX_Control(pDX, IDC_LIST_LOG, m_lcLog);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMobileKeyHistoryDlg, CDialog)
	//{{AFX_MSG_MAP(CMobileKeyHistoryDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BTN_SEARCH, OnBtnSearch)
	ON_BN_CLICKED(IDC_BTN_ISSUELOG, OnBtnIssueLog)
	ON_NOTIFY(NM_CLICK, IDC_LIST_LOG, OnClickListList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyHistoryDlg message handlers

BOOL CMobileKeyHistoryDlg::PreTranslateMessage(MSG* pMsg) 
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

BOOL CMobileKeyHistoryDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	theApp.pSocket->RegisterWnd(this->m_hWnd);
	RefreshControls();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}


LRESULT CMobileKeyHistoryDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;
	
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);	
	
	if(ph.Command == CMD_MOBILEKEY_ISSUE_LOG)
	{
		if(ph.Param1 > 0)
		{
			CString strAction;
			PK_MKEY_ISSUELOG *pMKeyIssueLog = new PK_MKEY_ISSUELOG[ph.Param1];
			memcpy(pMKeyIssueLog, &rcvBuf[LEN_HEADER], sizeof(PK_MKEY_ISSUELOG)*ph.Param1);
			for(int i = 0; i < ph.Param1; i++)
			{
				m_lcLog.InsertItem(i, m_strUserID);
				m_lcLog.SetItemText(i, IDX_MKEY_LOG_NAME, m_strUserName);
				m_lcLog.SetItemText(i, IDX_MKEY_LOG_PHONE, m_strPhoneNo);
				m_lcLog.SetItemText(i, IDX_MKEY_LOG_PERIOD, pMKeyIssueLog[i].eventdt);
				m_lcLog.SetItemText(i, IDX_MKEY_LOG_EMAIL, pMKeyIssueLog[i].email);
				
				switch(pMKeyIssueLog[i].action[0])
				{
				case 'C':		//발급
					strAction = theApp.multiLang->GetTextItem(TDS_MKEY_ISSUED);
					break;
				case 'U':		//변경
					strAction = theApp.multiLang->GetTextItem(TDM_MODIFY);
					break;
				case 'D':		//폐기
					strAction = theApp.multiLang->GetTextItem(TDC_DISCARD);
					break;
				default:		//기타
					strAction = theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE);
					break;
				}
				
				m_lcLog.SetItemText(i, IDX_MKEY_LOG_STATUS, strAction);
			}
		}

		
		
// 		PK_MKEY_ISSUELOG imkeyIssueLog;
// 		memset(&imkeyIssueLog, 0x00, sizeof(PK_MKEY_ISSUELOG));
// 		memcpy(&imkeyIssueLog, &rcvBuf[LEN_HEADER], sizeof(PK_MKEY_ISSUELOG));
// 
// 		CString strAction;
// 		switch(imkeyIssueLog.action[0])
// 		{
// 		case 'C':		//발급
// 			strAction = theApp.multiLang->GetTextItem(TDS_MKEY_ISSUED);
// 			break;
// 		case 'U':		//변경
// 			strAction = theApp.multiLang->GetTextItem(TDM_MODIFY);
// 			break;
// 		case 'D':		//폐기
// 			strAction = theApp.multiLang->GetTextItem(TDC_DISCARD);
// 			break;
// 		default:		//기타
// 			strAction = theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE);
// 			break;
// 		}		
// 			
// 		m_lcLog.SetItemText(ph.Param2, IDX_MKEY_LOG_PERIOD, imkeyIssueLog.eventdt);		
// 		m_lcLog.SetItemText(ph.Param2, IDX_MKEY_LOG_STATUS, strAction);
// 
// 		if(ph.Param1 > ph.Param2 + 1)
// 		{
// 			RequestImkeyLog(ph.Param2 + 1);
// 		}
	}

	return 0L;
}

void CMobileKeyHistoryDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
}

void CMobileKeyHistoryDlg::RefreshControls()
{	
	m_lcLog.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);	
//	m_lcLog.InsertColumn(IDX_MKEY_LOG_MARK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25);	
	m_lcLog.InsertColumn(IDX_MKEY_LOG_ID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lcLog.InsertColumn(IDX_MKEY_LOG_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lcLog.InsertColumn(IDX_MKEY_LOG_PHONE, theApp.multiLang->GetTextItem(TDC_MOBILE_NUMBER), LVCFMT_CENTER, 100);			
	m_lcLog.InsertColumn(IDX_MKEY_LOG_PERIOD, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_CENTER, 120);
	m_lcLog.InsertColumn(IDX_MKEY_LOG_EMAIL, theApp.multiLang->GetTextItem(TDS_ADMIN), LVCFMT_CENTER, 120);
	m_lcLog.InsertColumn(IDX_MKEY_LOG_STATUS, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 100);
	m_lcLog.InsertColumn(IDX_MKEY_LOG_UUID, _T(""), 0);	//숨김처리

	GetDlgItem(IDC_ST_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILE_NUMBER));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_BTN_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_GB_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONDITION_SETTING));
	GetDlgItem(IDC_BTN_ISSUELOG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ISSUE_HISTORY_SEARCH));

	((CEdit *)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_MOBILEPHONE);
	((CEdit *)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
}

void CMobileKeyHistoryDlg::OnBtnSearch() 
{
	// TODO: Add your control notification handler code here
	
	m_lcLog.DeleteAllItems();
	m_nSelectIndex = -1;

	CString strPhone, strName, strQ, strFilter;
	GetDlgItem(IDC_ED_PHONE)->GetWindowText(strPhone);
	GetDlgItem(IDC_ED_NAME)->GetWindowText(strName);

	strQ = "On (a.L_ID = b.L_UID) where 1=1 and b.B_UUID is not null" ;

	if(!strPhone.IsEmpty())
	{
		strFilter.Format(" and b.C_MobilePhone = '%s'", strPhone);
		strQ += strFilter;
	}

	if(!strName.IsEmpty())
	{
		strFilter.Format(" and a.C_Name = '%s'", strName);
		strQ += strFilter;
	}
	
	long d_id;								long l_id;
	char d_name[SIZE_NAME + 1];				long l_name;
	long d_authvalue;						long l_authvalue;
	char d_phone[SIZE_MOBILEPHONE + 1];		long l_phone;
	BYTE d_uuid[SIZE_UUID];					long l_uuid;

	char sUUID[SIZE_UUID*2 + 1];
	BYTE auth_ex[2];
	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;

	char sTemp[1024];
	char tFormat[30];
	long nRow = 0;
	BYTE retVal = theApp.udb.dbFetchRead("tUser a left outer join iUserMobileKey b", 5, strQ,
		"a.L_ID", COL_LONG, &d_id, sizeof(LONG), &l_id,
		"a.C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
		"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof(d_authvalue), &l_authvalue,
		"b.C_MobilePhone", COL_VCHAR, d_phone, sizeof(d_phone), &l_phone,
		"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);

	while(retVal == RSP_OK)
	{
		memset(&d_name, 0x00, sizeof(d_name));
		memset(&d_phone, 0x00, sizeof(d_phone));
		memset(&d_uuid, 0x00, sizeof(d_uuid));
		memset(&sUUID, 0x00, sizeof(sUUID));

		memset(&auth_ex, 0x00, sizeof(auth_ex));
		memset(&up, 0x00, sizeof(USER_PROPERTY));	
		memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			memcpy(&auth_ex, &d_authvalue, sizeof(auth_ex));			
			memcpy(&up, &auth_ex[0], sizeof(USER_PROPERTY));
			memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));

			if(up_ex.mobilekey)
			{			
				//m_lcLog.InsertItem(nRow, "");						

				sprintf(tFormat, "%%0%dd", sc.uidCipher);
				sprintf(sTemp, tFormat, d_id);				
				m_lcLog.InsertItem(nRow, sTemp);	//ID

				m_lcLog.SetItemText(nRow, IDX_MKEY_LOG_NAME, d_name);	//Name
				
				m_lcLog.SetItemText(nRow, IDX_MKEY_LOG_PHONE, d_phone);	//Phone

				m_lcLog.SetItemText(nRow, IDX_MKEY_LOG_PERIOD, "");	//Peroid 나중에 저장

				m_lcLog.SetItemText(nRow, IDX_MKEY_LOG_STATUS, "");
				
				HexToStr((byte*)sUUID, d_uuid, SIZE_UUID);
				m_lcLog.SetItemText(nRow, IDX_MKEY_LOG_UUID, sUUID);

				nRow++;
			}
		}
	}
	
	theApp.udb.dbFetchEnd();
	
	CString strMsg;
	strMsg.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), nRow);
	GetDlgItem(IDC_ST_RESULT)->SetWindowText(strMsg);

// 	if(nRow > 0)
// 	{
// 		RequestImkeyLog(0);
// 	}
}


void CMobileKeyHistoryDlg::RequestImkeyLog(long nIdx)
{
	long nTotalCount = m_lcLog.GetItemCount();

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof(PACKET_HEADER));

	char sUUID[SIZE_UUID*2 + 1] = {0,};
	m_lcLog.GetItemText(nIdx, IDX_MKEY_LOG_UUID, sUUID, SIZE_UUID*2);

	m_strUserID = m_lcLog.GetItemText(nIdx, IDX_MKEY_LOG_ID);
	m_strUserName = m_lcLog.GetItemText(nIdx, IDX_MKEY_LOG_NAME);
	m_strPhoneNo = m_lcLog.GetItemText(nIdx, IDX_MKEY_LOG_PHONE);


	ph.Start = START_MARK;
	ph.Command = CMD_MOBILEKEY_ISSUE_LOG;
	ph.ClientID = sc.cid;
	ph.Param1 = nTotalCount;
	ph.Param2 = nIdx;
	ph.ExtraDataLen = sizeof(sUUID);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE *)&sUUID, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, (BYTE*)&sUUID);

	m_lcLog.DeleteAllItems();
}


HBRUSH CMobileKeyHistoryDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMobileKeyHistoryDlg::OnBtnIssueLog()
{
	if(m_nSelectIndex < 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return ;
	}

	RequestImkeyLog(m_nSelectIndex);

	m_nSelectIndex = -1;
}


void CMobileKeyHistoryDlg::OnClickListList(NMHDR* pNMHDR, LRESULT* pResult)
{
	NM_LISTVIEW*  pNMListView = (NM_LISTVIEW*)pNMHDR;	
	int nItem = pNMListView->iItem;
	if(nItem < 0) return;

	m_nSelectIndex = nItem;

	*pResult = 0;
}
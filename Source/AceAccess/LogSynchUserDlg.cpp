// LogSynchUserDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "LogSynchUserDlg.h"
#include "LogSearchMainDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CLogSynchUserDlg dialog


CLogSynchUserDlg::CLogSynchUserDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogSynchUserDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogSynchUserDlg)
		m_status = _T("");
	//}}AFX_DATA_INIT
}


void CLogSynchUserDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogSynchUserDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btResetColumn);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btnSearch);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Text(pDX, IDC_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogSynchUserDlg, CDialog)
	//{{AFX_MSG_MAP(CLogSynchUserDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)

	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogSynchUserDlg message handlers

BOOL CLogSynchUserDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[7] = this;

	RefreshControls();
	
	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP | LVS_EX_CHECKBOXES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_LEFT);
	m_lclist.InsertColumn(2, _T("JobClass"), LVCFMT_CENTER);
	m_lclist.InsertColumn(3, _T("JobProc"), LVCFMT_CENTER);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lclist.InsertColumn(7, theApp.multiLang->GetTextItem(TDS_PASSWORD), LVCFMT_CENTER);
	m_lclist.InsertColumn(8, theApp.multiLang->GetTextItem(TDS_CARDSERIAL), LVCFMT_CENTER);
	m_lclist.InsertColumn(9, _T("RemotePW"), LVCFMT_CENTER);
	m_lclist.InsertColumn(10, _T("UpdateTime"), LVCFMT_CENTER);
	m_lclist.InsertColumn(11,  theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lclist.SetRowHeight(16);

	if(!LoadListColumnWidth(m_lclist, "LogUserSynchUserDlg")) OnBtResetColumn();

	m_status = "";

	UpdateData(FALSE);

	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogSynchUserDlg::RefreshControls()	//by_sohn_20080714
{
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_AUDITSERVER)); // Title

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));

	m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

}

void CLogSynchUserDlg::OnBtSearch() 
{
	// TODO: Add your control notification handler code here
	if(sc.logon.uid != 0) // 마스타 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	UpdateData(TRUE);
	m_lclist.DeleteAllItems();

	CString strQuery("");
	CString str("");

	char d_eventTime[15]={0,};				long l_eventTime;
	long d_jobClass;						long l_jobClass;
	long d_jobProc;							long l_jobProc;
	long d_uid;								long l_uid;
	char d_name[SIZE_NAME+1]={0,};			long l_name;
	char d_unique[SIZE_UNIQUEID+1]={0,};	long l_unique;
	char d_password[9]={0,};				long l_password;
	char d_card[SIZE_CARDNUM+1]={0,};		long l_card;
	//char d_remotePW[31]={0,};				long l_remotePW;
	char d_remotePW[65]={0,};				long l_remotePW; // 암호화 적용
	char d_updateTime[15]={0,};				long l_updateTime;
	long d_result;							long l_result;

	int idx = 0;
	BYTE retVal=theApp.udb.dbFetchRead("tSynchUser", 11, str,
						"C_EventTime", COL_CHAR, d_eventTime, sizeof d_eventTime, &l_eventTime,
						"L_JobClass", COL_LONG, &d_jobClass, sizeof LONG, &l_jobClass,
						"L_JobProc", COL_LONG, &d_jobProc, sizeof LONG, &l_jobProc,
						"L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
						"C_Password", COL_VCHAR, d_password, sizeof d_password, &l_password,
						"C_CardNum", COL_VCHAR, d_card, sizeof d_card, &l_card,
						"C_RemotePW", COL_VCHAR, d_remotePW, sizeof d_remotePW, &l_remotePW,
						"C_UpdateTime", COL_VCHAR, d_updateTime, sizeof d_updateTime, &l_updateTime,
						"L_Result", COL_LONG, &d_result, sizeof LONG, &l_result);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(sc.encryptedUserinfo)
			{
				CString strTemp;
				strTemp.Format("%s",d_remotePW);
				DecrytoString(d_remotePW, strTemp);

			}

			// 리스트 추가
			// List에 아이템을 Insert한다
			// 체크 사항
			m_lclist.InsertItem(idx, "");
			// 날짜
			str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
				&d_eventTime[0], &d_eventTime[4], &d_eventTime[6], &d_eventTime[8], &d_eventTime[10], &d_eventTime[12]);
			m_lclist.SetItemText(idx,1, str);
			//jobClass
			str.Format("%d",d_jobClass);
			m_lclist.SetItemText(idx, 2, str);
			//jobProc
			str.Format("%d",d_jobProc);
			m_lclist.SetItemText(idx, 3, str);
			//UID
			if(d_uid < 0) str = NONE_DEFINED;
			else str = Val2Str(d_uid, sc.uidCipher);
			m_lclist.SetItemText(idx, 4, str);
			//이름
			m_lclist.SetItemText(idx, 5, d_name);
			//고유값
			m_lclist.SetItemText(idx, 6, d_unique);
			//비밀번호
			m_lclist.SetItemText(idx, 7, d_password);
			//카드번호
			m_lclist.SetItemText(idx, 8, d_card);
			//원격비밀번호
			m_lclist.SetItemText(idx, 9, d_remotePW);
			//갱신 시간
			m_lclist.SetItemText(idx, 10, d_updateTime);
			//결과값
			str.Format("%d",d_result);
			m_lclist.SetItemText(idx,11 , str);
			idx ++;
		}
	}
		
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tSynchUser] Fail to get event log.!!!");
	}
	theApp.udb.dbFetchEnd();

	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH),m_lclist.GetItemCount());
//	m_ctrlStatus.SetWindowText(m_status);

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

	m_lclist.SortTextItems(0, TRUE);
	UpdateData(FALSE);
}

void CLogSynchUserDlg::OnBtDelete() 
{
	// TODO: Add your control notification handler code here
	CString str;
	UpdateData(TRUE);

	if(m_lclist.GetCheckedItemCount() > 0)
	{
		str.Format("[%d Log] %s", m_lclist.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_LOG));
		if(AfxMessageBox(str, MB_OKCANCEL) == IDCANCEL) return;
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
		return;
	}

	if(m_hWait) return;
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	bool bResult = true;
	CString	strQ;
	char d_etime[15]={0,};
	long d_uid;
 	char d_name[SIZE_NAME+1]={0,};		
 	char d_unique[SIZE_UNIQUEID+1]={0,};

	int nItem = 0;
	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		str = m_lclist.GetItemText(nItem, 1);
		sprintf(d_etime, "%.4s%.2s%.2s%.2s%.2s%.2s", str.Mid(0,4), str.Mid(5,2), str.Mid(8,2), str.Mid(11,2), str.Mid(14,2), str.Mid(17,2));
		str = m_lclist.GetItemText(nItem, 4);
		d_uid = atol(str);
		str = m_lclist.GetItemText(nItem, 5);
		sprintf(d_name, "%s", str);
		str = m_lclist.GetItemText(nItem, 6);
		sprintf(d_unique, "%s", str);

		strQ.Format("where C_EventTime = '%s' and L_UID = %d and C_Name = '%s' and C_Unique = '%s'", d_etime, d_uid, d_name, d_unique);
		if(theApp.udb.dbRecordDelete("tSynchUser", strQ) != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:tSynchUser] Fail to delete event log.!!!");
			bResult = false;
			break;
		}
		m_lclist.DeleteItem(nItem);

	}

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

//	if(bResult) m_status.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	if(bResult) m_status.Format(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	UpdateData(FALSE);
	return;

}

void CLogSynchUserDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lclist, "LogSynchUserDlg");

	CDialog::OnDestroy();
}

void CLogSynchUserDlg::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 25);
	m_lclist.SetColumnWidth(1, 130);
	m_lclist.SetColumnWidth(2, 80);
	m_lclist.SetColumnWidth(3, 80);
	m_lclist.SetColumnWidth(4, 80);
	m_lclist.SetColumnWidth(5, 130);
	m_lclist.SetColumnWidth(6, 80);
	m_lclist.SetColumnWidth(7, 80);
	m_lclist.SetColumnWidth(8, 80);
	m_lclist.SetColumnWidth(9, 80);
	m_lclist.SetColumnWidth(10, 80);
	m_lclist.SetColumnWidth(11, 80);
}

HBRUSH CLogSynchUserDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CLogSynchUserDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

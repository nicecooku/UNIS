// LogAuditServerDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogAuditServerDlg.h"
#include "GlobalFunc.h"
#include "ViewEmploye.h"
#include "LogSearchMainDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CLogAuditServerDlg dialog


CLogAuditServerDlg::CLogAuditServerDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogAuditServerDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogAuditServerDlg)
	m_time1 = 0;
	m_time2 = 0;
	m_status = _T("");
	m_hWait = 0;
	//}}AFX_DATA_INIT
}


void CLogAuditServerDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogAuditServerDlg)
	DDX_Control(pDX, IDC_STATUS, m_ctrlStatus);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btnSearch);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_DT_TIME2, m_dttime2);
	DDX_Control(pDX, IDC_DT_TIME1, m_dttime1);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME1, m_time1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME2, m_time2);
	DDX_Text(pDX, IDC_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogAuditServerDlg, CDialog)
	//{{AFX_MSG_MAP(CLogAuditServerDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogAuditServerDlg message handlers


void CLogAuditServerDlg::RefreshControls()	//by_sohn_20080714
{
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_AUDITSERVER)); // Title
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}


BOOL CLogAuditServerDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[1] = this;

	RefreshControls();
	
	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	m_dttime1.SetFormat("yyyy-MM-dd HH:mm");
	m_dttime2.SetFormat("yyyy-MM-dd HH:mm");
	CTime time = CTime::GetCurrentTime();
	m_time1 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 0, 0, 0);
	m_time2 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 23, 59, 59);

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_CENTER, 150);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 170);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_SECTION), LVCFMT_CENTER, 130);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_TARGET), LVCFMT_CENTER, 130);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_CONTENT), LVCFMT_CENTER, 130);
	
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 

	m_status = theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION);
	//m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION));
	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogAuditServerDlg::OnBtClose() 
{
	EndDialog(0);
}

void CLogAuditServerDlg::OnBtSearch() 
{
	if(sc.logon.uid != 0) // 마스타 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	if(m_hWait) return;
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	UpdateData(TRUE);
	m_lclist.DeleteAllItems();

	CString strSql("");
	AddSearchCondition(strSql);

	bool bResult = true;
	CString	str, strName;
	char d_eventtime[15];			long l_eventtime;
	long d_logonid;					long l_logonid;
	long d_section;					long l_section;
	char d_target[31];				long l_target;
	long d_process;					long l_process;

	int nIdx = 0;
	BYTE retVal = theApp.udb.dbFetchRead("tAuditServer", 5, strSql,
		"C_EventTime", COL_CHAR, d_eventtime, sizeof d_eventtime, &l_eventtime,
		"L_LogonID", COL_LONG, &d_logonid, sizeof d_logonid, &l_logonid,
		"L_Section", COL_LONG, &d_section, sizeof d_section, &l_section,
		"C_Target", COL_VCHAR, d_target, sizeof d_target, &l_target,
		"L_Process", COL_LONG, &d_process, sizeof d_process, &l_process);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 리스트 추가
			str.Format("%.4s/%.2s/%.2s %.2s:%.2s:%.2s", 
				&d_eventtime[0], &d_eventtime[4], &d_eventtime[6], &d_eventtime[8], &d_eventtime[10], &d_eventtime[12]);
			m_lclist.InsertItem(nIdx, str);
			// Logon ID, 이름 얻기
			if(d_logonid < 0) strName = "Global Master";
			else if(d_logonid == 0) strName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN); // 마스타 로그온
			else ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(d_logonid, EMP_NAME, strName);
			str.Format("%s : %s", Val2Str(d_logonid, sc.uidCipher), strName);
			m_lclist.SetItemText(nIdx, 1, str);
			if(d_section == JOB_CLASS_CONFIG) str = theApp.multiLang->GetTextItem(TDS_ENVIRONMENT_SETTINGS);
			else if(d_section == JOB_CLASS_TERMINAL) str = theApp.multiLang->GetTextItem(TDS_TERMINAL);
			else if(d_section == JOB_CLASS_EMPLOYE) str = theApp.multiLang->GetTextItem(TDS_USER);
			else if(d_section == JOB_CLASS_VISITOR) str = theApp.multiLang->GetTextItem(TDS_VISITOR);
			else if(d_section == JOB_CLASS_OFFICE) str = theApp.multiLang->GetTextItem(TDS_BRANCH);
			else if(d_section == JOB_CLASS_POST) str = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
			else if(d_section == JOB_CLASS_STAFF) str = theApp.multiLang->GetTextItem(TDS_TITLE);

			else if(d_section == JOB_CLASS_HOLIDAY) str = theApp.multiLang->GetTextItem(TDS_HOLIDAY);
			else if(d_section == JOB_CLASS_ACCESS) str = theApp.multiLang->GetTextItem(TDS_ACCESS_CONTROL);
			else if(d_section == JOB_CLASS_ACCESS_GROUP_SHIFT) str = theApp.multiLang->GetTextItem(TDC_ACCESS_SHIFT_SCHEDULE);
			else if(d_section == JOB_CLASS_LOG) str = theApp.multiLang->GetTextItem(TDS_LOG_INFO);
			else if(d_section == JOB_CLASS_WORK) str = theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE);
			else if(d_section == JOB_CLASS_MONEY) str = theApp.multiLang->GetTextItem(TDS_PAYROLL);
			else if(d_section == JOB_CLASS_MEAL) str = theApp.multiLang->GetTextItem(TDS_MEAL);
			else if(d_section == JOB_CLASS_ANTIPASSBACK) str = theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK);
			else if(d_section == JOB_CLASS_MAIL) str = theApp.multiLang->GetTextItem(TDS_MAIL_OPTION_SETTING);
			else if(d_section == JOB_CLASS_BLACKLIST) str = theApp.multiLang->GetTextItem(TDS_MANAGEMENT_BLACKLIST);
			else if(d_section == JOB_CLASS_CONTROL) str = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3);
			else str = theApp.multiLang->GetTextItem(TDS_OTHER);

			m_lclist.SetItemText(nIdx, 2, str);
			m_lclist.SetItemText(nIdx, 3, d_target);
			if(d_process == JOB_PROC_SEARCH) str = theApp.multiLang->GetTextItem(TDS_SEARCH);
			else if(d_process == JOB_PROC_INSERT) str = theApp.multiLang->GetTextItem(TDS_REGISTER);
			else if(d_process == JOB_PROC_MODIFY) str = theApp.multiLang->GetTextItem(TDS_MODIFY);
			else if(d_process == JOB_PROC_DELETE) str = theApp.multiLang->GetTextItem(TDS_DELETE);
			else if(d_process == JOB_PROC_DOWNLOAD) str = theApp.multiLang->GetTextItem(TDS_SEND);
			else if(d_process == JOB_PROC_UPLOAD) str = theApp.multiLang->GetTextItem(TDS_RECEIVE);
			else if(d_process == JOB_PROC_BLACKLIST) str = theApp.multiLang->GetTextItem(TDC_CHANGE_BLACKLIST);
			else if(d_process == JOB_PROC_RELEASE) str = theApp.multiLang->GetTextItem(TDC_BLACKLIST_RELEASE);
			else if(d_process == JOB_DOOR_OPEN) str = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL31);
			else if(d_process == JOB_DOOR_UNLOCK) str = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL32);
			else if(d_process == JOB_DOOR_LOCK) str = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL33);
			else str = theApp.multiLang->GetTextItem(TDS_OTHER);			
			m_lclist.SetItemText(nIdx, 4, str);
			nIdx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tAuditServer] Fail to get AuditServer");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

	m_lclist.SortTextItems(0, TRUE);
	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lclist.GetItemCount());
	m_ctrlStatus.SetWindowText(m_status);

//	UpdateData(FALSE);
}

void CLogAuditServerDlg::AddSearchCondition(CString& strSql) 
{
	CString strFilter("");

	if(m_dttime1.GetTime(m_time1) == GDT_VALID)
	{
		strFilter.Format(" C_EventTime >= '%04d%02d%02d000000'",
			m_time1.GetYear(), m_time1.GetMonth(), m_time1.GetDay());
		if(strSql.IsEmpty()) strSql += "where";
		strSql += strFilter;
	}
	
	if(m_dttime2.GetTime(m_time2) == GDT_VALID)		
	{
		strFilter.Format(" C_EventTime <= '%04d%02d%02d240000'",
				m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay());
		if(strSql.IsEmpty()) strSql += "where";
		else strSql += " and ";
		strSql += strFilter;
	}
}


void CLogAuditServerDlg::OnBtDelete() 
{
	if(!sc.logon.auth.delResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	
	UpdateData(TRUE);

	if(m_lclist.GetItemCount() <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
		return ;
	}


	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;
	
	CString strSql("");
	AddSearchCondition(strSql);

	BYTE retVal = theApp.udb.dbRecordDelete("tAuditServer", strSql);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteAllItems();
		m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	}
	else
	{
		theApp.udb.ErrorMessage("[D:tAuditServer] Fail to delete AuditServer");
	}
}


HBRUSH CLogAuditServerDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CLogAuditServerDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

// LogAuditTerminalDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "LogAuditTerminalDlg.h"
#include "PreDef.h"
#include "LogSearchMainDlg.h"
#include "SyncTerminalDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CLogAuditTerminalDlg dialog


CLogAuditTerminalDlg::CLogAuditTerminalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogAuditTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogAuditTerminalDlg)
		// NOTE: the ClassWizard will add member initialization here
	m_time1 = 0;
	m_time2 = 0;
	m_status = _T("");
	m_hWait = 0;
	//}}AFX_DATA_INIT
}


void CLogAuditTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogAuditTerminalDlg)
	DDX_Control(pDX, IDC_STATUS, m_ctrlStatus);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btnSearch);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_DT_TIME2, m_dttime2);
	DDX_Control(pDX, IDC_DT_TIME1, m_dttime1);
	DDX_Text(pDX, IDC_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogAuditTerminalDlg, CDialog)
	//{{AFX_MSG_MAP(CLogAuditTerminalDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_UPLOADLOG, OnBtUploadLog)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogAuditTerminalDlg message handlers
void CLogAuditTerminalDlg::RefreshControls()	//by_sohn_20080714
{
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_AUDITTERMINAL)); // Title
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_UPLOADLOG)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RECEIVE_FROM_TERMIAL));

	m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

BOOL CLogAuditTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[2] = this;	
	// TODO: Add extra initialization here
	// TODO: Add extra initialization here
	RefreshControls();
	
	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	//m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_LEFT, 150);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_LEFT, 100);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_ADMINID), LVCFMT_LEFT, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_ADMINNAME), LVCFMT_LEFT, 150);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_CONTENT), LVCFMT_CENTER, 150);

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 

	m_dttime1.SetFormat("yyyy-MM-dd HH:mm");
	m_dttime2.SetFormat("yyyy-MM-dd HH:mm");
	CTime time = CTime::GetCurrentTime();
	m_time1 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 0, 0, 0);
	m_time2 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 23, 59, 59);
	
	//SetItemFromAbleCombo();
	//m_status = TDS_MSG_SEARCH_CONDITION;
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION);
	//m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION));
	UpdateData(FALSE);	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogAuditTerminalDlg::OnBtSearch() 
{
	if(sc.logon.auth.mgrTerminal != 1) // 단말기 관리자 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	if(m_hWait) return;
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	UpdateData(TRUE);

	m_lclist.DeleteAllItems();  // 기존 정보 삭제

	CString strSql("");

	MakeConditionQuery(strSql);

	bool bResult = true;
	CString	str;
	DWORD dwLen;
	char d_Eventtime[15];
	long d_Type;
	long d_TerminalID;
	long d_AdminID;
	char d_AdminName[SIZE_NAME+1];
	long d_UserID;
	char d_UserName[SIZE_NAME+1];
	int  nIdx = 0;
	char tFormat[30];

	BYTE retVal = theApp.udb.dbFetchRead("tAuditTerminal", 7, strSql,
		"C_EventTime", COL_CHAR, d_Eventtime, sizeof d_Eventtime, &dwLen,
		"L_TID", COL_LONG, &d_TerminalID, sizeof LONG, &dwLen,
		"L_AdminID", COL_LONG, &d_AdminID, sizeof LONG, &dwLen,
		"C_AdminName", COL_VCHAR, d_AdminName, sizeof d_AdminName, &dwLen,
		"L_Type", COL_LONG, &d_Type, sizeof LONG, &dwLen,
		"L_UserID", COL_LONG, &d_UserID, sizeof LONG, &dwLen,
		"C_UserName", COL_VCHAR, d_UserName, sizeof d_UserName, &dwLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 리스트 추가
			// Event Time
			str.Format("%.4s/%.2s/%.2s %.2s:%.2s:%.2s", 
				&d_Eventtime[0], &d_Eventtime[4], &d_Eventtime[6], &d_Eventtime[8], &d_Eventtime[10], &d_Eventtime[12]);
			m_lclist.InsertItem(nIdx, str);
			//Terminal ID
			sprintf(tFormat, "%%0%dd", sc.tidCipher);
			str.Format(tFormat, d_TerminalID);
			m_lclist.SetItemText(nIdx, 1, str);
			// Admin ID
			if(d_AdminID > 0)
				str = Val2Str(d_AdminID, sc.uidCipher);
//			else if(d_AdminID == 0)
//				str.Format("%s",theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN));
			else
				str.Format("%s", NONE_DEFINED);

			m_lclist.SetItemText(nIdx, 2, str);
			// Admin Name
			m_lclist.SetItemText(nIdx, 3, d_AdminName);
			// Log Type
			switch(d_Type)
			{
			case 1:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_USERADD));	
				break;
			case 2:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_USERDELETE));	
				break;
			case 3:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_FPADD));	
				break;
			case 4:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_FPDELETE));	
				break;
			case 5:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_BASICCONFIG));	
				break;
			case 6:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_ACCESSINFO));	
				break;
			case 7:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_ALLINIT));	
				break;
			case 8:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_CONFIGINIT));	
				break;
			case 9:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_ACCESSLOGINIT));	
				break;
			case 10:
				m_lclist.SetItemText(nIdx, 4, theApp.multiLang->GetTextItem(TDS_AUDITLOG_USERINIT));	
				break;
				
			}
			// User ID
			if(d_UserID >= 0)
				str = Val2Str(d_UserID, sc.uidCipher);
			else
				str.Format("%s", NONE_DEFINED);
			m_lclist.SetItemText(nIdx, 5, str);
			// Admin Name
			m_lclist.SetItemText(nIdx, 6, d_UserName);
			nIdx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tAuditTerminal] Fail to get Log");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

	m_lclist.SortTextItems(0, TRUE);
	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lclist.GetItemCount());
	m_ctrlStatus.SetWindowText(m_status);
	UpdateData(FALSE);
}


HBRUSH CLogAuditTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CLogAuditTerminalDlg::AddSearchCondition(CString& strSql) 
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
				m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay()+1);
		if(strSql.IsEmpty()) strSql += "where";
		else strSql += " and ";
		strSql += strFilter;
	}
}

void CLogAuditTerminalDlg::MakeConditionQuery(CString &strQuery)
{
	UpdateData(TRUE);

	CString str, strTemp;
	strQuery = "";

	// 단말기 지정
	//strTemp.Format(" where L_TID = %d", atol(m_gate));
	//strQuery += strTemp;

	// 기간 지정
	if(m_dttime1.GetTime(m_time1) == GDT_VALID)
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";

		strTemp.Format(" C_EventTime >='%04d%02d%02d000000'",
			m_time1.GetYear(), m_time1.GetMonth(), m_time1.GetDay(), m_time1.GetHour(), m_time1.GetMinute());
		strQuery += strTemp;
	}

	if(m_dttime2.GetTime(m_time2) == GDT_VALID)
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";

		strTemp.Format(" C_EventTime <='%04d%02d%02d235959'",
				m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay(), m_time2.GetHour(), m_time2.GetMinute());
		strQuery += strTemp;
	}

}

void CLogAuditTerminalDlg::OnBtClose() 
{
	// TODO: Add your control notification handler code here
	EndDialog(0);	
}

void CLogAuditTerminalDlg::OnBtDelete() 
{
	// TODO: Add your control notification handler code here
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

	BYTE retVal = theApp.udb.dbRecordDelete("tAuditTerminal", strSql);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteAllItems();
		m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	}
	else
	{
		theApp.udb.ErrorMessage("[D:tAuditTerminal] Fail to delete AuditServer");
	}	
}

void CLogAuditTerminalDlg::OnBtUploadLog()
{
	CSyncTerminalDlg dlg;
	dlg.m_pListView = NULL;
	dlg.m_LogType = 0;
	dlg.m_SendType = CMD_NOTIFY_AUDITLOG;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();		
}


BOOL CLogAuditTerminalDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

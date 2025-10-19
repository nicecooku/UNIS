// LogAdminLogonDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogAdminLogonDlg.h"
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
// CLogAdminLogonDlg dialog


CLogAdminLogonDlg::CLogAdminLogonDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogAdminLogonDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogAdminLogonDlg)
	m_time1 = 0;
	m_time2 = 0;
	m_status = _T("");
	m_hWait = 0;
	//}}AFX_DATA_INIT
}


void CLogAdminLogonDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogAdminLogonDlg)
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


BEGIN_MESSAGE_MAP(CLogAdminLogonDlg, CDialog)
	//{{AFX_MSG_MAP(CLogAdminLogonDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogAdminLogonDlg message handlers
void CLogAdminLogonDlg::RefreshControls() 
{
//	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_CLIENTLOG));

	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	VERIFY(m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
}

BOOL CLogAdminLogonDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[3] = this;
	
	RefreshControls();

	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_LEFT, 150);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 200);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_LOGONTYPE), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER, 100);

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 

	//m_dttime1.SetFormat("yyyy-MM-dd");
	//m_dttime2.SetFormat("yyyy-MM-dd");
	m_dttime1.SetFormat("yyyy-MM-dd HH:mm");
	m_dttime2.SetFormat("yyyy-MM-dd HH:mm");
	
	CTime t = CTime::GetCurrentTime();
	m_time1 = CTime(t.GetYear(), t.GetMonth(), t.GetDay(), 0, 0, 0);
	m_time2 = CTime(t.GetYear(), t.GetMonth(), t.GetDay(), 23, 59, 59);

	m_status = theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION);
	//m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION));

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogAdminLogonDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

HBRUSH CLogAdminLogonDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CLogAdminLogonDlg::OnBtSearch() 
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

	m_lclist.DeleteAllItems();  // 기존 정보 삭제

	CString strSql("");

	MakeConditionQuery(strSql);

	bool bResult = true;
	CString	str, strName;
	char d_eventtime[15];				long l_eventtime;
	long d_logonid;						long l_logonid;
	long d_type;						long l_type;
	long d_result;						long l_result;
	
	int nIdx = 0;
	BYTE retVal = theApp.udb.dbFetchRead("tClientLog", 4, strSql,
		"C_EventTime", COL_CHAR, d_eventtime, sizeof d_eventtime, &l_eventtime,
		"L_LogonID", COL_LONG, &d_logonid, sizeof d_logonid, &l_logonid,
		"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
		"L_Result", COL_LONG, &d_result, sizeof d_result, &l_result);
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
			if(d_type == 1) str = theApp.multiLang->GetTextItem(TDS_CONNECT);		// Connect
			else if(d_type == 2) str = theApp.multiLang->GetTextItem(TDS_DISCONNECT);	// Disconnect
			else if(d_type == 3) str = theApp.multiLang->GetTextItem(TDS_ICON);	// ICON
			else if(d_type == 4) str = theApp.multiLang->GetTextItem(TDS_ACTIVE);	// Active
			else str = NONE_DEFINED;
			m_lclist.SetItemText(nIdx, 2, str);
			if(d_result == 1) str = theApp.multiLang->GetTextItem(TDS_SUCCESS);
			else if(d_result == 2) str = theApp.multiLang->GetTextItem(TDS_FAIL);
			else str = NONE_DEFINED;
			m_lclist.SetItemText(nIdx, 3, str);
			nIdx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tClientLog] Fail to get Log");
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

void CLogAdminLogonDlg::OnBtDelete() 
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

	if(MessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), theApp.multiLang->GetTextItem(TDS_OK), MB_YESNO|MB_DEFBUTTON2|MB_ICONEXCLAMATION) == IDNO) return;

	CString strSql("");

	MakeConditionQuery(strSql);

	BYTE retVal = theApp.udb.dbRecordDelete("tClientLog", strSql);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteAllItems();
		m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	}
	else
	{
		theApp.udb.ErrorMessage("[D:tClientLog] Fail to delete Log");
	}
	return;
}

void CLogAdminLogonDlg::MakeConditionQuery(CString &strQuery)
{
	CString strTemp;
	strQuery = "";

	if(m_dttime1.GetTime(m_time1) == GDT_VALID)
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		strTemp.Format(" C_EventTime >='%04d%02d%02d%02d%02d00'",
			m_time1.GetYear(), m_time1.GetMonth(), m_time1.GetDay(), m_time1.GetHour(), m_time1.GetMinute());
		strQuery += strTemp;
	}

	if(m_dttime2.GetTime(m_time2) == GDT_VALID)
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		strTemp.Format(" C_EventTime <='%04d%02d%02d%02d%02d59'",
				m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay(), m_time2.GetHour(), m_time2.GetMinute());
		strQuery += strTemp;
	}
}


BOOL CLogAdminLogonDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

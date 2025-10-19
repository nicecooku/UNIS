// LogTerminalCommandDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogTerminalCommandDlg.h"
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
// CLogTerminalCommandDlg dialog


CLogTerminalCommandDlg::CLogTerminalCommandDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogTerminalCommandDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogTerminalCommandDlg)
	m_status = _T("");
	//}}AFX_DATA_INIT
}


void CLogTerminalCommandDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogTerminalCommandDlg)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btResetColumn);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btnSearch);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogTerminalCommandDlg, CDialog)
	//{{AFX_MSG_MAP(CLogTerminalCommandDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogTerminalCommandDlg message handlers
BOOL CLogTerminalCommandDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[6] = this;

	RefreshControls();
	
	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_REGDATE), LVCFMT_LEFT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_CLIENTID), LVCFMT_CENTER);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lclist.InsertColumn(3, "Index", LVCFMT_CENTER);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lclist.InsertColumn(5, "Command", LVCFMT_CENTER);
	m_lclist.InsertColumn(6, "DataType", LVCFMT_CENTER);
	m_lclist.InsertColumn(7, "DataLen", LVCFMT_CENTER);
	m_lclist.InsertColumn(8, "Retry", LVCFMT_CENTER);

	m_lclist.SetRowHeight(16);

	if(!LoadListColumnWidth(m_lclist, "LogTerminalCommandDlg")) OnBtResetColumn();

	m_status = "";

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogTerminalCommandDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lclist, "LogTerminalCommandDlg");

	CDialog::OnDestroy();
}

void CLogTerminalCommandDlg::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 140);
	m_lclist.SetColumnWidth(1, 80);
	m_lclist.SetColumnWidth(2, 80);
	m_lclist.SetColumnWidth(3, 80);
	m_lclist.SetColumnWidth(4, 80);
	m_lclist.SetColumnWidth(5, 80);
	m_lclist.SetColumnWidth(6, 80);
	m_lclist.SetColumnWidth(7, 80);
	m_lclist.SetColumnWidth(8, 80);
}

void CLogTerminalCommandDlg::RefreshControls()	//by_sohn_20080714
{
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_AUDITSERVER)); // Title

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));

	m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void CLogTerminalCommandDlg::OnBtSearch() 
{
	if(sc.logon.uid != 0) // 마스타 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	// 실제 데이타 조회
	UpdateData(TRUE);
	m_lclist.DeleteAllItems();

	CString str;
	str.Format("order by C_RegTime");

	char d_regtime[SIZE_DATETIME+1]={0,};		long l_regtime;
	long d_cid;								long l_cid;
	long d_tid;								long l_tid;
	long d_uid;								long l_uid;
	long d_idx;								long l_idx;
	long d_cmd;								long l_cmd;
	long d_type;							long l_type;
	long d_len;								long l_len;
	long d_retry;							long l_retry;

	int idx = 0;
	BYTE retVal = theApp.udb.dbFetchRead("tCommandDown", 9, str,
						"C_RegTime", COL_CHAR, d_regtime, sizeof d_regtime, &l_regtime,
						"L_CID", COL_LONG, &d_cid, sizeof d_cid, &l_cid,
						"L_TID", COL_LONG, &d_tid, sizeof d_tid, &l_tid,
						"L_Index", COL_LONG, &d_idx, sizeof d_idx, &l_idx,
						"L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid,
						"L_CMD", COL_LONG, &d_cmd, sizeof d_cmd, &l_cmd,
						"L_DataType", COL_LONG, &d_type, sizeof d_type, &l_type,
						"L_DataLen", COL_LONG, &d_len, sizeof d_len, &l_len,
						"L_RetryCount", COL_LONG, &d_retry, sizeof d_retry, &l_retry);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 리스트 추가
			// 등록일시 List에 아이템을 Insert한다
			str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
				&d_regtime[0], &d_regtime[4], &d_regtime[6], &d_regtime[8], &d_regtime[10], &d_regtime[12]);
			m_lclist.InsertItem(idx, str);
			// CID
			m_lclist.SetItemText(idx, 1, Val2Str(d_cid, sc.uidCipher));
			// TID
			m_lclist.SetItemText(idx, 2, Val2Str(d_tid, sc.tidCipher));
			// Index
			m_lclist.SetItemText(idx, 3, Val2Str(d_idx, 4));
			// UID
			m_lclist.SetItemText(idx, 4, Val2Str(d_uid, sc.uidCipher));
			// CMD
			str.Format("0x%02X", d_cmd);
			m_lclist.SetItemText(idx, 5, str);
			// Type
			str.Format("%d", d_type);
			m_lclist.SetItemText(idx, 6, str);
			// Data Len
			str.Format("%d", d_len);
			m_lclist.SetItemText(idx, 7, str);
			// Retry Count
			str.Format("%d", d_retry);
			m_lclist.SetItemText(idx, 8, str);
			
			idx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tCommandDown] Fail to get command.!!!");
	}
	retVal = theApp.udb.dbFetchEnd();

	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lclist.GetItemCount());
	UpdateData(FALSE);
}

void CLogTerminalCommandDlg::OnBtDelete() 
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
	
	CString str;
	str.Format("delete from tCommandDown");
	BYTE retVal = theApp.udb.dbExecuteQuery(str);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteAllItems();
		m_status = theApp.multiLang->GetTextItem(TDS_DONE_DELETE);
	}
	else
	{
		theApp.udb.ErrorMessage("[D:tCommandDown] Fail to delete command data.!!!");
		m_status = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
	}

	UpdateData(FALSE);
}


HBRUSH CLogTerminalCommandDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}



BOOL CLogTerminalCommandDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

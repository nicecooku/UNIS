// AccessTab1.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PreDef.h"
#include "AccessTab1.h"
#include "ACTimezoneDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CAccessTab1 dialog


CAccessTab1::CAccessTab1(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTab1::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTab1)
	//}}AFX_DATA_INIT
	after_initial = false;
}


void CAccessTab1::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTab1)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTab1, CDialog)
	//{{AFX_MSG_MAP(CAccessTab1)
	ON_WM_SIZE()
	ON_NOTIFY(NM_DBLCLK, IDC_LIST, OnDblclkList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTab1 message handlers

void CAccessTab1::RefreshControls()
{
	// 버턴 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
}


BOOL CAccessTab1::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	// TODO: Add extra initialization here
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 150);
	
	InitializeData();

	after_initial = true;

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTab1::InitializeData()
{
	DWORD	dwLen, dwError;
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};
	int		nCount = 0;

	m_lclist.DeleteAllItems();

	dwError = theApp.udb.dbFetchRead("cTimezone", 2, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
			{
				m_lclist.InsertItem(nCount, ""); // Check Mark
				m_lclist.SetItemText(nCount, 1, d_Code);
				m_lclist.SetItemText(nCount, 2, d_Name);
				nCount ++;
			}
		}
		m_lclist.SortTextItems(0, TRUE);
	}
	theApp.udb.dbFetchEnd();
}

bool CAccessTab1::DBDeleteCode(char* pszCode)
{
	DWORD	dwError;

	char szQuery[1024];
	sprintf(szQuery, "where C_Code = '%s'", pszCode);
	dwError = theApp.udb.dbRecordDelete("cTimezone", szQuery);
	if(RSP_OK == dwError)
		return true;

	return false;
}

void CAccessTab1::DeleteCheckedCode() 
{
	if(m_lclist.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CString str;
	str.Format("[Selected Timezone: %d] %s", m_lclist.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_ACCESS));
	if(AfxMessageBox(str, MB_OKCANCEL) == IDCANCEL) return;

	bool bResult = true;
	int nItem = 0;
	char szCode[SIZE_CODE4+1]={0,};
	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		m_lclist.GetItemText(nItem, 1, szCode, sizeof szCode);

		// Database 삭제
		if(DBDeleteCode(szCode))
		{
			m_lclist.DeleteItem(nItem);
		}
		else
		{
			bResult = false;
			break;
		}
	}
	if(bResult) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	return;
}

void CAccessTab1::OnSize(UINT nType, int cx, int cy) 
{
	CDialog::OnSize(nType, cx, cy);
	
	// TODO: Add your message handler code here

	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;

		GetClientRect(&rcClient);

		// View List Width, Height 확대
		//m_lclist.GetWindowRect(&rcControl);
		m_lclist.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_lclist.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

		// Reset Button 위치
		m_btnResetColumn.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top -3, rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);

	}
}

void CAccessTab1::OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	if(!sc.logon.auth.regControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CACTimezoneDlg	dlg;
	dlg.m_strCode = m_lclist.GetItemText(pNMListView->iItem, 1);
	dlg.m_ProcType = JOB_PROC_MODIFY;	
	dlg.DoModal();

	*pResult = 0;
}


HBRUSH CAccessTab1::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

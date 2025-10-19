// AccessTab3.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PreDef.h"
#include "ViewAccess.h"
#include "AccessTab3.h"
#include "ACAccessAreaDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CAccessTab3 dialog


CAccessTab3::CAccessTab3(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTab3::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTab3)
	//}}AFX_DATA_INIT
	after_initial = false;
}


void CAccessTab3::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTab3)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTab3, CDialog)
	//{{AFX_MSG_MAP(CAccessTab3)
	ON_WM_SIZE()
	ON_NOTIFY(NM_DBLCLK, IDC_LIST, OnDblclkList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTab3 message handlers

void CAccessTab3::RefreshControls() 
{
	// 버턴 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));

}

BOOL CAccessTab3::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 150);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_ACCESSTIME), LVCFMT_LEFT, 200);
	InitializeData();
	after_initial = true;
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTab3::InitializeData()
{
	DWORD	dwLen, dwError;
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};
	char	d_AccessTimeCode[SIZE_CODE4+1]={0,};
	char	d_AccessTimeName[SIZE_NAME+1]={0,};
	int		nCount = 0;

	m_lclist.DeleteAllItems();
	
	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return;
	}

	CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);
	
	dwError = theApp.udb.dbFetchRead("cAccessArea", 3, "order by C_Code",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"C_AccessTime", COL_CHAR, d_AccessTimeCode, sizeof d_AccessTimeCode, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
			{
				m_lclist.InsertItem(nCount, ""); // Check Mark
				m_lclist.SetItemText(nCount, 1, d_Code);
				m_lclist.SetItemText(nCount, 2, d_Name);
				CString strAccessTime;
				if(strlen(d_AccessTimeCode) == 0 || strncmp(d_AccessTimeCode, NONE_DEFINED, SIZE_CODE4) == 0)
				{
					strAccessTime.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
				}
				else
				{
					/*
					CString strAccessTimeCode(d_AccessTimeCode);
					CString strAccessTimeName;
					int nItem = pView->m_tabCtrl.m_tab2->GetListItemWithCode(d_AccessTimeCode, 2, strAccessTimeName);
					if(nItem >= 0)
						strAccessTime.Format("%s : %s", strAccessTimeCode, strAccessTimeName);
					else
						strAccessTime.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
					*/
					CString str;
					str.Format("where C_Code='%s'", d_AccessTimeCode);
					dwError = udb2.dbRecordRead("cAccessTime", 1, str, "C_Name", COL_VCHAR, d_AccessTimeName, sizeof(d_AccessTimeName), &dwLen);
					if(RSP_OK ==dwError)
						strAccessTime.Format("%s : %s", d_AccessTimeCode, d_AccessTimeName);
					else
						strAccessTime.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
				}
				m_lclist.SetItemText(nCount, 3, strAccessTime);
				nCount ++;
			}
		}
		m_lclist.SortTextItems(0, TRUE);
	}
	theApp.udb.dbFetchEnd();

	udb2.dbDisconnect();
	udb2.svrDisconnect();


	/*
	dwError = theApp.udb.dbFetchRead("cAccessArea a, cAccessTime b", 4, "where a.C_Code = b.C_Code",
		"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"a.C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"a.C_AccessTime", COL_CHAR, d_AccessTimeCode, sizeof d_AccessTimeCode, &dwLen,
		"b.C_Name", COL_VCHAR, d_AccessTimeName, sizeof d_AccessTimeName, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
			{
				m_lclist.InsertItem(nCount, ""); // Check Mark
				m_lclist.SetItemText(nCount, 1, d_Code);
				m_lclist.SetItemText(nCount, 2, d_Name);
				CString strAccessTime;
				if(strlen(d_AccessTimeCode) == 0 || strncmp(d_AccessTimeCode, NONE_DEFINED, SIZE_CODE4) == 0)
					strAccessTime.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
				else
					strAccessTime.Format("%s : %s", d_AccessTimeCode, d_AccessTimeName);
				m_lclist.SetItemText(nCount, 3, strAccessTime);
				nCount ++;
			}
		}
		theApp.udb.dbFetchEnd();
		m_lclist.SortTextItems(0, TRUE);
	}
	*/
}

bool CAccessTab3::DBDeleteCode(char* pszCode)
{
	BYTE	retVal;
	char szQuery[1024];
	sprintf(szQuery, "where C_Code = '%s'", pszCode);
	
	// 해당 지역 단말기 정보 삭제
	retVal = theApp.udb.dbRecordDelete("iAccessArea", szQuery);
	if(retVal != RSP_OK) return false;
	// 해당 지역 코드 삭제
	retVal = theApp.udb.dbRecordDelete("cAccessArea", szQuery);
	if(retVal != RSP_OK) return false;

	return true;
}

void CAccessTab3::DeleteCheckedCode() 
{
	if(m_lclist.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CString str;
	str.Format("[Selected AccessArea: %d] %s", m_lclist.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_ACCESS));
	if(AfxMessageBox(str, MB_OKCANCEL) == IDCANCEL) return;

	POSITION pos;
	CPtrList lstTerminal;
	lstTerminal.RemoveAll();

	bool bResult = true;
	BYTE	retVal;
	CString	strQ;
	long	tid, len;
	int nItem = 0;
	char szCode[SIZE_CODE4+1]={0,};
	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		m_lclist.GetItemText(nItem, 1, szCode, sizeof szCode);

		// 해당 지역에 대한 단말기 번호 저장해둠(종합하여 변경단말기 자동 다운로드 처리함)
		strQ.Format("where C_Code = '%s'", szCode);
		retVal = theApp.udb.dbFetchRead("iAccessArea", 1, strQ,
					"L_TID", COL_LONG, &tid, sizeof tid, &len);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pos = lstTerminal.GetHeadPosition();
				for(;pos != NULL;)
				{
					if(tid == (long)lstTerminal.GetAt(pos))
					{
						break;
					}
					lstTerminal.GetNext(pos);
				}
				if(pos == NULL) lstTerminal.AddTail((void*)tid);
			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[FR:iAccessArea] Fail to delete check code.!!!");
			bResult = false;
		}
		theApp.udb.dbFetchEnd();

		if(!bResult) break;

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
	pos = lstTerminal.GetHeadPosition();
	for(;pos != NULL;)
	{
		tid = (long)lstTerminal.GetAt(pos);
		// 출입 권한에 변경있는 단말기는 모두 자동 다운로드 통보
		InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, tid, NONE_DEFINED, NONE_DEFINED);
		lstTerminal.GetNext(pos);
	}
	lstTerminal.RemoveAll();

	if(bResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	}
	return;
}

void CAccessTab3::OnSize(UINT nType, int cx, int cy) 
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


void CAccessTab3::OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult) 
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
	CACAccessAreaDlg	dlg;
	dlg.m_strCode = m_lclist.GetItemText(pNMListView->iItem, 1);
	dlg.procType = JOB_PROC_MODIFY;	
	dlg.DoModal();
	
	*pResult = 0;
}


HBRUSH CAccessTab3::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

int CAccessTab3::GetListItemWithCode(CString strCode, int col, CString &str)
{
	str = "";

	int nItem = m_lclist.FindItemWithColumnID(1, strCode);
	if(nItem >= 0)
	{
		str = m_lclist.GetItemText(nItem, col);
	}
	return nItem;
}


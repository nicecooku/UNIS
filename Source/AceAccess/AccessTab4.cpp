// AccessTab4.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PreDef.h"
#include "AccessTab4.h"
#include "ACAccessGroupDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CAccessTab4 dialog


CAccessTab4::CAccessTab4(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTab4::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTab4)
	//}}AFX_DATA_INIT
	after_initial = false;
}


void CAccessTab4::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTab4)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTab4, CDialog)
	//{{AFX_MSG_MAP(CAccessTab4)
	ON_WM_SIZE()
	ON_NOTIFY(NM_DBLCLK, IDC_LIST, OnDblclkList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTab4 message handlers

void CAccessTab4::RefreshControls() 
{
	// 버턴 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
}

BOOL CAccessTab4::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 150);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_ACCESSAREA), LVCFMT_LEFT, 400);
	
	InitializeData();

	after_initial = true;
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTab4::InitializeData()
{
	DWORD	dwLen, dwError, retCode;
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};
	char	d_AccessCode[SIZE_CODE4+1]={0,};
	int		nCount = 0;

	m_lclist.DeleteAllItems();
	CString strQuery;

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
	
	dwError = theApp.udb.dbFetchRead("cAccessGroup", 2, "order by C_Code",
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
				strQuery.Format("where C_Code='%s' and L_Type=1 order by C_Code, C_AccessCode", d_Code);
				retCode = udb2.dbFetchRead("iAccessGroup", 1, strQuery,
					"C_AccessCode", COL_CHAR, d_AccessCode, sizeof d_AccessCode, &dwLen);
				CString strAccessCodes;
				while(udb2.dbFetchGet() == RSP_OK)
				{
					strAccessCodes += d_AccessCode;
					strAccessCodes += ",";
				}
				udb2.dbFetchEnd();
				m_lclist.SetItemText(nCount, 3, strAccessCodes);

				nCount++;
			}
		}
	}
	theApp.udb.dbFetchEnd();

	udb2.dbDisconnect();
	udb2.svrDisconnect();
}

bool CAccessTab4::DBDeleteCode(char* pszCode)
{
	DWORD	retVal;

	char szQuery[1024];
	sprintf(szQuery, "where C_Code = '%s'", pszCode);

	retVal = theApp.udb.dbRecordDelete("iAccessGroup", szQuery);
	if(retVal != RSP_OK) return false;

	retVal = theApp.udb.dbRecordDelete("cAccessGroup", szQuery);
	if(retVal != RSP_OK) return false;

	return true;
}

void CAccessTab4::DeleteCheckedCode() 
{
	if(m_lclist.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CString str;
	str.Format("[Selected AccessGroup: %d] %s", m_lclist.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_ACCESS));
	if(AfxMessageBox(str, MB_OKCANCEL) == IDCANCEL) return;

	bool bResult = true;
	BYTE	retVal;
	int nItem = 0;
	char szCode[SIZE_CODE4+1]={0,};
	CString	strQ, strAreaCode, oneAreaCode;

	long tid, len;
	POSITION pos;
	CPtrList lstTerminal;
	lstTerminal.RemoveAll();

	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		m_lclist.GetItemText(nItem, 1, szCode, sizeof szCode);
		strAreaCode = m_lclist.GetItemText(nItem, 3);
		for(int i=0;i<strAreaCode.GetLength();)
		{
			oneAreaCode = strAreaCode.Mid(i, 4);
			
			// 해당 지역에 대한 단말기 번호 저장해둠(종합하여 변경단말기 자동 다운로드 처리함)
			strQ.Format("where C_Code = '%s'", oneAreaCode);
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
				theApp.udb.ErrorMessage("[FR:iAccessArea] Fail to delete Access Group.!!!");
				bResult = false;
			}
			theApp.udb.dbFetchEnd();

			if(!bResult) break;
			
			i += 5; // code(4) + ','
		}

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

	if(bResult) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	return;
}
void CAccessTab4::OnSize(UINT nType, int cx, int cy) 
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
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top - 3, rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);
	}
}

void CAccessTab4::OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult) 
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
	CACAccessGroupDlg	dlg;
	dlg.m_strCode = m_lclist.GetItemText(pNMListView->iItem, 1);
	dlg.procType = JOB_PROC_MODIFY;	
	dlg.DoModal();	

	*pResult = 0;
}


HBRUSH CAccessTab4::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

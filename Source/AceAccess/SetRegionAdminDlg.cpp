
// SetRegionAdminDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetRegionAdminDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetRegionAdminDlg dialog


CSetRegionAdminDlg::CSetRegionAdminDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetRegionAdminDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetRegionAdminDlg)
	m_admin = _T("");
	m_authority = _T("");
	m_employe = _T("");
	//}}AFX_DATA_INIT
}


void CSetRegionAdminDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetRegionAdminDlg)
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_SET, m_btSet);
	DDX_CBString(pDX, IDC_CB_ADMIN, m_admin);
	DDX_Text(pDX, IDC_ED_AUTHORITY, m_authority);
	DDX_Text(pDX, IDC_ED_EMPLOYE, m_employe);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetRegionAdminDlg, CDialog)
	//{{AFX_MSG_MAP(CSetRegionAdminDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_ADMIN, OnSelchangeCbAdmin)
	ON_EN_SETFOCUS(IDC_EDIT_FIND, OnSetfocusEditFind)
	ON_BN_CLICKED(IDC_BT_FIND, OnBtFind)
	ON_CBN_DROPDOWN(IDC_CB_ADMIN, OnDropdownCbAdmin)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetRegionAdminDlg message handlers

BOOL CSetRegionAdminDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lcList.InsertColumn(1, "Branch Info", LVCFMT_LEFT, 300);
	m_lcList.InsertColumn(2, "Center Info", LVCFMT_CENTER, 150);
	m_lcList.SetRowHeight(16);

	// 전체 관리자 정보를 List에 가지고 있다가 콤보 펼칠때 조건에 맞는 사원정보만 콤보에 표시함
	// List에는 ViewEmploye의 Index만 가지고 있음
	int nCount = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemCount();
	CString strAuth;
	for(int idx = 0; idx < nCount; idx++)
	{
		strAuth = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(idx, EMP_AUTHORITY);
		if(strcmp(strAuth.Left(GetCodeSize(strAuth)), NONE_DEFINED)) lstAdmin.AddTail((void*)idx);
	}

	RefreshControls();
	RefreshData();

	strFind = "Insert branch code or name to find...";
	GetDlgItem(IDC_EDIT_FIND)->SetWindowText(strFind);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

BOOL CSetRegionAdminDlg::DestroyWindow() 
{
	lstAdmin.RemoveAll();
	return CDialog::DestroyWindow();
}

void CSetRegionAdminDlg::RefreshControls()
{
	// Title 변경
	SetWindowText("Set Region Admin");

	// Text 변경
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	// 버턴 번경
	m_btSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

bool CSetRegionAdminDlg::RefreshData(LPCSTR code)
{
	// 모든 Branch 표시
	BYTE retVal;
	CString strQ;
	char officeCode[SIZE_OFFICE_CODE+1], officeName[SIZE_NAME+1];
	char centerCode[MAX_CODE_SIZE+1], centerName[SIZE_NAME+1];
	long dwLen;

	CString str;
	long nCount = 0;
	strQ.Format("where cOffice.C_Code <> '%s' and cOffice.C_CenterCode = tCenter.C_Code order by cOffice.C_Code", NONE_DEFINED);
	retVal = theApp.udb.dbFetchRead("cOffice, tCenter", 4, strQ,
				"cOffice.C_Code", COL_VCHAR, officeCode, sizeof(officeCode), &dwLen,
				"cOffice.C_Name", COL_VCHAR, officeName, sizeof(officeName), &dwLen,
				"tCenter.C_Code", COL_VCHAR, centerCode, sizeof(centerCode), &dwLen,
				"tCenter.C_Name", COL_VCHAR, centerName, sizeof(centerName), &dwLen);
	while(retVal == RSP_OK)
	{
		memset(officeCode, 0x00, sizeof(officeCode));
		memset(officeName, 0x00, sizeof(officeName));
		memset(centerCode, 0x00, sizeof(centerCode));
		memset(centerName, 0x00, sizeof(centerName));
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(strlen(officeCode) > 0)
			{
				m_lcList.InsertItem(nCount, ""); // Select Mark
				str.Format("%s : %s", officeCode, officeName);
				m_lcList.SetItemText(nCount, 1, str); // Branch Info
				str.Format("%s : %s", centerCode, centerName);
				m_lcList.SetItemText(nCount, 2, str); // Center Info
				nCount++;
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:cOffice, tCenter] Fail to get Office, Center Info.!!!");
	}
	theApp.udb.dbFetchEnd();

	UpdateData(FALSE);
	OnSelchangeCbAdmin();
	return true;
}

void CSetRegionAdminDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CSetRegionAdminDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetRegionAdminDlg::OnSelchangeCbAdmin() 
{
	UpdateData(TRUE);

	m_lcList.SetAllCheck(FALSE); // 모두 체크 취소 ==> 설정된 것만 선택체크

	long uid = atol(m_admin);
	if(uid > 0)
	{
		int nCount = m_lcList.GetItemCount();
		CString	strBranch;

		BYTE retVal;
		CString strQ;
		char d_branch[SIZE_OFFICE_CODE+1];
		long dwLen;
		strQ.Format(" where L_UID = %d", uid);
		retVal = theApp.udb.dbFetchRead("iRegionAdmin", 1, strQ,
					"C_Branch", COL_VCHAR, d_branch, sizeof(d_branch), &dwLen);
		while(retVal == RSP_OK)
		{
			memset(d_branch, 0x00, sizeof(d_branch));
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				if(strlen(d_branch) > 0)
				{
					for(int i=0; i<nCount;i++)
					{
						strBranch = m_lcList.GetItemText(i, 1);
						if(!strcmp(d_branch, strBranch.Left(GetCodeSize(strBranch))))
						{
							m_lcList.SetCheck(i, TRUE);
							break;
						}
					}
				}
			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[FR:iRegionAdmin] Fail to get Region Admin Info.!!!");
		}
		theApp.udb.dbFetchEnd();

		GetDlgItem(IDC_BT_SET)->EnableWindow(TRUE);
	}
	else // 모두 선택 취소
	{
		GetDlgItem(IDC_BT_SET)->EnableWindow(FALSE);
	}
	UpdateData(FALSE);
}

void CSetRegionAdminDlg::OnBtSet() 
{
	UpdateData(TRUE);

	long uid = atol(m_admin);
	if(uid <= 0)
	{
		AfxMessageBox("Please.. Select employee for setting Region Admin.!!!");
		return;
	}

	// 이전 설정 Branch 모두 삭제 ==> 설정된 Branch 모두 등록
	BYTE retVal;

	CString strQ;
	strQ.Format("delete from iRegionAdmin where L_UID = %d", uid);
	retVal = theApp.udb.dbExecuteQuery(strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iRegionAdmin] Fail to clear old Region Admin Info.!!!");
		OnSelchangeCbAdmin(); // 원래대로 돌림
		return;
	}

	bool bResult = true;
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	CString str, strBranch;
	int nCount = m_lcList.GetItemCount();
	int nItem;
	for(nItem=0; nItem < nCount; nItem++)
	{
		m_lcList.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
		if(m_lcList.GetCheck(nItem)) // 관리 Branch로 등록
		{
			str = m_lcList.GetItemText(nItem, 1);
			strBranch = str.Left(GetCodeSize(str));
			retVal = theApp.udb.dbRecordWrite("iRegionAdmin", 2, 
						"L_UID", COL_LONG, &uid, sizeof(long),
						"C_Branch", COL_VCHAR, strBranch, strlen(strBranch));
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iRegionAdmin] Fail to set Region Admin Info.!!!");
				bResult = false;
				break;
			}
		}
	}

	if(bResult)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS));
		OnSelchangeCbAdmin(); // 원래대로 돌림
	}

	UpdateData(FALSE);
}


void CSetRegionAdminDlg::OnSetfocusEditFind() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == strFind) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}


// fDirection : 검색방향(T:순방향, F:역방향) * 기본 T
bool CSetRegionAdminDlg::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindIdx = -1;
	int nCount = m_lcList.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			strColumn = m_lcList.GetItemText(i, 1);
			strColumn.MakeLower();
			if(strColumn.Find(strFindKey) >= 0)
			{
					nFindIdx = i;
					break;
			}
			if(nFindIdx >= 0) break;
		}
	}
	else // 역방향
	{
		for(i = baseIndex; i >= 0; i --)
		{
			strColumn = m_lcList.GetItemText(i, 1);
			strColumn.MakeLower();
			if(strColumn.Find(strFindKey) >= 0)
			{
				nFindIdx = i;
				break;
			}
			if(nFindIdx >= 0) break;
		}
	}

	// 선택모두 해제
	for(i = 0; i< nCount; i++)
	{
		m_lcList.SetItemState(i, 0, LVIS_FOCUSED);
		m_lcList.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lcList.EnsureVisible(nFindIdx, TRUE);
		m_lcList.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lcList.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lcList.SetSelectionMark(nFindIdx);

		m_lcList.SetFocus();
	}
	else // 찾는 Item없음
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}
	return true;
}

BOOL CSetRegionAdminDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_F3)
		{
			long nSelectedItem;
			long nBaseIndex;
			BYTE  downShift = HIBYTE(GetKeyState(VK_SHIFT));
			if(downShift == 0) //  Key Up ==> 순방향
			{
				nSelectedItem = m_lcList.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
				else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
				FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
			}
			else // Key Down ==> 역방향
			{
				nSelectedItem = m_lcList.GetFirstSelectedItem(true); // 순방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = m_lcList.GetItemCount()-1; // 마지막 부터
				else nBaseIndex = nSelectedItem - 1; // 처음의 이전부터
				nSelectedItem = FindListItem(nBaseIndex, false); // 처음 선택 이전으로 역방향 찾음
			}
		}
		else if(pMsg->wParam == VK_RETURN)
		{
			if(pMsg->hwnd == GetDlgItem(IDC_EDIT_FIND)->m_hWnd)
			{
				FindListItem(0, true);	// 무조건 처음부터 순방향 찾음
				return FALSE;
			}
			else if(pMsg->hwnd == m_lcList.m_hWnd)
			{
				// 무시함
			}
		}
		else
		{
			if(pMsg->hwnd == m_lcList.m_hWnd)
			{

				if( (pMsg->wParam >= 0x30 && pMsg->wParam <= 0x5A) ||	// 아스키는 전환
					(pMsg->wParam == VK_PROCESSKEY)	||					// 한글키 전환
					(pMsg->wParam >= VK_KANA && pMsg->wParam <= VK_KANJI)) // 외국키 전환(정확환지는 잘 모르겠음)
				{
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetFocus();
					pMsg->hwnd = GetDlgItem(IDC_EDIT_FIND)->m_hWnd; // Edit로 메세지 전환시킴
				}
			}
		}
	}
	return CDialog::PreTranslateMessage(pMsg);
}

void CSetRegionAdminDlg::OnBtFind() 
{
	long nSelectedItem;
	long nBaseIndex;

	nSelectedItem = m_lcList.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
	if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
	else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
	FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
}

void CSetRegionAdminDlg::OnDropdownCbAdmin() 
{
	UpdateData(TRUE);
	
	CString auth(m_authority);
	auth.MakeLower();
	CString emp(m_employe);
	emp.MakeLower();

	((CComboBox*)GetDlgItem(IDC_CB_ADMIN))->ResetContent();
	int idx;
	CString str, strID, strName, strAuth;

	bool fShowAuth, fShowEmp;
	POSITION	pos;
	for(pos=lstAdmin.GetHeadPosition(); pos != NULL; )
	{
		idx = (int)lstAdmin.GetAt(pos);
		strID = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(idx, EMP_ID);
		strName = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(idx, EMP_NAME);
		strAuth = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(idx, EMP_AUTHORITY);
		
		if(auth == "") fShowAuth = true;
		else // Authority 찾기
		{
			str = strAuth;
			str.MakeLower();
			int a = str.Find(auth);
			if(str.Find(auth) >= 0) fShowAuth = true; //존재함
			else fShowAuth = false;
		}

		if(emp == "") fShowEmp = true;
		else // Emp Find ==> ID : Name에서 찾기
		{
			str.Format("%s : %s", strID, strName);
			str.MakeLower();
			int b = str.Find(emp);
			if(str.Find(emp) >= 0) fShowEmp = true; //존재함
			else fShowEmp = false;
		}
		
		if(fShowAuth && fShowEmp)
		{
			str.Format("%s : %s", strID, strName);
			((CComboBox*)GetDlgItem(IDC_CB_ADMIN))->AddString(str);
		}
		lstAdmin.GetNext(pos);
	}
	UpdateData(FALSE);
}



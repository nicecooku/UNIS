// ViewBlacklist.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ViewBlacklist.h"
#include "MainFrm.h"
#include "GlobalFunc.h"
#include "Util.h"
#include "InfoBlacklistDlg.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "DeleteConfirmDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CViewBlacklist

IMPLEMENT_DYNCREATE(CViewBlacklist, CFormView)

void CViewBlacklist::RefreshControls()
{
	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_BLACKLIST_INFO))
		.SetFontSize(16).SetFontBold(true);

	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Text 변경
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_EDIT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID));
	
}

CViewBlacklist::CViewBlacklist()
	: CFormView(CViewBlacklist::IDD)
{
	//{{AFX_DATA_INIT(CViewBlacklist)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	after_initial = false;
}

CViewBlacklist::~CViewBlacklist()
{
}

void CViewBlacklist::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewBlacklist)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewBlacklist, CFormView)
	//{{AFX_MSG_MAP(CViewBlacklist)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_WM_SIZE()
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_EN_CHANGE(IDC_EDIT_FIND, OnChangeEditFind)
	ON_EN_SETFOCUS(IDC_EDIT_FIND, OnSetfocusEditFind)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewBlacklist diagnostics

#ifdef _DEBUG
void CViewBlacklist::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewBlacklist::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewBlacklist message handlers
void CViewBlacklist::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(BLK_MARK, 25); // Check Column
	m_lclist.SetColumnWidth(BLK_ID, 100);
	m_lclist.SetColumnWidth(BLK_NAME, 130);
	m_lclist.SetColumnWidth(BLK_UNIQUE, 150);
	m_lclist.SetColumnWidth(BLK_CLASS, 100);
	m_lclist.SetColumnWidth(BLK_ACCESS, 100);
	m_lclist.SetColumnWidth(BLK_REGDATE, 150);
}

void CViewBlacklist::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();

	RefreshControls();
	
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(BLK_MARK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lclist.InsertColumn(BLK_ID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lclist.InsertColumn(BLK_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(BLK_UNIQUE, theApp.multiLang->GetTextItem(TDC_UNIQUE_NUMBER), LVCFMT_CENTER);
	m_lclist.InsertColumn(BLK_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lclist.InsertColumn(BLK_ACCESS, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER);
	m_lclist.InsertColumn(BLK_REGDATE, theApp.multiLang->GetTextItem(TDS_REGDATE), LVCFMT_CENTER);

	if(!LoadListColumnWidth(m_lclist, "View Blacklist")) OnBtResetColumn();
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 

	
	CRect rt;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowRect(&rt);
	ScreenToClient(&rt);
	GetDlgItem(IDC_ST_FINDKEY)->MoveWindow(rt.right + 5, rt.top + 2, 100, 17);

	InitializeData();

	after_initial = true;
	UpdateData(FALSE);
}

void CViewBlacklist::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	SaveListColumnWidth(m_lclist, "View Blacklist");
	CFormView::OnDestroy();
}

void CViewBlacklist::InitializeData()
{
	// 일단 속 싹 비우고
	m_lclist.DeleteAllItems();

	if(!sc.blacklist) return; // 블랙리스트 관리시만 리스트 표시

	// 블랙리스트는 모두 표시됨
	CString	str;
	CString	strQ;
	CString	strScope;

	strQ.Format("where L_Blacklist = 1 ");

	strQ += " order by L_ID ";

	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("tUser", 6, strQ,
					"L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
					"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
					"C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
					"C_RegDate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate);
	int nItem = 0;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lclist.InsertItem(nItem, "");
			m_lclist.SetItemText(nItem, BLK_ID, Val2Str(d_id, sc.uidCipher));
			m_lclist.SetItemText(nItem, BLK_NAME, d_name);
			m_lclist.SetItemText(nItem, BLK_UNIQUE, d_unique);
			if(d_type == USER_EMPLOYE)
				str = theApp.multiLang->GetTextItem(TDS_USER);
			else if(d_type == USER_VISITOR)
				str = theApp.multiLang->GetTextItem(TDS_VISITOR);
			else
				str = "";
			m_lclist.SetItemText(nItem, BLK_CLASS, str);
			m_lclist.SetItemText(nItem, BLK_ACCESS, GetCodeNameString(sc.listAccess, d_access));
			str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
				&d_regdate[0], &d_regdate[4], &d_regdate[6], &d_regdate[8], &d_regdate[10], &d_regdate[12]);
			m_lclist.SetItemText(nItem, BLK_REGDATE, str);
			nItem ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tUser,tEmploye] Fail to get Employe List.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	// List Sort
	m_lclist.SortTextItems(1, TRUE);
}

HBRUSH CViewBlacklist::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewBlacklist::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	// TODO: Add your message handler code here
	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;
		// View Title Width 확대
		GetClientRect(&rcClient);
		
		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left, rcControl.bottom-rcControl.top);

		// View List Width, Height 확대
		m_lclist.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_lclist.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

		// Reset Button 위치
		m_btnResetColumn.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top, rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);
	}	
}

void CViewBlacklist::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	CInfoBlacklistDlg	dlg;

	dlg.d_id = atol(m_lclist.GetItemText(pNMListView->iItem, 1));
	dlg.procType = JOB_PROC_MODIFY;

	dlg.DoModal();
	
	*pResult = 0;
}

// 리스트 및 관련 정보(지문)만 추가함. DB실제 추가는 수행하는 곳에서 행하세요
bool CViewBlacklist::InsertViewItemWithID(long id, bool sort)
{
	// 추가된놈 정보 읽어서 올리자
	d_id = id;
	bool bResult = true;
	CString	str;
	str.Format(" where L_ID = %d", d_id);

	BYTE retVal = theApp.udb.dbRecordRead("tUser", 5, str,
					"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
					"C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
					"C_RegDate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate);
	if(retVal == RSP_OK)
	{
		// 블랙리스트는 무조건 추가하여 보이도록 함
		m_lclist.InsertItem(0, "");
		m_lclist.SetItemText(0, BLK_ID, Val2Str(d_id, sc.uidCipher));
		m_lclist.SetItemText(0, BLK_NAME, d_name);
		m_lclist.SetItemText(0, BLK_UNIQUE, d_unique);
		if(d_type == USER_EMPLOYE)
			str = theApp.multiLang->GetTextItem(TDS_USER);
		else if(d_type == USER_VISITOR)
			str = theApp.multiLang->GetTextItem(TDS_VISITOR);
		else
			str = "";
		m_lclist.SetItemText(0, BLK_CLASS, str);
		m_lclist.SetItemText(0, BLK_ACCESS, GetCodeNameString(sc.listAccess, d_access));

		str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
			&d_regdate[0], &d_regdate[4], &d_regdate[6], &d_regdate[8], &d_regdate[10], &d_regdate[12]);
		m_lclist.SetItemText(0, BLK_REGDATE, str);
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tUser,tEmploye] Fail to Insert Blacklist Item.!!!");
		bResult = false;
	}
	return bResult;
}

// 리스트 및 관련 정보(지문)만 변경함. DB실제 변경은 수행하는 곳에서 행하세요
bool CViewBlacklist::ModifyViewItemWithID(long id, bool sort)
{
	d_id = id;
	bool bResult = true;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem < 0) // 없다 ==>추가해
	{
		bResult = InsertViewItemWithID(d_id, sort);
		return bResult;
	}
	// DB읽어서 기존 정보 수정
	CString	str;
	str.Format(" where L_ID = %d ", d_id);
	BYTE retVal = theApp.udb.dbRecordRead("tUser", 5, str,
					"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
					"C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
					"C_RegDate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate);
	if(retVal == RSP_OK)
	{
		m_lclist.SetItemText(nItem, BLK_NAME, d_name);
		m_lclist.SetItemText(nItem, BLK_UNIQUE, d_unique);
		if(d_type == USER_EMPLOYE)
			str = theApp.multiLang->GetTextItem(TDS_USER);
		else if(d_type == USER_VISITOR)
			str = theApp.multiLang->GetTextItem(TDS_VISITOR);
		else
			str = "";
		m_lclist.SetItemText(nItem, BLK_CLASS, str);
		m_lclist.SetItemText(nItem, BLK_ACCESS, GetCodeNameString(sc.listAccess, d_access));

		str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
			&d_regdate[0], &d_regdate[4], &d_regdate[6], &d_regdate[8], &d_regdate[10], &d_regdate[12]);
		m_lclist.SetItemText(nItem, BLK_REGDATE, str);
		m_lclist.SetCheck(nItem, TRUE); // 정보 변경시 자동 체크
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tUser,tEmploye] Fail to Modify Blacklist Item.!!!");
		bResult = false;
	}
	return bResult;
}

// 리스트 및 관련 정보(지문)만 삭제함. DB실제 삭제는 수행하는 곳에서 행하세요
bool CViewBlacklist::DeleteViewItemWithID(long id)
{
	d_id = id;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem >= 0) m_lclist.DeleteItem(nItem);
	
	DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
	return true;
}

void CViewBlacklist::DeleteCheckedBlacklist()
{
	if(m_lclist.GetNextCheckedItem(0) == -1) {AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CDeleteConfirmDlg	dlg;
	dlg.jobType = JOB_CLASS_BLACKLIST;
	dlg.pViewList = &m_lclist;
	if(dlg.DoModal() == IDCANCEL) return;

	CString str;
	bool bResult = true;
	int nItem = 0;
	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		d_id = atol(m_lclist.GetItemText(nItem, BLK_ID));
		str = m_lclist.GetItemText(nItem, BLK_CLASS);
		if(str == theApp.multiLang->GetTextItem(TDS_USER))
		{
			if(DBDeleteEmploye(d_id))
			{
				DeleteViewItemWithID(d_id);
				InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, d_id, NONE_DEFINED, NONE_DEFINED);
			}
			else
			{
				bResult = false;
				break;
			}
		}
		else if(str == theApp.multiLang->GetTextItem(TDS_VISITOR))
		{
			if(DBDeleteVisitor(d_id))
			{
				DeleteViewItemWithID(d_id);
			}
			else
			{
				bResult = false;
				break;
			}
		}
	}

	if(bResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	}
	return;
}

BOOL CViewBlacklist::SortListItem(long col, BOOL bAscending)
{
	return(m_lclist.SortTextItems(col, bAscending));
}

int CViewBlacklist::GetListItemCount()
{
	return m_lclist.GetItemCount();
}

int	CViewBlacklist::GetListItemWithID(long id, int col, CString &str)
{
	str = "";

	int nItem = m_lclist.GetItemWithID(id);
	if(nItem >= 0)
	{
		str = m_lclist.GetItemText(nItem, col);
	}
	return nItem;
}

CString CViewBlacklist::GetItemString(long nItem, int col)
{
	CString str;
	str = m_lclist.GetItemText(nItem, col);
	return str;
}

void CViewBlacklist::GetIDName(int nItem, CString& strID, CString& strName)
{
	strID = m_lclist.GetItemText(nItem, BLK_ID);
	strName = m_lclist.GetItemText(nItem, BLK_NAME);
}

long CViewBlacklist::GetIndex(LPCSTR str, long idxCol)
{
	CString strCol;
	long nCount = m_lclist.GetItemCount();
	for(int i = 0; i < nCount; i++)
	{
		strCol = m_lclist.GetItemText(i, idxCol);
		if(strCol == str) return i;
	}
	return (-1);
}


LRESULT CViewBlacklist::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	long	uid;
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	if(ph.Command == CMD_BROADCAST_SYNCH_DATA)
	{
		if(ph.ClientID == sc.cid)
		{
			return 0L;	// 본인것 제외
		}

		if(ph.Param1 == JOB_CLASS_BLACKLIST)
		{
			memcpy(&uid, ph.Param3, sizeof uid);
			if(ph.Param2 == JOB_PROC_INSERT) // 블랙리스트 추가
			{
				InsertViewItemWithID(uid);
			}
			else if(ph.Param2 == JOB_PROC_MODIFY) // 블랙리스트 수정
			{
				ModifyViewItemWithID(uid);
			}
			else if(ph.Param2 == JOB_PROC_DELETE) // 블랙리스트 삭제
			{
				DeleteViewItemWithID(uid);
			}
			else if(ph.Param2 == JOB_PROC_RELEASE) // 블랙리스트 해제
			{
				ReleaseBlacklistWithID(uid);
			}
		}
	}
	return 0L;
}

bool CViewBlacklist::ReleaseBlacklistWithID(long id)
{
	// 블랙리스트 뷰에서 샂게하고 사원 및 방문객뷰에 살림
	bool bResult = true;

	CString str;

	int nItem = m_lclist.GetItemWithID(id);
	if(nItem >= 0)
	{
		str = m_lclist.GetItemText(nItem, BLK_CLASS);
		if(str == theApp.multiLang->GetTextItem(TDS_USER))
		{
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InsertViewItemWithID(id);
		}
		else if(str == theApp.multiLang->GetTextItem(TDS_VISITOR))
		{
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->InsertViewItemWithID(id);
		}
		m_lclist.DeleteItem(nItem);
	}
	return bResult;
}

void CViewBlacklist::OnChangeEditFind() 
{
	((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_INPUT));
	return;
}

void CViewBlacklist::OnSetfocusEditFind() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID)) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}

bool CViewBlacklist::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = BLK_UNIQUE; // ID/이름/고유번호 까지만 검색
	int nFindIdx = -1;
	int nCount = m_lclist.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			for(int col = 1; col <= nFindColumn; col++)
			{
				strColumn = m_lclist.GetItemText(i, col);
				strColumn.MakeLower();
				if(strColumn.Find(strFindKey) >= 0)
				{
					nFindIdx = i;
					break;
				}
			}
			if(nFindIdx >= 0) break;
		}
	}
	else // 역방향
	{
		for(i = baseIndex; i >= 0; i --)
		{
			for(int col = 1; col <= nFindColumn; col++)
			{
				strColumn = m_lclist.GetItemText(i, col);
				strColumn.MakeLower();
				if(strColumn.Find(strFindKey) >= 0)
				{
					nFindIdx = i;
					break;
				}
			}
			if(nFindIdx >= 0) break;
		}
	}

	// 선택모두 해제
	for(i = 0; i< nCount; i++)
	{
		m_lclist.SetItemState(i, 0, LVIS_FOCUSED);
		m_lclist.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lclist.EnsureVisible(nFindIdx, TRUE);
		m_lclist.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lclist.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lclist.SetSelectionMark(nFindIdx);

		m_lclist.SetFocus();
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_CONTINUE));
	}
	else // 찾는 Item없음
	{
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}
	return true;
}

BOOL CViewBlacklist::PreTranslateMessage(MSG* pMsg) 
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
				nSelectedItem = m_lclist.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
				else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
				FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
			}
			else // Key Down ==> 역방향
			{
				nSelectedItem = m_lclist.GetFirstSelectedItem(true); // 순방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = m_lclist.GetItemCount()-1; // 마지막 부터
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
			else if(pMsg->hwnd == m_lclist.m_hWnd)
			{
				int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
				if(nItem != -1)
				{
					CInfoBlacklistDlg	dlg;

					dlg.d_id = atol(m_lclist.GetItemText(nItem, 1));
					dlg.procType = JOB_PROC_MODIFY;
					dlg.DoModal();
					return TRUE;
				}
			}
		}
		else
		{
			if(pMsg->hwnd == m_lclist.m_hWnd)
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
	return CFormView::PreTranslateMessage(pMsg);
}


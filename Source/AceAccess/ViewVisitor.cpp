// ViewVisitor.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ViewVisitor.h"
#include "MainFrm.h"
#include "GlobalFunc.h"
#include "Util.h"
#include "InfoVisitorDlg.h"
#include "ViewBlacklist.h"
#include "DeleteConfirmDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CViewVisitor

IMPLEMENT_DYNCREATE(CViewVisitor, CFormView)

void CViewVisitor::RefreshControls()
{
	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_VISITOR_INFO))
		.SetFontSize(16).SetFontBold(true);
	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Text 변경
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_EDIT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID));

	CRect rt;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowRect(&rt);
	ScreenToClient(&rt);
	GetDlgItem(IDC_ST_FINDKEY)->MoveWindow(rt.right + 5, rt.top + 2, 100, 17);
}

CViewVisitor::CViewVisitor()
	: CFormView(CViewVisitor::IDD)
{
	//{{AFX_DATA_INIT(CViewVisitor)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	after_initial = 0;
}

CViewVisitor::~CViewVisitor()
{
}

void CViewVisitor::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewVisitor)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewVisitor, CFormView)
	//{{AFX_MSG_MAP(CViewVisitor)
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
// CViewVisitor diagnostics

#ifdef _DEBUG
void CViewVisitor::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewVisitor::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewVisitor message handlers
void CViewVisitor::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 25); // Check Column
	m_lclist.SetColumnWidth(1, 80);
	m_lclist.SetColumnWidth(2, 100);
	m_lclist.SetColumnWidth(3, 120);
	m_lclist.SetColumnWidth(4, 100);
	m_lclist.SetColumnWidth(5, 120);
	m_lclist.SetColumnWidth(6, 100);
	m_lclist.SetColumnWidth(7, 100);
	m_lclist.SetColumnWidth(8, 100);
	m_lclist.SetColumnWidth(9, 130);
	m_lclist.SetColumnWidth(10, 130);
}

void CViewVisitor::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();

	RefreshControls();

	theApp.pSocket->RegisterWnd(this->m_hWnd);
	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_SOCIALID), LVCFMT_CENTER);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_VISITOR_COMPANY), LVCFMT_CENTER);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_VISITOR_INFO), LVCFMT_CENTER);
	m_lclist.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER);
	m_lclist.InsertColumn(7, theApp.multiLang->GetTextItem(TDS_VISIT_BRANCH), LVCFMT_CENTER);
	m_lclist.InsertColumn(8, theApp.multiLang->GetTextItem(TDS_VISIT_DEPARTMENT), LVCFMT_CENTER);

	m_lclist.InsertColumn(9, theApp.multiLang->GetTextItem(TDS_VISIT_PERSON), LVCFMT_CENTER);
	m_lclist.InsertColumn(10, theApp.multiLang->GetTextItem(TDS_VISIT_PURPOSE), LVCFMT_CENTER);

	if(!LoadListColumnWidth(m_lclist, "View Visitor")) OnBtResetColumn();

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 

	InitializeData();

	after_initial = 1;
}

void CViewVisitor::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	SaveListColumnWidth(m_lclist, "View Visitor");
	CFormView::OnDestroy();
}

void CViewVisitor::InitializeData()
{
	// 일단 속 싹 비우고
	m_lclist.DeleteAllItems();

	// 기본 정보 DB에서 모조리 읽어서 올리자(지문, 사진은 AceAccess에서 별도처리)
	bool bResult = true;
	CString	str;

	if(sc.logon.auth.mgrScope == 2) // 전체
	{
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID ", USER_VISITOR);
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장
	{
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Office = '%s' or b.C_Office = '%s') ", USER_VISITOR, NONE_DEFINED, sc.logon.cOffice);
	}
	else // 부서
	{
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Post = '%s' or b.C_Post = '%s') ", USER_VISITOR, NONE_DEFINED, sc.logon.cPost);
	}

	if(sc.blacklist)
	{
		str += " and a.L_BlackList = 0";
	}

	str += " order by a.C_RegDate"; // 최종 방문 등록 일자 순

	BYTE retVal = theApp.udb.dbFetchRead("tUser a, tVisitor b", 10, str,
					"a.L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
					"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"a.C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
					"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
					"b.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
					"b.C_Target", COL_VCHAR, d_target, sizeof d_target, &l_target,
					"b.C_Goal", COL_VCHAR, d_goal, sizeof d_goal, &l_goal,
					"b.C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
					"b.C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info);
	int nItem = 0;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lclist.InsertItem(nItem, "");
			m_lclist.SetItemText(nItem, 1, Val2Str(d_id, sc.uidCipher));
			m_lclist.SetItemText(nItem, 2, d_name);
			m_lclist.SetItemText(nItem, 3, d_unique);
			m_lclist.SetItemText(nItem, 4, d_company);
			m_lclist.SetItemText(nItem, 5, d_info);
			m_lclist.SetItemText(nItem, 6, GetCodeNameString(sc.listAccess, d_accessgroup));
			m_lclist.SetItemText(nItem, 7, GetCodeNameString(sc.listOffice, d_office));
			m_lclist.SetItemText(nItem, 8, GetCodeNameString(sc.listPost, d_post));
			m_lclist.SetItemText(nItem, 9, d_target);
			m_lclist.SetItemText(nItem, 10, d_goal);
			nItem++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tUser,tVisitor] Fail to get Visitor List.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	// List Sort
	m_lclist.SortTextItems(1, TRUE);

	CString strMsg;
	m_nTotalVisitorCount = nItem;
	strMsg.Format("%s : [%d]", theApp.multiLang->GetTextItem(TDS_ALL), m_nTotalVisitorCount);
	GetDlgItem(IDC_ST_USERCOUNT)->SetWindowText(strMsg);

}

int	CViewVisitor::GetListItemWithID(long id, int col, CString &str)
{
	str = "";

	int nItem = m_lclist.GetItemWithID(id);
	if(nItem >= 0)
	{
		str = m_lclist.GetItemText(nItem, col);
	}
	return nItem;
}

CString CViewVisitor::GetItemString(long nItem, int col)
{
	CString str;
	str = m_lclist.GetItemText(nItem, col);
	return str;
}

HBRUSH CViewVisitor::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CViewVisitor::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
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
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top , rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);

		//UserCount
		GetDlgItem(IDC_ST_USERCOUNT)->MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10 - 200, rcControl.top + 5, rcControl.right-rcControl.left, 17);
	}	
}

void CViewVisitor::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CInfoVisitorDlg	dlg;
	dlg.d_id = atol(m_lclist.GetItemText(pNMListView->iItem, 1));
	dlg.procType = JOB_PROC_MODIFY;
	dlg.DoModal();

	*pResult = 0;
}

bool CViewVisitor::InsertViewItemWithID(long id)
{
	// 추가된놈 정보 읽어서 올리자(단 관리권한에 따라 내가 볼수 있는것만)
	d_id = id;
	bool bResult = true;
	CString	str;
	str.Format(" where a.L_ID = %d and a.L_ID = b.L_UID", d_id);
	BYTE retVal = theApp.udb.dbRecordRead("tUser a, tVisitor b", 9, str,
					"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"a.C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
					"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
					"b.C_Post", COL_CHAR, d_post, sizeof d_post, &l_post,
					"b.C_Target", COL_VCHAR, d_target, sizeof d_target, &l_target,
					"b.C_Goal", COL_VCHAR, d_goal, sizeof d_goal, &l_goal,
					"b.C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
					"b.C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info);
	if(retVal == RSP_OK)
	{
		// 로그온 사용자 작업 범위에 맞춰 해당할 시만 추가함(타사업장, 타부서는 추가안함) ==> by kks
		bool bInsert = false;
		if(sc.logon.auth.mgrScope == 2) // 전체
		{
			bInsert = true; // 무조건 삽입
		}
		else if(sc.logon.auth.mgrScope == 1) //사업장
		{
			if(!strcmp(d_office, sc.logon.cOffice) || !strcmp(d_office, NONE_DEFINED)) bInsert = true; // 동일사업장 or 미지정
		}
		else if(sc.logon.auth.mgrScope == 0) // 부서
		{
			if(!strcmp(d_post, sc.logon.cPost) || !strcmp(d_post, NONE_DEFINED)) bInsert = true; // 동일부서 or 미지정
		}

		if(bInsert)
		{
			m_lclist.InsertItem(0, "");
			m_lclist.SetItemText(0, 1, Val2Str(d_id, sc.uidCipher));
			m_lclist.SetItemText(0, 2, d_name);
			m_lclist.SetItemText(0, 3, d_unique);
			m_lclist.SetItemText(0, 4, d_company);
			m_lclist.SetItemText(0, 5, d_info);
			m_lclist.SetItemText(0, 6, GetCodeNameString(sc.listAccess, d_accessgroup));
			m_lclist.SetItemText(0, 7, GetCodeNameString(sc.listOffice, d_office));
			m_lclist.SetItemText(0, 8, GetCodeNameString(sc.listPost, d_post));
			m_lclist.SetItemText(0, 9, d_target);
			m_lclist.SetItemText(0, 10, d_goal);
//			m_lclist.SortTextItems(0, TRUE);

			CString strMsg;
			m_nTotalVisitorCount++;
			strMsg.Format("%s : [%d]", theApp.multiLang->GetTextItem(TDS_ALL), m_nTotalVisitorCount);
			GetDlgItem(IDC_ST_USERCOUNT)->SetWindowText(strMsg);
		}
	}
	else
	{
		str.Format("Fail to get UserInfo for Insert Visitor.!!! (UserID : %s)", Val2Str(id, sc.uidCipher));
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(str);
		bResult = false;
	}

	// 지문 정보 읽어서 리스트 추가하자
	if(sc.initFastSearch == true)
	{
		str.Format(" where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordRead("iUserFinger", 2, str,
			"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
			"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retVal == RSP_OK)
		{
			// Finger Data 추가
			if(l_textfir > 0)
			{
				UCBioAPI_FIR_TEXTENCODE	tFIR;
				tFIR.IsWideChar = d_iswidechar;
				tFIR.TextFIR = (char*)d_textfir;
				UCBioAPI_INPUT_FIR inFIR;
				inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
				inFIR.InputFIR.TextFIR = &tFIR;
				
				UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);
			}
		}
		else if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:iUserFinger] Fail to Insert Visitor Item.!!!");
			bResult = false;
		}
	}
//	m_lclist.SortTextItems(1, TRUE);	//hwang: 20150902 - 방문객 많을 경우 정렬하면 느려질수 있어서 주석처리 함.
	return bResult;
}

bool CViewVisitor::ChangeBlacklistWithID(long id)
{
	// 사용자 뷰에서 삭제하고 블랙리스트 뷰에 추가함.
	bool bResult = true;

	d_id = id;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem >= 0) m_lclist.DeleteItem(nItem);

	((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->InsertViewItemWithID(d_id);

	return bResult;
}

bool CViewVisitor::ModifyViewItemWithID(long id)
{
	d_id = id;
	bool bResult = true;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem < 0) // 없다 ==>추가해
	{
		bResult = InsertViewItemWithID(d_id);
		return bResult;
	}
	// DB읽어서 기존 정보 수정
	CString	str;
	str.Format(" where a.L_ID = %d and a.L_ID = b.L_UID", d_id);
	BYTE retVal = theApp.udb.dbRecordRead("tUser a, tVisitor b", 9, str,
					"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"a.C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
					"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
					"b.C_Post", COL_CHAR, d_post, sizeof d_post, &l_post,
					"b.C_Target", COL_VCHAR, d_target, sizeof d_target, &l_target,
					"b.C_Goal", COL_VCHAR, d_goal, sizeof d_goal, &l_goal,
					"b.C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
					"b.C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info);
	if(retVal == RSP_OK)
	{
		// 로그온 사용자 작업 범위에 맞춰 해당할 시만 추가함(타사업장, 타부서는 추가안함) ==> by kks
		bool bInsert = false;
		if(sc.logon.auth.mgrScope == 2) // 전체
		{
			bInsert = true; // 무조건 삽입
		}
		else if(sc.logon.auth.mgrScope == 1) //사업장
		{
			if(!strcmp(d_office, sc.logon.cOffice) || !strcmp(d_office, NONE_DEFINED)) bInsert = true; // 동일사업장 or 미지정
		}
		else if(sc.logon.auth.mgrScope == 0) // 부서
		{
			if(!strcmp(d_post, sc.logon.cPost) || !strcmp(d_post, NONE_DEFINED)) bInsert = true; // 동일부서 or 미지정
		}
		if(bInsert)
		{
			m_lclist.SetItemText(nItem, 2, d_name);
			m_lclist.SetItemText(nItem, 3, d_unique);
			m_lclist.SetItemText(nItem, 4, d_company);
			m_lclist.SetItemText(nItem, 5, d_info);
			m_lclist.SetItemText(nItem, 6, GetCodeNameString(sc.listAccess, d_accessgroup));
			m_lclist.SetItemText(nItem, 7, GetCodeNameString(sc.listOffice, d_office));
			m_lclist.SetItemText(nItem, 8, GetCodeNameString(sc.listPost, d_post));
			m_lclist.SetItemText(nItem, 9, d_target);
			m_lclist.SetItemText(nItem, 10, d_goal);
		}
		else // 삭제
		{
			if(nItem >= 0) m_lclist.DeleteItem(nItem);
		}
	}
	else
	{
		str.Format("Fail to get UserInfo for Modify Visitor.!!! (UserID : %s)", Val2Str(id, sc.uidCipher));
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(str);
		bResult = false;
	}
	
	// 지문 정보 읽어서 리스트 추가하자(우선 기존 지문 삭제하고)
	if(sc.initFastSearch == true)
	{
		DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
		
		str.Format(" where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordRead("iUserFinger", 2, str,
			"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
			"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retVal == RSP_OK)
		{
			// Finger Data 추가
			if(l_textfir > 0)
			{
				UCBioAPI_FIR_TEXTENCODE	tFIR;
				tFIR.IsWideChar = d_iswidechar;
				tFIR.TextFIR = (char*)d_textfir;
				UCBioAPI_INPUT_FIR inFIR;
				inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
				inFIR.InputFIR.TextFIR = &tFIR;
				
				UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);
			}
		}
		else if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:iUserFinger] Fail to Modify Visitor Item.!!!");
			bResult = false;
		}
	}
	return bResult;
}

// 리스트 및 관련 정보(지문)만 삭제함. DB실제 삭제는 수행하는 곳에서 행하세요
bool CViewVisitor::DeleteViewItemWithID(long id)
{
	d_id = id;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem >= 0) m_lclist.DeleteItem(nItem);
	
	DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제

	CString strMsg;
	m_nTotalVisitorCount--;
	strMsg.Format("%s : [%d]", theApp.multiLang->GetTextItem(TDS_ALL), m_nTotalVisitorCount);
	GetDlgItem(IDC_ST_USERCOUNT)->SetWindowText(strMsg);	

	return true;
}

void CViewVisitor::DeleteCheckedVisitor() 
{
	if(m_lclist.GetNextCheckedItem(0) == -1) {AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CDeleteConfirmDlg	dlg;
	dlg.jobType = JOB_CLASS_VISITOR;
	dlg.pViewList = &m_lclist;
	if(dlg.DoModal() == IDCANCEL) return;

	CString str;
	bool bResult = true;
	int nItem = 0;
	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		d_id = atol(m_lclist.GetItemText(nItem, 1));

		// Database 삭제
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
	if(bResult) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	return;
}

int CViewVisitor::GetListItemCount()
{
	return m_lclist.GetItemCount();
}

void CViewVisitor::GetIDName(int nItem, CString& strID, CString& strName)
{
	strID = m_lclist.GetItemText(nItem, VST_ID);
	strName = m_lclist.GetItemText(nItem, VST_NAME);
}

LRESULT CViewVisitor::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	long	uid;
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	if(ph.Command == CMD_BROADCAST_SYNCH_DATA)
	{
		if(ph.ClientID == sc.cid) return 0L;	// 본인것 제외
	
		if(ph.Param1 == JOB_CLASS_VISITOR)
		{
			memcpy(&uid, ph.Param3, sizeof uid);
			if(ph.Param2 == JOB_PROC_INSERT)  // 추가
			{
				InsertViewItemWithID(uid);
			}
			else if(ph.Param2 == JOB_PROC_MODIFY) // 수정
			{
				ModifyViewItemWithID(uid);
			}
			else if(ph.Param2 == JOB_PROC_DELETE) // 삭제
			{
				DeleteViewItemWithID(uid);
			}
			else if(ph.Param2 == JOB_PROC_BLACKLIST) // 블랙리스트 처리
			{
				ChangeBlacklistWithID(uid);
			}
		}
	}
	return 0L;
}

void CViewVisitor::OnChangeEditFind() 
{
	((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_INPUT));
	return;
}

void CViewVisitor::OnSetfocusEditFind() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID)) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}

bool CViewVisitor::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = VST_UNIQUE; // ID/이름/고유번호 까지만 검색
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

BOOL CViewVisitor::PreTranslateMessage(MSG* pMsg) 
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
					CInfoVisitorDlg	dlg;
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


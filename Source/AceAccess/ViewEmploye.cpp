// ViewEmploye.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ViewEmploye.h"
#include "MainFrm.h"
#include "GlobalFunc.h"
#include "Util.h"
#include "InfoEmployeDlg.h"
#include "ViewBlacklist.h"
#include "DeleteConfirmDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CViewEmploye

IMPLEMENT_DYNCREATE(CViewEmploye, CFormView)

void CViewEmploye::RefreshControls()
{
	// View Text 변경

	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_USER_INFO))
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

CViewEmploye::CViewEmploye()
	: CFormView(CViewEmploye::IDD)
{
	//{{AFX_DATA_INIT(CViewEmploye)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	after_initial = false;
}

CViewEmploye::~CViewEmploye()
{
}

void CViewEmploye::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewEmploye)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewEmploye, CFormView)
	//{{AFX_MSG_MAP(CViewEmploye)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_WM_SIZE()
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_EN_SETFOCUS(IDC_EDIT_FIND, OnSetfocusEditFind)
	ON_EN_CHANGE(IDC_EDIT_FIND, OnChangeEditFind)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewEmploye diagnostics

#ifdef _DEBUG
void CViewEmploye::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewEmploye::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewEmploye message handlers
void CViewEmploye::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 25); // Check Column
	m_lclist.SetColumnWidth(1, 80);
	m_lclist.SetColumnWidth(2, 100);
	m_lclist.SetColumnWidth(3, 120);
	m_lclist.SetColumnWidth(4, 85);
	m_lclist.SetColumnWidth(5, 85);
	m_lclist.SetColumnWidth(6, 85);
	m_lclist.SetColumnWidth(7, 85);
	m_lclist.SetColumnWidth(8, 85);
	m_lclist.SetColumnWidth(9, 85);
	m_lclist.SetColumnWidth(10, 85);
	m_lclist.SetColumnWidth(11, 85);
	m_lclist.SetColumnWidth(EMP_FP, 50);
	m_lclist.SetColumnWidth(EMP_CARD, 50);
	m_lclist.SetColumnWidth(EMP_FACE, 50);
//	m_lclist.SetColumnWidth(EMP_MOBILEKEY, 50);
}

void CViewEmploye::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();

	RefreshControls();
	
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	m_lclist.m_szListName = "IndexUser";
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(EMP_MASK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lclist.InsertColumn(EMP_ID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_UNIQUE, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_OFFICE, theApp.multiLang->GetTextItem(TDS_BRANCH), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_POST, theApp.multiLang->GetTextItem(TDS_DEPARTMENT), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_STAFF, theApp.multiLang->GetTextItem(TDS_TITLE), LVCFMT_CENTER);


	m_lclist.InsertColumn(EMP_AUTHORITY, theApp.multiLang->GetTextItem(TDS_AUTHORITY), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_ACCESS, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER);

	m_lclist.InsertColumn(EMP_WORK, theApp.multiLang->GetTextItem(TDS_CODE_TA), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_MEAL, theApp.multiLang->GetTextItem(TDS_CODE_MEAL), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_MONEY, theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL), LVCFMT_CENTER);


	m_lclist.InsertColumn(EMP_FP, theApp.multiLang->GetTextItem(TDS_FINGERPRINT_COUNT), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_CARD, theApp.multiLang->GetTextItem(TDS_CARD_COUNT), LVCFMT_CENTER);//theApp.multiLang->GetTextItem(TDS_CARDCOUNT), LVCFMT_CENTER);
	m_lclist.InsertColumn(EMP_FACE, theApp.multiLang->GetTextItem(TDS_FACE_COUNT), LVCFMT_CENTER);//theApp.multiLang->GetTextItem(TDS_CARDCOUNT), LVCFMT_CENTER);
//	m_lclist.InsertColumn(EMP_MOBILEKEY, theApp.multiLang->GetTextItem(TDC_MOBILEKEY), LVCFMT_CENTER);

	if(!LoadListColumnWidth(m_lclist, "View Employe")) OnBtResetColumn();
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 
	
	InitializeData();

	after_initial = true;
	UpdateData(FALSE);

}

void CViewEmploye::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	SaveListColumnWidth(m_lclist, "View Employe");
	CFormView::OnDestroy();
}

void CViewEmploye::InitializeData()
{
	// 일단 속 싹 비우고
	m_lclist.DeleteAllItems();

	// 기본 정보 DB에서 모조리 읽어서 올리자(지문, 사진은 AceAccess에서 별도처리)
	if(sc.logon.auth.outEmploye == 0) return; // 출력 권한자만 볼수있음

	// 미지정 사업장 혹은 부서는 모두 표시됨
	CString	str;
	CString	strScope;

	if(sc.logon.auth.mgrScope == 2) // 전체
	{
		//str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID ", USER_EMPLOYE);

#if 1	//hwang
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2", USER_EMPLOYE);
#else
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and a.L_ID = f.uid2", USER_EMPLOYE);
#endif
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장
	{
		////str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Office = '%s' or b.C_Office = '%s') ", USER_EMPLOYE, NONE_DEFINED, sc.logon.cOffice);
		//str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and (b.C_Office = '%s' or b.C_Office = '%s') and a.L_ID = f.uid2", USER_EMPLOYE, NONE_DEFINED, sc.logon.cOffice);
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and (b.C_Office = '%s' or b.C_Office = '%s')", USER_EMPLOYE, NONE_DEFINED, sc.logon.cOffice);
	}
	else // 부서
	{
		////str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Post = '%s' or b.C_Post = '%s') ", USER_EMPLOYE, NONE_DEFINED, sc.logon.cPost);
		//str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and (b.C_Post = '%s' or b.C_Post = '%s') and a.L_ID = f.uid2", USER_EMPLOYE, NONE_DEFINED, sc.logon.cPost);
		str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and (b.C_Post = '%s' or b.C_Post = '%s')", USER_EMPLOYE, NONE_DEFINED, sc.logon.cPost);
	}

	if(sc.blacklist)
	{
		str += " and a.L_BlackList = 0";
	}

	str += " order by a.L_ID"; // ID 순으로 

	d_cardCount=0;
	memset(d_faceA, 0, sizeof(d_faceA));
	memset(d_textfir, 0, sizeof(d_textfir));

	bool bResult = true;
	long nCol = 15;
	//BYTE retVal = theApp.udb.dbFetchRead("tUser a, tEmploye b", nCol, str,

	// SQL에서는 되는데 Oracle에서는 안됨
	// 	BYTE retVal = theApp.udb.dbFetchRead("tUser a, tEmploye b,(select uc.ccount as ccount, u.L_ID as uid from tUser u \
// 										  left outer join (select count(c_cardnum) as ccount, L_UID from iusercard group by L_UID) uc on u.L_ID=uc.L_UID) c, \
// 										  (select uf.L_isWideChar as isWideChar, uf.B_TextFIR as textFIR, u.L_ID as uid from tuser u left outer join iuserfinger uf on u.L_ID=uf.L_UID) d,\
// 										  (select ufa.B_Face as Face, u.L_ID as uid from tuser u left outer join iUserFace ufa on u.L_ID=ufa.L_UID) e", nCol, str, // 지문, 카드 유무 확인

	    // Oracle에서도 됨
#if 1	//hwang
		BYTE retVal = theApp.udb.dbFetchRead("tUser a, tEmploye b, \
																	 (select uc.ccount as ccount, u.L_ID as uid2 from tUser u left outer join (select count(c_cardnum) as ccount, L_UID from iusercard group by L_UID) uc on u.L_ID=uc.L_UID) c, \
																	 (select uf.L_isWideChar as isWideChar, uf.B_TextFIR as textFIR, u.L_ID as uid2 from tuser u left outer join iuserfinger uf on u.L_ID=uf.L_UID) d, \
																	 (select ufa.B_Face as Face, u.L_ID as uid2 from tuser u left outer join iUserFace ufa on u.L_ID=ufa.L_UID) e", nCol, str, // 지문, 카드 유무 확인
#else
		BYTE retVal = theApp.udb.dbFetchRead("tUser a, tEmploye b, \
										 (select uc.ccount as ccount, u.L_ID as uid2 from tUser u left outer join (select count(c_cardnum) as ccount, L_UID from iusercard group by L_UID) uc on u.L_ID=uc.L_UID) c, \
										  (select uf.L_isWideChar as isWideChar, uf.B_TextFIR as textFIR, u.L_ID as uid2 from tuser u left outer join iuserfinger uf on u.L_ID=uf.L_UID) d, \
										  (select ufa.B_Face as Face, u.L_ID as uid2 from tuser u left outer join iUserFace ufa on u.L_ID=ufa.L_UID) e, \
										  (select umk.B_UUID as UUID, u.L_ID as uid2 from tuser u left outer join iUserMobileKey umk on u.L_ID=umk.L_UID) f", nCol, str, // 지문, 카드 유무 확인
#endif

					"a.L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
					"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"a.C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
					"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
					"b.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
					"b.C_Staff", COL_VCHAR, d_staff, sizeof d_staff, &l_staff,
					"b.C_Authority", COL_CHAR, d_authority, sizeof d_authority, &l_authority,
					"b.C_Work", COL_CHAR, d_work, sizeof d_work, &l_work,
					"b.C_Meal", COL_CHAR, d_meal, sizeof d_meal, &l_meal,
					"b.C_Money", COL_CHAR, d_money, sizeof d_money, &l_money,
					"ccount", COL_LONG, &d_cardCount, sizeof d_cardCount, &l_cardCount,
					"isWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"textFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir,
					"Face", COL_LVBINARY, d_faceA, sizeof(d_faceA), &l_faceA);//,
			//		"f.UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);

	int nItem = 0;
	while(retVal == RSP_OK)
	{
		memset(d_name, 0x00, sizeof(d_name));
		memset(d_textfir, 0x00, sizeof(d_textfir));
		memset(d_faceA, 0, sizeof(d_faceA));
		memset(d_uuid, 0x00, sizeof(d_uuid));

		d_cardCount=0;
		d_iswidechar=0;
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lclist.InsertItem(nItem, "");
			m_lclist.SetItemText(nItem, EMP_ID, Val2Str(d_id, sc.uidCipher));
			m_lclist.SetItemText(nItem, EMP_NAME, d_name);
			m_lclist.SetItemText(nItem, EMP_UNIQUE, d_unique);
			m_lclist.SetItemText(nItem, EMP_OFFICE, GetCodeNameString(sc.listOffice, d_office));
			m_lclist.SetItemText(nItem, EMP_POST, GetCodeNameString(sc.listPost, d_post));
			m_lclist.SetItemText(nItem, EMP_STAFF, GetCodeNameString(sc.listStaff, d_staff));
			m_lclist.SetItemText(nItem, EMP_AUTHORITY, GetCodeNameString(sc.listAuthority, d_authority));
			m_lclist.SetItemText(nItem, EMP_ACCESS, GetCodeNameString(sc.listAccess, d_access));
			m_lclist.SetItemText(nItem, EMP_WORK, GetCodeNameString(sc.listWork, d_work));
			m_lclist.SetItemText(nItem, EMP_MEAL, GetCodeNameString(sc.listMeal, d_meal));
			m_lclist.SetItemText(nItem, EMP_MONEY, GetCodeNameString(sc.listMoney, d_money));

			// 지문 카운트 가져오기	
			UCBioAPI_FIR_TEXTENCODE	tFIR;
			tFIR.IsWideChar = d_iswidechar;
			tFIR.TextFIR = (char*)d_textfir;
			UCBioAPI_INPUT_FIR inFIR;
			inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			inFIR.InputFIR.TextFIR = &tFIR;
			UCBioAPI_EXPORT_DATA_PTR	m_pExportData;
			m_pExportData = new UCBioAPI_EXPORT_DATA;
			memset(m_pExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
			UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, m_pExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);

			CString strTemp;
			strTemp.Format("%d",m_pExportData->FingerNum);
			m_lclist.SetItemText(nItem, EMP_FP, strTemp);
			delete m_pExportData;

			// 카드 개수
			strTemp.Format("%d",d_cardCount);
			m_lclist.SetItemText(nItem, EMP_CARD, strTemp);
			// 얼굴 개수
			FACE_DATA fd; memset(&fd, 0, sizeof(fd));
			memcpy(&fd, d_faceA, sizeof(fd));
			if(fd.FaceNumber < 0) fd.FaceNumber = 0;
			strTemp.Format("%d", fd.FaceNumber);
			m_lclist.SetItemText(nItem, EMP_FACE, strTemp);	

// 			//모바일키 
// 			if( strlen((char *)d_uuid) > 0 || d_uuid != NULL)
// 			{
// 				strTemp.Format("O");
// 			}
// 			else
// 			{
// 				strTemp.Format("X");
// 			}
// 			m_lclist.SetItemText(nItem, EMP_MOBILEKEY, strTemp);			
			

			nItem ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tUser,tEmploye] Fail to get Employe List.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	CString strMsg;
	nTotalUserCount = nItem;
	strMsg.Format("%s : [%d]", theApp.multiLang->GetTextItem(TDS_ALL), nTotalUserCount);
	GetDlgItem(IDC_ST_USERCOUNT)->SetWindowText(strMsg);

	// List Sort
//	m_lclist.SortTextItems(1, TRUE);		//쿼리에서 ID순으로 order by 되어 있음	by cider 2012.05.16

// 	char szT[20];
// 	CString strT;
// 	strT.Format("abcdefg1234");
// 	EncrytoString(szT, strT);
// strT.Format("%s", szT);
// memset(szT,0,sizeof szT);
// 	DecrytoString(szT, strT);
}

HBRUSH CViewEmploye::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewEmploye::OnSize(UINT nType, int cx, int cy) 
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

		GetDlgItem(IDC_ST_USERCOUNT)->MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10 - 200, rcControl.top + 5, rcControl.right-rcControl.left, 17);
	}	
}

void CViewEmploye::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	CInfoEmployeDlg	dlg;

	dlg.d_id = atol(m_lclist.GetItemText(pNMListView->iItem, 1));
	dlg.procType = JOB_PROC_MODIFY;

	dlg.DoModal();
	
	*pResult = 0;
}

// 리스트 및 관련 정보(지문)만 추가함. DB실제 추가는 수행하는 곳에서 행하세요
bool CViewEmploye::InsertViewItemWithID(long id, bool sort)
{
	// 추가된놈 정보 읽어서 올리자
	d_id = id;
	CString str;

	bool bResult = true;
	
	d_cardCount=0;
	d_iswidechar=0;
	memset(d_textfir, 0x00, sizeof(d_textfir));
	memset(d_faceA, 0, sizeof(d_faceA));

	CString	strQ;
	//strQ.Format(" where a.L_ID = %d and a.L_ID = b.L_UID", d_id);
	strQ.Format(" where a.L_ID = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and a.L_ID = f.uid2", d_id);
	long nCol = 15;

	//BYTE retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b", nCol, strQ, // 기존 조회
	BYTE retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b, (select uc.ccount as ccount, u.L_ID as uid2 from tUser u \
										   left outer join (select count(c_cardnum) as ccount, L_UID from iusercard group by L_UID) uc on u.L_ID=uc.L_UID) c, \
										   (select uf.L_isWideChar as isWideChar, uf.B_TextFIR as textFIR, u.L_ID as uid2 from tuser u left outer join iuserfinger uf on u.L_ID=uf.L_UID) d,\
										   (select ufa.B_Face as Face, u.L_ID as uid2 from tuser u left outer join iUserFace ufa on u.L_ID=ufa.L_UID) e, \
										   (select umk.B_UUID as UUID, u.L_ID as uid2 from tuser u left outer join iUserMobileKey umk on u.L_ID=umk.L_UID) f", nCol, strQ,  // 지문 및 카드 유무 확인
					"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"a.C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
					"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
					"b.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
					"b.C_Staff", COL_VCHAR, d_staff, sizeof d_staff, &l_staff,
					"b.C_Authority", COL_CHAR, d_authority, sizeof d_authority, &l_authority,
					"b.C_Work", COL_CHAR, d_work, sizeof d_work, &l_work,
					"b.C_Meal", COL_CHAR, d_meal, sizeof d_meal, &l_meal,
					"b.C_Money", COL_CHAR, d_money, sizeof d_money, &l_money,
					"ccount", COL_LONG, &d_cardCount, sizeof d_cardCount, &l_cardCount,
					"isWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"textFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir,
					"Face", COL_LVBINARY, d_faceA, sizeof(d_faceA), &l_faceA,
					"f.UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);

	if(retVal == RSP_OK)
	{
		// 로그온 사용자 작업 범위에 맞춰 해당할 시만 추가함(타사업장, 타부서는 추가안함, 단 유사지문 체크위해 지문정보는 로딩함) ==> by kks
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
			m_lclist.SetItemText(0, EMP_ID, Val2Str(d_id, sc.uidCipher));
			m_lclist.SetItemText(0, EMP_NAME, d_name);
			m_lclist.SetItemText(0, EMP_UNIQUE, d_unique);
			m_lclist.SetItemText(0, EMP_OFFICE, GetCodeNameString(sc.listOffice, d_office));
			m_lclist.SetItemText(0, EMP_POST, GetCodeNameString(sc.listPost, d_post));
			m_lclist.SetItemText(0, EMP_STAFF, GetCodeNameString(sc.listStaff, d_staff));
			m_lclist.SetItemText(0, EMP_AUTHORITY, GetCodeNameString(sc.listAuthority, d_authority));
			m_lclist.SetItemText(0, EMP_ACCESS, GetCodeNameString(sc.listAccess, d_access));
			m_lclist.SetItemText(0, EMP_WORK, GetCodeNameString(sc.listWork, d_work));
			m_lclist.SetItemText(0, EMP_MEAL, GetCodeNameString(sc.listMeal, d_meal));
			m_lclist.SetItemText(0, EMP_MONEY, GetCodeNameString(sc.listMoney, d_money));

			// 지문 카운트 가져오기
			UCBioAPI_FIR_TEXTENCODE	tFIR;
			tFIR.IsWideChar = d_iswidechar;
			tFIR.TextFIR = (char*)d_textfir;
			UCBioAPI_INPUT_FIR inFIR;
			inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			inFIR.InputFIR.TextFIR = &tFIR;
			UCBioAPI_EXPORT_DATA_PTR	m_pExportData;
			m_pExportData = new UCBioAPI_EXPORT_DATA;
			memset(m_pExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
			UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, m_pExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			// 지문 정보 읽어서 리스트 추가하자(유사지문 체크위해 로그온 사용자 범위아니라도 모두 추가함)
			if(sc.initFastSearch == true)
			{	
				if( l_textfir > 0 )
				{
					UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);
				}
			}
			CString strTemp;
			strTemp.Format("%d",m_pExportData->FingerNum);
			m_lclist.SetItemText(0, EMP_FP, strTemp);
			delete m_pExportData;
			// 카드 개수
			strTemp.Format("%d",d_cardCount);
			m_lclist.SetItemText(0, EMP_CARD, strTemp);

			// 얼굴 개수
			FACE_DATA fd; memset(&fd, 0, sizeof(fd));
			memcpy(&fd, d_faceA, sizeof(fd));
			if(fd.FaceNumber < 0) fd.FaceNumber = 0;
			strTemp.Format("%d", fd.FaceNumber);
			m_lclist.SetItemText(0, EMP_FACE, strTemp);	
			
// 			//모바일키
// 			if( strlen((char *)d_uuid) > 0 || d_uuid != NULL)
// 			{
// 				strTemp.Format("O");
// 			}
// 			else
// 			{
// 				strTemp.Format("X");
// 			}
// 			m_lclist.SetItemText(0, EMP_MOBILEKEY, strTemp);

			CString strMsg;
			nTotalUserCount++;
			strMsg.Format("%s : [%d]", theApp.multiLang->GetTextItem(TDS_ALL), nTotalUserCount);
			GetDlgItem(IDC_ST_USERCOUNT)->SetWindowText(strMsg);		
		}
	}
	else
	{
		str.Format("Fail to get UserInfo for Insert Employe.!!! (UserID : %s)", Val2Str(id, sc.uidCipher));
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(str);
		bResult = false;
	}

	/*
	if(bResult)
	{
		// 지문 정보 읽어서 리스트 추가하자(유사지문 체크위해 로그온 사용자 범위아니라도 모두 추가함)
		if(sc.initFastSearch == true)
		{
			strQ.Format(" where L_UID = %d", d_id);
			retVal = theApp.udb.dbRecordRead("iUserFinger", 2, strQ,
				"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
				"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
			if(retVal == RSP_OK)
			{
				// Finger Data 추가
				if( l_textfir > 0 )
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
				str.Format("Fail to get UserFinger for Insert Employe.!!! (UserID : %s)", Val2Str(id, sc.uidCipher));
				((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(str);
				bResult = false;
			}
		}
	}
	*/

	return bResult;
}

bool CViewEmploye::ChangeBlacklistWithID(long id)
{
	// 사용자 뷰에서 삭제하고 블랙리스트 뷰에 추가함.
	bool bResult = true;

	d_id = id;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem >= 0) m_lclist.DeleteItem(nItem);

	((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->InsertViewItemWithID(d_id);

	return bResult;
}
// 리스트 및 관련 정보(지문)만 변경함. DB실제 변경은 수행하는 곳에서 행하세요
bool CViewEmploye::ModifyViewItemWithID(long id, bool sort)
{
	d_id = id;
	bool bResult = true;
	
	d_cardCount=0;
	d_iswidechar=0;
	memset(d_textfir, 0x00, sizeof(d_textfir));
	memset(d_faceA, 0, sizeof(d_faceA));

	CString str;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem < 0) // 없다 ==>추가해
	{
		bResult = InsertViewItemWithID(d_id, sort);
		return bResult;
	}
	// DB읽어서 기존 정보 수정
	CString	strQ;
	//strQ.Format(" where a.L_ID = %d and a.L_ID = b.L_UID", d_id);
	strQ.Format(" where a.L_ID = %d and a.L_ID = b.L_UID and a.L_ID = c.uid2 and a.L_ID = d.uid2 and a.L_ID = e.uid2 and a.L_ID = f.uid2", d_id);
	long nCol = 15;

	//BYTE retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b", nCol, strQ,
	BYTE retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b, (select uc.ccount as ccount, u.L_ID as uid2 from tUser u \
										   left outer join (select count(c_cardnum) as ccount, L_UID from iusercard group by L_UID) uc on u.L_ID=uc.L_UID) c, \
										   (select uf.L_isWideChar as isWideChar, uf.B_TextFIR as textFIR, u.L_ID as uid2 from tuser u left outer join iuserfinger uf on u.L_ID=uf.L_UID) d,\
										   (select ufa.B_Face as Face, u.L_ID as uid2 from tuser u left outer join iUserFace ufa on u.L_ID=ufa.L_UID) e, \
										   (select umk.B_UUID as UUID, u.L_ID as uid2 from tuser u left outer join iUserMobileKey umk on u.L_ID=umk.L_UID) f", nCol, strQ,  // 지문 및 카드 유무 확인

					"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"a.C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
					"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
					"b.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
					"b.C_Staff", COL_VCHAR, d_staff, sizeof d_staff, &l_staff,
					"b.C_Authority", COL_CHAR, d_authority, sizeof d_authority, &l_authority,
					"b.C_Work", COL_CHAR, d_work, sizeof d_work, &l_work,
					"b.C_Meal", COL_CHAR, d_meal, sizeof d_meal, &l_meal,
					"b.C_Money", COL_CHAR, d_money, sizeof d_money, &l_money,
					"ccount", COL_LONG, &d_cardCount, sizeof d_cardCount, &l_cardCount,
					"isWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"textFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir,
					"Face", COL_LVBINARY, d_faceA, sizeof(d_faceA), &l_faceA,
					"f.UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);

	if(retVal == RSP_OK)
	{
		// 로그온 사용자 작업 범위에 맞춰 해당할 시만 추가함
		// 타사업장, 타부서는 삭제처리함. 단 유사지문 체크위해 지문정보는 로딩함) ==> by kks
		bool bInsert = false;
		if(sc.logon.auth.mgrScope == 2) // 전체
		{
			bInsert = true; // 무조건 수정
		}
		else if(sc.logon.auth.mgrScope == 1) //사업장
		{
			if(!strcmp(d_office, sc.logon.cOffice) || !strcmp(d_office, NONE_DEFINED)) bInsert = true; // 동일사업장 or 미지정
		}
		else if(sc.logon.auth.mgrScope == 0) // 부서
		{
			if(!strcmp(d_post, sc.logon.cPost) || !strcmp(d_post, NONE_DEFINED)) bInsert = true; // 동일부서 or 미지정
		}

		if(bInsert) // 수정필요
		{
			m_lclist.SetItemText(nItem, EMP_NAME, d_name);
			m_lclist.SetItemText(nItem, EMP_UNIQUE, d_unique);
			m_lclist.SetItemText(nItem, EMP_OFFICE, GetCodeNameString(sc.listOffice, d_office));
			m_lclist.SetItemText(nItem, EMP_POST, GetCodeNameString(sc.listPost, d_post));
			m_lclist.SetItemText(nItem, EMP_STAFF, GetCodeNameString(sc.listStaff, d_staff));
			m_lclist.SetItemText(nItem, EMP_AUTHORITY, GetCodeNameString(sc.listAuthority, d_authority));
			m_lclist.SetItemText(nItem, EMP_ACCESS, GetCodeNameString(sc.listAccess, d_access));
			m_lclist.SetItemText(nItem, EMP_WORK, GetCodeNameString(sc.listWork, d_work));
			m_lclist.SetItemText(nItem, EMP_MEAL, GetCodeNameString(sc.listMeal, d_meal));
			m_lclist.SetItemText(nItem, EMP_MONEY, GetCodeNameString(sc.listMoney, d_money));

			// 지문 카운트 가져오기
			UCBioAPI_FIR_TEXTENCODE	tFIR;
			tFIR.IsWideChar = d_iswidechar;
			tFIR.TextFIR = (char*)d_textfir;
			UCBioAPI_INPUT_FIR inFIR;
			inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			inFIR.InputFIR.TextFIR = &tFIR;
			UCBioAPI_EXPORT_DATA_PTR	m_pExportData;
			m_pExportData = new UCBioAPI_EXPORT_DATA;
			memset(m_pExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
			UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, m_pExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			// 지문 정보 읽어서 리스트 추가하자(우선 기존 지문 삭제하고)
			if(sc.initFastSearch == true)
			{			
				DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제

				if( l_textfir > 0 )
				{
					UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);
				}
			}
			CString strTemp;
			strTemp.Format("%d",m_pExportData->FingerNum);
			m_lclist.SetItemText(nItem, EMP_FP, strTemp);
			strTemp.Format("%d",d_cardCount);
			delete m_pExportData;

			// 카드 개수
			m_lclist.SetItemText(nItem, EMP_CARD, strTemp);	

			// 얼굴 개수
			FACE_DATA fd; memset(&fd, 0, sizeof(fd));
			memcpy(&fd, d_faceA, sizeof(fd));
			if(fd.FaceNumber < 0) fd.FaceNumber = 0;
			strTemp.Format("%d", fd.FaceNumber);
			m_lclist.SetItemText(nItem, EMP_FACE, strTemp);	

// 			//모바일키
// 			if( strlen((char *)d_uuid) > 0 || d_uuid != NULL)
// 			{
// 				strTemp.Format("O");
// 			}
// 			else
// 			{
// 				strTemp.Format("X");
// 			}
// 			m_lclist.SetItemText(nItem, EMP_MOBILEKEY, strTemp);
																																																														

			m_lclist.SetCheck(nItem, TRUE); // 정보 변경시 자동 체크

		}
		else // 삭제 필요(리스트만 삭제)
		{
			if(nItem >= 0) m_lclist.DeleteItem(nItem);
		}
	}
	else
	{
		str.Format("Fail to get UserInfo for Modify Employe.!!! (UserID : %s)", Val2Str(id, sc.uidCipher));
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(str);
		bResult = false;
	}
	
	/*
	// 지문 정보 읽어서 리스트 추가하자(우선 기존 지문 삭제하고)	
	if(sc.initFastSearch == true)
	{
		DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제

		strQ.Format(" where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordRead("iUserFinger", 2, strQ,
			"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
			"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retVal == RSP_OK)
		{
			// Finger Data 수정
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
			str.Format("Fail to get UserFinger for Modify Employe.!!! (UserID : %s)", Val2Str(id, sc.uidCipher));
			((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(str);
			bResult = false;
		}
	}
	*/
	return bResult;
}

// 리스트 및 관련 정보(지문)만 삭제함. DB실제 삭제는 수행하는 곳에서 행하세요
bool CViewEmploye::DeleteViewItemWithID(long id)
{
	d_id = id;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem >= 0) m_lclist.DeleteItem(nItem);
	
	DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제

	CString strMsg;
	nTotalUserCount--;
	strMsg.Format("%s : [%d]", theApp.multiLang->GetTextItem(TDS_ALL), nTotalUserCount);
	GetDlgItem(IDC_ST_USERCOUNT)->SetWindowText(strMsg);

	return true;
}

void CViewEmploye::DeleteCheckedEmploye()
{
	if(m_lclist.GetNextCheckedItem(0) == -1) {AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CDeleteConfirmDlg	dlg;
	dlg.jobType = JOB_CLASS_EMPLOYE;
	dlg.pViewList = &m_lclist;
	if(dlg.DoModal() == IDCANCEL) return;

	CString str;
	bool bResult = true;
	int nItem = 0;
	while(bResult && (nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		d_id = atol(m_lclist.GetItemText(nItem, 1));
		str = m_lclist.GetItemText(nItem, EMP_ACCESS);
		strcpy(d_access, str.Left(GetCodeSize(str)));
		str = m_lclist.GetItemText(nItem, EMP_OFFICE);
		strcpy(d_office, str.Left(GetCodeSize(str)));
		str = m_lclist.GetItemText(nItem, EMP_POST);
		strcpy(d_post, str.Left(GetCodeSize(str)));

#ifdef _EXT_CONTROLLER
		// 외부 컨트롤 연동 (사용자 삭제)
		CInfoEmployeDlg empDlg;	
		empDlg.procType=JOB_PROC_DELETE;
		empDlg.InitExternalControl();
		bResult = empDlg.ProcessUserRecordToExternalControl(d_id, atol(d_post));
		if(!bResult) 
		{
			AfxMessageBox("Delete Fail");
			return;
		}

#endif
		// Database 삭제
		if(DBDeleteEmploye(d_id))
		{
			DeleteViewItemWithID(d_id);
			InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, d_id, d_access, d_office);
		}
		else
		{
			bResult = false;
		}
	}

	if(bResult) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	return;
}

BOOL CViewEmploye::SortListItem(long col, BOOL bAscending)
{
	return(m_lclist.SortTextItems(col, bAscending));
}

int CViewEmploye::GetListItemCount()
{
	return m_lclist.GetItemCount();
}

int	CViewEmploye::GetListItemWithID(long id, int col, CString &str)
{
	str = "";

	int nItem = m_lclist.GetItemWithID(id);
	if(nItem >= 0)
	{
		str = m_lclist.GetItemText(nItem, col);
	}
	return nItem;
}

CString CViewEmploye::GetItemString(long nItem, int col)
{
	CString str;
	str = m_lclist.GetItemText(nItem, col);
	return str;
}

void CViewEmploye::GetIDName(int nItem, CString& strID, CString& strName)
{
	strID = m_lclist.GetItemText(nItem, EMP_ID);
	strName = m_lclist.GetItemText(nItem, EMP_NAME);
}

long CViewEmploye::GetIndex(LPCSTR str, long idxCol)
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

LRESULT CViewEmploye::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	long	uid;
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	if(ph.Command == CMD_BROADCAST_SYNCH_DATA)
	{
		if(ph.ClientID == sc.cid) return 0L;	// 본인것 제외

		if(ph.Param1 == JOB_CLASS_EMPLOYE)
		{
			memcpy(&uid, ph.Param3, sizeof uid);
			if(ph.Param2 == JOB_PROC_INSERT)  // 사원 추가
			{
				if(InsertViewItemWithID(uid)) nSynchCount++; // 성공시 카운트 증가시킴
			}
			else if(ph.Param2 == JOB_PROC_MODIFY) // 사원 수정
			{
				if(ModifyViewItemWithID(uid)) nSynchCount++; // 성공시 카운트 증가시킴
			}
			else if(ph.Param2 == JOB_PROC_DELETE) // 사원 삭제
			{
				if(DeleteViewItemWithID(uid)) nSynchCount++; // 성공시 카운트 증가시킴
			}
			else if(ph.Param2 == JOB_PROC_BLACKLIST) // 블랙리스트 처리
			{
				if(ChangeBlacklistWithID(uid)) nSynchCount++; // 성공시 카운트 증가시킴
			}
			else if(ph.Param2 == JOB_SYNCH_PREPARE)  // 서버에서 사용자 전송시작
			{
				nSynchCount = 0; // Count 초기화
			}
			else if(ph.Param2 == JOB_SYNCH_FINISH)  // 서버에서 사용자 전송종료(uid = 전체 전송 Count)
			{
				if(nSynchCount == uid) // 정상적으로 동기화 끝남
				{
					((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText("");
				}
				else // Count 갯수 틀림 ==> 프로그램 재시작 유도
				{
					((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FAIL_SYNCH_EMPLOYE));
				}
			}
		}
	}
	return 0L;
}

void CViewEmploye::OnChangeEditFind() 
{
	((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_INPUT));
	return;
}

void CViewEmploye::OnSetfocusEditFind() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID)) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}

// fDirection : 검색방향(T:순방향, F:역방향) * 기본 T
bool CViewEmploye::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = EMP_UNIQUE; // ID/이름/고유번호 까지만 검색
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

BOOL CViewEmploye::PreTranslateMessage(MSG* pMsg) 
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
					CInfoEmployeDlg	dlg;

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

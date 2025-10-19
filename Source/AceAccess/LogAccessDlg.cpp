// LogAccessDlg.cpp : implementation of the CLogAccessDlg class
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogAccessDlg.h"
#include "MainFrm.h"
#include "ViewTerminal.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "PrePrintView.h"
#include "LogSearchMainDlg.h"
#include "SyncTerminalDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#include "CCTVEventRecDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


extern System_Config	sc;

typedef BOOL (WINAPI *pEx_aaaaa)(HDBC, HWND hCtrl, void * );
pEx_aaaaa   Ex_aaaaa;

/////////////////////////////////////////////////////////////////////////////
// CLogAccessDlg dialog
CLogAccessDlg::CLogAccessDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogAccessDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogAccessDlg)
	m_time1 = 0;
	m_time2 = 0;
	m_target = _T("");
	m_key = _T("");
	m_result = _T("");
	m_status = _T("");
	m_scCdKey = _T("");
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
	m_hWait = NULL; 
}

void CLogAccessDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogAccessDlg)
	DDX_Control(pDX, IDC_STATUS, m_ctrlStatus);
	DDX_Control(pDX, IDC_CB_MODE, m_cbMode);
	DDX_Control(pDX, IDC_BT_PAPER, m_btnPaper);
	DDX_Control(pDX, IDC_BT_PRINT, m_btnPrint);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btnSearch);
	DDX_Control(pDX, IDC_BT_FILESAVE, m_btnFileSave);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_CB_RESULT, m_cbresult);
	DDX_Control(pDX, IDC_CB_KEY, m_cbkey);
	DDX_Control(pDX, IDC_CB_TARGET, m_cbtarget);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_DT_TIME2, m_dttime2);
	DDX_Control(pDX, IDC_DT_TIME1, m_dttime1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME1, m_time1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME2, m_time2);
	DDX_CBString(pDX, IDC_CB_TARGET, m_target);
	DDX_CBString(pDX, IDC_CB_KEY, m_key);
	DDX_CBString(pDX, IDC_CB_RESULT, m_result);
	DDX_Text(pDX, IDC_STATUS, m_status);
	DDX_Text(pDX, IDC_ED_SCCDKEY, m_scCdKey);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CLogAccessDlg, CDialog)
	//{{AFX_MSG_MAP(CLogAccessDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_CBN_SELCHANGE(IDC_CB_TARGET, OnSelchangeCbTarget)
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_UPLOADLOG, OnBtUploadLog)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_NOTIFY(NM_CLICK, IDC_LC_LIST, OnClickLcList)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_TIME2, OnDatetimechangeDtTime2)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_PAINT()
	ON_EN_CHANGE(IDC_ED_SCCDKEY, OnChangeEdSccdkey)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
	// Standard printing commands
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogAccessDlg construction/destruction

/////////////////////////////////////////////////////////////////////////////
// CLogAccessDlg message handlers
void CLogAccessDlg::RefreshControls()
{
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_ACCESSLOGSEARCH));

	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_ST_CONDITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONDITION_SETTING));
	GetDlgItem(IDC_ST_DETAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETAIL_CONDITION));
	GetDlgItem(IDC_ST_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODE));
	GetDlgItem(IDC_ST_RESULT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT));

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_BT_UPLOADLOG)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RECEIVE_FROM_TERMIAL));

	// 버턴 수정
	VERIFY(m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnFileSave.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnPrint.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnPaper.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CLogAccessDlg::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(ACL_RECFILE, 26);
	m_lclist.SetColumnWidth(ACL_TIME, 140);
	m_lclist.SetColumnWidth(ACL_TERMINAL, 80);
	m_lclist.SetColumnWidth(ACL_USERID, 80);
	m_lclist.SetColumnWidth(ACL_USERNAME, 100);
	m_lclist.SetColumnWidth(ACL_UNIQUEID, 80);
	m_lclist.SetColumnWidth(ACL_CLASS, 60);
	m_lclist.SetColumnWidth(ACL_MODE, 60);
	m_lclist.SetColumnWidth(ACL_TYPE, 60);
	m_lclist.SetColumnWidth(ACL_RESULT, 130);
	m_lclist.SetColumnWidth(ACL_PROPERTY, 85);
	m_lclist.SetColumnWidth(ACL_EXTDEVICE, 90);
	m_lclist.SetColumnWidth(ACL_OVERCOUNT, 50);
//	m_lclist.SetColumnWidth(ACL_MOBILEPHONE, 100);
	m_lclist.SetColumnWidth(ACL_COORDINATE, 250);		

}

BOOL CLogAccessDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[0] = this;

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	RefreshControls();

	CheckRecFilePeriod();

	m_dttime1.SetFormat("yyyy-MM-dd HH:mm");
	m_dttime2.SetFormat("yyyy-MM-dd HH:mm");
	CTime time = CTime::GetCurrentTime();
	m_time1 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 0, 0, 0);
	m_time2 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 23, 59, 59);

	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_TERMINAL));
	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_USER));
	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_VISITOR));
	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_BRANCH));
	m_cbtarget.AddString(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));

	m_cbtarget.SetCurSel(0);

	// Target에 따라 키값 저장함
	m_cbkey.EnableWindow(FALSE);

	m_cbresult.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
	m_cbresult.AddString(theApp.multiLang->GetTextItem(TDS_SUCCESS));
	m_cbresult.AddString(theApp.multiLang->GetTextItem(TDS_FAIL));
	m_cbresult.SetCurSel(0);

	m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
	/*
	m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1));
	m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2));
	m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_3));
	m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_4));
	*/
#ifdef _SHIFT_MODE
	m_cbMode.AddString("F1");
	m_cbMode.AddString("F2");
	m_cbMode.AddString("F3");
	m_cbMode.AddString("F4");
	m_cbMode.AddString("F5");
	m_cbMode.AddString("F6");
#else
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_1));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_2));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_3));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_4));

		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_1));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_2));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_3));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_4));
		m_cbMode.AddString(theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_5));

#endif
	m_cbMode.SetCurSel(0);

	m_lclist.m_szListName = "Log Search";
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP | LVS_EX_SUBITEMIMAGES);


	m_lclist.InsertColumn(ACL_RECFILE, _T("")/*theApp.multiLang->GetTextItem(TDS_CCTV_RECFILE)*/, LVCFMT_LEFT);
	m_lclist.InsertColumn(ACL_TIME, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_TERMINAL, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_USERID, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_USERNAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_UNIQUEID, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_MODE, theApp.multiLang->GetTextItem(TDS_MODE), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_TYPE, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_RESULT, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_PROPERTY, theApp.multiLang->GetTextItem(TDC_PROPERTY), LVCFMT_CENTER);
	
	m_lclist.InsertColumn(ACL_EXTDEVICE, theApp.multiLang->GetTextItem(TDC_EXTERNAL_DEVICE), LVCFMT_CENTER);

	m_lclist.InsertColumn(ACL_OVERCOUNT, theApp.multiLang->GetTextItem(TDC_OVERCOUNT), LVCFMT_CENTER);
//	m_lclist.InsertColumn(ACL_MOBILEPHONE, theApp.multiLang->GetTextItem(TDS_PHONE), LVCFMT_CENTER);
	m_lclist.InsertColumn(ACL_COORDINATE, theApp.multiLang->GetTextItem(TDS_COORDINATE), LVCFMT_CENTER);


	// 줄 간격 조정
	CImageList m_image1;
	m_image1.Create(1,16,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image1,LVSIL_SMALL); 

	if ( m_ImageList.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 1) 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_NOCAMERA)) != -1 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_CAMERA)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_VIDEO)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lclist.SetImageList(&m_ImageList, LVSIL_SMALL);
	}

	// Row의 간격을 넓이기 위해 사용
	/*
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 
	*/

	if(!LoadListColumnWidth(m_lclist, theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG))) OnBtResetColumn();
	
	// 권한에 따른 조회 기능 제한
	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	if(sc.logon.auth.mgrScope == 0) // 부서관리자
	{
		m_target = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
		GetDlgItem(IDC_CB_TARGET)->EnableWindow(FALSE);
		// 소속 부서만 표시
		CString str;
		str.Format("where c_code = '%s'", sc.logon.cPost);
		GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), theApp.udb, "cPost", str);
		m_cbkey.SetCurSel(0);
		GetDlgItem(IDC_CB_KEY)->EnableWindow(FALSE);
	}
	else if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		m_target = theApp.multiLang->GetTextItem(TDS_BRANCH);
		GetDlgItem(IDC_CB_TARGET)->EnableWindow(FALSE);
		// 소속 사업장만 표시
		CString str;
		str.Format("where c_code = '%s'", sc.logon.cOffice);
		GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), theApp.udb, "cOffice", str);
		m_cbkey.SetCurSel(0);
		GetDlgItem(IDC_CB_KEY)->EnableWindow(FALSE);
	}
	
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION);
	//m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION));
	
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogAccessDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lclist, theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG));
	theApp.pSocket->RegisterWnd(this->m_hWnd);
	CDialog::OnDestroy();
}

void CLogAccessDlg::OnBtClose() 
{
	EndDialog(TRUE);
}

void CLogAccessDlg::OnBtDelete() 
{
	if(!sc.logon.auth.delResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
		
	OnBtSearch();	// 2007.01.17 insert by kkk (조건이 바뀐경우, 또는 조회없이 삭제한 경우 때문)

	if(m_lclist.GetItemCount() <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
		return ;
	}

	if(MessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DEL_LOG), 
		theApp.multiLang->GetTextItem(TDS_OK), MB_YESNO|MB_DEFBUTTON2|MB_ICONEXCLAMATION) == IDYES)
	{
		// 삭제 데이타 저장 2007.01.17
		CTime time = CTime::GetCurrentTime();
		CString sPath;
		sPath.Format("%slog\\%04d%02d%02d_%02d%02d%02d_del.csv",theApp.m_szProgramDir, time.GetYear(), time.GetMonth(), time.GetDay(), time.GetHour(), time.GetMinute(), time.GetSecond());
		SaveTextFile(sPath);
		
/*
delete from tEnter a where exists (
select a.c_Date, a.c_time, a.l_tid, a.l_uid from  tEmploye b  
where a.C_Date+a.C_Time>'20110211000000' and a.C_Date+a.C_Time<='20110211235959' 
and a.L_UID = b.L_UID and b.C_Office = 'aaaa')
*/

		UpdateData(TRUE);
		// tEnter : a, 기타 테이블 : b
		CString strSql; strSql = "";
		CString strQuery; strQuery = "";
		CString strTable; strTable = "";
		CString strExtTable; strExtTable = "";
		MakeSearchCondition(strQuery, strExtTable);

		if(strExtTable.GetLength() > 0)
			strSql.Format("delete from tEnter where exists (select tEnter.C_Date, tEnter.C_Time, tEnter.L_TID, tEnter.L_UID from %s %s)", strExtTable, strQuery);
		else 
			strSql.Format("delete from tEnter %s", strQuery);

		BYTE retVal = theApp.udb.dbExecuteQuery(strSql);
		if(retVal == RSP_OK)
		{
			m_lclist.DeleteAllItems();
			m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
		}
		else
		{
			theApp.udb.ErrorMessage("[D:tEnter] Fail to Delete Log.!!!");
		}
	}
}

void CLogAccessDlg::OnBtSearch() 
{
	// 임시데이타 생성
	UpdateData(TRUE);

	if(m_hWait) return;
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	UpdateData(TRUE);

	m_lclist.DeleteAllItems();
	
	// tEnter : a, 기타 테이블 : b
	CString strQuery; strQuery = "";
	CString strTable; strTable = "";
	CString strExtTable; strExtTable = "";
	MakeSearchCondition(strQuery, strExtTable);
	strQuery += " order by tEnter.C_Date, tEnter.C_Time";

	if(strExtTable.GetLength() > 0)
		strTable = " tEnter, " + strExtTable;
	else 
		strTable = " tEnter";

	if(DBSearchAccessLogToListCtrl(m_lclist, sc.maxSearchNum, strQuery, strTable) < 0)
		m_status.Format(theApp.multiLang->GetTextItem(TDF_MSG_MANY_RESULT), sc.maxSearchNum);
	else
		m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lclist.GetItemCount());

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

	m_ctrlStatus.SetWindowText(m_status);
	//UpdateData(FALSE);
}

void CLogAccessDlg::MakeSearchCondition(CString& strQuery, CString& strExtTable) 
{
	// tEnter 테이블은 무조건 a로 명명함, 추가 테이블(b)는 조건에 따라 변경됨
	strExtTable = "";

	long	id;
	CString strFilter("");
	
	strQuery += " where 1 = 1 ";

	if(m_dttime1.GetTime(m_time1) == GDT_VALID)
	{
		strFilter.Format(" and  (tEnter.C_Date > '%04d%02d%02d' or (tEnter.C_Date = '%04d%02d%02d' and tEnter.C_Time > '%02d%02d00')) ", 
			m_time1.GetYear(), m_time1.GetMonth(), m_time1.GetDay(), 
			m_time1.GetYear(), m_time1.GetMonth(), m_time1.GetDay(), 
			m_time1.GetHour(), m_time1.GetMinute());

		strQuery += strFilter;	
	}
	if(m_dttime2.GetTime(m_time2) == GDT_VALID)
	{

		strFilter.Format(" and (tEnter.C_Date < '%04d%02d%02d' or (tEnter.C_Date = '%04d%02d%02d' and tEnter.C_Time <= '%02d%02d00')) ", 
			m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay(), 
			m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay(), 
			m_time2.GetHour(), m_time2.GetMinute());

		strQuery += strFilter;
	}

	if(m_target == theApp.multiLang->GetTextItem(TDS_TERMINAL)) // 단말기 
	{
		if(m_key != theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)) // 선택지정
		{
			id = atol(m_key);
			strFilter.Format(" and tEnter.L_TID = %d", id);
			strQuery += strFilter;  // 조건절 추가
		}
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_USER))
	{
		if(m_key == theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)) // 전체선택
		{		
			strFilter.Format(" and tEnter.L_UserType = 0");
			strQuery += strFilter;  // 조건절 추가
		}
		else // 사원 서택
		{
			id = atol(m_key);
			strFilter.Format(" and tEnter.L_UID = %d", id);
			strQuery += strFilter;  // 조건절 추가
		}
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_VISITOR))
	{
		if(m_key == theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)) // 전체선택
		{
			strFilter.Format(" and tEnter.L_UserType = 1");
			strQuery += strFilter;  // 조건절 추가
		}
		else // 방문객 서택
		{
			id = atol(m_key);
			strFilter.Format(" and tEnter.L_UID = %d", id);
			strQuery += strFilter;  // 조건절 추가
		}
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_ACCESSGROUP))
	{
		if(m_key != theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)) // 전체선택
		{
			strFilter.Format(" and tEnter.L_UID = tUser.L_ID and tUser.C_AccessGroup = '%s'", m_key.Left(SIZE_CODE4));
			strQuery += strFilter;  // 조건절 추가
		}
		strExtTable = "tUser ";
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_BRANCH))
	{
		if(m_key != theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)) // 전체선택
		{
#if 1	//hwang : 해당 사업장으로 설정된 단말기의 모든 기록 조회
			strFilter.Format(" and ((tEnter.L_UID = tEmploye.L_UID and tEmploye.C_Office = '%s') or (tEnter.L_Tid = tTerminal.L_ID and tTerminal.C_Office = '%s'))", 
				m_key.Left(GetCodeSize(m_key)), m_key.Left(GetCodeSize(m_key)));
#else
			strFilter.Format(" and ((tEnter.L_UID = tEmploye.L_UID and tEmploye.C_Office = '%s') or (tEnter.C_Office = '%s'))", 
				m_key.Left(GetCodeSize(m_key)), m_key.Left(GetCodeSize(m_key)));
#endif
			strQuery += strFilter;  // 조건절 추가

		}
#if 1	//hwang : 해당 사업장으로 설정된 단말기의 모든 기록 조회
		strExtTable = "tEmploye , tTerminal ";
#else
		strExtTable = "tEmploye ";
#endif
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_DEPARTMENT))
	{
		if(m_key != theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)) // 전체선택
		{
			strFilter.Format(" and ((tEnter.L_UID = tEmploye.L_UID and tEmploye.C_Post = '%s') or (tEnter.C_Post = '%s'))",
				m_key.Left(GetCodeSize(m_key)), m_key.Left(GetCodeSize(m_key)));
			strQuery += strFilter;  // 조건절 추가
		}
		strExtTable = "tEmploye ";
	}
	/*
	char cMode = GetModeChar("a");
	if(cMode != 'Z') // 모드 제한
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		strFilter.Format(" L_Mode = %c", cMode);
		strQuery += strFilter;  // 조건절 추가
	}
	*/
	int nItem = m_cbMode.GetCurSel();
	if(nItem != 0)
	{
		// F1 ~ F4
#ifdef _SHIFT_MODE
		switch(nItem)
		{
		case 1: // Start Shift
			strFilter.Format(" and tEnter.L_Mode = 1", nItem); break;
		case 2: // Start Break
			strFilter.Format(" and tEnter.L_Mode = 5", nItem); break;
		case 3: // Start Meal
			strFilter.Format(" and tEnter.L_Mode = 101", nItem); break;
		case 4: // End Shift
			strFilter.Format(" and tEnter.L_Mode = 2", nItem); break;
		case 5: // End Break
			strFilter.Format(" and tEnter.L_Mode = 4", nItem); break;
		case 6: // End Meal
			strFilter.Format(" and tEnter.L_Mode = 102", nItem); break;
		}		
		
#else
		switch(nItem)
		{
			case 1: // F1
			case 2: // F2
				strFilter.Format(" and tEnter.L_Mode = %d", nItem);
				break;
			case 3: // F3
			case 4: // F4
				strFilter.Format(" and tEnter.L_Mode = %d", nItem+1);
				break;
			case 5: // 조식
			case 6: // 중식
			case 7: // 석식
			case 8: // 야식
			case 9: // 간식
				strFilter.Format(" and tEnter.L_Etc = %d", nItem-5);
				break;
		}
#endif
		strQuery += strFilter;
	}

	if(m_result == theApp.multiLang->GetTextItem(TDS_SUCCESS))
	{
		strFilter.Format(" and tEnter.L_Result = 0");
		strQuery += strFilter;  // 조건절 추가
	}
	else if(m_result == theApp.multiLang->GetTextItem(TDS_FAIL))
	{
		strFilter.Format(" and tEnter.L_Result <> 0");
		strQuery += strFilter;  // 조건절 추가
	}
}

/*
char CLogAccessDlg::GetModeChar(CString mode)
{
	// Double Function
	if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1)) return '1';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2)) return '2';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_3)) return '3';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_4)) return '4';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_5)) return '5';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_0)) return 'A';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_1)) return 'B';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_2)) return 'C';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_3)) return 'D';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_4)) return 'E';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_5)) return 'F';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_6)) return 'G';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_7)) return 'H';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_8)) return 'I';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_9)) return 'J';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_0)) return 'K';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_1)) return 'L';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_2)) return 'M';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_3)) return 'N';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_4)) return 'O';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_5)) return 'P';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_6)) return 'Q';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_7)) return 'R';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_8)) return 'S';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_9)) return 'T';
	return 'Z';  // 전체
}


long CLogAccessDlg::GetModeLong(CString mode)
{
	// Double Function
	if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1)) return '1';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2)) return '2';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_3)) return '3';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_4)) return '4';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_5)) return '5';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_0)) return 'A';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_1)) return 'B';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_2)) return 'C';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_3)) return 'D';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_4)) return 'E';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_5)) return 'F';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_6)) return 'G';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_7)) return 'H';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_8)) return 'I';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_9)) return 'J';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_0)) return 'K';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_1)) return 'L';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_2)) return 'M';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_3)) return 'N';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_4)) return 'O';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_5)) return 'P';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_6)) return 'Q';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_7)) return 'R';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_8)) return 'S';
	else if(mode == theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_9)) return 'T';
	return 'Z';  // 전체
}
*/

void CLogAccessDlg::OnSelchangeCbTarget() 
{
	CString str = m_target;

	UpdateData(TRUE);

	if(str == m_target) return; 

	CString	strID, strName;

	GetDlgItem(IDC_ST_SCCDKEY)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ED_SCCDKEY)->ShowWindow(SW_HIDE);


	if(m_target == theApp.multiLang->GetTextItem(TDS_TERMINAL))
	{
		m_cbkey.ResetContent();
		int nCount = ((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemCount();
		for(int i = 0; i < nCount; i++)
		{
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetIDName(i, strID, strName);
			str.Format("%s : %s", strID, strName);
			m_cbkey.AddString(str);
		}
		//m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_ALL_TERMINAL)); // 전체선택 먼저입력
		m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)); // 전체선택 먼저입력
		m_cbkey.EnableWindow(TRUE);
		m_cbkey.SetCurSel(0);
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_USER))
	{
		m_cbkey.ResetContent();
		int nCount = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemCount();
		for(int i = 0; i < nCount; i++)
		{
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetIDName(i, strID, strName);
			str.Format("%s : %s", strID, strName);
			m_cbkey.AddString(str);
		}
		//m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_ALL_USER)); // 전체선택 먼저입력
		m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)); // 전체선택 먼저입력
		m_cbkey.EnableWindow(TRUE);
		m_cbkey.SetCurSel(0);

		GetDlgItem(IDC_ST_SCCDKEY)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_ED_SCCDKEY)->ShowWindow(SW_SHOW);
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_VISITOR))
	{
		m_cbkey.ResetContent();
		int nCount = ((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetListItemCount();
		for(int i = 0; i < nCount; i++)
		{
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetIDName(i, strID, strName);
			str.Format("%s : %s", strID, strName);
			m_cbkey.AddString(str);
		}
		//m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_ALL_VISITOR)); // 전체선택 먼저입력
		m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)); // 전체선택 먼저입력
		m_cbkey.EnableWindow(TRUE);
		m_cbkey.SetCurSel(0);
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_ACCESSGROUP))
	{
		m_cbkey.ResetContent();
		SetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), sc.listAccess);
		//m_cbkey.DeleteString(0);
		//m_cbkey.InsertString(0, theApp.multiLang->GetTextItem(TDS_SEARCH_ALL)); // 전체선택 먼저입력

		m_cbkey.EnableWindow(TRUE);
		m_cbkey.SetCurSel(0);
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_BRANCH))
	{
		m_cbkey.ResetContent();
		if(sc.logon.auth.mgrScope == 2) // 전체
		{
			GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), theApp.udb, "cOffice");
			m_cbkey.EnableWindow(TRUE);
			m_cbkey.SetCurSel(0);
		}
		else // 소속 사업장만 표시
		{
			CString str;
			str.Format("where c_code = '%s'", sc.logon.cOffice);
			GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), theApp.udb, "cOffice", str);
			m_cbkey.EnableWindow(FALSE);
			m_cbkey.SetCurSel(0);
		}
	}
	else if(m_target == theApp.multiLang->GetTextItem(TDS_DEPARTMENT))
	{
		m_cbkey.ResetContent();
		if(sc.logon.auth.mgrScope == 2) // 전체
		{
			GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), theApp.udb, "cPost");
			m_cbkey.EnableWindow(TRUE);
			m_cbkey.SetCurSel(0);
		}
		else
		{
			CString str;
			str.Format("where c_code = '%s'", sc.logon.cPost);
			GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), theApp.udb, "cPost", str);
			m_cbkey.EnableWindow(FALSE);
			m_cbkey.SetCurSel(0);
		}
	}
	else // 모든 기록 조회
	{
		m_cbkey.ResetContent();
		m_cbkey.EnableWindow(FALSE);
	}

//	UpdateData(FALSE); <== CTimeCtrl 원상태회복 막음 : by kks

}

void CLogAccessDlg::OnBtFileSave()  // Execel File로 저장
{
	// TODO: Add your control notification handler code here
	 HINSTANCE hDll;
 
	 m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
 
	 if((hDll = LoadLibrary("LogPrint.DLL")))
	 {
		  // 외부 함수 사용
		  /*
		  Ex_aaaaa = (pEx_aaaaa)GetProcAddress(hDll, "Ex_aaaaa");
		  if(!Ex_aaaaa) 
		  {
			  if(m_hWait) ::EndDialog(m_hWait, TRUE);
			 return;
		  }
		  Ex_aaaaa(g_hdbc, m_lclist.m_hWnd, NULL);
		  FreeLibrary(hDll);
		  */
	 }
	 else
	 {
		  CString sPath;
		  CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
		  CTime time = CTime::GetCurrentTime();
		  CString sName;
		  sName.Format("%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());
 
		  CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );
 
		  if(dlgOpen.DoModal() == IDOK)
		  {
			sPath = dlgOpen.GetPathName();
			SaveTextFile(sPath);
		  }
	 }
 
	 if(m_hWait) ::EndDialog(m_hWait, TRUE);
	 m_hWait = NULL;
}


void CLogAccessDlg::SaveTextFile(CString sPath)
{
	HANDLE	hwFile = NULL;
	char	szBuf[1024];
	DWORD	dwActBytes;
	char	szCol[15][51]; memset(szCol, 0, sizeof(szCol));
	int		i = 0, j = 0;
	int		nCol = 13;
	
	int     nTotal = 0 , nTitlePos = 0;

	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
					   0, //FILE_SHARE_READ,
					   (LPSECURITY_ATTRIBUTES) NULL,
					   CREATE_ALWAYS,
					   FILE_ATTRIBUTE_NORMAL,
					   (HANDLE) NULL);


	if(hwFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(
			FORMAT_MESSAGE_ALLOCATE_BUFFER |
			FORMAT_MESSAGE_FROM_SYSTEM,
			0,
			GetLastError(),
			0,
			(char *)&ptr,
			1024,
			NULL);

		AfxMessageBox(ptr);
		LocalFree(ptr);
		return;
	}


	// Title 출력
	memset(szBuf, 0, sizeof(szBuf));

	wsprintf(szBuf, "%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s\r\n",
													  theApp.multiLang->GetTextItem(TDS_DATE),
													  theApp.multiLang->GetTextItem(TDS_TIME), 
													  theApp.multiLang->GetTextItem(TDS_TERMINALID),
													  theApp.multiLang->GetTextItem(TDS_USERID),
													  theApp.multiLang->GetTextItem(TDS_NAME),
													  theApp.multiLang->GetTextItem(TDS_UNIQUEID),
													  theApp.multiLang->GetTextItem(TDS_CLASS),
													  theApp.multiLang->GetTextItem(TDS_MODE),
													  theApp.multiLang->GetTextItem(TDS_TYPE),
													  theApp.multiLang->GetTextItem(TDS_RESULT),
													  theApp.multiLang->GetTextItem(TDC_PROPERTY),
													  theApp.multiLang->GetTextItem(TDC_EXTERNAL_DEVICE),
													  theApp.multiLang->GetTextItem(TDC_OVERCOUNT));

	WriteFile(hwFile, szBuf, strlen(szBuf), &dwActBytes, NULL);


	// List 내용 출력
	int nCount = m_lclist.GetItemCount();	
	memset(szCol, 0, sizeof(szCol));

	for(i = 0; i < nCount; i ++)
	{
		for(j = 1; j < nCol; j++)
		{
			m_lclist.GetItemText(i, j, szCol[j], 50);
		}
		
		char szDate[15], szTime[15];
		memset(szDate, 0, sizeof(szDate));
		memset(szTime, 0, sizeof(szTime));
		memset(szBuf, 0, sizeof(szBuf));
		memcpy(szDate, szCol[ACL_TIME], 10);
		memcpy(szTime, &szCol[ACL_TIME][11], 8);

	
		// ' 제거 import용으로 쓰기위함 2007.01.25 by kkk
		wsprintf(szBuf, "%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s\r\n",																	
																	szDate,
																	szTime, 
																	szCol[ACL_TERMINAL],
																	szCol[ACL_USERID],
																	szCol[ACL_USERNAME],
																	szCol[ACL_UNIQUEID],
																	szCol[ACL_CLASS],
																	szCol[ACL_MODE],
																	szCol[ACL_TYPE],
																	szCol[ACL_RESULT],
																	szCol[ACL_PROPERTY],
																	szCol[ACL_EXTDEVICE],
																	szCol[ACL_OVERCOUNT]);
		WriteFile(hwFile, szBuf, strlen(szBuf), &dwActBytes, NULL);
	}

	CloseHandle(hwFile);

	m_status = theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE);
}

HBRUSH CLogAccessDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CLogAccessDlg::OnBtPaper() // 인쇄 용지 설정
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG));
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG));
}

void CLogAccessDlg::OnBtPrint() 
{
	UpdateData(TRUE);

	if(m_bPrintPreview)
	{
		AfxGetApp()->m_pMainWnd->SetFocus();
		return;
	}

	CFrameWnd* pOldFrame=(CFrameWnd*)AfxGetThread()->m_pMainWnd;

	if (!m_pTemplate)
	{
		m_pTemplate = new CSingleDocTemplate(
			IDR_MAINFRAME,
			NULL,
			RUNTIME_CLASS(CFrameWnd),
			RUNTIME_CLASS(CPrePrintView));
		AfxGetApp()->AddDocTemplate(m_pTemplate);
	}
	CFrameWnd * pFrameWnd = m_pTemplate->CreateNewFrame( NULL, NULL );
	m_bPrintPreview=true;

	m_pTemplate->InitialUpdateFrame( pFrameWnd, NULL);

	CPrePrintView* pView=(CPrePrintView*)pFrameWnd->GetActiveView();
	pView->m_pOldWnd = this;
	pView->m_pOldFrame = pOldFrame;
	AfxGetApp()->m_pMainWnd = pFrameWnd;
	pFrameWnd->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRINT_PREVIEW));
	pFrameWnd->ShowWindow(SW_SHOW);
	pView->OnFilePrintPreview();
}

void CLogAccessDlg::OnPrintProcess() 
{
    CPrintDialog printDlg(FALSE);
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user

	CDC dc;
    dc.Attach(printDlg.GetPrinterDC());         // attach a printer DC
    dc.m_bPrinting = TRUE;

    CString strTitle;
    strTitle.LoadString(AFX_IDS_APP_TITLE);

    DOCINFO di;                                 // Initialise print doc details
    memset(&di, 0, sizeof (DOCINFO));
    di.cbSize = sizeof (DOCINFO);
    di.lpszDocName = strTitle;

    BOOL bPrintingOK = dc.StartDoc(&di);        // Begin a new print job

	CPrintInfo Info;
    Info.m_rectDraw.SetRect(0,0, dc.GetDeviceCaps(HORZRES), dc.GetDeviceCaps(VERTRES));

    UserBeginPrint((WPARAM)&dc, (LPARAM)&Info);                // Initialise printing
    for (UINT page = Info.GetMinPage(); page <= Info.GetMaxPage() && bPrintingOK; page++)
    {
        dc.StartPage();                         // begin new page
        Info.m_nCurPage = page;
        UserPrint((WPARAM)&dc, (LPARAM)&Info);  // Print page
        bPrintingOK = (dc.EndPage() > 0);       // end page
    }
    UserEndPrint((WPARAM)&dc, (LPARAM)&Info);   // Clean up after printing

    if (bPrintingOK)
        dc.EndDoc();                            // end a print job
    else
        dc.AbortDoc();                          // abort job.

    dc.Detach();                                // detach the printer DC
}

void CLogAccessDlg::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG));
	while(!pDC->ResetDC(lpDevMode))
	{
		::GlobalUnlock(pPdlg->hDevMode);
	}

	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);
	int lineNum;
	if(tx > ty) 
		lineNum = 30;  // 가로 출력
	else 
		lineNum = 50; // 세로 출력

	int totline = m_lclist.GetItemCount();
	if(totline % lineNum == 0) 
		m_nMaxPage = max(1, int(totline/lineNum));
	else
		m_nMaxPage = max(1, int(totline/lineNum)+1);
	pInfo->SetMaxPage(m_nMaxPage);
    pInfo->m_nCurPage = 1; // start printing at page# 1
}

void CLogAccessDlg::UserPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// Page의 가로/세로 Pixel을 구한다.
	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);

	int mx = int(tx/20);
	int my = int(ty/12);
	CString temp;
	int nline=0;
	int lineNum;
	if(tx > ty) lineNum = 30;
	else lineNum = 50;
	int lgab = int((ty-2*my)/lineNum);

	TEXTMETRIC tm;
	pDC->GetTextMetrics(&tm);
	int wi = (int)(tm.tmAveCharWidth*1);
	int hi = (int)(tm.tmHeight*1);

	CFont  lfont, sfont;
	CFont* oldfont;
	lfont.CreateFont(int(hi*1.1), int(wi*1.1), 0, 0, FW_BOLD,0,TRUE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName); //
	wi = (int)(tm.tmAveCharWidth*0.9);
	hi = (int)(tm.tmHeight*0.9);
	
	sfont.CreateFont(hi, wi, 0, 0, FW_MEDIUM,0,FALSE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName);

	//제목 인쇄
	oldfont = (CFont*)pDC->SelectObject(&lfont);
	CRect rect(mx, my-lgab, tx-mx, my);
	pDC->DrawText(theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG), &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	pDC->SelectObject(&sfont);
	//검색날짜 인쇄
	CString title;
	title.Format("[%s: ", theApp.multiLang->GetTextItem(TDS_PERIOD));
	if(m_dttime1.GetTime(m_time1) == GDT_VALID)
	{
		temp.Format("%04d.%02d.%02d %02d:%02d",m_time1.GetYear(), m_time1.GetMonth(), m_time1.GetDay(), m_time1.GetHour(), m_time1.GetMinute());
		title += temp;
	}
	title += " - ";
	if(m_dttime2.GetTime(m_time2) == GDT_VALID)
	{
		temp.Format("%04d.%02d.%02d %02d:%02d",m_time2.GetYear(), m_time2.GetMonth(), m_time2.GetDay(), m_time2.GetHour(), m_time2.GetMinute());
		title += temp;
	}
	title += "]";
	rect.SetRect(mx, my, tx-mx, my+lgab);
	pDC->DrawText(title, &rect, DT_RIGHT | DT_SINGLELINE | DT_BOTTOM);

	//검색내용 인쇄
	if(m_cbtarget.GetCurSel() == 0)
	{
		title = "[" + m_target + "]";
	}
	else
	{
		title = "[" + m_target + " : ";
		title += m_key + "]";
	}

	pDC->DrawText(title, &rect, DT_LEFT | DT_SINGLELINE | DT_BOTTOM);

	//리스트내용 인쇄

	m_lclist.PrintList(pDC->m_hDC, tx, ty, mx, 0, -1, lineNum, lineNum*(pInfo->m_nCurPage-1)); // 전체 출력

	//페이지번호 인쇄
	temp.Format("%d / %d", pInfo->m_nCurPage, m_nMaxPage);
	rect.SetRect(0, my+(lineNum+2)*lgab,tx,my+(lineNum+3)*lgab);
	pDC->DrawText(temp, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	
	pDC->SelectObject(oldfont);
	lfont.DeleteObject();
	sfont.DeleteObject();
}

void CLogAccessDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제

}
void CLogAccessDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void CLogAccessDlg::OnBtUploadLog()
{
	CSyncTerminalDlg dlg;
	dlg.m_pListView = NULL;
	dlg.m_LogType = 0;
	dlg.m_SendType = CMD_NOTIFY_ACCESSLOG2;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();	
}

void CLogAccessDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	// TODO: Add your control notification handler code here
//	if(pNMListView->uNewState == 3)
	{
		int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
		if(nItem < 0) return;

#ifdef _TAIL_GATE		
		CString str;
		str = m_lclist.GetItemText(nItem, ACL_OVERCOUNT);
#ifndef _DEBUG
//		if(atoi(str) > 1)
#endif

		{
			char szFileName[MAX_PATH+1]={0,};
			CString strDate, strUserID, strTerminalID;
			strDate = m_lclist.GetItemText(nItem, ACL_TIME);

			strUserID = m_lclist.GetItemText(nItem, ACL_USERID);
			strTerminalID = m_lclist.GetItemText(nItem, ACL_TERMINAL);
			strDate.Remove('-');
			strDate.Remove(':');
			strDate.Remove(' ');
			

		// Tailgate용 추가
			char szQuery[1024]={0,};
			long d_VTerminalID;
			long len;
			DWORD retVal;

			sprintf(szQuery, "where L_ID=%d", atoi(strTerminalID));
			retVal = theApp.udb.dbRecordRead("tTerminal", 1, szQuery,
						"L_VTerminalID", COL_LONG, &d_VTerminalID, sizeof(LONG), &len);
			if(retVal == RSP_OK)
			{
				//strTerminalID=d_Remark;
				//strTerminalID.Format("%s",d_Remark);
			}
			else
			{
				//strTerminalID
			}
// End Tailgate용 추가	
			sprintf(m_szFileName,"%s-%s-%08d-%08d.avi", strDate.Mid(0,8), strDate.Mid(8,6), atoi(strTerminalID), atoi(strUserID));
			sprintf(m_szFilePath, "c:\\%s", m_szFileName);

			IBOX_MOVIE_INFO mvInfo; memset(&mvInfo, 0, sizeof(IBOX_MOVIE_INFO));
			mvInfo.TimeInfo.year = atoi(strDate.Mid(0,4));
			mvInfo.TimeInfo.mon = atoi(strDate.Mid(4,2));
			mvInfo.TimeInfo.day = atoi(strDate.Mid(6,2));
			mvInfo.TimeInfo.hour = atoi(strDate.Mid(8,2));
			mvInfo.TimeInfo.min = atoi(strDate.Mid(10,2));
			mvInfo.TimeInfo.sec = atoi(strDate.Mid(12,2));
			mvInfo.TerminalID = d_VTerminalID;
			mvInfo.UserID = atoi(strUserID);
			
			((CMainFrame*)AfxGetMainWnd())->RequestMoiveToIBox(&mvInfo);

		}

#endif	
		
		//DVR
		CString str, strYear, strMonth, strDay, strHour, strMinute, strSecond, strTid;
		str = m_lclist.GetItemText(nItem, 1);
		strYear= str.Mid(0,4);
		strMonth= str.Mid(5,2);
		strDay= str.Mid(8,2);
		strHour= str.Mid(11,2);
		strMinute= str.Mid(14,2);
		strSecond= str.Mid(17,2);
		str = m_lclist.GetItemText(nItem, 2);
		strTid=str.Mid(0, GetCodeSize(str));
		
		ExcuteDVRPlayer(atoi(strTid), atoi(strYear), atoi(strMonth), atoi(strDay), atoi(strHour), atoi(strMinute), atoi(strSecond));
		//~DVR
	}	


	*pResult = 0;
}

void CLogAccessDlg::OnClickLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	int nCol = pNMListView->iSubItem;

	if(nCol == ACL_RECFILE)
	{
#ifdef _NVR
		CString sDate, sTid, sTidStr;
		sTidStr = m_lclist.GetItemText(nItem, ACL_TERMINAL);
		sTid = sTidStr.Left(GetCodeSize(sTidStr));
		sDate = m_lclist.GetItemText(nItem, ACL_TIME);
		sDate.Replace(":", "");
		sDate.Replace("-", "");
		sDate.Replace(" ", "");
		if(CheckValidDate(sDate))
		{
			((CMainFrame *)AfxGetMainWnd())->ShowCCTVRecViewer(atoi(sTid), atoi(sDate.Mid(0, 4)), atoi(sDate.Mid(4, 2)), atoi(sDate.Mid(6, 2)), atoi(sDate.Mid(8, 2)), atoi(sDate.Mid(10, 2)), atoi(sDate.Mid(12, 2)));
		}
#endif

	}
	else if(nCol == ACL_COORDINATE)
	{

		CString strPosition = m_lclist.GetItemText(nItem, ACL_COORDINATE);
		int nFind = strPosition.Find(",");

#if 0
		CGoogleMapDlg dlg;
		dlg.m_dLatitude = atof(strPosition.Left(nFind));
		dlg.m_dLongitude = atof(strPosition.Mid(nFind + 1));
		dlg.DoModal();
#else

		HWND hWnd = ::FindWindow(0, "JSCall");	
		
		if(hWnd == NULL)
		{
			CString sPath;
			sPath.Format("%s%s", theApp.m_szProgramDir, "JSCall.exe");
			SHELLEXECUTEINFO Shell = {0};		
			Shell.cbSize  = sizeof(SHELLEXECUTEINFO);
			Shell.fMask   = SEE_MASK_NOCLOSEPROCESS;
			Shell.nShow   = SW_SHOW;
			Shell.lpVerb  = _T("open");
			Shell.lpFile  = sPath;
			::ShellExecuteEx(&Shell);			
		}

		int nRetryCount = 0;
		while(nRetryCount < 10)
		{
			hWnd = ::FindWindow(0, "JSCall");
			if(hWnd != NULL)
			{
				break;
			}
			else
			{
				nRetryCount++;
				Sleep(500);
			}
		}

		if(hWnd != NULL)
		{			
			COPYDATASTRUCT CpStruct;
			CString sData;
			sData.Format("%lf,%lf", atof(strPosition.Left(nFind)), atof(strPosition.Mid(nFind + 1)) );
			CpStruct.dwData = 0;
			CpStruct.cbData = strlen(sData);	//문자열 길이
			CpStruct.lpData = (void *)sData.GetBuffer(0);	//전송할 문자열
			::SendMessage(hWnd, WM_COPYDATA, (WPARAM)0, (LPARAM)&CpStruct);
		}
		else
		{
			AfxMessageBox("Not Found JSCall");
		}
#endif
	}
	else
	{
		//if(((CMainFrame*)AfxGetMainWnd())->m_pSavedPicDlg == NULL)
		{
			((CMainFrame*)AfxGetMainWnd())->RequestPictureToServer(m_lclist, nItem, "Log Search");
		}
	}

	*pResult = 0;
}

void CLogAccessDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	// TODO: Add your control notification handler code here
	if(pNMListView->uNewState == 3)
	{
		int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
		if(nItem < 0) return;

		int	nCol = pNMListView->iSubItem; // 동작하지 않음
		{
//		if(nCol != ACL_RECFILE)
			((CMainFrame*)AfxGetMainWnd())->RequestPictureToServer(m_lclist, nItem, "Log Search");
		}


		/*
//#ifdef _TAIL_GATE		
		CString str;
		str = m_lclist.GetItemText(nItem, ACL_OVERCOUNT);
#ifndef _DEBUG
		if(atoi(str) > 1)
#endif

		{
			char szFileName[MAX_PATH+1]={0,};
			CString strDate, strUserID, strTerminalID;
			strDate = m_lclist.GetItemText(nItem, ACL_TIME);
			strUserID = m_lclist.GetItemText(nItem, ACL_USERID);
			strTerminalID = m_lclist.GetItemText(nItem, ACL_TERMINAL);
			strDate.Remove('-');
			strDate.Remove(':');
			strDate.Remove(' ');
			sprintf(m_szFileName,"%s-%s-%08d-%08d.avi", strDate.Mid(0,8), strDate.Mid(8,6), atoi(strTerminalID), atoi(strUserID));
			sprintf(m_szFilePath, "c:\\%s", m_szFileName);

			IBOX_MOVIE_INFO mvInfo; memset(&mvInfo, 0, sizeof(IBOX_MOVIE_INFO));
			mvInfo.TimeInfo.year = atoi(strDate.Mid(0,4));
			mvInfo.TimeInfo.mon = atoi(strDate.Mid(4,2));
			mvInfo.TimeInfo.day = atoi(strDate.Mid(6,2));
			mvInfo.TimeInfo.hour = atoi(strDate.Mid(8,2));
			mvInfo.TimeInfo.min = atoi(strDate.Mid(10,2));
			mvInfo.TimeInfo.sec = atoi(strDate.Mid(12,2));
			mvInfo.TerminalID = atoi(strTerminalID);
			mvInfo.UserID = atoi(strUserID);
			
			((CMainFrame*)AfxGetMainWnd())->RequestMoiveToIBox(&mvInfo);

		}
		*/
//#endif		
	}	
	*pResult = 0;
}

void CLogAccessDlg::OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	*pResult = 0;
}

void CLogAccessDlg::Duzon_FileSave()
{
	 m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
 
	CString sPath;
	CString sFilter = "Text Files (*.txt) |*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("%04d%02d%02d.txt", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "txt", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		Duzon_SaveTextFile(sPath);
	}
	
	if(m_hWait)
	{
		::EndDialog(m_hWait, TRUE);
		m_hWait = NULL;
	}
}

void CLogAccessDlg::Duzon_SaveTextFile(CString sPath)
{
	HANDLE	hwFile = NULL;
	char	szBuf[1024];
	DWORD	dwActBytes;
	char	szCol[15][51]; memset(szCol, 0, sizeof(szCol));
	int		i = 0, j = 0;
	int		nCol = 9;
	int     nTotal = 0 , nTitlePos = 0;

	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
					   0, //FILE_SHARE_READ,
					   (LPSECURITY_ATTRIBUTES) NULL,
					   CREATE_ALWAYS,
					   FILE_ATTRIBUTE_NORMAL,
					   (HANDLE) NULL);


	if(hwFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(
			FORMAT_MESSAGE_ALLOCATE_BUFFER |
			FORMAT_MESSAGE_FROM_SYSTEM,
			0,
			GetLastError(),
			0,
			(char *)&ptr,
			1024,
			NULL);

		AfxMessageBox(ptr);
		LocalFree(ptr);
		return;
	}


	// Title 출력 없음
	// List 내용 출력
	char szDate[15], szTime[15];
	char szCard[SIZE_CARDNUM+1], szMode[3];
	char sCardNum[SIZE_CARDNUM+1];
	BYTE	retVal;
	CString str;
	long	len;

	int nCount = m_lclist.GetItemCount();	
	memset(szCol, 0, sizeof(szCol));

	for(i = 0; i < nCount; i ++)
	{
		for(j = 0; j < nCol; j ++)
		{
			m_lclist.GetItemText(i, j, szCol[j], 50);
		}
		// 인증 성공 기록만 저장함
		if(strcmp(szCol[8], theApp.multiLang->GetTextItem(TDS_SUCCESS))) continue;
		// 사원기록만 저장함
		if(strcmp(szCol[5], theApp.multiLang->GetTextItem(TDS_USER))) continue;

		// UID 를 통해 카드번호를 가져옴(UID = szCol[2])
		str.Format("where L_UID = %d", atol(szCol[2]));
		retVal = theApp.udb.dbRecordRead("iUserCard", 1, str,
			"C_CardNum", COL_VCHAR, sCardNum, sizeof sCardNum, &len);
		if(retVal != RSP_OK)
		{
			strcpy(sCardNum, "0000000000");
		}

		if(strlen(sCardNum) > 10) // 앞에서부터 버림
		{
			int kkk = strlen(sCardNum);
			int jjj = kkk - 10;
			sprintf(szCard, "%010s", &sCardNum[jjj]);
		}
		else
			sprintf(szCard, "%010s", sCardNum); // 앞에 '0' 채워 10자리 완성함



		if(!strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_1)) || !strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1)))
			strcpy(szMode, "01");
		else if(!strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_2)) || !strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2)))
			strcpy(szMode, "02");
		else if(!strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_3)) || !strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_3)))
			strcpy(szMode, "03");
		else if(!strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_4)) || !strcmp(szCol[6], theApp.multiLang->GetTextItem(TDS_AUTH_MODE_4)))
			strcpy(szMode, "04");
		else
			strcpy(szMode, "05");

		sprintf(szDate, "%.4s%.2s%.2s", &szCol[0][0], &szCol[0][5], &szCol[0][8]);
		sprintf(szTime, "%.2s%.2s%.2s", &szCol[0][11], &szCol[0][14], &szCol[0][17]);

		
		wsprintf(szBuf, "%s%s%s%s\r\n",szCard, szMode, szDate, szTime);

		WriteFile(hwFile, szBuf, strlen(szBuf), &dwActBytes, NULL);
	}

	CloseHandle(hwFile);

	m_status = theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE);
}

int CLogAccessDlg::DBSearchAccessLogToListCtrl(CListCtrl& m_lclist, int maxSearchNum, LPCSTR strQuery, LPCSTR strTable)
{
	// Connect UDB2
	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return 0;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return 0;
	}
	
	bool bResult = true;
	CString	str;

	char d_date[SIZE_DATEONLY+1]={0,};		long l_date;
	char d_time[SIZE_TIMEONLY+1]={0,};		long l_time;
	long d_tid;								long l_tid;
	long d_uid;								long l_uid;
	char d_name[256+1]={0,};				long l_name;
	char d_unique[256+1]={0,};				long l_unique;
	char d_card[40]={0,};					long l_card;
	long d_user;							long l_user;
	long d_mode;							long l_mode;
	long d_type;							long l_type;
	long d_result;							long l_result;
	long d_ispicture;						long l_ispicture;
	long d_Etc;								long l_Etc;
	char d_web[5]={0,};						long l_web = 0;
	char d_remark[256]={0,};				long l_remark = 0;
	char d_property[SIZE_LOG_PROPERTY+1];	long l_property;
	long d_device;							long l_device;
	long d_jobCode;							long l_jobCode;	
	long d_OverCount=0;						long l_OverCount;
	long d_NvrChannel[MAX_NVR_CHANNEL];		long l_NvrChannel;
	
	//20150206  add by hwang : 스마트폰 인증시 좌표정보 추가
	double d_Latitude = 0;					long l_Latitude;
	double d_Longitude = 0;					long l_Longitude;
	
	char d_mobilephone[15 + 1] = {0,};		long l_mobilephone;
	

	int		idx = 0;
	BYTE retVal;

	
	CString strNVRStartTime;
	strNVRStartTime.Format("%04d%02d%02d%02d%02d%02d", m_NVRStartTime.wYear,
		m_NVRStartTime.wMonth,
		m_NVRStartTime.wDay,
		m_NVRStartTime.wHour,
		m_NVRStartTime.wMinute,
		m_NVRStartTime.wSecond);
	/*
	CString strNVRStartTime, strNVREndTime, strDate;
	strNVRStartTime.Format("%04d%02d%02d%02d%02d%02d", m_NVRStartTime.wYear,
													   m_NVRStartTime.wMonth,
													   m_NVRStartTime.wDay,
													   m_NVRStartTime.wHour,
													   m_NVRStartTime.wMinute,
													   m_NVRStartTime.wSecond);
	strNVREndTime.Format("%04d%02d%02d%02d%02d%02d", m_NVREndTime.wYear,
													 m_NVREndTime.wMonth,
													 m_NVREndTime.wDay,
													 m_NVREndTime.wHour,
													 m_NVREndTime.wMinute,
													 m_NVREndTime.wSecond);
	*/

#ifdef _NVR
	retVal = theApp.udb.dbFetchRead(strTable, 24, strQuery,			//23->24
#else
	retVal = theApp.udb.dbFetchRead(strTable, 20, strQuery,			//23->24
#endif
					"distinct tEnter.C_Date", COL_CHAR, d_date, sizeof d_date, &l_date,
					"tEnter.C_Time", COL_CHAR, d_time, sizeof d_time, &l_time,
					"tEnter.L_TID", COL_LONG, &d_tid, sizeof d_tid, &l_tid,
					"tEnter.L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid,
					"tEnter.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"tEnter.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"tEnter.C_Card", COL_VCHAR, d_card, sizeof d_card, &l_card,
					"tEnter.L_UserType", COL_LONG, &d_user, sizeof LONG, &l_user,
					"tEnter.L_Mode", COL_LONG, &d_mode, sizeof LONG, &l_mode,
					"tEnter.L_MatchingType", COL_LONG, &d_type, sizeof LONG, &l_type,
					"tEnter.L_Result", COL_LONG, &d_result, sizeof LONG, &l_result,
					"tEnter.C_Property", COL_VCHAR, d_property, sizeof d_property, &l_property,
					"tEnter.L_JobCode", COL_LONG, &d_jobCode, sizeof LONG, &l_jobCode,
					"tEnter.L_IsPicture", COL_LONG, &d_ispicture, sizeof LONG, &l_ispicture,
					"tEnter.L_Etc", COL_LONG, &d_Etc, sizeof LONG, &l_Etc,
					"tEnter.L_Device", COL_LONG, &d_device, sizeof LONG, &l_device,
					"tEnter.L_OverCount", COL_LONG, &d_OverCount, sizeof LONG, &l_OverCount,
#ifdef _NVR
					"tEnter.L_NvrChannel1", COL_LONG, &d_NvrChannel[0], sizeof LONG, &l_NvrChannel,
					"tEnter.L_NvrChannel2", COL_LONG, &d_NvrChannel[1], sizeof LONG, &l_NvrChannel,
					"tEnter.L_NvrChannel3", COL_LONG, &d_NvrChannel[2], sizeof LONG, &l_NvrChannel,
					"tEnter.L_NvrChannel4", COL_LONG, &d_NvrChannel[3], sizeof LONG, &l_NvrChannel,
#endif //_NVR
					"tEnter.D_Latitude", COL_DOUBLE, &d_Latitude, sizeof(DOUBLE), &l_Latitude,
					"tEnter.D_Longitude", COL_DOUBLE, &d_Longitude, sizeof(DOUBLE), &l_Longitude,
					"tEnter.C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone
					);


	while(retVal == RSP_OK)
	{
		if(idx >= maxSearchNum)
		{
			idx = -1;
			break;
		}

		memset(d_property, 0x00, sizeof(d_property));
		d_device = 0;

		d_Latitude = 0;
		d_Longitude = 0;
		memset(&d_mobilephone, 0x00, sizeof(d_mobilephone));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// List에 아이템을 Insert한다
			str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", &d_date[0], &d_date[4], &d_date[6], &d_time[0], &d_time[2], &d_time[4]);

			m_lclist.InsertItem(idx, "", 0);
	//		m_lclist.SetItem(idx, 0, LVIF_IMAGE, NULL, 2, INDEXTOSTATEIMAGEMASK(0), LVIS_STATEIMAGEMASK, 0);
			m_lclist.SetItemText(idx, ACL_TIME, str);//m_lclist.InsertItem(idx, str);

			//출입문 ID
			CString strTerminalName;
			if(((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(d_tid, strTerminalName))
			{
				str.Format("%s : %s", Val2Str(d_tid, sc.tidCipher), strTerminalName);
				m_lclist.SetItemText(idx, ACL_TERMINAL, str);
			}
			else
			{
				m_lclist.SetItemText(idx, ACL_TERMINAL, Val2Str(d_tid, sc.tidCipher));
			}
			
			//사용자 ID
			if(d_uid < 0) str = NONE_DEFINED;
			else str = Val2Str(d_uid, sc.uidCipher);
			m_lclist.SetItemText(idx, ACL_USERID, str);

			// 현재 tEnter에서도 이름/주민번호가 정보가 있는데 왜 tUser에서 읽어야 하는지를 모르겠음.
			// 추정하건데 초창기버전에서는 tEnter에 해당 정보가 없어 별도로 DB에서 읽어서 넣으준 것으로 추정됨
			// 인증성공 기록에 한해서 UserType에 따라 ViewEmploye, ViewVisitor에서 얻어서 넣어주게 수정했음 ==> by kks(2013.11.12)

			//출입자 NAME
			if(strlen(d_name) == 0 && d_result == 0)
			{
				CString str;
				if(d_user == 0) // 사용자
				{
					((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(d_uid, EMP_NAME, str);
				}
				else // 방문자
				{
					((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetListItemWithID(d_uid, VST_NAME, str);
				}
				strcpy(d_name, str);
			}
			m_lclist.SetItemText(idx, ACL_USERNAME, d_name);
			//출입자 주민번호
			if(strlen(d_unique) == 0 && d_result == 0)
			{
				CString str;
				if(d_user == 0) // 사용자
				{
					((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(d_uid, EMP_UNIQUE, str);
				}
				else // 방문자
				{
					((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetListItemWithID(d_uid, VST_UNIQUE, str);
				}
				strcpy(d_unique, str);
			}
			m_lclist.SetItemText(idx, ACL_UNIQUEID, d_unique);

			// 단말기 기능정보 얻기
			CString strFunc;
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(d_tid, TNL_FUNCTION, strFunc);
			long d_FnWork = 0, d_FnMeal = 0, d_FnSchool = 0;
			if(strFunc.Find(theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE)) >= 0) d_FnWork = 1;
			if(strFunc.Find(theApp.multiLang->GetTextItem(TDS_MEAL)) >= 0) d_FnMeal = 1;
			if(strFunc.Find(theApp.multiLang->GetTextItem(TDS_SCHOOL)) >= 0) d_FnSchool = 1;

			if(d_FnMeal)
			{
				//출입자 Class(User or Visitor)
				if(d_user == 0) str = theApp.multiLang->GetTextItem(TDS_USER);
				else if(d_user == 1) str = theApp.multiLang->GetTextItem(TDS_VISITOR);
				else str = NONE_DEFINED;

				// 식사구분(사용자 구분에 표시 ==> 방문객은 인증실패)
				switch(d_Etc) {
				case 0:
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_1); 
					break;
				case 1:
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_2); 
					break;
				case 2:
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_3); 
					break;
				case 3:
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_4); 
					break;
				case 4:
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_5); 
					break;
				default:
					str.Format(NONE_DEFINED);
					break;
				}
				m_lclist.SetItemText(idx, ACL_CLASS, str);
				
				// 메뉴구분(펑션키 ==> Mode에 표시)
				if(d_mode == 1)
					str.Format(_T("Meal 1"));
				else if(d_mode == 2)
					str.Format(_T("Meal 2"));
				else if(d_mode == 4)
					str.Format(_T("Meal 3"));
				else if(d_mode == 5)
					str.Format(_T("Meal 4"));
				else
					str.Format(NONE_DEFINED);				
				m_lclist.SetItemText(idx, ACL_MODE, str);
			}

			else
			{

				//출입자 Class(User or Visitor)
				if(d_user == 0) str = theApp.multiLang->GetTextItem(TDS_USER);
				else if(d_user == 1) str = theApp.multiLang->GetTextItem(TDS_VISITOR);
				else str = NONE_DEFINED;
				m_lclist.SetItemText(idx, ACL_CLASS, str);

				//출입 Mode
				if(d_mode == 1) 
				{
					if(d_FnWork)
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_1);
					else
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1);
				}
				else if(d_mode == 2) 
				{
					if(d_FnWork)
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_2);
					else
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2);
				}
				else if(d_mode == 3) 
				{
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_ACCESS);
				}
				else if(d_mode == 4) 
				{
					if(d_FnWork)
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_3);
					else
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_3);
				}
				else if(d_mode == 5) 
				{
					if(d_FnWork)
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_4);
					else
						str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_4);
				}
				else if(d_mode == 241) // 0xF1
				{
					// In data for people count
					str = "In";
				}
				else if(d_mode == 242) // 0xF2
				{
					// In data for people count
					str = "Out";
				}
				else if(d_mode == 48) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_0);
				else if(d_mode == 49) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_1);
				else if(d_mode == 50) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_2);
				else if(d_mode == 51) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_3);
				else if(d_mode == 52) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_4);
				else if(d_mode == 53) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_5);
				else if(d_mode == 54) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_6);
				else if(d_mode == 55) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_7);
				else if(d_mode == 56) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_8);
				else if(d_mode == 57) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_9);
				else if(d_mode == 64) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_0);
				else if(d_mode == 65) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_1);
				else if(d_mode == 66) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_2);
				else if(d_mode == 67) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_3);
				else if(d_mode == 68) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_4);
				else if(d_mode == 69) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_5);
				else if(d_mode == 70) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_6);
				else if(d_mode == 71) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_7);
				else if(d_mode == 72) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_8);
				else if(d_mode == 73) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_9);
				else if(d_mode > 100 && d_mode <= 160)
				{
					str.Format("Ext:%02d", d_mode-100);
				}
				else str = NONE_DEFINED;

				m_lclist.SetItemText(idx, ACL_MODE, str);
			}

#ifdef _SHIFT_MODE
			switch(d_mode)
			{
			case 1: // Start Shift
				str.Format("F1"); break;
			case 5: // Start Break
				str.Format("F2"); break;
			case 101: // Start Meal
				str.Format("F3"); break;
			case 2: // End Shift
				str.Format("F4"); break;
			case 4: // End Break
				str.Format("F5"); break; 
			case 102: // End Meal
				str.Format("F6"); break; 
			}					
			m_lclist.SetItemText(idx, ACL_MODE, str);
#endif
			//출입 Type
			if(d_type == 0) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0);
			else if(d_type == 1) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1);
			else if(d_type == 2) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2);
			else if(d_type == 3) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3);
			else if(d_type == 4) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE4);
			else if(d_type == 5) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5); // 1:N Face
			else if(d_type == 6) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE6); // 1:1 Face
			else if(d_type == 7) str = theApp.multiLang->GetTextItem(TDC_MOBILEKEY);
			else if(d_type == 8) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE_8);
			else if(d_type == 9) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE_9);
			else if(d_type == 0x10) str = "RFID";  // RFID for People Count
			else if(d_type == 0xF0) str = "Inside";  // Inside Open Switch
			else str = NONE_DEFINED;
			m_lclist.SetItemText(idx, ACL_TYPE, str);
			//출입 Result
			//itoa(d_result, (char*)str.GetBuffer(0), 10);

			switch(d_result)
			{
				case 0x00: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_SUCCESS));break;
				case 0x01: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_INVALID_USER));break;
				case 0x02: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_MATCHING_FAILED));break;
				case 0x03: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_NO_PERMISSION));break;
				case 0x04: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_CAPTURE_FAILED));break;
				case 0x05: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_DUPLICATE));break;
				case 0x06: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_BAD_PASSBACK));break;
				case 0x09: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FACE_DETECTION));break;
				case 0x0a: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));break;
				case 0x0b: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MEALPAY));break;
				case 0x0c: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MEALTIME));break;
				case 0x0d: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_NOT_EXISTS_MEALCODE));break;
				case 0x0e: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_PERIOD));break;
				case 0x0f: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MEAL_LIMIT));break;
				case 0x10: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_DAY_LIMIT));break;
				case 0x11: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MONTH_LIMIT));break;
				case 0x20: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_SOFT_PASSBACK_SUCCESS));break;
				case 0x21: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));break;				
				case 0x22: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_RESULT_LOW_ISSUECOUNT));break;
				case 0x23: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_RESULT_MKEY_EXPIRED));break;
				case 0x24: m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_RESULT_PHONE_MISMATCH));break;
				default:
					m_lclist.SetItemText(idx,ACL_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL));
			}

			if(d_ispicture > 0)
			{
				m_lclist.SetItem(idx, ACL_TIME, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
			}
			else
			{
				m_lclist.SetItem(idx, ACL_TIME, LVIF_IMAGE, NULL, 0, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
			}
			/*
			if(d_result == 0)
				m_lclist.SetItemText(idx, 8, theApp.multiLang->GetTextItem(TDS_SUCCESS));
			else
				m_lclist.SetItemText(idx, 8, theApp.multiLang->GetTextItem(TDS_FAIL));
			*/
			//m_lclist.SetItemText(idx, 8, str);
			// Next Data

			// 로그 속성
			m_lclist.SetItemText(idx, ACL_PROPERTY, d_property);


			if(d_device == 0)
				str = "";
			else if(d_device == 1)
				str = theApp.multiLang->GetTextItem(TDC_DUMMY_READER);
			else if(d_device-2 >= 0 && d_device-2 < 8)
			{
				// MCP-040 Reader ID
				str.Format("%s %d", theApp.multiLang->GetTextItem(TDS_READER), d_device -2);
			}
			else if(d_device-2 >= 8 && d_device-2 <= 11)
			{
				// Wiegand 1 ~ 4
				long WiegandID = d_device-2 - 7;
				str.Format("Wiegand %d", WiegandID);
			}
			else
			{
				str.Format("%d", d_device);
			}

			m_lclist.SetItemText(idx, ACL_EXTDEVICE, str);

			str.Format("%d", d_OverCount);
			m_lclist.SetItemText(idx, ACL_OVERCOUNT, str);

#ifdef _NVR//녹화영상 이미지 출력
			
			if( ((CMainFrame*)AfxGetMainWnd())->m_IsNvrLicense == TRUE)
			{
				CString strDateTime;
				strDateTime.Format("%s%s", d_date, d_time);
				for(int i = 0; i < MAX_NVR_CHANNEL; i ++)
				{
					if(d_NvrChannel[i] == 1)
					{
						if(strncmp(strDateTime, strNVRStartTime, 14) > 0 || strncmp(strDateTime, strNVRStartTime, 14) == 0)
						{
							m_lclist.SetItem(idx, ACL_RECFILE, LVIF_IMAGE, NULL, 2, INDEXTOSTATEIMAGEMASK(0), LVIS_STATEIMAGEMASK, 0);
							break;
						}
					}
				}
			}
#endif //NVR

			//모바일키 전화번호
//			m_lclist.SetItemText(idx, ACL_MOBILEPHONE, d_mobilephone);
			
			//위성 좌표
			str.Format("%lf,%lf", d_Latitude, d_Longitude);
			m_lclist.SetItemText(idx, ACL_COORDINATE, str);
			
			idx ++;
		}
		else
		{
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tEnter] Fail to get Result.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();

	udb2.dbDisconnect();
	udb2.svrDisconnect();
	
	return idx;
}

BOOL CLogAccessDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

void CLogAccessDlg::CheckRecFilePeriod()
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = 0xA5;				//녹화영상 기간 정보 조회(일괄)
	bh.ClientID = sc.cid;
	bh.TerminalID = 0;
	bh.Param3[0] = 0x01;
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);		
}

LRESULT CLogAccessDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	switch(ph.Command)
	{
	case 0xA5:
		{
			memcpy(&m_NVRStartTime, &rcvBuf[LEN_HEADER], sizeof(SYSTEMTIME));
			memcpy(&m_NVREndTime, &rcvBuf[LEN_HEADER + sizeof(SYSTEMTIME)], sizeof(SYSTEMTIME)); 
		} 
		break;
	}
	return 0L;
}

BOOL CLogAccessDlg::CheckValidDate(CString strDate)
{
#ifdef _NVR
	if( ((CMainFrame*)AfxGetMainWnd())->m_IsNvrLicense == FALSE)
	{
		return FALSE;
	}
#endif //_NVR

	CString strBeginTime, strEndTime;
	strBeginTime.Format("%04d%02d%02d%02d%02d%02d", m_NVRStartTime.wYear,
													m_NVRStartTime.wMonth,
													m_NVRStartTime.wDay,
													m_NVRStartTime.wHour,
													m_NVRStartTime.wMinute,
													m_NVRStartTime.wSecond);


	strEndTime.Format("%04d%02d%02d%02d%02d%02d", m_NVREndTime.wYear,
													m_NVREndTime.wMonth,
													m_NVREndTime.wDay,
													m_NVREndTime.wHour,
													m_NVREndTime.wMinute,
													m_NVREndTime.wSecond);
	
 	if( (strcmp(strDate, strBeginTime) == 0 || strcmp(strDate, strBeginTime) > 0) &&
		(strcmp(strDate, strEndTime) == 0 || strcmp(strDate, strEndTime) < 0) )
	{
		return TRUE;
	}

	/*
	SYSTEMTIME m_SelectDate;
	m_SelectDate.wYear = atoi(strDate.Mid(0, 4));
	m_SelectDate.wMonth = atoi(strDate.Mid(4, 2));
	m_SelectDate.wDay = atoi(strDate.Mid(6, 2));
	m_SelectDate.wHour = atoi(strDate.Mid(8, 2));
	m_SelectDate.wMinute = atoi(strDate.Mid(10, 2));
	m_SelectDate.wSecond = atoi(strDate.Mid(12, 2));
	m_SelectDate.wMilliseconds = 0;

	FILETIME fTmBegin, fTmEnd, fTmSelect;

	SystemTimeToFileTime(&m_NVRStartTime, &fTmBegin);
	SystemTimeToFileTime(&m_NVREndTime, &fTmEnd);
	SystemTimeToFileTime(&m_SelectDate, &fTmSelect);

	ULONGLONG *uValBegin, *uValEnd, *uValSelect;

	uValBegin = (ULONGLONG *)&fTmBegin;
	uValEnd = (ULONGLONG *)&fTmEnd;
	uValSelect = (ULONGLONG *)&fTmSelect;

	if( (*uValBegin <= *uValSelect) &&
		(*uValSelect <= *uValEnd) )
	{
		return TRUE;
	}
	else
	{
		return FALSE;
	}
	*/

	return FALSE;
}

//DVR
void CLogAccessDlg::ExcuteDVRPlayer(int tid, int year, int month, int day, int hour, int minute, int second) 
{
	// TODO: Add your control notification handler code here
	
	BOOL rc = FALSE;
	
	STARTUPINFO si = { 0 };
	si.cb = sizeof(si);
	si.dwFlags = STARTF_USESHOWWINDOW;
	si.wShowWindow = SW_SHOW;// SW_HIDE;
	
	PROCESS_INFORMATION pi = { 0 };
	char  szCmdLine[1024];

	char m_szProgramDir[MAX_PATH+1];
	if(GetProgramDirectory(m_szProgramDir) == FALSE)
	sprintf(m_szProgramDir, ".\\");
	sprintf(szCmdLine, "%sDVRPlayer.exe", m_szProgramDir);
	rc = ::CreateProcess(NULL, (LPTSTR)szCmdLine, NULL, NULL, FALSE, 
		NORMAL_PRIORITY_CLASS, NULL, NULL, &si, &pi);
	
	// close process and thread handles now (app will continue to run)
	if (pi.hProcess)
		::CloseHandle(pi.hProcess);
	if (pi.hThread)
		::CloseHandle(pi.hThread);

	Sleep(700);

	stDVRConfig m_dvrConfig;	
	TERMINAL_DVR_INFO *pTerminalDVRInfo = theApp.m_mapTerminalDVRInfo[tid];
	if(pTerminalDVRInfo)
	{			
		DVRINFO *pDVRInfo = theApp.m_mapDVRInfo[pTerminalDVRInfo->dvrID];
		if(pDVRInfo)
		{
			strcpy(m_dvrConfig.ip , pDVRInfo->dvrIP);
			m_dvrConfig.port = pDVRInfo->dvrPort;
			strcpy(m_dvrConfig.id , pDVRInfo->dvrLoginID);
			strcpy(m_dvrConfig.pwd , pDVRInfo->dvrLoginPW);
			
			COleDateTime evtTime;
			evtTime.SetDateTime(year, month, day, hour, minute, second);
			evtTime -= COleDateTimeSpan (0, 0, 0, pDVRInfo->prevTime);			
			
			m_dvrConfig.ti.year = evtTime.GetYear();
			m_dvrConfig.ti.mon = evtTime.GetMonth();
			m_dvrConfig.ti.day = evtTime.GetDay();
			m_dvrConfig.ti.hour = evtTime.GetHour();
			m_dvrConfig.ti.min = evtTime.GetMinute();
			m_dvrConfig.ti.sec = evtTime.GetSecond();
			
			m_dvrConfig.channel[0] = pTerminalDVRInfo->chnl[0];
			m_dvrConfig.channel[1] = pTerminalDVRInfo->chnl[1];
			
			COPYDATASTRUCT cds;
			cds.dwData = WM_DVR_START;
			cds.cbData = sizeof(stDVRConfig);
			cds.lpData = &m_dvrConfig;
			
			CString strCaption;
			strCaption.Format("DVRPlayer");
			HWND hWndTemp = ::FindWindow(NULL, strCaption);
			
			if(::IsWindow(hWndTemp))
			{
				::SendMessage(hWndTemp, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
			}
		}	
	}
	
}
//~DVR

void CLogAccessDlg::OnChangeEdSccdkey() 
{
	// TODO: If this is a RICHEDIT control, the control will not
	// send this notification unless you override the CDialog::OnInitDialog()
	// function and call CRichEditCtrl().SetEventMask()
	// with the ENM_CHANGE flag ORed into the mask.
	
	// TODO: Add your control notification handler code here

	UpdateData(TRUE);
// 	int index=m_cbkey.FindString(1, m_scCdKey);
// 	//int index=m_cbkey.SelectString(0, m_scCdKey);
// 	//int i=m_key.Find(m_scCdKey, 2);	
// 	m_cbkey.SetCurSel(index);


	int cnt = m_cbkey.GetCount();

	CString tmp;
	for (int i = 0; i < cnt; i ++)
	{
		m_cbkey.GetLBText(i, tmp);

		if (tmp.Find(m_scCdKey, 0) >=0 )
		{
			m_cbkey.SetCurSel(i);
			break;
		}
	}	
	//UpdateData(FALSE);


}

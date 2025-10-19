// DataQueryDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DataQueryDlg.h"
#include "SyncTerminalDlg.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "ExportUserToUSBDlg.h"

#if 1	//인증수단 확장
	#include "../Common/Base64/base64.h"
#endif

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDataQueryDlg dialog
char g_szSheetName[2][50] = {"User","Visitor"};

CDataQueryDlg::CDataQueryDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDataQueryDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDataQueryDlg)
	m_status = _T("");
	m_IsAllType = FALSE;
	m_IsCard = FALSE;
	m_IsFace = FALSE;
	m_IsFp = FALSE;
	m_IsFpCard = FALSE;
	m_IsMobileKey = FALSE;
	m_IsPw = FALSE;
	m_andor = -1;
	//}}AFX_DATA_INIT
	m_hWait = NULL;
	bThreadRun = FALSE;
}


void CDataQueryDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDataQueryDlg)
	DDX_Control(pDX, IDC_STATUS, m_ctrlStatus);
	DDX_Control(pDX, IDC_CB_CODE, m_cbCode);
	DDX_Control(pDX, IDC_CB_DETAIL, m_cbDetail);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_CB_TARGET, m_cbTarget);
	DDX_Text(pDX, IDC_STATUS, m_status);
	DDX_Check(pDX, IDC_CH_ALLTYPE, m_IsAllType);
	DDX_Check(pDX, IDC_CH_CARD, m_IsCard);
	DDX_Check(pDX, IDC_CH_FACE, m_IsFace);
	DDX_Check(pDX, IDC_CH_FP, m_IsFp);
	DDX_Check(pDX, IDC_CH_FP_CARD, m_IsFpCard);
	DDX_Check(pDX, IDC_CH_MOBILEKEY, m_IsMobileKey);
	DDX_Check(pDX, IDC_CH_PW, m_IsPw);
	DDX_CBIndex(pDX, IDC_CB_ANDOR, m_andor);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CDataQueryDlg, CDialog)
	//{{AFX_MSG_MAP(CDataQueryDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_CBN_SELCHANGE(IDC_CB_TARGET, OnSelchangeCbTarget)
	ON_CBN_SELCHANGE(IDC_CB_DETAIL, OnSelchangeCbDetail)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFilesave)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_SEND, OnBtSend)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_EXPORT_TOUSB, OnBtExportToUSB)
	ON_BN_CLICKED(IDC_CH_ALLTYPE, OnChAlltype)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDataQueryDlg message handlers

UINT SearchUserInfo(LPVOID pParam)
{
	CDataQueryDlg *pDataQueryDlg  = (CDataQueryDlg *)pParam;
	if(pDataQueryDlg != NULL)
	{
		pDataQueryDlg->bThreadRun = TRUE;
		pDataQueryDlg->UserLoadData();
	}

	pDataQueryDlg->bThreadRun = FALSE;
//	AfxEndThread(0, TRUE);	
	return 0;
}

void CDataQueryDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_DATA_QUERY));
	GetDlgItem(IDC_ST_CONDITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONDITION_SETTING));
	GetDlgItem(IDC_ST_DETAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETAIL_CONDITION));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
//	GetDlgItem(IDC_ST_AUTHTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVETO_CSV));
	GetDlgItem(IDC_BT_EXPORT_TOUSB)->SetWindowText(theApp.multiLang->GetTextItem(TDM_COPYTO_USB));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_BT_SEND)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEND_TO_TERMINAL));

#if 1	//인증수단 확장
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString(_T("OR"));
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString(_T("AND"));
	
	GetDlgItem(IDC_CH_ALLTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
	GetDlgItem(IDC_CH_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FINGERPRINT));
	GetDlgItem(IDC_CH_FPCARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2));
	GetDlgItem(IDC_CH_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_CH_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3));
	GetDlgItem(IDC_CH_FACE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FACE));
	GetDlgItem(IDC_CH_MOBILEKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY));	

	m_andor = 0;
	((CButton *)GetDlgItem(IDC_CH_ALLTYPE))->SetCheck(TRUE);
	OnChAlltype();
	UpdateData(FALSE);
#endif
}

void CDataQueryDlg::ResetColumn()
{
	UpdateData(TRUE);
	if(m_cbTarget.GetCurSel() == 0)
	{
		m_lcList.SetColumnWidth(TNU_CHECK, 25); // Check Column
		m_lcList.SetColumnWidth(TNU_USERID, 80);
		m_lcList.SetColumnWidth(TNU_NAME, 100);
		m_lcList.SetColumnWidth(TNU_UNIQUEID, 120);
		m_lcList.SetColumnWidth(TNU_BRANCH, 85);
		m_lcList.SetColumnWidth(TNU_DEPARTMENT, 85);
		m_lcList.SetColumnWidth(TNU_TITLE, 85);
		m_lcList.SetColumnWidth(TNU_AUTHORITY, 85);
		m_lcList.SetColumnWidth(TNU_ACCESSGROUP, 85);
		m_lcList.SetColumnWidth(TNU_CODE_TA, 85);
		m_lcList.SetColumnWidth(TNU_CODE_MEAL, 85);
		m_lcList.SetColumnWidth(TNU_CODE_PAYROLL, 85);
		m_lcList.SetColumnWidth(TNU_AUTH_TYPE, 70);
		m_lcList.SetColumnWidth(TNU_EXCEPTPASSBACK, 70);
		if(sc.authdata)
		{
			m_lcList.SetColumnWidth(TNU_IDENTIFY, 70);
			m_lcList.SetColumnWidth(TNU_AUTH_PWD, 70);
			m_lcList.SetColumnWidth(TNU_AUTH_CARD, 70);
			m_lcList.SetColumnWidth(TNU_AUTH_FPDATA, 70);
			m_lcList.SetColumnWidth(TNU_LOGON_PWD, 70);
#if 1	//인증수단 확장
			m_lcList.SetColumnWidth(TNU_FACE_IDENTIFY, 70);
			m_lcList.SetColumnWidth(TNU_AUTH_FACE, 70);
#endif
		}		
	}
	else
	{
		m_lcList.SetColumnWidth(TNV_CHECK, 25); // Check Column
		m_lcList.SetColumnWidth(TNV_USERID, 80);
		m_lcList.SetColumnWidth(TNV_NAME, 100);
		m_lcList.SetColumnWidth(TNV_SOCIALID, 120);
		m_lcList.SetColumnWidth(TNV_ACCESSGROUP, 85);
		m_lcList.SetColumnWidth(TNV_VISITOR_COMPANY, 85);
		m_lcList.SetColumnWidth(TNV_VISITOR_INFO, 85);
		m_lcList.SetColumnWidth(TNV_VISIT_BRANCH, 85);
		m_lcList.SetColumnWidth(TNV_VISIT_DEPARTMENT, 85);
		m_lcList.SetColumnWidth(TNV_VISIT_PERSON, 85);
		m_lcList.SetColumnWidth(TNV_VISIT_PURPOSE, 85);
		m_lcList.SetColumnWidth(TNV_AUTH_TYPE, 70);
		if(sc.authdata)
		{
			m_lcList.SetColumnWidth(TNV_IDENTIFY, 70);
			m_lcList.SetColumnWidth(TNV_AUTH_PWD, 70);
			m_lcList.SetColumnWidth(TNV_AUTH_CARD, 70);
			m_lcList.SetColumnWidth(TNV_AUTH_FPDATA, 70);
			m_lcList.SetColumnWidth(TNV_LOGON_PWD, 70);
		}
	}
}

BOOL CDataQueryDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();

	if(!sc.logon.auth.outEmploye)
	{
		GetDlgItem(IDC_BT_SEARCH)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_FILESAVE)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_SEND)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_EXPORT_TOUSB)->EnableWindow(FALSE);
	}
	if(!sc.logon.auth.modEmploye) GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);

//	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_USER));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_VISITOR));
//	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_TERMINAL));
	m_cbTarget.SetCurSel(0);
	
	// 사용자 정보 코드
	InitializeCbDetail();



	OnSelchangeCbTarget();

	m_status = theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION);
	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CDataQueryDlg::OnDestroy() 
{
	m_strAuthArray.RemoveAll();

	CDialog::OnDestroy();
}

void CDataQueryDlg::OnBtSearch() 
{
	UpdateData(TRUE);
	AfxBeginThread((AFX_THREADPROC)SearchUserInfo, this, THREAD_PRIORITY_BELOW_NORMAL);
}

void CDataQueryDlg::OnSelchangeCbTarget() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	m_lcList.DeleteAllItems();
	for(int i = 0; i < m_strColArray.GetSize()+1; i ++) m_lcList.DeleteColumn(0);

	m_strColArray.RemoveAll();

//	m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL));
	m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_ID));
	m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_NAME));
	
	switch(m_cbTarget.GetCurSel())
	{
		case 0: // User			

			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_UNIQUEID));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_BRANCH));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_TITLE));
			
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_AUTHORITY));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_CODE_TA));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_CODE_MEAL));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_EXCEPT_PASSBACK));

			if(sc.authdata)
			{
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0)); // 1:N
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_AUTH_PWD));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_CARD));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_FP));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_LOGON_PWD));
#if 1	//인증수단 확장
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_FACE_INFO));
#endif
			}
			
			break;
		case 1: // Visitor
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_SOCIALID));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_VISITOR_COMPANY));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_VISITOR_INFO));

			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_VISIT_BRANCH));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_VISIT_DEPARTMENT));

			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_VISIT_PERSON));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_VISIT_PURPOSE));
			m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
			if(sc.authdata)
			{
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0)); // 1:N
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_AUTH_PWD));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_CARD));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_FP));
				m_strColArray.Add(theApp.multiLang->GetTextItem(TDC_LOGON_PWD));
			}
			break;
	}

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	for(i = 0; i < m_strColArray.GetSize(); i ++)
	{
		m_lcList.InsertColumn(i+1, m_strColArray.GetAt(i), LVCFMT_CENTER); // Check Column
	}
	if(!LoadListColumnWidth(m_lcList, "Data Query")) ResetColumn();
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lcList.SetImageList(&m_image,LVSIL_SMALL); 
	
	m_cbDetail.SetCurSel(0);
	m_cbCode.SetCurSel(0);

	switch(m_cbTarget.GetCurSel())
	{
		case 0: // 사용자 조회
			InitializeCbDetail();
			if(sc.logon.auth.outEmploye) 
			{
				GetDlgItem(IDC_BT_SEND)->EnableWindow(TRUE);
				GetDlgItem(IDC_BT_EXPORT_TOUSB)->EnableWindow(TRUE);
			}
			break;
		case 1: // 방문자 조회
			InitializeCbDetail();
			GetDlgItem(IDC_BT_SEND)->EnableWindow(FALSE);
			GetDlgItem(IDC_BT_EXPORT_TOUSB)->EnableWindow(FALSE);
			break;
		case 2: // 단말기별 출입 가능자 조회
			m_cbCode.EnableWindow(FALSE);
			GetDlgItem(IDC_BT_EXPORT_TOUSB)->EnableWindow(FALSE);
			break;
	}
	UpdateData(FALSE);
}

void CDataQueryDlg::OnSelchangeCbDetail() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	InitializeCbCode();

	UpdateData(FALSE);
}

void CDataQueryDlg::MakeSearchCondition_User(CString &strQuery)
{
	CString strFilter("");
	CString str;

	if(m_cbDetail.GetCurSel() == 0) // Search All
	{
	}
	else if(m_cbDetail.GetCurSel() == 1 && sc.logon.auth.mgrScope == 2) // 사업장
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Office = '%s'", str.Mid(0, GetCodeSize(str)));
		strQuery += strFilter;
	}
	else if(m_cbDetail.GetCurSel() == 2) // 부서
	{

		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Post = '%s'", str.Mid(0, GetCodeSize(str)));
		strQuery += strFilter;
	}
	else if(m_cbDetail.GetCurSel() == 3) // 출입그룹
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" a.C_AccessGroup = '%s'", str.Mid(0, 4));
		strQuery += strFilter;
	}
	else if(m_cbDetail.GetCurSel() == 4) // 관리권한
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Authority = '%s'", str.Mid(0, 4));
		strQuery += strFilter;
	}
	else if(m_cbDetail.GetCurSel() == 5) // 근태코드
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Work = '%s'", str.Mid(0, 4));
		strQuery += strFilter;
	}	
	else if(m_cbDetail.GetCurSel() == 6) // 식수코드
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Meal = '%s'", str.Mid(0, 4));
		strQuery += strFilter;
	}	
	else if(m_cbDetail.GetCurSel() == 7) // 
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Money = '%s'", str.Mid(0, 4));
		strQuery += strFilter;
	}
	

	if( m_IsAllType == FALSE )
	{
		BYTE byData[2];
		USER_PROPERTY up;
		USER_PROPERTY_EX up_ex;	
		memset(&byData, 0x00, sizeof(byData));
		memset(&up, 0x00, sizeof(USER_PROPERTY));
		memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));
		
		up.finger = m_IsFp;
		up.fpcard = m_IsFpCard;
		up.password = m_IsPw;
		up.card = m_IsCard;
		up.operation = m_andor;		
		up_ex.face = m_IsFace;
		up_ex.mobilekey = m_IsMobileKey;
		
		memcpy(&byData[0], &up, sizeof(USER_PROPERTY));
		memcpy(&byData[1], &up_ex, sizeof(USER_PROPERTY_EX));
		
		long nAuthValue;
		nAuthValue = byData[0];
		nAuthValue += byData[1] << 8;

		if(strQuery == "")	strQuery += " where";
		else strQuery += " and";
		strFilter.Format(" (a.L_AuthValue = %d or a.L_AuthValue = %d or a.L_AuthValue = %d or a.L_AuthValue = %d)", nAuthValue, nAuthValue + 128, nAuthValue + 64, nAuthValue + 128 + 64);	//관리자정보 혹은 지문의 1:N을 조합에 넣음.
		strQuery += strFilter;
	}
}

void CDataQueryDlg::MakeSearchCondition_Visitor(CString &strQuery)
{
	CString strFilter("");
	CString str;

	if(m_cbDetail.GetCurSel() == 0) // Search All
	{
	}
	else if(m_cbDetail.GetCurSel() == 1 && sc.logon.auth.mgrScope == 2) // 사업장
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Office = '%s'", str.Mid(0, GetCodeSize(str)));
		strQuery += strFilter;
	}
	else if(m_cbDetail.GetCurSel() == 2) // 부서
	{

		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" b.C_Post = '%s'", str.Mid(0, GetCodeSize(str)));
		strQuery += strFilter;
	}
	else if(m_cbDetail.GetCurSel() == 3) // 출입그룹
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		m_cbCode.GetWindowText(str);
		strFilter.Format(" a.C_AccessGroup = '%s'", str.Mid(0, 4));
		strQuery += strFilter;
	}

	if( m_IsAllType == FALSE )
	{
		BYTE byData[2];
		USER_PROPERTY up;		
		memset(&byData, 0x00, sizeof(byData));
		memset(&up, 0x00, sizeof(USER_PROPERTY));
		
		
		up.finger = m_IsFp;
		up.fpcard = m_IsFpCard;
		up.password = m_IsPw;
		up.card = m_IsCard;
		up.operation = m_andor;		
		
		memcpy(&byData[0], &up, sizeof(USER_PROPERTY));		
		
		long nAuthValue;
		nAuthValue = byData[0];
		
		if(strQuery == "")	strQuery += " where";
		else strQuery += " and";
		strFilter.Format(" (a.L_AuthValue = %d or a.L_AuthValue = %d or a.L_AuthValue = %d or a.L_AuthValue = %d)", nAuthValue, nAuthValue + 128, nAuthValue + 64, nAuthValue + 128 + 64);	//관리자정보 혹은 지문의 1:N을 조합에 넣음.
		strQuery += strFilter;
	}
}


HBRUSH CDataQueryDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CDataQueryDlg::InitializeCbDetail(void)
{
	UpdateData(TRUE);

	m_cbDetail.ResetContent();

	switch(m_cbTarget.GetCurSel())
	{
		case 0: // 사용자
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_BRANCH));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));
		
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_AUTHORITY));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_CODE_TA));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_CODE_MEAL));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL));
			break;
		case 1: // 방문자
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_VISIT_BRANCH));
			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_VISIT_DEPARTMENT));

			m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
			break;
	}

	m_cbDetail.SetCurSel(0);
	UpdateData(FALSE);
}

void CDataQueryDlg::InitializeCbCode()
{
	GetDlgItem(IDC_CB_CODE)->EnableWindow(TRUE);

	CString strBranch, strDepartment;
	if(sc.logon.auth.mgrScope == 2) // 전체
	{
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장
	{
		strBranch.Format("where C_Code = '%s'", sc.logon.cOffice);
	}
	else // 부서
	{
		strDepartment.Format("where C_Code = '%s'", sc.logon.cPost);
	}

	switch(m_cbDetail.GetCurSel())
	{
		case 0: // Search All
			m_cbCode.ResetContent();
			m_cbCode.EnableWindow(FALSE);
			break;
		case 1:
			GetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), theApp.udb, "cOffice", strBranch);
			break;
		case 2:
			GetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), theApp.udb, "cPost", strDepartment);
			break;
		case 3:
			SetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), sc.listAccess);
			break;
		case 4:
			GetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), theApp.udb, "cAuthority");
			break;
		case 5:
			GetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), theApp.udb, "tWorkType");
			break;
		case 6:
			GetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), theApp.udb, "tMealType");
			break;
		case 7:
			GetCodeNameToCombo(GetDlgItem(IDC_CB_CODE), theApp.udb, "tMoney");
			break;
	}

	m_cbCode.SetCurSel(0);
}

void CDataQueryDlg::OnBtFilesave() 
{
	// TODO: Add your control notification handler code here
	if(m_lcList.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}

	UpdateData(FALSE);
	
	CString strFilePath;
	//CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	//CString sFilter = "Text Files (*.xls) |*.xls||";
	CString sFilter = "Text Files (*.csv) |*.csv||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	//sName.Format("%04d%02d%02d.xls", time.GetYear(), time.GetMonth(), time.GetDay());
	sName.Format("%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());
	
	//CFileDialog dlgOpen(FALSE, "xls", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );
	CFileDialog dlgOpen(FALSE, "csv", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );
	
	if(dlgOpen.DoModal() == IDOK)
	{
		//CSpreadSheet Sheet(strFilePath, szSheetName[m_cbType.GetCurSel()], false);
		//Sheet.DeleteSheet(szSheetName[m_cbType.GetCurSel()]);
		strFilePath = dlgOpen.GetPathName();
		DeleteFile(strFilePath);		
		//PrintExcelFile(strFilePath);
		PrintCSVFile(strFilePath);

		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
	}	
}


void CDataQueryDlg::PrintExcelFile(CString strFilePath)
{
	if(m_lcList.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}

	HWND hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	
	UpdateData(TRUE);
	
	CSpreadSheet Sheet(strFilePath, g_szSheetName[m_cbTarget.GetCurSel()]);
	
	Sheet.BeginTransaction();
	Sheet.AddHeaders(m_strColArray);
	
	int nCount = m_lcList.GetItemCount();
	char szTemp[255]={0,};
	
	CStringArray tmpArray;
	for(int i = 0; i < nCount; i ++)
	{
		if(m_lcList.GetCheck(i))
		{			
			for(int j = 0; j < m_strColArray.GetSize(); j ++)
			{
				m_lcList.GetItemText(i, j+1, szTemp, sizeof(szTemp));
				tmpArray.Add(szTemp);
			}
			Sheet.AddRow(tmpArray);
			tmpArray.RemoveAll();
		}
	}
	
	Sheet.Commit();
	
	if(hWait) ::EndDialog(hWait, TRUE);
}

void CDataQueryDlg::PrintCSVFile(CString strFilePath)
{
	if(m_lcList.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}

	HWND hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	
	UpdateData(TRUE);
	HANDLE hFile = NULL;
	hFile = CreateFile(strFilePath, GENERIC_READ | GENERIC_WRITE, 0, (LPSECURITY_ATTRIBUTES) NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, (HANDLE) NULL);
	if(hFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM, 0, GetLastError(), 0, (char *)&ptr, 1024, NULL);
		AfxMessageBox(ptr);
		LocalFree(ptr);
		return;
	}
	
	int nCount = m_lcList.GetItemCount();

	char szTemp[SIZE_FACE *2]; // 최대량 얼굴정보 인코딩 사이즈에 맞춤
	
	CString str;
	DWORD	dwActBytes;
	for(int i = 0; i < nCount; i ++)
	{
		if(m_lcList.GetCheck(i))
		{		
			str = "";
			for(int j = 0; j < m_strColArray.GetSize(); j ++)
			{
				m_lcList.GetItemText(i, j+1, szTemp, sizeof(szTemp));
				str += szTemp;
				
				if(j < m_strColArray.GetSize()-1) str += ",";
			}
			str += "\r\n";
			WriteFile(hFile, str.GetBuffer(0), str.GetLength(), &dwActBytes, NULL);
		}
	}
	CloseHandle(hFile);
	
	if(hWait) ::EndDialog(hWait, TRUE);
}

void CDataQueryDlg::OnBtClose() 
{
	// TODO: Add your control notification handler code here
	if(bThreadRun)
		return ;
	EndDialog(0);
}

void CDataQueryDlg::OnBtSend() 
{
	// TODO: Add your control notification handler code here
	if(m_lcList.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CSyncTerminalDlg dlg;
	dlg.m_pListView = &m_lcList;
	dlg.m_SendType = CMD_SEND_USER3;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();	
}

void CDataQueryDlg::OnBtDelete() 
{
	// TODO: Add your control notification handler code here
	if(m_lcList.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}

	CString str;
	if(m_cbTarget.GetCurSel() == 0)
		str.Format("[Selected User: %d] %s", m_lcList.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_USER));
	else
		str.Format("[Selected Visitor: %d] %s", m_lcList.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_VISITOR));
	if(AfxMessageBox(str, MB_OKCANCEL) == IDCANCEL) return;
	
	bool bResult = true;
	int nItem = 0;
   
	while((nItem = m_lcList.GetNextCheckedItem(nItem)) >= 0)
	{
		d_id = atol(m_lcList.GetItemText(nItem, TNU_USERID));

		if(m_cbTarget.GetCurSel() == 0)
		{
			if(DBDeleteEmploye(d_id)) // DB에서 사용자 삭제
			{
				if(((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->DeleteViewItemWithID(d_id)) // User View에서 사용자 삭제
				{
					m_lcList.DeleteItem(nItem); 
				}
				else
				{
					bResult = false;
					break;
				}
			}
		}
		else
		{
			if(DBDeleteVisitor(d_id)) // DB에서 사용자 삭제
			{
				if(((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->DeleteViewItemWithID(d_id)) // User View에서 사용자 삭제
				{
					m_lcList.DeleteItem(nItem); 
				}
				else
				{
					bResult = false;
					break;
				}
			}
		}
	}

   if(bResult) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));

  return;	
}

//BYTE ExtraData[EXTRA_DATASIZE];
//BYTE FaceData[EXTRA_DATASIZE*2];

void CDataQueryDlg::OnBtExportToUSB() 
{
	// TODO: Add your control notification handler code here
	if(m_lcList.GetNextCheckedItem(0) == -1){AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}

	CExportUserToUSBDlg dlg;
	dlg.m_pList = &m_lcList;
	dlg.DoModal();

	/*
	int nCount = m_lcList.GetItemCount();
	unsigned short ExtraLen = 0;
	USB_USER_INFO usbUserInfo; memset(&usbUserInfo, 0 ,sizeof(usb_user_info));
	
	for(int i = 0; i < nCount; i ++)
	{
		if(m_lcList.GetCheck(i))
		{
			int UserID = atoi(m_lcList.GetItemText(i, TNU_USERID));	
			
			memset(&usbUserInfo, 0 ,sizeof(usb_user_info));
			ExtraLen += MakeUserInfo(UserID, m_TerminalID, &usbUserInfo.pkUserInfo);
			
			memset(ExtraData, 0, sizeof(ExtraData));
			ExtraLen += MakeUserData(UserID, &usbUserInfo.pkUserInfo, ExtraData);
			
#ifdef _AC7000_MULTI
			// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
			memset(FaceData, 0, sizeof(FaceData));
			int faceLen  = MakeFaceData(UserID, &usbUserInfo.pkUserInfo, FaceData);
#endif
			
			USB_FILE_HEADER fh; memset(&fh, 0, sizeof(USB_FILE_HEADER));
			fh.Format = 0x01;
			fh.Encryption = 1;
			fh.RecordNum = 0; // 나중에 계산
			fh.UserInfoSize = sizeof(USB_USER_INFO);
			fh.TotalSize = 0; // 나중에 계산
			
			
			
		}
	}
	*/
}

void CDataQueryDlg::ControlEnable(BOOL bEnable)
{
	GetDlgItem(IDC_BT_DELETE)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_FILESAVE)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_EXPORT_TOUSB)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_CLOSE)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_PRINT)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_PAPER)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_RESET_COLUMN)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_SEND)->EnableWindow(bEnable);
	GetDlgItem(IDC_BT_SEARCH)->EnableWindow(bEnable);	
}

void CDataQueryDlg::UserLoadData()
{
	// TODO: Add your control notification handler code here
	// 임시데이타 생성
//	UpdateData(TRUE);
	
	// 기본 정보 DB에서 모조리 읽어서 올리자(지문, 사진은 AceAccess에서 별도처리)
	if(sc.logon.auth.outEmploye == 0) return; // 출력 권한자만 볼수있음

	
	CString strQuery;
	//CString	strScope;
	strQuery.Format("where a.L_Type = %d and a.L_ID = b.L_UID", m_cbTarget.GetCurSel());
	
	if(sc.logon.auth.mgrScope == 2) // 전체
	{
		strQuery.Format("where a.L_Type = %d and a.L_ID = b.L_UID", m_cbTarget.GetCurSel());
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장
	{
		strQuery.Format("where a.L_Type = %d and a.L_ID = b.L_UID and b.C_Office = '%s'", USER_EMPLOYE, sc.logon.cOffice);
	}
	else // 부서
	{
		strQuery.Format("where a.L_Type = %d and a.L_ID = b.L_UID and b.C_Post = '%s'", USER_EMPLOYE, sc.logon.cPost);
	}
	
	if(m_hWait)		return;	

	ControlEnable(FALSE);

	//m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	
	m_lcList.DeleteAllItems();
	
	switch(m_cbTarget.GetCurSel())
	{
	case 0: // User
		MakeSearchCondition_User(strQuery);
		break;
	case 1: // 방문객
		MakeSearchCondition_Visitor(strQuery);
		break;
	case 2:
		break;
	case 3:
		break;
	case 4:
		break;
	}
	strQuery += " order by a.L_ID";
	
	bool bResult = true;
	
	char	d_authPwd[SIZE_PASSWORD+1]; long l_authPwd;
	//char	d_logonPwd[SIZE_REMOTEPWD+1]; long l_logonPwd;
	char	d_logonPwd[64+1]; long l_logonPwd;
	CString	str;
	
	
	BYTE retVal;
	if(m_cbTarget.GetCurSel() == 0)
	{
		retVal = theApp.udb.dbFetchRead("tUser a, tEmploye b", 17, strQuery,
			"a.L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
			"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
			"a.C_Password", COL_VCHAR, d_authPwd, sizeof d_authPwd, &l_authPwd,
			"a.C_RemotePW", COL_VCHAR, d_logonPwd, sizeof d_logonPwd, &l_logonPwd,
			"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof d_authvalue, &l_authvalue,
			"a.L_FaceIdentify", COL_LONG, &d_faceidentify, sizeof d_faceidentify, &l_faceidentify,
			"a.L_Identify", COL_LONG, &d_identify, sizeof d_identify, &l_identify,
			"a.C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
			"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
			"b.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
			"b.C_Staff", COL_VCHAR, d_staff, sizeof d_staff, &l_staff,
			"b.C_Authority", COL_CHAR, d_authority, sizeof d_authority, &l_authority,
			"b.C_Work", COL_CHAR, d_work, sizeof d_work, &l_work,
			"b.C_Meal", COL_CHAR, d_meal, sizeof d_meal, &l_meal,
			"b.C_Money", COL_CHAR, d_money, sizeof d_money, &l_money,
			"a.L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof d_exceptpassback, &l_exceptpassback);
	}
	else
	{
		retVal = theApp.udb.dbFetchRead("tUser a, tVisitor b", 14, strQuery,
			"a.L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
			"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
			"a.C_Password", COL_VCHAR, d_authPwd, sizeof d_authPwd, &l_authPwd,
			"a.C_RemotePW", COL_VCHAR, d_logonPwd, sizeof d_logonPwd, &l_logonPwd,
			"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof d_authvalue, &l_authvalue,
			"a.L_Identify", COL_LONG, &d_identify, sizeof d_identify, &l_identify,
			"a.C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
			"b.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
			"b.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
			"b.C_Target", COL_VCHAR, d_target, sizeof d_target, &l_target,
			"b.C_Goal", COL_VCHAR, d_goal, sizeof d_goal, &l_goal,
			"b.C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
			"b.C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info);
	}
	int nItem = 0;
	while(retVal == RSP_OK)
	{
		d_authvalue = 0;
		d_faceidentify = 0;

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(sc.encryptedUserinfo)
			{
				CString strTemp;
				strTemp.Format("%s",d_logonPwd);
				DecrytoString(d_logonPwd, strTemp);
			}
			
			if(m_cbTarget.GetCurSel() == 0)
			{
				m_lcList.InsertItem(nItem, "");
				m_lcList.SetItemText(nItem, TNU_USERID, Val2Str(d_id, sc.uidCipher));
				m_lcList.SetItemText(nItem, TNU_NAME, d_name);
				m_lcList.SetItemText(nItem, TNU_UNIQUEID, d_unique);
				m_lcList.SetItemText(nItem, TNU_BRANCH, GetCodeNameString(sc.listOffice, d_office));
				m_lcList.SetItemText(nItem, TNU_DEPARTMENT, GetCodeNameString(sc.listPost, d_post));
				m_lcList.SetItemText(nItem, TNU_TITLE, GetCodeNameString(sc.listStaff, d_staff));
				m_lcList.SetItemText(nItem, TNU_AUTHORITY, GetCodeNameString(sc.listAuthority, d_authority));
				m_lcList.SetItemText(nItem, TNU_ACCESSGROUP, GetCodeNameString(sc.listAccess, d_access));
				m_lcList.SetItemText(nItem, TNU_CODE_TA, GetCodeNameString(sc.listWork, d_work));
				m_lcList.SetItemText(nItem, TNU_CODE_MEAL, GetCodeNameString(sc.listMeal, d_meal));
				m_lcList.SetItemText(nItem, TNU_CODE_PAYROLL, GetCodeNameString(sc.listMoney, d_money));
				m_lcList.SetItemText(nItem, TNU_AUTH_TYPE, GetAuthTypeFromAuthValue(d_authvalue));
				if(sc.authdata)
				{
					if(d_identify == 0) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1);
					else str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0);
					m_lcList.SetItemText(nItem, TNU_IDENTIFY, str);
					m_lcList.SetItemText(nItem, TNU_AUTH_PWD, d_authPwd);
					m_lcList.SetItemText(nItem, TNU_LOGON_PWD, d_logonPwd);

					if(d_faceidentify == 0) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE6);
					else str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5);
					m_lcList.SetItemText(nItem, TNU_FACE_IDENTIFY, str);

				}
				if(d_exceptpassback == 0)
					m_lcList.SetItemText(nItem, TNU_EXCEPTPASSBACK, "N");
				else
					m_lcList.SetItemText(nItem, TNU_EXCEPTPASSBACK, "Y");
			}
			else
			{
				m_lcList.InsertItem(nItem, "");
				m_lcList.SetItemText(nItem, TNV_USERID, Val2Str(d_id, sc.uidCipher));
				m_lcList.SetItemText(nItem, TNV_NAME, d_name);
				m_lcList.SetItemText(nItem, TNV_SOCIALID, d_unique);
				m_lcList.SetItemText(nItem, TNV_ACCESSGROUP, GetCodeNameString(sc.listAccess, d_access));
				m_lcList.SetItemText(nItem, TNV_VISITOR_COMPANY, d_company);
				m_lcList.SetItemText(nItem, TNV_VISITOR_INFO, d_info);
				m_lcList.SetItemText(nItem, TNV_VISIT_BRANCH, GetCodeNameString(sc.listOffice, d_office));
				m_lcList.SetItemText(nItem, TNV_VISIT_DEPARTMENT, GetCodeNameString(sc.listPost, d_post));
				m_lcList.SetItemText(nItem, TNV_VISIT_PERSON, d_target);
				m_lcList.SetItemText(nItem, TNV_VISIT_PURPOSE, d_goal);
				m_lcList.SetItemText(nItem, TNV_AUTH_TYPE, GetAuthTypeFromAuthValue(d_authvalue));
				if(sc.authdata)
				{
					if(d_identify == 0) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1);
					else str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0);
					m_lcList.SetItemText(nItem, TNV_IDENTIFY, str);
					m_lcList.SetItemText(nItem, TNV_AUTH_PWD, d_authPwd);
					m_lcList.SetItemText(nItem, TNV_LOGON_PWD, d_logonPwd);
				}
			}
			nItem ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tUser,tEmploye] Fail to get Employe List.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	// List Sort ==> order by로 처리 kks
	//	m_lcList.SortTextItems(1, TRUE);
	
	if(sc.authdata) // 인증매체 삽입
	{
		long idxID, idxCard, idxFP;

		long idxFace, idxFaceIdentify;

		if(m_cbTarget.GetCurSel() == 0)
		{
			idxID = TNU_USERID;
			idxCard = TNU_AUTH_CARD;
			idxFP = TNU_AUTH_FPDATA;

			idxFaceIdentify = TNU_FACE_IDENTIFY;
			idxFace = TNU_AUTH_FACE;

		}
		else
		{
			idxID = TNV_USERID;
			idxCard = TNV_AUTH_CARD;
			idxFP = TNV_AUTH_FPDATA;
		}
		
		CString strCard;
		char d_card[SIZE_CARDNUM + 1];		long l_card;
		char d_textfir[SIZE_FINGER + 1];	long l_textfir;
		
		int nCount = m_lcList.GetItemCount();
		for(nItem=0; nItem < nCount; nItem++)
		{
			// 카드(구분은 ':')
			strCard = "";
			strQuery.Format("where L_UID = %d", atol(m_lcList.GetItemText(nItem, idxID)));
			retVal = theApp.udb.dbFetchRead("iUserCard", 1, strQuery,
				"C_CardNum", COL_VCHAR, d_card, sizeof d_card, &l_card);
			while(retVal == RSP_OK)
			{
				memset(d_card, 0x00, sizeof(d_card)); l_card = 0;
				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					strCard += d_card;
					strCard += ":";
				}
			}
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[FR:iUserCard] Fail to get Card Data.!!!");
				bResult = false;
			}
			theApp.udb.dbFetchEnd();
			m_lcList.SetItemText(nItem, idxCard, strCard);
			
			// 지문(Text 저장)
			memset(d_textfir, 0x00, sizeof(d_textfir)); l_textfir = 0;
			strQuery.Format("where L_UID = %d", atol(m_lcList.GetItemText(nItem, idxID)));
			retVal = theApp.udb.dbRecordRead("iUserFinger", 1, strQuery,
				"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
			if(retVal == RSP_OK)
			{
				m_lcList.SetItemText(nItem, idxFP, d_textfir);
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserFinger] Fail to get FP Data.!!!");
				bResult = false;
			}

			//얼굴(Base64 인코딩)
			unsigned long retLen;
			unsigned char *pFaceData = NULL;
			BYTE d_Face[SIZE_FACE];			long l_Face;
			char d_textFace[SIZE_FACE];

			memset(&d_textFace, 0, sizeof(d_textFace));
			memset(&d_Face, 0x00, sizeof(d_Face));
			strQuery.Format("where L_UID = %d", atol(m_lcList.GetItemText(nItem, idxID)));
			retVal = theApp.udb.dbRecordRead("iUserFace", 1, strQuery,
				"B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &l_Face);
			if(retVal == RSP_OK)
			{
				pFaceData = __base64_encode(d_Face, l_Face, &retLen);
				if(pFaceData != NULL)
				{
					char *pData = new char[retLen + 1];
					memset(pData, 0, retLen + 1);
					memcpy(pData, pFaceData, retLen);
					m_lcList.SetItemText(nItem, idxFace, pData);
					int nSize = strlen(pData);
					delete [] pData;
				}
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserFace] Fail to get FAce Data.!!!");
				bResult = false;
			}
		}
	}
	
	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;
	
	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lcList.GetItemCount());
	m_ctrlStatus.SetWindowText(m_status);

	ControlEnable(TRUE);
}

void CDataQueryDlg::OnChAlltype() 
{
	// TODO: Add your control notification handler code here
	
	if( ((CButton *)GetDlgItem(IDC_CH_ALLTYPE))->GetCheck() )
	{
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_FPCARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);

		m_IsAllType = TRUE;
	}
	else
	{
		GetDlgItem(IDC_CH_FP)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_FPCARD)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_PW)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(TRUE);

		m_IsAllType = FALSE;
	}
}


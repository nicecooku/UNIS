// RegAuthorityDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "RegAuthorityDlg.h"
#include "MainFrm.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegAuthorityDlg dialog
void CRegAuthorityDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHORITY_INFO));

	// Text 변경
	GetDlgItem(IDC_FR_MGRSCOPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_SCOPE));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));	
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));	

	GetDlgItem(IDC_RB_MGRSCOPE0)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));
	GetDlgItem(IDC_RB_MGRSCOPE1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_RB_MGRSCOPE2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALL));	
	
	GetDlgItem(IDC_SET_LOCAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_LOCAL));
	GetDlgItem(IDC_REG_INFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INFO_MANAGEMENT));
	GetDlgItem(IDC_DATA_BACKUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DATA_BACKUP));

	GetDlgItem(IDC_DEL_RESULT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEL_ACCESSLOG));
	GetDlgItem(IDC_DEL_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEL_TA_DATA));
	GetDlgItem(IDC_DEL_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEL_MEAL_DATA));

	GetDlgItem(IDC_MGR_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_TERMINAL));
	GetDlgItem(IDC_REG_CONTROL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTING_AREA_TIME));
	GetDlgItem(IDC_SET_CONTROL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTING_AC_AREA));
	GetDlgItem(IDC_SET_SHUTDOWN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_TERMINAL_SHUTDOWN));

	GetDlgItem(IDC_REG_ADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_ADMIN));
	GetDlgItem(IDC_MOD_ADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODIFY_ADMIN));
	
	GetDlgItem(IDC_MOD_EMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODIFY_USER));
	GetDlgItem(IDC_REG_EMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_USER));
	GetDlgItem(IDC_OUT_EMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRINT_USER));
	
	GetDlgItem(IDC_REG_VISITOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_VISITOR));
	GetDlgItem(IDC_OUT_VISITOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRINT_VISITOR));
	
	GetDlgItem(IDC_REG_MONEY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_PAYROLL));
	GetDlgItem(IDC_REG_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_TA));
	GetDlgItem(IDC_SET_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTING_TA));
	GetDlgItem(IDC_MOD_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODIDFY_TA));

	GetDlgItem(IDC_REG_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_MEAL));
	GetDlgItem(IDC_SET_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTING_MEAL));
	GetDlgItem(IDC_MOD_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODIFY_MEAL));

	GetDlgItem(IDC_HEAD_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DATA_DELETE));
	GetDlgItem(IDC_HEAD_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENVIRONMENT_SETTINGS));
	GetDlgItem(IDC_HEAD_USER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_USER));
	GetDlgItem(IDC_HEAD_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESS_CONTROL));
	GetDlgItem(IDC_HEAD_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE));
	GetDlgItem(IDC_HEAD_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL));	
	
	GetDlgItem(IDC_HEAD_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_BLACKLIST));
	GetDlgItem(IDC_CHG_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHANGE_BLACKLIST));
	GetDlgItem(IDC_REL_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLACKLIST_RELEASE));
	GetDlgItem(IDC_DEL_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLACKLIST_DELETE));
	GetDlgItem(IDC_MOD_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLACKLIST_MODIFY));

	
	GetDlgItem(IDC_CUSTOMIZED)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CUSTOMIZED));	
	// 버턴 변경
	m_btnRegist.Attach(IDC_BT_REGIST, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnModify.Attach(IDC_BT_MODIFY, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.Attach(IDC_BT_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY);
	
	// Frame 변경
	/*
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frMgrScope.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frDelete.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frConfig.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frUser.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frAccess.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frWork.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frMeal.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);	
	*/
}

CRegAuthorityDlg::CRegAuthorityDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegAuthorityDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegAuthorityDlg)
	m_name = _T("");
	m_code = _T("");
	m_dataBackup = FALSE;
	m_delMeal = FALSE;
	m_delWork = FALSE;
	m_headUser = FALSE;
	m_headConfig = FALSE;
	m_headDelete = FALSE;
	m_headMeal = FALSE;
	m_headWork = FALSE;
	m_mgrTerminal = FALSE;
	m_modMeal = FALSE;
	m_modWork = FALSE;
	m_regMeal = FALSE;
	m_regMoney = FALSE;
	m_regWork = FALSE;
	m_setMeal = FALSE;
	m_setWork = FALSE;
	m_delResult = FALSE;
	m_modEmploye = FALSE;
	m_outEmploye = FALSE;
	m_outVisitor = FALSE;
	m_regEmploye = FALSE;
	m_regInfo = FALSE;
	m_regVisitor = FALSE;
	m_headAccess = FALSE;
	m_regControl = FALSE;
	m_setControl = FALSE;
	m_setLocal = FALSE;
	m_mgrScope = -1;
	m_regAdmin = FALSE;
	m_modAdmin = FALSE;
	m_customized = FALSE;
	m_delBlacklist = FALSE;
	m_chgBlacklist = FALSE;
	m_headBlacklist = FALSE;
	m_modBlacklist = FALSE;
	m_relBlacklist = FALSE;
	m_setShutdown = FALSE;
	//}}AFX_DATA_INIT
}


void CRegAuthorityDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegAuthorityDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	DDX_Check(pDX, IDC_DATA_BACKUP, m_dataBackup);
	DDX_Check(pDX, IDC_DEL_MEAL, m_delMeal);
	DDX_Check(pDX, IDC_DEL_WORK, m_delWork);
	DDX_Check(pDX, IDC_HEAD_USER, m_headUser);
	DDX_Check(pDX, IDC_HEAD_CONFIG, m_headConfig);
	DDX_Check(pDX, IDC_HEAD_DELETE, m_headDelete);
	DDX_Check(pDX, IDC_HEAD_MEAL, m_headMeal);
	DDX_Check(pDX, IDC_HEAD_WORK, m_headWork);
	DDX_Check(pDX, IDC_MGR_TERMINAL, m_mgrTerminal);
	DDX_Check(pDX, IDC_MOD_MEAL, m_modMeal);
	DDX_Check(pDX, IDC_MOD_WORK, m_modWork);
	DDX_Check(pDX, IDC_REG_MEAL, m_regMeal);
	DDX_Check(pDX, IDC_REG_MONEY, m_regMoney);
	DDX_Check(pDX, IDC_REG_WORK, m_regWork);
	DDX_Check(pDX, IDC_SET_MEAL, m_setMeal);
	DDX_Check(pDX, IDC_SET_WORK, m_setWork);
	DDX_Check(pDX, IDC_DEL_RESULT, m_delResult);
	DDX_Check(pDX, IDC_MOD_EMPLOYE, m_modEmploye);
	DDX_Check(pDX, IDC_OUT_EMPLOYE, m_outEmploye);
	DDX_Check(pDX, IDC_OUT_VISITOR, m_outVisitor);
	DDX_Check(pDX, IDC_REG_EMPLOYE, m_regEmploye);
	DDX_Check(pDX, IDC_REG_INFO, m_regInfo);
	DDX_Check(pDX, IDC_REG_VISITOR, m_regVisitor);
	DDX_Check(pDX, IDC_HEAD_ACCESS, m_headAccess);
	DDX_Check(pDX, IDC_REG_CONTROL, m_regControl);
	DDX_Check(pDX, IDC_SET_CONTROL, m_setControl);
	DDX_Check(pDX, IDC_SET_LOCAL, m_setLocal);
	DDX_Radio(pDX, IDC_RB_MGRSCOPE0, m_mgrScope);
	DDX_Check(pDX, IDC_REG_ADMIN, m_regAdmin);
	DDX_Check(pDX, IDC_MOD_ADMIN, m_modAdmin);
	DDX_Check(pDX, IDC_CUSTOMIZED, m_customized);
	DDX_Check(pDX, IDC_DEL_BLACKLIST, m_delBlacklist);
	DDX_Check(pDX, IDC_CHG_BLACKLIST, m_chgBlacklist);
	DDX_Check(pDX, IDC_HEAD_BLACKLIST, m_headBlacklist);
	DDX_Check(pDX, IDC_MOD_BLACKLIST, m_modBlacklist);
	DDX_Check(pDX, IDC_REL_BLACKLIST, m_relBlacklist);
	DDX_Check(pDX, IDC_SET_SHUTDOWN, m_setShutdown);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegAuthorityDlg, CDialog)
	//{{AFX_MSG_MAP(CRegAuthorityDlg)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_BN_CLICKED(IDC_HEAD_USER, OnHeadUser)
	ON_BN_CLICKED(IDC_HEAD_CONFIG, OnHeadConfig)
	ON_BN_CLICKED(IDC_HEAD_DELETE, OnHeadDelete)
	ON_BN_CLICKED(IDC_HEAD_MEAL, OnHeadMeal)
	ON_BN_CLICKED(IDC_HEAD_WORK, OnHeadWork)
	ON_BN_CLICKED(IDC_HEAD_ACCESS, OnHeadAccess)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_RB_MGRSCOPE0, OnRbMgrScope)
	ON_BN_CLICKED(IDC_RB_MGRSCOPE1, OnRbMgrScope)
	ON_BN_CLICKED(IDC_RB_MGRSCOPE2, OnRbMgrScope)
	ON_BN_CLICKED(IDC_HEAD_BLACKLIST, OnHeadBlacklist)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegAuthorityDlg message handlers
BOOL CRegAuthorityDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	((CEdit*)GetDlgItem(IDC_ED_CODE))->SetLimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);

	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);

	CFont* pDlgFont = GetFont();
	LOGFONT Dlglf;
	pDlgFont->GetLogFont(&Dlglf);

	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 50);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 125);

	RefreshData();
	UpdateData(FALSE);
	OnRbMgrScope();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegAuthorityDlg::RefreshData()
{
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listAuthority);
	m_mgrScope = 0;
}

BOOL CRegAuthorityDlg::DestroyWindow() 
{
	return CDialog::DestroyWindow();
}

void CRegAuthorityDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

void CRegAuthorityDlg::GetAuthorityInfo()
{
	UpdateData(TRUE);

	// Head Config
	auth.setLocal = m_setLocal;
	auth.regInfo = m_regInfo;
	// Head Control
	auth.mgrTerminal =	m_mgrTerminal;
	auth.regControl = m_regControl;
	auth.delControl = m_setControl;
	auth.setShutdown = m_setShutdown;
	// Head User
	auth.regAdmin =	m_regAdmin;
	auth.modAdmin =	m_modAdmin;
	auth.regEmploye =	m_regEmploye;
	auth.modEmploye =	m_modEmploye;
	auth.outEmploye =	m_outEmploye;
	auth.regVisitor =	m_regVisitor;
	auth.outVisitor =	m_outVisitor;
	// Head Blacklist
	auth.chgBlacklist = m_chgBlacklist;
	auth.relBlacklist = m_relBlacklist;
	auth.modBlacklist = m_modBlacklist;
	auth.delBlacklist = m_delBlacklist;
	// Head Work
	auth.regMoney = m_regMoney;
	auth.regWork = m_regWork;
	auth.setWork = m_setWork;
	auth.modWork = m_modWork;
	// Head Meal
	auth.regMeal = m_regMeal;
	auth.setMeal = m_setMeal;
	auth.modMeal = m_modMeal;
	// Head Data
	auth.delResult = m_delResult;
	auth.delWork = m_delWork;
	auth.delMeal = m_delMeal;
	auth.dataBackup = m_dataBackup;
	// Scope
	auth.mgrScope = m_mgrScope;
	// Customized Feature
	auth.customized = m_customized;
}

void CRegAuthorityDlg::SetAuthorityInfo()
{
	// Head Config
	m_setLocal = auth.setLocal;
	m_regInfo = auth.regInfo;
	// Head Control
	m_mgrTerminal = auth.mgrTerminal;
	m_regControl = auth.regControl;
	m_setControl = auth.delControl;
	m_setShutdown = auth.setShutdown;
	// Head User
	m_regAdmin = auth.regAdmin;
	m_modAdmin = auth.modAdmin;
	m_regEmploye = auth.regEmploye;
	m_modEmploye = auth.modEmploye;
	m_outEmploye = auth.outEmploye;
	m_regVisitor = auth.regVisitor;
	m_outVisitor = auth.outVisitor;
	// Head Blacklist
	m_chgBlacklist = auth.chgBlacklist;
	m_relBlacklist = auth.relBlacklist;
	m_modBlacklist = auth.modBlacklist;
	m_delBlacklist = auth.delBlacklist;
	// Head Work
	m_regMoney = auth.regMoney;
	m_regWork = auth.regWork;
	m_setWork = auth.setWork;
	m_modWork = auth.modWork;
	// Head Meal
	m_regMeal = auth.regMeal;
	m_setMeal = auth.setMeal;
	m_modMeal = auth.modMeal;
	// Head Data
	m_delResult = auth.delResult;
	m_delWork = auth.delWork;
	m_delMeal = auth.delMeal;
	m_dataBackup = auth.dataBackup;
	// Scope
	m_mgrScope = auth.mgrScope;
	// Customized Feature
	m_customized = auth.customized;

	UpdateData(FALSE);
}

void CRegAuthorityDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}

	// 권한 정보
	GetAuthorityInfo();
	
	// 권한 정보 저장
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	bool bResult = true;
	BYTE retVal;
	long	longLen = 4;
	retVal = theApp.udb.dbRecordWrite("cAuthority", 32,
			"c_code", COL_VCHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength(),
			"L_SetLocal", COL_LONG, &auth.setLocal, longLen,
			"L_RegInfo", COL_LONG, &auth.regInfo, longLen,
			"L_DataBackup", COL_LONG, &auth.dataBackup, longLen,
			"L_MgrTerminal", COL_LONG, &auth.mgrTerminal, longLen,
			"L_RegControl", COL_LONG, &auth.regControl, longLen,
			"L_SetControl", COL_LONG, &auth.delControl, longLen,
			"L_SetShutdown", COL_LONG, &auth.setShutdown, longLen,
			"L_RegAdmin", COL_LONG, &auth.regAdmin, longLen,
			"L_ModAdmin", COL_LONG, &auth.modAdmin, longLen,
			"L_RegEmploye", COL_LONG, &auth.regEmploye, longLen,
			"L_ModEmploye", COL_LONG, &auth.modEmploye, longLen,
			"L_OutEmploye", COL_LONG, &auth.outEmploye, longLen,
			"L_RegVisitor", COL_LONG, &auth.regVisitor, longLen,
			"L_OutVisitor", COL_LONG, &auth.outVisitor, longLen,
			"L_ChgBlacklist", COL_LONG, &auth.chgBlacklist, longLen,
			"L_RelBlacklist", COL_LONG, &auth.relBlacklist, longLen,
			"L_ModBlacklist", COL_LONG, &auth.modBlacklist, longLen,
			"L_DelBlacklist", COL_LONG, &auth.delBlacklist, longLen,
			"L_RegMoney", COL_LONG, &auth.regMoney, longLen,
			"L_RegWork", COL_LONG, &auth.regWork, longLen,
			"L_SetWork", COL_LONG, &auth.setWork, longLen,
			"L_ModWork", COL_LONG, &auth.modWork, longLen,
			"L_RegMeal", COL_LONG, &auth.regMeal, longLen,
			"L_SetMeal", COL_LONG, &auth.setMeal, longLen,
			"L_ModMeal", COL_LONG, &auth.modMeal, longLen,
			"L_DelResult", COL_LONG, &auth.delResult, longLen,
			"L_DelWork", COL_LONG, &auth.delWork, longLen,
			"L_DelMeal", COL_LONG, &auth.delMeal, longLen,
			"L_MgrScope", COL_LONG, &auth.mgrScope, longLen,
			"L_Customized", COL_LONG, &auth.customized, longLen);

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:cAuthority] Fail to Regist Authority");
		bResult = false;
	}
	if(bResult)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
		else Sleep(100);

		m_lclist.InsertItem(0, m_code);
		m_lclist.SetItemText(0, 1, m_name);

		InsertCodeNameList(sc.listAuthority, m_code, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_AUTHORITY, JOB_PROC_INSERT, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_AUTHORITY, JOB_PROC_INSERT, m_code);
		BroadcastClientModify(JOB_CLASS_AUTHORITY, JOB_PROC_INSERT, m_code, 0, 0);
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
}

void CRegAuthorityDlg::OnBtModify() 
{
	UpdateData(TRUE);

	if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}

	if(m_name.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATENAME));
		return;
	}

	// 권한 정보
	GetAuthorityInfo();
	// 권한 정보 변경
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	bool	bResult = true;
	BYTE	retVal;
	long	longLen = 4;
	CString	str;
	str.Format("where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordUpdate("cAuthority", 31, str,
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength(),
			"L_SetLocal", COL_LONG, &auth.setLocal, longLen,
			"L_RegInfo", COL_LONG, &auth.regInfo, longLen,
			"L_DataBackup", COL_LONG, &auth.dataBackup, longLen,
			"L_MgrTerminal", COL_LONG, &auth.mgrTerminal, longLen,
			"L_RegControl", COL_LONG, &auth.regControl, longLen,
			"L_SetControl", COL_LONG, &auth.delControl, longLen,
			"L_SetShutdown", COL_LONG, &auth.setShutdown, longLen,
			"L_RegAdmin", COL_LONG, &auth.regAdmin, longLen,
			"L_ModAdmin", COL_LONG, &auth.modAdmin, longLen,
			"L_RegEmploye", COL_LONG, &auth.regEmploye, longLen,
			"L_ModEmploye", COL_LONG, &auth.modEmploye, longLen,
			"L_OutEmploye", COL_LONG, &auth.outEmploye, longLen,
			"L_RegVisitor", COL_LONG, &auth.regVisitor, longLen,
			"L_OutVisitor", COL_LONG, &auth.outVisitor, longLen,
			"L_ChgBlacklist", COL_LONG, &auth.chgBlacklist, longLen,
			"L_RelBlacklist", COL_LONG, &auth.relBlacklist, longLen,
			"L_ModBlacklist", COL_LONG, &auth.modBlacklist, longLen,
			"L_DelBlacklist", COL_LONG, &auth.delBlacklist, longLen,
			"L_RegMoney", COL_LONG, &auth.regMoney, longLen,
			"L_RegWork", COL_LONG, &auth.regWork, longLen,
			"L_SetWork", COL_LONG, &auth.setWork, longLen,
			"L_ModWork", COL_LONG, &auth.modWork, longLen,
			"L_RegMeal", COL_LONG, &auth.regMeal, longLen,
			"L_SetMeal", COL_LONG, &auth.setMeal, longLen,
			"L_ModMeal", COL_LONG, &auth.modMeal, longLen,
			"L_DelResult", COL_LONG, &auth.delResult, longLen,
			"L_DelWork", COL_LONG, &auth.delWork, longLen,
			"L_DelMeal", COL_LONG, &auth.delMeal, longLen,
			"L_MgrScope", COL_LONG, &auth.mgrScope, longLen,
			"L_Customized", COL_LONG, &auth.customized, longLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:cAuthority] Fail to Modify Authority");
		bResult = false;
	}

	if(bResult)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
		else Sleep(100);

		m_lclist.SetItemText(iItem, 1, m_name);
		stCodeName *pCN = FindCodeNameWithCode(sc.listAuthority, m_code);
		strcpy(pCN->name, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_AUTHORITY, JOB_PROC_MODIFY, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_AUTHORITY, JOB_PROC_MODIFY, m_code);
		BroadcastClientModify(JOB_CLASS_AUTHORITY, JOB_PROC_MODIFY, m_code, 0, 0);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
	
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
}

void CRegAuthorityDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(m_code == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		return;
	}

	if(!IsRightCode(m_code, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}
	
	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	bool bResult = true;
	// 연관된 모든 테이블의 권한 코드 초기화
	// tEmploye 테이블 권한 코드 초기화(**** : 일반 사용자로 변경)
	char	defcode[5];
	long	codeLen = sprintf(defcode, NONE_DEFINED);
	BYTE	retVal;
	CString str;
	str.Format("where C_Authority = '%s'", m_code);
	// 사원정보의 직위코드 미지정으로 변경
	retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, str,
					"C_Authority", COL_CHAR, defcode, codeLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tEmploye] Fail to Delete Authority");
		bResult = false;
	}

	// cAuthority 테이블 실제 코드 삭제
	str.Format("delete from cAuthority where c_code = '%s'", m_code);
	retVal = theApp.udb.dbExecuteQuery(str);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:cAuthority] Fail to Delete Authority");
		bResult = false;
	}

	if(bResult)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

		DeleteCodeNameWithCode(sc.listAuthority, m_code);
		m_lclist.DeleteItem(iItem);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_AUTHORITY, JOB_PROC_DELETE, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_AUTHORITY, JOB_PROC_DELETE, m_code);
		BroadcastClientModify(JOB_CLASS_AUTHORITY, JOB_PROC_DELETE, m_code, 0, 0);
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
}

void CRegAuthorityDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
		m_code = m_lclist.GetItemText(iItem, 0);
		m_name = m_lclist.GetItemText(iItem, 1);

		// 기존 그룹에 대한 선택표시 삭제
		m_headConfig = false;
		m_headUser = false;
		m_headAccess = false;
		m_headWork = false;
		m_headMeal = false;
		m_headDelete = false;

		memset(&auth, 0, sizeof AUTHORITYITEM); // 모든 권한 clear ==> by kks
		// 권한 상세 항목 읽어서 표시하자
		long	longSize = 4;
		long	len;
		CString	str;
		str.Format("where c_code = '%s'", m_code);
		BYTE retVal = theApp.udb.dbRecordRead("cAuthority", 30, str,
			"L_SetLocal", COL_LONG, &auth.setLocal, longSize, &len,
			"L_RegInfo", COL_LONG, &auth.regInfo, longSize, &len,
			"L_DataBackup", COL_LONG, &auth.dataBackup, longSize, &len,
			"L_MgrTerminal", COL_LONG, &auth.mgrTerminal, longSize, &len,
			"L_RegControl", COL_LONG, &auth.regControl, longSize, &len,
			"L_SetControl", COL_LONG, &auth.delControl, longSize, &len,
			"L_SetShutdown", COL_LONG, &auth.setShutdown, longSize, &len,
			"L_RegAdmin", COL_LONG, &auth.regAdmin, longSize, &len,
			"L_ModAdmin", COL_LONG, &auth.modAdmin, longSize, &len,
			"L_RegEmploye", COL_LONG, &auth.regEmploye, longSize, &len,
			"L_ModEmploye", COL_LONG, &auth.modEmploye, longSize, &len,
			"L_OutEmploye", COL_LONG, &auth.outEmploye, longSize, &len,
			"L_RegVisitor", COL_LONG, &auth.regVisitor, longSize, &len,
			"L_OutVisitor", COL_LONG, &auth.outVisitor, longSize, &len,
			"L_ChgBlacklist", COL_LONG, &auth.chgBlacklist, longSize, &len,
			"L_RelBlacklist", COL_LONG, &auth.relBlacklist, longSize, &len,
			"L_ModBlacklist", COL_LONG, &auth.modBlacklist, longSize, &len,
			"L_DelBlacklist", COL_LONG, &auth.delBlacklist, longSize, &len,
			"L_RegMoney", COL_LONG, &auth.regMoney, longSize, &len,
			"L_RegWork", COL_LONG, &auth.regWork, longSize, &len,
			"L_SetWork", COL_LONG, &auth.setWork, longSize, &len,
			"L_ModWork", COL_LONG, &auth.modWork, longSize, &len,
			"L_RegMeal", COL_LONG, &auth.regMeal, longSize, &len,
			"L_SetMeal", COL_LONG, &auth.setMeal, longSize, &len,
			"L_ModMeal", COL_LONG, &auth.modMeal, longSize, &len,
			"L_DelResult", COL_LONG, &auth.delResult, longSize, &len,
			"L_DelWork", COL_LONG, &auth.delWork, longSize, &len,
			"L_DelMeal", COL_LONG, &auth.delMeal, longSize, &len,
			"L_MgrScope", COL_LONG, &auth.mgrScope, longSize, &len,
			"L_Customized", COL_LONG, &auth.customized, longSize, &len);

		if(retVal == RSP_OK)
		{
			SetAuthorityInfo();
		}
		else
		{
			theApp.udb.ErrorMessage("[R:cAuthority] Fail to Refresh Authority");
			return;
		}
		// Clear Day Area
		UpdateData(FALSE);
		OnRbMgrScope();
	}
	*pResult = 0;
}

void CRegAuthorityDlg::OnHeadConfig() 
{
	UpdateData(TRUE);
	if(m_headConfig)
	{
		m_setLocal = true;
		m_regInfo = true;
		m_dataBackup = true;
	}
	else
	{
		m_setLocal = false;
		m_regInfo = false;
		m_dataBackup = false;
	}
	UpdateData(FALSE);
}

void CRegAuthorityDlg::OnHeadUser() 
{
	UpdateData(TRUE);
	if(m_headUser)
	{
		m_regAdmin = true;
		m_modAdmin = true;
		m_regEmploye = true;
		m_modEmploye = true;
		m_outEmploye = true;
		m_regVisitor = true;
		m_outVisitor = true;
	}
	else
	{
		m_regAdmin = false;
		m_modAdmin = false;
		m_regEmploye = false;
		m_modEmploye = false;
		m_outEmploye = false;
		m_regVisitor = false;
		m_outVisitor = false;
	}
	UpdateData(FALSE);
}

void CRegAuthorityDlg::OnHeadAccess() 
{
	UpdateData(TRUE);
	if(m_headAccess)
	{
		m_mgrTerminal = true;
		m_regControl = true;
		m_setControl = true;
		m_setShutdown = true;
	}
	else
	{
		m_mgrTerminal = false;
		m_regControl = false;
		m_setControl = false;
		m_setShutdown = false;
	}
	UpdateData(FALSE);
}

void CRegAuthorityDlg::OnHeadWork() 
{
	UpdateData(TRUE);
	if(m_headWork)
	{
		m_regMoney = true;
		m_regWork = true;
		m_setWork = true;
		m_modWork = true;
	}
	else
	{
		m_regMoney = false;
		m_regWork = false;
		m_setWork = false;
		m_modWork = false;
	}
	UpdateData(FALSE);
}
void CRegAuthorityDlg::OnHeadMeal() 
{
	UpdateData(TRUE);
	if(m_headMeal)
	{
		m_regMeal = true;
		m_setMeal = true;
		m_modMeal = true;
	}
	else
	{
		m_regMeal = false;
		m_setMeal = false;
		m_modMeal = false;
	}
	UpdateData(FALSE);
}

void CRegAuthorityDlg::OnHeadDelete() 
{
	UpdateData(TRUE);
	if(m_headDelete)
	{
		m_delResult = true;
		m_delWork = true;
		m_delMeal = true;
	}
	else
	{
		m_delResult = false;
		m_delWork = false;
		m_delMeal = false;
	}
	UpdateData(FALSE);
}


HBRUSH CRegAuthorityDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CRegAuthorityDlg::OnRbMgrScope() 
{
	UpdateData(TRUE);

	// 부서영역에 대하여는 단말 관리 권한 없음.
	if(m_mgrScope == 0) //부서관리자
	{
		m_headAccess = FALSE;
		GetDlgItem(IDC_HEAD_ACCESS)->EnableWindow(FALSE);
		m_mgrTerminal = FALSE;
		GetDlgItem(IDC_MGR_TERMINAL)->EnableWindow(FALSE);
		m_regControl = FALSE;
		GetDlgItem(IDC_REG_CONTROL)->EnableWindow(FALSE);
		m_setControl = FALSE;
		GetDlgItem(IDC_SET_CONTROL)->EnableWindow(FALSE);
		m_setShutdown = FALSE;
		GetDlgItem(IDC_SET_SHUTDOWN)->EnableWindow(FALSE);
	}
	else // 사업장, 전체 관리자
	{
		GetDlgItem(IDC_HEAD_ACCESS)->EnableWindow(TRUE);
		GetDlgItem(IDC_MGR_TERMINAL)->EnableWindow(TRUE);
		GetDlgItem(IDC_REG_CONTROL)->EnableWindow(TRUE);
		GetDlgItem(IDC_SET_CONTROL)->EnableWindow(TRUE);
		GetDlgItem(IDC_SET_SHUTDOWN)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CRegAuthorityDlg::OnHeadBlacklist() 
{
	UpdateData(TRUE);
	if(m_headBlacklist)
	{
		m_chgBlacklist = true;
		m_relBlacklist = true;
		m_modBlacklist = true;
		m_delBlacklist = true;
	}
	else
	{
		m_chgBlacklist = false;
		m_relBlacklist = false;
		m_modBlacklist = false;
		m_delBlacklist = false;
	}
	UpdateData(FALSE);
}


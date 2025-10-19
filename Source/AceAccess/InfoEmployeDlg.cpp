// InfoEmployeDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "InfoEmployeDlg.h"
#include "MainFrm.h"
#include "PacketType.h"
#include "GlobalFunc.h"
#include "IssueCardDlg.h"
#include "Util.h"
#include "ViewEmploye.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "USBCameraDlg.h"
#include "ViewEmploye.h"
#include "SetAdminRestrictDlg.h"

#include "../Common/Cryptography/SHA256/SHA256.h"

#include "InfoUserVoipDlg.h"
#include "RegFaceDlg.h"

#include "DuressInfoDlg.h"

#include "AccessTypeTab_FP.h"
#include "AccessTypeTab_PW.h"
#include "AccessTypeTab_CARD.h"
#include "AccessTypeTab_FACE.h"
#include "AccessTypeTab_MOBILEKEY.h"
#include "AccessTypeTab_IRIS.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
extern UCBioAPI_INIT_INFO_0 g_InitInfo0;
/////////////////////////////////////////////////////////////////////////////
// CInfoEmployeDlg dialog

void CInfoEmployeDlg::RefreshControls()
{
	// Text 변경
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ID));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_UNIQUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNIQUEID));
	GetDlgItem(IDC_ST_BRANCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));
	GetDlgItem(IDC_ST_STAFF)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE));

	GetDlgItem(IDC_ST_AUTHORITY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHORITY));
	GetDlgItem(IDC_ST_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE_TA));
	GetDlgItem(IDC_ST_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE_MEAL));
	GetDlgItem(IDC_ST_MONEY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL));
	GetDlgItem(IDC_ST_REGDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGDATE));
	GetDlgItem(IDC_ST_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PHONE));
	GetDlgItem(IDC_ST_EMAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EMAIL));
	GetDlgItem(IDC_ST_ADDRESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADDRESS));
	GetDlgItem(IDC_ST_REMARK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OTHER));	
	GetDlgItem(IDC_ST_ACCESSGROUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));	
	GetDlgItem(IDC_ST_LOCATION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCATION));
	GetDlgItem(IDC_CH_NOTICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MESSAGE));
	GetDlgItem(IDC_ST_USER_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_USER_MESSAGE));

	GetDlgItem(IDC_BT_MODIFYSTATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));

	GetDlgItem(IDC_BT_REGPICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_DELPICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_CAPTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CAPTURE));
	GetDlgItem(IDC_BT_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHANGE_BLACKLIST));

	
	if(procType == JOB_PROC_INSERT)
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_USER_INSERT));
		GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	}
	else
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_USER_MODIFY));
		GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	}

	GetDlgItem(IDC_FR_BASICEMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_INFO));
	GetDlgItem(IDC_FR_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AC_DATE_RANGE));
	GetDlgItem(IDC_FR_PICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PICTURE_INFO));

	GetDlgItem(IDC_FR_REMOTE_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RA_PWD_INFO));	
	GetDlgItem(IDC_ST_PWD2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_PWD3)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDC_CH_LOGON_LOCKED)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOGON_LOCKED));
	GetDlgItem(IDC_BT_INIT_RMPW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INITIALIZATION));

	GetDlgItem(IDC_CH_EXCEPT_PASSBACK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_PASSBACK));

	GetDlgItem(IDC_BT_ADMIN_RESTRICT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_ADMIN_RESTRICT));	

	// 버턴 변경

	m_btnRegPicture.Attach(IDC_BT_REGPICTURE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelPicture.Attach(IDC_BT_DELPICTURE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnProcess.Attach(IDC_BT_PROCESS, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCapture.Attach(IDC_BT_CAPTURE, this, BUTTONCOLOR, BLACK, DKGRAY);

	GetDlgItem(IDC_BTN_VOIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_CONFIG));

	GetDlgItem(IDC_ST_CONSOLE_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACU_PARTITION));


	//And OR
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString(_T("OR"));
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString(_T("AND"));
	
	GetDlgItem(IDC_ST_AUTH_COMBINATION)->SetWindowText(theApp.multiLang->GetTextItem(TDC_COMBINATION));
	GetDlgItem(IDC_GB_AUTHTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
	GetDlgItem(IDC_CH_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FINGERPRINT));
	GetDlgItem(IDC_CH_FPCARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2));
	GetDlgItem(IDC_CH_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_CH_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3));
	GetDlgItem(IDC_CH_FACE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FACE));
	GetDlgItem(IDC_CH_MOBILEKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY));
	GetDlgItem(IDC_CH_IRIS)->SetWindowText(_T("Iris"));



	// Frame 변경
	/*
	m_frFp.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frEmploye.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frMethod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPicture.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPw.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frCard.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/

}

CInfoEmployeDlg::CInfoEmployeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoEmployeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoEmployeDlg)
	m_id = _T("");
	m_name = _T("");
	m_phone = _T("");
	m_remark = _T("");
	m_authority = _T("");
	m_meal = _T("");
	m_money = _T("");
	m_office = _T("");
	m_post = _T("");
	m_staff = _T("");
	m_work = _T("");
	m_unique = _T("");
	m_date1 = COleDateTime::GetCurrentTime();
	m_date2 = COleDateTime::GetCurrentTime();
	m_pwd2 = _T("");
	m_pwd3 = _T("");
	m_address = _T("");
	m_email = _T("");
	m_optdatelimit = -1;
	m_accessgroup = _T("");
	m_regdate = COleDateTime::GetCurrentTime();
	m_passbackstatus =  _T("");
	m_strNotice = _T("");
	m_IsNotice = FALSE;
	m_strUserMsg = _T("");
	m_strIndexNo = _T("");
	m_IsLogonLocked = FALSE;
	m_exceptPassback = FALSE;
	m_chkPartition1 = FALSE;
	m_chkPartition2 = FALSE;
	m_chkPartition3 = FALSE;
	m_chkPartition4 = FALSE;
	m_andor = -1;
	m_IsIris = FALSE;
	m_IsFpCard = FALSE;
	m_IsFace = FALSE;
	m_IsFp = FALSE;
	m_IsPw = FALSE;
	m_IsMobileKey = FALSE;
	m_IsCard = FALSE;
	//}}AFX_DATA_INIT

	m_bInitRemotePwd = false;

	d_voipused = 0;
	d_dooropen = 0;
	d_autoanswer = 0;				
	d_enablemeta1 = 0;				
	d_enablemeta2 = 0;				
	d_ringcount1 = 0;				
	d_ringcount2 = 0;				
	memset(d_loginid1, 0, sizeof(d_loginid1));
	memset(d_loginid2, 0, sizeof(d_loginid2));
	memset(d_sipaddr1, 0, sizeof(d_sipaddr1));
	memset(d_sipaddr2, 0, sizeof(d_sipaddr2));


 	memset(&d_duressfinger, 0x00, sizeof(d_duressfinger));
	l_duressfinger = 0;

	//MobileKey
	memset(&d_mobilephone, 0x00, sizeof(d_mobilephone));
	memset(&d_countrycode, 0x00, sizeof(d_countrycode));
	d_mobile_keytype = 0;
	memset(&d_imkeyperiod, 0x00, sizeof(d_imkeyperiod));
	memset(&d_tempimkeyperiod, 0x00, sizeof(d_tempimkeyperiod));
	memset(&d_keyno, 0x00, sizeof(d_keyno));

	//인증수단 확장
	m_nAuthTypeSelectCount = 0;
	m_pRegPictureData = NULL;
}

void CInfoEmployeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoEmployeDlg)
	DDX_Control(pDX, IDC_AUTHTYPE_TAB, m_tabCtrl);	
	DDX_Control(pDX, IDC_DT_DATE1, m_ctlDate1);	
	DDX_Control(pDX, IDC_PICTURE, m_ctlPicture);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDV_MaxChars(pDX, m_name, 30);
	DDX_Text(pDX, IDC_ED_PHONE, m_phone);
	DDX_Text(pDX, IDC_ED_REMARK, m_remark);
	DDV_MaxChars(pDX, m_remark, 255);
	DDX_CBString(pDX, IDC_CB_AUTHORITY, m_authority);
	DDX_CBString(pDX, IDC_CB_MEAL, m_meal);
	DDX_CBString(pDX, IDC_CB_MONEY, m_money);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_office);
	DDX_CBString(pDX, IDC_CB_POST, m_post);
	DDX_CBString(pDX, IDC_CB_STAFF, m_staff);
	DDX_CBString(pDX, IDC_CB_WORK, m_work);
	DDX_Text(pDX, IDC_ED_UNIQUE, m_unique);
	DDV_MaxChars(pDX, m_unique, 20);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_date1);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE2, m_date2);
	DDX_Text(pDX, IDC_ED_PWD2, m_pwd2);
	DDV_MaxChars(pDX, m_pwd2, 30);
	DDX_Text(pDX, IDC_ED_PWD3, m_pwd3);
	DDV_MaxChars(pDX, m_pwd3, 30);	
	DDX_Text(pDX, IDC_ED_ADDRESS, m_address);
	DDV_MaxChars(pDX, m_address, 255);
	DDX_Text(pDX, IDC_ED_EMAIL, m_email);
	DDV_MaxChars(pDX, m_email, 255);
	DDX_CBIndex(pDX, IDC_CB_OPTDATELIMIT, m_optdatelimit);
	DDX_CBString(pDX, IDC_CB_ACCESSGROUP, m_accessgroup);
	DDX_DateTimeCtrl(pDX, IDC_DT_REGDATE, m_regdate);
	DDX_CBString(pDX, IDC_CB_PASSBACKSTATUS, m_passbackstatus);
	DDX_Text(pDX, IDC_ED_NOTICE, m_strNotice);
	DDV_MaxChars(pDX, m_strNotice, 128);
	DDX_Check(pDX, IDC_CH_NOTICE, m_IsNotice);
	DDX_Text(pDX, IDC_ED_USER_MESSAGE, m_strUserMsg);
	DDV_MaxChars(pDX, m_strUserMsg, 128);
	DDX_Check(pDX, IDC_CH_LOGON_LOCKED, m_IsLogonLocked);
	DDX_Check(pDX, IDC_CH_EXCEPT_PASSBACK, m_exceptPassback);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION1, m_chkPartition1);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION2, m_chkPartition2);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION3, m_chkPartition3);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION4, m_chkPartition4);
	DDX_CBIndex(pDX, IDC_CB_ANDOR, m_andor);
	DDX_Check(pDX, IDC_CH_IRIS, m_IsIris);
	DDX_Check(pDX, IDC_CH_FPCARD, m_IsFpCard);
	DDX_Check(pDX, IDC_CH_FACE, m_IsFace);
	DDX_Check(pDX, IDC_CH_FP, m_IsFp);
	DDX_Check(pDX, IDC_CH_PW, m_IsPw);
	DDX_Check(pDX, IDC_CH_MOBILEKEY, m_IsMobileKey);
	DDX_Check(pDX, IDC_CH_CARD, m_IsCard);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoEmployeDlg, CDialog)
	//{{AFX_MSG_MAP(CInfoEmployeDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_REGPICTURE, OnBtRegPicture)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DELPICTURE, OnBtDelPicture)
	ON_CBN_SELCHANGE(IDC_CB_AUTHORITY, OnSelchangeCbAuthority)
	ON_CBN_SELCHANGE(IDC_CB_OPTDATELIMIT, OnSelchangeCbOptDateLimit)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_CARDNUM, OnItemchangedLcCardnum)
	ON_EN_CHANGE(IDC_ED_ID, OnChangeEdId)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_BN_CLICKED(IDC_BT_MODIFYSTATUS, OnBtModifystatus)
	ON_CBN_SELCHANGE(IDC_CB_REGISTLEVEL, OnSelchangeCbRegistlevel)
	ON_BN_CLICKED(IDC_BT_CAPTURE, OnBtCapture)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_DATE2, OnDatetimechangeDtTime2)
	ON_BN_CLICKED(IDC_BT_BLACKLIST, OnBtBlacklist)
	ON_BN_CLICKED(IDC_BT_INIT_RMPW, OnBtInitRmpw)
	ON_BN_CLICKED(IDC_BTN_VOIP, OnBtnVoip)
	ON_BN_CLICKED(IDC_BT_FACE_REG, OnBtFaceInput)
	ON_BN_CLICKED(IDC_BT_FACE_ADD, OnBtFaceAdd)
	ON_BN_CLICKED(IDC_BT_FACE_DELETE, OnBtFaceDelete)
	ON_BN_CLICKED(IDC_BTN_DURESS, OnBtnDuress)
	ON_BN_CLICKED(IDC_BT_ADMIN_RESTRICT, OnBtAdminRestrict)
	ON_BN_CLICKED(IDC_RD_ONCE, OnRdOnce)
	ON_BN_CLICKED(IDC_RD_PERIOD, OnRdPeriod)
	ON_BN_CLICKED(IDC_CH_PW, OnChPw)
	ON_BN_CLICKED(IDC_CH_FP, OnChFp)
	ON_BN_CLICKED(IDC_CH_FACE, OnChFace)
	ON_BN_CLICKED(IDC_CH_CARD, OnChCard)
	ON_BN_CLICKED(IDC_CH_FPCARD, OnChFpcard)
	ON_BN_CLICKED(IDC_CH_IRIS, OnChIris)
	ON_BN_CLICKED(IDC_CH_MOBILEKEY, OnChMobilekey)
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoEmployeDlg message handlers
BOOL CInfoEmployeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	// Edit 입력 자릿수 결정
	if(sc.uidCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(sc.uidCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(MAX_USERIDEDITSIZE);
	if(sc.uniqueCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_UNIQUE))->SetLimitText(sc.uniqueCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_UNIQUE))->SetLimitText(SIZE_UNIQUEID);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	((CEdit*)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_PHONE);
	((CEdit*)GetDlgItem(IDC_ED_EMAIL))->SetLimitText(SIZE_EMAIL);
	((CEdit*)GetDlgItem(IDC_ED_ADDRESS))->SetLimitText(SIZE_ADDRESS);
	((CEdit*)GetDlgItem(IDC_ED_REMARK))->SetLimitText(SIZE_REMARK);

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_REGDATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYMDHMS0));
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE1))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE2))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));


	((CComboBox*)GetDlgItem(IDC_CB_OPTDATELIMIT))->AddString(theApp.multiLang->GetTextItem(TDS_DATELIMIT0));
	((CComboBox*)GetDlgItem(IDC_CB_OPTDATELIMIT))->AddString(theApp.multiLang->GetTextItem(TDS_DATELIMIT1));
	((CComboBox*)GetDlgItem(IDC_CB_OPTDATELIMIT))->AddString(theApp.multiLang->GetTextItem(TDS_DATELIMIT2));

	// 입력 지문 처리 변수
//	m_curFIR.TextFIR = NULL;
//	m_curFIR.IsWideChar = 0;
//	m_pRegPictureData = NULL;

	RefreshContent();

#ifdef _EXT_CONTROLLER
	// 외부 컨트롤 초기화
	InitExternalControl();
#endif

	//인증수단 확장
	m_tabCtrl.SetDlgPages(5, true);
	m_tabCtrl.AddDlgPages(new CAccessTypeTab_FP, IDD_ACCESSTYPE_TAB_FP, theApp.multiLang->GetTextItem(TDC_FINGERPRINT));	
	m_tabCtrl.AddDlgPages(new CAccessTypeTab_PW, IDD_ACCESSTYPE_TAB_PW, theApp.multiLang->GetTextItem(TDS_PASSWORD));
	m_tabCtrl.AddDlgPages(new CAccessTypeTab_CARD, IDD_ACCESSTYPE_TAB_CARD, theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3));
	m_tabCtrl.AddDlgPages(new CAccessTypeTab_FACE, IDD_ACCESSTYPE_TAB_FACE, theApp.multiLang->GetTextItem(TDC_FACE));
	m_tabCtrl.AddDlgPages(new CAccessTypeTab_MOBILEKEY, IDD_ACCESSTYPE_TAB_MOBILEKEY, theApp.multiLang->GetTextItem(TDC_MOBILEKEY));
//	m_tabCtrl.AddDlgPages(new CAccessTypeTab_IRIS, IDD_ACCESSTYPE_TAB_IRIS, _T("IRIS"));
	m_tabCtrl.Init();
	
	GetDlgItem(IDC_CH_IRIS)->ShowWindow(SW_HIDE);	//향후 추가되면 처리함.5

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE);
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	
	// 관리자 권한 세분 ==> by kks
	if(procType == JOB_PROC_INSERT)
	{
		GetDlgItem(IDC_BT_BLACKLIST)->ShowWindow(SW_HIDE);

		InitializeData();
		if(sc.logon.auth.regAdmin == 0) // 관리자 등록 권한 없음 ==> Disable
		{
			GetDlgItem(IDC_CB_AUTHORITY)->EnableWindow(FALSE);
		}
	}
	else if(procType == JOB_PROC_MODIFY)
	{
		GetDlgItem(IDC_ED_ID)->EnableWindow(FALSE); // 수정시 ID 변경 못함
		if(sc.blacklist)
			GetDlgItem(IDC_BT_BLACKLIST)->ShowWindow(SW_SHOW);
		else
			GetDlgItem(IDC_BT_BLACKLIST)->ShowWindow(SW_HIDE);
		
		if(sc.logon.auth.chgBlacklist)
			GetDlgItem(IDC_BT_BLACKLIST)->EnableWindow(TRUE);
		else
			GetDlgItem(IDC_BT_BLACKLIST)->EnableWindow(FALSE);

		RefreshData(d_id);
		if(sc.logon.auth.modAdmin == 0) // 관리자 등록 권한 없음 ==> Disable
		{
			GetDlgItem(IDC_CB_AUTHORITY)->EnableWindow(FALSE);
		}
	}

	GetDlgItem(IDC_BT_ADMIN_RESTRICT)->ShowWindow(SW_NORMAL);
	


	return TRUE;
}

void CInfoEmployeDlg::OnDestroy() 
{
//	// 지문 정보 삭제
//	SAFE_DELETE(m_curFIR.TextFIR);
	// 사진 정보 삭제
	SAFE_DELETE(m_pRegPictureData);
	m_img.Destroy();

	// Usable Access Group 리스트 삭제
	RemoveCodeNameList(lstUseAG);

	CDialog::OnDestroy();
}

void CInfoEmployeDlg::RefreshContent()
{
	CString strQuery;

	// 권한에 따른 소속정보 리스트 작업
	if(sc.logon.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
	{
		GetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), theApp.udb, "cOffice");
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
		// 자기부서 & 미지정만 표시
		strQuery.Format(" where C_Code = '%s' or C_Code='%s'", sc.logon.cPost, NONE_DEFINED);
		GetCodeNameToCombo(GetDlgItem(IDC_CB_POST), theApp.udb, "cPost", strQuery);
	}
	else if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		// 자기사업장 & 미지정만 표시
		strQuery.Format(" where C_Code = '%s' or C_Code='%s'", sc.logon.cOffice, NONE_DEFINED);
		GetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), theApp.udb, "cOffice", strQuery);
		GetCodeNameToCombo(GetDlgItem(IDC_CB_POST), theApp.udb, "cPost");
	}
	else
	{
		GetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), theApp.udb, "cOffice");
		GetCodeNameToCombo(GetDlgItem(IDC_CB_POST), theApp.udb, "cPost");
	}
	GetCodeNameToCombo(GetDlgItem(IDC_CB_STAFF), theApp.udb, "cStaff");
	if(sc.logon.uid != 0) strQuery.Format(" where L_MgrScope <= %d or C_Code='%s'", sc.logon.auth.mgrScope, NONE_DEFINED);
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AUTHORITY), theApp.udb, "cAuthority", strQuery);

	SetCodeNameToCombo(GetDlgItem(IDC_CB_ACCESSGROUP), sc.listAccess);

	GetCodeNameToCombo(GetDlgItem(IDC_CB_WORK), theApp.udb, "tWorkType");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_MEAL), theApp.udb, "tMealType");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_MONEY), theApp.udb, "tMoney");

	GetCodeNameToCombo(GetDlgItem(IDC_CB_PASSBACKSTATUS), theApp.udb, "cPassback", "order by c_code");
	UpdateData(FALSE);
}

void CInfoEmployeDlg::InitializeData()
{
//	m_id = Val2Str(GetBlankID(), sc.uidCipher); // 다음 빈자리 ID
	RequestBlankID(); // 다음 빈자리 ID 서버에게 요청함 by kks

	#ifdef _EXT_CONTROLLER
	// 외부 컨트롤 연동 (사용자 동기화 유무 및 ID 얻어 오기)
	if(sc.exControl.isUsed)
	{
		CString str;
		switch(sc.exControl.controlType)
		{
		case 0:
			break;
		case 1:
			GetDlgItem(IDC_ED_ID)->EnableWindow(FALSE);
			long count, totalCount, activeCount, lastUserID, deptCount, accessCount;			
			GetLastID(&count);
			paxton.GetCountInfo(&totalCount, & activeCount, &lastUserID, &deptCount, &accessCount);
			if(count!=activeCount)
			{
				AfxMessageBox("Does not match the number of users. Must be synchronized!");				
			}
			str.Format("%d",lastUserID+1);
			m_id=str;
			break;
		default:
			GetDlgItem(IDC_ED_ID)->EnableWindow(TRUE);
			break;
		}
	}
	#endif

	m_name = "";
	m_regdate = COleDateTime::GetCurrentTime();
	if(sc.uniquetype == 1)  // 사용자ID 동일사용
	{
		GetDlgItem(IDC_ED_UNIQUE)->EnableWindow(FALSE);
		m_unique = m_id;
	}
	else
	{
		m_unique = "";
	}

	m_IsFp = 0;
	m_IsFpCard = 0;
	m_IsPw = 0;
	m_IsCard = 0;
	m_IsMobileKey = 0;
	m_IsFace = 0;
	m_IsIris = 0;
	m_nAuthTypeSelectCount = 0;
	m_andor = 0;

	m_optdatelimit = 0;
	m_date1= m_date2 = COleDateTime::GetCurrentTime();

	// 로그온에따른 사업장 및 부서 표시
	if(sc.logon.auth.mgrScope == 0) // 부서관리자
	{
		((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0); // 사업장 미지정
		m_post = sc.logon.cPost; // 로그온자의 부서
	}
	else if(sc.logon.auth.mgrScope == 1) // 사업장
	{
		m_office = sc.logon.cOffice; // 로그온자의 사업장
		((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0); // 부서 미지정
	}
	else // 전체
	{
		((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);// 사업장 미지정
		((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0); // 부서 미지정
	}

	m_staff = NONE_DEFINED; // 미지정
	m_authority = NONE_DEFINED; // 미지정
	m_accessgroup = NONE_DEFINED; // 미지정
	strOldAccessGroup = NONE_DEFINED; // 미지정 
	m_work = NONE_DEFINED; // 미지정
	m_meal = NONE_DEFINED; // 미지정
	m_money = NONE_DEFINED; // 미지정
	m_phone = "";
	m_email = "";
	m_address = "";
	m_remark = "";

	m_strNotice = "";
	m_passbackstatus = NONE_DEFINED;
	m_strUserMsg = "";
	m_strIndexNo = "";

	m_pwd2 = m_pwd3 = "";
	m_chkPartition1 = TRUE; // Default
	m_chkPartition2 = FALSE;
	m_chkPartition3 = FALSE;
	m_chkPartition4 = FALSE;
	

	

	// 카드 정보 초기화
	((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->Initialize();	
	// 패스워드 정보 초기화
	((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->Initialize();	
	// 지문 정보 초기화
	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->Initialize();	
	// 사진 이미지 초기화
	SAFE_DELETE(m_pRegPictureData);
	// 얼굴 정보 초기화
	((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->Initialize();	
	//모바일키 정보 초기화
	((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_FACE])->Initialize();
	
	
	
	m_img.Destroy();
	DisplayPicture();
	// 제어가능한 Access Group 초기화
	RemoveCodeNameList(lstUseAG);

	UpdateData(FALSE);

	// 설정에 따른 변경값 적용
	OnSelchangeCbOptDateLimit();
	EnableAccessMeasure();
	OnSelchangeCbAuthority();
	UpdateData(FALSE);
}

void CInfoEmployeDlg::RefreshData(long id)
{
	if(id > 0) // // 기존 사원 정보 셋팅
	{
		d_id =	id;
		CString	str;
		bool	bResult = true;
		BYTE	retVal;

		// [tUser]에서 정보 얻기
		if(bResult)
		{
			memset(d_name, 0, sizeof(d_name));
			memset(d_unique, 0, sizeof(d_unique));
			memset(d_password, 0, sizeof(d_password));
			memset(d_usermsg, 0, sizeof(d_usermsg));
			memset(d_indexno, 0, sizeof(d_indexno));
//			str.Format("where L_Id = %d", d_id);


			memset(d_loginid1, 0, sizeof(d_loginid1));
			memset(d_loginid2, 0, sizeof(d_loginid2));
			memset(d_sipaddr1, 0, sizeof(d_sipaddr1));
			memset(d_sipaddr2, 0, sizeof(d_sipaddr2));

			memset(d_mobilephone, 0x00, sizeof(d_mobilephone));
			memset(d_countrycode, 0x00, sizeof(d_countrycode));
			memset(d_imkeyperiod, 0x00, sizeof(d_imkeyperiod));
			memset(d_uuid, 0x00, sizeof(d_uuid));

			/*
			retVal = theApp.udb.dbRecordRead("tUser", 2, str,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique);
			*/

			memset(d_duressfinger, 0, sizeof(d_duressfinger));

			str.Format("On (a.L_ID = b.L_UID) where a.L_ID = %d", d_id);
			retVal = theApp.udb.dbRecordRead("tUser a left outer join iUserMobileKey b", 39, str,		//32->38
						//Mobile Key
						"b.L_NowIssue", COL_LONG, &d_nowissue, sizeof(LONG), &l_nowissue,
						"b.C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone,
						"b.C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,
						"b.L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG), &l_mobile_keytype,
						"b.C_ImkeyPeriod", COL_VCHAR, d_imkeyperiod, sizeof(d_imkeyperiod), &l_imkeyperiod,						
						"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid,
						"b.C_KeyNo", COL_VCHAR, d_keyno, sizeof(d_keyno), &l_keyno,

						"a.L_AuthValue", COL_LONG, &d_AuthValue, sizeof(d_AuthValue), &l_AuthValue,
						"a.L_VOIPUsed", COL_LONG, &d_voipused, sizeof(d_voipused), &l_voipused,
						"a.L_DoorOpen", COL_LONG, &d_dooropen, sizeof(d_dooropen), &l_dooropen,
						"a.L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(d_autoanswer), &l_autoanswer,
						"a.L_EnableMeta1", COL_LONG, &d_enablemeta1, sizeof(d_enablemeta1), &l_enablemeta1,
						"a.L_RingCount1", COL_LONG, &d_ringcount1, sizeof(d_ringcount1), &l_ringcount1,
						"a.C_LoginID1", COL_VCHAR, d_loginid1, sizeof(d_loginid1), &l_loginid1,
						"a.C_SipAddr1", COL_VCHAR, d_sipaddr1, sizeof(d_sipaddr1), &l_sipaddr1,
						"a.L_EnableMeta2", COL_LONG, &d_enablemeta2, sizeof(LONG), &l_enablemeta2,
						"a.L_RingCount2", COL_LONG, &d_ringcount2, sizeof(LONG), &l_ringcount2,
						"a.C_LoginID2", COL_VCHAR, d_loginid2, sizeof(d_loginid2), &l_loginid2,
						"a.C_SipAddr2", COL_VCHAR, d_sipaddr2, sizeof(d_sipaddr2), &l_sipaddr2,

						"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
						"a.L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
						"a.C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
						"a.L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof d_optdatelimit, &l_optdatelimit,
						"a.C_DateLimit", COL_CHAR, d_datelimit, sizeof d_datelimit, &l_datelimit,						
						"a.C_Password", COL_VCHAR, d_password, sizeof d_password, &l_password,
						"a.L_Identify", COL_LONG, &d_identify, sizeof d_identify, &l_identify, 
						"a.L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof d_verifylevel, &l_verifylevel,
						"a.C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
						"a.C_PassbackStatus", COL_CHAR, d_passbackstatus, sizeof d_passbackstatus, &l_passbackstatus,
						"a.L_IsNotice", COL_LONG, &d_isnotice, sizeof d_isnotice, &l_isnotice,
						"a.C_UserMessage", COL_VCHAR, d_usermsg, sizeof d_usermsg, &l_usermsg,
#ifdef _CRYPTO
						"a.P_RemotePW", COL_VCHAR, d_remotepwd, sizeof d_remotepwd, &l_remotepwd,
#else
						"a.C_RemotePW", COL_VCHAR, d_remotepwd, sizeof d_remotepwd, &l_remotepwd,
#endif
						"a.L_LogonLocked", COL_LONG, &d_logonlocked, sizeof d_logonlocked, &l_logonlocked,
						"a.C_Notice", COL_VCHAR, d_notice, sizeof d_notice, &l_notice,
						"a.L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof d_exceptpassback, &l_exceptpassback,
						"a.L_Partition", COL_LONG, &d_Partition, sizeof d_Partition, &l_Partition,
						"a.L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof d_Face1toN, &l_Face1toN,
						"a.B_DuressFinger", COL_LVBINARY, d_duressfinger, sizeof(d_duressfinger), &l_duressfinger);

			if(retVal == RSP_NODATA)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_ID));
				// 관련 자료들 모두 삭제
				str.Format("where L_UID = %d", d_id);
				theApp.udb.dbRecordDelete("tEmploye", str);
				theApp.udb.dbRecordDelete("iUserFinger", str);
				theApp.udb.dbRecordDelete("iUserCard", str);
				theApp.udb.dbRecordDelete("iUserPicture", str);
				theApp.udb.dbRecordDelete("iUserFace", str);
				theApp.udb.dbRecordDelete("iUserMobileKey", str);
				bResult = false;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:tUser] Fail to Refresh Employe");
				bResult = false;
			}

			if (bResult)
			{
				strcpy(m_szOriginRemotePwd, d_remotepwd);
			}
		}

		// [tEmploye] 에서 정보 얻기
		if(bResult)
		{
			str.Format("where L_UId = %d", d_id);
			retVal = theApp.udb.dbRecordRead("tEmploye", 11, str,		
						"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
						"C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
						"C_Staff", COL_VCHAR, d_staff, sizeof d_staff, &l_staff,
						"C_Authority", COL_CHAR, d_authority, sizeof d_authority, &l_authority,
						"C_Work", COL_CHAR, d_work, sizeof d_work, &l_work,
						"C_Meal", COL_CHAR, d_meal, sizeof d_meal, &l_meal,
						"C_Money", COL_CHAR, d_money, sizeof d_money, &l_money,
						"C_Phone", COL_VCHAR, d_phone, sizeof d_phone, &l_phone,
						"C_Email", COL_VCHAR, d_email, sizeof d_email, &l_email,
						"C_Address", COL_VCHAR, d_address, sizeof d_address, &l_address,
						"C_Remark", COL_VCHAR, d_remark, sizeof d_remark, &l_remark);
			if(retVal == RSP_NODATA)
			{
				AfxMessageBox("[N:tEmploye] Fail to Refresh Employe");
				bResult = false;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:tEmploye] Fail to Refresh tEmploye");
				bResult = false;
			}
		}


		//카드
		((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->RefreshData(id);


		//지문
		((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->RefreshData(id);

		// [iUserPicture]  에서 사진 정보 얻기
		if(bResult)
		{
			str.Format("where L_UId = %d", d_id);
			retVal = theApp.udb.dbRecordRead("iUserPicture", 1, str,
						"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
			if(retVal == RSP_NODATA)
			{
				l_picture = 0;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserPicture] Fail to Refresh Employe");
				bResult = false;
			}
		}

		// [iUserFace]  에서 얼굴 정보 얻기
 		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->RefreshData(id);

		// [iAdminRestrict]에서 권한 제한 정보 얻기
		if(bResult)
		{
			if(sc.adminRestrict == 1)
			{
				RemoveCodeNameList(lstUseAG);

				stCodeName* pCN;
				str.Format("where L_UId = %d", d_id);
				char d_code[MAX_CODE_SIZE+1]; long l_code;
				retVal = theApp.udb.dbFetchRead("iAdminRestrict", 1, str, 
					"C_AccessGroup", COL_VCHAR, d_code, sizeof d_code, &l_code);
				while(retVal == RSP_OK)
				{
					retVal = theApp.udb.dbFetchGet();
					if(retVal == RSP_OK)
					{
						pCN = (stCodeName*)malloc(sizeof(stCodeName));
						strcpy(pCN->code, d_code);
						strcpy(pCN->name, "");
						pCN->pInfo = NULL;
						lstUseAG.AddTail(pCN);
					}
				}
				if(retVal == RSP_ERROR)
				{
					theApp.udb.ErrorMessage("[FR:iAdminRestrict] Fail to Refresh Employe.!!!");
					bResult = false;
				}
				retVal = theApp.udb.dbFetchEnd();
			}
		}
	}
	// View에 사원 Data Setting
	SetDataToView();
	UpdateData(FALSE);
	return;
}

void CInfoEmployeDlg::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.uidCipher);
	m_name = d_name;
	str = d_regdate;
	if(str.GetLength() == 14)
		m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
	else
		m_regdate = COleDateTime::GetCurrentTime();
	
	if(FALSE) // UNIQE 암호화
	{
		char szTemp[65];
		CString strTemp;
		memset(szTemp,0,sizeof szTemp);
		DecrytoString(szTemp, d_unique);

		m_unique = szTemp;
	}
	else
		m_unique = d_unique;

	strOldAccessGroup = d_accessgroup; // 권한 밖의 출입그룹 지정자의 정보변경시 이전 출입그룹을 그대로 지정해주기 위해 이전코드 보관함.

	((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->SetDataToView(d_password);

	m_optdatelimit = d_optdatelimit;

	if(sc.encryptedUserinfo)
	{
		char szTemp[65];
		CString strTemp;
		strTemp.Format("%s",d_remotepwd);
		memset(szTemp,0,sizeof szTemp);
		DecrytoString(szTemp, strTemp);

		m_pwd2 = m_pwd3 = szTemp;
	}
	else
		m_pwd2 = m_pwd3 = d_remotepwd;
	
	m_IsLogonLocked = d_logonlocked;

	str = d_datelimit;
	if(str.GetLength() == 16)
	{
		m_date1 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);
		m_date2 = COleDateTime(atoi(str.Mid(8,4)), atoi(str.Mid(12,2)), atoi(str.Mid(14,2)), 0, 0, 0);
	}
	else
	{
		m_date1= COleDateTime::GetCurrentTime();
		m_date2= COleDateTime::GetCurrentTime();
	}


	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_identify = d_identify;
	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->UpdateData(FALSE);

	((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_faceIdentify = d_Face1toN;
	((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->UpdateData(FALSE);

	m_office = d_office;
	m_post = d_post;
	m_staff = d_staff;
	m_authority = d_authority;
	m_accessgroup = d_accessgroup;
	m_work = d_work;
	m_meal = d_meal;
	m_money = d_money;
	m_phone = d_phone;
	m_email = d_email;
	m_address = d_address;
	m_remark = d_remark;
	m_passbackstatus = strlen(d_passbackstatus) ? d_passbackstatus : NONE_DEFINED;
	m_strNotice = d_notice;
	m_IsNotice = d_isnotice > 0 ? 1 : 0;
	m_exceptPassback = d_exceptpassback;
	m_strUserMsg = d_usermsg;
	m_strIndexNo = d_indexno;

	BYTE auth_ex[2];
	memset(&auth_ex, 0x00, sizeof(auth_ex));
	memcpy(&auth_ex, &d_AuthValue, sizeof(auth_ex));

	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	memset(&up, 0x00, sizeof(up));
	memset(&up_ex, 0x00, sizeof(up_ex));

	memcpy(&up, &auth_ex[0], sizeof(USER_PROPERTY));
	memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));

	m_IsFp = up.finger;					m_IsFp ? m_nAuthTypeSelectCount++ : 0;
	m_IsFpCard = up.fpcard;				m_IsFpCard ? m_nAuthTypeSelectCount++ : 0;
	m_IsPw = up.password;				m_IsPw ? m_nAuthTypeSelectCount++ : 0;
	m_IsCard = up.card;					m_IsCard ? m_nAuthTypeSelectCount++ : 0;
	m_IsFace = up_ex.face;				m_IsFace ? m_nAuthTypeSelectCount++ : 0;
	m_IsMobileKey = up_ex.mobilekey;	m_IsMobileKey ? m_nAuthTypeSelectCount++ : 0;
	m_IsIris = up_ex.iris;				m_IsIris ? m_nAuthTypeSelectCount++ : 0;
	m_andor = up.operation;

	if(m_nAuthTypeSelectCount == 1 && m_IsFpCard == 1)
	{
		//다른인증수단은 입력제한
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_IRIS)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
	}
// 	else if(m_nAuthTypeSelectCount == 1 && m_IsMobileKey == 1)
// 	{
// 		//다른인증수단은 입력제한
// 		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_FPCARD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_FACE)->EnableWindow(FALSE);		
// 		GetDlgItem(IDC_CH_IRIS)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(TRUE);
// 		m_tabCtrl.ChangeTab(TABIDX_MOBILEKEY);
// 	}


	m_chkPartition1 = (d_Partition & 1) ? 1 : 0;
	m_chkPartition2 = (d_Partition & 2) ? 1 : 0;
	m_chkPartition3 = (d_Partition & 4) ? 1 : 0;
	m_chkPartition4 = (d_Partition & 8) ? 1 : 0;

	// 카드부분 직접 리스트에서 컨트롤 함.


	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_nVerifyLevel = d_verifylevel;
	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->UpdateData(FALSE);
	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->SetDataToView();
	

	// 사진 데이타 처리
	SAFE_DELETE(m_pRegPictureData);// 기존 사진 삭제
	m_img.Destroy();
	if(IsValidPicture(d_picture, l_picture))
	{
		m_nRegPictureLen = l_picture-sizeof(PICTURE_HEADER);
		m_pRegPictureData = (char *) new BYTE[m_nRegPictureLen]; 
		memcpy(m_pRegPictureData, &d_picture[sizeof(PICTURE_HEADER)], m_nRegPictureLen);
		m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);

	
		// DB에서 이미지 가져온거 사이즈 비교
		
		int imgX, imgY;
		imgX = 320; imgY = 240; // 기본 사이즈 ==> 320 * 240 (4:3)
		
		int nX, nY, nGab;
		nX = m_img.Width();
		nY = m_img.Height();
		
		if(nX * imgY > nY * imgX) // 가로비율이 큼 ==> 가로 320에 마춤
		{
			nGab = (nY * imgX) / nX;
			m_img.Stretch_Smooth(imgX, nGab);
		}
		else // 세로비율이 큼 ==> 세로 240에 마춤
		{
			nGab = (nX * imgY) / nY;
			m_img.Stretch_Smooth(nGab, imgY);
		}
		// 이미지 최대사이트(7K)이하로 계속 짜름(20%씩 줄임)
		while(m_nRegPictureLen > SIZE_PICTURE)
		{
			m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);
			
			imgX = imgX * 0.8;
			imgY = imgY * 0.8;
			
			nX = m_img.Width();
			nY = m_img.Height();
			
			if(nX * imgY > nY * imgX) // 가로비율이 큼
			{
				nGab = (nY * imgX) / nX;
				m_img.Stretch_Smooth(imgX, nGab);
			}
			else // 세로비율이 큼
			{
				nGab = (nX * imgY) / nY;
				m_img.Stretch_Smooth(nGab, imgY);
			}
			
			m_img.Save("c:\\IMGTemp001.jpg");
			m_img.Destroy();
			
			FCOXOHelper::LoadFileToBuffer ("c:\\IMGTemp001.jpg", m_pRegPictureData, m_nRegPictureLen);
		}
		
		m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);
		// DB에서 이미지 가져온거 사이즈 비교 끝

	}
	DisplayPicture();

	UpdateData(FALSE);

	// 설정에 따른 변경값 적용
	OnSelchangeCbOptDateLimit();
	EnableAccessMeasure();
	OnSelchangeCbAuthority();

	//Mobile Key
	((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->SetDataToView();

	//안티패스백 상태
	UpdateData(FALSE);
}

void CInfoEmployeDlg::GetDataFromView()
{
	UpdateData(TRUE);
	d_id = atoi(m_id); l_id = 4;
	l_name = sprintf(d_name, m_name);
	l_password = sprintf(d_password, ((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0);

	if(sc.encryptedUserinfo)
	{
		char szTemp[65]; memset(szTemp,0,sizeof szTemp);		
		EncrytoString(szTemp, m_pwd2);
		l_remotepwd = sprintf(d_remotepwd, szTemp);
	}
	else
		l_remotepwd = sprintf(d_remotepwd, m_pwd2);
	
	if(FALSE) // UNIQE 암호화
	{
		char szTemp[65]; memset(szTemp,0,sizeof szTemp);	
		EncrytoString(szTemp, m_unique);
		l_unique = sprintf(d_unique, szTemp);
	}
	else
	{
		l_unique = sprintf(d_unique, m_unique);
	}

	d_type = USER_EMPLOYE; 0; l_type = 4;

	d_logonlocked = (m_IsLogonLocked ? 1 : 0); l_logonlocked = 4;

	d_optdatelimit = m_optdatelimit; l_optdatelimit = 4;
	l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", 
		m_date1.GetYear(), m_date1.GetMonth(), m_date1.GetDay(),
		m_date2.GetYear(), m_date2.GetMonth(), m_date2.GetDay());
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
		m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
		m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());
	l_office = sprintf(d_office, m_office.Left(GetCodeSize(m_office)));
	l_post = sprintf(d_post, m_post.Left(GetCodeSize(m_post)));
	l_staff = sprintf(d_staff, m_staff.Mid(0, GetCodeSize(m_staff)));
	l_authority = sprintf(d_authority, m_authority.Mid(0,4));
	// 관리권한 밖의 출입그룹으로 이미 지정된 경우 Combo에서 선택되지 않고 넘어옴 ==> 이전값 그대로 유지시켜 줌
	if(m_accessgroup == "") l_accessgroup = sprintf(d_accessgroup, strOldAccessGroup);
	else l_accessgroup= sprintf(d_accessgroup, m_accessgroup.Mid(0,4));
	l_work = sprintf(d_work, m_work.Mid(0,4));
	l_meal = sprintf(d_meal, m_meal.Mid(0,4));
	l_money = sprintf(d_money, m_money.Mid(0,4));
	l_phone = sprintf(d_phone, m_phone);
	l_email = sprintf(d_email, m_email);
	l_address = sprintf(d_address, m_address);
	l_remark = sprintf(d_remark, m_remark);
	l_notice = sprintf(d_notice, m_strNotice);
	l_passbackstatus = sprintf(d_passbackstatus, m_passbackstatus.Mid(0,4));
	l_usermsg = sprintf(d_usermsg, m_strUserMsg);
	l_indexno = sprintf(d_indexno, m_strIndexNo);


	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->UpdateData(TRUE);
	d_identify = ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_identify; l_identify = 4;

	((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FP])->UpdateData(TRUE);
	d_Face1toN = ((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_faceIdentify; l_Face1toN = 4;
	

	d_isnotice = m_IsNotice; l_isnotice = 4;
	d_blacklist = 0;	l_blacklist = 4;
	d_exceptpassback = m_exceptPassback; l_exceptpassback = 4;
	d_Partition = m_chkPartition1 + m_chkPartition2*2 + m_chkPartition3*4 + m_chkPartition4*8;
	l_Partition = 4;


	//인증수단 확장
	BYTE data[2];
	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	memset(&data, 0x00, sizeof(data));
	memset(&up, 0x00, sizeof(USER_PROPERTY));
	memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));	
	up.identify = d_identify;
	up.operation = m_andor;
	up.card = m_IsCard;
	up.password = m_IsPw;
	up.fpcard = m_IsFpCard;
	up.finger = m_IsFp;	
	up_ex.face = m_IsFace;
	up_ex.mobilekey = m_IsMobileKey;
	up_ex.iris = m_IsIris;	
	memcpy(&data[0], &up, sizeof(USER_PROPERTY));
	memcpy(&data[1], &up_ex, sizeof(USER_PROPERTY_EX));
	d_AuthValue = data[0] << 0;
	d_AuthValue += data[1] << 8;
	l_AuthValue = 4;


	
	// 카드번호 부분 리스트에서 직접 컨트롤 함.

	//지문데이터 얻음.
	((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDataFromView();

	// 사진 이미지 데이타 얻음
	if(m_pRegPictureData != NULL)
	{
		if(m_nRegPictureLen <= SIZE_PICTURE)
		{
			// DB에 저장할 데이타 생성
			memset(d_picture, 0, sizeof(d_picture));
			memcpy(&d_picture[sizeof(PICTURE_HEADER)], m_pRegPictureData, m_nRegPictureLen);
			memcpy(d_picture, "JPG", 3);
			memcpy(&d_picture[4], &m_nRegPictureLen, 4);
			l_picture = m_nRegPictureLen + sizeof(PICTURE_HEADER);
		}
		else 
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVER_PICTURESIZE));
			l_picture = 0;
		}
	}
	else
	{
		l_picture = 0;
	}

	// 얼굴 데이터 얻음
	if( ((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_fd.FaceNumber > 0)
	{
	}
	else
	{
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->l_faceA = 0;
	}

	l_dooropen = 4;
	l_autoanswer = 4;
	l_ringcount1 = 4;
	l_ringcount1 = 4;
	l_enablemeta1 = 4;
	l_enablemeta2 = 4;
	
	l_duressfinger = 10;

 	//Mobile Key
	((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDataFromView();
	
#ifdef _SHOPRITE_ACCESS
	// 자료 변경시 항시 최종변경일시 현재 시간으로 변경함
	m_regdate = COleDateTime::GetCurrentTime();
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
		m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
		m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());
#endif
}

void CInfoEmployeDlg::OnBtClose() 
{
	EndDialog(0);
}

bool CInfoEmployeDlg::CheckValidInput(BYTE type)
{
	// 필수 입력 Check
	switch(type)
	{
	case JOB_PROC_INSERT:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			GetDlgItem(IDC_ED_ID)->SetFocus();
			return false;
		}
		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			GetDlgItem(IDC_ED_NAME)->SetFocus();
			return false;
		}
		
		if(!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_PHONE), SIZE_PHONE)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_EMAIL), SIZE_EMAIL)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_ADDRESS), SIZE_ADDRESS)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;
		
		if(!CheckStringLength(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0), SIZE_PASSWORD)) return false;
 		if(!CheckStringLength(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD1), SIZE_PASSWORD)) return false;		


		if(m_optdatelimit > 0)
		{			
			if(m_date1 > m_date2) { m_ctlDate1.SetFocus(); AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OUTOF_AREA)); return false;}
		}

		break;
	case JOB_PROC_MODIFY:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			GetDlgItem(IDC_ED_ID)->SetFocus();
			return false;
		}
		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			GetDlgItem(IDC_ED_NAME)->SetFocus();
			return false;
		}
		
		if(!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_PHONE), SIZE_PHONE)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_EMAIL), SIZE_EMAIL)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_ADDRESS), SIZE_ADDRESS)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;

		if(!CheckStringLength(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0), SIZE_PASSWORD)) return false;
 		if(!CheckStringLength(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD1), SIZE_PASSWORD)) return false;

		if(m_optdatelimit > 0)
		{		
			if(m_date1 > m_date2) { m_ctlDate1.SetFocus(); AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OUTOF_AREA)); return false;}
		}

		break;
	case JOB_PROC_DELETE:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return false;
		}
		break;
	case JOB_PROC_BLACKLIST:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return false;
		}

		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			return false;
		}
		break;
	default:
		return false;
		break;
	}
	return true;
}

bool CInfoEmployeDlg::CheckAdminPassword()
{
	/*
	// 기존에는 비번 사용자만 비번 유효성 체크 하였으나 비번 사용자가 아닌 경우에도 비번이 저장 가능하기 때문에 오류가 생김
	// 때문에 비번은 항상 체크하도록 수정함. 2015.04.06 이재우
	m_pwd0.TrimRight();
	if(m_pwd0.GetLength() == 0) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
		GetDlgItem(IDC_ED_PWD0)->SetFocus();
		return false;
	}
	if(m_pwd0 != m_pwd1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
		GetDlgItem(IDC_ED_PWD0)->SetFocus();
		return false;
	}

	return true;
	*/
	
	((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->UpdateData(TRUE);
	if(m_IsPw)
	{
		((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0.TrimRight();
		if(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0.GetLength() == 0) 
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
			((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0)->SetFocus();
			return false;
		}
		if(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0 != ((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd1)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
			((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0)->SetFocus();
			return false;
		}
	}
	else
	{
		((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0.TrimRight();
		if(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0.GetLength() > 0)
		{
			if(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd0 != ((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->m_pwd1)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
				((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0)->SetFocus();
				return false;
			}
		}		
	}
	return true;
	
}

bool CInfoEmployeDlg::CheckAccessMeasure()
{
	// 인증 수단 체크 ==> 지문사용자가 아니면 지문 정보 지워버리자(유사지문 체크시 문제가됨)

// 	switch(m_accesstype)
// 	{
// 	case 0:		// 지문
// 		if(m_curFIR.TextFIR == NULL) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		break;
// 	case 1:		// 지문카드(카드 시리얼번호는 카드 발급때 읽어서 추가함
// 		if(m_curFIR.TextFIR == NULL) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		break;
// 	case 2:		// 비밀번호
// 		if(m_pwd0.GetLength() == 0) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		// 지문 정보 초기화
// 		SAFE_DELETE(m_curFIR.TextFIR);
// 		break;
// 	case 3:		// 카드
// 		if(m_lcCardNum.GetItemCount() == 0) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		// 지문 정보 초기화
// 		SAFE_DELETE(m_curFIR.TextFIR);
// 		break;
// 	case 4:		// 카드 or 지문
// 		if((m_lcCardNum.GetItemCount() == 0) && (m_curFIR.TextFIR == NULL)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		break;
// 	case 5:		// 카드 and 지문
// 		if((m_lcCardNum.GetItemCount() == 0) || (m_curFIR.TextFIR == NULL)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		break;
// 	case 6:		// 카드 or 비번
// 		if((m_lcCardNum.GetItemCount() == 0) && (m_pwd0.GetLength() == 0)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		// 지문 정보 초기화
// 		SAFE_DELETE(m_curFIR.TextFIR);
// 		break;
// 	case 7:		// 카드 and 비번
// 		if((m_lcCardNum.GetItemCount() == 0) || (m_pwd0.GetLength() == 0)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		// 지문 정보 초기화
// 		SAFE_DELETE(m_curFIR.TextFIR);
// 		break;
// 	case 8:		// (ID or 카드) and 지문
// 		if(m_curFIR.TextFIR == NULL) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		break;
// 	case 9:		// (ID or 카드) and 비번
// 		if(m_pwd0.GetLength() == 0) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		// 지문 정보 초기화
// 		SAFE_DELETE(m_curFIR.TextFIR);
// 		break;
// 	case 10:	// 지문 and 비번
// 		if((m_curFIR.TextFIR == NULL) || (m_pwd0.GetLength() == 0)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		break;
// 	case 11:	// 지문 or 비번
// 		if((m_curFIR.TextFIR == NULL) && (m_pwd0.GetLength() == 0)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		break;
// 	case 12:	// 카드 and 비번 and 지문
// 		if((m_lcCardNum.GetItemCount() == 0) || (m_pwd0.GetLength() == 0) || (m_curFIR.TextFIR == NULL)) 
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
// 		if(m_pwd0 != m_pwd1)
// 		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
// 		break;
// 	}
	return true;
}


void CInfoEmployeDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	DisplayPicture();
}


void CInfoEmployeDlg::EnableAccessMeasure()
{
	UpdateData(TRUE);

	EnableFP(m_IsFp);
	if(m_IsFpCard)
	{
		EnableFP(m_IsFpCard);
	}	
	EnableCard(m_IsCard);
	EnablePW(m_IsPw);
//	EnableFace(m_IsFace);
	EnableMobileKey(m_IsMobileKey);


// 	switch(m_accesstype)
// 	{
// 		case 0: // FP
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(FALSE);
// 			break;
// 		case 1: // FpCard
// 			EnableFP(TRUE);			// 지문카드 2006.12.14
// 			EnablePW(FALSE);
// 			EnableCard(FALSE);
// 			break;
// 		case 2: // PW
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(FALSE);
// 			break;
// 		case 3: // Card
// 			EnableFP(FALSE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 4: // Card or FP
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 5: // Card and FP
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			m_identify = FALSE;
// 			::EnableWindow(GetDlgItem(IDC_CH_IDENTIFY)->m_hWnd, FALSE);
// 			UpdateData(FALSE);
// 			break;
// 		case 6: // Card or PW
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
// 			break;
// 		case 7: // Card and PW
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
// 			break;
// 		case 8: // (ID and FP) or (Card and FP)
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			m_identify = FALSE;
// 			::EnableWindow(GetDlgItem(IDC_CH_IDENTIFY)->m_hWnd, FALSE);
// 			UpdateData(FALSE);
// 			break;
// 		case 9: // (ID and PW) or (Card and PW)
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
// 			break;
// 		case 10:
// 		case 11:
// 			EnableFP(TRUE);
// 			EnablePW(TRUE);
// 			EnableCard(FALSE);
// 			break;
// 		case 12:
// 			EnableFP(TRUE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
// 			break;
// 
// 		//FA 인증 방식 추가 : hwang(20150601)
// 		case 13:	//FA
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(FALSE);
// 			break;
// 		case 14:	//FA or PW
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(FALSE);
// 			break;
// 		case 15:	//Card or FA
// 			EnableFP(FALSE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 16:	//FP or FA
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(FALSE);
// 			break;
// 		case 17:	//Card or FP or FA
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 18:	//Card & FA
// 			EnableFP(FALSE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 19:	//(ID or Card) and FA
// 			EnableFP(FALSE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 20:	//FP & FA
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(FALSE);
// 			break;
// 		case 21:	//FA & PW
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(FALSE);
// 			break;
// 		case 22:	//Card & FP & FA
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(TRUE);
// 			break;
// 		case 23:	//Card & FA & PW
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
// 			break;
// 		case 24:	//FP & FA & PW
// 			EnableFP(TRUE);
// 			EnablePW(TRUE);
// 			EnableCard(FALSE);
// 			break;
// 		case 25:	//Card & FP & FA & PW
// 			EnableFP(TRUE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
// 			break;
// 
// 	}
}


void CInfoEmployeDlg::EnableFP(BOOL bFlag)
{
	::EnableWindow(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDlgItem(IDC_BT_FPINPUT)->m_hWnd, bFlag);	
	::EnableWindow(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDlgItem(IDC_BT_FPDELETE)->m_hWnd, bFlag);	
	::EnableWindow(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDlgItem(IDC_BTN_DURESS)->m_hWnd, bFlag);	
	::EnableWindow(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDlgItem(IDC_CH_IDENTIFY)->m_hWnd, bFlag);	
	::EnableWindow(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDlgItem(IDC_CB_VERIFYLEVEL)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->GetDlgItem(IDC_CB_REGISTLEVEL)->m_hWnd, bFlag);
	CheckPWORCount();
}

void CInfoEmployeDlg::EnablePW(BOOL bFlag)
{
	::EnableWindow(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD1)->m_hWnd, bFlag);
	CheckPWORCount();
}

void CInfoEmployeDlg::EnableCard(BOOL bFlag)
{
	::EnableWindow(((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->GetDlgItem(IDC_ED_CARDNUM)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->GetDlgItem(IDC_LC_CARDNUM)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->GetDlgItem(IDC_BT_CARD_READ)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->GetDlgItem(IDC_BT_CARD_INSERT)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->GetDlgItem(IDC_BT_CARD_DELETE)->m_hWnd, bFlag);
	CheckPWORCount();
}

void CInfoEmployeDlg::EnableFace(BOOL bFlag)
{
	::EnableWindow(((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->GetDlgItem(IDC_CH_FACE_IDENTIFY)->m_hWnd, bFlag);	
	::EnableWindow(((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->GetDlgItem(IDC_BT_FACE_REG)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->GetDlgItem(IDC_BT_FACE_ADD)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->GetDlgItem(IDC_BT_FACE_DELETE)->m_hWnd, bFlag);
	CheckPWORCount();
}

void CInfoEmployeDlg::EnableMobileKey(BOOL bFlag)
{
	::EnableWindow(((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_RD_ONCE)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_RD_PERIOD)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_DATETIMEPICKER1)->m_hWnd, bFlag);
//	::EnableWindow(((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_DATETIMEPICKER2)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_ED_COUNTRY_CODE)->m_hWnd, bFlag);
	::EnableWindow(((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_ED_MOBILE_PHONE)->m_hWnd, bFlag);
	CheckPWORCount();
}

HBRUSH CInfoEmployeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CInfoEmployeDlg::OnBtCapture() 
{
	CUSBCameraDlg dlg;
	dlg.DoModal();
   
	if(dlg.m_is_cam)
	{
		char   *p = NULL;
		int    n = 0;
		FCImageProperty   prop;
		FCOXOHelper::LoadFileToBuffer ("c:\\IMGTemp001.jpg", p, n) ;
		m_img.Load((BYTE*)p, n, IMG_JPG, &prop) ;
		delete[] p ;
   
		int imgX, imgY;
		imgX = 320; imgY = 240; // 기본 사이즈 ==> 320 * 240 (4:3)

		int nX, nY, nGab;
		nX = m_img.Width();
		nY = m_img.Height();

		if(nX * imgY > nY * imgX) // 가로가 더 큼 ==> 가로기준
		{
			nGab = (nY * imgX) / nX;
			m_img.Stretch_Smooth(imgX, nGab);
		}
		else // 세로가 더큼 ==> 세로 기준
		{
			nGab = (nX * imgY) / nY;
			m_img.Stretch_Smooth(nGab, imgY);
		}

		m_img.Save("c:\\IMGTemp001.jpg");
		m_img.Destroy();

		FCOXOHelper::LoadFileToBuffer ("c:\\IMGTemp001.jpg", m_pRegPictureData, m_nRegPictureLen) ;
		// 이미지 최대사이트(7K)이하로 계속 짜름(20%씩 줄임)
		while(m_nRegPictureLen > SIZE_PICTURE)
		{
			m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);

			imgX = imgX * 0.8;
			imgY = imgY * 0.8;
			
			nX = m_img.Width();
			nY = m_img.Height();

			if(nX * imgY > nY * imgX) // 가로비율이 큼
			{
				nGab = (nY * imgX) / nX;
				m_img.Stretch_Smooth(imgX, nGab);
			}
			else // 세로비율이 큼
			{
				nGab = (nX * imgY) / nY;
				m_img.Stretch_Smooth(nGab, imgY);
			}

			m_img.Save("c:\\IMGTemp001.jpg");
			m_img.Destroy();
			
			FCOXOHelper::LoadFileToBuffer ("c:\\IMGTemp001.jpg", m_pRegPictureData, m_nRegPictureLen);
		}
		m_img.Load ((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG) ;
		DisplayPicture();
	}
}

void CInfoEmployeDlg::OnBtRegPicture() 
{
	CString	 path;
	CFileDialog dlg( TRUE, "PICTURE", "*.jpg",
					 OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
					 "jpg files (*.jpg)|*.jpg|bmp files (*.bmp)|*.bmp|All Files (*.*)|*.*||",
					 this ) ;

	if (dlg.DoModal() == IDOK)
	{
		path = dlg.GetPathName();

		m_img.Destroy();
		// Load image into memory
		char	*p = NULL;
		int		n = 0 ;
		FCOXOHelper::LoadFileToBuffer (path, p, n) ;
		m_img.Load ((BYTE*)p, n, IMG_JPG) ;
		delete[] p;
		
		int imgX, imgY;
		imgX = 320; imgY = 240; // 기본 사이즈 ==> 320 * 240 (4:3)
		
		int nX, nY, nGab;
		nX = m_img.Width();
		nY = m_img.Height();

		if(nX * imgY > nY * imgX) // 가로비율이 큼 ==> 가로 320에 마춤
		{
			nGab = (nY * imgX) / nX;
			m_img.Stretch_Smooth(imgX, nGab);
		}
		else // 세로비율이 큼 ==> 세로 240에 마춤
		{
			nGab = (nX * imgY) / nY;
			m_img.Stretch_Smooth(nGab, imgY);
		}

		m_img.Save("c:\\IMGTemp001.jpg");
		m_img.Destroy();
		
		FCOXOHelper::LoadFileToBuffer ("c:\\IMGTemp001.jpg", m_pRegPictureData, m_nRegPictureLen);

		// 이미지 최대사이트(7K)이하로 계속 짜름(20%씩 줄임)
		while(m_nRegPictureLen > SIZE_PICTURE)
		{
			m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);

			imgX = imgX * 0.8;
			imgY = imgY * 0.8;
			
			nX = m_img.Width();
			nY = m_img.Height();

			if(nX * imgY > nY * imgX) // 가로비율이 큼
			{
				nGab = (nY * imgX) / nX;
				m_img.Stretch_Smooth(imgX, nGab);
			}
			else // 세로비율이 큼
			{
				nGab = (nX * imgY) / nY;
				m_img.Stretch_Smooth(nGab, imgY);
			}

			m_img.Save("c:\\IMGTemp001.jpg");
			m_img.Destroy();
			
			FCOXOHelper::LoadFileToBuffer ("c:\\IMGTemp001.jpg", m_pRegPictureData, m_nRegPictureLen);
		}

		m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);
		DisplayPicture();
	}
}

void CInfoEmployeDlg::OnBtDelPicture() 
{
	SAFE_DELETE(m_pRegPictureData);
	m_nRegPictureLen = 0;
	m_img.Destroy();
	DisplayPicture();
}

void CInfoEmployeDlg::DisplayPicture()
{
	RECT rect;	
	HDC  hDC;     	
	hDC = ::GetDC(m_ctlPicture.m_hWnd);

	::GetClientRect(m_ctlPicture.m_hWnd, &rect);
	// 테두리 보존
	rect.top += 1;
	rect.left += 1;
	rect.right -= 1;
	rect.bottom -= 1;

	CBrush brush;
	CBrush* pOldBrush;
	brush.CreateSolidBrush(RGB (255,255,255));
	pOldBrush = (CBrush*) SelectObject (hDC, &brush);
	FillRect(hDC, &rect, brush);
	SelectObject (hDC, pOldBrush);
	brush.DeleteObject();

	FCWin32::DrawImageAspect (m_img, hDC, rect);
	::ReleaseDC(m_ctlPicture.m_hWnd, hDC);
}

void CInfoEmployeDlg::OnSelchangeCbOptDateLimit() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_optdatelimit == 0)
	{
		::EnableWindow(GetDlgItem(IDC_DT_DATE1)->m_hWnd, FALSE);
		::EnableWindow(GetDlgItem(IDC_DT_DATE2)->m_hWnd, FALSE);
	}
	else
	{
		::EnableWindow(GetDlgItem(IDC_DT_DATE1)->m_hWnd, TRUE);
		::EnableWindow(GetDlgItem(IDC_DT_DATE2)->m_hWnd, TRUE);
	}
}

void CInfoEmployeDlg::OnSelchangeCbAuthority() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if(m_authority.Mid(0,4) != NONE_DEFINED) // 관리자 ==> 비밀번호 입력
	{
		::EnableWindow(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD0)->m_hWnd, TRUE);
		::EnableWindow(((CAccessTypeTab_PW *)m_tabCtrl.m_tabPages[TABIDX_PW])->GetDlgItem(IDC_ED_PWD1)->m_hWnd, TRUE);
	}
	EnableAdminRestrict();

	UpdateData(FALSE);	
}

void CInfoEmployeDlg::OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
//		m_CardNum = m_lcCardNum.GetItemText(iItem, 0);
		UpdateData(FALSE);
	}
	*pResult = 0;
}

bool CInfoEmployeDlg::RequestBlankID()
{
	if(!theApp.pSocket) return false;

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_REQUEST_BLANKID;
	bh.ClientID = sc.cid;
	bh.Param1 = 0; // 사용자 ID 요청
	bh.Param2 = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);
	return true;
}

long CInfoEmployeDlg::GetBlankID()
{
	CString	str;
	long	len;
	long	blankID = 1;
	long	regID;

	str.Format("order by L_ID");

	BYTE retVal = theApp.udb.dbFetchRead("tUser", 1, str,
					"L_ID", COL_LONG, &regID, sizeof regID, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(regID != blankID) break;
			blankID++;
			if(blankID == sc.minVid) blankID = sc.maxVid+1; //주석되어있었음
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	if(blankID > MAX_USERIDNUM) blankID = 0;
	return blankID;
}

long CInfoEmployeDlg::GetLastID(long* userTotalCount)
{
	CString	str;
	long	len;
	long	lastID;
	long	uID;
	long	totalCount=0;

	BYTE retVal = theApp.udb.dbFetchRead("tUser", 1, str,
					"L_ID", COL_LONG, &uID, sizeof uID, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			lastID=uID;
			totalCount++;
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	*userTotalCount=totalCount;

	return lastID;
}



void CInfoEmployeDlg::OnChangeEdId() 
{
	UpdateData(TRUE);
	if(sc.uniquetype == 1) m_unique = m_id;
	UpdateData(FALSE);
}


void CInfoEmployeDlg::OnBtProcess() 
{
	if(procType == JOB_PROC_INSERT) //사원 추가
	{
		if(sc.logon.auth.regEmploye == 0)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
			return;
		}
		if(OnBtRegist() == true)
			InitializeData();
		
	}
	else if(procType == JOB_PROC_MODIFY) // 사원 수정
	{
		if(sc.logon.auth.modEmploye == 0)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
			return;
		}
		if(OnBtModify()) EndDialog(0);
	}
	m_bInitRemotePwd = false;
}

bool CInfoEmployeDlg::OnBtRegist() 
{
	if(UpdateData(TRUE) == FALSE) return FALSE;

	COleDateTime dtCurrent = COleDateTime::GetCurrentTime();
	char szPwdUpdateDate[15]; long l_szPwdUpdateDate = 0;
	char szMustChangePassword[2]={0,};
	char szAction[2]; long l_szAction=0;
	long len=4;

	l_szPwdUpdateDate = sprintf(szPwdUpdateDate, "%04d%02d%02d%02d%02d%02d", dtCurrent.GetYear(), dtCurrent.GetMonth(), dtCurrent.GetDay(),
		dtCurrent.GetHour(), dtCurrent.GetMinute(), dtCurrent.GetSecond());

	if(!CheckNecessaryField()) return false;
	if(!CheckValidInput(JOB_PROC_INSERT)) return false;
	if(!CheckAdminPassword()) return false;
//	if(!CheckAccessMeasure()) return false;
	if(!((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->CheckDuplicateCardNumber(m_id)) return false;
	if(!CheckRemotePassword()) return false;
	// 추가시는 무조건 지문 등록 갯수 체크함
	if(!((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->CheckFillFingerPrint()) return false;

#if 1	//인증수단 확장
	if(!CheckPWORCount())	return false;	
#endif

//	int index = 15001;
//aaaa:

	int i = 0;
	int iCount = 0;
	
	d_id = atol(m_id); l_id = 4;

//	d_id = index;
	
	BYTE	retVal;
	retVal = DBRecordGetNameWithId("tUser", d_id, d_name, sizeof d_name);
	if(retVal == RSP_OK) // Exist Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_IDDUPLICATE));
		return false;
	}
	else if(retVal == RSP_NODATA) // None Record
	{
		if(m_unique.GetLength() > 0)
		{
			retVal = DBRecordGetNameWithUnique("tUser", m_unique.GetBuffer(0), d_name, sizeof d_name);
			if(retVal == RSP_OK)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_UNIQUEIDDUPLICATE));
				return false;
			}
		}

		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

		GetDataFromView();

		
		if(m_IsMobileKey == TRUE && d_nowissue == 1)
		{
			if(strlen(d_countrycode) <= 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_COUNTRY_CODE));
				((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_ED_COUNTRY_CODE)->SetFocus();
				return false;
			}
			if(strlen(d_mobilephone) <= 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PHONE_NUMBER));
				((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_ED_MOBILE_PHONE)->SetFocus();
				return false;		
			}
			
			//모바일키 핸드폰 번호 중복체크
			long d_count = 0;		long l_count = 0;
			CString strQ;
			strQ.Format("On (a.L_ID = b.L_UID) where a.L_ID <> %d and b.C_MobilePhone = '%s'", d_id, d_mobilephone);
			retVal = theApp.udb.dbRecordRead("tUser a left outer join iUserMobileKey b", 1, strQ,
				"COUNT(1)", COL_LONG, &d_count, sizeof(LONG), &l_count);
			if(d_count > 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DUPLICATE_PHONE_NUMBER));
				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				return false;
			}

// 			//카드데이터랑 모바일키 데이터는 같이 등록할 수 없음
// 			strQ.Format("where L_UID = %d", atoi(m_id));
// 			retVal = theApp.udb.dbRecordRead("iUserCard", 1, strQ,
// 				"COUNT(1)", COL_LONG, &d_count, sizeof(LONG), &l_count);
// 			if(d_count > 0)
// 			{
// 				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_REMOVE_CARDDATA));
// 				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 				return false;
// 			}
		}

		
//		d_id = index;
		//		m_unique.Format("%04d", index);
		
		bool bResult = true;

//		if(d_accesstype == 1) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
		if(m_IsFpCard == 1) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
		{
 			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD0), MB_YESNO) == IDYES)
			{
				CreateCardData();
			}
		}
#ifdef _CRYPTO
		if(l_remotepwd > 0 && l_remotepwd != 64) // 입력한 비밀번호 ==> 암호화
		{
//			BYTE	cryptopwd[32]={0,};
//			sha256_execute((BYTE*)d_remotepwd, l_remotepwd, cryptopwd);
//			memset(d_remotepwd, 0x00, sizeof(d_remotepwd));
//			HexToStr((BYTE*)d_remotepwd, cryptopwd, 32);
//			l_remotepwd = strlen(d_remotepwd);
			l_remotepwd = toSHA256(d_remotepwd, d_remotepwd, sizeof(d_remotepwd));
		}
#endif

		// 사용자 정보 등록

		retVal = theApp.udb.dbRecordWrite("tUser", 35,	
					"L_AuthValue", COL_LONG, &d_AuthValue, l_AuthValue,
					"L_VOIPUsed", COL_LONG, &d_voipused, sizeof(LONG),
					"L_DoorOpen", COL_LONG, &d_dooropen, sizeof(LONG),
					"L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(LONG),
					"L_EnableMeta1", COL_LONG, &d_enablemeta1, sizeof(LONG),
					"L_RingCount1", COL_LONG, &d_ringcount1, sizeof(LONG),
					"C_LoginID1", COL_VCHAR, d_loginid1, strlen(d_loginid1),
					"C_SipAddr1", COL_VCHAR, d_sipaddr1, strlen(d_sipaddr1),
					"L_EnableMeta2", COL_LONG, &d_enablemeta2, sizeof(LONG),
					"L_RingCount2", COL_LONG, &d_ringcount2, sizeof(LONG),
					"C_LoginID2", COL_VCHAR, d_loginid2, strlen(d_loginid2),
					"C_SipAddr2", COL_VCHAR, d_sipaddr2, strlen(d_sipaddr2),
					"L_ID", COL_LONG, &d_id, l_id,
					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"L_Type", COL_LONG, &d_type, l_type,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, l_datelimit,					
					"C_Password", COL_VCHAR, d_password, l_password,
		 			"L_Identify", COL_LONG, &d_identify, l_identify,
					"L_VerifyLevel", COL_LONG, &d_verifylevel, l_verifylevel,
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
					"C_UserMessage", COL_VCHAR, d_usermsg, l_usermsg,
					"L_Blacklist", COL_LONG, &d_blacklist, l_blacklist,
#ifdef _CRYPTO
					"P_RemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
#else
					"C_RemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
#endif
					"L_LogonLocked", COL_LONG, &d_logonlocked, l_logonlocked,
					"C_UdatePassword", COL_CHAR, szPwdUpdateDate, l_szPwdUpdateDate, 
					"C_Notice", COL_VCHAR, d_notice, l_notice,
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, l_exceptpassback,
					"L_Partition", COL_LONG, &d_Partition, l_Partition,
					"L_FaceIdentify", COL_LONG, &d_Face1toN, l_Face1toN,
					"B_DuressFinger", COL_LVBINARY, d_duressfinger, l_duressfinger);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tUser] Fail to Regist Employe");
			bResult = false;
			goto labelProcStop;
		}

		l_szAction = sprintf(szAction, "N");
		retVal = theApp.udb.dbRecordWrite("tPasswdHistory", 5,
					"L_UID", COL_LONG, &d_id, l_id,
					"C_NewRemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
					"C_Action", COL_CHAR, szAction, l_szAction,
					"L_AdminID", COL_LONG, &sc.logon.uid, len,
					"C_UDateTime", COL_CHAR, szPwdUpdateDate, l_szPwdUpdateDate);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tPasswdHistory] Fail to Regist Password History");
			bResult = false;
			goto labelProcStop;
		}
		
		/*
		CHANGED_USERDATA_PROPERTY_1 up1;
		memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
		up1.finger = m_ChangedFinger;
		up1.rfid = m_ChangedRFID;
		BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
		*/
		// 사원정보 등록

// 		if(d_mobile_keytype == 0)
// 		{
// 			m_dtStart = COleDateTime::GetCurrentTime();
// 			m_dtEnd = COleDateTime::GetCurrentTime();
// 		}
// 		else
// 		{
// 			m_dtcStart.GetTime(m_dtStart);
// 			m_dtcEnd.GetTime(m_dtEnd);
// 		}
// 
// 		strcpy(d_mobilephone , m_mobilephone);
// 		strcpy(d_countrycode , m_countrycode);
// 		sprintf(d_startdate, "%04d%02d%02d", m_dtStart.GetYear(), m_dtStart.GetMonth(), m_dtStart.GetDay());
// 		sprintf(d_enddate, "%04d%02d%02d", m_dtEnd.GetYear(), m_dtEnd.GetMonth(), m_dtEnd.GetDay());

		retVal = theApp.udb.dbRecordWrite("tEmploye", 12,	
					"L_UID", COL_LONG, &d_id, l_id,
					"C_Office", COL_VCHAR, d_office, l_office,
					"C_Post", COL_VCHAR, d_post, l_post,
					"C_Staff", COL_VCHAR, d_staff, l_staff,
					"C_Authority", COL_CHAR, d_authority, l_authority,
					"C_Work", COL_CHAR, d_work, l_work,
					"C_Meal", COL_CHAR, d_meal, l_meal,
					"C_Money", COL_CHAR, d_money, l_money,
					"C_Phone", COL_VCHAR, d_phone, l_phone,
					"C_Email", COL_VCHAR, d_email, l_email,
					"C_Address", COL_VCHAR, d_address, l_address,
					"C_Remark", COL_VCHAR, d_remark, l_remark
					);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tEmploye] Fail to Regist Employe");
			bResult = false;
			goto labelProcStop;
		}
		

		// 카드 정보 수정(리스트에서 직접 처리함.) ==> 삭제 후 재입력
		if( !((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->ModifyCardInfo(d_id) )
		{
			goto labelProcStop;
		}
// 		// 카드 정보 등록(리스트에서 직접 처리함.)
// 		iCount = m_lcCardNum.GetItemCount();
// 		for(i=0; i<iCount; i++)
// 		{
// 			l_cardnum = m_lcCardNum.GetItemText(i, 0, d_cardnum, sizeof d_cardnum);
// 			
// //			l_cardnum = sprintf(d_cardnum, "%08d", index);
// 
// 			retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
// 				"C_CardNum", COL_VCHAR, d_cardnum, l_cardnum,
// 				"L_UID", COL_LONG, &d_id, l_id);
// 			if(retVal != RSP_OK)
// 			{
// 				theApp.udb.ErrorMessage("[W:iUserCard] Fail to Regist Employe");
// 				bResult = false;
// 				goto labelProcStop;
// 			}
// 		}

// 		// 지문 정보 등록
// 		if(l_textfir)
// 		{
// 			retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
// 						"L_UID", COL_LONG, &d_id, l_id,
// 						"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
// 						"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
// 			if(retVal != RSP_OK)
// 			{
// 				theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Employe");
// 				bResult = false;
// 				goto labelProcStop;
// 			}
// 
// 		}

		if( ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->l_textfir )
		{
 			retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
 						"L_UID", COL_LONG, &d_id, l_id,
			 			"L_IsWideChar", COL_LONG, &((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->d_iswidechar, ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->l_iswidechar,
			 			"B_TextFIR", COL_LVBINARY, ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->d_textfir, ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->l_textfir);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Employe");
				bResult = false;
				goto labelProcStop;
 			}
		}		
		
		// 사진 정보 등록
		if(l_picture)
		{
			retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
						"L_UID", COL_LONG, &d_id, l_id,
						"B_Picture", COL_LVBINARY, d_picture, l_picture);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserPicture] Fail to Regist Employe");
				bResult = false;
				goto labelProcStop;
			}
		}



		// 얼굴 정보 등록
		if( ((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->l_faceA > 0 )
		{
			((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->SaveFace(d_id);			
		}

		//모바일키 정보
		if(m_IsMobileKey == TRUE && strlen(d_mobilephone) > 0 && strlen(d_keyno) <= 0)
		{
			CString strQ;
			strQ.Format("where L_UID = %d", d_id);
			retVal = theApp.udb.dbRecordDelete("iUserMobileKey", strQ);
			
			retVal = theApp.udb.dbRecordWrite("iUserMobileKey", 6,
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
				"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode),
				"L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG),
				"C_ImkeyPeriod", COL_CHAR, d_imkeyperiod, strlen(d_imkeyperiod),
				"L_NowIssue", COL_LONG, &d_nowissue, sizeof(LONG));
		}
		
		
#ifdef _EXT_CONTROLLER	
		// 외부 컨트롤 연동 (사용자 추가)
		bResult=ProcessUserRecordToExternalControl(d_id, atol(d_post));
#endif
		
		// 권한 제한 정보 등록(삭제후 재등록)
		if(sc.adminRestrict == 1)
		{
			CString	strQ;
			strQ.Format("delete from iAdminRestrict where l_uid = %d", d_id);
			retVal = theApp.udb.dbExecuteQuery(strQ);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iAdminRestrict] Fail to Regist Employe.!!!");
				bResult = false;
				goto labelProcStop;
			}

			char d_code[MAX_CODE_SIZE+1]; long l_code;
			stCodeName *pCN = NULL;
			POSITION	pos;
			for(pos=lstUseAG.GetHeadPosition(); pos != NULL; )
			{
				pCN = (stCodeName*)lstUseAG.GetAt(pos);
				if(pCN)
				{
					l_code = sprintf(d_code, "%s", pCN->code);
					retVal = theApp.udb.dbRecordWrite("iAdminRestrict", 2,
								"L_UID", COL_LONG, &d_id, sizeof(LONG),
								"C_AccessGroup", COL_VCHAR, d_code, l_code);
					if(retVal != RSP_OK)
					{
						theApp.udb.ErrorMessage("[W:iAdminRestrict] Fail to Regist Employe.!!!");
						bResult = false;
						goto labelProcStop;
					}
				}
				lstUseAG.GetNext(pos);
			}

		}

labelProcStop:
		if(bResult) // All Process OK
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, Val2Str(d_id, sc.uidCipher));
			theApp.udb.dbExecuteTransact(SQL_COMMIT);
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			// 리스트에 추가
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InsertViewItemWithID(d_id);
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_ChangedFinger;
			up1.rfid = ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_ChangedRFID;
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
			((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_ChangedFinger = FALSE;
			((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_ChangedRFID = FALSE;
			InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, d_accessgroup, d_office);
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
		}
		else
		{
			theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		}
		
		return bResult;
	}
	else // Error
	{
		theApp.udb.ErrorMessage("[R:tUser] Fail to Regist Employe");
		return false;
	}
}

BOOL CInfoEmployeDlg::CreateCardData() 
{
	// 지문 카드 정보 얻기
	// 기존 설정된 지문카드 레이아웃 정보 리스트 디스플레이
	BYTE retVal = theApp.udb.dbRecordRead("iCardInfo", 5, "",
			"L_CardSize", COL_LONG, &d_cardsize, sizeof LONG, &l_cardsize,
			"L_CardType", COL_LONG, &d_cardtype, sizeof LONG, &l_cardtype,
			"L_ReadType", COL_LONG, &d_readtype, sizeof LONG, &l_readtype,
			"L_TemplateSize", COL_LONG, &d_templatesize, sizeof LONG, &l_templatesize,
			"L_TemplateCount", COL_LONG, &d_templatecount, sizeof LONG, &l_templatecount);
	if(retVal == RSP_ERROR) // Error
	{
		theApp.udb.ErrorMessage("[R:iFpCardLayout] Fail to Get CardInfo");
		return false;
	}

	if(d_cardtype != 1)  // 지문카드 아님
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_FPCARDLAYOUT));
		return false;
	}

	FpCard_Header	ud;
	memset(&ud, 0x00, sizeof FpCard_Header);
	ud.UserID = d_id;							// 사용자 ID
	ud.AuthType	= 0x00;							// 인증 타입 : 일단 지문사용자로 한정
	memcpy(ud.AccessGroup, d_accessgroup, 4);	// 출입권한에 대한 그룹
	memcpy(ud.Password, d_password, SIZE_PASSWORD);			// 비밀번호(미사용시 0x00)
	ud.TemplateSize = d_templatesize;			// 지문 데이터 크기(256, 320, 400, 800)
	ud.TemplateCount = d_templatecount;			// 저장된 지문 개수
	ud.OptDateLimit[0] = d_optdatelimit;
	ConvertDateLimit(ud.StartDate, (BYTE*)&d_datelimit[0]);
	ConvertDateLimit(ud.EndDate, (BYTE*)&d_datelimit[8]);

	CIssueCardDlg dlg;
	dlg.d_cardsize = d_cardsize;
	dlg.d_cardtype = d_cardtype;
	dlg.pUD = &ud;
	dlg.pFIR = &((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_curFIR;
	if(dlg.DoModal())
	{
		((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_CardNum = dlg.CardSerial;	// 발급된 카드번호 ==> Card List에 추가
		((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->l_cardnum = sprintf(((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->d_cardnum, "%s", ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_CardNum.GetBuffer(0));
		LVFINDINFO	lvfi;
		lvfi.flags = LVFI_STRING;
		lvfi.psz = ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_CardNum.GetBuffer(0);
		int iItem = ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_lcCardNum.FindItem(&lvfi);
		if(iItem == -1) // Exist
			((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_lcCardNum.InsertItem(0, ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->d_cardnum);
		UpdateData(FALSE);
	}
	return 0;
}


void CInfoEmployeDlg::OnBtModifystatus() 
{
	// TODO: Add your control notification handler code here
	BYTE	retVal;
	CString str;

	UpdateData(TRUE);
	l_passbackstatus = sprintf(d_passbackstatus, m_passbackstatus.Mid(0,4));

	str.Format("where L_Id = %d", d_id);
	retVal = theApp.udb.dbRecordUpdate("tUser", 1, str,
				"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tUser] Fail to Modify Locatoin");
		return;
	}

/*
	DWORD dwLen;
	char d_passbackstatus1[5]={0};
	DWORD dwError = theApp.udb.dbRecordRead("tUser", 1, str,
		"C_PassbackStatus", COL_CHAR, d_passbackstatus1, sizeof d_passbackstatus, &dwLen);
*/

	CHANGED_USERDATA_PROPERTY_1 up1;
	memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
	up1.finger = ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_ChangedFinger;
	up1.rfid = ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_ChangedRFID;

	BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, &up1, 0);
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
}

void CInfoEmployeDlg::OnSelchangeCbRegistlevel() 
{
	// TODO: Add your control notification handler code here
// 	UpdateData(TRUE);
// 	
// 	g_InitInfo0.SecurityLevelForEnroll = atoi(m_registLevel);
// 	UCBioAPI_RETURN err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
// 	if (err != UCBioAPIERROR_NONE) 
// 	{
// 		BSPErrorMsg(_T("Failed to set init information!"), err);
// 	}
	
}

// void CInfoEmployeDlg::OnChIdentify() 
// {
// 	// TODO: Add your control notification handler code here
// //	m_ChangedFinger = TRUE;
// }

void CInfoEmployeDlg::OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_date1 > m_date2) m_date2 = m_date1;
	UpdateData(FALSE);
	*pResult = 0;
}

bool CInfoEmployeDlg::OnBtModify()
{
	COleDateTime dtCurrent = COleDateTime::GetCurrentTime();
	char szPwdUpdateDate[15]; long l_szPwdUpdateDate = 0;
	char szMustChangePassword[2];
	char szAction[2]; long l_szAction=0;
	long len=4;
	long nWrongCount = 0, nLogonLocked = 1;

	l_szPwdUpdateDate = sprintf(szPwdUpdateDate, "%04d%02d%02d%02d%02d%02d", dtCurrent.GetYear(), dtCurrent.GetMonth(), dtCurrent.GetDay(),
		dtCurrent.GetHour(), dtCurrent.GetMinute(), dtCurrent.GetSecond());

	// 관련 정보들 삭제후 재입력 프로세서 처리
	if(UpdateData(TRUE) == FALSE) return FALSE;

	if(m_authority == "") // 상위 관리자라서 관리권한이 뜨지 않음
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return false;
	}

	if(!CheckNecessaryField()) return false;
	if(!CheckValidInput(JOB_PROC_MODIFY)) return false;
	if(!CheckAdminPassword()) return false;
//	if(!CheckAccessMeasure()) return false;
	if(!((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->CheckDuplicateCardNumber(m_id)) return false;
	if(!CheckRemotePassword()) return false;
	// 수정시는 지문 변경 있을때만 지문갯수 체크함 ==> 다른정보 변경은 통과
	if(((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_ChangedFinger)
	{
		if(!((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->CheckFillFingerPrint()) return false;
	}

#if 1	//인증수단 확장
	if(!CheckPWORCount())	return false;	
#endif

	int i = 0;
	int iCount = 0;
	int UserID = 0;
	int UserIDLen = 0;

	d_id = atol(m_id); l_id = 4;

	CString	str;
	BYTE	retVal;
	retVal = DBRecordGetNameWithId("tUser", d_id, d_name, sizeof d_name);
	if(retVal == RSP_NODATA) // None Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
		return false;
	}
	else if(retVal == RSP_OK) // Exist Record
	{
		if(m_unique.GetLength() > 0)
		{
			str.Format("where L_ID <> %d", d_id);
			retVal = DBRecordGetNameWithUnique("tUser", m_unique.GetBuffer(0), d_name, sizeof d_name, str.GetBuffer(0));
			if(retVal == RSP_OK)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_UNIQUEIDDUPLICATE));
				return false;
			}
		}

		// Old Passer Delete
		DBAddCommandDeleteUser(atoi(m_id));
		GetDataFromView();
		bool bResult = true;
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[SetTransact] Fail to Modify Employe");
			return false;
		}

		//모바일키 핸드폰 번호 중복체크
		if(m_IsMobileKey == TRUE)
		{
			if(strlen(d_countrycode) <= 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_COUNTRY_CODE));
				((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_ED_COUNTRY_CODE)->SetFocus();
				return false;
			}
			if(strlen(d_mobilephone) <= 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PHONE_NUMBER));
				((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->GetDlgItem(IDC_ED_MOBILE_PHONE)->SetFocus();
				return false;
			}
			
			long d_count = 0;		long l_count = 0;
			CString strQ;
			strQ.Format("On (a.L_ID = b.L_UID) where a.L_ID <> %d and b.C_MobilePhone = '%s'", d_id, d_mobilephone);
			retVal = theApp.udb.dbRecordRead("tUser a left outer join iUserMobileKey b", 1, strQ,
				"COUNT(1)", COL_LONG, &d_count, sizeof(LONG), &l_count);
			if(d_count > 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DUPLICATE_PHONE_NUMBER));
				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				return false;
			}

// 			//카드데이터랑 모바일키 데이터는 같이 등록할 수 없음
// 			strQ.Format("where L_UID = %d", atoi(m_id));
// 			retVal = theApp.udb.dbRecordRead("iUserCard", 1, strQ,
// 				"COUNT(1)", COL_LONG, &d_count, sizeof(LONG), &l_count);
// 			if(d_count > 0)
// 			{ 
// 				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_REMOVE_CARDDATA));
// 				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 				return false;
// 			}
		}		

		
//		if(d_accesstype == 1) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
		if(m_IsFpCard == 1)// 지문 카드 ==> 지문카드 발급 확인후 서버저장
		{
			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD0), MB_YESNO) == IDYES)
			{
				CreateCardData();
			}
			
		}
#ifdef _CRYPTO
		if(l_remotepwd > 0 && l_remotepwd != 64) // 입력한 비밀번호 ==> 암호화
		{
//			BYTE	cryptopwd[32]={0,};
//			sha256_execute((BYTE*)d_remotepwd, l_remotepwd, cryptopwd);
//			memset(d_remotepwd, 0x00, sizeof(d_remotepwd));
//			HexToStr((BYTE*)d_remotepwd, cryptopwd, 32);
//			l_remotepwd = strlen(d_remotepwd);
			l_remotepwd = toSHA256(d_remotepwd, d_remotepwd, sizeof(d_remotepwd));
		}
#endif

		str.Format("where L_Id = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tUser", 33, str,						
					"L_AuthValue", COL_LONG, &d_AuthValue, l_AuthValue,
					"L_VOIPUsed", COL_LONG, &d_voipused, sizeof(LONG),
					"L_DoorOpen", COL_LONG, &d_dooropen, sizeof(LONG),
					"L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(LONG),
					"L_EnableMeta1", COL_LONG, &d_enablemeta1, sizeof(LONG),
					"L_RingCount1", COL_LONG, &d_ringcount1, sizeof(LONG),
					"C_LoginID1", COL_VCHAR, d_loginid1, strlen(d_loginid1),
					"C_SipAddr1", COL_VCHAR, d_sipaddr1, strlen(d_sipaddr1),
					"L_EnableMeta2", COL_LONG, &d_enablemeta2, sizeof(LONG),
					"L_RingCount2", COL_LONG, &d_ringcount2, sizeof(LONG),
					"C_LoginID2", COL_VCHAR, d_loginid2, strlen(d_loginid2),
					"C_SipAddr2", COL_VCHAR, d_sipaddr2, strlen(d_sipaddr2),
					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"L_Type", COL_LONG, &d_type, l_type,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, l_datelimit,					
					"C_Password", COL_VCHAR, d_password, l_password,
					"L_Identify", COL_LONG, &d_identify, l_identify, 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, l_verifylevel,
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
					"C_UserMessage", COL_VCHAR, d_usermsg, l_usermsg,
					"L_Blacklist", COL_LONG, &d_blacklist, l_blacklist,
#ifdef _CRYPTO
					"P_RemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
#else
					"C_RemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
#endif
					"L_LogonLocked", COL_LONG, &d_logonlocked, l_logonlocked,
					"C_Notice", COL_VCHAR, d_notice, l_notice,
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, l_exceptpassback,
					"L_Partition", COL_LONG, &d_Partition, l_Partition,
					"L_FaceIdentify", COL_LONG, &d_Face1toN, l_Face1toN,
					"B_DuressFinger", COL_LVBINARY, d_duressfinger, l_duressfinger);
		
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tUser] Fail to Modify Employe");
			bResult = false;
			goto labelProcStop;
		}

		if (strcmp(m_szOriginRemotePwd, d_remotepwd) || m_bInitRemotePwd)
		{
			if (m_bInitRemotePwd)
			{
				l_szAction = sprintf(szAction, "I");
				strcpy(szMustChangePassword, "Y");
			}
			else
			{
				l_szAction = sprintf(szAction, "U");
				strcpy(szMustChangePassword, "N");
			}
			retVal = theApp.udb.dbRecordWrite("tPasswdHistory", 6,
						"L_UID", COL_LONG, &d_id, l_id,
#ifdef _CRYPTO
						"P_OldRemotePW", COL_VCHAR, m_szOriginRemotePwd, strlen(m_szOriginRemotePwd),
						"P_NewRemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
#else
						"C_OldRemotePW", COL_VCHAR, m_szOriginRemotePwd, strlen(m_szOriginRemotePwd),
						"C_NewRemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
#endif
						"C_Action", COL_CHAR, szAction, l_szAction,
						"L_AdminID", COL_LONG, &sc.logon.uid, len,
						"C_UDateTime", COL_CHAR, szPwdUpdateDate, l_szPwdUpdateDate);

			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:tPasswdHistory] Fail to Regist Password History");
				bResult = false;
				goto labelProcStop;
			}

			str.Format("where L_Id = %d", d_id);
			if (m_bInitRemotePwd)
			{

				nLogonLocked = 0;
				theApp.udb.dbRecordUpdate("tUser", 4, str,
							"C_UdatePassword", COL_CHAR, szPwdUpdateDate, l_szPwdUpdateDate,
							"C_MustChgPwd", COL_CHAR, szMustChangePassword, strlen(szMustChangePassword),
							"L_WrongCount", COL_LONG, &nWrongCount, len,
							"L_LogonLocked", COL_LONG, &nLogonLocked, len);			
			}
			else
			{
				theApp.udb.dbRecordUpdate("tUser", 2, str,
							"C_UdatePassword", COL_CHAR, szPwdUpdateDate, l_szPwdUpdateDate,
							"C_MustChgPwd", COL_CHAR, szMustChangePassword, strlen(szMustChangePassword));			
			}
		}

		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tEmploye", 11, str,			
					"C_Office", COL_VCHAR, d_office, l_office,
					"C_Post", COL_VCHAR, d_post, l_post,
					"C_Staff", COL_VCHAR, d_staff, l_staff,
					"C_Authority", COL_CHAR, d_authority, l_authority,
					"C_Work", COL_CHAR, d_work, l_work,
					"C_Meal", COL_CHAR, d_meal, l_meal,
					"C_Money", COL_CHAR, d_money, l_money,
					"C_Phone", COL_VCHAR, d_phone, l_phone,
					"C_Email", COL_VCHAR, d_email, l_email,
					"C_Address", COL_VCHAR, d_address, l_address,
					"C_Remark", COL_VCHAR, d_remark, l_remark);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tEmploye] Fail to Modify Employe");
			bResult = false;
			goto labelProcStop;
		}

 		// 카드 정보 수정(리스트에서 직접 처리함.) ==> 삭제 후 재입력
		if( !((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->ModifyCardInfo(d_id) )
		{
			goto labelProcStop;
		}

		// 지문 정보 수정
		if( !((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->ModifyFpInfo(d_id) )
		{
			goto labelProcStop;
		}


		// 사진 정보 수정
		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordRead("iUserPicture", 1, str,
			"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen);

		if(retVal == RSP_OK)
		{
			if(l_picture > sizeof(PICTURE_HEADER))
			{
				retVal = theApp.udb.dbRecordUpdate("iUserPicture", 1, str, 
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[U:iUserPicture] Fail to Modify Employe");
					bResult = false;
					goto labelProcStop;
				}
			}
			else
			{
				retVal = theApp.udb.dbRecordDelete("iUserPicture", str);
			}

		}
		else if(retVal == RSP_NODATA)
		{
			if(l_picture > sizeof(PICTURE_HEADER))
			{
				retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
							"L_UID", COL_LONG, &d_id, l_id,
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[W:iUserPicture] Fail to Regist Employe");
					bResult = false;
					goto labelProcStop;
				}
			}
		}

		////////////////////////////////////////////////////////////////////////////////////////////////
		// 얼굴 정보 수정
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->ModifyFace(d_id);


		////////////////////////////////////////////////////////////////////////////////////////////////
		// 만일 관리자에서 일반사용자로 변경시 iTerminalAdmin table에서 해당 ID를 삭제한다.

		if(strncmp(d_authority, NONE_DEFINED, SIZE_CODE4) == 0)
		{
			str.Format("where L_UID = %d", d_id);
			retVal = theApp.udb.dbRecordDelete("iTerminalAdmin", str);

			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[W:iTerminalAdmin] Fail to Regist Employe");
				bResult = false;
				goto labelProcStop;
			}
		}

		
		//모바일키 정보
		if(m_IsMobileKey == TRUE && strlen(d_mobilephone) > 0 && strlen(d_keyno) <= 0)
		{
			str.Format("where L_UID = %d", d_id);
			retVal = theApp.udb.dbRecordDelete("iUserMobileKey", str);

			retVal = theApp.udb.dbRecordWrite("iUserMobileKey", 6,				
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
				"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode),
				"L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG),
				"C_ImkeyPeriod", COL_CHAR, d_imkeyperiod, strlen(d_imkeyperiod),
				"L_NowIssue", COL_LONG, &d_nowissue, sizeof(LONG));
		}



#ifdef _EXT_CONTROLLER
		//외부 컨트롤 연동 (사용자 업데이트)
		bResult = ProcessUserRecordToExternalControl(d_id, atol(d_post));
#endif
		// 권한 제한 정보 등록(삭제후 재등록)
		if(sc.adminRestrict == 1)
		{
			CString	strQ;
			strQ.Format("delete from iAdminRestrict where l_uid = %d", d_id);
			retVal = theApp.udb.dbExecuteQuery(strQ);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iAdminRestrict] Fail to Regist Employe.!!!");
				bResult = false;
				goto labelProcStop;
			}

			char d_code[MAX_CODE_SIZE+1]; long l_code;
			stCodeName *pCN = NULL;
			POSITION	pos;
			for(pos=lstUseAG.GetHeadPosition(); pos != NULL; )
			{
				pCN = (stCodeName*)lstUseAG.GetAt(pos);
				if(pCN)
				{
					l_code = sprintf(d_code, "%s", pCN->code);
					retVal = theApp.udb.dbRecordWrite("iAdminRestrict", 2,
								"L_UID", COL_LONG, &d_id, sizeof(LONG),
								"C_AccessGroup", COL_VCHAR, d_code, l_code);
					if(retVal != RSP_OK)
					{
						theApp.udb.ErrorMessage("[W:iAdminRestrict] Fail to Regist Employe.!!!");
						bResult = false;
						goto labelProcStop;
					}
				}
				lstUseAG.GetNext(pos);
			}
		}

labelProcStop:		
		if(bResult) // All Process OK
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, Val2Str(d_id, sc.uidCipher));
			retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			// View List Update
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(d_id);
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = ((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_ChangedFinger;
			up1.rfid = ((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_ChangedRFID;
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, &up1, 0);
			((CAccessTypeTab_FP *)m_tabCtrl.m_tabPages[TABIDX_FP])->m_ChangedFinger = FALSE;
			((CAccessTypeTab_CARD *)m_tabCtrl.m_tabPages[TABIDX_CARD])->m_ChangedRFID = FALSE;

			InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, d_accessgroup, d_office);

			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
		}
		else
		{
			retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		}
		
		return bResult;
	}
	else // Access Error
	{
		theApp.udb.ErrorMessage("[R:tUser] Fail to Modify Employe");
		return false;
	}
}

void CInfoEmployeDlg::OnBtBlacklist() 
{
	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONFIRM_BLACKLIST), MB_YESNO) == IDNO) return;

	UpdateData(TRUE);
	if(!CheckValidInput(JOB_PROC_BLACKLIST)) return;

	d_id = atol(m_id); l_id = 4;

	CString	str;
	BYTE	retVal;
	retVal = DBRecordGetNameWithId("tUser", d_id, d_name, sizeof d_name);
	if(retVal == RSP_NODATA) // None Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
		return;
	}
	else if(retVal == RSP_OK) // Exist Record
	{
		GetDataFromView();
		bool bResult = true;
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[SetTransact] Fail to Change Blacklist");
			return;
		}
		
		// 블랙리스트 플래그 처리, 권한 일반사용자로 변경, 등록일시를 현재로 수정
		d_blacklist = 1;
		strcpy(d_authority, NONE_DEFINED);	l_authority = strlen(d_authority);
		m_regdate = COleDateTime::GetCurrentTime();
		l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
			m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
			m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());

		CString	strQ;
		strQ.Format("where L_ID = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tUser", 2, strQ,
					"L_Blacklist", COL_LONG, &d_blacklist, sizeof(long),
					"C_RegDate", COL_CHAR, d_regdate, l_regdate);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tUser] Fail to Change Blacklist");
			bResult = false;
			goto labelProcStop;
		}
		
		strQ.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, strQ,
					"C_Authority", COL_CHAR, d_authority, l_authority);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tEmploye] Fail to Change Blacklist");
			bResult = false;
			goto labelProcStop;
		}

		// 만일 관리자에서 블랙리스트 변경시 iTerminalAdmin table에서 해당 ID를 삭제한다.
		strQ.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordDelete("iTerminalAdmin", strQ);

		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[W:iTerminalAdmin] Fail to Change Blacklist.");
			bResult = false;
			goto labelProcStop;
		}

labelProcStop:		
		if(bResult) // All Process OK
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_BLACKLIST, Val2Str(d_id, sc.uidCipher));
			retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			// View List Update
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ChangeBlacklistWithID(d_id);
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_BLACKLIST, d_id, NULL, 0);
			InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, NONE_DEFINED, NONE_DEFINED);
			EndDialog(TRUE);
		}
		else
		{
			retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		}
		return;
	}
	else // Access Error
	{
		theApp.udb.ErrorMessage("[R:tUser] Fail to Change Blacklist");
		return;
	}
	UpdateData(FALSE);
}


bool CInfoEmployeDlg::CheckRemotePassword()
{
	char szQuery[10000] = {0,};
	char szMessage[1000] = {0,};
	long nId, len=0;
	BYTE retVal = RSP_ERROR;

	if(m_pwd2 != m_pwd3) // 확인 비밀번호 동일 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
		GetDlgItem(IDC_ED_PWD3)->SetFocus();
		return false;
	}

	if(m_pwd2.GetLength() == 0)
	{
		if(m_authority.Mid(0,4) == NONE_DEFINED) return true; // 일반 사용자인 경우 입력 없으면 통과 (관리자는 입력 필수)
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
		GetDlgItem(IDC_ED_PWD2)->SetFocus();
		return false;
	}

	if (m_bInitRemotePwd)
	{
		// 초기화 된것은 아래 조건 무시
		return true;
	}

	if(m_pwd2.GetLength() == 64) // 기존 암호화된 비밀번호
	{
		return true;
	}

	if (pc.nLengthMin > m_pwd2.GetLength() || m_pwd2.GetLength() > pc.nLengthMax)
	{
		sprintf(szMessage, theApp.multiLang->GetTextItem(TDS_INPUT_LENGTH), pc.nLengthMin, pc.nLengthMax);
		AfxMessageBox(szMessage);
		GetDlgItem(IDC_ED_PWD2)->SetFocus();
		return false;
	}

	if (!stricmp(pc.szNotAllowOldPW, "Y"))
	{
		// 과거 비밀번호 체크
#ifdef _CRYPTO
		char	cryptopwd2[129+1] = {0,};

		toSHA256(d_remotepwd, cryptopwd2, sizeof(cryptopwd2));

		sprintf(szQuery, "where L_UID = %d and P_NewRemotePW = '%s' and C_Action <> 'I' ", d_id, cryptopwd2);
#else
		sprintf(szQuery, "where L_UID = %d and C_NewRemotePW = '%s' and C_Action <> 'I' ", d_id, m_pwd2.GetBuffer(0));
#endif
		retVal = theApp.udb.dbRecordRead("tPasswdHistory", 1, szQuery,
			"L_UID", COL_LONG, &nId, sizeof(nId), &len);
		if (retVal != RSP_NODATA) 
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PREV_PWD));
			GetDlgItem(IDC_ED_PWD2)->SetFocus();
			return false;
		}
	}

	if (!stricmp(pc.szNotAllowDupChar, "Y"))
	{
		CString sOneChar = m_pwd2.Mid(0,1);

		for (int i = 1; i < m_pwd2.GetLength(); i++)
		{
			if (!sOneChar.Compare(m_pwd2.Mid(i,1)))
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DUP_CHAR));
				GetDlgItem(IDC_ED_PWD2)->SetFocus();
				return false;
			}
			sOneChar = m_pwd2.Mid(i,1);

		}
	}

	if (!stricmp(pc.szNotAllowSameID, "Y"))
	{
		char szPrtFormat[100] = {0,};
		char szUID[31] = {0,};

		sprintf(szPrtFormat, "%%0%dd", sc.uidCipher);
		sprintf(szUID, szPrtFormat, d_id);

		if (!strcmp(szUID, m_pwd2))
		{
			// ID와 동일한 비밀번호 사용 불가
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SAME_ID));
			GetDlgItem(IDC_ED_PWD2)->SetFocus();
			return false;
		}
	}

	if (!stricmp(pc.szCreateOpt, "Y"))
	{
		if (!stricmp(pc.szOptUpper, "Y"))
		{
			if (m_pwd2.FindOneOf("ABCDEFGHIJKLMNOPQRSTUVWXYZ") < 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_UPPERCASE));
				GetDlgItem(IDC_ED_PWD2)->SetFocus();
				return false;
			}
		}
		if (!stricmp(pc.szOptLower, "Y"))
		{
			if (m_pwd2.FindOneOf("abcdefghijklmnopqrstuvwxyz") < 0 )
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_LOWERCASE));
				GetDlgItem(IDC_ED_PWD2)->SetFocus();
				return false;
			}
		}
		if (!stricmp(pc.szOptNumber, "Y"))
		{
			if (m_pwd2.FindOneOf("0123456789") < 0 )
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NUMERIC));
				GetDlgItem(IDC_ED_PWD2)->SetFocus();
				return false;
			}
		}
		if (!stricmp(pc.szOptSymbol, "Y"))
		{
			if (m_pwd2.FindOneOf("~!@#$%^&*()_?") < 0 )
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SYMBOL));
				GetDlgItem(IDC_ED_PWD2)->SetFocus();
				return false;
			}
		}
	}


	return true;
}

void CInfoEmployeDlg::OnBtInitRmpw()
{
	char szQuery[1000] = {0,};

	UpdateData(TRUE);

	switch(pc.nInitValue)
	{
	case 0:
		m_pwd2.Format("%s", pc.szInitPwd);
		m_pwd3.Format("%s", pc.szInitPwd);
		break;
	case 1:
		m_pwd2 = m_unique;
		m_pwd3 = m_unique;
		break;
	}
	m_bInitRemotePwd = true;

	UpdateData(FALSE);
}



#ifdef _EXT_CONTROLLER
bool CInfoEmployeDlg::InitExternalControl()
{
	bool bResult=true;
	if(sc.exControl.isUsed)
	{
		switch(sc.exControl.controlType)
		{
		case 0:
			break;
		case 1:
			//paxton.SampleTest(1,1);
			if(!paxton.Initialize(sc.exControl.remoteHost, sc.exControl.remotePort))
			{
				bResult=FALSE;MessageBox(theApp.multiLang->GetTextItem(TDS_EXCONTROL_NOTINIT));		
			}
			if(!paxton.AuthenticateUser(sc.exControl.userName, sc.exControl.userPassword))
			{
				bResult=FALSE;MessageBox(theApp.multiLang->GetTextItem(TDS_EXCONTROL_AUTHENTIFAIL));			
			}
		}
	}
	return bResult;
}

bool CInfoEmployeDlg::ProcessUserRecordToExternalControl(long uid, long deptID)
{
	bool bResult=true;
	int i;

	if(procType == JOB_PROC_INSERT) //사원 추가
	{
		int iCount = m_lcCardNum.GetItemCount();
		if(sc.exControl.isUsed)
		{
			switch(sc.exControl.controlType)
			{
			case 0:
				break;
			case 1:
				long accessLevelId = atol(d_accessgroup); 
				long departmentId = atol(d_post);
				BOOL antiPassbackInd = FALSE;
				BOOL alarmUserInd = FALSE;
				CString firstName=""; 
				CString middleName=""; 
				CString surname=d_name;
				CString telephoneNo=d_phone; 
				CString telephoneExtension;
				CString pinCode;
				CString pictureFileName; 
				CString activationDate=d_regdate;
				if(strcmp(activationDate,"")==0)
				{
					COleDateTime dt = COleDateTime::GetCurrentTime();
					activationDate.Format("%04d-%02d-%02d %02d:%02d:%02d", 
						dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
				}
				else
				{
					CString str, strTemp;
					str=activationDate;
					activationDate.Format("%s-%s-%s %s:%s:%s", str.Left(4), str.Mid(4,2), str.Mid(6,2), str.Mid(8,2), str.Mid(10,2), str.Mid(12,2));
				}
				long cardNumber = 0;//atol(user.CardNo);
				long cardTypeId = 0; 
				BOOL active = TRUE;
				CString faxNo;
				CString expiryDate=""; //"1753-01-01 12:01:01";
				CString *customFields=NULL;

				bResult = paxton.AddUserRecord(accessLevelId, departmentId, antiPassbackInd, alarmUserInd, firstName, middleName, surname,
						telephoneNo, telephoneExtension, pinCode, pictureFileName, activationDate, cardNumber, cardTypeId, active, faxNo, expiryDate, customFields);
				if(bResult)
				{		
					for(i=0; i<iCount; i++)
					{
						l_cardnum = m_lcCardNum.GetItemText(i, 0, d_cardnum, sizeof d_cardnum);
						bResult=	paxton.AddCard(atol(d_cardnum), 0, d_id);
						if(!bResult)
						{
							CString strTemp; strTemp.Format("Paxton Message: %s",paxton.LastErrorMessage());
							AfxMessageBox(strTemp);
						}
					}
				}	
				else
				{
					CString strTemp; strTemp.Format("Paxton Message: %s",paxton.LastErrorMessage());
					AfxMessageBox(strTemp);
				}
				break;
			}
		}
	}
	else if(procType == JOB_PROC_MODIFY) // 사원 수정
	{
		int iCount = m_lcCardNum.GetItemCount();
		if(sc.exControl.isUsed)
		{
			switch(sc.exControl.controlType)
			{
			case 0:
				break;
			case 1:
				long accessLevelId = atol(d_accessgroup); 
				long departmentId = atol(d_post);
				BOOL antiPassbackInd = FALSE;
				BOOL alarmUserInd = FALSE;
				CString firstName=""; 
				CString middleName=""; 
				CString surname=d_name;
				CString telephoneNo=d_phone; 
				CString telephoneExtension;
				CString pinCode;
				CString pictureFileName; 
				CString activationDate=d_regdate;
				if(strcmp(activationDate,"")==0)
				{
					COleDateTime dt = COleDateTime::GetCurrentTime();
					activationDate.Format("%04d-%02d-%02d %02d:%02d:%02d", 
						dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
				}
				else
				{
					CString str, strTemp;
					str=activationDate;
					activationDate.Format("%s-%s-%s %s:%s:%s", str.Left(4), str.Mid(4,2), str.Mid(6,2), str.Mid(8,2), str.Mid(10,2), str.Mid(12,2));
				}
				long cardNumber = 0;//atol(user.CardNo);
				long cardTypeId = 0; 
				BOOL active = TRUE;
				CString faxNo;
				CString expiryDate=""; //"1753-01-01 12:01:01";
				CString *customFields=NULL;

	 			bResult = paxton.UpdateUserRecord(d_id,accessLevelId,departmentId,antiPassbackInd,alarmUserInd,firstName,middleName,surname,
	 					telephoneNo,telephoneExtension,pinCode,pictureFileName,activationDate,active,faxNo,expiryDate,customFields);
				if(bResult)
				{
					long count;
					ItemList* cards= paxton.GetCards(d_id,&count);
					for (int i=0; i<(int)count; i++ )
					{
						paxton.DeleteCard(cards[i].key);
					}

					for(i=0; i<iCount; i++)
					{
						l_cardnum = m_lcCardNum.GetItemText(i, 0, d_cardnum, sizeof d_cardnum);
						bResult=	paxton.AddCard(atol(d_cardnum), 0, d_id);
					
						if(!bResult)
						{
							CString strTemp; strTemp.Format("Paxton Message: %s",paxton.LastErrorMessage());
							AfxMessageBox(strTemp);
						}
					}
				}
				else
				{
					CString strTemp; strTemp.Format("Paxton Message: %s",paxton.LastErrorMessage());
					AfxMessageBox(strTemp);
				}
				break;
			}
		}
	}
	else if(procType == JOB_PROC_DELETE) // 사원 삭제
	{
		if(sc.exControl.isUsed)
		{
			switch(sc.exControl.controlType)
			{
			case 0: // NONE
				break;
			case 1: // PAXTON
					long accessLevelId =0; 
					long departmentId = deptID;
					BOOL antiPassbackInd = FALSE;
					BOOL alarmUserInd = FALSE;
					CString firstName; 
					CString middleName; 
					CString surname;
					CString telephoneNo; 
					CString telephoneExtension;
					CString pinCode;
					CString pictureFileName; 
					CString activationDate="";
					if(strcmp(activationDate,"")==0)
					{
						COleDateTime dt = COleDateTime::GetCurrentTime();
						activationDate.Format("%04d-%02d-%02d %02d:%02d:%02d", 
							dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
					}
					else
					{
						CString str, strTemp;
						str=activationDate;
						activationDate.Format("%s-%s-%s %s:%s:%s", str.Left(4), str.Mid(4,2), str.Mid(6,2), str.Mid(8,2), str.Mid(10,2), str.Mid(12,2));
					}
					long cardNumber = 0;//atol(user.CardNo);
					long cardTypeId = 0; 
					BOOL active = FALSE;
					CString faxNo;
					CString expiryDate=""; //"1753-01-01 12:01:01";
					CString *customFields=NULL;

	 				bResult = paxton.UpdateUserRecord(uid,accessLevelId,departmentId,antiPassbackInd,alarmUserInd,firstName,middleName,surname,
	 						telephoneNo,telephoneExtension,pinCode,pictureFileName,activationDate,active,faxNo,expiryDate,customFields);
					if(bResult)
					{}
					else
					{
						CString strTemp; strTemp.Format("Paxton Message: %s",paxton.LastErrorMessage());
						AfxMessageBox(strTemp);
					}
				break;
			}		
		}
	}

	return bResult;
}
#endif

void CInfoEmployeDlg::OnDeltaposSpinRingcount1(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_UPDOWN* pNMUpDown = (NM_UPDOWN*)pNMHDR;
	// TODO: Add your control notification handler code here
	
	int nNow;
	CString str, sVal;
	GetDlgItem(IDC_ED_RINGCOUNT1)->GetWindowText(str);

	if(pNMUpDown->iDelta > 0)
	{				
		nNow = min(atoi(str) + 1, 255);
	}
	else
	{
		nNow = max(atoi(str) - 1, 0);
	}

	str.Format("%d", nNow);
	GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText(str);
	*pResult = 0;
}

void CInfoEmployeDlg::OnDeltaposSpinRingcount2(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_UPDOWN* pNMUpDown = (NM_UPDOWN*)pNMHDR;
	// TODO: Add your control notification handler code here
	
	int nNow;
	CString str, sVal;
	GetDlgItem(IDC_ED_RINGCOUNT2)->GetWindowText(str);

	if(pNMUpDown->iDelta > 0)
	{				
		nNow = min(atoi(str) + 1, 255);
	}
	else
	{
		nNow = max(atoi(str) - 1, 0);
	}

	str.Format("%d", nNow);
	GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText(str);

	*pResult = 0;
}

void CInfoEmployeDlg::OnBtnVoip() 
{
	// TODO: Add your control notification handler code here
	CInfoUserVoipDlg dlg;
	dlg.DoModal();
}

LRESULT CInfoEmployeDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	if(ph.Command == CMD_REQUEST_BLANKID)
	{
		if(ph.ClientID != sc.cid) return 0L;	// 본인것 아닌경우 제외
		if(procType == JOB_PROC_INSERT && ph.Param1 == 0) // 수정시 ID 변경안함(이전에 요청된 Blank ID임)
		{
			m_id = Val2Str(ph.Param2, sc.uidCipher);
			GetDlgItem(IDC_ED_ID)->SetWindowText(m_id);
		}
	}
	return 0L;
}

void CInfoEmployeDlg::OnBtFaceAdd() 
{
	// TODO: Add your control notification handler code here

// 	// 등록 개수가 6개 이상인경우는 재등록 필요 (풀등록)
// 	// 등록 개수 6개 미만은 추가 등록 가능
// 
// 	// 추가 등록
// 	BYTE face[SIZE_FACE]={0,};
// 	int  len = 0;
// 	CRegFaceDlg dlg;
// 	dlg.m_pFaceData = face;
// 	dlg.m_pFaceLen = &len;
// 	dlg.DoModal();
// 
// 	if(len > 0)
// 	{
// 		// 기존 데이터 뒤에 이어 붙인다.
// 		FACE_DATA fd; memset(&fd, 0, sizeof(fd));
// 		memcpy(&fd, face, sizeof(fd));
// 		m_fd.FaceNumber += fd.FaceNumber; 
// 		memcpy(d_faceA, &m_fd, sizeof(m_fd)); // Header 재생성
// 		memcpy(&d_faceA[l_faceA], &face[12], len-12); // 기존 데이터 뒤에 이더 붙인다.
// 		l_faceA += len - 12;
// 	}
// 
// 	memcpy(&m_fd, d_faceA, sizeof(m_fd));
// 	if(m_fd.FaceNumber == 0)
// 	{
// 		// 미등록 상태
// 		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(FALSE);
// 	}
// 	if(m_fd.FaceNumber >= 6)
// 	{
// 		// 풀 등록 상태
// 		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
// 	}
// 	else
// 	{
// 		// 추가 가능한 상태
// 		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
// 	}
}

void CInfoEmployeDlg::OnBtFaceInput() 
{
// 	// TODO: Add your control notification handler code here
// 	// 등록 개수가 6개 이상인경우는 재등록 필요 (풀등록)
// 	// 등록 개수 6개 미만은 추가 등록 가능
// 
// 	// 재등록 : 삭제후 등록
// 	BYTE face[SIZE_FACE]={0,};
// 	int  len = 0;
// 	CRegFaceDlg dlg;
// 	dlg.m_pFaceData = face;
// 	dlg.m_pFaceLen = &len;
// 	dlg.DoModal();
// 
// 	if(len > 0)
// 	{
// 		memcpy(d_faceA, face, len);
// 		l_faceA = len;
// 	}
// 
// 	memcpy(&m_fd, d_faceA, sizeof(m_fd));
// 	if(m_fd.FaceNumber == 0)
// 	{
// 		// 미등록 상태
// 		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(FALSE);
// 	}
// 	if(m_fd.FaceNumber >= 6)
// 	{
// 		// 풀 등록 상태
// 		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
// 	}
// 	else
// 	{
// 		// 추가 가능한 상태
// 		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
// 	}
}


void CInfoEmployeDlg::OnBtFaceDelete() 
{
	// TODO: Add your control notification handler code here
// 	memset(&m_fd, 0, sizeof(m_fd));
// 	memset(d_faceA, 0, sizeof(d_faceA));
// 	l_faceA = 0;
// 
// 	// 미등록 상태
// 	GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
// 	GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
// 	GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(FALSE);
}

void CInfoEmployeDlg::OnBtnDuress() 
{
	// TODO: Add your control notification handler code here
// 		
// 	CString strUID;
// 	GetDlgItem(IDC_ED_ID)->GetWindowText(strUID);
// 
// 	CDuressInfoDlg dlg(atol(strUID));
// 	dlg.m_pDuressfinger = d_duressfinger;
// 	dlg.m_pCurFIR = &m_curFIR;
// 	dlg.DoModal();
}

void CInfoEmployeDlg::EnableAdminRestrict() 
{
	if(sc.logon.uid != 0 || sc.adminRestrict != 1) // not master or not use Restrict ==> Disable
	{
		GetDlgItem(IDC_BT_ADMIN_RESTRICT)->EnableWindow(FALSE);
	}
	else
	{
		if(m_authority.Mid(0,4) != NONE_DEFINED) // 해당 사원이 관리자인 경우만 설정가능함
		{
			GetDlgItem(IDC_BT_ADMIN_RESTRICT)->EnableWindow(TRUE);
		}
		else
		{
			GetDlgItem(IDC_BT_ADMIN_RESTRICT)->EnableWindow(FALSE);
		}
	}
}

void CInfoEmployeDlg::OnBtAdminRestrict() 
{
	UpdateData(TRUE);

	CSetAdminRestrictDlg dlg;
	dlg.pUseAG = &lstUseAG;
	dlg.DoModal();
}

bool CInfoEmployeDlg::CheckNecessaryField() 
{
	UpdateData(TRUE);

	// 사용자 필수 입력 항목 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
	long cnt = 0;
	for(int i=0; i<theApp.nfCntEmploye; i++)
	{
		if(theApp.nfEmploye[i].fNecessity == 1) // 필수 입력항목이면
		{
			if(!IsInputNecessityField(i))
			{
				CString str;
				str = theApp.nfEmploye[i].strTitle + ":" + theApp.multiLang->GetTextItem(TDS_INPUT_NECESSITY_FIELD);
				AfxMessageBox(str);
				return false;
			}
		}
	}

#if 1	//인증수단 확장
	if(m_nAuthTypeSelectCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_AUTH_METHOD));
		return false;
	}
	if(m_nAuthTypeSelectCount == 1 && m_andor == 1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_OR_COMBINATION));
		return false;
	}
	if(m_IsMobileKey == 1)
	{
		//모바일키 설정기간이 1년이내로 설정되었는지 체크
		((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->UpdateData(TRUE);
		COleDateTime dtStart = ((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->m_dtStart;
		COleDateTime dtEnd = ((CAccessTypeTab_MOBILEKEY *)m_tabCtrl.m_tabPages[TABIDX_MOBILEKEY])->m_dtEnd;

		COleDateTimeSpan dtSpan = dtEnd - dtStart;
		if(dtSpan.GetTotalDays() > 366)	//1년이상
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SET_MKEY_ONE_YEAR));
			return false;
		}
// 		else if(dtSpan.GetTotalDays() > 365 && dtSpan.GetHours() > 0)
// 		{
// 			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SET_MKEY_ONE_YEAR));
// 			return false;
// 		}
	}
	if(m_IsMobileKey == TRUE && m_andor == TRUE)		//모바일키는 and 조합 허용 안됨.
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_OR_COMBINATION));
		return FALSE;
	}
	if(m_IsMobileKey == TRUE && m_IsCard == TRUE/* && m_andor == TRUE*/)	//모바일키와 카드는 and로 같이 사용 안됨.
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NOT_USED_MKEY_CARD));
		return FALSE;
	}
	
#endif

	return true;
}

bool CInfoEmployeDlg::IsInputNecessityField(long index) 
{
	// 필수 입력 항목 입력 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ID); // ID
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_NAME); // Name
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID); // 사원번호
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_TITLE);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_AUTHORITY);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ACCESSGROUP);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_CODE_TA);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_CODE_MEAL);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_PHONE);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_EMAIL);
//	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ADDRESS);

	switch(index)
	{
		case 0: // ID
			if(m_id == "") return false;
			break;
		case 1: // Name
			if(m_name  == "") return false;
			break;
		case 2: // Unique
			if(m_unique  == "") return false;
			break;
		case 3: // 사업장
			if(m_office == "" || m_office.Left(GetCodeSize(m_office)) == NONE_DEFINED) return false;
			break;
		case 4: // 부서
			if(m_post == "" || m_post.Left(GetCodeSize(m_post)) == NONE_DEFINED) return false;
			break;
		case 5: // 직위
			if(m_staff == "" || m_staff.Left(GetCodeSize(m_staff)) == NONE_DEFINED) return false;
			break;
		case 6: // 관리권한
			if(m_authority == "" || m_authority.Left(GetCodeSize(m_authority)) == NONE_DEFINED) return false;
			break;
		case 7: // 출입그룹
			if(m_accessgroup == "" || m_accessgroup.Left(GetCodeSize(m_accessgroup)) == NONE_DEFINED) return false;
			break;
		case 8: // 근태 코드
			if(m_work == "" || m_work.Left(GetCodeSize(m_work)) == NONE_DEFINED) return false;
			break;
		case 9: // 식수 코드
			if(m_meal == "" || m_meal.Left(GetCodeSize(m_meal)) == NONE_DEFINED) return false;
			break;
		case 10: // 시급 코드
			if(m_money == "" || m_money.Left(GetCodeSize(m_money)) == NONE_DEFINED) return false;
			break;
		case 11: // 전화번호
			if(m_phone == "") return false;
			break;
		case 12: // eMail
			if(m_email == "") return false;
			break;
		case 13: // address
			if(m_address == "") return false;
			break;
	}
	return true;
}

void CInfoEmployeDlg::OnRdOnce() 
{
	// TODO: Add your control notification handler code here
// 	m_dtcStart.EnableWindow(FALSE);
// 	m_dtcEnd.EnableWindow(FALSE);
// 
// 	d_mobile_keytype = 0;
}

void CInfoEmployeDlg::OnRdPeriod() 
{
	// TODO: Add your control notification handler code here
// 	m_dtcStart.EnableWindow(TRUE);
// 	m_dtcEnd.EnableWindow(TRUE);
// 
// 	d_mobile_keytype = 1;
}

void CInfoEmployeDlg::OnChPw() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_PW))->GetCheck() )
	{		
		m_nAuthTypeSelectCount++;
		EnablePW(TRUE);		
		m_tabCtrl.ChangeTab(TABIDX_PW);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnablePW(FALSE);		
	}
	UpdateData(FALSE);
}

void CInfoEmployeDlg::OnChFp() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FP))->GetCheck() || ((CButton *)GetDlgItem(IDC_CH_FPCARD))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnableFP(TRUE);		
		m_tabCtrl.ChangeTab(TABIDX_FP);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnableFP(FALSE);		
	}	
	UpdateData(FALSE);
}

void CInfoEmployeDlg::OnChFace() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FACE))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
	//	EnableFace(TRUE);		
		m_tabCtrl.ChangeTab(TABIDX_FACE);
	}
	else
	{
		m_nAuthTypeSelectCount--;
//		EnableFace(FALSE);		
	}	

	if( ((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->l_faceA > 0 )
	{
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_ctlBtnFaceReg.EnableWindow(TRUE);
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_ctlBtnFaceAdd.EnableWindow(TRUE);
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_ctlBtnFaceDel.EnableWindow(TRUE);
	}
	else
	{
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_ctlBtnFaceReg.EnableWindow(TRUE);
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_ctlBtnFaceAdd.EnableWindow(FALSE);
		((CAccessTypeTab_FACE *)m_tabCtrl.m_tabPages[TABIDX_FACE])->m_ctlBtnFaceDel.EnableWindow(FALSE);
	}


	UpdateData(FALSE);
}

void CInfoEmployeDlg::OnChCard() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_CARD))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnableCard(TRUE);		
		m_tabCtrl.ChangeTab(TABIDX_CARD);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnableCard(FALSE);		
	}	
	UpdateData(FALSE);
}

void CInfoEmployeDlg::OnChFpcard() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FPCARD))->GetCheck() )
	{
		m_IsFp = FALSE;
		m_IsCard = FALSE;
		m_IsPw = FALSE;
		m_IsFace = FALSE;
		m_IsMobileKey = FALSE;
		m_IsFpCard = TRUE;

		EnableCard(FALSE);
		EnableFP(TRUE);
		EnablePW(FALSE);
		EnableFace(FALSE);
		EnableMobileKey(FALSE);
		
		m_andor = 0;
		m_nAuthTypeSelectCount = 1;
		
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
		
	}
	else
	{		
		m_nAuthTypeSelectCount--;
		GetDlgItem(IDC_CH_FP)->EnableWindow(TRUE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(TRUE);		
	}
	UpdateData(FALSE);
}

void CInfoEmployeDlg::OnChIris() 
{
	// TODO: Add your control notification handler code here
	
}

void CInfoEmployeDlg::OnChMobilekey() 
{
	// TODO: Add your control notification handler code here

	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_MOBILEKEY))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnableMobileKey(TRUE);
		m_tabCtrl.ChangeTab(TABIDX_MOBILEKEY);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnableMobileKey(FALSE);
	}
	UpdateData(FALSE);

}

BOOL CInfoEmployeDlg::CheckPWORCount()
{
	if(m_nAuthTypeSelectCount >= 3 && m_IsPw == TRUE && m_andor == FALSE)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_AUTHTYPE_OR_PASSWORD));
		return FALSE;
	}
	else if(m_nAuthTypeSelectCount >= 4)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_AUTHTYPE_SELECT_THREE));
		return FALSE;
	}	

	return TRUE;
}


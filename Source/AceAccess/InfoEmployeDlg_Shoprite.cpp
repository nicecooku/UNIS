// InfoEmployeDlg_Shoprite.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "InfoEmployeDlg_Shoprite.h"
#include "MainFrm.h"
#include "PacketType.h"
#include "GlobalFunc.h"
#include "IssueCardDlg.h"
#include "Util.h"
#include "ViewEmploye.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "USBCameraDlg.h"
#include "ViewEmploye.h"
#include "Util_Shoprite.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
extern UCBioAPI_INIT_INFO_0 g_InitInfo0;


#define TXT_USER_STATUS0	"Active"
#define TXT_USER_STATUS1	"Inactive"

/////////////////////////////////////////////////////////////////////////////
// CInfoEmployeDlg_Shoprite dialog
void CInfoEmployeDlg_Shoprite::RefreshControls()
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
	GetDlgItem(IDC_ST_PWD0)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_PWD1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDC_ST_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PHONE));
	GetDlgItem(IDC_ST_EMAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EMAIL));
	GetDlgItem(IDC_ST_ADDRESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADDRESS));
	GetDlgItem(IDC_ST_REMARK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OTHER));
	GetDlgItem(IDC_BT_CARD_READ)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARDREADING));
	GetDlgItem(IDC_ST_REGISTLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGISTLEVEL));
	GetDlgItem(IDC_ST_VERIFYLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHLEVEL));
	GetDlgItem(IDC_ST_ACCESSGROUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
	GetDlgItem(IDC_CH_IDENTIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0));
	GetDlgItem(IDC_ST_LOCATION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCATION));
	GetDlgItem(IDC_CH_NOTICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MESSAGE));
	GetDlgItem(IDC_ST_USER_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_USER_MESSAGE));

	GetDlgItem(IDC_BT_MODIFYSTATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));

	GetDlgItem(IDC_BT_FPINPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ENROLL));
	GetDlgItem(IDC_BT_REGPICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_DELPICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CARD_READ)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CARD_READING));
	GetDlgItem(IDC_BT_CARD_INSERT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_CARD_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_CAPTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CAPTURE));
	GetDlgItem(IDC_BT_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHANGE_BLACKLIST));
	GetDlgItem(IDC_BT_FPDELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DELETE));
	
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
	GetDlgItem(IDC_FR_METHOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
	GetDlgItem(IDC_FR_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FP_INFO));
	GetDlgItem(IDC_FR_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_INFO));
	GetDlgItem(IDC_FR_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_INFO));
	GetDlgItem(IDC_FR_PICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PICTURE_INFO));

	GetDlgItem(IDC_FR_REMOTE_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RA_PWD_INFO));
	GetDlgItem(IDC_FR_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TM_PWD_INFO));
	GetDlgItem(IDC_ST_PWD2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_PWD3)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDC_CH_LOGON_LOCKED)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOGON_LOCKED));
	GetDlgItem(IDC_BT_INIT_RMPW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INITIALIZATION));

	// 버턴 변경
	m_btnFpinput.Attach(IDC_BT_FPINPUT, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnRegPicture.Attach(IDC_BT_REGPICTURE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelPicture.Attach(IDC_BT_DELPICTURE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCardRead.Attach(IDC_BT_CARD_READ, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCardInsert.Attach(IDC_BT_CARD_INSERT, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCardDelete.Attach(IDC_BT_CARD_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnProcess.Attach(IDC_BT_PROCESS, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCapture.Attach(IDC_BT_CAPTURE, this, BUTTONCOLOR, BLACK, DKGRAY);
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

CInfoEmployeDlg_Shoprite::CInfoEmployeDlg_Shoprite(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoEmployeDlg_Shoprite::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoEmployeDlg_Shoprite)
	m_id = _T("");
	m_name = _T("");
	m_phone = _T("");
	m_remark = _T("");
	m_identify = FALSE;
	m_CardNum = _T("");
	m_authority = _T("");
	m_meal = _T("");
	m_money = _T("");
	m_office = _T("");
	m_post = _T("");
	m_staff = _T("");
	m_work = _T("");
	m_unique = _T("");
	m_verifyLevel = _T("");
	m_registLevel = _T("");
	m_date1 = COleDateTime::GetCurrentTime();
	m_date2 = COleDateTime::GetCurrentTime();
	m_pwd0 = _T("");
	m_pwd1 = _T("");
	m_pwd2 = _T("");
	m_pwd3 = _T("");
	m_accesstype = -1;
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
	m_userHost = FALSE;
	m_userOverride = FALSE;
	m_userAccess = FALSE;
	m_userStatus = -1;
	//}}AFX_DATA_INIT

	m_ChangedFinger = FALSE;
	m_ChangedRFID = FALSE;
	m_bInitRemotePwd = false;
	for(int i=0; i<10; i++)
	{
		fpImage[i].imgLen = 0;
		fpImage[i].pImage = NULL;
	}
}

void CInfoEmployeDlg_Shoprite::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoEmployeDlg_Shoprite)
	DDX_Control(pDX, IDC_LC_CARDNUM, m_lcCardNum);
	DDX_Control(pDX, IDC_PICTURE, m_ctlPicture);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_PHONE, m_phone);
	DDX_Text(pDX, IDC_ED_REMARK, m_remark);
	DDV_MaxChars(pDX, m_remark, 250);
	DDX_Check(pDX, IDC_CH_IDENTIFY, m_identify);
	DDX_Text(pDX, IDC_ED_CARDNUM, m_CardNum);
	DDX_CBString(pDX, IDC_CB_AUTHORITY, m_authority);
	DDX_CBString(pDX, IDC_CB_MEAL, m_meal);
	DDX_CBString(pDX, IDC_CB_MONEY, m_money);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_office);
	DDX_CBString(pDX, IDC_CB_POST, m_post);
	DDX_CBString(pDX, IDC_CB_STAFF, m_staff);
	DDX_CBString(pDX, IDC_CB_WORK, m_work);
	DDX_Text(pDX, IDC_ED_UNIQUE, m_unique);
	DDX_CBString(pDX, IDC_CB_VERIFYLEVEL, m_verifyLevel);
	DDX_CBString(pDX, IDC_CB_REGISTLEVEL, m_registLevel);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_date1);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE2, m_date2);
	DDX_Text(pDX, IDC_ED_PWD0, m_pwd0);
	DDX_Text(pDX, IDC_ED_PWD1, m_pwd1);
	DDX_Text(pDX, IDC_ED_PWD2, m_pwd2);
	DDX_Text(pDX, IDC_ED_PWD3, m_pwd3);
	DDX_CBIndex(pDX, IDC_CB_ACCESSTYPE, m_accesstype);
	DDX_Text(pDX, IDC_ED_ADDRESS, m_address);
	DDX_Text(pDX, IDC_ED_EMAIL, m_email);
	DDX_CBIndex(pDX, IDC_CB_OPTDATELIMIT, m_optdatelimit);
	DDX_CBString(pDX, IDC_CB_ACCESSGROUP, m_accessgroup);
	DDX_DateTimeCtrl(pDX, IDC_DT_REGDATE, m_regdate);
	DDX_CBString(pDX, IDC_CB_PASSBACKSTATUS, m_passbackstatus);
	DDX_Text(pDX, IDC_ED_NOTICE, m_strNotice);
	DDV_MaxChars(pDX, m_strNotice, 40);
	DDX_Check(pDX, IDC_CH_NOTICE, m_IsNotice);
	DDX_Text(pDX, IDC_ED_USER_MESSAGE, m_strUserMsg);
	DDV_MaxChars(pDX, m_strUserMsg, 40);
	DDX_Check(pDX, IDC_CH_LOGON_LOCKED, m_IsLogonLocked);
	DDX_Check(pDX, IDC_CH_USER_HOST, m_userHost);
	DDX_Check(pDX, IDC_CH_USER_OVERRIDE, m_userOverride);
	DDX_Check(pDX, IDC_CH_USER_ACCESS, m_userAccess);
	DDX_CBString(pDX, IDC_CB_USER_STATUS, m_userStatus);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoEmployeDlg_Shoprite, CDialog)
	//{{AFX_MSG_MAP(CInfoEmployeDlg_Shoprite)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_FPINPUT, OnBtFpinput)
	ON_BN_CLICKED(IDC_BT_FPDELETE, OnBtFpDelete)
	ON_WM_PAINT()
	ON_CBN_SELCHANGE(IDC_CB_ACCESSTYPE, OnSelchangeCbAccessType)
	ON_BN_CLICKED(IDC_BT_REGPICTURE, OnBtRegPicture)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DELPICTURE, OnBtDelPicture)
	ON_CBN_SELCHANGE(IDC_CB_AUTHORITY, OnSelchangeCbAuthority)
	ON_CBN_SELCHANGE(IDC_CB_OPTDATELIMIT, OnSelchangeCbOptDateLimit)
	ON_BN_CLICKED(IDC_BT_CARD_READ, OnBtCardRead)
	ON_BN_CLICKED(IDC_BT_CARD_INSERT, OnBtCardInsert)
	ON_BN_CLICKED(IDC_BT_CARD_DELETE, OnBtCardDelete)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_CARDNUM, OnItemchangedLcCardnum)
	ON_EN_CHANGE(IDC_ED_ID, OnChangeEdId)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_BN_CLICKED(IDC_BT_BLACKLIST, OnBtBlacklist)
	ON_BN_CLICKED(IDC_BT_MODIFYSTATUS, OnBtModifystatus)
	ON_CBN_SELCHANGE(IDC_CB_REGISTLEVEL, OnSelchangeCbRegistlevel)
	ON_BN_CLICKED(IDC_CH_IDENTIFY, OnChIdentify)
	ON_BN_CLICKED(IDC_BT_CAPTURE, OnBtCapture)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_DATE2, OnDatetimechangeDtTime2)
	ON_BN_CLICKED(IDC_BT_INIT_RMPW, OnBtInitRmpw)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoEmployeDlg_Shoprite message handlers
BOOL CInfoEmployeDlg_Shoprite::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	((CComboBox*)GetDlgItem(IDC_CB_USER_STATUS))->AddString(TXT_USER_STATUS0);
	((CComboBox*)GetDlgItem(IDC_CB_USER_STATUS))->AddString(TXT_USER_STATUS1);

	for(int i=0; i<10; i++)
	{
		fpImage[i].imgLen = 0;
		fpImage[i].pImage = (BYTE*)malloc(SIZE_FPIMAGE);
		if(fpImage[i].pImage == NULL)
		{
			AfxMessageBox("Not enought memorry sizeo for saving Fingerprint Image.!!!");
			EndDialog(FALSE);
			return FALSE;
		}
	}

	// Edit 입력 자릿수 결정
	if(sc.uidCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(sc.uidCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(MAX_USERIDEDITSIZE);
	if(sc.uniqueCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_UNIQUE))->SetLimitText(sc.uniqueCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_UNIQUE))->SetLimitText(SIZE_UNIQUEID);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	((CEdit*)GetDlgItem(IDC_ED_CARDNUM))->SetLimitText(SIZE_CARDNUM);
	((CEdit*)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_PHONE);
	((CEdit*)GetDlgItem(IDC_ED_EMAIL))->SetLimitText(SIZE_EMAIL);
	((CEdit*)GetDlgItem(IDC_ED_ADDRESS))->SetLimitText(SIZE_ADDRESS);
	((CEdit*)GetDlgItem(IDC_ED_REMARK))->SetLimitText(SIZE_REMARK);
	((CEdit*)GetDlgItem(IDC_ED_PWD0))->SetLimitText(SIZE_PASSWORD);
	((CEdit*)GetDlgItem(IDC_ED_PWD1))->SetLimitText(SIZE_PASSWORD);

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_REGDATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYMDHMS0));
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE1))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE2))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));

	// 카드리스트 정의
	m_lcCardNum.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcCardNum.InsertColumn(0, "", LVCFMT_LEFT, 200);

	// 인증방법
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_01_FP);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_02_FP_CARD);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_03_PW);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_04_CD);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_05_CD_OR_FP);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_06_CD_AND_FP);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_07_CD_OR_PW);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_08_CD_AND_PW);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_09_ID_OR_CD_AND_FP);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_10_ID_OR_CD_AND_PW);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_11_FP_AND_PW);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_12_FP_OR_PW);
	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_13_CD_AND_PW_AND_FP);

	// Verify Level 1-9
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL0);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL1);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL2);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL3);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL4);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL5);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL6);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL7);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL8);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL9);

	// Register Level 1-9
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL1);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL2);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL3);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL4);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL5);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL6);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL7);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL8);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL9);

	((CComboBox*)GetDlgItem(IDC_CB_OPTDATELIMIT))->AddString(theApp.multiLang->GetTextItem(TDS_DATELIMIT0));
	((CComboBox*)GetDlgItem(IDC_CB_OPTDATELIMIT))->AddString(theApp.multiLang->GetTextItem(TDS_DATELIMIT1));
	((CComboBox*)GetDlgItem(IDC_CB_OPTDATELIMIT))->AddString(theApp.multiLang->GetTextItem(TDS_DATELIMIT2));

	// 입력 지문 처리 변수
	m_curFIR.TextFIR = NULL;
	m_curFIR.IsWideChar = 0;
	m_pRegPictureData = NULL;

	RefreshContent();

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

	return TRUE;
}

void CInfoEmployeDlg_Shoprite::OnDestroy() 
{
	// 지문 정보 삭제
	SAFE_DELETE(m_curFIR.TextFIR);
	// 사진 정보 삭제
	SAFE_DELETE(m_pRegPictureData);
	m_img.Destroy();

	for(int i=0; i<10; i++)
	{
		fpImage[i].imgLen = 0;
		if(fpImage[i].pImage) free(fpImage[i].pImage);
	}

	CDialog::OnDestroy();
}

void CInfoEmployeDlg_Shoprite::RefreshContent()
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
	GetCodeNameToCombo(GetDlgItem(IDC_CB_ACCESSGROUP), theApp.udb, "cAccessGroup");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_WORK), theApp.udb, "tWorkType");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_MEAL), theApp.udb, "tMealType");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_MONEY), theApp.udb, "tMoney");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_PASSBACKSTATUS), theApp.udb, "cPassback", "order by c_code");
	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::InitializeData()
{
	m_id = Val2Str(GetBlankID(), sc.uidCipher); // 다음 빈자리 ID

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

	m_userStatus = TXT_USER_STATUS0;
	m_userAccess = 0;
	m_userHost = 0;
	m_userOverride = 0;

	m_accesstype = 0;
	m_pwd0 = m_pwd1 = "";
	m_optdatelimit = 0;
	m_date1= m_date2 = COleDateTime::GetCurrentTime();
	m_identify = TRUE;
	m_registLevel.Format("%d", g_InitInfo0.SecurityLevelForEnroll);
	m_verifyLevel = "0";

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
	m_work = NONE_DEFINED; // 미지정
	m_meal = NONE_DEFINED; // 미지정
	m_money = NONE_DEFINED; // 미지정
	m_phone = "";
	m_email = "";
	m_address = "";
	m_remark = "";
	m_CardNum = "";
	m_strNotice = "";
	m_passbackstatus = NONE_DEFINED;
	m_strUserMsg = "";
	m_strIndexNo = "";
	
	m_lcCardNum.DeleteAllItems();
	// 지문 정보 초기화
	SAFE_DELETE(m_curFIR.TextFIR);

	// 지문 이미지 초기화
	for(int i=0; i<10; i++) fpImage[i].imgLen = 0;

	// 사진 이미지 초기화
	SAFE_DELETE(m_pRegPictureData);
	m_img.Destroy();
	DisplayPicture();
	UpdateData(FALSE);

	// 설정에 따른 변경값 적용
	OnSelchangeCbOptDateLimit();
	EnableAccessMeasure();
	OnSelchangeCbAuthority();
	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::RefreshData(long id)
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
			d_userStatus = 0;

			str.Format("where L_Id = %d", d_id);
			retVal = theApp.udb.dbRecordRead("tUser", 21, str,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
						"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
						"C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
						"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof d_optdatelimit, &l_optdatelimit,
						"C_DateLimit", COL_CHAR, d_datelimit, sizeof d_datelimit, &l_datelimit,
						"L_AccessType", COL_LONG, &d_accesstype, sizeof d_accesstype, &l_accesstype,
						"C_Password", COL_VCHAR, d_password, sizeof d_password, &l_password,
						"L_Identify", COL_LONG, &d_identify, sizeof d_identify, &l_identify, 
						"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof d_verifylevel, &l_verifylevel,
						"C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
						"C_PassbackStatus", COL_CHAR, d_passbackstatus, sizeof d_passbackstatus, &l_passbackstatus,
						"L_IsNotice", COL_LONG, &d_isnotice, sizeof d_isnotice, &l_isnotice,
						"C_UserMessage", COL_VCHAR, d_usermsg, sizeof d_usermsg, &l_usermsg,
						"C_RemotePW", COL_VCHAR, d_remotepwd, sizeof d_remotepwd, &l_remotepwd,
						"L_LogonLocked", COL_LONG, &d_logonlocked, sizeof d_logonlocked, &l_logonlocked,
						"C_Notice", COL_VCHAR, d_notice, sizeof d_notice, &l_notice,
						"L_UserStatus", COL_LONG, &d_userStatus, sizeof d_userStatus, &l_userStatus,
						"L_UserAccess", COL_LONG, &d_userAccess, sizeof d_userAccess, &l_userAccess,
						"L_UserHost", COL_LONG, &d_userHost, sizeof d_userHost, &l_userHost,
						"L_UserOverride", COL_LONG, &d_userOverride, sizeof d_userOverride, &l_userOverride);

			if(retVal == RSP_NODATA)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_ID));
				// 관련 자료들 모두 삭제
				str.Format("where L_UID = %d", d_id);
				theApp.udb.dbRecordDelete("tEmploye", str);
				theApp.udb.dbRecordDelete("iUserFinger", str);
				theApp.udb.dbRecordDelete("iUserFpImage", str);
				theApp.udb.dbRecordDelete("iUserCard", str);
				theApp.udb.dbRecordDelete("iUserPicture", str);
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

		// [iUserCard] 에서 정보 얻기(리스트에 직접 처리함.)
		if(bResult)
		{
			m_CardNum = "";
			m_lcCardNum.DeleteAllItems();

			str.Format("where L_UID = %d", d_id);
			retVal = theApp.udb.dbFetchRead("iUserCard", 1, str, 
				"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
			while(retVal == RSP_OK)
			{
				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					l_cardnum = m_lcCardNum.InsertItem(0, d_cardnum);
				}
				else if(retVal == RSP_NODATA)
				{
					l_cardnum = 0;
				}
			}
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[FR:iUserCard] Fail to Refresh Employe");
				bResult = false;
			}
			retVal = theApp.udb.dbFetchEnd();
		}

		// [iUserFinger] 에서 지문 정보 얻기
		if(bResult)
		{
			str.Format("where L_UId = %d", d_id);
			retVal = theApp.udb.dbRecordRead("iUserFinger", 2, str,
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
			if(retVal == RSP_NODATA)
			{
				//AfxMessageBox("[R:iUserFinger] Missmatch Data");
				//bResult = false;
				l_textfir = 0;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserFinger] Fail to Refresh Employe");
				bResult = false;
			}
		}
		// [iUserFpImage] 에서 지문 이미지 얻기
		if(bResult)
		{
			long	d_fingerID;			long l_fingerID;
			long	d_imgWidth;			long l_imgWidth;
			long	d_imgHeight;		long l_imgHeight;
			BYTE	d_imgData[SIZE_FPIMAGE];	long l_imgData;

			str.Format("where L_UID = %d", d_id);
			retVal = theApp.udb.dbFetchRead("iUserFpImage", 4, str, 
				"L_FingerID", COL_LONG, &d_fingerID, sizeof(d_fingerID), &l_fingerID,
				"L_ImgWidth", COL_LONG, &d_imgWidth, sizeof(d_imgWidth), &l_imgWidth,
				"L_ImgHeight", COL_LONG, &d_imgHeight, sizeof(d_imgHeight), &l_imgHeight,
				"B_imgData", COL_LVBINARY, d_imgData, sizeof(d_imgData), &l_imgData);
			while(retVal == RSP_OK)
			{
				memset(d_imgData, 0x00, sizeof(d_imgData));
				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					if(d_fingerID >= 0 && d_fingerID <= 9)
					{
						fpImage[d_fingerID].imgW = d_imgWidth;
						fpImage[d_fingerID].imgH = d_imgHeight;
						memcpy(fpImage[d_fingerID].pImage, d_imgData, l_imgData);
						fpImage[d_fingerID].imgLen = l_imgData;
					}
				}
			}
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[FR:iUserFpImage] Fail to get User_FpImage.!!!");
				bResult = false;
			}
			retVal = theApp.udb.dbFetchEnd();
		}
		// [iUserPicture]  에서 사진 정보 얻기
		if(bResult)
		{
			str.Format("where L_UId = %d", d_id);
			retVal = theApp.udb.dbRecordRead("iUserPicture", 1, str,
						"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
			if(retVal == RSP_NODATA)
			{
				l_picture = 0;
				//AfxMessageBox("[R:iUserPicture] Missmatch Data");
				//bResult = false;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserPicture] Fail to Refresh Employe");
				bResult = false;
			}
		}
	}
	// View에 사원 Data Setting
	SetDataToView();
	UpdateData(FALSE);
	return;
}

void CInfoEmployeDlg_Shoprite::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.uidCipher);
	m_name = d_name;
	str = d_regdate;
	if(str.GetLength() == 14)
		m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
	else
		m_regdate = COleDateTime::GetCurrentTime();
	m_unique = d_unique;

	if(d_userStatus == 1) m_userStatus = TXT_USER_STATUS1;
	else m_userStatus = TXT_USER_STATUS0;
	m_userAccess = d_userAccess;
	m_userHost = d_userHost;
	m_userOverride = d_userOverride;


	m_accesstype = d_accesstype;
	m_pwd0 = m_pwd1 = d_password;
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
	m_accesstype = d_accesstype;
	m_identify = d_identify;
	m_registLevel.Format("%d", g_InitInfo0.SecurityLevelForEnroll);
	m_verifyLevel.Format("%d", d_verifylevel);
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
	m_strUserMsg = d_usermsg;
	m_strIndexNo = d_indexno;

	// 카드부분 직접 리스트에서 컨트롤 함.

	// 지문 데이타 처리
	m_curFIR.IsWideChar = d_iswidechar;
	SAFE_DELETE(m_curFIR.TextFIR);

	if(l_textfir > 0)
	{
		m_curFIR.TextFIR = (UCBioAPI_CHAR_PTR)new BYTE[l_textfir+1]; // NULL Terminat
		memcpy(m_curFIR.TextFIR, d_textfir, l_textfir);
		m_curFIR.TextFIR[l_textfir] = 0x00; //Null Terminate
	}

	// 사진 데이타 처리
	SAFE_DELETE(m_pRegPictureData);// 기존 사진 삭제
	m_img.Destroy();
	
	if(IsValidPicture(d_picture, l_picture))
	{
		m_nRegPictureLen = l_picture-sizeof(PICTURE_HEADER);
		m_pRegPictureData = (char *) new BYTE[m_nRegPictureLen]; 
		memcpy(m_pRegPictureData, &d_picture[sizeof(PICTURE_HEADER)], m_nRegPictureLen);
		m_img.Load((BYTE*)m_pRegPictureData, m_nRegPictureLen, IMG_JPG);
	}
	DisplayPicture();
	UpdateData(FALSE);

	// 설정에 따른 변경값 적용
	OnSelchangeCbOptDateLimit();
	EnableAccessMeasure();
	OnSelchangeCbAuthority();

	//안티패스백 상태
	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::GetDataFromView()
{
	UpdateData(TRUE);
	
	m_regdate = COleDateTime::GetCurrentTime(); // 추가,수정시 항상 현재시간으로 셋팅(동기화 기준됨)

	d_id = atoi(m_id); l_id = 4;
	l_name = sprintf(d_name, m_name);
	l_password = sprintf(d_password, m_pwd0);
	
	if(sc.encryptedUserinfo)
	{
		char szTemp[65]; memset(szTemp,0,sizeof szTemp);		
		EncrytoString(szTemp, m_pwd2);
		l_remotepwd = sprintf(d_remotepwd, szTemp);
	}
	else
		l_remotepwd = sprintf(d_remotepwd, m_pwd2);
		
	l_unique = sprintf(d_unique, m_unique);

	if(m_userStatus == TXT_USER_STATUS1) d_userStatus = 1;
	else d_userStatus = 0;
	l_userStatus = 4;
	d_userAccess = (m_userAccess ? 1 : 0); l_userAccess = 4;
	d_userHost = (m_userHost ? 1 : 0); l_userHost = 4;
	d_userOverride = (m_userOverride ? 1 : 0); l_userOverride = 4;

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
	l_accessgroup= sprintf(d_accessgroup, m_accessgroup.Mid(0,4));
	l_work = sprintf(d_work, m_work.Mid(0,4));
	l_meal = sprintf(d_meal, m_meal.Mid(0,4));
	l_money = sprintf(d_money, m_money.Mid(0,4));
	l_phone = sprintf(d_phone, m_phone);
	l_email = sprintf(d_email, m_email);
	l_address = sprintf(d_address, m_address);
	l_remark = sprintf(d_remark, m_remark);
	l_notice = sprintf(d_notice, m_strNotice);
	l_passbackstatus = sprintf(d_passbackstatus, m_passbackstatus.Mid(0,4));
	d_accesstype = m_accesstype; l_accesstype = 4;
	l_usermsg = sprintf(d_usermsg, m_strUserMsg);
	l_indexno = sprintf(d_indexno, m_strIndexNo);

	d_identify = m_identify; l_identify = 4;
	d_isnotice = m_IsNotice; l_isnotice = 4;
	d_verifylevel = atol(m_verifyLevel); l_verifylevel = 4;
	d_blacklist = 0;	l_blacklist = 4;

	// 카드번호 부분 리스트에서 직접 컨트롤 함.
	// 지문 데이타 얻기
	d_iswidechar = m_curFIR.IsWideChar; l_iswidechar = 4;
	if(m_curFIR.TextFIR != NULL) // 지문 정보 있음
	{
		l_textfir = strlen(m_curFIR.TextFIR);
		if(l_textfir > SIZE_FINGER)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVER_FPDATASIZE));
			memset(d_textfir, 0, sizeof(d_textfir));
			l_textfir = 0;
		}
		else
		{
			memcpy(d_textfir, m_curFIR.TextFIR, l_textfir);
		}
	}
	else
	{
		l_textfir = 0;
	}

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
	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::OnBtClose() 
{
	EndDialog(0);
}

bool CInfoEmployeDlg_Shoprite::CheckValidInput(BYTE type)
{
	// 필수 입력 Check
	switch(type)
	{
	case JOB_PROC_INSERT:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return false;
		}
		// 방문객 ID범위 있으면 Visitor Area Check
		/*
		if(sc.maxVid > 0 && (atoi(m_id) >= sc.minVid && atoi(m_id) <= sc.maxVid))
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDOVERSCOPE));
			return false;
		}
		*/
		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			return false;
		}
		break;
	case JOB_PROC_MODIFY:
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

bool CInfoEmployeDlg_Shoprite::CheckAdminPassword()
{
	switch(m_accesstype)
	{
	case 2:		// 비밀번호
	case 6:		// 카드 or 비번
	case 7:		// 카드 and 비번
	case 9:		// (ID or 카드) and 비번
	case 10:	// 지문 and 비번
	case 11:	// 지문 or 비번
	case 12:	// 카드 and 비번 and 지문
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
		break;
	}
	return true;
	
}

bool CInfoEmployeDlg_Shoprite::CheckAccessMeasure()
{
	// 인증 수단 체크 ==> 지문사용자가 아니면 지문 정보 지워버리자(유사지문 체크시 문제가됨)
	switch(m_accesstype)
	{
	case 0:		// 지문
		if(m_curFIR.TextFIR == NULL) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		break;
	case 1:		// 지문카드(카드 시리얼번호는 카드 발급때 읽어서 추가함
		if(m_curFIR.TextFIR == NULL) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		break;
	case 2:		// 비밀번호
		if(m_pwd0.GetLength() == 0) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		// 지문 정보 초기화
		SAFE_DELETE(m_curFIR.TextFIR);
		break;
	case 3:		// 카드
		if(m_lcCardNum.GetItemCount() == 0) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		// 지문 정보 초기화
		SAFE_DELETE(m_curFIR.TextFIR);
		break;
	case 4:		// 카드 or 지문
		if((m_lcCardNum.GetItemCount() == 0) && (m_curFIR.TextFIR == NULL)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		break;
	case 5:		// 카드 and 지문
		if((m_lcCardNum.GetItemCount() == 0) || (m_curFIR.TextFIR == NULL)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		break;
	case 6:		// 카드 or 비번
		if((m_lcCardNum.GetItemCount() == 0) && (m_pwd0.GetLength() == 0)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		// 지문 정보 초기화
		SAFE_DELETE(m_curFIR.TextFIR);
		break;
	case 7:		// 카드 and 비번
		if((m_lcCardNum.GetItemCount() == 0) || (m_pwd0.GetLength() == 0)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		// 지문 정보 초기화
		SAFE_DELETE(m_curFIR.TextFIR);
		break;
	case 8:		// (ID or 카드) and 지문
		if(m_curFIR.TextFIR == NULL) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		break;
	case 9:		// (ID or 카드) and 비번
		if(m_pwd0.GetLength() == 0) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		// 지문 정보 초기화
		SAFE_DELETE(m_curFIR.TextFIR);
		break;
	case 10:	// 지문 and 비번
		if((m_curFIR.TextFIR == NULL) || (m_pwd0.GetLength() == 0)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		break;
	case 11:	// 지문 or 비번
		if((m_curFIR.TextFIR == NULL) && (m_pwd0.GetLength() == 0)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		break;
	case 12:	// 카드 and 비번 and 지문
		if((m_lcCardNum.GetItemCount() == 0) || (m_pwd0.GetLength() == 0) || (m_curFIR.TextFIR == NULL)) 
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESSTYPE));return false;}
		if(m_pwd0 != m_pwd1)
		{AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));return false;}
		break;
	}
	return true;
}

bool CInfoEmployeDlg_Shoprite::CheckDuplicateCardNumber()
{
	long	uid;
	char	name[SIZE_NAME+1];
	long	len;
	char	wq[1024];
	long	blacklist;
	CString	strCard, strMsg;
	int count = m_lcCardNum.GetItemCount();
	for(int i=0; i<count; i++)
	{
		blacklist = 0;

		strCard = m_lcCardNum.GetItemText(i, 0);
		sprintf(wq, "where a.L_ID = b.L_UID and b.C_CardNum = '%s' and b.L_UID <> %d", strCard, atol(m_id));
		BYTE retVal = theApp.udb.dbRecordRead("tUser a, iUserCard b", 3, wq,
					"a.L_ID", COL_LONG, &uid, sizeof uid, &len,
					"a.L_Blacklist", COL_LONG, &blacklist, sizeof blacklist, &len,
					"a.C_Name", COL_VCHAR, name, sizeof name, &len);
		if(retVal == RSP_OK)
		{
			if(sc.blacklist != false && blacklist == 1)
			{
				strMsg.Format(theApp.multiLang->GetTextItem(TDF_BLACKLIST_CARDINFO), Val2Str(uid, sc.uidCipher), name, strCard);
				strMsg = "\n" + strMsg;
				strMsg = theApp.multiLang->GetTextItem(TDS_BLACKLIST_CARD) + strMsg;
			}
			else
			{
				strMsg.Format("[CARD:%s][USER:%s-%s] %s", strCard, Val2Str(uid, sc.uidCipher), name, theApp.multiLang->GetTextItem(TDS_FAIL_CARDDUPLICATE));
			}
			AfxMessageBox(strMsg);
			return false;
		}
		else if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:tUser,iUserCard] Fail to check duplicate card of Employe");
			return false;
		}
		else // NoData
		{
		}
	}
	return true;
}

void CInfoEmployeDlg_Shoprite::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	DisplayPicture();
}


void CInfoEmployeDlg_Shoprite::EnableAccessMeasure()
{
	UpdateData(TRUE);

	switch(m_accesstype)
	{
		case 0: // FP
			EnableFP(TRUE);
			EnablePW(FALSE);
			EnableCard(FALSE);
			break;
		case 1: // FpCard
			EnableFP(TRUE);			// 지문카드 2006.12.14
			EnablePW(FALSE);
			EnableCard(FALSE);
			break;
		case 2: // PW
			EnableFP(FALSE);
			EnablePW(TRUE);
			EnableCard(FALSE);
			break;
		case 3: // Card
			EnableFP(FALSE);
			EnablePW(FALSE);
			EnableCard(TRUE);
			break;
		case 4: // Card or FP
			EnableFP(TRUE);
			EnablePW(FALSE);
			EnableCard(TRUE);
			break;
		case 5: // Card and FP
			EnableFP(TRUE);
			EnablePW(FALSE);
			EnableCard(TRUE);
			m_identify = FALSE;
			::EnableWindow(GetDlgItem(IDC_CH_IDENTIFY)->m_hWnd, FALSE);
			UpdateData(FALSE);
			break;
		case 6: // Card or PW
			EnableFP(FALSE);
			EnablePW(TRUE);
			EnableCard(TRUE);
			break;
		case 7: // Card and PW
			EnableFP(FALSE);
			EnablePW(TRUE);
			EnableCard(TRUE);
			break;
		case 8: // (ID and FP) or (Card and FP)
			EnableFP(TRUE);
			EnablePW(FALSE);
			EnableCard(TRUE);
			m_identify = FALSE;
			::EnableWindow(GetDlgItem(IDC_CH_IDENTIFY)->m_hWnd, FALSE);
			UpdateData(FALSE);
			break;
		case 9: // (ID and PW) or (Card and PW)
			EnableFP(FALSE);
			EnablePW(TRUE);
			EnableCard(TRUE);
			break;
		case 10:
		case 11:
			EnableFP(TRUE);
			EnablePW(TRUE);
			EnableCard(FALSE);
			break;
		case 12:
			EnableFP(TRUE);
			EnablePW(TRUE);
			EnableCard(TRUE);
			break;

	}
}

void CInfoEmployeDlg_Shoprite::OnBtFpinput() 
{
	UpdateData(TRUE);

	sc.EnrollUserID = atol(m_id); // 유사지문 체크를 위함

	UCBioAPI_FIR_HANDLE hNewFIR;

	UCBioAPI_INPUT_FIR *pInFIR = NULL, inFIR;
	if(m_curFIR.TextFIR != NULL)
	{
		inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
		inFIR.InputFIR.TextFIR = &m_curFIR;
		pInFIR = &inFIR;
	}

	UCBioAPI_RETURN err;

	if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
	{
		if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
		{
			sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
		}
		else
		{
			BSPErrorMsg(_T("Failed to open device!"), err);
			//return; // 등록기 없어도 지문 등록 상태 확인하도록 SDK 수정됨. 2011.08.10 이재우
		}
	}

	UCBioAPI_FIR_HANDLE			m_hAuditData = NULL;
	err = UCBioAPI_Enroll(sc.hUCBioAPI, pInFIR, &hNewFIR, NULL, UCBioAPI_USE_DEFAULT_TIMEOUT, &m_hAuditData, NULL);
	
	if (err == UCBioAPIERROR_NONE) // Normal Fp Input
	{

		UCBioAPI_FIR_TEXTENCODE	tempFIR;
		UCBioAPI_GetTextFIRFromHandle(hNewFIR, &tempFIR, UCBioAPI_FALSE);

		// 데이타 카피해둠(NULL포함)
		m_curFIR.IsWideChar = tempFIR.IsWideChar;
		UINT nStringLength = strlen(tempFIR.TextFIR) + 1; // NULL포함
		SAFE_DELETE(m_curFIR.TextFIR);
		m_curFIR.TextFIR = (UCBioAPI_CHAR_PTR)new BYTE[nStringLength];
		memcpy(m_curFIR.TextFIR, tempFIR.TextFIR, nStringLength);

		UCBioAPI_INPUT_FIR inputFIR;

		inputFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
		inputFIR.InputFIR.FIRinBSP = &m_hAuditData;

		UCBioAPI_EXPORT_AUDIT_DATA exportAuditData;
		err = UCBioAPI_AuditFIRToImage(sc.hUCBioAPI, &inputFIR, &exportAuditData);

		// 지문 이미지 저장
		BYTE	imgBlank[SIZE_FPIMAGE] = {0,};
		long	imgLen = 0;
		if(err == UCBioAPIERROR_NONE)
		{
			for(int i = 0; i < exportAuditData.FingerNum; i ++)
			{
				long fingerID = exportAuditData.AuditData[i].FingerID -1; // 1~10 ==> 0~9
				long imgLen = 0;
				for(int j = 0; j < exportAuditData.SamplesPerFinger; j ++)
				{
					fpImage[fingerID].imgW = exportAuditData.ImageWidth;
					fpImage[fingerID].imgH = exportAuditData.ImageHeight;
					long imgSize = exportAuditData.ImageWidth * exportAuditData.ImageHeight;
					if(memcmp(exportAuditData.AuditData[i].Image[j].Data, imgBlank, imgSize)) // 이미지 있음 ==> 자료 보관
					{
						memcpy(&fpImage[fingerID].pImage[imgLen], exportAuditData.AuditData[i].Image[j].Data, imgSize);
						imgLen += imgSize;
						fpImage[fingerID].imgLen = imgLen;
					}
				}
			}

			UCBioAPI_FreeExportAuditData(&exportAuditData);
			if ( m_hAuditData )
			{
			  UCBioAPI_FreeFIRHandle(m_hAuditData);
			  m_hAuditData = UCBioAPI_INVALID_HANDLE;
			}		
		}

		// 관련 자료 삭제
		UCBioAPI_FreeTextFIR(&tempFIR);
		UCBioAPI_FreeFIRHandle(hNewFIR);
		
		m_ChangedFinger = TRUE;
	}
	else if(err == UCBioAPIERROR_USER_CANCEL) // 사용자 Cancel
	{
		// 기냥 통과
	}
	else // Error
	{
		BSPErrorMsg(_T("Failed to get enroll data!"), err);
	}
	return;
}

void CInfoEmployeDlg_Shoprite::OnBtFpDelete() 
{
	UpdateData(TRUE);

	m_ChangedFinger = TRUE;
	SAFE_DELETE(m_curFIR.TextFIR);

	return;
}

void CInfoEmployeDlg_Shoprite::OnSelchangeCbAccessType() 
{
	// TODO: Add your control notification handler code here
	EnableAccessMeasure();
}


void CInfoEmployeDlg_Shoprite::EnableFP(BOOL bFlag)
{
	::EnableWindow(GetDlgItem(IDC_BT_FPINPUT)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_CH_IDENTIFY)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_CB_VERIFYLEVEL)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_CB_REGISTLEVEL)->m_hWnd, bFlag);
}

void CInfoEmployeDlg_Shoprite::EnablePW(BOOL bFlag)
{
	::EnableWindow(GetDlgItem(IDC_ED_PWD0)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_ED_PWD1)->m_hWnd, bFlag);
}

void CInfoEmployeDlg_Shoprite::EnableCard(BOOL bFlag)
{
	::EnableWindow(GetDlgItem(IDC_ED_CARDNUM)->m_hWnd, bFlag);
	GetDlgItem(IDC_LC_CARDNUM)->EnableWindow(bFlag);
	GetDlgItem(IDC_BT_CARD_READ)->EnableWindow(bFlag);
	GetDlgItem(IDC_BT_CARD_INSERT)->EnableWindow(bFlag);
	GetDlgItem(IDC_BT_CARD_DELETE)->EnableWindow(bFlag);
}

HBRUSH CInfoEmployeDlg_Shoprite::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CInfoEmployeDlg_Shoprite::OnBtCapture() 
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

void CInfoEmployeDlg_Shoprite::OnBtRegPicture() 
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

void CInfoEmployeDlg_Shoprite::OnBtDelPicture() 
{
	SAFE_DELETE(m_pRegPictureData);
	m_nRegPictureLen = 0;
	m_img.Destroy();
	DisplayPicture();
}

void CInfoEmployeDlg_Shoprite::DisplayPicture()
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

void CInfoEmployeDlg_Shoprite::OnSelchangeCbOptDateLimit() 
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

void CInfoEmployeDlg_Shoprite::OnSelchangeCbAuthority() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if(m_authority.Mid(0,4) != NONE_DEFINED) // 관리자 ==> 비밀번호 입력
	{
		::EnableWindow(GetDlgItem(IDC_ED_PWD0)->m_hWnd, TRUE);
		::EnableWindow(GetDlgItem(IDC_ED_PWD1)->m_hWnd, TRUE);
	}
	UpdateData(FALSE);	
}

void CInfoEmployeDlg_Shoprite::OnBtCardRead() 
{
	// 카드 레이아웃 얻어서
	// 일반카드(시리얼인증만), 지문카드는 시리얼번호 읽고
	// 데이타 카드는 레이아웃에 맞춰서 읽어들이자
	// 시리얼 번호 인증에 대해서 형식, 길이를 처리함.(단 미지정 or 지문카드 ==> RF:3,5Decimal, SC:Hexa String로 함.

	long	serialType = 0; // 기본 지정

	BYTE retVal = theApp.udb.dbRecordRead("iCardInfo", 5, "",
			"L_CardSize", COL_LONG, &d_cardsize, sizeof LONG, &l_cardsize,
			"L_CardType", COL_LONG, &d_cardtype, sizeof LONG, &l_cardtype,
			"L_ReadType", COL_LONG, &d_readtype, sizeof LONG, &l_readtype,
			"L_TemplateSize", COL_LONG, &d_templatesize, sizeof LONG, &l_templatesize,
			"L_TemplateCount", COL_LONG, &d_templatecount, sizeof LONG, &l_templatecount);
	if(retVal == RSP_OK)
	{
		serialType = d_templatesize;
		if(d_cardtype == 1) 
		{
			serialType = 0; // 지문카드 ==> 기본으로 처리
		}
		else // 데이타 카드 중 MAD카드도 기본 시리얼로 처리
		{
			if(d_readtype == 2)
			{
				serialType = 0; // MAD 카드 ==> 기본으로 처리
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		serialType = 0; // 없음 ==> 기본으로 처리
	}
	else // RSP_ERROR
	{
		theApp.udb.ErrorMessage("[R:iCardInfo] Fail to Read Card");
		return;
	}

	UCBioAPI_UINT32				nNumDevice = 0;
	UCBioAPI_DEVICE_ID*			pDeviceID;
	UCBioAPI_DEVICE_INFO_EX*	pDeviceInfoEx;
	UCBioAPI_DEVICE_ID			DeviceID = 0;
	
	UCBioAPI_RETURN err = UCBioAPI_EnumerateDevice(sc.hUCBioAPI, &nNumDevice, &pDeviceID, &pDeviceInfoEx);
	if(err == UCBioAPIERROR_NONE)
	{
		for(int i = 0; i < nNumDevice; i++)
		{
			DeviceID = pDeviceID[i];
			break;
		}
	}
	else
	{
		BSPErrorMsg(_T("Failed to open device!"), err);
		return;
	}

	if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
	{
		if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
		{
			sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
		}
		else
		{
			BSPErrorMsg(_T("Failed to open device!"), err);
			return;
		}
	}	
	
	m_CardNum = "Reading...";
	UpdateData(FALSE);
	UpdateWindow();

	m_CardNum = "";

	if(d_cardtype == 0 && d_readtype == 1) // 데이타 카드 ==> Layout 규약에 맞게 데이타 읽자
	{
		// Card Reader Power On
		err = UCBioAPI_SC_RFPowerOn(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
		if(err != UCBioAPIERROR_NONE)
		{
			BSPErrorMsg(_T("Failed to ready Card Reader.!"), err);
			m_CardNum = "Read Error. !!!";
			UpdateData(FALSE);
			return;
		}
		BYTE	keyValue[20];
		BYTE	buff[32];
		WORD	buffLen;
		char	carddata[32];
		// Card Layout 데로 카드 읽어서 Data 완성함.
		retVal = theApp.udb.dbFetchRead("iCardLayout", 6, "order by L_Index",
			"L_Sector", COL_LONG, &d_sector, sizeof LONG, &l_sector,
			"L_Block", COL_LONG, &d_block, sizeof LONG, &l_block,
			"L_Start", COL_LONG, &d_start, sizeof LONG, &l_start,
			"L_Length", COL_LONG, &d_length, sizeof LONG, &l_length,
			"L_KeyType", COL_LONG, &d_keytype, sizeof LONG, &l_keytype,
			"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				StrToHex(d_keyvalue, keyValue, 12);
				//카드 Block 읽어 카드값에 저장
				err = UCBioAPI_SC_ReadBlock(sc.hUCBioAPI, d_keytype, d_sector, d_block, keyValue, buff, &buffLen, UCBioAPI_SC_LED_TOGGLE);
				if (err == UCBioAPIERROR_NONE)
				{
					memset(carddata, 0x00, sizeof carddata);
					strncpy(carddata, (char*)&buff[d_start], d_length);
					m_CardNum += carddata;
				}
				else
				{
					// 기타 에러 상황
					BSPErrorMsg(_T("Failed to get Card Data!!!"), err);
					m_CardNum = "";
				}
			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[FR:iCardLayout] Fail to Read Card");
			m_CardNum = "Read Error. !!!";
		}
		retVal = theApp.udb.dbFetchEnd();
	
		// Card Reader Power OFF
		UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
	}
	else // 일반 시리얼 혹은 지문카드 ==> 시리얼 번호 읽자
	{
		BYTE	buff[SIZE_CARDNUM] = {0,};
		WORD	len=0;
			
		UCBioAPI_RETURN err = UCBioAPI_SC_ReadSerial(sc.hUCBioAPI, buff, &len, UCBioAPI_SC_LED_TOGGLE);
		if (err == UCBioAPIERROR_NONE)
		{
			// 정상 처리
			char sCardNum[SIZE_CARDNUM]={0,};
			if(DeviceID == UCBioAPI_DEVICE_NAME_FOH02RF || DeviceID == UCBioAPI_DEVICE_NAME_FOH02RF_W || DeviceID == UCBioAPI_DEVICE_NAME_FOH02CRF)  // RF 카드리더기
			{
				if(serialType == 0) serialType = 3; // RF 기본 지정 ==> 3,5 Decimal
			}
			else // SC 카드리더기
			{
				if(serialType == 0) serialType = 1; // SC 기본 지정 ==> 8자리 HEX String
			}

			if(serialType == 1) // Hex String
			{
				HexToStr((BYTE*)sCardNum, (BYTE*)buff, len);
			}
			else if(serialType == 2) // Decimal String
			{
				int		idxStart = 0;
				if(len > 4)
				{
					idxStart = len - 4; // 앞부분 날리고 4자리를 Decimal로 표시함.
					len = 4;
				}
				DWORD valSerial = HexToVal(&buff[idxStart], len);
				sprintf(sCardNum, "%010u", valSerial);
			}
			else if(serialType == 3) // 3,5 Decimal
			{
				WORD decimal = 0;
				decimal = buff[3];
				decimal = decimal << 8 | buff[4];
				sprintf(sCardNum, "%03d%05d", buff[2], decimal);
			}
			m_CardNum = sCardNum;
		}
		else if(err == UCBioAPIERROR_SC_NOT_SUPPORTED_DEVICE || err == UCBioAPIERROR_SC_NOT_SUPPORTED_FIRMWARE)
		{
			// 장비 점검 
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_CARDREADER));
			m_CardNum = "";
		}
		else if(err == UCBioAPIERROR_SC_FUNCTION_FAILED)
		{
			// 시간 초과
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_TIMEOVER_CARDREAD));
			m_CardNum = "";
		}
		else
		{
			// 기타 에러 상황
			BSPErrorMsg(_T("Failed to get Card Serial Number!"), err);
			m_CardNum = "";
		}
	}

	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::OnBtCardInsert() 
{
	UpdateData(TRUE);
	if(m_CardNum.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CARDNUMBER));
		return;
	}
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_CardNum.GetBuffer(0);
	int iItem = m_lcCardNum.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CARDNUMBER));
		return;
	}
	if(m_lcCardNum.GetItemCount() >= MAX_REG_CARD)
	{
		CString str;
		str.Format(theApp.multiLang->GetTextItem(TDF_OVER_MAXCARD), MAX_REG_CARD);
		AfxMessageBox(str);
		return;
	}
	m_lcCardNum.InsertItem(0, m_CardNum);

	m_ChangedRFID = TRUE;
	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::OnBtCardDelete() 
{
	UpdateData(TRUE);
	if(m_CardNum.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CARDNUMBER));
		return;
	}
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_CardNum.GetBuffer(0);
	int iItem = m_lcCardNum.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CARDNUMBER));
		return;
	}
	m_lcCardNum.DeleteItem(iItem);
	m_CardNum = "";

	m_ChangedRFID = TRUE;

	UpdateData(FALSE);
}

void CInfoEmployeDlg_Shoprite::OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
		m_CardNum = m_lcCardNum.GetItemText(iItem, 0);
		UpdateData(FALSE);
	}
	*pResult = 0;
}

long CInfoEmployeDlg_Shoprite::GetBlankID()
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
			//if(blankID == sc.minVid) blankID = sc.maxVid+1;
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	if(blankID > MAX_USERIDNUM) blankID = 0;
	return blankID;
}


void CInfoEmployeDlg_Shoprite::OnChangeEdId() 
{
	UpdateData(TRUE);
	if(sc.uniquetype == 1) m_unique = m_id;
	UpdateData(FALSE);
}


void CInfoEmployeDlg_Shoprite::OnBtProcess() 
{
	if(procType == JOB_PROC_INSERT) //사원 추가
	{
		if(sc.logon.auth.regEmploye == 0)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
			return;
		}
		if(OnBtRegist() == true)
		{
			InitializeData();
		}
		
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

bool CInfoEmployeDlg_Shoprite::OnBtRegist() 
{
	COleDateTime dtCurrent = COleDateTime::GetCurrentTime();
	char szPwdUpdateDate[15]; long l_szPwdUpdateDate = 0;
	char szAction[2]; long l_szAction=0;
	long len=4;

	l_szPwdUpdateDate = sprintf(szPwdUpdateDate, "%04d%02d%02d%02d%02d%02d", dtCurrent.GetYear(), dtCurrent.GetMonth(), dtCurrent.GetDay(),
		dtCurrent.GetHour(), dtCurrent.GetMinute(), dtCurrent.GetSecond());

	UpdateData(TRUE);

	if(!CheckValidInput(JOB_PROC_INSERT)) return false;
	if(!CheckAdminPassword()) return false;
//	if(!CheckAccessMeasure()) return false;
	if(!CheckDuplicateCardNumber()) return false;
	if(!CheckRemotePassword()) return false;

	int i = 0;
	int iCount = 0;
	d_id = atol(m_id); l_id = 4;
	CString str;
	int UserID;
	int UserIDLen;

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

		bool bResult = true;

		if(d_accesstype == 1) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
		{
			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD0), MB_YESNO) == IDYES)
			{
				CreateCardData();
			}
		}

		// 사용자 정보 등록
		char lastS1Time[15]; sprintf(lastS1Time, "20010101000000");
		char lastPunchTime[15]; sprintf(lastPunchTime, "20010101000000");
		long lastPunchValue = 0x02; //퇴근 ==> 출근부터 인증
		char wfmS1Time[15]; sprintf(wfmS1Time, "20010101000000");
		char wfmPunchTime[15]; sprintf(wfmPunchTime, "20010101000000");
		long wfmPunchValue = 0x02; //퇴근 ==> 출근부터 인증
		long wfmUploadFlag = 0; // WFM 전송상태(0:전송가능, 1,2,3 : Error대기)

		retVal = theApp.udb.dbRecordWrite("tUser", 31,
					"L_ID", COL_LONG, &d_id, l_id,
					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"L_Type", COL_LONG, &d_type, l_type,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, l_datelimit,
					"L_AccessType", COL_LONG, &d_accesstype, l_accesstype,
					"C_Password", COL_VCHAR, d_password, l_password,
					"L_Identify", COL_LONG, &d_identify, l_identify,
					"L_VerifyLevel", COL_LONG, &d_verifylevel, l_verifylevel,
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
					"C_UserMessage", COL_VCHAR, d_usermsg, l_usermsg,
					"L_Blacklist", COL_LONG, &d_blacklist, l_blacklist,
					"C_RemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
					"L_LogonLocked", COL_LONG, &d_logonlocked, l_logonlocked,
					"C_UdatePassword", COL_CHAR, szPwdUpdateDate, l_szPwdUpdateDate, 
					"C_Notice", COL_VCHAR, d_notice, l_notice,
					"L_UserStatus", COL_LONG, &d_userStatus, l_userStatus,
					"L_UserAccess", COL_LONG, &d_userAccess, l_userAccess,
					"L_UserHost", COL_LONG, &d_userHost, l_userHost,
					"L_UserOverride", COL_LONG, &d_userOverride, l_userOverride,
					"C_LastS1Time", COL_CHAR, lastS1Time, strlen(lastS1Time),
					"C_LastPunchTime", COL_CHAR, lastPunchTime, strlen(lastPunchTime),
					"L_LastPunchValue", COL_LONG, &lastPunchValue, sizeof(LONG),
					"C_WFMS1Time", COL_CHAR, wfmS1Time, strlen(wfmS1Time),
					"C_WFMPunchTime", COL_CHAR, wfmPunchTime, strlen(wfmPunchTime),
					"L_WFMPunchValue", COL_LONG, &wfmPunchValue, sizeof(LONG),
					"L_WFMUploadFlag", COL_LONG, &wfmUploadFlag, sizeof(LONG));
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
					"C_Remark", COL_VCHAR, d_remark, l_remark);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tEmploye] Fail to Regist Employe");
			bResult = false;
			goto labelProcStop;
		}
		
		// 카드 정보 등록(리스트에서 직접 처리함.)
		iCount = m_lcCardNum.GetItemCount();
		for(i=0; i<iCount; i++)
		{
			l_cardnum = m_lcCardNum.GetItemText(i, 0, d_cardnum, sizeof d_cardnum);

			retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
				"C_CardNum", COL_VCHAR, d_cardnum, l_cardnum,
				"L_UID", COL_LONG, &d_id, l_id);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserCard] Fail to Regist Employe");
				bResult = false;
				goto labelProcStop;
			}
		}

		// 지문 정보 등록
		if(l_textfir)
		{
			retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
						"L_UID", COL_LONG, &d_id, l_id,
						"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Employe");
				bResult = false;
				goto labelProcStop;
			}

		}

		// 지문 이미지 저장(각 손가락 이미지 마다 처리)
		for(i=0; i < 10; i++)
		{
			if(fpImage[i].imgLen > 0)
			{
				str.Format("where L_UID = %d and L_FingerID = %d", d_id, i);
				retVal = theApp.udb.dbRecordRead("iUserFpImage", 1, str,
					"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen);
				if(retVal == RSP_OK) // Update
				{
					retVal = theApp.udb.dbRecordUpdate("iUserFpImage", 3, str, 
								"L_ImgWidth", COL_LONG, &fpImage[i].imgW, sizeof(LONG),
								"L_ImgHeight", COL_LONG, &fpImage[i].imgH, sizeof(LONG),
								"B_ImgData", COL_LVBINARY, fpImage[i].pImage, fpImage[i].imgLen);
					if(retVal != RSP_OK)
					{
						theApp.udb.ErrorMessage("[U:iUserFpImage] Fail to update FingerImage.!!!");
						bResult = false;
						goto labelProcStop;
					}
				}
				else if(retVal == RSP_NODATA) // Insert
				{
					retVal = theApp.udb.dbRecordWrite("iUserFpImage", 5,
								"L_UID", COL_LONG, &d_id, l_id,
								"L_FingerID", COL_LONG, &i, sizeof(LONG),
								"L_ImgWidth", COL_LONG, &fpImage[i].imgW, sizeof(LONG),
								"L_ImgHeight", COL_LONG, &fpImage[i].imgH, sizeof(LONG),
								"B_ImgData", COL_LVBINARY, fpImage[i].pImage, fpImage[i].imgLen);
					if(retVal != RSP_OK)
					{
						theApp.udb.ErrorMessage("[W:iUserFpImage] Fail to write FingerImage.!!!");
						bResult = false;
						goto labelProcStop;
					}
				}
				else // Error
				{
					theApp.udb.ErrorMessage("[R:iUserFpImage] Fail to Modify FpImage.!!!!");
					bResult = false;
					goto labelProcStop;
				}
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
			up1.finger = m_ChangedFinger;
			up1.rfid = m_ChangedRFID;
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
			m_ChangedFinger = FALSE;
			m_ChangedRFID = FALSE;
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

BOOL CInfoEmployeDlg_Shoprite::CreateCardData() 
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
	dlg.pFIR = &m_curFIR;
	if(dlg.DoModal())
	{
		m_CardNum = dlg.CardSerial;	// 발급된 카드번호 ==> Card List에 추가
		l_cardnum = sprintf(d_cardnum, "%s", m_CardNum.GetBuffer(0));
		LVFINDINFO	lvfi;
		lvfi.flags = LVFI_STRING;
		lvfi.psz = m_CardNum.GetBuffer(0);
		int iItem = m_lcCardNum.FindItem(&lvfi);
		if(iItem == -1) // Exist
			m_lcCardNum.InsertItem(0, d_cardnum);
		UpdateData(FALSE);
	}
	return 0;
}


void CInfoEmployeDlg_Shoprite::OnBtModifystatus() 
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
	up1.finger = m_ChangedFinger;
	up1.rfid = m_ChangedRFID;

	BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, &up1, 0);
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
}

void CInfoEmployeDlg_Shoprite::OnSelchangeCbRegistlevel() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	g_InitInfo0.SecurityLevelForEnroll = atoi(m_registLevel);
	UCBioAPI_RETURN err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
	if (err != UCBioAPIERROR_NONE) 
	{
		BSPErrorMsg(_T("Failed to set init information!"), err);
	}
	
}

void CInfoEmployeDlg_Shoprite::OnChIdentify() 
{
	// TODO: Add your control notification handler code here
	m_ChangedFinger = TRUE;
}

void CInfoEmployeDlg_Shoprite::OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_date1 > m_date2) m_date2 = m_date1;
	UpdateData(FALSE);
	*pResult = 0;
}

bool CInfoEmployeDlg_Shoprite::OnBtModify()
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
	UpdateData(TRUE);

	if(!CheckValidInput(JOB_PROC_MODIFY)) return false;
	if(!CheckAdminPassword()) return false;
//	if(!CheckAccessMeasure()) return false;
	if(!CheckDuplicateCardNumber()) return false;
	if(!CheckRemotePassword()) return false;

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
		// 브렌치 변경을 체크하기 위해 Old Branch 저장함
		CString strQ;
		char szOldOffice[31]={0,};
		retVal = theApp.udb.dbRecordRead("tEmploye", 1, strQ,
			"C_Office", COL_VCHAR, szOldOffice, sizeof(szOldOffice), &len);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[R:tEmploye] Fail to get old Branch Code.!!!");
			return false;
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
		
		if(d_accesstype == 1) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
		{
			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD0), MB_YESNO) == IDYES)
			{
				CreateCardData();
			}
			
		}
		str.Format("where L_Id = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tUser", 22, str,
					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"L_Type", COL_LONG, &d_type, l_type,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, l_datelimit,
					"L_AccessType", COL_LONG, &d_accesstype, l_accesstype,
					"C_Password", COL_VCHAR, d_password, l_password,
					"L_Identify", COL_LONG, &d_identify, l_identify, 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, l_verifylevel,
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
					"C_UserMessage", COL_VCHAR, d_usermsg, l_usermsg,
					"L_Blacklist", COL_LONG, &d_blacklist, l_blacklist,
					"C_RemotePW", COL_VCHAR, d_remotepwd, l_remotepwd,
					"L_LogonLocked", COL_LONG, &d_logonlocked, l_logonlocked,
					"C_Notice", COL_VCHAR, d_notice, l_notice,
					"L_UserStatus", COL_LONG, &d_userStatus, l_userStatus,
					"L_UserAccess", COL_LONG, &d_userAccess, l_userAccess,
					"L_UserHost", COL_LONG, &d_userHost, l_userHost,
					"L_UserOverride", COL_LONG, &d_userOverride, l_userOverride);
		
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
						"C_OldRemotePW", COL_VCHAR, m_szOriginRemotePwd, strlen(m_szOriginRemotePwd),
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
		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordDelete("iUserCard", str);
		if(retVal != RSP_OK) 
		{
			theApp.udb.ErrorMessage("[D:iUserCard] Fail to Modify Employe");
			bResult = false;
			goto labelProcStop;
		}
		iCount = m_lcCardNum.GetItemCount();
		for(i=0; i<iCount; i++)
		{
			l_cardnum = m_lcCardNum.GetItemText(i, 0, d_cardnum, sizeof d_cardnum);
			retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
				"C_CardNum", COL_VCHAR, d_cardnum, l_cardnum,
				"L_UID", COL_LONG, &d_id, l_id);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserCard] Fail to Modify Employe");
				bResult = false;
				goto labelProcStop;
			}
		}

		// 지문 정보 수정
		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordRead("iUserFinger", 1, str,
			"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen);
		if(retVal == RSP_OK)
		{
			
			if(l_textfir > 0) // 지문이 이미 등록되어 있는경우 Update
			{
				
				retVal = theApp.udb.dbRecordUpdate("iUserFinger", 2, str, 
							"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
							"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);

				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[U:iUserFinger] Fail to Modify Employe");
					bResult = false;
					goto labelProcStop;
				}
			}
			else // 등록된 지문 삭제
			{
				retVal = theApp.udb.dbRecordDelete("iUserFinger", str);
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[D:iUserFinger] Fail to Modify Employe");
					bResult = false;
					goto labelProcStop;
				}
			}
		}
		else if(retVal == RSP_NODATA)
		{
			// 지문이 등록되어 있지 않은 경우 Insert
			if(l_textfir)
			{
				retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
							"L_UID", COL_LONG, &d_id, l_id,
							"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
							"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Employe");
					bResult = false;
					goto labelProcStop;
				}
			}
		}

		// 지문 이미지 저장(각 손가락 이미지 마다 처리)
		for(i=0; i < 10; i++)
		{
			if(fpImage[i].imgLen > 0)
			{
				str.Format("where L_UID = %d and L_FingerID = %d", d_id, i);
				retVal = theApp.udb.dbRecordRead("iUserFpImage", 1, str,
					"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen);
				if(retVal == RSP_OK) // Update
				{
					retVal = theApp.udb.dbRecordUpdate("iUserFpImage", 3, str, 
								"L_ImgWidth", COL_LONG, &fpImage[i].imgW, sizeof(LONG),
								"L_ImgHeight", COL_LONG, &fpImage[i].imgH, sizeof(LONG),
								"B_ImgData", COL_LVBINARY, fpImage[i].pImage, fpImage[i].imgLen);
					if(retVal != RSP_OK)
					{
						theApp.udb.ErrorMessage("[U:iUserFpImage] Fail to update FingerImage.!!!");
						bResult = false;
						goto labelProcStop;
					}
				}
				else if(retVal == RSP_NODATA) // Insert
				{
					retVal = theApp.udb.dbRecordWrite("iUserFpImage", 5,
								"L_UID", COL_LONG, &d_id, l_id,
								"L_FingerID", COL_LONG, &i, sizeof(LONG),
								"L_ImgWidth", COL_LONG, &fpImage[i].imgW, sizeof(LONG),
								"L_ImgHeight", COL_LONG, &fpImage[i].imgH, sizeof(LONG),
								"B_ImgData", COL_LVBINARY, fpImage[i].pImage, fpImage[i].imgLen);
					if(retVal != RSP_OK)
					{
						theApp.udb.ErrorMessage("[W:iUserFpImage] Fail to write FingerImage.!!!");
						bResult = false;
						goto labelProcStop;
					}
				}
				else // Error
				{
					theApp.udb.ErrorMessage("[R:iUserFpImage] Fail to Modify FpImage.!!!!");
					bResult = false;
					goto labelProcStop;
				}
			}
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
			up1.finger = m_ChangedFinger;
			up1.rfid = m_ChangedRFID;
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, &up1, 0);
			m_ChangedFinger = FALSE;
			m_ChangedRFID = FALSE;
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

void CInfoEmployeDlg_Shoprite::OnBtBlacklist() 
{
// 블랙리스트 전환시 작업 내역
// 1. 블랙리스트 전환 및 Home Branch 초기화(미지정으로 변경)
// 2. iUserBranch에서 모두 삭제
// 3. 모든 센터에 블랙리스트 지정 통보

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

		// Home Branch 및 권한 초기화
		strcpy(d_office, NONE_DEFINED);	l_office = strlen(d_office);
		strcpy(d_authority, NONE_DEFINED);	l_authority = strlen(d_authority);

		strQ.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tEmploye", 2, strQ,
					"C_Office", COL_CHAR, d_office, l_office,
					"C_Authority", COL_CHAR, d_authority, l_authority);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tEmploye] Fail to Change Blacklist");
			bResult = false;
			goto labelProcStop;
		}

		// iUserBranch에서 삭제
		strQ.Format("Delete from iUserBranch where L_UID = %d", d_id);
		retVal = theApp.udb.dbExecuteQuery(strQ);
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[U:iUserBranch] Fail to delete for Blacklist.!!!");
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


bool CInfoEmployeDlg_Shoprite::CheckRemotePassword()
{
	char szQuery[10000] = {0,};
	char szMessage[1000] = {0,};
	long nId, len=0;
	BYTE retVal = RSP_ERROR;

		// 관리자인 경우 비밀번호 입력 필수
	if(m_authority.Mid(0,4) == NONE_DEFINED)
		return true;


	if(m_pwd2.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
		GetDlgItem(IDC_ED_PWD2)->SetFocus();
		return false;
	}
	if(m_pwd2 != m_pwd3)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
		GetDlgItem(IDC_ED_PWD2)->SetFocus();
		return false;
	}

	if (m_bInitRemotePwd)
	{
		// 초기화 된것은 아래 조건 무시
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
		sprintf(szQuery, "where L_UID = %d and C_NewRemotePW = '%s' and C_Action <> 'I' ", d_id, m_pwd2.GetBuffer(0));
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

void CInfoEmployeDlg_Shoprite::OnBtInitRmpw()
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


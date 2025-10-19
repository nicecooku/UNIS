// InfoVisitorDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "InfoVisitorDlg.h"
#include "MainFrm.h"
#include "GetVisitedDlg.h"
#include "PacketType.h"
#include "GlobalFunc.h"
#include "IssueCardDlg.h"
#include "Util.h"
#include "ViewVisitor.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "USBCameraDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
extern UCBioAPI_INIT_INFO_0 g_InitInfo0;
/////////////////////////////////////////////////////////////////////////////
// CInfoVisitorDlg

void CInfoVisitorDlg::RefreshControls()
{
	// Text Refresh
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ID));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_SOCIALID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SOCIALID));

	GetDlgItem(IDC_ST_VISITORCOMPANY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISITOR_COMPANY));
	GetDlgItem(IDC_ST_VISITORINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISITOR_INFO));
	GetDlgItem(IDC_ST_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PHONE));
	GetDlgItem(IDC_ST_EMAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EMAIL));
	GetDlgItem(IDC_ST_ADDRESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADDRESS));
	GetDlgItem(IDC_ST_REMARK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OTHER));
	GetDlgItem(IDC_ST_VISITOFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISIT_BRANCH));
	GetDlgItem(IDC_ST_VISITPOST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISIT_DEPARTMENT));

	GetDlgItem(IDC_ST_VISITTARGET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISIT_PERSON));
	GetDlgItem(IDC_ST_VISITGOAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISIT_PURPOSE));
	GetDlgItem(IDC_ST_VISITPERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISIT_PERIOD));
	GetDlgItem(IDC_ST_REGDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGDATE));
	GetDlgItem(IDC_ST_ACCESSGROUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));

	GetDlgItem(IDC_ST_PWD0)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_PWD1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDC_BT_CARD_READ)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARDREADING));
	GetDlgItem(IDC_ST_REGISTLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGISTLEVEL));
	GetDlgItem(IDC_ST_VERIFYLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHLEVEL));
	GetDlgItem(IDC_CH_IDENTIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0));
	GetDlgItem(IDC_ST_LOCATION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCATION));
	GetDlgItem(IDC_BT_MODIFYSTATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	
	GetDlgItem(IDC_BT_FPINPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ENROLL));
	GetDlgItem(IDC_BT_REGPICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_DELPICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_GETVISITED)->SetWindowText(theApp.multiLang->GetTextItem(TDM_VISITOR_SEARCH));
	GetDlgItem(IDC_BT_CARD_READ)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CARD_READING));
	GetDlgItem(IDC_BT_CARD_INSERT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_CARD_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHANGE_BLACKLIST));

	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_CAPTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CAPTURE));
	GetDlgItem(IDC_BT_FPDELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DELETE));

	GetDlgItem(IDC_FR_FACE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FACE_INFO));
	GetDlgItem(IDC_CH_FACE_IDENTIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5));

	
	if(procType == JOB_PROC_INSERT)
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_VISITOR_INSERT));
		GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
		GetDlgItem(IDC_BT_FINISH)->ShowWindow(SW_HIDE);
	}
	else
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_VISITOR_MODIFY));
		GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
		GetDlgItem(IDC_BT_FINISH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_VISIT_FINISH));
	}

	GetDlgItem(IDC_FR_BASICVISITOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_INFO));
	GetDlgItem(IDC_FR_VISIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISIT_INFO));
	GetDlgItem(IDC_FR_METHOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
	GetDlgItem(IDC_FR_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FP_INFO));
	GetDlgItem(IDC_FR_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_INFO));
	GetDlgItem(IDC_FR_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_INFO));
	GetDlgItem(IDC_FR_PICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PICTURE_INFO));

	// Button Refresh
	VERIFY(m_btnFinish.Attach(IDC_BT_FINISH, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnProcess.Attach(IDC_BT_PROCESS, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnFpinput.Attach(IDC_BT_FPINPUT, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnVisit.Attach(IDC_BT_GETVISITED, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnRegPicture.Attach(IDC_BT_REGPICTURE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDelPicture.Attach(IDC_BT_DELPICTURE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCardRead.Attach(IDC_BT_CARD_READ, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCardInsert.Attach(IDC_BT_CARD_INSERT, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCardDelete.Attach(IDC_BT_CARD_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY));

#if 1	//인증수단 확장
	//And OR
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString(_T("OR"));
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString(_T("AND"));
	
//	GetDlgItem(IDC_GB_AUTHTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
	GetDlgItem(IDC_ST_AUTH_COMBINATION)->SetWindowText(theApp.multiLang->GetTextItem(TDC_COMBINATION));
	GetDlgItem(IDC_CH_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FINGERPRINT));
	GetDlgItem(IDC_CH_FPCARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2));
	GetDlgItem(IDC_CH_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_CH_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3));
	GetDlgItem(IDC_CH_MOBILEKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY));

	GetDlgItem(IDC_CH_FPCARD)->ShowWindow(SW_HIDE);
	
	
// 	GetDlgItem(IDC_ST_COUNTRY_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_COUNTRY_CODE));
// 	GetDlgItem(IDC_ST_MOBILE_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILE_NUMBER));
// 	
// 	GetDlgItem(IDC_FR_MOBILEKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY));
// 	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));

// 	m_dtcStart.EnableWindow(FALSE);
// 	m_dtcEnd.EnableWindow(FALSE);
// 	
// 	m_dtStart = CTime::GetCurrentTime();
// 	m_dtEnd = CTime::GetCurrentTime();
// 
// 	d_mobile_keytype = 0;	//임시키 고정

	GetDlgItem(IDC_CH_MOBILEKEY)->ShowWindow(SW_HIDE);
#endif

	
	// Frame Refresh
	/*
	m_frVisit.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frFp.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frVisitor.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frMethod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPicture.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPw.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frCard.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/
}

CInfoVisitorDlg::CInfoVisitorDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoVisitorDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoVisitorDlg)
	m_id = _T("");
	m_name = _T("");
	m_phone = _T("");
	m_remark = _T("");
	m_address = _T("");
	m_fpname = -1;
	m_CardNum = _T("");
	m_unique = _T("");
	m_pwd0 = _T("");
	m_pwd1 = _T("");
	m_date1 = COleDateTime::GetCurrentTime();
	m_date2 = COleDateTime::GetCurrentTime();
	m_company = _T("");
	m_email = _T("");
	m_info = _T("");
	m_identify = FALSE;
	m_registLevel = _T("");
	m_verifyLevel = _T("");
	m_office = _T("");
	m_post = _T("");
	m_goal = _T("");
	m_target = _T("");
	m_regdate = COleDateTime::GetCurrentTime();
	m_accessgroup = _T("");
	m_passbackstatus =  _T("");
	m_Face1toN = FALSE;	
	m_andor = -1;
	m_IsCard = FALSE;
	m_IsFp = FALSE;
	m_IsPw = FALSE;
	m_IsFpCard = FALSE;
//	m_dtStart = 0;
//	m_dtEnd = 0;
//	m_countrycode = _T("");
//	m_mobilephone = _T("");
	m_IsMobileKey = FALSE;
	//}}AFX_DATA_INIT

	m_ChangedFinger = FALSE;
	m_ChangedRFID = FALSE;

#if 1	//인증수단 확장
	m_nAuthTypeSelectCount = 0;
#endif
}

void CInfoVisitorDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoVisitorDlg)
// 	DDX_Control(pDX, IDC_DT_END, m_dtcEnd);
// 	DDX_Control(pDX, IDC_DT_START, m_dtcStart);
	DDX_Control(pDX, IDC_DT_DATE1, m_ctlDate1);
	DDX_Control(pDX, IDC_LC_CARDNUM, m_lcCardNum);
	DDX_Control(pDX, IDC_PICTURE, m_ctlPicture);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDV_MaxChars(pDX, m_name, 30);
	DDX_Text(pDX, IDC_ED_PHONE, m_phone);
	DDV_MaxChars(pDX, m_phone, 255);
	DDX_Text(pDX, IDC_ED_REMARK, m_remark);
	DDV_MaxChars(pDX, m_remark, 255);
	DDX_Text(pDX, IDC_ED_ADDRESS, m_address);
	DDV_MaxChars(pDX, m_address, 255);
	DDX_Text(pDX, IDC_ED_CARDNUM, m_CardNum);
	DDV_MaxChars(pDX, m_CardNum, 24);
	DDX_Text(pDX, IDC_ED_UNIQUE, m_unique);
	DDV_MaxChars(pDX, m_unique, 20);
	DDX_Text(pDX, IDC_ED_PWD0, m_pwd0);
	DDV_MaxChars(pDX, m_pwd0, 8);
	DDX_Text(pDX, IDC_ED_PWD1, m_pwd1);
	DDV_MaxChars(pDX, m_pwd1, 8);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_date1);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE2, m_date2);
	DDX_Text(pDX, IDC_ED_COMPANY, m_company);
	DDV_MaxChars(pDX, m_company, 30);
	DDX_Text(pDX, IDC_ED_EMAIL, m_email);
	DDV_MaxChars(pDX, m_email, 255);
	DDX_Text(pDX, IDC_ED_INFO, m_info);
	DDV_MaxChars(pDX, m_info, 255);
	DDX_Check(pDX, IDC_CH_IDENTIFY, m_identify);
	DDX_CBString(pDX, IDC_CB_REGISTLEVEL, m_registLevel);
	DDX_CBString(pDX, IDC_CB_VERIFYLEVEL, m_verifyLevel);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_office);
	DDX_CBString(pDX, IDC_CB_POST, m_post);
	DDX_Text(pDX, IDC_ED_GOAL, m_goal);
	DDV_MaxChars(pDX, m_goal, 255);
	DDX_Text(pDX, IDC_ED_TARGET, m_target);
	DDV_MaxChars(pDX, m_target, 30);
	DDX_DateTimeCtrl(pDX, IDC_DT_REGDATE, m_regdate);
	DDX_CBString(pDX, IDC_CB_ACCESSGROUP, m_accessgroup);
	DDX_CBString(pDX, IDC_CB_PASSBACKSTATUS, m_passbackstatus);	
	DDX_CBIndex(pDX, IDC_CB_ANDOR, m_andor);
	DDX_Check(pDX, IDC_CH_CARD, m_IsCard);
	DDX_Check(pDX, IDC_CH_FP, m_IsFp);
	DDX_Check(pDX, IDC_CH_PW, m_IsPw);
	DDX_Check(pDX, IDC_CH_FPCARD, m_IsFpCard);
//	DDX_DateTimeCtrl(pDX, IDC_DT_START, m_dtStart);
//	DDX_DateTimeCtrl(pDX, IDC_DT_END, m_dtEnd);
//	DDX_Text(pDX, IDC_ED_COUNTRY_CODE, m_countrycode);
//	DDX_Text(pDX, IDC_ED_MOBILE_PHONE, m_mobilephone);
	DDX_Check(pDX, IDC_CH_MOBILEKEY, m_IsMobileKey);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoVisitorDlg, CDialog)
	//{{AFX_MSG_MAP(CInfoVisitorDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_FPINPUT, OnBtFpinput)
	ON_BN_CLICKED(IDC_BT_CARD_READ, OnBtCardRead)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_GETVISITED, OnBtGetvisited)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_REGPICTURE, OnBtRegPicture)
	ON_BN_CLICKED(IDC_BT_DELPICTURE, OnBtDelPicture)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_CARDNUM, OnItemchangedLcCardnum)
	ON_BN_CLICKED(IDC_BT_CARD_INSERT, OnBtCardInsert)
	ON_BN_CLICKED(IDC_BT_CARD_DELETE, OnBtCardDelete)
	ON_BN_CLICKED(IDC_BT_FINISH, OnBtFinish)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_BN_CLICKED(IDC_BT_MODIFYSTATUS, OnBtModifystatus)
	ON_CBN_SELCHANGE(IDC_CB_REGISTLEVEL, OnSelchangeCbRegistlevel)
	ON_BN_CLICKED(IDC_CH_IDENTIFY, OnChIdentify)
	ON_BN_CLICKED(IDC_BT_CAPTURE, OnBtCapture)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_DATE2, OnDatetimechangeDtDate2)
	ON_BN_CLICKED(IDC_BT_BLACKLIST, OnBtBlacklist)
	ON_BN_CLICKED(IDC_BT_FPDELETE, OnBtFpDelete)
	ON_BN_CLICKED(IDC_CH_CARD, OnChCard)
	ON_BN_CLICKED(IDC_CH_FP, OnChFp)
	ON_BN_CLICKED(IDC_CH_FPCARD, OnChFpcard)
	ON_BN_CLICKED(IDC_CH_PW, OnChPw)
	ON_BN_CLICKED(IDC_CH_MOBILEKEY, OnChMobilekey)
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoVisitorDlg message handlers
BOOL CInfoVisitorDlg::OnInitDialog() 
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
	((CEdit*)GetDlgItem(IDC_ED_CARDNUM))->SetLimitText(SIZE_CARDNUM);
	((CEdit*)GetDlgItem(IDC_ED_PHONE))->SetLimitText(SIZE_PHONE);
	((CEdit*)GetDlgItem(IDC_ED_EMAIL))->SetLimitText(SIZE_EMAIL);
	((CEdit*)GetDlgItem(IDC_ED_ADDRESS))->SetLimitText(SIZE_ADDRESS);
	((CEdit*)GetDlgItem(IDC_ED_REMARK))->SetLimitText(SIZE_REMARK);
	((CEdit*)GetDlgItem(IDC_ED_PWD0))->SetLimitText(SIZE_PASSWORD);
	((CEdit*)GetDlgItem(IDC_ED_PWD1))->SetLimitText(SIZE_PASSWORD);
	((CEdit*)GetDlgItem(IDC_ED_COMPANY))->SetLimitText(SIZE_COMPANY);
	((CEdit*)GetDlgItem(IDC_ED_INFO))->SetLimitText(SIZE_INFO);
	((CEdit*)GetDlgItem(IDC_ED_TARGET))->SetLimitText(SIZE_TARGET);
	((CEdit*)GetDlgItem(IDC_ED_GOAL))->SetLimitText(SIZE_GOAL);

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_REGDATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYMDHMS0));
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE1))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE2))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));

	// 카드리스트 정의
	m_lcCardNum.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcCardNum.InsertColumn(0, "", LVCFMT_LEFT, 200);
	
// 	// 인증방법
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_01_FP);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_02_FP_CARD);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_03_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_04_CD);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_05_CD_OR_FP);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_06_CD_AND_FP);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_07_CD_OR_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_08_CD_AND_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_09_ID_OR_CD_AND_FP);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_10_ID_OR_CD_AND_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_11_FP_AND_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_12_FP_OR_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_13_CD_AND_PW_AND_FP);
	
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_14_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_15_FA_OR_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_16_CD_OR_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_17_FP_OR_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_18_CD_OR_FP_OR_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_19_CD_AND_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_20_ID_FA_OR_CD_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_21_FP_AND_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_22_FA_AND_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_23_CD_AND_FP_AND_FA);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_24_CD_AND_FA_AND_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_25_FP_AND_FA_AND_PW);
// 	((CComboBox*)GetDlgItem(IDC_CB_ACCESSTYPE))->AddString(AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW);
	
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


	m_curFIR.TextFIR = NULL;
	m_pRegPictureData = NULL;

	RefreshContent();


	if(procType == JOB_PROC_INSERT)
	{
		GetDlgItem(IDC_BT_BLACKLIST)->ShowWindow(SW_HIDE);

		InitializeData();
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
	}

	// 권한에 따른 작업여부
	if(sc.logon.auth.mgrScope == 0) // 부서 관리자
	{
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_POST)->EnableWindow(FALSE);
	}
	else if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	}
	// 전체 관리자는 모두 허용
	return TRUE;



}

void CInfoVisitorDlg::OnDestroy() 
{
	// 지문 정보 삭제
	SAFE_DELETE(m_curFIR.TextFIR);

	// 사진 정보 삭제
	SAFE_DELETE(m_pRegPictureData);

	m_img.Destroy();

	CDialog::OnDestroy();
}

void CInfoVisitorDlg::RefreshContent()
{
	GetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), theApp.udb, "cOffice");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_POST), theApp.udb, "cPost");
	SetCodeNameToCombo(GetDlgItem(IDC_CB_ACCESSGROUP), sc.listAccess);
	GetCodeNameToCombo(GetDlgItem(IDC_CB_PASSBACKSTATUS), theApp.udb, "cPassback", "order by c_code");
	
	UpdateData(FALSE);
}

void CInfoVisitorDlg::InitializeData()
{
	RequestBlankID(); // 다음 빈자리 ID 서버에게 요청함 by kks

#if 1	//인증수단 확장
	m_IsFp = 0;
	m_IsFpCard = 0;
	m_IsPw = 0;
	m_IsCard = 0;
	m_IsMobileKey = 0;
	
	m_nAuthTypeSelectCount = 0;
	m_andor = 0;
	EnableFP(FALSE);
	EnablePW(FALSE);
 	EnableCard(FALSE);
//	EnableMobileKey(FALSE);
#endif

	m_name = "";
	m_unique = "";
	m_regdate = COleDateTime::GetCurrentTime();
//	m_accesstype = 0;
	m_pwd0 = m_pwd1 = "";
//	m_accesstype = 0;
	m_date1 = m_date2 = COleDateTime::GetCurrentTime();
	m_identify = TRUE;
	m_registLevel.Format("%d", g_InitInfo0.SecurityLevelForEnroll);
	m_verifyLevel = "0";
	// 로그온에따른 사업장 및 부서 표시
	if(sc.logon.auth.mgrScope == 2) // 전체
	{
		m_office = NONE_DEFINED; // 미지정
		m_post = NONE_DEFINED; // 미지정
	}
	else if(sc.logon.auth.mgrScope == 1) // 사업장
	{
		m_office = sc.logon.cOffice; // 로그온자의 사업장
		m_post = NONE_DEFINED; // 미지정
	}
	else // 부서
	{
		m_office = sc.logon.cOffice; // 로그온자의 사업장
		m_post = sc.logon.cPost; // 로그온자의 부서
	}
	m_accessgroup = NONE_DEFINED; // 미지정
	strOldAccessGroup = NONE_DEFINED;
	m_target = "";
	m_goal = "";
	m_company = "";
	m_info = "";
	m_phone = "";
	m_email = "";
	m_address = "";
	m_remark = "";
	m_CardNum = "";
	m_passbackstatus = NONE_DEFINED;
	m_lcCardNum.DeleteAllItems();

	// 지문 정보 초기화
	SAFE_DELETE(m_curFIR.TextFIR);
	// 사진 이미지 초기화
	SAFE_DELETE(m_pRegPictureData);

	m_img.Destroy();
	DisplayPicture();
	UpdateData(FALSE);
	// 설정에 따른 변경값 적용
	EnableAccessMeasure();
	UpdateData(FALSE);
}

void CInfoVisitorDlg::RefreshData(long id)
{
	if(id > 0) // 기존 사원 정보 셋팅
	{
		d_id = id;
		CString	str;
		bool bResult = true;
		BYTE	retVal;

		// [tUser]에서 정보 얻기
		if(bResult)
		{
			str.Format("where L_Id = %d", d_id);
			retVal = theApp.udb.dbRecordRead("tUser", 13, str,		
// 						//Mobile Key
// 						"C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone,
// 						"C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,
// 						"L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG), &l_mobile_keytype,
// 						"C_StartDate", COL_CHAR, d_startdate, sizeof(d_startdate), &l_startdate,
// 						"C_EndDate", COL_CHAR, d_enddate, sizeof(d_enddate), &l_enddate,

						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
						"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
						"C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
						"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof d_optdatelimit, &l_optdatelimit,
						"C_DateLimit", COL_CHAR, d_datelimit, sizeof d_datelimit, &l_datelimit,
						"L_AuthValue", COL_LONG, &d_authvalue, sizeof d_authvalue, &l_authvalue,
						"C_Password", COL_VCHAR, d_password, sizeof d_password, &l_password,
						"L_Identify", COL_LONG, &d_identify, sizeof d_identify, &l_identify, 
						"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof d_verifylevel, &l_verifylevel,
						"C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
						"C_PassbackStatus", COL_CHAR, d_passbackstatus, sizeof d_passbackstatus, &l_passbackstatus,
						"L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof d_exceptpassback, &l_exceptpassback);//,
						//"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof d_Face1toN, &l_Face1toN);
			
			if(retVal == RSP_NODATA)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
				// 관련 자료들 모두 삭제
				str.Format("where L_UID = %d", d_id);
				theApp.udb.dbRecordDelete("tVisitor", str);
				theApp.udb.dbRecordDelete("iUserFinger", str);
				theApp.udb.dbRecordDelete("iUserCard", str);
				theApp.udb.dbRecordDelete("iUserPicture", str);
				theApp.udb.dbRecordDelete("iUserFace", str);

				bResult = false;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:tUser] Fail to Refresh Visitor");
				bResult = false;
			}
		}

		// [tVisitor] 에서 정보 얻기
		if(bResult)
		{
			str.Format("where L_UId = %d", d_id);
			retVal = theApp.udb.dbRecordRead("tVisitor", 10, str,
						"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
						"C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
						"C_Target", COL_VCHAR, d_target, sizeof d_target, &l_target,
						"C_Goal", COL_VCHAR, d_goal, sizeof d_goal, &l_goal,
						"C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
						"C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info,
						"C_Phone", COL_VCHAR, d_phone, sizeof d_phone, &l_phone,
						"C_Email", COL_VCHAR, d_email, sizeof d_email, &l_email,
						"C_Address", COL_VCHAR, d_address, sizeof d_address, &l_address,
						"C_Remark", COL_VCHAR, d_remark, sizeof d_remark, &l_remark);

			if(retVal == RSP_NODATA)
			{
				AfxMessageBox("[N:tVisitor] Fail to Refresh Visitor");
				bResult = false;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:tVisitor] Fail to Refresh Visitor");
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
			}
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[FR:iUserCard] Fail to Refresh Visitor");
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
				l_textfir = 0;
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserFinger] Fail to Refresh Visitor");
				bResult = false;
			}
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
			}
			else if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[R:iUserPicture] Fail to Refresh Visitor");
				bResult = false;
			}
		}
	}
	// View에 방문자 Data Setting
	SetDataToView();
	return;
}

void CInfoVisitorDlg::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.uidCipher);
	m_name = d_name;
	str = d_regdate;
	if(str.GetLength() > 0)
		m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
	else
		m_regdate= COleDateTime::GetCurrentTime();
	m_unique = d_unique;
//	m_accesstype = d_accesstype;
	m_pwd0 = m_pwd1 = d_password;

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
//	m_accesstype = d_accesstype;
	m_identify = d_identify;
	m_Face1toN = d_Face1toN;
	m_registLevel.Format("%d", g_InitInfo0.SecurityLevelForEnroll);
	m_verifyLevel.Format("%d", d_verifylevel);
	m_office = d_office;
	m_post = d_post;
	m_accessgroup = d_accessgroup;
	strOldAccessGroup = d_accessgroup; // 권한 밖의 출입그룹 지정자의 정보변경시 이전 출입그룹을 그대로 지정해주기 위해 이전코드 보관함.
	m_target = d_target;
	m_goal = d_goal;
	m_company = d_company;
	m_info = d_info;
	m_phone = d_phone;
	m_email = d_email;
	m_address = d_address;
	m_remark = d_remark;
	m_passbackstatus = strlen(d_passbackstatus) ? d_passbackstatus : NONE_DEFINED;

	BYTE auth_ex[2];
	memset(&auth_ex, 0x00, sizeof(auth_ex));
	memcpy(&auth_ex, &d_authvalue, sizeof(auth_ex));

	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	memset(&up, 0x00, sizeof(USER_PROPERTY));	
	memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));

	memcpy(&up, &auth_ex[0], sizeof(USER_PROPERTY));
	memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));

	m_IsFp = up.finger;					m_IsFp ? m_nAuthTypeSelectCount++ : 0;
	m_IsFpCard = up.fpcard;				m_IsFpCard ? m_nAuthTypeSelectCount++ : 0;
	m_IsPw = up.password;				m_IsPw ? m_nAuthTypeSelectCount++ : 0;
	m_IsCard = up.card;					m_IsCard ? m_nAuthTypeSelectCount++ : 0;
//	m_IsFace = up_ex.face;				m_IsFace ? m_nAuthTypeSelectCount++ : 0;
//	m_IsIris = up_ex.iris;				m_IsIris ? m_nAuthTypeSelectCount++ : 0;
	m_IsMobileKey = up_ex.mobilekey;	m_IsMobileKey ? m_nAuthTypeSelectCount++ : 0;
	m_andor = up.operation;


	if(m_nAuthTypeSelectCount == 1 && m_IsFpCard == 1)
	{
		//다른인증수단은 입력제한
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
	}	
	else if(m_nAuthTypeSelectCount == 1 && m_IsMobileKey == 1)
	{
		//다른인증수단은 입력제한
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);
//		GetDlgItem(IDC_CH_FPCARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(TRUE);		
	}
	

// 	//모바일키 처리
// 	if(m_IsMobileKey)
// 	{	
// 		m_dtcStart.EnableWindow(TRUE);
// 		m_dtcEnd.EnableWindow(TRUE);				
// 	}
// 	else
// 	{
// 		m_dtcStart.EnableWindow(FALSE);
// 		m_dtcEnd.EnableWindow(FALSE);				
// 	}

//	m_mobilephone = d_mobilephone;
//	m_countrycode = d_countrycode;
// 	CString strDate;
// 	strDate.Format("%s", d_startdate);
// 	if(strDate.GetLength() == 8)
// 		m_dtStart = CTime(atol(strDate.Mid(0, 4)), atol(strDate.Mid(4, 2)), atol(strDate.Mid(6, 2)), 0, 0, 0);
// 	strDate.Format("%s", d_enddate);
// 	if(strDate.GetLength() == 8)
// 		m_dtEnd = CTime(atol(strDate.Mid(0, 4)), atol(strDate.Mid(4, 2)), atol(strDate.Mid(6, 2)), 0, 0, 0);
	
	
	// 카드부분 직접 리스트에서 컨트롤 함.

	// 지문 데이타 처리
	m_curFIR.IsWideChar = d_iswidechar;
	SAFE_DELETE(m_curFIR.TextFIR);

	if(l_textfir > 0)
	{
		m_curFIR.TextFIR = (UCBioAPI_CHAR_PTR)new BYTE[l_textfir + 1]; // NULL Terminat
		memcpy(m_curFIR.TextFIR, d_textfir, l_textfir);
		m_curFIR.TextFIR[l_textfir] = 0x00; //Null Terminal
	}
	// 사진 데이타 처리
	SAFE_DELETE(m_pRegPictureData);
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
	EnableAccessMeasure();
	UpdateData(FALSE);
}

void CInfoVisitorDlg::GetDataFromView()
{
	UpdateData(TRUE);
	d_id = atoi(m_id); l_id = 4;
	l_name = sprintf(d_name, m_name);
	l_password = sprintf(d_password, m_pwd0);
	l_unique = sprintf(d_unique, m_unique);
	l_target = sprintf(d_target, m_target);
	d_type = USER_VISITOR; 0; l_type = 4;

	d_optdatelimit = 1; l_optdatelimit = 4; // 무조건 방문 기간 제한
	l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", 
		m_date1.GetYear(), m_date1.GetMonth(), m_date1.GetDay(),
		m_date2.GetYear(), m_date2.GetMonth(), m_date2.GetDay());
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
		m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
		m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());
	l_office = sprintf(d_office, m_office.Left(GetCodeSize(m_office)));
	l_post = sprintf(d_post, m_post.Left(GetCodeSize(m_post)));
	// 관리권한 밖의 출입그룹으로 이미 지정된 경우 Combo에서 선택되지 않고 넘어옴 ==> 이전값 그대로 유지시켜 줌
	if(m_accessgroup == "") l_accessgroup = sprintf(d_accessgroup, strOldAccessGroup);
	else l_accessgroup= sprintf(d_accessgroup, m_accessgroup.Mid(0,4));
	l_company = sprintf(d_company, m_company);
	l_info = sprintf(d_info, m_info);
	l_goal = sprintf(d_goal, m_goal);
	l_phone = sprintf(d_phone, m_phone);
	l_email = sprintf(d_email, m_email);
	l_address = sprintf(d_address, m_address);
	l_remark = sprintf(d_remark, m_remark);
	l_passbackstatus = sprintf(d_passbackstatus, m_passbackstatus.Mid(0,4));

//	d_accesstype = m_accesstype; l_accesstype = 4;
	d_identify = m_identify; l_identify = 4;
	d_Face1toN = m_Face1toN; l_Face1toN = 4;
	d_verifylevel = atol(m_verifyLevel); l_verifylevel = 4;
	d_blacklist = 0; l_blacklist = 4;
	d_exceptpassback = 0; l_exceptpassback = 4; // 방문객은 안티패스백 예외 없음

#if 1	//인증수단 확장
	BYTE data[2];
	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	memset(&data, 0x00, sizeof(data));
	memset(&up, 0x00, sizeof(USER_PROPERTY));
	memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));
	up.identify = m_identify;
	up.operation = m_andor;
	up.card = m_IsCard;
	up.password = m_IsPw;
	up.fpcard = m_IsFpCard;
	up.finger = m_IsFp;
	up_ex.mobilekey = m_IsMobileKey;
	memcpy(&data[0], &up, sizeof(USER_PROPERTY));
	memcpy(&data[1], &up_ex, sizeof(USER_PROPERTY));
	d_authvalue = data[0] << 0;
	d_authvalue += data[1] << 8;
	l_authvalue = 4;
#endif


	// 카드번호 부분 리스트에서 직접 컨트롤 함.
	// 지문 데이타 얻기
	d_iswidechar = m_curFIR.IsWideChar; l_iswidechar = 4;
	if(m_curFIR.TextFIR != NULL) // 지문 정보 있음
	{
		l_textfir = strlen(m_curFIR.TextFIR);
		if(l_textfir > SIZE_FINGER)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVER_FPDATASIZE));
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

// 	//모바일키
// 	l_mobilephone = sprintf(d_mobilephone, m_mobilephone);
// 	l_countrycode = sprintf(d_countrycode, m_countrycode);
// 	sprintf(d_startdate, "%04d%02d%02d", m_dtStart.GetYear(), m_dtStart.GetMonth(), m_dtStart.GetDay());
// 	sprintf(d_enddate, "%04d%02d%02d", m_dtEnd.GetYear(), m_dtEnd.GetMonth(), m_dtEnd.GetDay());
}

void CInfoVisitorDlg::OnBtClose() 
{
	EndDialog(0);
}

bool CInfoVisitorDlg::CheckValidInput(BYTE type)
{
// 방문객 범위 지정 있음
	if(sc.useVid == TRUE)
	{
		if(sc.maxVid > 0 && (atoi(m_id) < sc.minVid || atoi(m_id) > sc.maxVid))
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}
	}
	// 필수 입력 Check
	switch(type)
	{
	case JOB_PROC_INSERT:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}
		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			return FALSE;
		}
		
		if(!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
		if(m_date1 > m_date2) { m_ctlDate1.SetFocus(); AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OUTOF_AREA)); return false;}

		break;
	case JOB_PROC_MODIFY:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}

		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			return FALSE;
		}
		
		if(!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
		if(m_date1 > m_date2) { m_ctlDate1.SetFocus(); AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OUTOF_AREA)); return false;}
		break;
	case JOB_PROC_DELETE:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}
		break;
	}
	return TRUE;
}

bool CInfoVisitorDlg::CheckAccessMeasure()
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
// 		if(m_curFIR.TextFIR != NULL){free(m_curFIR.TextFIR);m_curFIR.TextFIR = NULL;}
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

bool CInfoVisitorDlg::CheckDuplicateCardNumber()
{
	long	uid;
	char	name[SIZE_NAME+1];
	long	len;
	char	wq[1024];
	CString	strCard, strMsg;
	int count = m_lcCardNum.GetItemCount();
	for(int i=0; i<count; i++)
	{
		strCard = m_lcCardNum.GetItemText(i, 0);
		sprintf(wq, "where a.L_ID = b.L_UID and b.C_CardNum = '%s' and b.L_UID <> %d", strCard, atol(m_id));
		BYTE retVal = theApp.udb.dbRecordRead("tUser a, iUserCard b", 2, wq,
					"a.L_ID", COL_LONG, &uid, sizeof uid, &len,
					"a.C_Name", COL_VCHAR, name, sizeof name, &len);
		if(retVal == RSP_OK)
		{
			strMsg.Format("[CARD:%s][USER:%s-%s] %s", strCard, Val2Str(uid, sc.uidCipher), name, theApp.multiLang->GetTextItem(TDS_FAIL_CARDDUPLICATE));
			AfxMessageBox(strMsg);
			return false;
		}
		else if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:tUser,iUserCard] Fail to check duplicate card of Visitor");
			return false;
		}
		else // NoData
		{
		}
	}
	return true;
}

void CInfoVisitorDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	DisplayPicture();
}

void CInfoVisitorDlg::EnableAccessMeasure()
{
	UpdateData(TRUE);

// 	switch(m_accesstype)
// 	{
// 		case 0: // FP
// 			EnableFP(TRUE);
// 			EnablePW(FALSE);
// 			EnableCard(FALSE);
// 			break;
// 		case 1: // FPCard
// 			EnableFP(FALSE);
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
// 			break;
// 		case 9: // (ID and PW) or (Card and PW)
// 			EnableFP(FALSE);
// 			EnablePW(TRUE);
// 			EnableCard(TRUE);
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
// 	}
}

void CInfoVisitorDlg::OnBtFpinput() 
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
			BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
			//return; // 등록기 없어도 지문 등록 상태 확인하도록 SDK 수정됨. 2011.08.10 이재우
		}
	}	
	err = UCBioAPI_Enroll(sc.hUCBioAPI, pInFIR, &hNewFIR, NULL, UCBioAPI_USE_DEFAULT_TIMEOUT, NULL, NULL);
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
		// 관련 자료 삭제
		UCBioAPI_FreeFIRHandle(hNewFIR);
		UCBioAPI_FreeTextFIR(&tempFIR);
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

void CInfoVisitorDlg::OnBtFpDelete() 
{
	UpdateData(TRUE);

	m_ChangedFinger = TRUE;
	SAFE_DELETE(m_curFIR.TextFIR);

	return;
}

BOOL CInfoVisitorDlg::CreateCardData() 
{
/*
	BYTE	pkData[2048];
	User_Info	ui;
	memset(&ui, 0x00, sizeof(User_Info));
	
	// Add Record
	ui.id = atoi(m_id);
	ui.uf.admin = 0;
	ui.uf.identify = 1;
	ui.uf.fpcard = 1;		// 지문카드 2006.12.14

	// 암호
	//memcpy(ui.pw, m_pwd, SIZE_PASSWORD);
	
	//인증레벨
	ui.sl.identify	= 0; 
	ui.sl.verify	= 0;
	
	short fullSize = SIZE_MINUTIAE;
	short halfSize = SIZE_MINUTIAE / 2;
	short writeLen = 0, TotLen = 0;

	int *nFpNum = (int*) d_fpname;
	int nFNum=0, nCNum=0;
	
	for(int i=0; i<MAX_REGFPNUM;i++)
	{
		if(nFpNum[i] > 0)
		{
			if(nFpNum[i] > 1)	// 지문카드 선택
			{
				writeLen = 16 + (( (int)d_fpdata[(fullSize*nFNum)+4+15]*4 + 15) / 16) * 16;

				pkData[TotLen] = 0x01;	   	// 데이타 종류 : 지문 
				memcpy(&pkData[TotLen +1], &writeLen, 2);
				memcpy(&pkData[TotLen +3], &d_fpdata[(fullSize*nFNum)+4], writeLen);	// 데이타
				TotLen = TotLen + writeLen + 3;
			}
			nFNum++;
		}
	}
	
	CIssueCardDlg dlg;
	dlg.m_FPData = pkData;
	dlg.m_UserInfo = &ui;
	dlg.m_nTotLen = TotLen;		// 전체 지문데이터 사이즈
	dlg.DoModal();	
	
	m_CardNum = dlg.m_Serial;	// 발급된 카드번호
	l_cardnum = sprintf(d_cardnum, "%s", m_CardNum.GetBuffer(0));
	UpdateData(FALSE);

*/	return 0;
}

void CInfoVisitorDlg::OnSelchangeCbAccessType() 
{
	// TODO: Add your control notification handler code here
	EnableAccessMeasure();
}

void CInfoVisitorDlg::EnableFP(BOOL bFlag)
{
	::EnableWindow(GetDlgItem(IDC_BT_FPINPUT)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_CB_VERIFYLEVEL)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_CB_REGISTLEVEL)->m_hWnd, bFlag);
	CheckPWORCount();
}

void CInfoVisitorDlg::EnablePW(BOOL bFlag)
{
	::EnableWindow(GetDlgItem(IDC_ED_PWD0)->m_hWnd, bFlag);
	::EnableWindow(GetDlgItem(IDC_ED_PWD1)->m_hWnd, bFlag);
	CheckPWORCount();
}

void CInfoVisitorDlg::EnableCard(BOOL bFlag)
{
	::EnableWindow(GetDlgItem(IDC_ED_CARDNUM)->m_hWnd, bFlag);
	GetDlgItem(IDC_LC_CARDNUM)->EnableWindow(bFlag);
	GetDlgItem(IDC_BT_CARD_READ)->EnableWindow(bFlag);
	GetDlgItem(IDC_BT_CARD_INSERT)->EnableWindow(bFlag);
	GetDlgItem(IDC_BT_CARD_DELETE)->EnableWindow(bFlag);
	CheckPWORCount();
}

void CInfoVisitorDlg::EnableMobileKey(BOOL bFlag)
{	
	GetDlgItem(IDC_ED_COUNTRY_CODE)->EnableWindow(bFlag);
	GetDlgItem(IDC_ED_MOBILE_PHONE)->EnableWindow(bFlag);
	GetDlgItem(IDC_DT_START)->EnableWindow(bFlag);
	GetDlgItem(IDC_DT_END)->EnableWindow(bFlag);
	CheckPWORCount();
}

HBRUSH CInfoVisitorDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CInfoVisitorDlg::OnBtRegPicture() 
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

void CInfoVisitorDlg::OnBtDelPicture() 
{
	SAFE_DELETE(m_pRegPictureData);
	m_nRegPictureLen = 0;
	m_img.Destroy();
	DisplayPicture();
}

void CInfoVisitorDlg::DisplayPicture()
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

void CInfoVisitorDlg::OnBtCardRead() 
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
		BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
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
			BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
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
					BSPErrorMsg(_T("Failed to get Card Data!"), err);
					m_CardNum = "";
				}

			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:iCardLayout] Fail to Read Card");
			m_CardNum = "Read Error. !!!";
		}
		retVal = theApp.udb.dbFetchEnd();
	
		// Card Reader Power OFF
		UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
	}
	else // 일반 시리얼 혹은 지문카드 ==> 시리얼 번호 읽자
	{
		BYTE	buff[SIZE_CARDNUM] = {0,};
		WORD	len;
			
		UCBioAPI_RETURN err = UCBioAPI_SC_ReadSerial(sc.hUCBioAPI, buff, &len, SIZE_CARDNUM);
		if (err == UCBioAPIERROR_NONE) // Normal Fp Input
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
				BYTE temp[SIZE_CARDNUM] = {0,};
				if(sc.TotalSerialBytes > 0)
				{
					for(int i = 0; i < sc.TotalSerialBytes; i++)
					{
						temp[i] = buff[sc.SerialByteIndex[i]];
					}
					HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
				}
				else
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

void CInfoVisitorDlg::OnBtCardInsert() 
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
	m_lcCardNum.InsertItem(0, m_CardNum);
	m_ChangedRFID = TRUE;
	UpdateData(FALSE);
}

void CInfoVisitorDlg::OnBtCardDelete() 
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

void CInfoVisitorDlg::OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult) 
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

bool CInfoVisitorDlg::RequestBlankID()
{
	if(!theApp.pSocket) return false;

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_REQUEST_BLANKID;
	bh.ClientID = sc.cid;
	bh.Param1 = 2; // 방문 ID 요청
	bh.Param2 = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);
	return true;
}

long CInfoVisitorDlg::GetBlankID()
{
	CString	str;
	long	len;
	long	regID;

	long	blankID = sc.minVid;
	str.Format("where L_ID >= %d and L_ID <= %d order by L_ID", sc.minVid, sc.maxVid);

	BYTE retVal = theApp.udb.dbFetchRead("tUser", 1, str,
					"L_ID", COL_LONG, &regID, sizeof regID, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(regID != blankID) break;
			blankID++;
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	if(blankID > MAX_USERIDNUM || blankID > sc.maxVid) blankID = 0;
	return blankID;
}


void CInfoVisitorDlg::OnBtGetvisited() 
{
	CGetVisitedDlg dlg;
	dlg.DoModal();
}


void CInfoVisitorDlg::OnBtProcess() 
{
	if(procType == JOB_PROC_INSERT) //사원 추가
	{
		if(OnBtRegist() == true)
			InitializeData();
	}
	else if(procType == JOB_PROC_MODIFY) // 사원 수정
	{
		if(OnBtModify()) EndDialog(0);
	}
}

bool CInfoVisitorDlg::OnBtRegist() 
{
	if(UpdateData(TRUE) == FALSE) return FALSE;

	int i=0;
	int iCount=0;

	if(!CheckNecessaryField()) return false;
	if(!CheckValidInput(JOB_PROC_INSERT)) return false;
//	if(!CheckAccessMeasure()) return false;
	if(!CheckDuplicateCardNumber()) return false;
	if(!CheckAdminPassword())	return false;
	
	if(!CheckPWORCount())		return false;

	d_id = atol(m_id); 
	l_id = 4;
	
	BYTE	retVal;
	retVal = DBRecordGetNameWithId("tUser", d_id, d_name, sizeof d_name);
	if(retVal == RSP_OK) // Exist Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_IDDUPLICATE));
		return false;
	}
	else if(retVal == RSP_NODATA) // None Record
	{
		// 고유번호 입력시는 중복체크함.(2014/10/31 by kks)
		if(m_unique.GetLength() > 0)
		{
			retVal = DBRecordGetNameWithUnique("tUser", m_unique.GetBuffer(0), d_name, sizeof d_name);
			if(retVal == RSP_OK)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DUPLICATE_VISITORUNIQUE));
				return false;
			}
		}

		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[SetTransact] Fail to Modify Visitor");
			return false;
		}

		GetDataFromView();

// 		//모바일키 핸드폰 번호 중복체크
// 		if(m_IsMobileKey == TRUE)
// 		{
// 			long d_count = 0;		long l_count = 0;
// 			CString strQ;
// 			strQ.Format("where L_ID <> %d and C_MobilePhone = '%s'", d_id, d_mobilephone);
// 			retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
// 				"COUNT(1)", COL_LONG, &d_count, sizeof(LONG), &l_count);
// 			if(d_count > 0)
// 			{
// 				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DUPLICATE_MOBILE_PHONE));
// 				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 				return false;
// 			}
// 		}

		bool bResult = true;

		// 지문카드 발급 확인후 서버저장
		if(m_IsFpCard == 1)
		{
			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD0), MB_YESNO) == IDYES)
			{
				CreateCardData();
			}
		}
		retVal = theApp.udb.dbRecordWrite("tUser", 16,	
// 					//MobileKey
// 					"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
// 					"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode),
// 					"L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG),
// 					"C_StartDate", COL_CHAR, d_startdate, strlen(d_startdate),
// 					"C_EndDate", COL_CHAR, d_enddate, strlen(d_enddate),

					"L_ID", COL_LONG, &d_id, l_id,
					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"L_Type", COL_LONG, &d_type, l_type,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, l_datelimit,
					"L_AuthValue", COL_LONG, &d_authvalue, l_authvalue,
					"C_Password", COL_VCHAR, d_password, l_password,
					"L_Identify", COL_LONG, &d_identify, l_identify, 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, l_verifylevel,
					"L_Blacklist", COL_LONG, &d_blacklist, l_blacklist,
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, l_exceptpassback,
					"L_FaceIdentify", COL_LONG, &d_Face1toN, l_Face1toN);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tUser] Fail to Regist Visitor");
			bResult = false;
			goto labelProcStop;
		}

		retVal = theApp.udb.dbRecordWrite("tVisitor", 11,
					"L_UID", COL_LONG, &d_id, l_id,
					"C_Office", COL_VCHAR, d_office, l_office,
					"C_Post", COL_VCHAR, d_post, l_post,
					"C_Target", COL_VCHAR, d_target, l_target,
					"C_Goal", COL_VCHAR, d_goal, l_goal,
					"C_Company", COL_VCHAR, d_company, l_company,
					"C_Info", COL_VCHAR, d_info, l_info,
					"C_Phone", COL_VCHAR, d_phone, l_phone,
					"C_Email", COL_VCHAR, d_email, l_email,
					"C_Address", COL_VCHAR, d_address, l_address,
					"C_Remark", COL_VCHAR, d_remark, l_remark);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tVisitor] Fail to Regist Visitor");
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
				theApp.udb.ErrorMessage("[W:iUserCard] Fail to Regist Visitor");
				bResult = false;
				goto labelProcStop;
			}
		}

		// 지문 정보 등록
		retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
					"L_UID", COL_LONG, &d_id, l_id,
					"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
					"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Visitor");
			bResult = false;
			goto labelProcStop;
		}
		
		// 사진 정보 등록
		retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
					"L_UID", COL_LONG, &d_id, l_id,
					"B_Picture", COL_LVBINARY, d_picture, l_picture);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:iUserPicture] Fail to Regist Visitor");
			bResult = false;
			goto labelProcStop;
		}

labelProcStop :
		
		if(bResult == true) // OK
		{
//			AddCommandInsertUserWithData(NULL, NULL, NULL); // Auto Download Reserve
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_VISITOR, JOB_PROC_INSERT, Val2Str(d_id, sc.uidCipher));
			theApp.udb.dbExecuteTransact(SQL_COMMIT);
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

			// 리스트에 추가
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->InsertViewItemWithID(d_id);
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = m_ChangedFinger;
			up1.rfid = m_ChangedRFID;
			BroadcastClientModify(JOB_CLASS_VISITOR, JOB_PROC_INSERT, d_id, &up1, 0);
			m_ChangedFinger = FALSE;
			m_ChangedRFID = FALSE;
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
		theApp.udb.ErrorMessage("[R:tUser] Fail to Regist Visitor");
		return false;
	}
}

bool CInfoVisitorDlg::OnBtModify() 
{
	if(UpdateData(TRUE) == FALSE) return FALSE;

	int i=0;
	int iCount=0;
	int UserID = 0;
	int UserIDLen = 0;
	CString str;

	if(!CheckNecessaryField()) return false;
	if(!CheckValidInput(JOB_PROC_MODIFY)) return false;
//	if(!CheckAccessMeasure()) return false;
	if(!CheckDuplicateCardNumber()) return false;
	if(!CheckAdminPassword())	return false;

	if(!CheckPWORCount())		return false;

	d_id = atol(m_id); l_id = 4;

	BYTE	retVal;
	retVal = DBRecordGetNameWithId("tUser", d_id, d_name, sizeof d_name);
	if(retVal == RSP_NODATA) // None Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
		return false;
	}
	else if(retVal == RSP_OK) // Exist Record
	{
		// 고유번호 입력시는 중복체크함.(2014/10/31 by kks)
		if(m_unique.GetLength() > 0)
		{
			str.Format("where L_ID <> %d", d_id);
			retVal = DBRecordGetNameWithUnique("tUser", m_unique.GetBuffer(0), d_name, sizeof d_name, str.GetBuffer(0));
			if(retVal == RSP_OK)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DUPLICATE_VISITORUNIQUE));
				return false;
			}
		}

		// Old Passer Delete
		DBAddCommandDeleteUser(atoi(m_id));

		GetDataFromView();

// 		//모바일키 핸드폰 번호 중복체크
// 		if(m_IsMobileKey == TRUE)
// 		{
// 			long d_count = 0;		long l_count = 0;
// 			CString strQ;
// 			strQ.Format("where L_ID <> %d and C_MobilePhone = '%s'", d_id, d_mobilephone);
// 			retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
// 				"COUNT(1)", COL_LONG, &d_count, sizeof(LONG), &l_count);
// 			if(d_count > 0)
// 			{
// 				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DUPLICATE_MOBILE_PHONE));				
// 				return false;
// 			}
// 		}

		
		bool bResult = true;
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[T:OFF] Fail to Modify Visitor");
			return false;
		}


		if(m_IsFpCard == 1)
		{
			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD0), MB_YESNO) == IDYES)
			{
				CreateCardData();
			}
			
		}

		str.Format("where L_Id = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tUser", 15, str,		
// 					//MobileKey
// 					"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
// 					"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode),
// 					"L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG),
// 					"C_StartDate", COL_CHAR, d_startdate, strlen(d_startdate),
// 					"C_EndDate", COL_CHAR, d_enddate, strlen(d_enddate),

					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"L_Type", COL_LONG, &d_type, l_type,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, l_datelimit,
					"L_AuthValue", COL_LONG, &d_authvalue, l_authvalue,
					"C_Password", COL_VCHAR, d_password, l_password,
					"L_Identify", COL_LONG, &d_identify, l_identify, 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, l_verifylevel,
					"L_Blacklist", COL_LONG, &d_blacklist, l_blacklist,
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, l_exceptpassback,
					"L_FaceIdentify", COL_LONG, &d_Face1toN, l_Face1toN);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tUser] Fail to Modify Visitor");
			bResult = false;
			goto labelProcStop;
		}

		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tVisitor", 10, str, 
					"C_Office", COL_VCHAR, d_office, l_office,
					"C_Post", COL_VCHAR, d_post, l_post,
					"C_Target", COL_VCHAR, d_target, l_target,
					"C_Goal", COL_VCHAR, d_goal, l_goal,
					"C_Company", COL_VCHAR, d_company, l_company,
					"C_Info", COL_VCHAR, d_info, l_info,
					"C_Phone", COL_VCHAR, d_phone, l_phone,
					"C_Email", COL_VCHAR, d_email, l_email,
					"C_Address", COL_VCHAR, d_address, l_address,
					"C_Remark", COL_VCHAR, d_remark, l_remark);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tVisitor] Fail to Modify Visitor");
			bResult = false;
			goto labelProcStop;
		}

		// 카드 정보 수정(리스트에서 직접 처리함.) ==> 삭제 후 재입력
		
		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordDelete("iUserCard", str);
		if(retVal != RSP_OK) 
		{
			theApp.udb.ErrorMessage("[D:iUserCard] Fail to Modify Visitor");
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
				theApp.udb.ErrorMessage("[FP:iUserCard] Fail to Modify Visitor");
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
			// 지문이 이미 등록되어 있는경우 Update
			if(l_textfir)
			{
				retVal = theApp.udb.dbRecordUpdate("iUserFinger", 2, str, 
							"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
							"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);

				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[U:iUserFinger] Fail to Modify Visitor.!!!");
					bResult = false;
					goto labelProcStop;
				}
			}
			else // 등록된 지문 삭제
			{
				retVal = theApp.udb.dbRecordDelete("iUserFinger", str);
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[D:iUserFinger] Fail to Modify Visitor.!!!");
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
					theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Visitor");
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
					theApp.udb.ErrorMessage("[U:iUserPicture] Fail to Modify Visitor");
					bResult = false;
					goto labelProcStop;
				}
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
					theApp.udb.ErrorMessage("[W:iUserPicture] Fail to Regist Visitor");
					bResult = false;
					goto labelProcStop;
				}
			}
		}
labelProcStop:
		if(bResult == true)
		{
//			AddCommandInsertUserWithData(NULL, NULL, NULL); // Auto Download Reserve
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_VISITOR, JOB_PROC_MODIFY, Val2Str(d_id, sc.uidCipher));
			retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

			// View List 수정
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->ModifyViewItemWithID(d_id);
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = m_ChangedFinger;
			up1.rfid = m_ChangedRFID;
			BroadcastClientModify(JOB_CLASS_VISITOR, JOB_PROC_MODIFY, d_id, &up1, 0);
			m_ChangedFinger = FALSE;
			m_ChangedRFID = FALSE;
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
		theApp.udb.ErrorMessage("[R:tUser] Fail to Modify Visitor");
		return false;
	}
}

void CInfoVisitorDlg::OnBtFinish() 
{
	UpdateData(FALSE);

	// 고유번호 있어야만 방문기록 작성가능함.
	if(!CheckValidInput(JOB_PROC_DELETE)) return;

	d_id = atol(m_id); l_id = 4;
	CString	str;
	BYTE	retVal;

	// 방문객 정보얻고 방문객 삭제
	COleDateTime dt = COleDateTime::GetCurrentTime();
	l_lastdate = sprintf(d_lastdate, "%04d%02d%02d", dt.GetYear(), dt.GetMonth(), dt.GetDay());

	str.Format("where a.L_Id = %d and a.L_Id = b.L_UID", d_id);
	retVal = theApp.udb.dbRecordRead("tUser a, tVisitor b", 9, str,
				"a.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"a.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
				"a.C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
				"b.C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
				"b.C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info,
				"b.C_Phone", COL_VCHAR, d_phone, sizeof d_phone, &l_phone,
				"b.C_Email", COL_VCHAR, d_email, sizeof d_email, &l_email,
				"b.C_Address", COL_VCHAR, d_address, sizeof d_address, &l_address,
				"b.C_Remark", COL_VCHAR, d_remark, sizeof d_remark, &l_remark);
	if(retVal == RSP_NODATA) // 사용자 정보 없음 ==> 모든 관련 자료 삭제
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
		return;
	}
	else if(retVal == RSP_OK)
	{
		// 방문자 정보 삭제
		if(DBDeleteVisitor(d_id))
		{
			// 리스트에 삭제
			int nItem = ((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->m_lclist.GetItemWithID(d_id);
			if(nItem >= 0) ((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->m_lclist.DeleteItem(nItem);

			// tVisited 저장
			// 최종 방문일 수정
			COleDateTime dt = COleDateTime::GetCurrentTime();
			l_lastdate = sprintf(d_lastdate, "%04d%02d%02d", dt.GetYear(), dt.GetMonth(), dt.GetDay());
			retVal = theApp.udb.dbRecordWrite("tVisited", 10,
					"C_Name", COL_VCHAR, d_name, l_name,
					"C_Unique", COL_VCHAR, d_unique, l_unique,
					"C_Regdate", COL_CHAR, d_regdate, l_regdate,
					"C_LastDate", COL_CHAR, d_lastdate, l_lastdate,
					"C_Company", COL_VCHAR, d_company, l_company,
					"C_Info", COL_VCHAR, d_info, l_info,
					"C_Phone", COL_VCHAR, d_phone, l_phone,
					"C_Email", COL_VCHAR, d_email, l_email,
					"C_Address", COL_VCHAR, d_address, l_address,
					"C_Remark", COL_VCHAR, d_remark, l_remark);
			if(retVal == RSP_ERROR) // OK
			{
				theApp.udb.ErrorMessage("[W:tVisited] Fail to Finish Visitor");
			}
		}
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FINISH));
		EndDialog(0);
	}
	else // Error
	{
		theApp.udb.ErrorMessage("[R:tUser,tVisitor] Fail to Finish Visitor");
	}
}



void CInfoVisitorDlg::OnBtModifystatus() 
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

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));	
}

void CInfoVisitorDlg::OnSelchangeCbRegistlevel() 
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

void CInfoVisitorDlg::OnChIdentify() 
{
	// TODO: Add your control notification handler code here
	m_ChangedFinger = TRUE;
}

void CInfoVisitorDlg::OnBtCapture() 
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

void CInfoVisitorDlg::OnDatetimechangeDtDate2(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_date1 > m_date2) m_date2 = m_date1;
	UpdateData(FALSE);	
	*pResult = 0;
}

void CInfoVisitorDlg::OnBtBlacklist() 
{
	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONFIRM_BLACKLIST), MB_YESNO) == IDNO) return;

	UpdateData(TRUE);
	if(!CheckValidInput(JOB_PROC_DELETE)) return;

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
		long	d_blacklist = 1;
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

labelProcStop:		
		if(bResult) // All Process OK
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_VISITOR, JOB_PROC_BLACKLIST, Val2Str(d_id, sc.uidCipher));
			retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			// View List Update
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->ChangeBlacklistWithID(d_id);
			BroadcastClientModify(JOB_CLASS_VISITOR, JOB_PROC_BLACKLIST, d_id, NULL, 0);

			// 블랙리스트 처리시는 단말기로 전송함(사용자와 동일하게 적용)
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

LRESULT CInfoVisitorDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	if(ph.Command == CMD_REQUEST_BLANKID)
	{
		if(ph.ClientID != sc.cid) return 0L;	// 본인것 아닌경우 제외
		if(procType == JOB_PROC_INSERT && ph.Param1 == 2) // 수정시 ID 변경안함(이전에 요청된 Blank ID임)
		{
			m_id = Val2Str(ph.Param2, sc.uidCipher);
			GetDlgItem(IDC_ED_ID)->SetWindowText(m_id);
		}
	}
	return 0L;
}

bool CInfoVisitorDlg::CheckNecessaryField()
{
	UpdateData(TRUE);

	// 방문객 필수 입력 항목 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
	long cnt = 0;
	for(int i=0; i<theApp.nfCntVisitor; i++)
	{
		if(theApp.nfVisitor[i].fNecessity == 1) // 필수 입력항목이면
		{
			if(!IsInputNecessityField(i))
			{
				CString str;
				str = theApp.nfVisitor[i].strTitle + ":" + theApp.multiLang->GetTextItem(TDS_INPUT_NECESSITY_FIELD);
				AfxMessageBox(str);
				return false;
			}
		}
	}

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

	return true;
}

bool CInfoVisitorDlg::IsInputNecessityField(long index) 
{
	// 필수 입력 항목 입력 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ID); // ID
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_NAME); // Name
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_SOCIALID); // 고유번호
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISITOR_COMPANY);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISITOR_INFO);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_PHONE);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_EMAIL);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ADDRESS);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_BRANCH);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_DEPARTMENT);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_PERSON);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_PURPOSE);
//	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ACCESSGROUP);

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
		case 3: // 방문객 회사
			if(m_company == "") return false;
			break;
		case 4: // 방문객 정보
			if(m_info == "") return false;
			break;
		case 5: // 전화번호
			if(m_phone == "") return false;
			break;
		case 6: // eMail
			if(m_email == "") return false;
			break;
		case 7: // address
			if(m_address == "") return false;
			break;
		case 8: // 방문사업장
			if(m_office == "" || m_office.Left(GetCodeSize(m_office)) == NONE_DEFINED) return false;
			break;
		case 9: // 방문부서
			if(m_post == "" || m_post.Left(GetCodeSize(m_post)) == NONE_DEFINED) return false;
			break;
		case 10: // 방문대상
			if(m_target == "")return false;
			break;
		case 11: // 방문목적
			if(m_goal == "")return false;
			break;
		case 12: // 출입그룹
			if(m_accessgroup == "" || m_accessgroup.Left(GetCodeSize(m_accessgroup)) == NONE_DEFINED) return false;
			break;
	}
	return true;
}

bool CInfoVisitorDlg::CheckAdminPassword()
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
	*/

// 	switch(m_accesstype)
// 	{
// 	case 2:		// 비밀번호
// 	case 6:		// 카드 or 비번
// 	case 7:		// 카드 and 비번
// 	case 9:		// (ID or 카드) and 비번
// 	case 10:	// 지문 and 비번
// 	case 11:	// 지문 or 비번
// 	case 12:	// 카드 and 비번 and 지문
// 		m_pwd0.TrimRight();
// 		if(m_pwd0.GetLength() == 0) 
// 		{
// 			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
// 			GetDlgItem(IDC_ED_PWD0)->SetFocus();
// 			return false;
// 		}
// 		if(m_pwd0 != m_pwd1)
// 		{
// 			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
// 			GetDlgItem(IDC_ED_PWD0)->SetFocus();
// 			return false;
// 		}
// 		break;	
// 	default:
// 		m_pwd0.TrimRight();
// 		if(m_pwd0.GetLength() > 0)
// 		{		
// 			if(m_pwd0 != m_pwd1)
// 			{
// 				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
// 				GetDlgItem(IDC_ED_PWD0)->SetFocus();
// 				return false;
// 			}
// 		}
// 		break;
// 	}
	return true;
	
}

void CInfoVisitorDlg::OnChCard() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_CARD))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnableCard(TRUE);		
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnableCard(FALSE);
	}
	UpdateData(FALSE);
}

void CInfoVisitorDlg::OnChFp() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FP))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnableFP(TRUE);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnableFP(FALSE);
	}
	UpdateData(FALSE);	
}

void CInfoVisitorDlg::OnChFpcard() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FPCARD))->GetCheck() )
	{
		m_IsFp = FALSE;
		m_IsCard = FALSE;
		m_IsPw = FALSE;
		m_IsMobileKey = FALSE;
		m_IsFpCard = TRUE;

		EnableCard(FALSE);
		EnableFP(TRUE);
		EnablePW(FALSE);
//		EnableMobileKey(FALSE);

		m_andor = 0;
		m_nAuthTypeSelectCount = 1;
		
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		GetDlgItem(IDC_CH_FP)->EnableWindow(TRUE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);	
}

void CInfoVisitorDlg::OnChPw() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_PW))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnablePW(TRUE);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnablePW(FALSE);
	}
	UpdateData(FALSE);	
}

BOOL CInfoVisitorDlg::CheckPWORCount()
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
	else if(m_IsMobileKey == TRUE && m_andor == TRUE)		//모바일키는 and 조합 허용 안됨.
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_OR_COMBINATION));
		return FALSE;
	}
	else if(m_IsMobileKey == TRUE && m_IsCard == TRUE && m_andor == TRUE)	//모바일키와 카드는 and로 같이 사용 안됨.
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NOT_USED_MKEY_CARD));
		return FALSE;
	}
	return TRUE;
}

void CInfoVisitorDlg::OnChMobilekey() 
{
	// TODO: Add your control notification handler code here

	
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_MOBILEKEY))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		EnableMobileKey(TRUE);
	}
	else
	{
		m_nAuthTypeSelectCount--;
		EnableMobileKey(FALSE);
	}
	UpdateData(FALSE);
	
// 	UpdateData(TRUE);
// 	if( ((CButton *)GetDlgItem(IDC_CH_MOBILEKEY))->GetCheck() )
// 	{
// 		m_IsFp = FALSE;
// 		m_IsCard = FALSE;
// 		m_IsPw = FALSE;
// 		m_IsFpCard = FALSE;
// 
// 		EnableCard(FALSE);
// 		EnableFP(FALSE);
// 		EnablePW(FALSE);
// 		EnableMobileKey(TRUE);
// 		
// 		m_andor = 0;
// 		m_nAuthTypeSelectCount = 1;
// 		
// 		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);		
// 		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CH_FPCARD)->EnableWindow(FALSE);
// 		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
// 	}
// 	else
// 	{
// 		m_nAuthTypeSelectCount--;
// 		EnableMobileKey(FALSE);
// 		GetDlgItem(IDC_CH_FP)->EnableWindow(TRUE);		
// 		GetDlgItem(IDC_CH_PW)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_CH_CARD)->EnableWindow(TRUE);	
// 		GetDlgItem(IDC_CH_FPCARD)->EnableWindow(TRUE);
// 		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(TRUE);
// 	}
// 	UpdateData(FALSE);		
}

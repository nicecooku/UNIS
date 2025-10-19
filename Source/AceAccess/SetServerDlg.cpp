// SetServerDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetServerDlg.h"
#include "SetOptionDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "SetFingerOrderDlg.h"
#include "SetDDNSDlg.h"
#include "DBFunc.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

bool DBGetServerConfig()
{
	bool	bResult = true;
	CString	str;
	long	len;
	char	dnTime[5];

	// 초기값 지정
	sc.doorevent = 0;

#ifdef _NVR
	BYTE retVal = theApp.udb.dbRecordRead("tConfig", 41, "",
#else
	BYTE retVal = theApp.udb.dbRecordRead("tConfig", 39, "",
#endif	//_NVR

#ifdef _CRYPTO
			"P_MasterPwd", COL_VCHAR, sc.masterpwd, sizeof sc.masterpwd, &len,
#else		
			"C_MasterPwd", COL_VCHAR, sc.masterpwd, sizeof sc.masterpwd, &len,
#endif
			"L_UniqueType", COL_LONG, &sc.uniquetype, sizeof sc.uniquetype, &len,
			"L_RegSameFp", COL_LONG, &sc.regSameFp, sizeof sc.regSameFp, &len,
			"L_AutoDown", COL_LONG, &sc.autodown, sizeof sc.autodown, &len,
			"C_DownTime", COL_CHAR, dnTime, sizeof dnTime, &len,
			"L_AutoUp", COL_LONG, &sc.autoup, sizeof sc.autoup, &len,
			"L_FpNum", COL_LONG, &sc.regFpNum, sizeof sc.regFpNum, &len,
			"L_UidCipher", COL_LONG, &sc.uidCipher, sizeof sc.uidCipher, &len,
			"L_TidCipher", COL_LONG, &sc.tidCipher, sizeof sc.tidCipher, &len,
			"L_UniqueCipher", COL_LONG, &sc.uniqueCipher, sizeof sc.uniqueCipher, &len,
			"L_MinVID", COL_LONG, &sc.minVid, sizeof sc.minVid, &len,
			"L_MaxVID", COL_LONG, &sc.maxVid, sizeof sc.maxVid, &len,
			"L_UseVID", COL_LONG, &sc.useVid, sizeof sc.useVid, &len,
			"L_tSockPort", COL_LONG, &sc.tSockPort, sizeof sc.tSockPort, &len,
			"L_PollTime", COL_LONG, &sc.polltime, sizeof sc.polltime, &len,
			"L_SaveMode", COL_LONG, &sc.savemode, sizeof sc.savemode, &len,
			"L_DoorEvent", COL_LONG, &sc.doorevent, sizeof sc.doorevent, &len,
			"C_PicturePath", COL_VCHAR, sc.picturepath, sizeof sc.picturepath, &len,
			"L_IsUserOverwrite", COL_LONG, &sc.IsUserOverwrite, sizeof sc.IsUserOverwrite, &len,
			"L_TemplateFormat", COL_LONG, &sc.TemplateFormat, sizeof sc.TemplateFormat, &len,
			"L_FingerFormat", COL_LONG, &sc.FingerFormat, sizeof sc.FingerFormat, &len,
			"L_IsAuthorizedFingerSave", COL_LONG, &sc.IsAuthorizedFingerSave, sizeof sc.IsAuthorizedFingerSave, &len,
			"L_IsUnAuthorizedFingerSave", COL_LONG, &sc.IsUnAuthorizedFingerSave, sizeof sc.IsUnAuthorizedFingerSave, &len,
			"C_FingerPath", COL_VCHAR, sc.FingerPath, sizeof sc.FingerPath, &len,
			"L_TransPicture", COL_LONG, &sc.transPicture, sizeof sc.transPicture, &len,
			"L_Blacklist", COL_LONG, &sc.blacklist, sizeof sc.blacklist, &len,
			"L_ACCESSLOGDAYS", COL_LONG, &sc.accesslogdays, sizeof sc.accesslogdays, &len,
			"L_EVENTLOGDAYS", COL_LONG, &sc.eventlogdays, sizeof sc.eventlogdays, &len,
			"L_CMDDOWNDAYS", COL_LONG, &sc.cmddowndays, sizeof sc.cmddowndays, &len,
			"L_AuthData", COL_LONG, &sc.authdata, sizeof sc.authdata, &len,
			"C_JpegPath", COL_VCHAR, sc.picturepath2, sizeof sc.picturepath2, &len,
			"L_FillFingerEmploye", COL_LONG, &sc.fillFingerEmploye, sizeof sc.fillFingerEmploye, &len,
			"L_DownFpNum", COL_LONG, &sc.downFpNum, sizeof sc.downFpNum, &len,
			"C_FingerOrder", COL_CHAR, sc.fingerOrder, sizeof(sc.fingerOrder), &len,
			"L_BlockingTime", COL_LONG, &sc.blockingTime, sizeof sc.blockingTime, &len,
#ifdef _NVR
			"L_NvrLivePort", COL_LONG, &sc.NvrLivePort, sizeof(LONG), &len,
			"L_NvrSearchPort", COL_LONG, &sc.NvrSearchPort, sizeof(LONG), &len,
#endif //_NVR
			"L_EncryptedPacket", COL_LONG, &sc.encryptedPacket, sizeof sc.encryptedPacket, &len,
			"L_EncryptedUserinfo", COL_LONG, &sc.encryptedUserinfo, sizeof sc.encryptedUserinfo, &len,
			"L_AdminRestrict", COL_LONG, &sc.adminRestrict, sizeof sc.adminRestrict, &len,
			"L_DefaultNotAccess", COL_LONG, &sc.defNotAccess, sizeof sc.defNotAccess, &len);

	if(retVal == RSP_OK)
	{
		sc.downtime[0] = (BYTE)StrToVal((BYTE*)&dnTime[0], 2, 10);
		sc.downtime[1] = (BYTE)StrToVal((BYTE*)&dnTime[2], 2, 10);

		if(sc.accesslogdays < 0) sc.accesslogdays = 0;
		if(sc.accesslogdays > 5000) sc.accesslogdays = 5000;
		if(sc.eventlogdays < 0) sc.eventlogdays = 0;
		if(sc.eventlogdays > 5000) sc.eventlogdays = 5000;
		if(sc.cmddowndays < 0) sc.cmddowndays = 0;
		if(sc.cmddowndays > 5000) sc.cmddowndays = 5000;
	}
	else if(retVal == RSP_NODATA)
	{
		// Modify Failure Value
		sc.authdata = 0;
		sc.regSameFp = 0;
		sc.regFpNum = 3;
		sc.uidCipher = 4;
		sc.tidCipher = 4;
		sc.downFpNum = 10;
		sc.fillFingerEmploye = 0; // 지문입력 안채움
		sc.blockingTime = 0;
		sc.encryptedPacket = 0;
		sc.encryptedUserinfo = 0;
		sc.defNotAccess = 0;
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tConfig] Fail to get Server Config");
		bResult = false;
	}

	// FingerOrder 문제있으면 기본값으로 대치함(2017.06.16 by kks)
	if(strlen(sc.fingerOrder) != 10) strcpy(sc.fingerOrder, DEF_FINGER_ORDER);

//	sc.TemplateFormat = UCBioAPI_TEMPLATE_FORMAT_UNION400; // UNION Type 사용

	// People Count
	retVal = theApp.udb.dbRecordRead("tPeopleCountConfig", 11, "",
		"C_CompanyName", COL_VCHAR, sc.PeopleCount.CompanyName, sizeof sc.PeopleCount.CompanyName, &len,
		"B_CompanyLogo", COL_LVBINARY, sc.PeopleCount.CompanyLogo, sizeof sc.PeopleCount.CompanyLogo, &sc.PeopleCount.CompanyLogoLen,
		"L_DataProcess", COL_LONG, &sc.PeopleCount.DataProcess, sizeof LONG, &len,
		"L_InColor", COL_LONG, &sc.PeopleCount.InOutColors[0], sizeof LONG, &len,
		"L_OutColor", COL_LONG, &sc.PeopleCount.InOutColors[1], sizeof LONG, &len,
		"L_Zone1Color", COL_LONG, &sc.PeopleCount.ZoneColors[0], sizeof LONG, &len,
		"L_Zone2Color", COL_LONG, &sc.PeopleCount.ZoneColors[1], sizeof LONG, &len,
		"L_AutoBatch", COL_LONG, &sc.PeopleCount.AutoBatch, sizeof LONG, &len,
		"L_BatchTime", COL_LONG, &sc.PeopleCount.BatchTime, sizeof LONG, &len,
		"L_ProcessDay", COL_LONG, &sc.PeopleCount.ProcessDay, sizeof LONG, &len,
		"L_ProcessTotalSum", COL_LONG, &sc.PeopleCount.ProcessTotalSum, sizeof LONG, &len);

	return bResult;
}

bool DBSetServerConfig()
{
	char dnTime[5];
	long dnTimeLen = sprintf(dnTime, "%02d%02d", sc.downtime[0], sc.downtime[1]);
	long longLen = 4;

#ifdef _NVR
	BYTE retVal = theApp.udb.dbRecordUpdate("tConfig", 40, "",
#else
	BYTE retVal = theApp.udb.dbRecordUpdate("tConfig", 38, "",
#endif
			"L_UniqueType", COL_LONG, &sc.uniquetype, longLen,
			"L_RegSameFp", COL_LONG, &sc.regSameFp, longLen,
			"L_AutoDown", COL_LONG, &sc.autodown, longLen,
			"C_DownTime", COL_CHAR, dnTime, dnTimeLen,
			"L_AutoUp", COL_LONG, &sc.autoup, longLen,
			"L_FpNum", COL_LONG, &sc.regFpNum, longLen,
			"L_UidCipher", COL_LONG, &sc.uidCipher, longLen,
			"L_TidCipher", COL_LONG, &sc.tidCipher, longLen,
			"L_UniqueCipher", COL_LONG, &sc.uniqueCipher, longLen,
			"L_MinVID", COL_LONG, &sc.minVid, longLen,
			"L_MaxVID", COL_LONG, &sc.maxVid, longLen,
			"L_UseVID", COL_LONG, &sc.useVid, longLen,
			"L_tSockPort", COL_LONG, &sc.tSockPort, longLen,
			"L_PollTime", COL_LONG, &sc.polltime, longLen,
			"L_SaveMode", COL_LONG, &sc.savemode, longLen,
			"L_DoorEvent", COL_LONG, &sc.doorevent, longLen,
			"C_PicturePath", COL_VCHAR, sc.picturepath, strlen(sc.picturepath),
			"L_IsUserOverwrite", COL_LONG, &sc.IsUserOverwrite, longLen,
			"L_TemplateFormat", COL_LONG, &sc.TemplateFormat, longLen,
			"L_FingerFormat", COL_LONG, &sc.FingerFormat, longLen,
			"L_IsAuthorizedFingerSave", COL_LONG, &sc.IsAuthorizedFingerSave, longLen,
			"L_IsUnAuthorizedFingerSave", COL_LONG, &sc.IsUnAuthorizedFingerSave, longLen,
			"C_FingerPath", COL_VCHAR, sc.FingerPath, strlen(sc.FingerPath),
			"L_TransPicture", COL_LONG, &sc.transPicture, longLen,
			"L_Blacklist", COL_LONG, &sc.blacklist, longLen,
			"L_ACCESSLOGDAYS", COL_LONG, &sc.accesslogdays, longLen,
			"L_EVENTLOGDAYS", COL_LONG, &sc.eventlogdays, longLen,
			"L_CMDDOWNDAYS", COL_LONG, &sc.cmddowndays, longLen,
			"L_AuthData", COL_LONG, &sc.authdata, longLen,
			"C_JpegPath", COL_VCHAR, sc.picturepath2, strlen(sc.picturepath2),
			"L_FillFingerEmploye", COL_LONG, &sc.fillFingerEmploye, longLen,
			"L_DownFpNum", COL_LONG, &sc.downFpNum, longLen,
			"C_FingerOrder", COL_CHAR, sc.fingerOrder, strlen(sc.fingerOrder),
			"L_BlockingTime", COL_LONG, &sc.blockingTime, longLen,
#ifdef _NVR
			"L_NvrLivePort", COL_LONG, &sc.NvrLivePort, sizeof(LONG),
			"L_NvrSearchPort", COL_LONG, &sc.NvrSearchPort, sizeof(LONG),
#endif	//_NVR
			"L_EncryptedPacket", COL_LONG, &sc.encryptedPacket, longLen,
			"L_EncryptedUserinfo", COL_LONG, &sc.encryptedUserinfo, longLen,
			"L_AdminRestrict", COL_LONG, &sc.adminRestrict, longLen,
			"L_DefaultNotAccess", COL_LONG, &sc.defNotAccess, longLen );
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tConfig] Fail to set Server Config");
		return false;
	}

	return true;
}

/////////////////////////////////////////////////////////////////////////////
// CSetServerDlg dialog
 
CSetServerDlg::CSetServerDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetServerDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetServerDlg)
	m_regFpNum = _T("");
	m_PollTime = 0;
	m_tSockPort = 0;
	m_tidCipher = 0;
	m_uidCipher = 0;
	m_uniqueCipher = 0;
	m_savemode = FALSE;
	m_autoup = FALSE;
	m_uniqueType = FALSE;
	m_regSameFp = FALSE;
	m_strPicPath = _T("");
	m_strPicPath2 = _T("");
	m_doorevent = FALSE;
	m_chkSaveAuthorizedFinger = FALSE;
	m_chkSaveUnauthorizedFinger = FALSE;
	m_strFingerPath = _T("");
	m_chkIsUserOverwrite = FALSE;
	m_transPicture = FALSE;
	m_autodown = FALSE;
	m_blacklist = FALSE;
	m_accessLogDays = 0;
	m_eventLogDays = 0;
	m_cmdDownDays = 0;
	m_authData = FALSE;
	m_fillFingerEmploye = FALSE;
	m_downFpNum = _T("");
	m_blockingTime = 0;
	m_encryptedPacket = FALSE;
	m_minVid = 0;
	m_maxVid = 0;
	m_bUseVID = FALSE;
	m_encryptedUserinfo = FALSE;
	m_adminRestrict = FALSE;
	m_defaultNotAccess = FALSE;
	//}}AFX_DATA_INIT
}

void CSetServerDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetServerDlg)
	DDX_Control(pDX, IDC_CB_TEMPLATE_FORMAT, m_cbTemplateFormat);
	DDX_CBString(pDX, IDC_CB_REG_FPNUM, m_regFpNum);
	DDX_Text(pDX, IDC_ED_POLLTIME, m_PollTime);
	DDV_MinMaxUInt(pDX, m_PollTime, 1, 18000);
	DDX_Text(pDX, IDC_ED_TSOCKPORT, m_tSockPort);
	DDX_Text(pDX, IDC_ED_TIDCIPHER, m_tidCipher);
	DDV_MinMaxLong(pDX, m_tidCipher, 1, 9);
	DDX_Text(pDX, IDC_ED_UIDCIPHER, m_uidCipher);
	DDV_MinMaxLong(pDX, m_uidCipher, 2, 9);
	DDX_Text(pDX, IDC_ED_UNIQUECIPHER, m_uniqueCipher);
	DDV_MinMaxLong(pDX, m_uniqueCipher, 0, 20);
	DDX_Check(pDX, IDC_CH_SAVEMODE, m_savemode);
	DDX_Check(pDX, IDC_CH_AUTOUP, m_autoup);
	DDX_Check(pDX, IDC_CH_UNIQUETYPE, m_uniqueType);
	DDX_Check(pDX, IDC_CH_REGSAMEFP, m_regSameFp);
	DDX_Text(pDX, IDC_ED_PICTURE_PATH, m_strPicPath);
	DDX_Text(pDX, IDC_ED_PICTURE_PATH2, m_strPicPath2);
	DDX_Check(pDX, IDC_CH_NORMAL_DOOREVENT, m_doorevent);
	DDX_Check(pDX, IDC_CH_SAVE_AUTHORIZED_FINGERPRINT, m_chkSaveAuthorizedFinger);
	DDX_Check(pDX, IDC_CH_SAVE_UNAUTHORIZED_FINGERPRINT, m_chkSaveUnauthorizedFinger);
	DDX_Text(pDX, IDC_ED_FINGERPRINT_PATH, m_strFingerPath);
	DDX_Check(pDX, IDC_CH_OVERWRITE_USER, m_chkIsUserOverwrite);
	DDX_Check(pDX, IDC_CH_TRANS_PICTURE, m_transPicture);
	DDX_Check(pDX, IDC_CH_AUTODOWN, m_autodown);
	DDX_Check(pDX, IDC_CH_BLACKLIST, m_blacklist);
	DDX_Text(pDX, IDC_ED_ACCESSLOGDAYS, m_accessLogDays);
	DDV_MinMaxUInt(pDX, m_accessLogDays, 0, 5000);
	DDX_Text(pDX, IDC_ED_EVENTLOGDAYS, m_eventLogDays);
	DDV_MinMaxUInt(pDX, m_eventLogDays, 0, 5000);
	DDX_Text(pDX, IDC_ED_CMDDOWNDAYS, m_cmdDownDays);
	DDV_MinMaxUInt(pDX, m_cmdDownDays, 0, 5000);
	DDX_Check(pDX, IDC_CH_INCLUDE_AUTH_DATA, m_authData);
	DDX_Check(pDX, IDC_CH_FILL_FINGER_EMPLOYE, m_fillFingerEmploye);
	DDX_CBString(pDX, IDC_CB_DOWN_FPNUM, m_downFpNum);
	DDX_Text(pDX, IDC_ED_BLOCKING_TIME, m_blockingTime);
	DDV_MinMaxUInt(pDX, m_blockingTime, 0, 9999);
	DDX_Check(pDX, IDC_CH_ENCRYPTED_PACKET, m_encryptedPacket);
	DDX_Text(pDX, IDC_ED_MINVID, m_minVid);
	DDV_MinMaxUInt(pDX, m_minVid, 1, 999999999);
	DDX_Text(pDX, IDC_ED_MAXVID, m_maxVid);
	DDV_MinMaxUInt(pDX, m_maxVid, 1, 999999999);
	DDX_Check(pDX, IDC_CH_VID_RANGE, m_bUseVID);
	DDX_Check(pDX, IDC_CH_ENCRYPTED_USERINFO, m_encryptedUserinfo);
	DDX_Check(pDX, IDC_CH_ADMIN_RESTRICT, m_adminRestrict);
	DDX_Check(pDX, IDC_CH_DEFAULT_NOT_ACCESS, m_defaultNotAccess);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetServerDlg, CDialog)
	//{{AFX_MSG_MAP(CSetServerDlg)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FIND, OnBtPicturePathFind)
	ON_BN_CLICKED(IDC_BT_FIND2, OnBtPicturePathFind2)
	ON_BN_CLICKED(IDC_BT_FINGERPRINT_FIND, OnBtFingerprintFind)
	ON_BN_CLICKED(IDC_BT_RESET_SERVER_CONNECT, OnBtResetServerConnect)
	ON_BN_CLICKED(IDC_BT_SET_FINGER_ORDER, OnBtSetFingerOrder)
	ON_BN_CLICKED(IDC_BT_SET_DDNS, OnBtSetDdns)
	ON_BN_CLICKED(IDC_CH_VID_RANGE, OnChVidRange)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetServerDlg message handlers

void CSetServerDlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SERVER_OPTION_SETTING)); // Title
	GetDlgItem(IDC_FR_SERVER_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC));
	GetDlgItem(IDC_CH_UNIQUETYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNIQUEID_EQUAL_USERID));
	GetDlgItem(IDC_CH_REGSAMEFP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_SIMILAR_FP));
	GetDlgItem(IDC_CH_AUTOUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTO_LOGUPLOAD));
	GetDlgItem(IDC_CH_SAVEMODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SAVE_SUCCESSLOG));
	GetDlgItem(IDC_CH_NORMAL_DOOREVENT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NORMAL_DOOREVENT));
	GetDlgItem(IDC_CH_AUTODOWN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTO_USERDOWN));
	GetDlgItem(IDC_CH_ENCRYPTED_PACKET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ENCRYPTED_PACKET));
	GetDlgItem(IDC_CH_ENCRYPTED_USERINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENCRYPTED_USERINFO));
	
	GetDlgItem(IDC_ST_FPCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FPCOUNT));
	GetDlgItem(IDC_ST_TIDLENGTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINALID_LENGTH));
	GetDlgItem(IDC_ST_USERIDLENGTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_USERID_LENGTH));
	GetDlgItem(IDC_ST_UNIQUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNIQUEID_LENGTH));
	GetDlgItem(IDC_FR_TREMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL_TCPIP_SETTING));
	GetDlgItem(IDC_ST_TEMINALPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));
	GetDlgItem(IDC_ST_POLLINGTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POLLING_INTERVAL));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_ST_PICTURE_PATH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PICTURE_PATH));
	GetDlgItem(IDC_ST_PICTURE_PATH2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_JPEG_PICTURE_PATH));

	GetDlgItem(IDC_CH_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_BLACKLIST));
	GetDlgItem(IDC_CH_INCLUDE_AUTH_DATA)->SetWindowText(theApp.multiLang->GetTextItem(TDC_INCLUDE_AUTH_DATA));
	GetDlgItem(IDC_FR_CIPHER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_CIPHER));

	GetDlgItem(IDC_CH_OVERWRITE_USER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_USER_OVERWRITE));
	GetDlgItem(IDC_ST_TEMPLATE_FORMAT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TEMPLATE_FORMAT));
	GetDlgItem(IDC_CH_SAVE_AUTHORIZED_FINGERPRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SAVE_AUTHORIZED_FP));
	GetDlgItem(IDC_CH_SAVE_UNAUTHORIZED_FINGERPRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SAVE_UNAUTHORIZED_FP));
	GetDlgItem(IDC_ST_FINGERPRINT_PATH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FINGERPRINT_PATH));

	GetDlgItem(IDC_CH_TRANS_PICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS_PICTURE));

	GetDlgItem(IDC_FR_DATASAVEPERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DATASAVEPERIOD));
	GetDlgItem(IDC_ST_ACCESSLOGDAYS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ACCESSLOGDAYS));
	GetDlgItem(IDC_ST_EVENTLOGDAYS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EVENTLOGDAYS));
	GetDlgItem(IDC_ST_CMDDOWNDAYS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CMDDOWNDAYS));
	GetDlgItem(IDC_CH_FILL_FINGER_EMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FILL_FINGER_EMPLOYE));
	GetDlgItem(IDC_BT_RESET_SERVER_CONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_SERVER_CONNECT));

	GetDlgItem(IDC_ST_DOWN_FPNUM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DOWN_FPNUM));
	GetDlgItem(IDC_BT_SET_FINGER_ORDER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_FINGER_ORDER));

	GetDlgItem(IDC_ST_BLOCKING_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLOCKING_TIME));
	GetDlgItem(IDC_CH_VID_RANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VISITORID_RANGE));

	

#ifdef _DEBUG
	if(PRIMARYLANGID(sc.LangID) == LANG_KOREAN)
	{
		GetDlgItem(IDC_CH_SAVE_AUTHORIZED_FINGERPRINT)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_CH_SAVE_UNAUTHORIZED_FINGERPRINT)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ST_FINGERPRINT_PATH)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ED_FINGERPRINT_PATH)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_BT_FINGER_FIND)->ShowWindow(SW_NORMAL);
	}
#endif
	
	if(PRIMARYLANGID(sc.LangID) == LANG_PORTUGUESE || PRIMARYLANGID(sc.LangID) == LANG_BENGALI || PRIMARYLANGID(sc.LangID) == LANG_HINDI)
	{
		// 브라질 또는 인도에 적용
		GetDlgItem(IDC_CH_SAVE_AUTHORIZED_FINGERPRINT)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_CH_SAVE_UNAUTHORIZED_FINGERPRINT)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ST_FINGERPRINT_PATH)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ED_FINGERPRINT_PATH)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_BT_FINGER_FIND)->ShowWindow(SW_NORMAL);
	}

	GetDlgItem(IDC_CH_ADMIN_RESTRICT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_USE_ADMIN_RESTRICT));
	GetDlgItem(IDC_CH_DEFAULT_NOT_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DEFAULT_NOT_ACCESS));
}

BOOL CSetServerDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	((CSetOptionDlg*)pDlg)->pTabDlg[1] = this;
	
	RefreshControls();

	CString str;
	for(int i=1; i<=10; i++)
	{
		str.Format("%d ea", i);
		((CComboBox*)GetDlgItem(IDC_CB_REG_FPNUM))->AddString(str);
		((CComboBox*)GetDlgItem(IDC_CB_DOWN_FPNUM))->AddString(str);
	}

	/*
	m_frmServerOption.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);

	m_frmTerminal.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/

	DBGetServerConfig();

	// Server Config
	/*
	m_autodown = sc.autodown;
	if(sc.downtime[0] > 24) // 즉시다운로드
	{
		m_downtype = 0;
		CTime tm = CTime::GetCurrentTime();
		m_downtime = CTime(tm.GetYear(), tm.GetMonth(), tm.GetDay(), 0, 0, 0);
	}
	else
	{
		m_downtype = 1;
		CTime tm = CTime::GetCurrentTime();
		m_downtime = CTime(tm.GetYear(), tm.GetMonth(), tm.GetDay(), sc.downtime[0], sc.downtime[1], 0);
	}
	*/
	
	m_uniqueType = sc.uniquetype;
	m_regSameFp = sc.regSameFp;
	m_autodown = sc.autodown;
	m_autoup = sc.autoup;
	m_tidCipher = sc.tidCipher;
	m_uidCipher = sc.uidCipher;
	m_uniqueCipher = sc.uniqueCipher;
	m_regFpNum.Format("%d", sc.regFpNum);
	m_downFpNum.Format("%d", sc.downFpNum);
	m_tSockPort = sc.tSockPort;
	m_PollTime = sc.polltime;
	m_savemode = sc.savemode;
	m_doorevent = sc.doorevent;
	m_strPicPath = sc.picturepath;
	m_strPicPath2 = sc.picturepath2;
	m_chkIsUserOverwrite = sc.IsUserOverwrite;
	m_cbTemplateFormat.SetCurSel(sc.TemplateFormat);
	m_chkSaveAuthorizedFinger = sc.IsAuthorizedFingerSave;
	m_chkSaveUnauthorizedFinger = sc.IsUnAuthorizedFingerSave;
	m_strFingerPath = sc.FingerPath;
	m_transPicture = sc.transPicture;
	m_blacklist = sc.blacklist;
	m_accessLogDays = sc.accesslogdays;
	m_eventLogDays = sc.eventlogdays;
	m_cmdDownDays = sc.cmddowndays;
	m_authData = sc.authdata;
	m_fillFingerEmploye = sc.fillFingerEmploye;
	m_strFingerOrder = sc.fingerOrder;
	m_blockingTime = sc.blockingTime;
	m_encryptedPacket = sc.encryptedPacket;	
	m_encryptedUserinfo = sc.encryptedUserinfo;
	m_origEncryptedUserinfo = sc.encryptedUserinfo;
	m_minVid = sc.minVid;
	m_maxVid = sc.maxVid;
	m_bUseVID = sc.useVid;
	m_adminRestrict = sc.adminRestrict;
	m_defaultNotAccess = sc.defNotAccess;

	SetColorButton();		// insert by kkk
	UpdateData(FALSE);

	OnChVidRange();
	return TRUE;  // return TRUE unless you set the focus to a control
}

void CSetServerDlg::OnBtModify() 
{
	if(!UpdateData(TRUE)) return;

	if(sc.TemplateFormat != m_cbTemplateFormat.GetCurSel())
	{
		if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_WARNING_TEMPLATE_FORMAT), MB_YESNO) == IDYES)
		{
			// 모든 사용자 지문을 초기화 한다.
			BYTE retVal = theApp.udb.dbRecordDelete("iUserFinger", "");
			if(retVal == RSP_OK)
			{
				long UserID = 0;
				BroadcastClientModify(JOB_CLASS_FINGERPRINT, JOB_PROC_DELETE, UserID, 0, 0);
				AfxBeginThread((AFX_THREADPROC)CreateFingerDataList, this, THREAD_PRIORITY_BELOW_NORMAL);
			}
		}
		else
		{
			return;
		}
	}

	// 항목 체크
	// 방문객 ID 범위 지정시 범위값 체크
	if(m_bUseVID)
	{
		if(m_minVid <= 0)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_VISITORAREA));
			return;
		}
		if(m_maxVid > MAX_USERIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_VISITORAREA));
			return;
		}
		if(m_minVid > m_maxVid)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_VISITORAREA));
			return;
		}

		CString str;
		str.Format("%u", m_minVid);
		if(str.GetLength() > m_uidCipher)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_VISITORAREA));
			GetDlgItem(IDC_ED_MINVID)->SetFocus();
			return ;
		}
		str.Format("%u", m_maxVid);
		if(str.GetLength() > m_uidCipher)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_VISITORAREA));
			GetDlgItem(IDC_ED_MAXVID)->SetFocus();
			return ;
		}
		
	}
	/*
	sc.autodown = m_autodown;
	if(m_downtype == 0) // Now Down
	{
		sc.downtime[0] = 25; sc.downtime[1] = 0;
	}
	else
	{
		sc.downtime[0] = m_downtime.GetHour(); sc.downtime[1] = m_downtime.GetMinute();
	}
	*/

	sc.uniquetype = m_uniqueType;
	sc.regSameFp = m_regSameFp;
	sc.autodown = m_autodown;
	sc.autoup = m_autoup;
	sc.regFpNum = atol(m_regFpNum);
	sc.downFpNum = atol(m_downFpNum);
	sc.tidCipher = m_tidCipher;
	sc.uidCipher = m_uidCipher;
	sc.uniqueCipher = m_uniqueCipher;
	sc.tSockPort = m_tSockPort;
	sc.polltime = m_PollTime;
	sc.savemode = m_savemode;
	sc.doorevent = m_doorevent;
	sprintf(sc.picturepath, "%s", m_strPicPath);
	sprintf(sc.picturepath2, "%s", m_strPicPath2);

	sc.IsUserOverwrite = m_chkIsUserOverwrite;

	sc.TemplateFormat = m_cbTemplateFormat.GetCurSel();
	sc.FingerFormat = 0; // 미사용
	sc.IsAuthorizedFingerSave = m_chkSaveAuthorizedFinger;
	sc.IsUnAuthorizedFingerSave = m_chkSaveUnauthorizedFinger;
	sprintf(sc.FingerPath, "%s", m_strFingerPath);
	sc.transPicture = m_transPicture;
	sc.blacklist = m_blacklist;
	sc.accesslogdays = m_accessLogDays;
	sc.eventlogdays = m_eventLogDays;
	sc.cmddowndays = m_cmdDownDays;
	sc.authdata = m_authData;
	sc.fillFingerEmploye = m_fillFingerEmploye;
	strcpy(sc.fingerOrder, m_strFingerOrder);
	sc.blockingTime = m_blockingTime;
	sc.encryptedPacket = m_encryptedPacket;
	sc.encryptedUserinfo = m_encryptedUserinfo;
	sc.useVid = m_bUseVID;
	sc.minVid = m_minVid;
	sc.maxVid = m_maxVid;
	sc.adminRestrict = m_adminRestrict;
	sc.defNotAccess = m_defaultNotAccess;

	if(DBSetServerConfig())
	{
		// 사용자 비밀번호 암호화 일괄 처리
		if(m_origEncryptedUserinfo != sc.encryptedUserinfo)
		{
			long	d_id;							long l_id;
			char	d_remotepwd[64+1];				long l_remotepwd; // 암호화 적용을 위한
			stUserinfo	*pUI;
			CPtrList userList;

			CString str;
			str.Format("where C_RemotePW is not null and C_RemotePW <>''");
			BYTE retVal = theApp.udb.dbFetchRead("tUser", 2, str, 
				"L_ID",			COL_LONG,	&d_id,			sizeof d_id, &l_id,
				"C_RemotePW",	COL_VCHAR,	d_remotepwd,	sizeof d_remotepwd, &l_remotepwd);
			while(retVal == RSP_OK)
			{
				d_id=0;
				memset(d_remotepwd, 0, sizeof(d_remotepwd));

				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					pUI = (stUserinfo*)malloc(sizeof stUserinfo);
					pUI->id = d_id;
					strcpy(pUI->remotePwd, d_remotepwd);					
					userList.AddTail(pUI);
				}			
			}
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[U:tUser] Fail to Update User Remote Password");
			}
			retVal = theApp.udb.dbFetchEnd();

			stUserinfo *pCN = NULL;
			POSITION	pos;
			for(pos=userList.GetHeadPosition(); pos != NULL; )
			{
				pCN = (stUserinfo*)userList.GetAt(pos);
				CString str;
				str.Format("where L_Id = %d", pCN->id);
			
				if(sc.encryptedUserinfo)
				{//암호화 처리
					char szTemp[65]; memset(szTemp,0,sizeof szTemp);		
					CString strTemp;
					strTemp.Format("%s",pCN->remotePwd);					
					EncrytoString(szTemp, strTemp);
					l_remotepwd = sprintf(d_remotepwd, szTemp);

					theApp.udb.dbRecordUpdate("tUser", 1, str,
								"C_RemotePW", COL_CHAR, d_remotepwd, l_remotepwd);			
				}
				else
				{// 복호화 처리
					char szTemp[65]; memset(szTemp,0,sizeof szTemp);
					CString strTemp;
					strTemp.Format("%s",pCN->remotePwd);					
					DecrytoString(szTemp, strTemp);
					l_remotepwd = sprintf(d_remotepwd, szTemp);

					theApp.udb.dbRecordUpdate("tUser", 1, str,
								"C_RemotePW", COL_CHAR, d_remotepwd, l_remotepwd);	
				}

				free(pCN);
				userList.GetNext(pos);
			}
			if(pos != NULL)
			{
				userList.RemoveAt(pos);
			}	
		}

		m_origEncryptedUserinfo = sc.encryptedUserinfo;
	}

	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDC_ALT_SERVER));
	
	// 유사지문 체크위한 FastSearch Engine 처리
	if(sc.regSameFp == false) // 유사지문 등록허용 안함 ==> FastSearch Engine 사용
	{
		if(sc.initFastSearch == false)
		{
			// FastSearch Engine Init
			UCBioAPI_RETURN err = UCBioAPI_InitFastSearchEngine(sc.hUCBioAPI);
			if (err == UCBioAPIERROR_NONE) 
			{
				sc.initFastSearch = true;
			}
			else
			{
				BSPErrorMsg(_T("Failed to initialize FastSearch Engine!"), err);
				sc.initFastSearch = false;
			}
		}
	}
	else // 유사지문 등록허용 함 ==> FastSearch Engine 해지
	{
		if(sc.initFastSearch == true)
		{
			UCBioAPI_TerminateFastSearchEngine(sc.hUCBioAPI);
			sc.initFastSearch = false;
		}
	}

	BroadcastClientModify(JOB_CLASS_CONFIG, JOB_PROC_MODIFY, sc.logon.uid, 0, 0);

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));

	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);

	
	//CDialog::OnOK();
}


HBRUSH CSetServerDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetServerDlg::SetColorButton()
{
	VERIFY(m_btnModify.Attach(IDC_BT_MODIFY, this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CSetServerDlg::OnBtPicturePathFind() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	LPMALLOC pMalloc;

	if(SHGetMalloc (&pMalloc)!= NOERROR) return;

	BROWSEINFO		bInfo;
	LPITEMIDLIST	pidl;

	ZeroMemory((PVOID) &bInfo,sizeof (BROWSEINFO));

	if(!m_strInitDir.IsEmpty())
	{
		OLECHAR       olePath[MAX_PATH];
		ULONG         chEaten;
		ULONG         dwAttributes;
		HRESULT       hr;
		LPSHELLFOLDER pDesktopFolder;

		if(SUCCEEDED(SHGetDesktopFolder(&pDesktopFolder)))
		{
			MultiByteToWideChar(CP_ACP, MB_PRECOMPOSED, m_strInitDir.GetBuffer(MAX_PATH), -1, olePath, MAX_PATH);

			m_strInitDir.ReleaseBuffer(-1);
			hr = pDesktopFolder->ParseDisplayName(NULL,
												NULL,
												olePath,
												&chEaten,
												&pidl,
												&dwAttributes);
			if(FAILED(hr))
			{
				pMalloc ->Free (pidl);
				pMalloc ->Release ();
				return;
			}

			bInfo.pidlRoot = pidl;
		}
	}

	char szPath[MAX_PATH+1]={0,};
	bInfo.hwndOwner = NULL;
	bInfo.pszDisplayName = szPath;//m_strPicPath.GetBuffer(MAX_PATH);
	bInfo.lpszTitle = "";
	bInfo.ulFlags = BIF_RETURNFSANCESTORS|BIF_RETURNONLYFSDIRS;
	bInfo.lpfn = NULL;				// address of callback function
	bInfo.lParam = (LPARAM)this;    // pass address of object to callback function

	if((pidl = ::SHBrowseForFolder(&bInfo)) != NULL)
	{
		//if(::SHGetPathFromIDList(pidl, m_strPicPath.GetBuffer(MAX_PATH)) == FALSE)
		if(::SHGetPathFromIDList(pidl, szPath) == TRUE)
		{
			m_strPicPath = szPath;
		}
		else
		{
			m_strPicPath = "";
		}
	}

	pMalloc ->Free(pidl);
	pMalloc ->Release();
	UpdateData(FALSE);	
}

void CSetServerDlg::OnBtPicturePathFind2() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	LPMALLOC pMalloc;

	if(SHGetMalloc (&pMalloc)!= NOERROR) return;

	BROWSEINFO		bInfo;
	LPITEMIDLIST	pidl;

	ZeroMemory((PVOID) &bInfo,sizeof (BROWSEINFO));

	if(!m_strInitDir.IsEmpty())
	{
		OLECHAR       olePath[MAX_PATH];
		ULONG         chEaten;
		ULONG         dwAttributes;
		HRESULT       hr;
		LPSHELLFOLDER pDesktopFolder;

		if(SUCCEEDED(SHGetDesktopFolder(&pDesktopFolder)))
		{
			MultiByteToWideChar(CP_ACP, MB_PRECOMPOSED, m_strInitDir.GetBuffer(MAX_PATH), -1, olePath, MAX_PATH);

			m_strInitDir.ReleaseBuffer(-1);
			hr = pDesktopFolder->ParseDisplayName(NULL,
												NULL,
												olePath,
												&chEaten,
												&pidl,
												&dwAttributes);
			if(FAILED(hr))
			{
				pMalloc ->Free (pidl);
				pMalloc ->Release ();
				return;
			}

			bInfo.pidlRoot = pidl;
		}
	}

	char szPath[MAX_PATH+1]={0,};
	bInfo.hwndOwner = NULL;
	bInfo.pszDisplayName = szPath;//m_strPicPath.GetBuffer(MAX_PATH);
	bInfo.lpszTitle = "";
	bInfo.ulFlags = BIF_RETURNFSANCESTORS|BIF_RETURNONLYFSDIRS;
	bInfo.lpfn = NULL;				// address of callback function
	bInfo.lParam = (LPARAM)this;    // pass address of object to callback function

	if((pidl = ::SHBrowseForFolder(&bInfo)) != NULL)
	{
		//if(::SHGetPathFromIDList(pidl, m_strPicPath.GetBuffer(MAX_PATH)) == FALSE)
		if(::SHGetPathFromIDList(pidl, szPath) == TRUE)
		{
			m_strPicPath2 = szPath;
		}
		else
		{
			m_strPicPath2 = "";
		}
	}

	pMalloc ->Free(pidl);
	pMalloc ->Release();
	UpdateData(FALSE);	
}
void CSetServerDlg::OnBtFingerprintFind() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	LPMALLOC pMalloc;

	if(SHGetMalloc (&pMalloc)!= NOERROR) return;

	BROWSEINFO		bInfo;
	LPITEMIDLIST	pidl;

	ZeroMemory((PVOID) &bInfo,sizeof (BROWSEINFO));

	if(!m_strInitDir.IsEmpty())
	{
		OLECHAR       olePath[MAX_PATH];
		ULONG         chEaten;
		ULONG         dwAttributes;
		HRESULT       hr;
		LPSHELLFOLDER pDesktopFolder;

		if(SUCCEEDED(SHGetDesktopFolder(&pDesktopFolder)))
		{
			MultiByteToWideChar(CP_ACP, MB_PRECOMPOSED, m_strInitDir.GetBuffer(MAX_PATH), -1, olePath, MAX_PATH);

			m_strInitDir.ReleaseBuffer(-1);
			hr = pDesktopFolder->ParseDisplayName(NULL,
												NULL,
												olePath,
												&chEaten,
												&pidl,
												&dwAttributes);
			if(FAILED(hr))
			{
				pMalloc ->Free (pidl);
				pMalloc ->Release ();
				return;
			}

			bInfo.pidlRoot = pidl;
		}
	}

	char szPath[MAX_PATH+1]={0,};
	bInfo.hwndOwner = NULL;
	bInfo.pszDisplayName = szPath;//m_strFingerPath.GetBuffer(MAX_PATH);
	bInfo.lpszTitle = "";
	bInfo.ulFlags = BIF_RETURNFSANCESTORS|BIF_RETURNONLYFSDIRS;
	bInfo.lpfn = NULL;				// address of callback function
	bInfo.lParam = (LPARAM)this;    // pass address of object to callback function

	if((pidl = ::SHBrowseForFolder(&bInfo)) != NULL)
	{
		//if(::SHGetPathFromIDList(pidl, m_strFingerPath.GetBuffer(MAX_PATH)) == FALSE)
		if(::SHGetPathFromIDList(pidl, szPath) == TRUE)
		{
			m_strFingerPath = szPath;
		}
		else
		{
			m_strFingerPath = "";
		}
	}

	pMalloc ->Free(pidl);
	pMalloc ->Release();
	UpdateData(FALSE);		
}

BOOL CSetServerDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	return CDialog::PreTranslateMessage(pMsg);
}

void CSetServerDlg::OnBtResetServerConnect() 
{
	CString strQ;
	strQ.Format("DELETE from tConnectServer");
	BYTE retVal = theApp.udb.dbExecuteQuery(strQ);
	if(retVal == RSP_OK)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
	else
	{
		theApp.udb.ErrorMessage("[D:tConnectServer] Fail to delete Server Connect Log");
	}
}

void CSetServerDlg::OnBtSetFingerOrder() 
{
	if(m_strFingerOrder.GetLength() != 10) m_strFingerOrder = DEF_FINGER_ORDER;

	CSetFingerOrderDlg	dlg;
	strcpy(dlg.sFingerOrder, m_strFingerOrder);
	if(dlg.DoModal() == IDOK) m_strFingerOrder = dlg.sFingerOrder;

	if(m_strFingerOrder.GetLength() != 10) m_strFingerOrder = DEF_FINGER_ORDER;
}

void CSetServerDlg::OnBtSetDdns() 
{
	// TODO: Add your control notification handler code here
	CSetDDNSDlg dlg;
	dlg.DoModal();
}

void CSetServerDlg::OnChVidRange()
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_bUseVID)
	{
		GetDlgItem(IDC_ED_MINVID)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAXVID)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_MINVID)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAXVID)->EnableWindow(FALSE);
	}
}

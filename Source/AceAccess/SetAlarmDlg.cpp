// SetAlarmDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetAlarmDlg.h"
#include "GlobalFunc.h"
#include "SetOptionDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CSetAlarmDlg dialog

bool GetAlarmConfig()
{
	bool	bResult = true;
	char stemp[2048]={0,};

	// Alarm Option
	sc.almPopupMax = GetPrivateProfileInt("Alarm Option", "Popup_Max", 0, theApp.m_szINIPath);
	sc.almPopupSize = GetPrivateProfileInt("Alarm Option", "Popup_Size", 0, theApp.m_szINIPath);
	sc.almPopupTime = GetPrivateProfileInt("Alarm Option", "Popup_Time", 0, theApp.m_szINIPath);
	
	sc.almSoundType = GetPrivateProfileInt("Alarm Option", "Sound_Type", 0, theApp.m_szINIPath);
	GetPrivateProfileString("Alarm Option", "Sound_File", "", stemp, sizeof stemp, theApp.m_szINIPath);
	if(strlen(stemp) > MAX_PATH) strcpy(sc.almSoundFile, "");
	else strcpy(sc.almSoundFile, stemp);

	sc.almDisconnect = GetPrivateProfileInt("Alarm Option", "Disconnect", 0, theApp.m_szINIPath);
	sc.almMatchFail = GetPrivateProfileInt("Alarm Option", "Matching_Fail", 0, theApp.m_szINIPath);
	sc.almCoverOpen = GetPrivateProfileInt("Alarm Option", "Cover_Open", 0, theApp.m_szINIPath);
	sc.almDoorPick = GetPrivateProfileInt("Alarm Option", "Door_Pick", 0, theApp.m_szINIPath);
	sc.almNotClose = GetPrivateProfileInt("Alarm Option", "Not_Close", 0, theApp.m_szINIPath);
	sc.almLockError = GetPrivateProfileInt("Alarm Option", "Lock_Error", 0, theApp.m_szINIPath);
	sc.almBlacklist = GetPrivateProfileInt("Alarm Option", "Blacklist", 0, theApp.m_szINIPath);
	sc.almTailGate = GetPrivateProfileInt("Alarm Option", "TailGate_Error", 0, theApp.m_szINIPath);
	sc.almCounterError = GetPrivateProfileInt("Alarm Option", "Sensor_Error", 0, theApp.m_szINIPath);

	// 긴급 상황 정보 얻기
	long	len;
	BYTE	retVal = theApp.udb.dbRecordRead("tConfig", 13, "",
						"L_FireRange", COL_LONG, &sc.fireRange, sizeof(LONG), &len,
						"L_FireOpen", COL_LONG, &sc.fireOpen, sizeof(LONG), &len,
						"L_FireAlarm", COL_LONG, &sc.fireAlarm, sizeof(LONG), &len,
						"L_FireFinish", COL_LONG, &sc.fireFinish, sizeof(LONG), &len,
						"L_PanicRange", COL_LONG, &sc.panicRange, sizeof(LONG), &len,
						"L_PanicOpen", COL_LONG, &sc.panicOpen, sizeof(LONG), &len,
						"L_PanicAlarm", COL_LONG, &sc.panicAlarm, sizeof(LONG), &len,
						"L_PanicFinish", COL_LONG, &sc.panicFinish, sizeof(LONG), &len,
						"L_CrisisRange", COL_LONG, &sc.crisisRange, sizeof(LONG), &len,
						"L_CrisisOpen", COL_LONG, &sc.crisisOpen, sizeof(LONG), &len,
						"L_CrisisAlarm", COL_LONG, &sc.crisisAlarm, sizeof(LONG), &len,
						"L_CrisisFinish", COL_LONG, &sc.crisisFinish, sizeof(LONG), &len,
						"L_PanicDuress", COL_LONG, &sc.panicDuress, sizeof(LONG), &len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:tConfig] Fail to get Emergency Info.!!!");
		bResult = false;
	}

	return bResult;
}

bool SetAlarmConfig()
{
	bool bResult = true;
	char stemp[256];

	sprintf(stemp, "%d", sc.almPopupMax);
	WritePrivateProfileString("Alarm Option", "Popup_Max", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almPopupSize);
	WritePrivateProfileString("Alarm Option", "Popup_Size", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almPopupTime);
	WritePrivateProfileString("Alarm Option", "Popup_Time", stemp, theApp.m_szINIPath);

	sprintf(stemp, "%d", sc.almSoundType);
	WritePrivateProfileString("Alarm Option", "Sound_Type", stemp, theApp.m_szINIPath);
	WritePrivateProfileString("Alarm Option", "Sound_File", sc.almSoundFile, theApp.m_szINIPath);

	sprintf(stemp, "%d", sc.almDisconnect);
	WritePrivateProfileString("Alarm Option", "Disconnect", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almMatchFail);
	WritePrivateProfileString("Alarm Option", "Matching_Fail", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almCoverOpen);
	WritePrivateProfileString("Alarm Option", "Cover_Open", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almDoorPick);
	WritePrivateProfileString("Alarm Option", "Door_Pick", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almNotClose);
	WritePrivateProfileString("Alarm Option", "Not_Close", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almBlacklist);
	WritePrivateProfileString("Alarm Option", "Lock_Error", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almLockError);
	WritePrivateProfileString("Alarm Option", "Blacklist", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almTailGate);
	WritePrivateProfileString("Alarm Option", "TailGate_Error", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.almCounterError);
	WritePrivateProfileString("Alarm Option", "Sensor_Error", stemp, theApp.m_szINIPath);


	// 긴급 상황 정보 저장
	long	len = sizeof(LONG);
	BYTE	retVal = theApp.udb.dbRecordUpdate("tConfig", 13, "",
						"L_FireRange", COL_LONG, &sc.fireRange, len,
						"L_FireOpen", COL_LONG, &sc.fireOpen, len,
						"L_FireAlarm", COL_LONG, &sc.fireAlarm, len,
						"L_FireFinish", COL_LONG, &sc.fireFinish, len,
						"L_PanicRange", COL_LONG, &sc.panicRange, len,
						"L_PanicOpen", COL_LONG, &sc.panicOpen, len,
						"L_PanicAlarm", COL_LONG, &sc.panicAlarm, len,
						"L_PanicFinish", COL_LONG, &sc.panicFinish, len,
						"L_CrisisRange", COL_LONG, &sc.crisisRange, len,
						"L_CrisisOpen", COL_LONG, &sc.crisisOpen, len,
						"L_CrisisAlarm", COL_LONG, &sc.crisisAlarm, len,
						"L_CrisisFinish", COL_LONG, &sc.crisisFinish, len,
						"L_PanicDuress", COL_LONG, &sc.panicDuress, len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tConfig] Fail to update Emergency Info.!!!");
		bResult = false;
	}

	return bResult;
}

CSetAlarmDlg::CSetAlarmDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetAlarmDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetAlarmDlg)
	m_nPopupMax = 0;
	m_nPopupSize = 0;
	m_nPopupTime = 0;
	m_sSoundFile = _T("");
	m_nSoundType = -1;
	m_bCoverOpen = FALSE;
	m_bDoorPick = FALSE;
	m_bLockError = FALSE;
	m_bNotClose = FALSE;
	m_bDisconnect = FALSE;
	m_bMatchFail = FALSE;
	m_nFireRange = -1;
	m_nPanicRange = -1;
	m_bFireAlarm = FALSE;
	m_bFireOpen = FALSE;
	m_bFireFinish = FALSE;
	m_bPanicAlarm = FALSE;
	m_bPanicFinish = FALSE;
	m_bPanicOpen = FALSE;
	m_nCrisisRange = -1;
	m_bCrisisFinish = FALSE;
	m_bCrisisOpen = FALSE;
	m_bCrisisAlarm = FALSE;
	m_bBlacklist = FALSE;
	m_bCounterError = FALSE;
	m_bTailGate = FALSE;
	m_bPanicDuress = FALSE;
	//}}AFX_DATA_INIT
}


void CSetAlarmDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetAlarmDlg)
	DDX_Control(pDX, IDC_FR_SET_CRISIS, m_frSetCrisis);
	DDX_Control(pDX, IDC_FR_SOUND, m_frSound);
	DDX_Control(pDX, IDC_FR_POPUP, m_frPopup);
	DDX_Control(pDX, IDC_FR_SELECT, m_frSelect);
	DDX_Control(pDX, IDC_FR_SET_FIRE, m_frSetFire);
	DDX_Control(pDX, IDC_FR_SET_PANIC, m_frSetPanic);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btnModify);
	DDX_Text(pDX, IDC_ED_POPUP_MAX, m_nPopupMax);
	DDV_MinMaxLong(pDX, m_nPopupMax, 0, 50);
	DDX_Text(pDX, IDC_ED_POPUP_SIZE, m_nPopupSize);
	DDV_MinMaxLong(pDX, m_nPopupSize, 0, 2);
	DDX_Text(pDX, IDC_ED_POPUP_TIME, m_nPopupTime);
	DDV_MinMaxLong(pDX, m_nPopupTime, 0, 600);
	DDX_Text(pDX, IDC_ED_SOUND_FILE, m_sSoundFile);
	DDV_MaxChars(pDX, m_sSoundFile, MAX_PATH);
	DDX_Radio(pDX, IDC_RB_SOUND_TYPE0, m_nSoundType);
	DDX_Check(pDX, IDC_CH_COVER_OPEN, m_bCoverOpen);
	DDX_Check(pDX, IDC_CH_DOOR_PICK, m_bDoorPick);
	DDX_Check(pDX, IDC_CH_LOCK_ERROR, m_bLockError);
	DDX_Check(pDX, IDC_CH_NOT_CLOSE, m_bNotClose);
	DDX_Check(pDX, IDC_CH_DISCONNECT, m_bDisconnect);
	DDX_Check(pDX, IDC_CH_MATCH_FAIL, m_bMatchFail);
	DDX_CBIndex(pDX, IDC_CB_FIRE_RANGE, m_nFireRange);
	DDX_CBIndex(pDX, IDC_CB_PANIC_RANGE, m_nPanicRange);
	DDX_Check(pDX, IDC_CH_FIRE_ALARM, m_bFireAlarm);
	DDX_Check(pDX, IDC_CH_FIRE_OPEN, m_bFireOpen);
	DDX_Check(pDX, IDC_CH_FIRE_FINISH, m_bFireFinish);
	DDX_Check(pDX, IDC_CH_PANIC_ALARM, m_bPanicAlarm);
	DDX_Check(pDX, IDC_CH_PANIC_FINISH, m_bPanicFinish);
	DDX_Check(pDX, IDC_CH_PANIC_OPEN, m_bPanicOpen);
	DDX_CBIndex(pDX, IDC_CB_CRISIS_RANGE, m_nCrisisRange);
	DDX_Check(pDX, IDC_CH_CRISIS_FINISH, m_bCrisisFinish);
	DDX_Check(pDX, IDC_CH_CRISIS_OPEN, m_bCrisisOpen);
	DDX_Check(pDX, IDC_CH_CRISIS_ALARM, m_bCrisisAlarm);
	DDX_Check(pDX, IDC_CH_BLACKLIST, m_bBlacklist);
	DDX_Check(pDX, IDC_CH_COUNTER_ERROR, m_bCounterError);
	DDX_Check(pDX, IDC_CH_TAILGATE, m_bTailGate);
	DDX_Check(pDX, IDC_CH_DURESSFINGER, m_bPanicDuress);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetAlarmDlg, CDialog)
	//{{AFX_MSG_MAP(CSetAlarmDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_FIND, OnBtFind)
	ON_BN_CLICKED(IDC_RB_SOUND_TYPE0, OnRbSoundType)
	ON_BN_CLICKED(IDC_RB_SOUND_TYPE1, OnRbSoundType)
	ON_BN_CLICKED(IDC_RB_SOUND_TYPE2, OnRbSoundType)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetAlarmDlg message handlers
BOOL CSetAlarmDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	((CSetOptionDlg*)pDlg)->pTabDlg[2] = this;

	RefreshControls();

	m_nPopupMax = sc.almPopupMax;
	m_nPopupSize = sc.almPopupSize;
	m_nPopupTime = sc.almPopupTime;

	m_nSoundType = sc.almSoundType;
	m_sSoundFile = sc.almSoundFile;

	m_bDisconnect = sc.almDisconnect;
	m_bMatchFail = sc.almMatchFail;
	m_bCoverOpen = sc.almCoverOpen;
	m_bDoorPick = sc.almDoorPick;
	m_bNotClose = sc.almNotClose;
	m_bLockError = sc.almLockError;
	m_bBlacklist = sc.almBlacklist;
	m_bTailGate = sc.almTailGate;
	m_bCounterError = sc.almCounterError;

	((CComboBox*)GetDlgItem(IDC_CB_FIRE_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE0));
	((CComboBox*)GetDlgItem(IDC_CB_FIRE_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE1));
	((CComboBox*)GetDlgItem(IDC_CB_FIRE_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE2));
	m_nFireRange = sc.fireRange;
	((CComboBox*)GetDlgItem(IDC_CB_PANIC_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE0));
	((CComboBox*)GetDlgItem(IDC_CB_PANIC_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE1));
	((CComboBox*)GetDlgItem(IDC_CB_PANIC_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE2));
	m_nPanicRange = sc.panicRange;
	((CComboBox*)GetDlgItem(IDC_CB_CRISIS_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE0));
	((CComboBox*)GetDlgItem(IDC_CB_CRISIS_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE1));
	((CComboBox*)GetDlgItem(IDC_CB_CRISIS_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE2));
	m_nCrisisRange = sc.crisisRange;

	m_bFireOpen = sc.fireOpen;
	m_bFireAlarm = sc.fireAlarm;
	m_bFireFinish = sc.fireFinish;
	m_bPanicOpen = sc.panicOpen;
	m_bPanicAlarm = sc.panicAlarm;
	m_bPanicFinish = sc.panicFinish;
	m_bCrisisOpen = sc.crisisOpen;
	m_bCrisisAlarm = sc.crisisAlarm;
	m_bCrisisFinish = sc.crisisFinish;
	m_bPanicDuress = sc.panicDuress;



	GetDlgItem(IDC_CH_TAILGATE)->ShowWindow(SW_NORMAL);

	
	UpdateData(FALSE);

	OnRbSoundType();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetAlarmDlg::RefreshControls()
{
	// Text 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARM_OPTION_SETTING)); // Title
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_RB_SOUND_TYPE0)->SetWindowText(theApp.multiLang->GetTextItem(TDC_NOT_USE));
	GetDlgItem(IDC_RB_SOUND_TYPE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_BUZZ));
	GetDlgItem(IDC_RB_SOUND_TYPE2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_SOUND));
	GetDlgItem(IDC_ST_FILE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FILENAME));
	GetDlgItem(IDC_BT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FIND));
	GetDlgItem(IDC_ST_POPUP_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_POPUP_MAX));
	GetDlgItem(IDC_ST_POPUP_SIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_POPUP_SIZE));
	GetDlgItem(IDC_ST_POPUP_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_POPUP_TIME));

	GetDlgItem(IDC_CH_DISCONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL11));
	GetDlgItem(IDC_CH_MATCH_FAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MATCHING_FAIL));
	GetDlgItem(IDC_CH_COVER_OPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL15));
	GetDlgItem(IDC_CH_DOOR_PICK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL25));
	GetDlgItem(IDC_CH_NOT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL26));
	GetDlgItem(IDC_CH_LOCK_ERROR)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL28));
	GetDlgItem(IDC_CH_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));
	GetDlgItem(IDC_CH_COUNTER_ERROR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_COUNTER_ERROR));
	GetDlgItem(IDC_CH_TAILGATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TAILGATE_ERROR));

	GetDlgItem(IDC_ST_FIRE_RANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE));
	GetDlgItem(IDC_ST_PANIC_RANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE));
	GetDlgItem(IDC_ST_CRISIS_RANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CONTROL_RANGE));

	GetDlgItem(IDC_CH_FIRE_OPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DOORS_OPEN));
	GetDlgItem(IDC_CH_FIRE_ALARM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_ON));
	GetDlgItem(IDC_CH_FIRE_FINISH)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EMERENCY_FINISH));
	GetDlgItem(IDC_CH_PANIC_OPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DOORS_OPEN));
	GetDlgItem(IDC_CH_PANIC_ALARM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_ON));
	GetDlgItem(IDC_CH_PANIC_FINISH)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EMERENCY_FINISH));
	GetDlgItem(IDC_CH_CRISIS_OPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DOORS_OPEN));
	GetDlgItem(IDC_CH_CRISIS_ALARM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ALARM_ON));
	GetDlgItem(IDC_CH_CRISIS_FINISH)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EMERENCY_FINISH));

	GetDlgItem(IDC_CH_DURESSFINGER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));



	// 버턴 변경
	m_btnModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);		

	// Frame 변경
	m_frPopup.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARM_POPUP));

	m_frSound.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARM_SOUND));

	m_frSelect.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARM_SELECT));

	m_frSetFire.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_FIRE));

	m_frSetPanic.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_PANIC));

	m_frSetCrisis.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_CRISIS));

}

HBRUSH CSetAlarmDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetAlarmDlg::OnBtModify()
{	
	if(!UpdateData(TRUE)) return;

	sc.almPopupMax = m_nPopupMax;
	sc.almPopupSize = m_nPopupSize;
	sc.almPopupTime = m_nPopupTime;
	
	sc.almSoundType = m_nSoundType;
	strncpy(sc.almSoundFile, m_sSoundFile, MAX_PATH);

	sc.almDisconnect = m_bDisconnect ? 1 : 0;
	sc.almMatchFail = m_bMatchFail ? 1 : 0;
	sc.almCoverOpen = m_bCoverOpen ? 1 : 0;
	sc.almDoorPick = m_bDoorPick ? 1 : 0;
	sc.almNotClose = m_bNotClose ? 1 : 0;
	sc.almLockError = m_bLockError ? 1 : 0;
	sc.almBlacklist = m_bBlacklist ? 1 : 0;
	sc.almTailGate = m_bTailGate ? 1 : 0;
	sc.almCounterError = m_bCounterError ? 1 : 0;

	sc.fireRange = m_nFireRange;
	sc.fireOpen = m_bFireOpen ? 1 : 0;
	sc.fireAlarm = m_bFireAlarm ? 1 : 0;
	sc.fireFinish = m_bFireFinish ? 1 : 0;

	sc.panicRange = m_nPanicRange;
	sc.panicOpen = m_bPanicOpen ? 1 : 0;
	sc.panicAlarm = m_bPanicAlarm ? 1 : 0;
	sc.panicFinish = m_bPanicFinish ? 1 : 0;
	sc.panicDuress = m_bPanicDuress ? 1 : 0; //2014.11.14 이재우

	sc.crisisRange = m_nCrisisRange;
	sc.crisisOpen = m_bCrisisOpen ? 1 : 0;
	sc.crisisAlarm = m_bCrisisAlarm ? 1 : 0;
	sc.crisisFinish = m_bCrisisFinish ? 1 : 0;

	SetAlarmConfig();
	// 수정 Log 남김
	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDS_ALARM_OPTION_SETTING));

	BroadcastClientModify(JOB_CLASS_CONFIG, JOB_PROC_MODIFY, sc.logon.uid, 0, 0);

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));

	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);
}


void CSetAlarmDlg::OnBtFind() 
{
	UpdateData(TRUE);

	CFileDialog dlg(TRUE, "*", "*.wav", OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
					"WAVE Files (*.wav)|*.wav||", this);
	if (dlg.DoModal() == IDOK)
	{
		m_sSoundFile = dlg.GetPathName();
		m_sSoundFile.MakeLower(); // 소문자로 변환

		if(m_sSoundFile.Right(4) != ".wav")
		{
			AfxMessageBox("Please select only wave files....");
			m_sSoundFile = "";
		}
	}
	UpdateData(FALSE);
}

void CSetAlarmDlg::OnRbSoundType()
{
	UpdateData(TRUE);

	if(m_nSoundType == 2) // Sound
	{
		GetDlgItem(IDC_ED_SOUND_FILE)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FIND)->EnableWindow(TRUE);
	}
	else // None, Buzz
	{
		GetDlgItem(IDC_ED_SOUND_FILE)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_FIND)->EnableWindow(FALSE);
	}
	UpdateData(FALSE);
}


BOOL CSetAlarmDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

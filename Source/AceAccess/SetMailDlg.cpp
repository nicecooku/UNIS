// SetMailDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetMailDlg.h"
#include "GlobalFunc.h"
#include "SetOptionDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMailDlg dialog

CSetMailDlg::CSetMailDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMailDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMailDlg)
	m_bDoorPick = FALSE;
	m_bLockError = FALSE;
	m_bNotClose = FALSE;
	m_bDisconnect = FALSE;
	m_bEmergency = FALSE;
	m_bExternal = FALSE;
	m_bMailFlag = FALSE;
	m_sBCC = _T("");
	m_sCC = _T("");
	m_sFROM = _T("");
	m_sID = _T("");
	m_nPort = 0;
	m_sPWD = _T("");
	m_sSender = _T("");
	m_sServer = _T("");
	m_sTO = _T("");
	m_bCoverOpen = FALSE;
	m_bBlacklist = FALSE;
	m_bCounterError = FALSE;
	m_bTailGate = FALSE;
	m_bMatchingFail = FALSE;
	m_bAttachPicture = FALSE;
	m_nSecurity = 0;
	m_bDuressFinger = FALSE;
	//}}AFX_DATA_INIT
}


void CSetMailDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMailDlg)
	DDX_Control(pDX, IDC_FR_MAIL_SELECT, m_frMailSelect);
	DDX_Control(pDX, IDC_FR_MAIL_CONFIG, m_frMailConfig);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btnModify);
	DDX_Check(pDX, IDC_CH_DOOR_PICK, m_bDoorPick);
	DDX_Check(pDX, IDC_CH_LOCK_ERROR, m_bLockError);
	DDX_Check(pDX, IDC_CH_NOT_CLOSE, m_bNotClose);
	DDX_Check(pDX, IDC_CH_DISCONNECT, m_bDisconnect);
	DDX_Check(pDX, IDC_CH_EMERGENCY, m_bEmergency);
	DDX_Check(pDX, IDC_CH_EXTERNAL, m_bExternal);
	DDX_Check(pDX, IDC_CH_MAIL_FLAG, m_bMailFlag);
	DDX_Text(pDX, IDC_ED_MAIL_BCC, m_sBCC);
	DDV_MaxChars(pDX, m_sBCC, 255);
	DDX_Text(pDX, IDC_ED_MAIL_CC, m_sCC);
	DDV_MaxChars(pDX, m_sCC, 255);
	DDX_Text(pDX, IDC_ED_MAIL_FROM, m_sFROM);
	DDV_MaxChars(pDX, m_sFROM, 127);
	DDX_Text(pDX, IDC_ED_MAIL_ID, m_sID);
	DDV_MaxChars(pDX, m_sID, 127);
	DDX_Text(pDX, IDC_ED_MAIL_PORT, m_nPort);
	DDX_Text(pDX, IDC_ED_MAIL_PWD, m_sPWD);
	DDV_MaxChars(pDX, m_sPWD, 127);
	DDX_Text(pDX, IDC_ED_MAIL_SENDER, m_sSender);
	DDV_MaxChars(pDX, m_sSender, 127);
	DDX_Text(pDX, IDC_ED_MAIL_SERVER, m_sServer);
	DDV_MaxChars(pDX, m_sServer, 127);
	DDX_Text(pDX, IDC_ED_MAIL_TO, m_sTO);
	DDV_MaxChars(pDX, m_sTO, 255);
	DDX_Check(pDX, IDC_CH_COVER_OPEN, m_bCoverOpen);
	DDX_Check(pDX, IDC_CH_BLACKLIST, m_bBlacklist);
	DDX_Check(pDX, IDC_CH_COUNTER_ERROR, m_bCounterError);
	DDX_Check(pDX, IDC_CH_TAILGATE, m_bTailGate);
	DDX_Check(pDX, IDC_CH_MATCHING_FAIL, m_bMatchingFail);
	DDX_Check(pDX, IDC_CH_ATTACH_PICTURE, m_bAttachPicture);
	DDX_Check(pDX, IDC_CH_DURESS, m_bDuressFinger);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMailDlg, CDialog)
	//{{AFX_MSG_MAP(CSetMailDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_CH_MAIL_FLAG, OnChMailFlag)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMailDlg message handlers
BOOL CSetMailDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	((CSetOptionDlg*)pDlg)->pTabDlg[3] = this;

	RefreshControls();

	if(!GetMailConfig())
	{
		EndDialog(0);
		return FALSE;
	}

	
	GetDlgItem(IDC_CH_TAILGATE)->ShowWindow(SW_NORMAL);

	UpdateData(FALSE);
	OnChMailFlag();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMailDlg::RefreshControls()
{
	// Text 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARM_OPTION_SETTING)); // Title
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_CH_MAIL_FLAG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_USE_MAIL_SERVICE));
	GetDlgItem(IDC_ST_MAIL_SERVER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_SERVER));
	GetDlgItem(IDC_ST_MAIL_PORT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_PORT));
	GetDlgItem(IDC_ST_MAIL_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_ID));
	GetDlgItem(IDC_ST_MAIL_PWD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_PWD));
	GetDlgItem(IDC_ST_MAIL_FROM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_FROM));
	GetDlgItem(IDC_ST_MAIL_SENDER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_SENDER));
	GetDlgItem(IDC_ST_MAIL_TO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_TO));
	GetDlgItem(IDC_ST_MAIL_CC)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_CC));
	GetDlgItem(IDC_ST_MAIL_BCC)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_BCC));

	GetDlgItem(IDC_CH_DISCONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL11));
	GetDlgItem(IDC_CH_COVER_OPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL15));
	GetDlgItem(IDC_CH_DOOR_PICK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL25));
	GetDlgItem(IDC_CH_NOT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL26));
	GetDlgItem(IDC_CH_LOCK_ERROR)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL28));
	GetDlgItem(IDC_CH_EMERGENCY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS4));
	GetDlgItem(IDC_CH_EXTERNAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS5));
	GetDlgItem(IDC_CH_BLACKLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));
	GetDlgItem(IDC_CH_COUNTER_ERROR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_COUNTER_ERROR));
	GetDlgItem(IDC_CH_TAILGATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TAILGATE_ERROR));
	GetDlgItem(IDC_CH_MATCHING_FAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MATCHING_FAIL));
	GetDlgItem(IDC_CH_ATTACH_PICTURE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ATTACH_PICTURE));

	GetDlgItem(IDC_ST_ADDRESS_SAMPLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADDRESS_SAMPLE));
	GetDlgItem(IDC_CH_DURESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));

	// 버턴 변경
	m_btnModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Frame 변경
	m_frMailConfig.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_CONFIG));
	m_frMailSelect.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
	.SetWindowText(theApp.multiLang->GetTextItem(TDC_MAIL_SELECT));

	//보안 설정
	GetDlgItem(IDC_ST_MAIL_SECURITY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SMTP_SECURITY));	
	((CComboBox *)GetDlgItem(IDC_CB_SECURITY))->AddString("No Security");
	((CComboBox *)GetDlgItem(IDC_CB_SECURITY))->AddString("TLS");
	((CComboBox *)GetDlgItem(IDC_CB_SECURITY))->AddString("SSL");
	((CComboBox *)GetDlgItem(IDC_CB_SECURITY))->SetCurSel(0);

}

bool CSetMailDlg::GetMailConfig()
{
	long nMailFlag, nMailPort, nDisconnect, nCoverOpen, nDoorPick, nNotClose, nLockError, nEmergency, nExternal, nBlacklist, nCounterError, nTailGateError, nMailSecurity;
	long nDuressFinger;
	long nMatchingFail, nAttachPicture;
	char sMailServer[128], sMailID[128], sMailPWD[128], sMailSender[128], sMailFROM[128], sMailTO[256], sMailCC[256], sMailBCC[256];

	bool bResult = true;
	// 메일 설정값 얻기
	long	len;
	BYTE	retVal = theApp.udb.dbRecordRead("tMailConfig", 24, "",
						"L_MailFlag", COL_LONG, &nMailFlag, sizeof(LONG), &len,
						"C_MailServer", COL_VCHAR, sMailServer, sizeof(sMailServer), &len,
						"L_MailPort", COL_LONG, &nMailPort, sizeof(LONG), &len,
						"C_MailID", COL_VCHAR, sMailID, sizeof(sMailID), &len,
						"C_MailPWD", COL_VCHAR, sMailPWD, sizeof(sMailPWD), &len,
						"C_MailSender", COL_VCHAR, sMailSender, sizeof(sMailSender), &len,
						"C_MailFROM", COL_VCHAR, sMailFROM, sizeof(sMailFROM), &len,
						"C_MailTO", COL_VCHAR, sMailTO, sizeof(sMailTO), &len,
						"C_MailCC", COL_VCHAR, sMailCC, sizeof(sMailCC), &len,
						"C_MailBCC", COL_VCHAR, sMailBCC, sizeof(sMailBCC), &len,
						"L_Disconnect", COL_LONG, &nDisconnect, sizeof(LONG), &len,
						"L_CoverOpen", COL_LONG, &nCoverOpen, sizeof(LONG), &len,
						"L_DoorPick", COL_LONG, &nDoorPick, sizeof(LONG), &len,
						"L_NotClose", COL_LONG, &nNotClose, sizeof(LONG), &len,
						"L_LockError", COL_LONG, &nLockError, sizeof(LONG), &len,
						"L_Emergency", COL_LONG, &nEmergency, sizeof(LONG), &len,
						"L_External", COL_LONG, &nExternal, sizeof(LONG), &len,
						"L_Blacklist", COL_LONG, &nBlacklist, sizeof(LONG), &len,
						"L_CounterError", COL_LONG, &nCounterError, sizeof(LONG), &len,
						"L_TailGateError", COL_LONG, &nTailGateError, sizeof(LONG), &len,
						"L_MatchingFail", COL_LONG, &nMatchingFail, sizeof(LONG), &len,
						"L_AttachPicture", COL_LONG, &nAttachPicture, sizeof(LONG), &len,
						"L_Security", COL_LONG, &nMailSecurity, sizeof(LONG), &len,
						"L_DuressFinger", COL_LONG, &nDuressFinger, sizeof(LONG), &len);

	if(retVal == RSP_OK)
	{
		m_bMailFlag = nMailFlag;
		m_sServer = sMailServer;
		m_nPort = nMailPort;
		m_sID = sMailID;
		m_sPWD = sMailPWD;
		m_sSender = sMailSender;
		m_sFROM = sMailFROM;
		m_sTO = sMailTO;
		m_sCC = sMailCC;
		m_sBCC = sMailBCC;

		m_bDisconnect = nDisconnect;
		m_bCoverOpen = nCoverOpen;
		m_bDoorPick = nDoorPick;
		m_bNotClose = nNotClose;
		m_bLockError = nLockError;
		m_bEmergency = nEmergency;
		m_bExternal = nExternal;
		m_bBlacklist = nBlacklist;
		m_bCounterError = nCounterError;
		m_bTailGate = nTailGateError;
		m_bMatchingFail = nMatchingFail;
		m_bAttachPicture = nAttachPicture;
		m_bDuressFinger = nDuressFinger;

		((CComboBox *)GetDlgItem(IDC_CB_SECURITY))->SetCurSel(nMailSecurity);
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tMailConfig] Fail to get Mail_Config.!!!");
		bResult = false;
	}
	return bResult;
}

bool CSetMailDlg::SetMailConfig()
{
	bool bResult = true;

	long nMailFlag, nMailPort, nDisconnect, nCoverOpen, nDoorPick, nNotClose, nLockError, nEmergency, nExternal, nBlacklist, nCounterError, nTailGateError, nSecurity;
	long nMatchingFail, nAttachPicture, nDuressFinger;
	char sMailServer[128], sMailID[128], sMailPWD[128], sMailSender[128], sMailFROM[128], sMailTO[256], sMailCC[256], sMailBCC[256];

	nMailFlag = m_bMailFlag ? 1 : 0;
	strcpy(sMailServer, m_sServer);
	nMailPort = m_nPort;
	strcpy(sMailID, m_sID);
	strcpy(sMailPWD, m_sPWD);
	strcpy(sMailSender, m_sSender);
	strcpy(sMailFROM, m_sFROM);
	strcpy(sMailTO, m_sTO);
	strcpy(sMailCC, m_sCC);
	strcpy(sMailBCC, m_sBCC);

	nDisconnect = m_bDisconnect ? 1 : 0;
	nCoverOpen = m_bCoverOpen ? 1 : 0;
	nDoorPick = m_bDoorPick ? 1 : 0;
	nNotClose = m_bNotClose ? 1 : 0;
	nLockError = m_bLockError ? 1 : 0;
	nEmergency = m_bEmergency ? 1 : 0;
	nExternal = m_bExternal ? 1 : 0;
	nBlacklist = m_bBlacklist ? 1 : 0;
	nCounterError = m_bCounterError ? 1 : 0;
	nTailGateError = m_bTailGate ? 1 : 0;
	nMatchingFail = m_bMatchingFail ? 1 : 0;
	nAttachPicture = m_bAttachPicture ? 1 : 0;
	nDuressFinger = m_bDuressFinger ? 1 : 0;
	nSecurity = ((CComboBox *)GetDlgItem(IDC_CB_SECURITY))->GetCurSel();
	// 메일 설정값 저장
	long	len = sizeof(LONG);
	BYTE	retVal = theApp.udb.dbRecordUpdate("tMailConfig", 24, "",
						"L_MailFlag", COL_LONG, &nMailFlag, len,
						"C_MailServer", COL_VCHAR, sMailServer, strlen(sMailServer),
						"L_MailPort", COL_LONG, &nMailPort, len,
						"C_MailID", COL_VCHAR, sMailID, strlen(sMailID),
						"C_MailPWD", COL_VCHAR, sMailPWD, strlen(sMailPWD),
						"C_MailSender", COL_VCHAR, sMailSender, strlen(sMailSender),
						"C_MailFROM", COL_VCHAR, sMailFROM, strlen(sMailFROM),
						"C_MailTO", COL_VCHAR, sMailTO, strlen(sMailTO),
						"C_MailCC", COL_VCHAR, sMailCC, strlen(sMailCC),
						"C_MailBCC", COL_VCHAR, sMailBCC, strlen(sMailBCC),
						"L_Disconnect", COL_LONG, &nDisconnect, len,
						"L_CoverOpen", COL_LONG, &nCoverOpen, len,
						"L_DoorPick", COL_LONG, &nDoorPick, len,
						"L_NotClose", COL_LONG, &nNotClose, len,
						"L_LockError", COL_LONG, &nLockError, len,
						"L_Emergency", COL_LONG, &nEmergency, len,
						"L_External", COL_LONG, &nExternal, len,
						"L_Blacklist", COL_LONG, &nBlacklist, len,
						"L_CounterError", COL_LONG, &nCounterError, len,
						"L_TailGateError", COL_LONG, &nTailGateError, len,
						"L_MatchingFail", COL_LONG, &nMatchingFail, len,
						"L_AttachPicture", COL_LONG, &nAttachPicture, len,
						"L_Security", COL_LONG, &nSecurity, len,
						"L_DuressFinger", COL_LONG, &nDuressFinger, len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tMailConfig] Fail to update Mail_Config.!!!");
		bResult = false;
	}

	return bResult;
}

HBRUSH CSetMailDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMailDlg::OnBtModify()
{	
	if(!UpdateData(TRUE)) return;

	SetMailConfig();
	// 수정 Log 남김
	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_MAIL, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDS_MAIL_OPTION_SETTING));

	BroadcastClientModify(JOB_CLASS_MAIL, JOB_PROC_MODIFY, sc.logon.uid, 0, 0);

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MAIL_CONFIG_CHANGED));

	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);
}

void CSetMailDlg::OnChMailFlag() 
{
	UpdateData(TRUE);

	if(m_bMailFlag)
	{
		GetDlgItem(IDC_ED_MAIL_SERVER)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_PORT)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_ID)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_PWD)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_SENDER)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_FROM)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_TO)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_CC)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_MAIL_BCC)->EnableWindow(TRUE);

		GetDlgItem(IDC_CH_DISCONNECT)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_COVER_OPEN)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_DOOR_PICK)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_NOT_CLOSE)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_LOCK_ERROR)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_EMERGENCY)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_EXTERNAL)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_BLACKLIST)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_COUNTER_ERROR)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_TAILGATE)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_MATCHING_FAIL)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_ATTACH_PICTURE)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_DURESS)->EnableWindow(TRUE);


		GetDlgItem(IDC_CB_SECURITY)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_MAIL_SERVER)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_PORT)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_ID)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_PWD)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_SENDER)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_FROM)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_TO)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_CC)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_MAIL_BCC)->EnableWindow(FALSE);

		GetDlgItem(IDC_CH_DISCONNECT)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_COVER_OPEN)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_DOOR_PICK)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_NOT_CLOSE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_LOCK_ERROR)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_EMERGENCY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_EXTERNAL)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_BLACKLIST)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_COUNTER_ERROR)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_TAILGATE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MATCHING_FAIL)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_ATTACH_PICTURE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_DURESS)->EnableWindow(FALSE);

		GetDlgItem(IDC_CB_SECURITY)->EnableWindow(FALSE);
	}

	UpdateData(FALSE);

}

BOOL CSetMailDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	return CDialog::PreTranslateMessage(pMsg);
}

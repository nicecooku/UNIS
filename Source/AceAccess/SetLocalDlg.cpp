// SetLocalDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetLocalDlg.h"
#include "GlobalFunc.h"
#include "SetOptionDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include <afxpriv.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CSetLocalDlg dialog

bool GetClientConfig()
{
	char stemp[2048]={0,};

	// Database Config
	GetPrivateProfileString("Server Config", "UDBServerIP", "127.0.0.1", sc.udbServerIP, sizeof sc.udbServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UDBServerPort", "9872", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.udbServerPort = atol(stemp);
	// 서버 Config
	GetPrivateProfileString("Server Config", "UNIS_ServerIP", "127.0.0.1", sc.unisServerIP, sizeof sc.unisServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UNIS_ServerPort", "9871", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.unisServerPort = atol(stemp);

	// Client Config
	GetPrivateProfileString("Client Config", "TrayLogon", "Y", stemp, sizeof stemp, theApp.m_szINIPath);
	if(stemp[0] == 'N' || stemp[0] == 'n') sc.traylogon = 0;
	else sc.traylogon = 1;
	GetPrivateProfileString("Client Config", "DoorRemoteControl", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.doorRemoteCtrl = atol(stemp);
	GetPrivateProfileString("Client Config", "MaxListNum", "1000", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.maxListNum = atol(stemp);
	if(sc.maxListNum > MAX_MONITOR_LIST) sc.maxListNum = MAX_MONITOR_LIST;
	GetPrivateProfileString("Client Config", "MaxSearchNum", "10000", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.maxSearchNum = atol(stemp);
	if(sc.maxSearchNum > MAX_SEARCH_LIST) sc.maxSearchNum = MAX_SEARCH_LIST;

	GetPrivateProfileString("Client Config", "PrintFontName", "FixedSys", sc.printFontName, sizeof sc.printFontName, theApp.m_szINIPath);
	GetPrivateProfileString("Client Config", "PrintFontSize", "17", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.printFontSize = atol(stemp);
	GetPrivateProfileString("Client Config", "PrintFontChar", "17", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.printFontChar = atol(stemp);

	GetPrivateProfileString("Client Config", "CaptureQulity", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.CaptureQulity = atol(stemp);

	// Monitor Config
	GetPrivateProfileString("Monitor Config", "MapDrawingList", "N", stemp, sizeof stemp, theApp.m_szINIPath);
	if(stemp[0] == 'N' || stemp[0] == 'n') sc.mapDrawingList = false;
	else sc.mapDrawingList = true;
	GetPrivateProfileString("Monitor Config", "Client", "Y", stemp, sizeof stemp, theApp.m_szINIPath);
	if(stemp[0] == 'N' || stemp[0] == 'n') sc.monitorClient = false;
	else sc.monitorClient = true;
	GetPrivateProfileString("Monitor Config", "Terminal", "Y", stemp, sizeof stemp, theApp.m_szINIPath);
	if(stemp[0] == 'N' || stemp[0] == 'n') sc.monitorTerminal = false;
	else sc.monitorTerminal = true;
	GetPrivateProfileString("Monitor Config", "Width", "200", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.monitorWidth = atol(stemp);

	// Popup Config(적용 단말기 ID는 직접 처리)
	GetPrivateProfileString("Popup Config", "MaxPopup", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.maxpopup = atoi(stemp);
	GetPrivateProfileString("Popup Config", "CloseTime", "100", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.closetime = atoi(stemp);
	GetPrivateProfileString("Popup Config", "PopupSize", "2", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.popupsize = atoi(stemp);
	GetPrivateProfileString("Popup Config", "Terminal", "", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.mapTerminal.clear();
	

	CString	str;
	int		nIndex = 0;  
	char	seps[]   = ";";
	char *	token;
	token = strtok(stemp, seps);
	while( token != NULL )
	{
		// Add Item to List
		str.Format("%s", token);
		sc.mapTerminal[nIndex++] = atoi(str);
		// Get next token: 
		token = strtok( NULL, seps );
	}

	// Card Serial Format
	GetPrivateProfileString("Card Serial Format", "TotalSerialByteNum", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.TotalSerialBytes = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_0", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[0] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_1", "1", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[1] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_2", "2", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[2] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_3", "3", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[3] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_4", "4", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[4] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_5", "5", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[5] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_6", "6", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[6] = atoi(stemp);
	GetPrivateProfileString("Card Serial Format", "ByteIndex_7", "7", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.SerialByteIndex[7] = atoi(stemp);

	// External Controller 2012-10-08 by kyc
	GetPrivateProfileString("External Controller", "IsUsed", "1", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.isUsed=atoi(stemp);
	GetPrivateProfileString("External Controller", "ControllerType", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.controlType=atoi(stemp);
	GetPrivateProfileString("External Controller", "RemoteHost", "LocalHost", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.remoteHost.Format("%s",stemp);	
	GetPrivateProfileString("External  Control", "RemotePort", "8025", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.remotePort=atoi(stemp);
	GetPrivateProfileString("External Controller", "UserName", "OEM Client", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.userName.Format("%s",stemp);
	GetPrivateProfileString("External Controller", "UserPassword", "1234", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.userPassword.Format("%s",stemp);
	GetPrivateProfileString("External Controller", "IsBatch", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.isBatch=atoi(stemp);
	GetPrivateProfileString("External Controller", "BatchType", "0", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.batchType=atoi(stemp);
	GetPrivateProfileString("External Controller", "BatchTime", "0000", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.exControl.batchTime=atoi(stemp);


	// CSV Format
	GetPrivateProfileString("CSV Format", "Fields", "", stemp, sizeof stemp, theApp.m_szINIPath);
	//sc.listCSVFormat.RemoveAll();
	memset(sc.arrayCSVFormat, 0, sizeof(sc.arrayCSVFormat));
	token = strtok(stemp, seps);
	sc.arraryIndex = 0;
	sc.arrayCSVFormat[sc.arraryIndex++] = 1; // ID는 필수
	while( token != NULL )
	{
		// Add Item to List
		str.Format("%s", token);
		if(str.Compare("01") != 0) 
			sc.arrayCSVFormat[sc.arraryIndex++] = atoi(str);
		// Get next token: 
		token = strtok( NULL, seps );
	}


	return(true);
}

bool SetClientConfig()
{
	char stemp[256];

	// Database Config
	WritePrivateProfileString("Server Config", "UDBServerIP", sc.udbServerIP, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.udbServerPort);
	WritePrivateProfileString("Server Config", "UDBServerPort", stemp, theApp.m_szINIPath);
	// Server Config
	WritePrivateProfileString("Server Config", "UNIS_ServerIP", sc.unisServerIP, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.unisServerPort);
	WritePrivateProfileString("Server Config", "UNIS_ServerPort", stemp, theApp.m_szINIPath);

	// Client Config
	if(sc.traylogon) sprintf(stemp, "Y");
	else sprintf(stemp, "N");
	WritePrivateProfileString("Client Config", "TrayLogon", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.doorRemoteCtrl);
	WritePrivateProfileString("Client Config", "DoorRemoteControl", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.maxListNum);
	WritePrivateProfileString("Client Config", "MaxListNum", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.maxSearchNum);
	WritePrivateProfileString("Client Config", "MaxSearchNum", stemp, theApp.m_szINIPath);

	WritePrivateProfileString("Client Config", "PrintFontName", sc.printFontName, theApp.m_szINIPath);	
	sprintf(stemp, "%d", sc.printFontSize);
	WritePrivateProfileString("Client Config", "PrintFontSize", stemp, theApp.m_szINIPath);	
	sprintf(stemp, "%d", sc.printFontChar);
	WritePrivateProfileString("Client Config", "PrintFontChar", stemp, theApp.m_szINIPath);	

	// Monitor Config
	if(sc.mapDrawingList) sprintf(stemp, "Y");
	else sprintf(stemp, "N");
	WritePrivateProfileString("Monitor Config", "MapDrawingList", stemp, theApp.m_szINIPath);	
	if(sc.monitorClient) sprintf(stemp, "Y");
	else sprintf(stemp, "N");
	WritePrivateProfileString("Monitor Config", "Client", stemp, theApp.m_szINIPath);	
	if(sc.monitorTerminal) sprintf(stemp, "Y");
	else sprintf(stemp, "N");
	WritePrivateProfileString("Monitor Config", "Terminal", stemp, theApp.m_szINIPath);	
	sprintf(stemp, "%d", sc.monitorWidth);
	WritePrivateProfileString("Monitor Config", "Width", stemp, theApp.m_szINIPath);	

	// Popup Config(적용 단말기 ID는 직접 처리)
	sprintf(stemp, "%d", sc.maxpopup);
	WritePrivateProfileString("Popup Config", "MaxPopup", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.closetime);
	WritePrivateProfileString("Popup Config", "CloseTime", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.popupsize);
	WritePrivateProfileString("Popup Config", "PopupSize", stemp, theApp.m_szINIPath);
	
	return(true);
}

CSetLocalDlg::CSetLocalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetLocalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetLocalDlg)
	m_traylogon = FALSE;
	m_maxListNum = 0;
	m_maxSearchNum = 0;
	m_printfontname = _T("");
	m_printfontsize = 0;
	m_udbServerPort = 0;
	m_aceServerPort = 0;
	m_bMonitorTerminal = FALSE;
	m_bMonitorClient = FALSE;
	m_nMonitorWidth = 0;
	m_bMapDrawingList = FALSE;
	m_nDoorRemoteCtrl = -1;
	//}}AFX_DATA_INIT
}


void CSetLocalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetLocalDlg)
	DDX_Control(pDX, IDC_BT_PRINTFONT, m_btnPrintFont);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btnModify);
	DDX_Control(pDX, IDC_IP_UDBSERVERIP, m_udbServerIP);
	DDX_Control(pDX, IDC_IP_ACESERVERIP, m_aceServerIP);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_MAXPOPUP, m_maxpopup);
	DDV_MinMaxInt(pDX, m_maxpopup, 0, 50);
	DDX_Text(pDX, IDC_ED_CLOSETIME, m_closetime);
	DDV_MinMaxInt(pDX, m_closetime, 0, 100);
	DDX_Text(pDX, IDC_ED_POPUPSIZE, m_popupsize);
	DDV_MinMaxInt(pDX, m_popupsize, 0, 2);
	DDX_Check(pDX, IDC_CH_TRAYLOGON, m_traylogon);
	DDX_Text(pDX, IDC_ED_MAXLISTNUM, m_maxListNum);
	DDV_MinMaxLong(pDX, m_maxListNum, 1, MAX_MONITOR_LIST);
	DDX_Text(pDX, IDC_ED_MAXSEARCHNUM, m_maxSearchNum);
	DDV_MinMaxLong(pDX, m_maxSearchNum, 1, MAX_SEARCH_LIST);
	DDX_Text(pDX, IDC_ED_PRINTFONTNAME, m_printfontname);
	DDX_Text(pDX, IDC_ED_PRINTFONTSIZE, m_printfontsize);
	DDV_MinMaxLong(pDX, m_printfontsize, 1, 1634);
	DDX_Text(pDX, IDC_ED_UDBSERVERPORT, m_udbServerPort);
	DDX_Text(pDX, IDC_ED_ACESERVERPORT, m_aceServerPort);
	DDX_Check(pDX, IDC_CH_MONITOR_TERMINAL, m_bMonitorTerminal);
	DDX_Check(pDX, IDC_CH_MONITOR_CLIENT, m_bMonitorClient);
	DDX_Text(pDX, IDC_ED_MONITORWIDTH, m_nMonitorWidth);
	DDV_MinMaxLong(pDX, m_nMonitorWidth, 50, 500);
	DDX_Check(pDX, IDC_CH_MAPDRAWINGLIST, m_bMapDrawingList);
	DDX_CBIndex(pDX, IDC_CB_REMOTE_CTRL, m_nDoorRemoteCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetLocalDlg, CDialog)
	//{{AFX_MSG_MAP(CSetLocalDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_PRINTFONT, OnBtPrintFont)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetLocalDlg message handlers
int CSetLocalDlg::DoModal()
{
	return(CDialog::DoModal());

	// 다이얼 로그 전체 폰트변경
/*
	CDialogTemplate dlt;
	int nResult;
	if(!dlt.Load(MAKEINTRESOURCE(CSetLocalDlg::IDD))) return -1;
	dlt.SetFont(sc.systemFontName, sc.systemFontSize);
	LPSTR pdata = (LPSTR)GlobalLock(dlt.m_hTemplate);
	m_lpszTemplateName = NULL;
	InitModalIndirect(pdata);
	nResult = CDialog::DoModal();
	GlobalUnlock(dlt.m_hTemplate);
	return nResult;
*/
}

void CSetLocalDlg::RefreshControls()
{
	// Text 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCAL_OPTION_SETTING)); // Title
	GetDlgItem(IDC_ST_UDBSERVERIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_UDBSERVERPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));
	GetDlgItem(IDC_ST_ACESERVERIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_ACESERVERPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));

	GetDlgItem(IDC_FR_DATABASE_CONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DATABASE_SERVER));	//BY_SOHN_20080710
	GetDlgItem(IDC_FR_SERVER_CONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_SERVER));
	GetDlgItem(IDC_FR_LOCAL_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESTRICTION));
	GetDlgItem(IDC_FR_MONITOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MONITORING_ITEM));
	GetDlgItem(IDC_CH_TRAYLOGON)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TRAY_MASTERLOGON));
	GetDlgItem(IDC_ST_REMOTE_CTRL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL));
	GetDlgItem(IDC_CH_MAPDRAWINGLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MONITOR_MAPDRAWINGLIST));
	GetDlgItem(IDC_CH_MONITOR_CLIENT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MONITOR_CLIENT));
	GetDlgItem(IDC_CH_MONITOR_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MONITOR_TERMINAL));
	GetDlgItem(IDC_ST_MONITOR_WIDTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MONITORING_WINDOW_SIZE));
	GetDlgItem(IDC_ST_MONITERMAX)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAX_MONITERING));
	GetDlgItem(IDC_ST_LISTMAX)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAX_SEARCH));
	GetDlgItem(IDC_FR_POPUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POPUP));
	GetDlgItem(IDC_ST_POPUPMAX)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAX_POPUP));
	GetDlgItem(IDC_ST_POPUPTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POPUPTIME));
	GetDlgItem(IDC_ST_POPUPSIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POPUPSIZE));
	GetDlgItem(IDC_ST_POPUPTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL));
	GetDlgItem(IDC_FR_FONT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRINTING_FONT));
	GetDlgItem(IDC_ST_FONTNAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FONT));
	GetDlgItem(IDC_ST_FONTSIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FONTSIZE));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
//	GetDlgItem(IDC_ST_SECOND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SECOND));
//	GetDlgItem(IDC_ST_COUNT1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_COUNT));
//	GetDlgItem(IDC_ST_COUNT2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_COUNT));
//	GetDlgItem(IDC_BT_PRINTFONT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SETTINGS));

	
	// 버턴 변경
	m_btnPrintFont.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);		
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);	

	// Frame 변경
	/*
	m_frmLocalOption.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	m_frmDatabaseConnect.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	m_frmServerConnect.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	m_frmPopup.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	m_frmFont.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	m_frmMonitor.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/

}

BOOL CSetLocalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	((CSetOptionDlg*)pDlg)->pTabDlg[0] = this;

	RefreshControls();

	((CComboBox*)GetDlgItem(IDC_CB_REMOTE_CTRL))->AddString(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL0));
	((CComboBox*)GetDlgItem(IDC_CB_REMOTE_CTRL))->AddString(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL1));
	((CComboBox*)GetDlgItem(IDC_CB_REMOTE_CTRL))->AddString(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL2));

	//m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_LEFT, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_TERMINALNAME), LVCFMT_CENTER, 180);
	
	BYTE	ip[4];
	ipStrToAddr(sc.udbServerIP, ip);
	m_udbServerIP.SetAddress(ip[0], ip[1], ip[2], ip[3]);
	m_udbServerPort = sc.udbServerPort;
	ipStrToAddr(sc.unisServerIP, ip);
	m_aceServerIP.SetAddress(ip[0], ip[1], ip[2], ip[3]);
	m_aceServerPort = sc.unisServerPort;

	m_traylogon = sc.traylogon;
	m_nDoorRemoteCtrl = sc.doorRemoteCtrl;
	m_maxListNum = sc.maxListNum;
	m_maxSearchNum = sc.maxSearchNum;
	m_bMapDrawingList = sc.mapDrawingList;
	m_bMonitorClient = sc.monitorClient;
	m_bMonitorTerminal = sc.monitorTerminal;
	m_nMonitorWidth = sc.monitorWidth;
	m_printfontname = sc.printFontName;
	m_printfontsize = sc.printFontSize;
	m_maxpopup = sc.maxpopup;
	m_closetime = sc.closetime;
	m_popupsize = sc.popupsize;

	// 등록된 단말기 정보 표시(Logon정보와 단말기 정보 조합처리)
	long	id;
	char	name[SIZE_NAME+1];
	long	len;
	CString	str;
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 2, "",
		"L_Id", COL_LONG, &id, sizeof id, &len,
		"C_Name", COL_VCHAR, name, sizeof name, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lclist.InsertItem(0, ""); // Check Column
			m_lclist.SetItemText(0, 1, Val2Str(id, sc.tidCipher));
			m_lclist.SetItemText(0, 2, name);
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tTerminal] Fail to get Popup Terminal");
	}
	theApp.udb.dbFetchEnd();
	m_lclist.SortTextItems(1, TRUE);

	for (int i = 0; i < sc.mapTerminal.size(); i++)
	{
		long TerminalID = sc.mapTerminal[i];
		CString str;
		char tFormat[30];
		sprintf(tFormat, "%%0%dd", sc.tidCipher);
		str.Format(tFormat, TerminalID);

		for(int j = 0; j < m_lclist.GetItemCount(); j ++)
		{
			int ret = str.Compare(m_lclist.GetItemText(j, 1));
			if(ret == 0) m_lclist.SetCheck(j, TRUE); // Check Marking  
		}
		
	}

	/*
	char stemp[256];

	GetPrivateProfileString("Popup Config", "Terminal", "", stemp, sizeof stemp, theApp.m_szINIPath);
	
	char seps[]   = ";";
	char *token;
	token = strtok(stemp, seps);
	while( token != NULL )
	{
		// Add Item to List
		str.Format("%s", token);
		LVFINDINFO	lvfi;
		lvfi.flags = LVFI_STRING;
		lvfi.psz = str.GetBuffer(0);
		int iItem = m_lclist.FindItem(&lvfi);
		if(iItem >= 0) m_lclist.SetCheck(iItem, TRUE); // Check Marking  
	  
		// Get next token: 
		token = strtok( NULL, seps );
	}
	*/

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSetLocalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetLocalDlg::OnBtModify()
{	
	if(!UpdateData(TRUE)) return;

	CString stemp, tmp;
	stemp = _T("");
	tmp = _T("");
	
	BYTE ip[4];
	
	m_udbServerIP.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	sprintf(sc.udbServerIP, "%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);
	m_aceServerIP.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	sprintf(sc.unisServerIP, "%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);

	sc.traylogon = m_traylogon;
	sc.doorRemoteCtrl = m_nDoorRemoteCtrl;
	sc.maxListNum = m_maxListNum;
	sc.maxSearchNum = m_maxSearchNum;
	sc.mapDrawingList = m_bMapDrawingList;
	sc.monitorClient = m_bMonitorClient;
	sc.monitorTerminal = m_bMonitorTerminal;
	sc.monitorWidth = m_nMonitorWidth;
	strcpy(sc.printFontName, m_printfontname);
	sc.printFontSize = m_printfontsize;
		
	sc.maxpopup = m_maxpopup;
	sc.closetime = m_closetime;
	sc.popupsize = m_popupsize;

	sc.udbServerPort = m_udbServerPort;
	sc.unisServerPort = m_aceServerPort;

	SetClientConfig();
	
	
	int cnt = m_lclist.GetItemCount();
	sc.mapTerminal.clear();
	for(int i = 0;  i < cnt; i++)
	{
		if(m_lclist.GetCheck(i) == TRUE)
		{
			tmp = m_lclist.GetItemText(i, 1);
			sc.mapTerminal[i] = atoi(tmp);
			stemp = stemp + tmp + ";";
		}		
	}
	WritePrivateProfileString("Popup Config", "Terminal", stemp, theApp.m_szINIPath);	

	// 수정 Log 남김
	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDC_ALT_LOCAL));
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));

	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);
	//CDialog::OnOK();
}

void CSetLocalDlg::OnBtClose() 
{
	CDialog::OnCancel();	
}

void CSetLocalDlg::OnBtPrintFont() 
{
	LOGFONT	lf;
	memset(&lf, 0x00, sizeof LOGFONT);

	GetFont()->GetLogFont(&lf);
	CClientDC dc(this);

	lf.lfHeight = -MulDiv(sc.printFontSize, dc.GetDeviceCaps(LOGPIXELSY), 72); 
	lf.lfItalic = FALSE;
	lf.lfUnderline = FALSE;
	strcpy(lf.lfFaceName, sc.printFontName);
	lf.lfCharSet = sc.printFontChar;

	CFontDialog	dlg(&lf);
	if(dlg.DoModal() ==IDOK)
	{
		sc.printFontSize = dlg.GetSize()/10;
		strcpy(sc.printFontName, lf.lfFaceName);
		sc.printFontChar = lf.lfCharSet;
		m_printfontsize = sc.printFontSize;
		m_printfontname = sc.printFontName;
		UpdateData(FALSE);
	}
}

BOOL CSetLocalDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	return CDialog::PreTranslateMessage(pMsg);
}

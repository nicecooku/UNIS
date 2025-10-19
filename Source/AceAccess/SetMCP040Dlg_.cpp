// SetMCP040Dlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040Dlg.h"
#include "ViewTerminal.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg_ dialog


CSetMCP040Dlg_::CSetMCP040Dlg_(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040Dlg_::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040Dlg_)
	m_csReaderMode = -1;
	m_csReaderType = -1;
	m_csLevel = 0;
	m_ptEnable = FALSE;
	m_ptAccount = _T("");
	m_ptName = _T("");
	m_ptOption = _T("");
	m_znName = _T("");
	m_znNum = 0;
	m_znType = -1;
	m_pgmType = -1;
	m_pgmParam2 = _T("");
	m_drZone = -1;
	m_ptEntryDelay1 = 0;
	m_ptEntryDelay2 = 0;
	m_ptExitDelay1 = 0;
	m_ptExitDelay2 = 0;
	m_ptSirenTime = 0;
	m_ptAlarmCount = 0;
	m_ptChime = FALSE;
	m_pgmParam1 = 0;
	m_pgmTime = 0;
	m_pgmInverted = FALSE;
	m_piTime = 0;
//	m_piType = 0;
//	m_sysForceArm = FALSE;
	m_sysTimeSync = FALSE;
	m_sysLineTestTime = 0;
	m_netSport = 0;
	m_csDoorNum = -1;
	m_csOpenTime = 0;
	m_znDble = FALSE;
	m_znResp = FALSE;
	m_staticip = 0;
	m_nPgmInputParam = 0;
	//}}AFX_DATA_INIT

	memset(&m_appConfig, 0, sizeof(appconfig));
	m_consoleIndex = -1;
	m_partitionIndex= -1;
	m_zoneIndex= -1;
	m_pgmIndex= -1;
	m_doorIndex= -1;
	m_inputIndex= -1;
	m_systemIndex= -1;
}


void CSetMCP040Dlg_::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040Dlg_)
	DDX_Control(pDX, IDC_CB_PGM_INPUT_TYPE, m_cbPgmInputType);
	DDX_Control(pDX, IDC_ED_MESSAGE, m_ctlmsg);
	DDX_Control(pDX, IDC_IPADDR_SUBNET, m_ipAddrSubnet);
	DDX_Control(pDX, IDC_IPADDR_SIP, m_ipAddrSip);
	DDX_Control(pDX, IDC_IPADDR_GW, m_ipAddrGw);
	DDX_Control(pDX, IDC_IPADDR_DHCPSUBNET, m_ipAddrDhcpSubnet);
	DDX_Control(pDX, IDC_IPADDR_DHCPGW, m_ipAddrDhcpGw);
	DDX_Control(pDX, IDC_IPADDR_DHCPCIP, m_ipAddrDhcpCip);
	DDX_Control(pDX, IDC_IPADDR_CIP, m_ipAddrCip);
	DDX_Control(pDX, IDC_CB_DOOR_ZONE, m_cbDoorZone);
	DDX_Control(pDX, IDC_CB_PGM_TYPE, m_cbPgmType);
	DDX_Control(pDX, IDC_CB_ZONE_TYPE, m_cbZoneType);
	DDX_Control(pDX, IDC_CB_CONSOLE_READERTYPE, m_cbReaderType);
	DDX_Control(pDX, IDC_CB_CONSOLE_READERMODE, m_cbReaderMode);
	DDX_CBIndex(pDX, IDC_CB_CONSOLE_READERMODE, m_csReaderMode);
	DDX_CBIndex(pDX, IDC_CB_CONSOLE_READERTYPE, m_csReaderType);
	DDX_Text(pDX, IDC_ED_CONSOLE_LEVEL, m_csLevel);
	DDX_Check(pDX, IDC_CH_PT_ENABLE, m_ptEnable);
	DDX_Text(pDX, IDC_ED_PT_ACCOUNT, m_ptAccount);
	DDX_Text(pDX, IDC_ED_PT_NAME, m_ptName);
	DDX_Text(pDX, IDC_ED_ZONE_NAME, m_znName);
	DDX_Text(pDX, IDC_ED_ZONE_NUMBER, m_znNum);
	DDX_CBIndex(pDX, IDC_CB_ZONE_TYPE, m_znType);
	DDX_CBIndex(pDX, IDC_CB_PGM_TYPE, m_pgmType);
	DDX_CBIndex(pDX, IDC_CB_DOOR_ZONE, m_drZone);
	DDX_Text(pDX, IDC_ED_PT_ENTRYDELAY1, m_ptEntryDelay1);
	DDV_MinMaxInt(pDX, m_ptEntryDelay1, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_ENTRYDELAY2, m_ptEntryDelay2);
	DDV_MinMaxInt(pDX, m_ptEntryDelay2, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_EXITDELAY1, m_ptExitDelay1);
	DDV_MinMaxInt(pDX, m_ptExitDelay1, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_EXITDELAY2, m_ptExitDelay2);
	DDV_MinMaxInt(pDX, m_ptExitDelay2, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_SIRENTIME, m_ptSirenTime);
	DDV_MinMaxInt(pDX, m_ptSirenTime, 0, 65535);
	DDX_Text(pDX, IDC_ED_PT_ALARMCOUNT, m_ptAlarmCount);
	DDV_MinMaxInt(pDX, m_ptAlarmCount, 0, 255);
	DDX_Check(pDX, IDC_CH_PT_CHIME, m_ptChime);
	DDX_Text(pDX, IDC_ED_PGM_PARM1, m_pgmParam1);
	DDV_MinMaxInt(pDX, m_pgmParam1, 0, 255);
	DDX_Text(pDX, IDC_ED_PGM_TIME, m_pgmTime);
	DDV_MinMaxInt(pDX, m_pgmTime, 0, 255);
	DDX_Check(pDX, IDC_CH_PGM_INVERTED, m_pgmInverted);
	DDX_Text(pDX, IDC_ED_INPUT_TIME, m_piTime);
	DDV_MinMaxInt(pDX, m_piTime, 0, 255);
//	DDX_Text(pDX, IDC_ED_INPUT_TYPE, m_piType);
//	DDX_Check(pDX, IDC_CH_SYSTEM_FORCEARM, m_sysForceArm);
	DDX_Check(pDX, IDC_CH_SYSTEM_TIMESYNC, m_sysTimeSync);
	DDX_Text(pDX, IDC_ED_SYSTEM_LINETESTTIME, m_sysLineTestTime);
	DDV_MinMaxInt(pDX, m_sysLineTestTime, 0, 255);
	DDX_Text(pDX, IDC_ED_SPORT, m_netSport);
	DDX_CBIndex(pDX, IDC_CB_CONSOLE_DOORNUM, m_csDoorNum);
	DDX_Text(pDX, IDC_ED_CONSOLE_OPENTIME, m_csOpenTime);
	DDV_MinMaxInt(pDX, m_csOpenTime, 0, 255);
	DDX_Check(pDX, IDC_CH_ZONE_DOUBLE, m_znDble);
	DDX_Check(pDX, IDC_CH_ZONE_RESP, m_znResp);
	DDX_Radio(pDX, IDC_RD_NET_STATIC, m_staticip);
	DDX_Text(pDX, IDC_ED_PGM_INPUT_PARAM, m_nPgmInputParam);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040Dlg_, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040Dlg_)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_CONSOLE_INDEX, OnSelchangeCbConsoleSequence)
	ON_CBN_SELCHANGE(IDC_CB_PARTITION_INDEX, OnSelchangeCbPartitionSequence)
	ON_CBN_SELCHANGE(IDC_CB_ZONE_INDEX, OnSelchangeCbZoneSequence)
	ON_CBN_SELCHANGE(IDC_CB_PGM_INDEX, OnSelchangeCbPgmSequence)
	ON_CBN_SELCHANGE(IDC_CB_DOOR_INDEX, OnSelchangeCbDoorSequence)
	ON_CBN_SELCHANGE(IDC_CB_INPUT_INDEX, OnSelchangeCbInputSequence)
	ON_BN_CLICKED(IDC_BT_OK, OnBtOk)
	ON_BN_CLICKED(IDC_BT_CSAPPLY, OnBtCSApply)
	ON_BN_CLICKED(IDC_BT_PTAPPLY, OnBtPTApply)
	ON_BN_CLICKED(IDC_BT_ZNAPPLY, OnBtZNApply)
	ON_BN_CLICKED(IDC_BT_PGMAPPLY, OnBtPGMApply)
	ON_BN_CLICKED(IDC_BT_DRAPPLY, OnBtDRApply)
	ON_BN_CLICKED(IDC_BT_INPUTAPPLY, OnBtInputApply)
	ON_BN_CLICKED(IDC_RD_NET_DHCP, OnNetworkMode)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_RD_NET_STATIC, OnNetworkMode)
	ON_BN_CLICKED(IDC_BT_REFRESH, OnBtRefresh)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg_ message handlers
LRESULT CSetMCP040Dlg_::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	BYTE	recvData[SOCKET_BUFFSIZE];
	int		recvLen;

	recvLen = rcvLen;
	memcpy(recvData, (void*)rcvBuf, rcvLen);

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	switch(ph.Command)
	{
		case CMD_SET_MCP040:
			KillTimer(TIMER_EVENT);
			if(ph.Param3[0] == 0x00) // Get Config
			{
				//ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
					m_ctlmsg.SetWindowText(m_msg);
					memcpy(&m_appConfig, &rcvBuf[LEN_HEADER], sizeof(appconfig));
					ChangeControlStatus(TRUE);
					SetConfig(m_appConfig);
					UpdateData(FALSE);
				}
				else
				{
					char temp[5];
					memcpy(temp, ph.ErrorCode, 4); temp[4] = 0x00;
					m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
					m_ctlmsg.SetWindowText(m_msg);
					ChangeControlStatus(FALSE);
					GetDlgItem(IDC_BT_OK)->EnableWindow(FALSE);
					GetDlgItem(IDC_BT_CANCEL)->EnableWindow(TRUE);
					GetDlgItem(IDC_BT_REFRESH)->EnableWindow(TRUE);
					UpdateData(FALSE);
					return 0;
				}
				break;
			}
			else if(ph.Param3[0] == 0x01) // Set Config
			{
				ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{	// 성공
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
					m_ctlmsg.SetWindowText(m_msg);
				}
				else
				{
					//실패
					char temp[5];
					memcpy(temp, ph.ErrorCode, 4); temp[4] = 0x00;
					m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
					m_ctlmsg.SetWindowText(m_msg);
				}
			}
			break;
	}

	return 0;
}

BOOL CSetMCP040Dlg_::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	CString strTerminalName, strTerminalID, strTitle;
	((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(m_TerminalID, strTerminalName);
	char	tFormat[30]={0,};
	sprintf(tFormat, "%%0%dd", sc.tidCipher);
	strTerminalID.Format(tFormat, m_TerminalID);
	strTitle.Format("%s (%s:%s)", theApp.multiLang->GetTextItem(TDS_SETUP_TERMINAL), strTerminalID, strTerminalName); 
	SetWindowText(strTitle); // Title

	theApp.pSocket->RegisterWnd(this->m_hWnd);
	
	int i;
	CString strTemp;

	// Console Option
	for (i=0; i < 8 ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString("Wiegand 1");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString("Wiegand 2");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("vsr20DSC");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("vsr20DRF");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("acf100");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ac1000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ac2100");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ac4000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ac5000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ac6000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("sr100");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("readerEnd");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("unknown");	
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ENDTYPE");
	m_cbReaderType.SetCurSel(0);
	
	for (i=0; i<MAX_ACU_DOOR ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_DOORNUM))->AddString(strTemp);
		//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_PARTITION))->AddString(strTemp);
	}	
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_DOORNUM))->SetCurSel(0);
	//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_PARTITION))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("access");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("arm/disarm");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("all");
	m_cbReaderMode.SetCurSel(0);
	
	// Partition
	for (i=0; i<MAX_ACU_PARTITION ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_PARTITION_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_PARTITION_INDEX))->SetCurSel(0);

	// Zone Config	
	for (i=0; i<MAX_ACU_ZONE ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_ZONE_INDEX))->AddString(strTemp);		
	}
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("UNUSED");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EXIT1");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EXIT2");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("INSTANT");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("INTERIOR");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EMERGENCY24");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("SILENTPANIC");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("WATER");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("GASZ");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("FIREZ");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ENTRYEXIT");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EASALARM");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EASACLOSS");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EASFIRE");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ATM");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ARMDIS");
	
	m_cbZoneType.SetCurSel(0);
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_RESP))->AddString("fast");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_RESP))->AddString("slow");
//	m_cbZoneResp.SetCurSel(0);
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_DBLE))->AddString("enable");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_DBLE))->AddString("disable");
//	m_cbZoneDble.SetCurSel(0);
	for (i=0; i < MAX_ACU_PARTITION ; i++)
	{
		strTemp.Format("%d",i);
		//((CComboBox*)GetDlgItem(IDC_CB_ZONE_PARTITION))->AddString(strTemp);		
	}
	//((CComboBox*)GetDlgItem(IDC_CB_ZONE_PARTITION))->SetCurSel(0);

	// PGM Option
	for (i=0; i<MAX_ACU_PARTITION ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_PGM_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Unauthorized");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Authorized");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Noauth");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Schedule");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Alarm");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Trouble");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Arm Status");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Fire");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Wiegand Buzzer");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_TYPE))->AddString("Wiegand Led");
	m_cbPgmType.SetCurSel(0);


	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Unauthorized");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Authorized");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Noauth");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Schedule");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Alarm");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Trouble");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Arm Status");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Fire");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Wiegand Buzzer");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("Wiegand Led");
	m_cbPgmType.SetCurSel(0);
	
	// DOOR
	for (i=0; i<MAX_ACU_DOOR ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_DOOR_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_DOOR_INDEX))->SetCurSel(0);

	for (i=0; i<MAX_ACU_ZONE ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_DOOR_ZONE))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_DOOR_ZONE))->SetCurSel(0);

	// Input
	for (i=0; i<MAX_ACU_PARTITION ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_INPUT_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_INPUT_INDEX))->SetCurSel(0);
	
	RefreshControls();

	OnBtRefresh();
	// Net Info
// 	((CComboBox*)GetDlgItem(IDC_CB_NETTYPE))->AddString("DHCP");
// 	((CComboBox*)GetDlgItem(IDC_CB_NETTYPE))->AddString("STATIC");

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040Dlg_::RefreshControls()
{	
	GetDlgItem(IDC_BT_REFRESH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REFRESH));
	GetDlgItem(IDC_BT_OK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	// Console Option
	GetDlgItem(IDC_BT_CSAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_CONSOLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONSOLE_OPTION));
	GetDlgItem(IDC_ST_CONSOLE_READER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_READER));
	GetDlgItem(IDC_ST_CONSOLE_FIELD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FIELD));
	GetDlgItem(IDC_ST_CONSOLE_DOORNUM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOORNUM));
	GetDlgItem(IDC_ST_CONSOLE_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
	GetDlgItem(IDC_ST_CONSOLE_LEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LEVEL));
	GetDlgItem(IDC_ST_CONSOLE_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODE));
	GetDlgItem(IDC_ST_CONSOLE_OPENTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPENTIME));
	

	// Partition
	GetDlgItem(IDC_BT_PTAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
	GetDlgItem(IDC_ST_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
	GetDlgItem(IDC_CH_PT_ENABLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENABLE));
	GetDlgItem(IDC_ST_PT_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_PT_ACCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCOUNT));
	GetDlgItem(IDC_ST_PT_ENTRYDELAY1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENTRYDELAY1));
	GetDlgItem(IDC_ST_PT_ENTRYDELAY2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENTRYDELAY2));
	GetDlgItem(IDC_ST_PT_EXITDELAY1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXITDELAY1));
	GetDlgItem(IDC_ST_PT_EXITDELAY2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXITDELAY2));
	GetDlgItem(IDC_ST_PT_SIRENTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SIRENTIME));
	GetDlgItem(IDC_ST_PT_ALARMCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARMCOUNT));
	GetDlgItem(IDC_CH_PT_CHIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CHIME));
	GetDlgItem(IDC_CH_PT_UNLOCK_ON_DISARM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNLOCK_ON_DISARM));
	
	// Zone
	GetDlgItem(IDC_BT_ZNAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_ZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE));
	GetDlgItem(IDC_ST_ZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE));
	GetDlgItem(IDC_ST_ZONE_NUM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NUMBER));
	GetDlgItem(IDC_ST_ZONE_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_ZONE_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_CH_ZONE_RESP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESPONSE));
	GetDlgItem(IDC_CH_ZONE_DOUBLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOUBLE));
	GetDlgItem(IDC_ST_ZONE_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));

	// Programable Output
	GetDlgItem(IDC_BT_PGMAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_PGM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_PGM));
	GetDlgItem(IDC_ST_PGM_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_ST_PGM_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME));
	GetDlgItem(IDC_ST_PGM_PARAMETER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARAMETER));
	GetDlgItem(IDC_CH_PGM_INVERTED)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INVERTED));

	// Programable Inputs
	GetDlgItem(IDC_BT_INPUTAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_INPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PGM_INPUT));
	GetDlgItem(IDC_ST_INPUT_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_ST_INPUT_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME));
	GetDlgItem(IDC_ST_PGM_INPUT_PARAM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARAMETER));
	
	// Door
	GetDlgItem(IDC_BT_DRAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_DOOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOOR));
	GetDlgItem(IDC_ST_DOOR_ZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE));
	GetDlgItem(IDC_ST_DOOR_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPTION));

	// Net info
	GetDlgItem(IDC_FR_NETINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NETWORK));
	GetDlgItem(IDC_RD_NET_DHCP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE1));
	GetDlgItem(IDC_RD_NET_STATIC)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE2));
	GetDlgItem(IDC_NI_ADDRCIP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TERMINALIP));
	GetDlgItem(IDC_NI_ADDRSUBNET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SUBNETMASK));
	GetDlgItem(IDC_NI_ADDRGW)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_GATEWAY));
	GetDlgItem(IDC_NI_ADDRSIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SERVERIP));

	
	GetDlgItem(IDC_NI_DHCPADDRCIP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE1));
	GetDlgItem(IDC_ST_NI_CPADDRSUBNET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_NETDHCPSUBNET));
	GetDlgItem(IDC_NI_DHCPADDRGW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_NETDHCPGW));
	GetDlgItem(IDC_ST_NI_SPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_NETSPORT));
	
	// System
	GetDlgItem(IDC_FR_SYSTEM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SYSTEM));
	GetDlgItem(IDC_CH_SYSTEM_FORCEARM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FORCEARM));
	GetDlgItem(IDC_CH_SYSTEM_TIMESYNC)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIMESYNC));
	GetDlgItem(IDC_CH_SYSTEM_ZONE_REG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGISTER));
	GetDlgItem(IDC_ST_SYSTEM_TID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINALID));
	GetDlgItem(IDC_ST_SYSTEM_LINETESTTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LINETESTTIME));
}

HBRUSH CSetMCP040Dlg_::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040Dlg_::OnSelchangeCbConsoleSequence() 
{
	m_consoleIndex = ((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->GetCurSel();
	m_csReaderType= m_appConfig.reader[m_consoleIndex].type;
	m_csDoorNum=m_appConfig.reader[m_consoleIndex].doorNum - 1;
	//m_csPartition=m_appConfig.reader[m_consoleIndex].partition - 1;
	m_csLevel=m_appConfig.reader[m_consoleIndex].level;
	m_csReaderMode=m_appConfig.reader[m_consoleIndex].mode;
	m_csOpenTime=m_appConfig.reader[m_consoleIndex].openTime;
	UpdateData(FALSE);
}

void CSetMCP040Dlg_::OnSelchangeCbPartitionSequence() 
{
	m_partitionIndex = ((CComboBox*)GetDlgItem(IDC_CB_PARTITION_INDEX))->GetCurSel();
	m_ptEnable= m_appConfig.part[m_partitionIndex].Enable;
	m_ptAccount=m_appConfig.part[m_partitionIndex].Account;
	m_ptName=m_appConfig.part[m_partitionIndex].name;
	m_ptEntryDelay1=m_appConfig.part[m_partitionIndex].Part_EntryDelay1;
	m_ptEntryDelay2=m_appConfig.part[m_partitionIndex].Part_EntryDelay2;
	m_ptExitDelay1=m_appConfig.part[m_partitionIndex].Part_ExitDelay1;
	m_ptExitDelay2=m_appConfig.part[m_partitionIndex].Part_ExitDelay2;
	m_ptAlarmCount=m_appConfig.part[m_partitionIndex].alarmCount;
	m_ptSirenTime = m_appConfig.part[m_partitionIndex].sirenTime;
	m_ptChime=m_appConfig.part[m_partitionIndex].options;
	UpdateData(FALSE);
}

void CSetMCP040Dlg_::OnSelchangeCbZoneSequence() 
{
	m_zoneIndex = ((CComboBox*)GetDlgItem(IDC_CB_ZONE_INDEX))->GetCurSel();		
// 	m_znEnable=m_appConfig.zone[m_zoneIndex].;
	m_znNum=m_appConfig.zone[m_zoneIndex].num;
	m_znName=m_appConfig.zone[m_zoneIndex].name;
	m_znType=m_appConfig.zone[m_zoneIndex].type;
	m_znResp=m_appConfig.zone[m_zoneIndex].resp;
	m_znDble=m_appConfig.zone[m_zoneIndex].dble;
//	m_znPartition=m_appConfig.zone[m_zoneIndex].partition > 0 ? - 1: 0;
	UpdateData(FALSE);
}

void CSetMCP040Dlg_::OnSelchangeCbPgmSequence() 
{
	m_pgmIndex = ((CComboBox*)GetDlgItem(IDC_CB_PGM_INDEX))->GetCurSel();
	m_pgmType=m_appConfig.pgm[m_pgmIndex].type;
	m_pgmTime=m_appConfig.pgm[m_pgmIndex].time;
	m_pgmParam1=m_appConfig.pgm[m_pgmIndex].param1;
	//m_pgmParam2=m_appConfig.pgm[m_pgmIndex].param2;
	m_pgmInverted=m_appConfig.pgm[m_pgmIndex].param2;
	
	UpdateData(FALSE);
}

void CSetMCP040Dlg_::OnSelchangeCbDoorSequence() 
{
	m_doorIndex = ((CComboBox*)GetDlgItem(IDC_CB_DOOR_INDEX))->GetCurSel();
	m_drZone=m_appConfig.door[m_doorIndex].zone;
//	m_drOption=m_appConfig.door[m_doorIndex].option;
	UpdateData(FALSE);
}

void CSetMCP040Dlg_::OnSelchangeCbInputSequence() 
{
	m_inputIndex = ((CComboBox*)GetDlgItem(IDC_CB_INPUT_INDEX))->GetCurSel();	
//	m_piType=m_appConfig.inputs[m_inputIndex].type;
	m_piTime=m_appConfig.inputs[m_inputIndex].time;
//	m_piOption=m_appConfig.inputs[m_inputIndex].option;
	UpdateData(FALSE);
}

void CSetMCP040Dlg_::OnBtOk() 
{
	UpdateData(TRUE);
	GetConfig();	

	m_ctlmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	ChangeControlStatus(FALSE);

	PACKET_HEADER	ph; ZeroMemory(&ph, LEN_HEADER);

	int a;
	a = sizeof(udp_setconfig);
	a = sizeof(__consoleOptions__);
	a = sizeof(__partition__);
	a = sizeof(__pgmOptions__);
	a = sizeof(__doorOptions__);
	a = sizeof(__inputOptions__);
	a = sizeof(__systemOptions__);
	a = sizeof(__zoneconfig__);
	a = sizeof(netInfo);

	
	ph.Start = START_MARK;
	ph.Command = CMD_SET_MCP040;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param3[0] = 0x01;  //설정
	ph.ExtraDataLen = sizeof(appconfig);

	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_appConfig, ph.ExtraDataLen);
	
	theApp.pSocket->SendPacket(ph, &m_appConfig);
	
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
	UpdateData(FALSE);	
	//OnOK();
}

void CSetMCP040Dlg_::OnBtCancel() 
{
	OnCancel();	
}

void CSetMCP040Dlg_::SetConfig(appconfig config) 
{
	m_appConfig=config;
	
//	m_sysForceArm=m_appConfig.sysOpt.ForceArm;
	m_sysLineTestTime=m_appConfig.sysOpt.LineTestTime;
	m_sysTimeSync = m_appConfig.sysOpt.time_sync;

	m_staticip = m_appConfig.netSettings.nettype;
	m_ipAddrCip.SetAddress(m_appConfig.netSettings.addr_cip.uc[0],m_appConfig.netSettings.addr_cip.uc[1],m_appConfig.netSettings.addr_cip.uc[2],m_appConfig.netSettings.addr_cip.uc[3]);
	m_ipAddrSubnet.SetAddress(m_appConfig.netSettings.addr_subnet.uc[0],m_appConfig.netSettings.addr_subnet.uc[1],m_appConfig.netSettings.addr_subnet.uc[2],m_appConfig.netSettings.addr_subnet.uc[3]);
	m_ipAddrGw.SetAddress(m_appConfig.netSettings.addr_gw.uc[0],m_appConfig.netSettings.addr_gw.uc[1],m_appConfig.netSettings.addr_gw.uc[2],m_appConfig.netSettings.addr_gw.uc[3]);
	m_ipAddrSip.SetAddress(m_appConfig.netSettings.addr_sip.uc[0],m_appConfig.netSettings.addr_sip.uc[1],m_appConfig.netSettings.addr_sip.uc[2],m_appConfig.netSettings.addr_sip.uc[3]);
	m_ipAddrDhcpCip.SetAddress(m_appConfig.netSettings.dhcp_addr_cip.uc[0],m_appConfig.netSettings.dhcp_addr_cip.uc[1],m_appConfig.netSettings.dhcp_addr_cip.uc[2],m_appConfig.netSettings.dhcp_addr_cip.uc[3]);
	m_ipAddrDhcpSubnet.SetAddress(m_appConfig.netSettings.dhcp_addr_subnet.uc[0],m_appConfig.netSettings.dhcp_addr_subnet.uc[1],m_appConfig.netSettings.dhcp_addr_subnet.uc[2],m_appConfig.netSettings.dhcp_addr_subnet.uc[3]);
	m_ipAddrDhcpGw.SetAddress(m_appConfig.netSettings.dhcp_addr_gw.uc[0],m_appConfig.netSettings.dhcp_addr_gw.uc[1],m_appConfig.netSettings.dhcp_addr_gw.uc[2],m_appConfig.netSettings.dhcp_addr_gw.uc[3]);
	m_netSport = m_appConfig.netSettings.sport;	
}

appconfig CSetMCP040Dlg_::GetConfig() 
{
	UpdateData(TRUE);

	// System
//	m_appConfig.sysOpt.ForceArm= m_sysForceArm;
	m_appConfig.sysOpt.LineTestTime=m_sysLineTestTime;
	//m_appConfig.sysOpt.term_id=m_ssTermID;
	m_appConfig.sysOpt.time_sync=m_sysTimeSync;

	// Net Info
	m_appConfig.netSettings.nettype=m_staticip;
	m_ipAddrCip.GetAddress(m_appConfig.netSettings.addr_cip.uc[0],m_appConfig.netSettings.addr_cip.uc[1],m_appConfig.netSettings.addr_cip.uc[2],m_appConfig.netSettings.addr_cip.uc[3]);
	m_ipAddrSubnet.GetAddress(m_appConfig.netSettings.addr_subnet.uc[0],m_appConfig.netSettings.addr_subnet.uc[1],m_appConfig.netSettings.addr_subnet.uc[2],m_appConfig.netSettings.addr_subnet.uc[3]);
	m_ipAddrGw.GetAddress(m_appConfig.netSettings.addr_gw.uc[0],m_appConfig.netSettings.addr_gw.uc[1],m_appConfig.netSettings.addr_gw.uc[2],m_appConfig.netSettings.addr_gw.uc[3]);
	m_ipAddrSip.GetAddress(m_appConfig.netSettings.addr_sip.uc[0],m_appConfig.netSettings.addr_sip.uc[1],m_appConfig.netSettings.addr_sip.uc[2],m_appConfig.netSettings.addr_sip.uc[3]);
	m_ipAddrDhcpCip.GetAddress(m_appConfig.netSettings.dhcp_addr_cip.uc[0],m_appConfig.netSettings.dhcp_addr_cip.uc[1],m_appConfig.netSettings.dhcp_addr_cip.uc[2],m_appConfig.netSettings.dhcp_addr_cip.uc[3]);
	m_ipAddrDhcpSubnet.GetAddress(m_appConfig.netSettings.dhcp_addr_subnet.uc[0],m_appConfig.netSettings.dhcp_addr_subnet.uc[1],m_appConfig.netSettings.dhcp_addr_subnet.uc[2],m_appConfig.netSettings.dhcp_addr_subnet.uc[3]);
	m_ipAddrDhcpGw.GetAddress(m_appConfig.netSettings.dhcp_addr_gw.uc[0],m_appConfig.netSettings.dhcp_addr_gw.uc[1],m_appConfig.netSettings.dhcp_addr_gw.uc[2],m_appConfig.netSettings.dhcp_addr_gw.uc[3]);
	m_appConfig.netSettings.sport = m_netSport;

	return	m_appConfig;
}

void CSetMCP040Dlg_::OnBtCSApply() 
{	
	UpdateData(TRUE);	
	m_appConfig.reader[m_consoleIndex].type= (_readerTypes_)m_csReaderType;
	m_appConfig.reader[m_consoleIndex].doorNum = m_csDoorNum + 1;
	//m_appConfig.reader[m_consoleIndex].partition = m_csPartition + 1;
	m_appConfig.reader[m_consoleIndex].level = m_csLevel;
	m_appConfig.reader[m_consoleIndex].mode = (readerMode)m_csReaderMode;
	m_appConfig.reader[m_consoleIndex].openTime = m_csOpenTime;
}

void CSetMCP040Dlg_::OnBtPTApply() 
{
	UpdateData(TRUE);
	m_appConfig.part[m_partitionIndex].Enable = m_ptEnable;

	//m_appConfig.part[m_partitionIndex].name = m_ptName;
	memcpy(m_appConfig.part[m_partitionIndex].name,m_ptName.operator LPCSTR(), 16);
/*	int ret;
	int t_sum = 0;
	char tempstr[17]={0,};
	int i;

	for(i=0; i<16; i++)
	{
	   ret = m_ptName.GetAt(i);
	   t_sum += ret;
	}
	sprintf(tempstr,"%d", t_sum % 100);
	AfxMessageBox(tempstr);
*/
	//m_appConfig.part[m_partitionIndex].Account=m_ptAccount;
	memcpy(m_appConfig.part[m_partitionIndex].Account,m_ptAccount.operator LPCSTR(), 4);

	m_appConfig.part[m_partitionIndex].Part_EntryDelay1 = m_ptEntryDelay1;
	m_appConfig.part[m_partitionIndex].Part_EntryDelay2 = m_ptEntryDelay2;
	m_appConfig.part[m_partitionIndex].Part_ExitDelay1 = m_ptExitDelay1;
	m_appConfig.part[m_partitionIndex].Part_ExitDelay2 = m_ptExitDelay2;
	m_appConfig.part[m_partitionIndex].alarmCount = m_ptAlarmCount;
	m_appConfig.part[m_partitionIndex].sirenTime = m_ptSirenTime;
	m_appConfig.part[m_partitionIndex].options = m_ptChime;
}

void CSetMCP040Dlg_::OnBtZNApply() 
{
	UpdateData(TRUE);
	//m_appConfig.zone[m_zoneIndex].dble = m_znEnable;
	m_appConfig.zone[m_zoneIndex].num = m_znNum;
	//m_appConfig.zone[m_zoneIndex].name = m_znName;
	memcpy(m_appConfig.zone[m_zoneIndex].name,m_znName.operator LPCSTR(), 16);

	m_appConfig.zone[m_zoneIndex].type = (Zone_TypeDef)m_znType;
	m_appConfig.zone[m_zoneIndex].resp = m_znResp;
	m_appConfig.zone[m_zoneIndex].dble = m_znDble;
//	m_appConfig.zone[m_zoneIndex].partition = m_znPartition + 1;
	
}

void CSetMCP040Dlg_::OnBtPGMApply() 
{
	UpdateData(TRUE);
	m_appConfig.pgm[m_pgmIndex].type = (PGM_TypeDef)m_pgmType;
	m_appConfig.pgm[m_pgmIndex].time = m_pgmTime;
	m_appConfig.pgm[m_pgmIndex].param1 = m_pgmParam1;
	m_appConfig.pgm[m_pgmIndex].param2 = m_pgmInverted;
	
}

void CSetMCP040Dlg_::OnBtDRApply() 
{
	UpdateData(TRUE);
	m_appConfig.door[m_doorIndex].zone = m_drZone;
//	m_appConfig.door[m_doorIndex].option = m_drOption;
}

void CSetMCP040Dlg_::OnBtInputApply() 
{
	UpdateData(TRUE);
//	m_appConfig.inputs[m_inputIndex].type = m_piType;
	m_appConfig.inputs[m_inputIndex].time = m_piTime;
//	m_appConfig.inputs[m_inputIndex].option = m_piOption;
}

void CSetMCP040Dlg_::OnNetworkMode() 
{
	UpdateData(TRUE);

	if(m_staticip == 1)
	{
		// 자동ip일때
		GetDlgItem(IDC_IPADDR_CIP)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDR_SUBNET)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDR_GW)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDR_SIP)->EnableWindow(FALSE);
	}
	else
	{
		// 수동ip일때
		GetDlgItem(IDC_IPADDR_CIP)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDR_SUBNET)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDR_GW)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDR_SIP)->EnableWindow(TRUE);
	}	
}

void CSetMCP040Dlg_::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;
	
	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		if(hChild != m_ctlmsg.m_hWnd) ::EnableWindow(hChild, status);
		/*
		for(int i = 0; i < hChildNum; i ++)
		{
			if(hChildList[i] == hChild)
			{
				::EnableWindow(hChild, status);
				break;
			}
		}
		*/
		
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// 삭제함
}

void CSetMCP040Dlg_::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	ph;
		memset(&ph, 0x00, LEN_HEADER);
		ph.Start = START_MARK;
		ph.Command = CMD_SET_MCP040;
		ph.ClientID = m_ClientID;
		ph.TerminalID = m_TerminalID;
		ph.Param3[0] = cmdPara;
		memcpy(ph.ErrorCode, "1010", 4); // Server Response TimeOut
		ph.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&ph, LEN_HEADER);
	}
}
void CSetMCP040Dlg_::OnBtRefresh() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	if(m_TerminalID == 0) return;
	
	m_ctlmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	ChangeControlStatus(FALSE);
	
	PACKET_HEADER	ph;	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SET_MCP040;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param3[0] = cmdPara = 0x00;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	
	theApp.pSocket->SendPacket(ph);
	
	ChangeControlStatus(FALSE);
	
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
	
	UpdateData(FALSE);	
}

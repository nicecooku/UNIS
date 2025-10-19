// SetMCP040Dlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040Dlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg dialog


CSetMCP040Dlg::CSetMCP040Dlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040Dlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040Dlg)
	m_strTerminal = _T("");
	//}}AFX_DATA_INIT

	memset(&m_optionFlag,0,sizeof(mcp040_option_flag));
	m_configType=0;
}


void CSetMCP040Dlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040Dlg)
	DDX_Control(pDX, IDC_ED_MESSAGE, m_ctlmsg);
	DDX_Control(pDX, IDC_CB_TERMINAL, m_cbTerminal);
	DDX_CBString(pDX, IDC_CB_TERMINAL, m_strTerminal);
	DDX_Control(pDX, IDC_TAB, m_tabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040Dlg, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040Dlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_GET, OnBtGet)
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_CBN_SELCHANGE(IDC_CB_TERMINAL, OnSelchangeCbTerminal)
	ON_NOTIFY(NM_CLICK, IDC_TAB, OnClickTab)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg message handlers

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg_ message handlers
LRESULT CSetMCP040Dlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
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
				ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
					m_ctlmsg.SetWindowText(m_msg);
					memcpy(&m_appConfig, &rcvBuf[LEN_HEADER], sizeof(appconfig));
					ChangeControlStatus(TRUE);
					ChangeChildControlStatus(TRUE);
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
					GetDlgItem(IDC_BT_SET)->EnableWindow(FALSE);
					GetDlgItem(IDC_BT_GET)->EnableWindow(TRUE);
					GetDlgItem(IDC_BT_CLOSE)->EnableWindow(TRUE);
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
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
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
		case CMD_SEND_CONFIG_EX:
			KillTimer(TIMER_EVENT);
			if(ph.Param3[0] == 0x00) // Get Config
			{
				ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{
					// 성공
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
					m_ctlmsg.SetWindowText(m_msg);

					int tx1len = sizeof Terminal_Config_Ex1;
					int tx2len = sizeof Terminal_Config_Ex2;
					int tclen = sizeof Terminal_Config;
					int sclen = sizeof Schedule_Config;
					int sxlen = sizeof Schedule_Config_Ex;
					Terminal_Config_Ex1 tx1; ZeroMemory(&tx1, tx1len);
					Terminal_Config_Ex2 tx2; ZeroMemory(&tx2, tx2len);
					Terminal_Config	tc; ZeroMemory(&tc, tclen);
					Schedule_Config	scc; ZeroMemory(&scc, sclen);
					Schedule_Config_Ex sx; ZeroMemory(&sx, sxlen);

					memcpy(&tx1, &rcvBuf[LEN_HEADER], tx1len);
					memcpy(&tx2, &rcvBuf[LEN_HEADER+tx1len], tx2len);
					memcpy(&tc, &rcvBuf[LEN_HEADER+tx1len+tx2len], tclen);
					memcpy(&sx, &rcvBuf[LEN_HEADER+tx1len+tx2len+tclen], sxlen);

	// 				GetBasicOption(tc, NULL);	 // 사용하지 않음
 					GetExpandOption(ph.Param3[7], &sx);	 //
					//tx2는 현재 사용하지 않는다.
					ChangeChildControlStatus(TRUE);
	// 				if(ph.Param2 == 6000) 
	// 					((CWnd*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CHK_AUTOENTER))->EnableWindow(FALSE);				
	// 				else 
	// 					((CWnd*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CHK_AUTOENTER))->EnableWindow(TRUE);				
					UpdateData(FALSE);				
				}
				else
				{
					// 에러
					char temp[5];
					memcpy(temp, ph.ErrorCode, 4); temp[4] = 0x00;
					m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
					m_ctlmsg.SetWindowText(m_msg);

					//((CComboBox*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CB_IDENTIFYLEVEL))->Clear();
					//((CComboBox*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CB_VERIFYLEVEL))->Clear();
	// 				m_tabCtrl.m_tab1->m_volume = 10;
	// 				m_tabCtrl.m_tab1->m_autoenter = 0;
					GetDlgItem(IDC_BT_SET)->EnableWindow(FALSE);
					GetDlgItem(IDC_BT_CLOSE)->EnableWindow(TRUE);
					ChangeChildControlStatus(FALSE);
					UpdateData(FALSE);
					return 0;
				}
			}
			else if(ph.Param3[0] == 0x01) // Set Config
			{
				ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{	// 성공
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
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
	   case CMD_SEND_SIREN:
			KillTimer(TIMER_EVENT);
			if(ph.Param3[0] == 0x00) // Get Config
			{
				ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{
					// 성공
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
					m_ctlmsg.SetWindowText(m_msg);

					BYTE* pAlarmData;
					pAlarmData = new BYTE[rcvLen];
					ZeroMemory(pAlarmData, rcvLen);
					memcpy(pAlarmData, &rcvBuf[LEN_HEADER], rcvLen-LEN_HEADER);
					GetSirenOption(m_tabCtrl.m_tab10->m_pAlarmList, pAlarmData, ph.Param2);	 
					
					ChangeChildControlStatus(TRUE);
								
					UpdateData(FALSE);				
				}
				else
				{
					// 에러
					char temp[5];
					memcpy(temp, ph.ErrorCode, 4); temp[4] = 0x00;
					m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
					m_ctlmsg.SetWindowText(m_msg);

					GetDlgItem(IDC_BT_SET)->EnableWindow(FALSE);
					GetDlgItem(IDC_BT_CLOSE)->EnableWindow(TRUE);
					ChangeChildControlStatus(FALSE);
					UpdateData(FALSE);
					return 0;
				}
			}
			else if(ph.Param3[0] == 0x01) // Set Config
			{
				ChangeControlStatus(TRUE);
				if(ph.ErrorCode[0] == '0')
				{	// 성공
					m_msg.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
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

void CSetMCP040Dlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SETUP_TERMINAL)); // Title
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL));
	
	GetDlgItem(IDC_BT_GET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_READ));
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_SEND));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
}

BOOL CSetMCP040Dlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	hChildList[0] = ::GetDlgItem(this->m_hWnd, IDC_BT_GET);
	hChildList[1] = ::GetDlgItem(this->m_hWnd, IDC_BT_SET);
	hChildList[2] = ::GetDlgItem(this->m_hWnd, IDC_BT_CLOSE);
	hChildList[3] = ::GetDlgItem(this->m_hWnd, IDC_CB_TERMINAL);

	hChildNum = 4;
	SetColorButton();

	m_tabCtrl.InsertItem(0, theApp.multiLang->GetTextItem(TDS_CONSOLE_OPTION));
	m_tabCtrl.InsertItem(1, theApp.multiLang->GetTextItem(TDS_PARTITION));
	m_tabCtrl.InsertItem(2, theApp.multiLang->GetTextItem(TDS_ZONE));
	m_tabCtrl.InsertItem(3, theApp.multiLang->GetTextItem(TDS_PROGRAMMABLE));
	m_tabCtrl.InsertItem(4, theApp.multiLang->GetTextItem(TDS_MCP040_DOOR));
    m_tabCtrl.InsertItem(5, theApp.multiLang->GetTextItem(TDS_NETWORK));
	m_tabCtrl.InsertItem(6, theApp.multiLang->GetTextItem(TDS_MCP040_SYSTEM));
	m_tabCtrl.InsertItem(7, theApp.multiLang->GetTextItem(TDS_LOCK));
	m_tabCtrl.InsertItem(8, theApp.multiLang->GetTextItem(TDS_HOLIDAY));
	m_tabCtrl.InsertItem(9, theApp.multiLang->GetTextItem(TDS_MCP040_SIREN));
	m_tabCtrl.Init();

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE); 
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	GetIdNameToCombo(GetDlgItem(IDC_CB_TERMINAL), theApp.udb, "tTerminal", "where l_type=2", sc.tidCipher, TRUE);

	if(m_TerminalID != -1)
	{
		CString str;
		char szName[SIZE_NAME+1]={0,};
		DWORD dwLen;
		str.Format("where L_ID = %d" ,m_TerminalID);
		BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 1, str,
			"C_Name", COL_VCHAR, szName, sizeof szName, &dwLen);

		m_strTerminal.Format("%s : %s", Val2Str(m_TerminalID, sc.tidCipher), szName);
		m_cbTerminal.SetCurSel(m_cbTerminal.FindString(0, m_strTerminal));
		OnBtGet();
	}
	else
	{
		ChangeChildControlStatus(FALSE);
	}

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040Dlg::SetColorButton()
{
	VERIFY(m_btnGet.Attach(IDC_BT_GET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnSet.Attach(IDC_BT_SET, this, BUTTONCOLOR, BLACK, DKGRAY));
//	VERIFY(m_btnOtherSet.Attach(IDC_BT_OTHERSET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CSetMCP040Dlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	ph;
		memset(&ph, 0x00, LEN_HEADER);
		ph.Start = START_MARK;
		ph.Command = m_cmdType;
		ph.ClientID = m_ClientID;
		ph.TerminalID = m_TerminalID;
		memcpy(&ph.Param2, &m_optionFlag, sizeof(long));
		ph.Param3[0] = m_cmdPara;
		memcpy(ph.ErrorCode, "1010", 4); // Server Response TimeOut
		ph.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&ph, LEN_HEADER);
	}	
	//CDialog::OnTimer(nIDEvent);
}

void CSetMCP040Dlg::SetConfig(appconfig config) 
{
	m_appConfig=config;
		
	// Console
	memcpy(m_tabCtrl.m_tab1->m_reader, m_appConfig.reader, sizeof(m_appConfig.reader));
	m_tabCtrl.m_tab1->UpdateTab();	
	// Partition
	memcpy(m_tabCtrl.m_tab2->m_part,m_appConfig.part,sizeof(__partition__)*4);
	m_tabCtrl.m_tab2->UpdateTab();
	// Zone
	memcpy(m_tabCtrl.m_tab3->m_zone,m_appConfig.zone,sizeof(__zoneconfig__)*8);
	m_tabCtrl.m_tab3->UpdateTab();
	// PGM
	memcpy(m_tabCtrl.m_tab4->m_pgmOutputs,m_appConfig.pgm,sizeof(__pgmOptions__)*8);
	memcpy(m_tabCtrl.m_tab4->m_pgmInputs,m_appConfig.inputs,sizeof(__inputOptions__)*4);
	m_tabCtrl.m_tab4->UpdateTab();		
	// Door
	memcpy(m_tabCtrl.m_tab5->m_door,m_appConfig.door,sizeof(__doorOptions__)*4);
	m_tabCtrl.m_tab5->UpdateTab();
	// Net	
    m_tabCtrl.m_tab6->m_staticip=m_appConfig.netSettings.nettype;
	m_tabCtrl.m_tab6->m_sport=m_appConfig.netSettings.sport;
	m_tabCtrl.m_tab6->m_cip.SetAddress(m_appConfig.netSettings.addr_cip.uc[0],m_appConfig.netSettings.addr_cip.uc[1],m_appConfig.netSettings.addr_cip.uc[2],m_appConfig.netSettings.addr_cip.uc[3]);
	m_tabCtrl.m_tab6->m_subnet.SetAddress(m_appConfig.netSettings.addr_subnet.uc[0],m_appConfig.netSettings.addr_subnet.uc[1],m_appConfig.netSettings.addr_subnet.uc[2],m_appConfig.netSettings.addr_subnet.uc[3]);
	m_tabCtrl.m_tab6->m_gw.SetAddress(m_appConfig.netSettings.addr_gw.uc[0],m_appConfig.netSettings.addr_gw.uc[1],m_appConfig.netSettings.addr_gw.uc[2],m_appConfig.netSettings.addr_gw.uc[3]);
	m_tabCtrl.m_tab6->m_sip.SetAddress(m_appConfig.netSettings.addr_sip.uc[0],m_appConfig.netSettings.addr_sip.uc[1],m_appConfig.netSettings.addr_sip.uc[2],m_appConfig.netSettings.addr_sip.uc[3]);
	m_tabCtrl.m_tab6->m_dhcpCip.SetAddress(m_appConfig.netSettings.dhcp_addr_cip.uc[0],m_appConfig.netSettings.dhcp_addr_cip.uc[1],m_appConfig.netSettings.dhcp_addr_cip.uc[2],m_appConfig.netSettings.dhcp_addr_cip.uc[3]);
	m_tabCtrl.m_tab6->m_dhcpSubnet.SetAddress(m_appConfig.netSettings.dhcp_addr_subnet.uc[0],m_appConfig.netSettings.dhcp_addr_subnet.uc[1],m_appConfig.netSettings.dhcp_addr_subnet.uc[2],m_appConfig.netSettings.dhcp_addr_subnet.uc[3]);
	m_tabCtrl.m_tab6->m_dhcpGw.SetAddress(m_appConfig.netSettings.dhcp_addr_gw.uc[0],m_appConfig.netSettings.dhcp_addr_gw.uc[1],m_appConfig.netSettings.dhcp_addr_gw.uc[2],m_appConfig.netSettings.dhcp_addr_gw.uc[3]);
	m_tabCtrl.m_tab6->UpdateTab();
	// System
	m_tabCtrl.m_tab7->m_forceArm=m_appConfig.sysOpt.ForceArm;
	m_tabCtrl.m_tab7->m_timeSync=m_appConfig.sysOpt.time_sync;
	m_tabCtrl.m_tab7->m_zoneReg=m_appConfig.sysOpt.zoneEOL;
	m_tabCtrl.m_tab7->m_insoplog=m_appConfig.sysOpt.insoplog;
	m_tabCtrl.m_tab7->m_tid=m_appConfig.sysOpt.term_id;
	m_tabCtrl.m_tab7->m_lineTime=m_appConfig.sysOpt.LineTestTime;
	m_tabCtrl.m_tab7->m_ConnectMode = m_appConfig.sysOpt.connectmode;
	m_tabCtrl.m_tab7->m_serverPassback= m_appConfig.sysOpt.passbackmode;

	m_tabCtrl.m_tab7->UpdateTab();
}

BOOL CSetMCP040Dlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	theApp.pSocket->UnRegisterWnd(m_hWnd);	

	return CDialog::DestroyWindow();
}

void CSetMCP040Dlg::OnBtClose() 
{
	CDialog::OnCancel();	
}

void CSetMCP040Dlg::OnBtGet() 
{
	UpdateData(TRUE);
	
	if(m_TerminalID == 0) return;
	
	m_ctlmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	ChangeControlStatus(FALSE);
	
	PACKET_HEADER	ph;	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SET_MCP040;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param3[0] = m_cmdPara = 0x00;	

	if(m_tabCtrl.m_tabCurrent == 7) // Lock 
	{
		ph.Command = m_cmdType = CMD_SEND_CONFIG_EX;
		memset(&m_tcFlag, 0x00, 1);
		m_tcFlag.sc = 1;
		memcpy(&ph.Param3[3], &m_tcFlag, 1);
		ph.Param3[2] = 0x01;	//schedule_config_ex
		memset(&m_tcFlagEx, 0x00, 1);
		memcpy(&ph.Param3[4], &m_tcFlagEx, 1);
		m_tabCtrl.m_tab8->UpdateData(TRUE);
		ph.Param3[7]=m_tabCtrl.m_tab8->m_readerIndex;
	}
	if( m_tabCtrl.m_tabCurrent == 8) // Holiday
	{		
		ph.Command = m_cmdType = CMD_SEND_CONFIG_EX;
		memset(&m_tcFlag, 0x00, 1);
		m_tcFlag.sc = 1;
		memcpy(&ph.Param3[3], &m_tcFlag, 1);
		ph.Param3[2] = 0x01;	//schedule_config_ex
		memset(&m_tcFlagEx, 0x00, 1);
		memcpy(&ph.Param3[4], &m_tcFlagEx, 1);
		m_tabCtrl.m_tab8->UpdateData(TRUE);
		ph.Param3[7]=0;
	}
	else if(m_tabCtrl.m_tabCurrent == 9) // Siren
	{
		ph.Command = m_cmdType = CMD_SEND_SIREN;  //Siren Schedule
	}

	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(ph);
	
	ChangeControlStatus(FALSE);	
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);	

	UpdateData(FALSE);		
}

void CSetMCP040Dlg::OnBtSet() 
{
	UpdateData(TRUE);

	m_ctlmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	ChangeControlStatus(FALSE);

	if(m_tabCtrl.m_tabCurrent == 9) // Siren
	{
		int nCount = m_tabCtrl.m_tab10->m_pAlarmList->GetCount();
		BYTE* pOptionData = NULL;
		PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);

		bh.Start = START_MARK;
		bh.Command = m_cmdType = CMD_SEND_SIREN;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param2 = nCount;
		bh.Param3[0] = 0x01;  //설정
		bh.ExtraDataLen = nCount * sizeof(MCP040_Alarm_Config);

		pOptionData = (BYTE*)malloc(bh.ExtraDataLen);
		SetSirenOption(m_tabCtrl.m_tab10->m_pAlarmList, pOptionData);
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)pOptionData, bh.ExtraDataLen);

		theApp.pSocket->SendPacket(bh, pOptionData);

		SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
		UpdateData(FALSE);
	}
	else if(m_tabCtrl.m_tabCurrent == 7 || m_tabCtrl.m_tabCurrent ==8) // Lock or Holiday
	{
	   int tclen = sizeof Terminal_Config;
	   Terminal_Config	tc; ZeroMemory(&tc, sizeof Terminal_Config);

	   int tx1len = sizeof Terminal_Config_Ex1;
	   int tx2len = sizeof Terminal_Config_Ex2;
	   int sxlen = sizeof Schedule_Config_Ex;
	   Terminal_Config_Ex1	tx1; ZeroMemory(&tx1, tx1len);
	   Terminal_Config_Ex2	tx2; ZeroMemory(&tx2, tx2len);
	   Schedule_Config_Ex	sx; ZeroMemory(&sx, sxlen);
	   
	   //SetBasicOption(tc);  // 사용 안함		
	   SetExpandOption(&tx1, &sx);	

	   PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);
	   bh.Start = START_MARK;
	   bh.Command = m_cmdType = CMD_SEND_CONFIG_EX;
	   bh.ClientID = m_ClientID;
	   bh.TerminalID = m_TerminalID;
	   bh.Param3[0] = m_cmdPara = 0x01; // Set Info
	   bh.Param3[2] = 0x01; 
	   bh.Param3[7] = m_tabCtrl.m_tab8->m_readerIndex; 
	   
	   memset(&m_tcFlag, 0x00, 1);
	   m_tcFlag.sc = 1;
	   memcpy(&bh.Param3[3], &m_tcFlag, 1); 
	   memset(&m_tcFlagEx, 0x00, 1);
	   memcpy(&bh.Param3[4], &m_tcFlagEx, 1);	  
	   
	   bh.ExtraDataLen = tx1len + tx2len + tclen + sxlen;
	   bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	   bh.ExtraCheckSum = 0;
	   bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&tx1, tx1len);
	   bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&tx2, tx2len);
	   bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&tc, tclen);
	   bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&sx, sxlen);

		BYTE	extData[MAX_SOCKET_BUFFSIZE];
		int idx = 0;
		memcpy(&extData[idx], &tx1, tx1len); idx+=tx1len;
		memcpy(&extData[idx], &tx2, tx2len); idx+=tx2len;
		memcpy(&extData[idx], &tc, tclen); idx+=tclen;
		memcpy(&extData[idx], &sx, sxlen); idx+=sxlen;

		theApp.pSocket->SendPacket(bh, extData);
	   
	   SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
	   UpdateData(FALSE);
	}	
	else
	{

		memset(&m_optionFlag,0,sizeof(mcp040_option_flag)); // flag bit operation
		if(m_tabCtrl.m_tabCurrent == 0)	// Console
		{		
			if(!m_tabCtrl.m_tab1->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
 			m_optionFlag.Console=TRUE;
			memcpy(m_appConfig.reader, m_tabCtrl.m_tab1->m_reader, sizeof(m_appConfig.reader));

			// Passback 정보 iPassback table에 저장
			CString strQ; 
			strQ.Format("delete from iPassback where L_TID=%d", m_TerminalID);
			theApp.udb.dbExecuteQuery(strQ);

			for(int i = 0; i < MAX_CP040_READER; i ++)
			{
				char d_AreaIn[5]={0,}, d_AreaOut[5]={0,};
				char d_Lockout[7]={0,};
				char d_Remark[256]={0,};
				memcpy(d_AreaIn, m_appConfig.reader[i].pb.entry, SIZE_CODE4);
				memcpy(d_AreaOut, m_appConfig.reader[i].pb.exit, SIZE_CODE4);
				//sprintf(d_AreaIn, "%04d", m_appConfig.reader[i].pb.entry);
				//sprintf(d_AreaOut, "%04d", m_appConfig.reader[i].pb.exit);
				sprintf(d_Lockout, "%02d%02d%02d", m_appConfig.reader[i].pb.t.hour, m_appConfig.reader[i].pb.t.min, m_appConfig.reader[i].pb.t.sec);
				int Type = m_appConfig.reader[i].pb.type;

				BYTE retVal = theApp.udb.dbRecordWrite("iPassback", 7,
								"L_TID", COL_LONG,  &m_TerminalID, sizeof(LONG),
								"L_RID", COL_LONG, &i, sizeof(LONG),
								"C_AreaIn", COL_VCHAR, d_AreaIn, strlen(d_AreaIn),
								"C_AreaOut", COL_VCHAR, d_AreaOut, strlen(d_AreaOut),
								"L_Type", COL_LONG, &Type, sizeof(LONG),
								"C_LockoutTime", COL_VCHAR, d_Lockout, strlen(d_Lockout),
								"C_Remark", COL_VCHAR, d_Remark, strlen(d_Remark));
				if(retVal == RSP_OK)
				{
				}
			}
		}
		else if(m_tabCtrl.m_tabCurrent == 1) // Partition
		{
			if(!m_tabCtrl.m_tab2->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
			m_optionFlag.Partition=TRUE;
			memcpy(m_appConfig.part,m_tabCtrl.m_tab2->m_part,sizeof(__partition__)*4);
		}
		else if(m_tabCtrl.m_tabCurrent == 2) // Zone
		{
			if(!m_tabCtrl.m_tab3->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
			m_optionFlag.Zone=TRUE;
			memcpy(m_appConfig.zone,m_tabCtrl.m_tab3->m_zone,sizeof(__zoneconfig__)*8);
		}
		else if(m_tabCtrl.m_tabCurrent == 3) // PGM
		{
			if(!m_tabCtrl.m_tab4->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
			m_optionFlag.PgmOutput=TRUE;
			m_optionFlag.PgmInput=TRUE;
			memcpy(m_appConfig.pgm,m_tabCtrl.m_tab4->m_pgmOutputs,sizeof(__pgmOptions__)*8);
			memcpy(m_appConfig.inputs,m_tabCtrl.m_tab4->m_pgmInputs,sizeof(__inputOptions__)*4);
		}
		else if(m_tabCtrl.m_tabCurrent == 4) // Door
		{
			if(!m_tabCtrl.m_tab5->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
			m_optionFlag.Door=TRUE;
			memcpy(m_appConfig.door,m_tabCtrl.m_tab5->m_door,sizeof(__doorOptions__)*4);
		}
		else if(m_tabCtrl.m_tabCurrent == 5) // Net
		{
			if(!m_tabCtrl.m_tab6->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
			m_optionFlag.Network=TRUE;
 			m_tabCtrl.m_tab6->UpdateData(TRUE);

			m_appConfig.netSettings.nettype=m_tabCtrl.m_tab6->m_staticip;
			m_appConfig.netSettings.sport=m_tabCtrl.m_tab6->m_sport;
			m_tabCtrl.m_tab6->m_cip.GetAddress(m_appConfig.netSettings.addr_cip.uc[0],m_appConfig.netSettings.addr_cip.uc[1],m_appConfig.netSettings.addr_cip.uc[2],m_appConfig.netSettings.addr_cip.uc[3]);
			m_tabCtrl.m_tab6->m_subnet.GetAddress(m_appConfig.netSettings.addr_subnet.uc[0],m_appConfig.netSettings.addr_subnet.uc[1],m_appConfig.netSettings.addr_subnet.uc[2],m_appConfig.netSettings.addr_subnet.uc[3]);
			m_tabCtrl.m_tab6->m_gw.GetAddress(m_appConfig.netSettings.addr_gw.uc[0],m_appConfig.netSettings.addr_gw.uc[1],m_appConfig.netSettings.addr_gw.uc[2],m_appConfig.netSettings.addr_gw.uc[3]);
			m_tabCtrl.m_tab6->m_sip.GetAddress(m_appConfig.netSettings.addr_sip.uc[0],m_appConfig.netSettings.addr_sip.uc[1],m_appConfig.netSettings.addr_sip.uc[2],m_appConfig.netSettings.addr_sip.uc[3]);
			m_tabCtrl.m_tab6->m_dhcpCip.GetAddress(m_appConfig.netSettings.dhcp_addr_cip.uc[0],m_appConfig.netSettings.dhcp_addr_cip.uc[1],m_appConfig.netSettings.dhcp_addr_cip.uc[2],m_appConfig.netSettings.dhcp_addr_cip.uc[3]);
			m_tabCtrl.m_tab6->m_dhcpSubnet.GetAddress(m_appConfig.netSettings.dhcp_addr_subnet.uc[0],m_appConfig.netSettings.dhcp_addr_subnet.uc[1],m_appConfig.netSettings.dhcp_addr_subnet.uc[2],m_appConfig.netSettings.dhcp_addr_subnet.uc[3]);
			m_tabCtrl.m_tab6->m_dhcpGw.GetAddress(m_appConfig.netSettings.dhcp_addr_gw.uc[0],m_appConfig.netSettings.dhcp_addr_gw.uc[1],m_appConfig.netSettings.dhcp_addr_gw.uc[2],m_appConfig.netSettings.dhcp_addr_gw.uc[3]);

		}
		else if(m_tabCtrl.m_tabCurrent == 6) // System
		{
			if(!m_tabCtrl.m_tab7->UpdateData(TRUE)) 
			{
				ChangeControlStatus(TRUE);
				return;
			}
			m_optionFlag.System=TRUE;
			m_tabCtrl.m_tab7->UpdateData(TRUE);

			m_appConfig.sysOpt.ForceArm=m_tabCtrl.m_tab7->m_forceArm;
			m_appConfig.sysOpt.time_sync=m_tabCtrl.m_tab7->m_timeSync;
			m_appConfig.sysOpt.zoneEOL=m_tabCtrl.m_tab7->m_zoneReg;
			m_appConfig.sysOpt.insoplog=m_tabCtrl.m_tab7->m_insoplog;
			m_appConfig.sysOpt.term_id=m_tabCtrl.m_tab7->m_tid;
			m_appConfig.sysOpt.LineTestTime=m_tabCtrl.m_tab7->m_lineTime;
			m_appConfig.sysOpt.connectmode = m_tabCtrl.m_tab7->m_ConnectMode;
			m_appConfig.sysOpt.passbackmode = m_tabCtrl.m_tab7->m_serverPassback;

		}

		PACKET_HEADER	ph; ZeroMemory(&ph, LEN_HEADER);
		
		ph.Start = START_MARK;
		ph.Command = m_cmdType= CMD_SET_MCP040;
		ph.ClientID = m_ClientID;
		ph.TerminalID = m_TerminalID;
		ph.Param3[0] = 0x01;  //설정
		memcpy(&ph.Param2, &m_optionFlag, sizeof(long));
		ph.ExtraDataLen = sizeof(appconfig);

		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_appConfig, ph.ExtraDataLen);
		
		theApp.pSocket->SendPacket(ph, &m_appConfig);
		
		SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
		UpdateData(FALSE);		
	}

}

void CSetMCP040Dlg::OnClickTab(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	if(m_TerminalID > 0)
	{
		if(m_tabCtrl.m_tabCurrent < 7)
		{			
// 			if(m_configType!=1)
// 			{
// 				m_configType=1;
				OnBtGet();
// 			}
		}
		else if(m_tabCtrl.m_tabCurrent == 7) // Lock 
		{
// 			if(m_configType!=2)
// 			{
// 				m_configType=2;
				GetAllLockConfig();
				//OnBtGet();
// 			}
		}
		else if(m_tabCtrl.m_tabCurrent == 8) // Holiday
		{
// 			if(m_configType!=3)
// 			{
// 				m_configType=3;
				OnBtGet();
// 			}
		}
		else if(m_tabCtrl.m_tabCurrent > 8) // Siren
		{
// 			if(m_configType!=4)
// 			{
// 				m_configType=4;
				OnBtGet();
// 			}
		}
	}
	
	*pResult = 0;
}

void CSetMCP040Dlg::OnSelchangeCbTerminal() 
{
	// TODO: Add your control notification handler code here	
	UpdateData(TRUE);
	
	if(m_strTerminal != "")
		m_TerminalID = atoi(m_strTerminal.Left(sc.tidCipher));
	else
	{
		char tFormat[30];
		sprintf(tFormat, "%%0%dd", sc.tidCipher);
		m_strTerminal.Format(tFormat, m_TerminalID);
		m_cbTerminal.SetCurSel(m_cbTerminal.FindString(0, m_strTerminal));
	}
	
	UpdateData(FALSE);	
	
	OnBtGet();
}

void CSetMCP040Dlg::ChangeChildControlStatus(BOOL bStatus)
{
	m_tabCtrl.m_tab1->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab2->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab3->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab4->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab5->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab6->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab7->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab8->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab9->ChangeControlStatus(bStatus);
}

void CSetMCP040Dlg::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		for(int i = 0; i < hChildNum; i ++)
		{
			if(hChildList[i] == hChild)
			{
				::EnableWindow(hChild, status);
				break;
			}
		}
		
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// 삭제함
}

// void CSetMCP040Dlg::ChangeControlStatus(BOOL status)
// {
// 	HWND hChild = NULL;
// 	
// 	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
// 	while(hChild)
// 	{
// 		if(hChild != m_ctlmsg.m_hWnd) ::EnableWindow(hChild, status);
// 		/*
// 		for(int i = 0; i < hChildNum; i ++)
// 		{
// 			if(hChildList[i] == hChild)
// 			{
// 				::EnableWindow(hChild, status);
// 				break;
// 			}
// 		}
// 		*/
// 		
// 		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
// 	}
// 	
// 	// 삭제함
// }

void CSetMCP040Dlg::SetSirenOption(CPtrList* pList, BYTE* pData)
{
   MCP040_Alarm_Config* pAlarm = NULL;
   POSITION pos = pList->GetHeadPosition();
	int nSize = sizeof(MCP040_Alarm_Config);
   int nIdx = 0;

   for(;pos != NULL;)
	{
		pAlarm = (MCP040_Alarm_Config *)pList->GetAt(pos);
		if(pAlarm != NULL)
		{
			memcpy(pData+(nIdx*nSize), pAlarm, nSize);
         nIdx++;
		}
		pList->GetNext(pos);
	}
}

void CSetMCP040Dlg::GetSirenOption(CPtrList* pList, BYTE* pData, int nCount)
{
   MCP040_Alarm_Config *pAlarm = NULL;
   int nSize = sizeof(MCP040_Alarm_Config);

   m_tabCtrl.m_tab10->RemoveAlarmList();
   
   for(int i=0; i<nCount; i++)
   {
      pAlarm = new MCP040_Alarm_Config;
      ZeroMemory(pAlarm, nSize);
      memcpy((BYTE*)pAlarm, &pData[i*nSize], nSize);
      pList->AddTail(pAlarm);
   }
   
   m_tabCtrl.m_tab10->RefreshList();
}

void CSetMCP040Dlg::GetExpandOption(int scheduleIndex, Schedule_Config_Ex *sx)
{	
	if(sx != NULL)
	{
		//memcpy(m_tabCtrl.m_tab8->m_schedule[m_tabCtrl.m_tab8->m_readerIndex].m_scheduletmp, sx->bSchedule, 300);
		if(m_tabCtrl.m_tabCurrent == 7)
			memcpy(m_tabCtrl.m_tab8->m_schedule[scheduleIndex].m_scheduletmp, sx->bSchedule, 300);
		if(m_tabCtrl.m_tabCurrent == 8)
			memcpy(m_tabCtrl.m_tab9->m_holidaytmp, sx->bHoliday, 300);
	}

	m_tabCtrl.m_tab8->UpdateTab();
	m_tabCtrl.m_tab9->UpdateTab();
	
}

void CSetMCP040Dlg::SetExpandOption(Terminal_Config_Ex1 *tx1, Schedule_Config_Ex *sx)
{
	m_tabCtrl.m_tab8->UpdateData(TRUE);
	m_tabCtrl.m_tab9->UpdateData(TRUE);
	
	memcpy(sx->bSchedule, m_tabCtrl.m_tab8->m_schedule[m_tabCtrl.m_tab8->m_readerIndex].m_scheduletmp, 300);
	memcpy(sx->bHoliday, m_tabCtrl.m_tab9->m_holidaytmp, 300);
}

void CSetMCP040Dlg::GetAllLockConfig() 
{
	UpdateData(TRUE);
	
	if(m_TerminalID == 0) return;
	
	m_ctlmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	ChangeControlStatus(FALSE);

	if(m_tabCtrl.m_tabCurrent == 7 || m_tabCtrl.m_tabCurrent == 8) // Lock or Holiday
	{
		for (int index=0; index<4; index++)
		{
			PACKET_HEADER	ph;	memset(&ph, 0x00, LEN_HEADER);
			ph.Start = START_MARK;
			ph.Command = CMD_SET_MCP040;
			ph.ClientID = m_ClientID;
			ph.TerminalID = m_TerminalID;
			ph.Param3[0] = m_cmdPara = 0x00;	

			ph.Command = m_cmdType = CMD_SEND_CONFIG_EX;
			memset(&m_tcFlag, 0x00, 1);
			m_tcFlag.sc = 1;
			memcpy(&ph.Param3[3], &m_tcFlag, 1);
			ph.Param3[2] = 0x01;	//schedule_config_ex
			memset(&m_tcFlagEx, 0x00, 1);
			memcpy(&ph.Param3[4], &m_tcFlagEx, 1);
			m_tabCtrl.m_tab8->UpdateData(TRUE);
			ph.Param3[7]=index;

			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = 0;

			theApp.pSocket->SendPacket(ph);
			//Sleep(30);
		}	
	}
	ChangeControlStatus(FALSE);	
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);	

	UpdateData(FALSE);		
}
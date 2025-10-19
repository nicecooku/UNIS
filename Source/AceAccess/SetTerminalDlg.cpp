// SetTerminalDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetTerminalDlg.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "SyncTerminalDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif



/////////////////////////////////////////////////////////////////////////////
// CSetTerminalDlg dialog

CSetTerminalDlg::CSetTerminalDlg(CWnd* pParent /*=NULL*/)
: CDialog(CSetTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetTerminalDlg)
	m_strTerminal = _T("");
	//}}AFX_DATA_INIT
}

void CSetTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetTerminalDlg)
	DDX_Control(pDX, IDC_CB_TERMINAL, m_cbTerminal);
	DDX_Control(pDX, IDC_ED_MESSAGE, m_ctmsg);
	DDX_Control(pDX, IDC_TAB, m_tabCtrl);
	DDX_CBString(pDX, IDC_CB_TERMINAL, m_strTerminal);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CSetTerminalDlg, CDialog)
//{{AFX_MSG_MAP(CSetTerminalDlg)
ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
ON_WM_CTLCOLOR()
ON_NOTIFY(NM_CLICK, IDC_TAB, OnClickTab)
ON_BN_CLICKED(IDC_BT_GET, OnBtGet)
ON_BN_CLICKED(IDC_BT_OTHERSET, OnBtOtherset)
ON_CBN_SELCHANGE(IDC_CB_TERMINAL, OnSelchangeCbTerminal)
ON_WM_TIMER()
//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetTerminalDlg message handlers
LRESULT CSetTerminalDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER	bh;
	
	memcpy(&bh, (BYTE*)rcvBuf, LEN_HEADER);
	UpdateData(TRUE);
	
	switch(bh.Command)
	{
	case CMD_SEND_CONFIG_EX:
		KillTimer(TIMER_EVENT);
		if(bh.Param3[0] == 0x00) // Get Config
		{
			ChangeControlStatus(TRUE);
			if(bh.ErrorCode[0] == '0')
			{
				// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
				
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
				
				GetBasicOption(tc, NULL);	 ///
				GetExpandOption(&tx1, &sx);	 ///
				//tx2는 현재 사용하지 않는다.
				ChangeChildControlStatus(TRUE);
				if(bh.Param2 == 6000) ((CWnd*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CHK_AUTOENTER))->EnableWindow(FALSE);				
				else ((CWnd*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CHK_AUTOENTER))->EnableWindow(TRUE);				
				UpdateData(FALSE);				
			}
			else
			{
				// 에러
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
				
				((CComboBox*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CB_IDENTIFYLEVEL))->Clear();
				((CComboBox*)m_tabCtrl.m_tab1->GetDlgItem(IDC_CB_VERIFYLEVEL))->Clear();
				m_tabCtrl.m_tab1->m_volume = 10;
				m_tabCtrl.m_tab1->m_autoenter = 0;
				GetDlgItem(IDC_BT_SET)->EnableWindow(FALSE);
				GetDlgItem(IDC_BT_CLOSE)->EnableWindow(TRUE);
				ChangeChildControlStatus(FALSE);
				UpdateData(FALSE);
				return 0;
			}
		}
		else if(bh.Param3[0] == 0x01) // Set Config
		{
			ChangeControlStatus(TRUE);
			if(bh.ErrorCode[0] == '0')
			{	// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
			}
			else
			{
				//실패
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
			}
		}
		break;
	case CMD_SEND_SIREN:
		KillTimer(TIMER_EVENT);
		if(bh.Param3[0] == 0x00) // Get Config
		{
			ChangeControlStatus(TRUE);
			if(bh.ErrorCode[0] == '0')
			{
				// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
				
				BYTE* pAlarmData;
				pAlarmData = new BYTE[rcvLen];
				ZeroMemory(pAlarmData, rcvLen);
				memcpy(pAlarmData, &rcvBuf[LEN_HEADER], rcvLen-LEN_HEADER);
				GetSirenOption(m_tabCtrl.m_tab5->m_pAlarmList, pAlarmData, bh.Param2);	 
				
				ChangeChildControlStatus(TRUE);
				
				UpdateData(FALSE);				
			}
			else
			{
				// 에러
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
				
				GetDlgItem(IDC_BT_SET)->EnableWindow(FALSE);
				GetDlgItem(IDC_BT_CLOSE)->EnableWindow(TRUE);
				ChangeChildControlStatus(FALSE);
				UpdateData(FALSE);
				return 0;
			}
		}
		else if(bh.Param3[0] == 0x01) // Set Config
		{
			ChangeControlStatus(TRUE);
			if(bh.ErrorCode[0] == '0')
			{	// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
			}
			else
			{
				//실패
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
			}
		}
		break;
	case CMD_SEND_MEALCONFIG :		// 식수시간 설정
		KillTimer(TIMER_EVENT);
		ChangeControlStatus(TRUE);
		if(bh.Param3[0] == 0x00) // Get Config
		{
			if(bh.ErrorCode[0] == '0')
			{	// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
				
				int tclen = sizeof Terminal_Meal_Config;
				Terminal_Meal_Config tmc; ZeroMemory(&tmc, tclen);
				memcpy(&tmc, &rcvBuf[LEN_HEADER], tclen);
				
				m_tabCtrl.m_tab6->m_dtBreakfast1.SetTime(&CTime(2000,1,1,tmc.breakfast.sHour, tmc.breakfast.sMinute, 0));
				m_tabCtrl.m_tab6->m_dtBreakfast2.SetTime(&CTime(2000,1,1,tmc.breakfast.eHour, tmc.breakfast.eMinute, 0));
				m_tabCtrl.m_tab6->m_dtLunch1.SetTime(&CTime(2000,1,1,tmc.lunch.sHour, tmc.lunch.sMinute, 0));
				m_tabCtrl.m_tab6->m_dtLunch2.SetTime(&CTime(2000,1,1,tmc.lunch.eHour, tmc.lunch.eMinute, 0));
				m_tabCtrl.m_tab6->m_dtDinner1.SetTime(&CTime(2000,1,1,tmc.dinner.sHour, tmc.dinner.sMinute, 0));
				m_tabCtrl.m_tab6->m_dtDinner2.SetTime(&CTime(2000,1,1,tmc.dinner.eHour, tmc.dinner.eMinute, 0));
				m_tabCtrl.m_tab6->m_dtLatesnack1.SetTime(&CTime(2000,1,1,tmc.latesnack.sHour, tmc.latesnack.sMinute, 0));
				m_tabCtrl.m_tab6->m_dtLatesnack2.SetTime(&CTime(2000,1,1,tmc.latesnack.eHour, tmc.latesnack.eMinute, 0));
				m_tabCtrl.m_tab6->m_dtSnack1.SetTime(&CTime(2000,1,1,tmc.snack.sHour, tmc.snack.sMinute, 0));
				m_tabCtrl.m_tab6->m_dtSnack2.SetTime(&CTime(2000,1,1,tmc.snack.eHour, tmc.snack.eMinute, 0));
				
				//				m_tabCtrl.m_tab6->m_dtBreakfast1.SetTime(new CTime(2000,1,1,tmc.breakfast.sHour, tmc.breakfast.sMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtBreakfast2.SetTime(new CTime(2000,1,1,tmc.breakfast.eHour, tmc.breakfast.eMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtLunch1.SetTime(new CTime(2000,1,1,tmc.lunch.sHour, tmc.lunch.sMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtLunch2.SetTime(new CTime(2000,1,1,tmc.lunch.eHour, tmc.lunch.eMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtDinner1.SetTime(new CTime(2000,1,1,tmc.dinner.sHour, tmc.dinner.sMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtDinner2.SetTime(new CTime(2000,1,1,tmc.dinner.eHour, tmc.dinner.eMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtLatesnack1.SetTime(new CTime(2000,1,1,tmc.latesnack.sHour, tmc.latesnack.sMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtLatesnack2.SetTime(new CTime(2000,1,1,tmc.latesnack.eHour, tmc.latesnack.eMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtSnack1.SetTime(new CTime(2000,1,1,tmc.snack.sHour, tmc.snack.sMinute, 0));
				//				m_tabCtrl.m_tab6->m_dtSnack2.SetTime(new CTime(2000,1,1,tmc.snack.eHour, tmc.snack.eMinute, 0));
				
				TRACE1("Month Limit : %d\n", tmc.month_limit);
				TRACE1("Day Limit : %d\n", tmc.day_limit);
				TRACE1("Print string : %s\n", tmc.meal_name);
				
			}
			else
			{
				//실패
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
			}
		}
		else if (bh.Param3[0] == 0x01) // Set Config
		{
			if(bh.ErrorCode[0] == '0')
			{	// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
			}
			else
			{
				//실패
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
			}
		}
		break;
	case CMD_VOIP_CONFIGURATION:	
		KillTimer(TIMER_EVENT);
		ChangeControlStatus(TRUE);
		GetDlgItem(IDC_BT_OTHERSET)->EnableWindow(FALSE);
		if(bh.Param3[0] == 0x00) // Get Config
		{
			m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
			m_ctmsg.SetWindowText(m_msg);
			if( rcvLen - LEN_HEADER > 0)
			{
				BYTE* pExtraData;
				pExtraData = new BYTE[rcvLen-LEN_HEADER];
				ZeroMemory(pExtraData, rcvLen-LEN_HEADER);
				memcpy(pExtraData, &rcvBuf[LEN_HEADER], rcvLen-LEN_HEADER);			
				m_tabCtrl.m_tab7->GetExtraData(pExtraData, rcvLen-LEN_HEADER, bh.Param3[1]);
				delete [] pExtraData;
			}
		}
		else  //Set 
		{
			ChangeControlStatus(TRUE);
			if(bh.ErrorCode[0] == '0')
			{	// 성공
				m_msg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(m_msg);
			}
			else
			{
				//실패
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(m_msg);
			}
		}
		break;
   
	}
	
	return 0;
}


void CSetTerminalDlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SETUP_TERMINAL)); // Title
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL));
	
	GetDlgItem(IDC_BT_GET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REFRESH));
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BT_OTHERSET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OTHER_TERMINAL_APPLY));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
}

BOOL CSetTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();
	
	theApp.pSocket->RegisterWnd(m_hWnd);
	
	hChildList[0] = ::GetDlgItem(this->m_hWnd, IDC_BT_GET);
	hChildList[1] = ::GetDlgItem(this->m_hWnd, IDC_BT_SET);
	hChildList[2] = ::GetDlgItem(this->m_hWnd, IDC_BT_OTHERSET);
	hChildList[3] = ::GetDlgItem(this->m_hWnd, IDC_BT_CLOSE);
	hChildList[4] = ::GetDlgItem(this->m_hWnd, IDC_CB_TERMINAL);
	
	hChildNum = 5;
	
	SetColorButton();		// insert by kkk
	
	m_tabCtrl.InsertItem(0, theApp.multiLang->GetTextItem(TDS_BASIC));
	m_tabCtrl.InsertItem(1, theApp.multiLang->GetTextItem(TDS_NETWORK));
	m_tabCtrl.InsertItem(2, theApp.multiLang->GetTextItem(TDS_LOCK));
	m_tabCtrl.InsertItem(3, theApp.multiLang->GetTextItem(TDS_HOLIDAY));
	m_tabCtrl.InsertItem(4, theApp.multiLang->GetTextItem(TDS_SIREN));
    m_tabCtrl.InsertItem(5, theApp.multiLang->GetTextItem(TDS_SET_MEAL_TIME));
	m_tabCtrl.InsertItem(6, theApp.multiLang->GetTextItem(TDS_VOIP_CONFIG));
	m_tabCtrl.Init();
	
	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE); 
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	CString strQ;
	if(sc.logon.auth.mgrScope == 1)	//사업장 관리자
	{
		strQ.Format("where L_Type <> 2 and (C_Office = '%s' or C_Office = '%s')", NONE_DEFINED, sc.logon.cOffice);
	}
	else
	{
		strQ.Format("where L_Type <> 2");
	}
	GetIdNameToCombo(GetDlgItem(IDC_CB_TERMINAL), theApp.udb, "tTerminal", strQ, sc.tidCipher, TRUE);
//	GetIdNameToCombo(GetDlgItem(IDC_CB_TERMINAL), theApp.udb, "tTerminal", "where L_Type <> 2", sc.tidCipher, TRUE);
	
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


BOOL CSetTerminalDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	theApp.pSocket->UnRegisterWnd(m_hWnd);	
	return CDialog::DestroyWindow();
}

void CSetTerminalDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	bh;
		memset(&bh, 0x00, LEN_HEADER);
		bh.Start = START_MARK;
		bh.Command = cmdType;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = cmdPara;
		memcpy(bh.ErrorCode, "1010", 4); // Server Response TimeOut
		bh.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&bh, LEN_HEADER);
	}
}

void CSetTerminalDlg::SetSirenOption(CPtrList* pList, BYTE* pData)
{
	Alarm_Config* pAlarm = NULL;
	POSITION pos = pList->GetHeadPosition();
	int nSize = sizeof(Alarm_Config);
	int nIdx = 0;
	
	for(;pos != NULL;)
	{
		pAlarm = (Alarm_Config *)pList->GetAt(pos);
		if(pAlarm != NULL)
		{
			memcpy(pData+(nIdx*nSize), pAlarm, nSize);
			nIdx++;
		}
		pList->GetNext(pos);
	}
}

void CSetTerminalDlg::GetSirenOption(CPtrList* pList, BYTE* pData, int nCount)
{
	Alarm_Config *pAlarm = NULL;
	int nSize = sizeof(Alarm_Config);
	
	m_tabCtrl.m_tab5->RemoveAlarmList();
	
	for(int i=0; i<nCount; i++)
	{
		pAlarm = new Alarm_Config;
		ZeroMemory(pAlarm, nSize);
		memcpy((BYTE*)pAlarm, &pData[i*nSize], nSize);
		pList->AddTail(pAlarm);
	}
	
	m_tabCtrl.m_tab5->RefreshList();
}

void CSetTerminalDlg::SetBasicOption(Terminal_Config &tc, Schedule_Config *sc)
{
//	m_tabCtrl.m_tab1->UpdateData(TRUE);
	
	tc.sl.identify = m_tabCtrl.m_tab1->m_ilevel + 3;
	tc.sl.verify = m_tabCtrl.m_tab1->m_vlevel + 1;
	tc.use_voice = m_tabCtrl.m_tab1->m_volume;
	tc.autoenter = m_tabCtrl.m_tab1->m_autoenter;
//	tc.id_length = atoi(m_tabCtrl.m_tab1->m_strIDSize);
	tc.id_length = m_tabCtrl.m_tab1->m_nIDSize;
}

void CSetTerminalDlg::GetBasicOption(Terminal_Config &tc, Schedule_Config *sc)
{
	m_tabCtrl.m_tab1->m_ilevel = tc.sl.identify - 3;
	m_tabCtrl.m_tab1->m_vlevel = tc.sl.verify - 1;
	m_tabCtrl.m_tab1->m_volume = tc.use_voice;
	m_tabCtrl.m_tab1->m_autoenter = tc.autoenter;
//	m_tabCtrl.m_tab1->m_strIDSize.Format("%d", tc.id_length);
	m_tabCtrl.m_tab1->m_nIDSize = tc.id_length;
	
	m_tabCtrl.m_tab1->UpdateData(FALSE);
}

void CSetTerminalDlg::ChangeChildControlStatus(BOOL bStatus)
{
	m_tabCtrl.m_tab1->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab2->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab3->ChangeControlStatus(bStatus);
	m_tabCtrl.m_tab4->ChangeControlStatus(bStatus);
}

void CSetTerminalDlg::SetExpandOption(Terminal_Config_Ex1 *tx1, Schedule_Config_Ex *sx)
{
	m_tabCtrl.m_tab1->UpdateData(TRUE);
	m_tabCtrl.m_tab2->UpdateData(TRUE);
	m_tabCtrl.m_tab3->UpdateData(TRUE);
	m_tabCtrl.m_tab4->UpdateData(TRUE);
	
	//단말기확장정보
	if(m_tabCtrl.m_tab2->m_staticip)
	{
		tx1->ni.type = 0x00;
		m_tabCtrl.m_tab2->m_ctlTIP.GetAddress(tx1->ni.ip[3], tx1->ni.ip[2], tx1->ni.ip[1], tx1->ni.ip[0]);
		m_tabCtrl.m_tab2->m_ctlTSubnet.GetAddress(tx1->ni.subnet[3], tx1->ni.subnet[2], tx1->ni.subnet[1], tx1->ni.subnet[0]);
		m_tabCtrl.m_tab2->m_ctlTGateway.GetAddress(tx1->ni.gateway[3], tx1->ni.gateway[2], tx1->ni.gateway[1], tx1->ni.gateway[0]);
	}
	else
		tx1->ni.type = 0x01;
	
	tx1->connect = m_tabCtrl.m_tab2->m_Connect;
	tx1->work = m_tabCtrl.m_tab2->m_Work;
	//서버정보
	m_tabCtrl.m_tab2->m_ctlSIP.GetAddress(tx1->si.ip[3], tx1->si.ip[2], tx1->si.ip[1], tx1->si.ip[0]);
	tx1->si.port = m_tabCtrl.m_tab2->m_nPort;
	tx1->passback = m_tabCtrl.m_tab1->m_passback;
	tx1->userkey = m_tabCtrl.m_tab1->m_idgubun;
	tx1->limitedlevel = m_tabCtrl.m_tab1->m_iLimitedLevel;
	strcpy(tx1->name, m_tabCtrl.m_tab2->m_strName.GetBuffer(0)); 
	memcpy(sx->bSchedule, m_tabCtrl.m_tab3->m_scheduletmp, 300);
	memcpy(sx->bHoliday, m_tabCtrl.m_tab4->m_holidaytmp, 300);
}

void CSetTerminalDlg::GetExpandOption(Terminal_Config_Ex1 *tx1, Schedule_Config_Ex *sx)
{
	
	if(tx1 != NULL)
	{
		if(tx1->ni.type)
		{	
			m_tabCtrl.m_tab2->m_staticip = 0;
		}	
		else
		{
			m_tabCtrl.m_tab2->m_staticip = 1;
			m_tabCtrl.m_tab2->m_ctlTIP.SetAddress(tx1->ni.ip[3], tx1->ni.ip[2], tx1->ni.ip[1], tx1->ni.ip[0]);
			m_tabCtrl.m_tab2->m_ctlTSubnet.SetAddress(tx1->ni.subnet[3], tx1->ni.subnet[2], tx1->ni.subnet[1], tx1->ni.subnet[0]);
			m_tabCtrl.m_tab2->m_ctlTGateway.SetAddress(tx1->ni.gateway[3], tx1->ni.gateway[2], tx1->ni.gateway[1], tx1->ni.gateway[0]);
		}
		
		m_tabCtrl.m_tab2->m_Connect = tx1->connect;
		m_tabCtrl.m_tab2->m_Work = tx1->work;
		
		//서버정보
		m_tabCtrl.m_tab2->m_ctlSIP.SetAddress(tx1->si.ip[3], tx1->si.ip[2], tx1->si.ip[1], tx1->si.ip[0]);
		m_tabCtrl.m_tab2->m_nPort = tx1->si.port;
		
		m_tabCtrl.m_tab2->m_strName = tx1->name;
		
		m_tabCtrl.m_tab1->m_passback = tx1->passback;
		m_tabCtrl.m_tab1->m_idgubun = tx1->userkey;
		m_tabCtrl.m_tab1->m_iLimitedLevel = tx1->limitedlevel;
	}
	
	if(sx != NULL)
	{
		memcpy(m_tabCtrl.m_tab3->m_scheduletmp, sx->bSchedule, 300);
		memcpy(m_tabCtrl.m_tab4->m_holidaytmp, sx->bHoliday, 300);
	}
	
	m_tabCtrl.m_tab1->UpdateData(FALSE);
	m_tabCtrl.m_tab2->UpdateTab();
	m_tabCtrl.m_tab3->UpdateTab();
	m_tabCtrl.m_tab4->UpdateTab();
	
}

void CSetTerminalDlg::ChangeControlStatus(BOOL status)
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

void CSetTerminalDlg::OnClickTab(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	if(m_TerminalID > 0)
	{
		OnBtGet();
	}
	
	*pResult = 0;
}

void CSetTerminalDlg::OnBtGet() 
{
	// TODO: Add your control notification handler code here
	
	UpdateData(TRUE);
	
	if(m_TerminalID == 0) return;
	
	m_ctmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	ChangeControlStatus(FALSE);
	
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.ClientID = m_ClientID;
	bh.TerminalID = m_TerminalID;
	bh.Param3[0] = cmdPara = 0x00;
	
	bh.Command = cmdType = CMD_SEND_CONFIG_EX;
	//if(m_tabCtrl.m_tab3->m_ckaadmin == TRUE) bh.Param3[1] = 0x01;
	bh.Param3[1] = 0x01; // 항상 관리자는 출입허용
	
	switch(m_tabCtrl.m_tabCurrent) 
	{
	case 0:
		break;
	case 1:
		memset(&tcFlag, 0x00, 1);
		memcpy(&bh.Param3[3], &tcFlag, 1);
		bh.Param3[2] = 0x00;	//schedule_config
		memset(&tcFlagEx, 0xff, 1);
		memcpy(&bh.Param3[4], &tcFlagEx, 1); 
		break;
	case 2:
	case 3:
		memset(&tcFlag, 0x00, 1);
		tcFlag.sc = 1;
		memcpy(&bh.Param3[3], &tcFlag, 1);
		bh.Param3[2] = 0x01;	//schedule_config_ex
		memset(&tcFlagEx, 0x00, 1);
		memcpy(&bh.Param3[4], &tcFlagEx, 1);
		break;
	case 4:  
		bh.Command = cmdType = CMD_SEND_SIREN;  //Siren Schedule
		break;
	case 5:
		memset(&bh, 0x00, LEN_HEADER);
		bh.Start = START_MARK;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Command = cmdType = CMD_SEND_MEALCONFIG;
		bh.Param3[0] = 0x00;
		
		break;
	case 6:	
		memset(&bh, 0x00, LEN_HEADER);
		bh.Start = START_MARK;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Command = cmdType = CMD_VOIP_CONFIGURATION;	
		bh.Param3[0] = 0x00;	//Get		
		
		//Configuration 정보 먼저 전송
		bh.Param3[1] = 0x00;
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = 0;		
		theApp.pSocket->SendPacket(bh);		
		
		//AC7000 의해 임시로 사용안함.
// 		//Post Tree 바로 또 전송함.
// 		bh.Param3[1] = 0x01;
// 		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
// 		bh.ExtraCheckSum = 0;		
// 		theApp.pSocket->SendPacket(bh);		

		ChangeChildControlStatus(FALSE);		
		SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);		
		UpdateData(FALSE);	
		
		return ;
	}
	
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	
	theApp.pSocket->SendPacket(bh);
	
	ChangeChildControlStatus(FALSE);
	
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
	
	UpdateData(FALSE);	
}


void CSetTerminalDlg::OnBtSet() 
{
	UpdateData(TRUE);
	
	m_ctmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	
	ChangeControlStatus(FALSE);
	
	if(m_tabCtrl.m_tabCurrent == 4)	//Siren Schedule 추가 2010.06.10
	{
		int nCount = m_tabCtrl.m_tab5->m_pAlarmList->GetCount();
		BYTE* pOptionData = NULL;
		PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);
		
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_SEND_SIREN;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param2 = nCount;
		bh.Param3[0] = 0x01;  //설정
		bh.ExtraDataLen = nCount * sizeof(Alarm_Config);
		
		pOptionData = (BYTE*)malloc(bh.ExtraDataLen);
		SetSirenOption(m_tabCtrl.m_tab5->m_pAlarmList, pOptionData);
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)pOptionData, bh.ExtraDataLen);
		
		theApp.pSocket->SendPacket(bh, pOptionData);
		
		SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
		UpdateData(FALSE);
	}
	else if (m_tabCtrl.m_tabCurrent == 5) // 식수설정
	{
		
		m_tabCtrl.m_tab6->UpdateData(TRUE);
		
		PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);
		Terminal_Meal_Config tmc; ZeroMemory(&tmc, sizeof(Terminal_Meal_Config));
		
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_SEND_MEALCONFIG;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = 0x01;  //설정
		bh.ExtraDataLen = sizeof(Terminal_Meal_Config);
		
		tmc.breakfast.sHour = (BYTE)m_tabCtrl.m_tab6->m_tmBreakfast1.GetHour();
		tmc.breakfast.sMinute = (BYTE)m_tabCtrl.m_tab6->m_tmBreakfast1.GetMinute();
		tmc.breakfast.eHour = m_tabCtrl.m_tab6->m_tmBreakfast2.GetHour();
		tmc.breakfast.eMinute = m_tabCtrl.m_tab6->m_tmBreakfast2.GetMinute();
		
		tmc.lunch.sHour = m_tabCtrl.m_tab6->m_tmLunch1.GetHour();
		tmc.lunch.sMinute = m_tabCtrl.m_tab6->m_tmLunch1.GetMinute();
		tmc.lunch.eHour = m_tabCtrl.m_tab6->m_tmLunch2.GetHour();
		tmc.lunch.eMinute = m_tabCtrl.m_tab6->m_tmLunch2.GetMinute();
		
		tmc.dinner.sHour = m_tabCtrl.m_tab6->m_tmDinner1.GetHour();
		tmc.dinner.sMinute = m_tabCtrl.m_tab6->m_tmDinner1.GetMinute();
		tmc.dinner.eHour = m_tabCtrl.m_tab6->m_tmDinner2.GetHour();
		tmc.dinner.eMinute = m_tabCtrl.m_tab6->m_tmDinner2.GetMinute();
		
		tmc.latesnack.sHour = m_tabCtrl.m_tab6->m_tmLatesnack1.GetHour();
		tmc.latesnack.sMinute = m_tabCtrl.m_tab6->m_tmLatesnack1.GetMinute();
		tmc.latesnack.eHour = m_tabCtrl.m_tab6->m_tmLatesnack2.GetHour();
		tmc.latesnack.eMinute = m_tabCtrl.m_tab6->m_tmLatesnack2.GetMinute();
		
		tmc.snack.sHour = m_tabCtrl.m_tab6->m_tmSnack1.GetHour();
		tmc.snack.sMinute = m_tabCtrl.m_tab6->m_tmSnack1.GetMinute();
		tmc.snack.eHour = m_tabCtrl.m_tab6->m_tmSnack2.GetHour();
		tmc.snack.eMinute = m_tabCtrl.m_tab6->m_tmSnack2.GetMinute();
		
		// 일제한, 월제한 임시로 최대치로 셋팅
		tmc.month_limit = 65535;
		tmc.day_limit = 255;
		
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&tmc, bh.ExtraDataLen);
		
		theApp.pSocket->SendPacket(bh, &tmc);
		
		SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
		UpdateData(FALSE);
	}
	else if(m_tabCtrl.m_tabCurrent == 6)	//Config, Voip 설정값
	{	   
		PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_VOIP_CONFIGURATION;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = cmdPara = 0x01; // Set Info
		
		BYTE	extData[MAX_SOCKET_BUFFSIZE];
		memset(extData, 0x00, sizeof(extData));
		
		m_tabCtrl.m_tab7->SaveConfiguration(extData);
		bh.Param3[1] = 0x00; 
		
// 		FILE *pFile;
// 		long lSize;
// 		size_t result;
// 		CString str;
// 		str.Format("%s%s", theApp.m_szProgramDir , INIPATH);
// 		pFile = fopen(str, "rb");
// 		if(pFile != NULL)
// 		{
// 			fseek(pFile, 0, SEEK_END);
// 			lSize = ftell(pFile);
// 			rewind(pFile);
// 			result = fread(&extData, 1, lSize, pFile);
// 			if(result == lSize)
// 			{
// 				fclose(pFile);
// 			}
// 		}
// 		
// 		bh.ExtraDataLen = lSize;

		bh.ExtraDataLen = sizeof(VOIP_PROXYINFO);
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&extData, bh.ExtraDataLen);
		theApp.pSocket->SendPacket(bh, extData);
		
// 		bh.Start = START_MARK;
// 		bh.Command = CMD_VOIP_CONFIGURATION;	//hwang: voip
// 		bh.ClientID = m_ClientID;
// 		bh.TerminalID = m_TerminalID;
// 		bh.Param3[0] = 0x01;	//Set
// 		bh.Param3[1] = 0x01;	//Department
// 		int nTotalSize = 0, idx = 0;
// 		m_tabCtrl.m_tab7->OnBtnSaveTree();
// 		memset(extData, 0x00, sizeof(extData));
// 		
// 		if(m_tabCtrl.m_tab7->pVoipdata_Department_List != NULL)
// 		{
// 			nTotalSize += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
// 			nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept);
// 			nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num);
// 			nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3);	//add by hwang : 20150609
// 			nTotalSize += (m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num * sizeof(VOIPDATA_DEPARTMENT_NODE));
// 
// 			memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->header, sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST));	idx += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
// 			memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->dept, sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept));			idx += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept);
// 			memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num, sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num));	idx += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num);
// 			memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3, sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3));	idx += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3);
// 			for(int i = 0; i < m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num; i++)
// 			{
// 				memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->node[i], sizeof(VOIPDATA_DEPARTMENT_NODE) );	
// 				idx += sizeof(VOIPDATA_DEPARTMENT_NODE);
// 			}
// 
// 	//		memcpy(&extData, m_tabCtrl.m_tab7->pVoipdata_Department_List, nTotalSize);
// 		}
// 		bh.ExtraDataLen = nTotalSize;		
// 		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
// 		bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&extData, bh.ExtraDataLen);
// 		
// 		
// 		theApp.pSocket->SendPacket(bh, extData);
		
		SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
		UpdateData(FALSE);
		
	}	
	else
	{
		int tclen = sizeof Terminal_Config;
		Terminal_Config	tc; ZeroMemory(&tc, sizeof Terminal_Config);
		
		int tx1len = sizeof Terminal_Config_Ex1;
		int tx2len = sizeof Terminal_Config_Ex2;
		int sxlen = sizeof Schedule_Config_Ex;
		Terminal_Config_Ex1	tx1; ZeroMemory(&tx1, tx1len);
		Terminal_Config_Ex2	tx2; ZeroMemory(&tx2, tx2len);
		Schedule_Config_Ex	sx; ZeroMemory(&sx, sxlen);
		
		m_tabCtrl.m_tab1->UpdateData(TRUE);
		if(	m_tabCtrl.m_tab1->m_nIDSize <= 0)
		{
			m_ctmsg.SetWindowText("");
			ChangeControlStatus(TRUE);
			return ;
		}
		SetBasicOption(tc);		
		SetExpandOption(&tx1, &sx);	
		
		PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_SEND_CONFIG_EX;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = cmdPara = 0x01; // Set Info
		bh.Param3[2] = 0x01; 
		
		if(m_tabCtrl.m_tabCurrent == 0)	// 기본옵션
		{
			memset(&tcFlag, 0xff, 1);
			memcpy(&bh.Param3[3], &tcFlag, 1); 
			memset(&tcFlagEx, 0x00, 1);
			tcFlagEx.idkey = 1;
			tcFlagEx.passback = 1;
			tcFlagEx.limitedlevel = 1;
			memcpy(&bh.Param3[4], &tcFlagEx, 1);
			bh.Param3[1] = 0x01;
		}
		else if(m_tabCtrl.m_tabCurrent == 1)	// 확장옵션
		{
			memset(&tcFlag, 0x00, 1);
			bh.Param3[1] = 0x01;
			memcpy(&bh.Param3[3], &tcFlag, 1); 
			memset(&tcFlagEx, 0x00, 1);
			tcFlagEx.work = 1;
			tcFlagEx.connect = 1;
			tcFlagEx.textprint = 1;
			
#ifdef _DEBUG
			tcFlagEx.server = 1;
			/*
			tcFlagEx.network = 1;
			tx1.ni.type =1;
			*/
#endif
			/*
			memset(&tcFlagEx, 0xff, 1);
			tcFlagEx.idkey = 0;
			tcFlagEx.passback = 0;
			tcFlagEx.limitedlevel = 0;
			*/
			memcpy(&bh.Param3[4], &tcFlagEx, 1);
		}
		else
		{
			memset(&tcFlag, 0x00, 1);
			tcFlag.sc = 1;
			memcpy(&bh.Param3[3], &tcFlag, 1); 
			memset(&tcFlagEx, 0x00, 1);
			memcpy(&bh.Param3[4], &tcFlagEx, 1);
		}
		
		bh.ExtraDataLen = tx1len + tx2len + tclen + sxlen;
		
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = 0;
		bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&tx1, tx1len);
		bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&tx2, tx2len);
		bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&tc, tclen);
		bh.ExtraCheckSum += GetExtraCheckSum((BYTE*)&sx, sxlen);
#ifdef _DEBUG
		byte a[10000]={0,};
		memcpy(a, &bh, LEN_HEADER);
		memcpy(&a[LEN_HEADER], &tx1, tx1len);
		memcpy(&a[LEN_HEADER+tx1len], &tx2, tx2len);
		memcpy(&a[LEN_HEADER+tx1len+tx2len], &tc, tclen);
		memcpy(&a[LEN_HEADER+tx1len+tx2len+tclen], &sx, sxlen);
		FILE* fp = fopen("c:\\sch_unis.bin", "wb");
		if(fp) fwrite(a, 1, LEN_HEADER+bh.ExtraDataLen,fp); fclose(fp);
#endif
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
}

void CSetTerminalDlg::OnBtOtherset() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	m_ctmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	
	ChangeControlStatus(FALSE);
	
	BYTE* pOptionData = NULL;
	PACKET_HEADER	bh; 
	ZeroMemory(&bh, LEN_HEADER);
	
	if(m_tabCtrl.m_tabCurrent == 4)	//Siren Schedule 추가 2010.06.10
	{
		int nCount = m_tabCtrl.m_tab5->m_pAlarmList->GetCount();
		
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_SEND_SIREN;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param2 = nCount;
		bh.Param3[0] = 0x01;  //설정
		bh.ExtraDataLen = nCount * sizeof(Alarm_Config);
		
		pOptionData = (BYTE*)malloc(bh.ExtraDataLen);
		SetSirenOption(m_tabCtrl.m_tab5->m_pAlarmList, pOptionData);
	}
	else if (m_tabCtrl.m_tabCurrent == 5) // 식수설정 * 2013.3.13 이재우 추가(식수 설정 다른 단말로 적용 코드 누락 되어 있었음)
	{
		
		m_tabCtrl.m_tab6->UpdateData(TRUE);
		
		Terminal_Meal_Config tmc; ZeroMemory(&tmc, sizeof(Terminal_Meal_Config));
		
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_SEND_MEALCONFIG;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = 0x01;  //설정
		bh.ExtraDataLen = sizeof(Terminal_Meal_Config);
		
		pOptionData = (BYTE*)malloc(bh.ExtraDataLen);

		tmc.breakfast.sHour = (BYTE)m_tabCtrl.m_tab6->m_tmBreakfast1.GetHour();
		tmc.breakfast.sMinute = (BYTE)m_tabCtrl.m_tab6->m_tmBreakfast1.GetMinute();
		tmc.breakfast.eHour = m_tabCtrl.m_tab6->m_tmBreakfast2.GetHour();
		tmc.breakfast.eMinute = m_tabCtrl.m_tab6->m_tmBreakfast2.GetMinute();
		
		tmc.lunch.sHour = m_tabCtrl.m_tab6->m_tmLunch1.GetHour();
		tmc.lunch.sMinute = m_tabCtrl.m_tab6->m_tmLunch1.GetMinute();
		tmc.lunch.eHour = m_tabCtrl.m_tab6->m_tmLunch2.GetHour();
		tmc.lunch.eMinute = m_tabCtrl.m_tab6->m_tmLunch2.GetMinute();
		
		tmc.dinner.sHour = m_tabCtrl.m_tab6->m_tmDinner1.GetHour();
		tmc.dinner.sMinute = m_tabCtrl.m_tab6->m_tmDinner1.GetMinute();
		tmc.dinner.eHour = m_tabCtrl.m_tab6->m_tmDinner2.GetHour();
		tmc.dinner.eMinute = m_tabCtrl.m_tab6->m_tmDinner2.GetMinute();
		
		tmc.latesnack.sHour = m_tabCtrl.m_tab6->m_tmLatesnack1.GetHour();
		tmc.latesnack.sMinute = m_tabCtrl.m_tab6->m_tmLatesnack1.GetMinute();
		tmc.latesnack.eHour = m_tabCtrl.m_tab6->m_tmLatesnack2.GetHour();
		tmc.latesnack.eMinute = m_tabCtrl.m_tab6->m_tmLatesnack2.GetMinute();
		
		tmc.snack.sHour = m_tabCtrl.m_tab6->m_tmSnack1.GetHour();
		tmc.snack.sMinute = m_tabCtrl.m_tab6->m_tmSnack1.GetMinute();
		tmc.snack.eHour = m_tabCtrl.m_tab6->m_tmSnack2.GetHour();
		tmc.snack.eMinute = m_tabCtrl.m_tab6->m_tmSnack2.GetMinute();
		
		// 일제한, 월제한 임시로 최대치로 셋팅
		tmc.month_limit = 65535;
		tmc.day_limit = 255;
		
		bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
		bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&tmc, bh.ExtraDataLen);

		memcpy(pOptionData, &tmc, bh.ExtraDataLen);
		//theApp.pSocket->SendPacket(bh, &tmc);
		//SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
		//UpdateData(FALSE);
	}   

	/*
   else if(m_tabCtrl.m_tabCurrent == 6)
   {
	   bh.Start = START_MARK;
	   bh.Command = cmdType = CMD_VOIP_CONFIGURATION;
	   bh.ClientID = m_ClientID;
	   bh.TerminalID = m_TerminalID;
	   bh.Param3[0] = cmdPara = 0x01; // Set Info
	   
	   if(m_tabCtrl.m_tab7->m_ctl_RdConfiguration.GetCheck())
	   {
		   bh.Param3[1] = 0x00; 	   
	   }
	   else
	   {
		   bh.Param3[1] = 0x01;
		   int nTotalSize = 0;
		   m_tabCtrl.m_tab7->OnBtnSaveTree();
		   nTotalSize += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
		   nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept);
		   nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num);
		   nTotalSize += (m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num * sizeof(VOIPDATA_DEPARTMENT_NODE));

		   bh.ExtraDataLen = nTotalSize;
		   pOptionData = (BYTE*)malloc(bh.ExtraDataLen);
		   memcpy(pOptionData, m_tabCtrl.m_tab7->pVoipdata_Department_List, nTotalSize);   
	   }
   }
   */
	else
	{
		int tclen = sizeof Terminal_Config;
		Terminal_Config	tc; ZeroMemory(&tc, sizeof Terminal_Config);
		
		int tx1len = sizeof Terminal_Config_Ex1;
		int tx2len = sizeof Terminal_Config_Ex2;
		int sxlen = sizeof Schedule_Config_Ex;
		Terminal_Config_Ex1	tx1; ZeroMemory(&tx1, tx1len);
		Terminal_Config_Ex2	tx2; ZeroMemory(&tx2, tx2len);
		Schedule_Config_Ex	sx; ZeroMemory(&sx, sxlen);
		
		SetBasicOption(tc);		
		SetExpandOption(&tx1, &sx);	
		
		bh.Start = START_MARK;
		bh.Command = cmdType = CMD_SEND_CONFIG_EX;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = cmdPara = 0x01; // Set Info
		bh.Param3[2] = 0x01; 
		
		if(m_tabCtrl.m_tabCurrent == 0)	// 기본옵션
		{
			memset(&tcFlag, 0xff, 1);
			memcpy(&bh.Param3[3], &tcFlag, 1); 
			memset(&tcFlagEx, 0x00, 1);
			tcFlagEx.idkey = 1;
			tcFlagEx.passback = 1;
			tcFlagEx.limitedlevel = 1;
			memcpy(&bh.Param3[4], &tcFlagEx, 1);
			bh.Param3[1] = 0x01;
		}
		else if(m_tabCtrl.m_tabCurrent == 1)	// 확장옵션
		{
			memset(&tcFlag, 0x00, 1);
			bh.Param3[1] = 0x01;
			memcpy(&bh.Param3[3], &tcFlag, 1); 
			//		memset(&tcFlagEx, 0xff, 1);
			//		tcFlagEx.idkey = 0;
			//		tcFlagEx.passback = 0;
			//		tcFlagEx.limitedlevel = 0;
			//		tcFlagEx.network = 0;
			//		tcFlagEx.server = 0;
			memset(&tcFlagEx, 0x00, 1);
			tcFlagEx.connect = 1;
			tcFlagEx.work = 1;
			tcFlagEx.textprint = 1;
#ifdef _DEBUG
			tcFlagEx.server = 1;
#endif
			memcpy(&bh.Param3[4], &tcFlagEx, 1);
		}
		else
		{
			memset(&tcFlag, 0x00, 1);
			tcFlag.sc = 1;
			memcpy(&bh.Param3[3], &tcFlag, 1); 
			memset(&tcFlagEx, 0x00, 1);
			memcpy(&bh.Param3[4], &tcFlagEx, 1);
		}
		
		bh.ExtraDataLen = tx1len + tx2len + tclen + sxlen;
		
		pOptionData = (BYTE*)malloc(bh.ExtraDataLen);
		memcpy(pOptionData, &tx1, tx1len);
		memcpy(&pOptionData[tx1len], &tx2, tx2len);
		memcpy(&pOptionData[tx1len+tx2len], &tc, tclen);
		memcpy(&pOptionData[tx1len+tx2len+tclen], &sx, sxlen);
	}
	
    CSyncTerminalDlg dlg;
	dlg.m_pHeader = &bh;
	dlg.m_pExtraData = pOptionData;
	dlg.m_SendType = cmdType;
	dlg.DoModal();

	m_ctmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	
	free(pOptionData);
	
	ChangeControlStatus(TRUE);
	
	UpdateData(FALSE);
}

void CSetTerminalDlg::OnBtClose() 
{
	CDialog::OnCancel();
}


void CSetTerminalDlg::SetColorButton()
{
	VERIFY(m_btnGet.Attach(IDC_BT_GET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnSet.Attach(IDC_BT_SET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnOtherSet.Attach(IDC_BT_OTHERSET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CSetTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
/*
if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
pDC->SetBkMode(TRANSPARENT);
return theApp.dlgBkBrush;
} 
	*/
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetTerminalDlg::OnSelchangeCbTerminal() 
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


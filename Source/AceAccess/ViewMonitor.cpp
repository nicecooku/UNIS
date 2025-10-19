// ViewMonitor.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PreDef.h"
#include "ViewMonitor.h"
#include "MainFrm.h"
#include "SetTerminalDlg.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "ViewTerminal.h"
#include "ViewBlacklist.h"
#include "ViewMapImage.h"
#include "ping.h"
#include "MapFunc.h"
#include "ACUDetailStatusDlg.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

// 단말기Ping 체크주기


#include "ViewCCTVLive.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

//char g_ReaderType[24][21] = {"cpmaster", "vsr20DSC", "vsr20DRF", "acf100", "ac1000", "ac2100", "ac4000", "ac5000", "ac6000", "sr100", "readerEnd", "ENDTYPE"};

/////////////////////////////////////////////////////////////////////////////
// CViewMonitor

UINT PingTestThreadProc(LPVOID lpParam)
{
	CViewMonitor *pView = (CViewMonitor *)lpParam;
	if(pView)
	{
		while(1)
		{
			for(int i = 0; i < pView->m_lcterminal.GetItemCount(); i ++)
			{
				CString strTerminal;
				strTerminal = pView->m_lcterminal.GetItemText(i, TSL_TERMINAL);
				CString strIP;
				strIP = pView->m_lcterminal.GetItemText(i, TSL_IP);
				CPing ping;
				ping.Ping(1, strIP, pView->m_hWnd, atoi(strTerminal));	
			}

			Sleep(PING_NETWORK);
		}
	}

	return 0;
}

IMPLEMENT_DYNCREATE(CViewMonitor, CFormView)

void CViewMonitor::RefreshControls()
{
	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_REALTIME_MONITORING))
		.SetFontSize(16).SetFontBold(true);
	// Text 변경
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_ST_CLIENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_CLIENTSTATUS));
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TERMINALSTATUS));
	GetDlgItem(IDC_ST_RESULT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_ACCESSLOGSTATUS));
	GetDlgItem(IDC_ST_EVENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_EVENTLIST));
}

CViewMonitor::CViewMonitor()
	: CFormView(CViewMonitor::IDD)
{
	//{{AFX_DATA_INIT(CViewMonitor)
	//}}AFX_DATA_INIT
	m_pWndStatusBar = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	
	after_initial = 0;
	m_nPopup = 0;
	bAlarmStatus = false;
}

CViewMonitor::~CViewMonitor()
{
	if(m_pACUStatusDlg) 
	{
		SAFE_DELETE(m_pACUStatusDlg);
	}
	m_pPopupTerminal.RemoveAll();
}

void CViewMonitor::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewMonitor)
	DDX_Control(pDX, IDC_LC_EVENT, m_lcevent);
	DDX_Control(pDX, IDC_ST_RESULT, m_ctl_StResult);
	DDX_Control(pDX, IDC_ST_TERMINAL, m_ctl_StTerminal);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_LC_CLIENT, m_lcclient);
	DDX_Control(pDX, IDC_LC_TERMINAL, m_lcterminal);
	DDX_Control(pDX, IDC_LC_RESULT, m_lcresult);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewMonitor, CFormView)
	//{{AFX_MSG_MAP(CViewMonitor)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_SIZE()
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_MESSAGE(UM_PICTURE_WINDOW_CLOSED, OnPictureWindowClosed)
	ON_MESSAGE(UM_ALARM_WINDOW_CLOSED, OnAlarmWindowClosed)
	ON_MESSAGE(UM_PEOPLE_WINDOW_CLOSED, OnPeopleWindowClosed)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_RESULT, OnDblclkLcResult)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_RESULT, OnItemchangedLcResult)
	ON_NOTIFY(NM_CLICK, IDC_LC_RESULT, OnClickLcResult)
	ON_NOTIFY(NM_RCLICK, IDC_LC_TERMINAL, OnRclickLcTerminal)
	ON_COMMAND(IDM_OPEN, OnMenuOpenTerminal)
	ON_COMMAND(IDM_DOOR_UNLOCK, OnMenuDoorUnlock)
	ON_COMMAND(IDM_DOOR_LOCK, OnMenuDoorLock)
	ON_WM_TIMER()
	ON_NOTIFY(NM_DBLCLK, IDC_LC_TERMINAL, OnDblclkLcTerminal)
	ON_COMMAND(IDM_OPEN_DOOR1, OnOpenACUDoor1)
	ON_COMMAND(IDM_OPEN_DOOR2, OnOpenACUDoor2)
	ON_COMMAND(IDM_OPEN_DOOR3, OnOpenACUDoor3)
	ON_COMMAND(IDM_OPEN_DOOR4, OnOpenACUDoor4)
	ON_COMMAND(IDM_DOOR1_UNLOCK, OnOUnlockACUDoor1)
	ON_COMMAND(IDM_DOOR2_UNLOCK, OnOUnlockACUDoor2)
	ON_COMMAND(IDM_DOOR3_UNLOCK, OnOUnlockACUDoor3)
	ON_COMMAND(IDM_DOOR4_UNLOCK, OnOUnlockACUDoor4)
	ON_COMMAND(IDM_DOOR1_LOCK, OnOLockACUDoor1)
	ON_COMMAND(IDM_DOOR2_LOCK, OnOLockACUDoor2)
	ON_COMMAND(IDM_DOOR3_LOCK, OnOLockACUDoor3)
	ON_COMMAND(IDM_DOOR4_LOCK, OnOLockACUDoor4)
	ON_COMMAND(IDM_DOOR1_DISARM, OnDisarmACUDoor1)
	ON_COMMAND(IDM_DOOR2_DISARM, OnDisarmACUDoor2)
	ON_COMMAND(IDM_DOOR3_DISARM, OnDisarmACUDoor3)
	ON_COMMAND(IDM_DOOR4_DISARM, OnDisarmACUDoor4)
	ON_COMMAND(IDM_DOOR1_ARM, OnArmACUDoor1)
	ON_COMMAND(IDM_DOOR2_ARM, OnArmACUDoor2)
	ON_COMMAND(IDM_DOOR3_ARM, OnArmACUDoor3)
	ON_COMMAND(IDM_DOOR4_ARM, OnArmACUDoor4)
	ON_COMMAND(IDM_ACU_STATUS, OnAcuDetailStatus)
	ON_MESSAGE(UM_ACUSTATUS_WINDOW_CLOSED, OnACUStatusWindowClosed)
	//}}AFX_MSG_MAP

	ON_MESSAGE(1025, OnPingResult)

END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewMonitor diagnostics

#ifdef _DEBUG
void CViewMonitor::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewMonitor::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewMonitor message handlers

void CViewMonitor::ResetColumn_Client()
{
	m_lcclient.SetColumnWidth(0, 70);
	m_lcclient.SetColumnWidth(1, 120);
	m_lcclient.SetColumnWidth(2, 130);
	m_lcclient.SetColumnWidth(3, 200);
}


void CViewMonitor::ResetColumn_Terminal()
{
	m_lcterminal.SetColumnWidth(TSL_ICON, 22);
	m_lcterminal.SetColumnWidth(TSL_TRAFFIC, 68);
	m_lcterminal.SetColumnWidth(TSL_TERMINAL, 140);
	m_lcterminal.SetColumnWidth(TSL_STATUS, 90);
	m_lcterminal.SetColumnWidth(TSL_IP, 100);
	m_lcterminal.SetColumnWidth(TSL_MACADDR, 100);
	m_lcterminal.SetColumnWidth(TSL_VERSION, 130);
}

void CViewMonitor::ResetColumn_Result()
{
	m_lcresult.SetColumnWidth(MNT_TIME, 140);
	m_lcresult.SetColumnWidth(MNT_TERMINAL, 85);
	m_lcresult.SetColumnWidth(MNT_USERID, 70);
	m_lcresult.SetColumnWidth(MNT_USERNAME, 100);
	m_lcresult.SetColumnWidth(MNT_UNIQUE, 85);
	m_lcresult.SetColumnWidth(MNT_GROUP, 100);
	m_lcresult.SetColumnWidth(MNT_CLASS, 70);
	m_lcresult.SetColumnWidth(MNT_MODE, 70);
	m_lcresult.SetColumnWidth(MNT_TYPE, 80);
	m_lcresult.SetColumnWidth(MNT_RESULT, 100);
	m_lcresult.SetColumnWidth(MNT_REMARK, 110);
	m_lcresult.SetColumnWidth(MNT_OVERCOUNT, 100);

}

void CViewMonitor::ResetColumn_Event()
{
	m_lcevent.SetColumnWidth(EVL_TIME, 140);
	m_lcevent.SetColumnWidth(EVL_TERMINALID, 90);
	m_lcevent.SetColumnWidth(EVL_TERMINALNAME, 110);
//	m_lcevent.SetColumnWidth(3, 90);
//	m_lcevent.SetColumnWidth(4, 110);
	m_lcevent.SetColumnWidth(EVL_CLASS, 130);
	m_lcevent.SetColumnWidth(EVL_EVENT, 150);
	m_lcevent.SetColumnWidth(EVL_QUALIFIER, 70);
	m_lcevent.SetColumnWidth(EVL_ACCOUNT, 70);
	m_lcevent.SetColumnWidth(EVL_PARTITION, 60);
	m_lcevent.SetColumnWidth(EVL_TARGETID, 60);
	m_lcevent.SetColumnWidth(EVL_REMARK, 150);
}

void CViewMonitor::OnBtResetColumn()
{
	ResetColumn_Client();
	ResetColumn_Terminal();
	ResetColumn_Result();
	ResetColumn_Event();
}

void CViewMonitor::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	RefreshControls();

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	if(!sc.monitorClient)
	{
		GetDlgItem(IDC_ST_CLIENT)->ShowWindow(SW_HIDE);
		m_lcclient.ShowWindow(SW_HIDE);
	}
	if(!sc.monitorTerminal)
	{
		GetDlgItem(IDC_ST_TERMINAL)->ShowWindow(SW_HIDE);
		m_lcterminal.ShowWindow(SW_HIDE);
	}
	
	m_lcclient.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcclient.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CLIENTID), LVCFMT_LEFT);
	m_lcclient.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ADMINID), LVCFMT_LEFT);
	m_lcclient.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_CENTER);
	m_lcclient.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_VERSION), LVCFMT_CENTER);

	m_lcterminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_SUBITEMIMAGES);

	m_lcterminal.InsertColumn(TSL_ICON, "", LVCFMT_LEFT);
	m_lcterminal.InsertColumn(TSL_TRAFFIC, theApp.multiLang->GetTextItem(TDS_SPEED), LVCFMT_LEFT);
	m_lcterminal.InsertColumn(TSL_TERMINAL, theApp.multiLang->GetTextItem(TDS_TERMINALNAME), LVCFMT_LEFT);
	m_lcterminal.InsertColumn(TSL_STATUS, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER);
	m_lcterminal.InsertColumn(TSL_IP, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_CENTER);
	m_lcterminal.InsertColumn(TSL_MACADDR, theApp.multiLang->GetTextItem(TDS_MACADDR), LVCFMT_CENTER);
	m_lcterminal.InsertColumn(TSL_VERSION, theApp.multiLang->GetTextItem(TDS_VERSION), LVCFMT_CENTER);

	/*
	for(int i = 0; i < MAX_ACU_DOOR; i ++)
	{
		CString strDoor; strDoor.Format("%s %d", theApp.multiLang->GetTextItem(TDS_DOOR), i+1);
		m_lcterminal.InsertColumn(4+i, strDoor, LVCFMT_CENTER);
	}
	*/

	m_lcresult.m_szListName = "Monitor Result";
	m_lcresult.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lcresult.InsertColumn(MNT_TIME, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_LEFT);

	m_lcresult.InsertColumn(MNT_TERMINAL, theApp.multiLang->GetTextItem(TDS_TERMINAL), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_USERID, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_USERNAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_UNIQUE, theApp.multiLang->GetTextItem(TDC_UNIQUE_NUMBER), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_GROUP, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_MODE, theApp.multiLang->GetTextItem(TDS_MODE), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_TYPE, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_RESULT, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);

	m_lcevent.m_szListName = "Monitor Event";
	m_lcevent.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lcevent.InsertColumn(EVL_TIME, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_LEFT);
	m_lcevent.InsertColumn(EVL_TERMINALID, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_TERMINALNAME, theApp.multiLang->GetTextItem(TDS_TERMINALNAME), LVCFMT_CENTER);
//	m_lcevent.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_MAPCODE), LVCFMT_CENTER);
//	m_lcevent.InsertColumn(4, theApp.multiLang->GetTextItem(TDC_MAPNAME), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_PARTITION, theApp.multiLang->GetTextItem(TDS_PARTITION), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_ACCOUNT, theApp.multiLang->GetTextItem(TDS_EXCONTROL_ACCOUNT), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_EVENT, theApp.multiLang->GetTextItem(TDC_EVENT), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_QUALIFIER, theApp.multiLang->GetTextItem(TDS_QUALIFIER), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_TARGETID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_REMARK, theApp.multiLang->GetTextItem(TDC_REMARK), LVCFMT_CENTER);
	m_lcresult.InsertColumn(MNT_REMARK, theApp.multiLang->GetTextItem(TDC_EXTERNAL_DEVICE), LVCFMT_CENTER);

	m_lcresult.InsertColumn(MNT_OVERCOUNT, theApp.multiLang->GetTextItem(TDC_OVERCOUNT), LVCFMT_CENTER);


	// 줄 간격 조정
	CImageList m_image1;
	m_image1.Create(1,16,ILC_COLORDDB,1,0); 
	m_lcclient.SetImageList(&m_image1,LVSIL_SMALL); 

	if ( m_ImageList.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 20) 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_DISCONNECT)) != -1 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_CONNECT)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_TLOCK)) != -1 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_SHUTDOWN)) != -1 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_OPEN)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_CLOSE)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_UNLOCK)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_NOTCLOSE)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_DOORPICK)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_LOCKERROR)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_COVER)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_CHECK)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_FIRE)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_PANIC)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_CRISIS)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_NONE)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_1)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_2)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_3)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_4)) != -1)		
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lcterminal.SetImageList(&m_ImageList, LVSIL_SMALL);
	}

	if ( m_ImageList2.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 2) 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_TNL_NOCAMERA)) != -1 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_TNL_CAMERA)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lcresult.SetImageList(&m_ImageList2, LVSIL_SMALL);
	}
	
	if ( m_ImageList3.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 27) 
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_UNKNOWN)) != -1 
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_TERMINAL)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_DOOR)) != -1 
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_USER_CTRL)) != -1 
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_MEDICAL)) != -1 
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_FIRE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PANIC)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_BURGLAR)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_GENERAL)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_NONBURGLARY)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_FIRE_SUPER)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SYSTEM_TROUBLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SOUNDER_TROUBLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PERIPHERAL_TROUBLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_COMM_TROUBLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PROTECTION_TROUBLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SENSOR_TROUBLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_OPEN_CLOSE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_REMOTE_ACCESS)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_ACCESS_CONTROL)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SYSTEM_DISABLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SOUNDER_DISABLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PERIPHERAL_DISABLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_COMM_DISABLE)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_BYPASS)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_TEST_MISC)) != -1
		&& m_ImageList3.Add(AfxGetApp()->LoadIcon(IDI_ALARM_TEST_MISC)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lcevent.SetImageList(&m_ImageList3, LVSIL_SMALL);
	}

	if ( m_ImageList4.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 1) 
		&& m_ImageList4.Add(AfxGetApp()->LoadIcon(IDI_ALARM_USER_CTRL)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lcclient.SetImageList(&m_ImageList4, LVSIL_SMALL);
	}
	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	if(!LoadListColumnWidth(m_lcclient, "Monitor Client")) ResetColumn_Client();
	if(!LoadListColumnWidth(m_lcterminal, "Monitor Terminal")) ResetColumn_Terminal();
	if(!LoadListColumnWidth(m_lcresult, "Monitor Result")) ResetColumn_Result();
	if(!LoadListColumnWidth(m_lcresult, "Monitor Event")) ResetColumn_Event();


//	LoadRecentEvent();
	// Row의 간격을 넓이기 위해 사용
	/*
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lcresult.SetImageList(&m_image,LVSIL_SMALL); 
	*/

	CRect rc;
	GetDlgItem(IDC_LEFT_HORIZON)->GetWindowRect(&rc);
	ScreenToClient(&rc);	
	m_splitterLeft.Create(WS_CHILD | WS_VISIBLE, rc, this, IDC_LEFT_HORIZON);

	GetDlgItem(IDC_CENTER_VERTICAL)->GetWindowRect(&rc);
	ScreenToClient(&rc);
	m_splitterCenter.Create(WS_CHILD | WS_VISIBLE, rc, this, IDC_CENTER_VERTICAL);
	
	GetDlgItem(IDC_RIGHT_HORIZON)->GetWindowRect(&rc);
	ScreenToClient(&rc);
	m_splitterRight.Create(WS_CHILD | WS_VISIBLE, rc, this, IDC_RIGHT_HORIZON);


	after_initial = 1;

	for(int i=0; i<MAX_POPUP; i++)
	{
		m_pPictureDlg[i] = NULL;
	}

	for(i=0; i<MAX_POPUP; i++)
	{
		m_pAlarmDlg[i] = NULL;
	}

	m_pACUStatusDlg = NULL;

	m_pPingThd = AfxBeginThread((AFX_THREADPROC)PingTestThreadProc, this, THREAD_PRIORITY_LOWEST/*THREAD_PRIORITY_HIGHEST*/);		
}

void CViewMonitor::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);

	SaveListColumnWidth(m_lcclient, "Monitor Client");
	SaveListColumnWidth(m_lcterminal, "Monitor Terminal");
	SaveListColumnWidth(m_lcresult, "Monitor Result");

	TerminateThread(m_pPingThd->m_hThread, 0);
	CFormView::OnDestroy();
}

// 필수 항목 : type, clientID
// 옵션 항목(값은 무시) : logonID(-1), logonName(NULL), strIP(NULL), strVer(NULL)
void CViewMonitor::SetClientStatus(BYTE jobType, int clientID, long logonID, LPCSTR logonName, LPCSTR strIP,  LPCSTR strVer)
{
	int		nItem;
	char	strId[10];

	sprintf(strId, Val2Str(clientID, 4));
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_PARTIAL;
	lvfi.psz = strId;
	nItem = m_lcclient.FindItem(&lvfi);

	CString strStatus;
	CString temp;

	switch (jobType)
	{
	case CLIENT_STATUS: // Setting(Logon or List 접수)
		if(nItem < 0) // 접속 없음 ==> 접속 추가
		{
			m_lcclient.InsertItem(0, strId);
			temp.Format("%s : %s", Val2Str(logonID, sc.uidCipher), logonName);
			if(logonID >= 0)m_lcclient.SetItemText(0, 1, temp);
			if(strIP) m_lcclient.SetItemText(0, 2, strIP);
			if(strVer) m_lcclient.SetItemText(0, 3, strVer);
			m_lcclient.SetItem(0, 0, LVIF_IMAGE, NULL, 0, INDEXTOSTATEIMAGEMASK(0), LVIS_STATEIMAGEMASK, 0);
			m_lcclient.SortTextItems(0, TRUE);
			
		}
		else // 이미 접속중임 ==> 내용 재 셋팅
		{
			temp.Format("%s : %s", Val2Str(logonID, sc.uidCipher), logonName);
			if(logonID >= 0) m_lcclient.SetItemText(nItem, 1, temp);
			if(strIP) m_lcclient.SetItemText(nItem, 2, strIP);
			if(strVer) m_lcclient.SetItemText(nItem, 3, strVer);
			m_lcclient.SetItem(nItem, 0, LVIF_IMAGE, NULL, 0, INDEXTOSTATEIMAGEMASK(0), LVIS_STATEIMAGEMASK, 0);
		}
		break;
	case CLIENT_DELETE: // Client Log OFF
		if(nItem < 0) return; // 접속 없음 ==> 통과
		m_lcclient.DeleteItem(nItem); // 삭제
		//Beep(300, 1000);
		break;
	}
}

bool CViewMonitor::ModifySignalForACU(long tid, UINT state, long logClass, long logDetail)
{
	bool fAlarm = true;
	ACU_STATE	as; memset(&as, 0, sizeof(ACU_STATE));
	as.state = state;

	int		nItem;
	char	strId[10];
	CString	strTerminalName; strTerminalName = _T("");

	strcpy(strId, Val2Str(tid, sc.tidCipher));
#if 1	//hwang: 20151116
	nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_WRAP);
#else
	nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_PARTIAL);
#endif
	if(nItem < 0) return false; // 해당 단말기 없음

	// 우선 순위별로 텍스트 및 아이콘 표시
	long	nMode = LED_MODE_CONNECT;
	CString	strState;


	if(nItem < 0 || nMode < 0) return false;

	// 단말기 리스트에는 연결 또는 단절만 표시한다.
	m_lcterminal.SetItem(nItem, TSL_ICON, LVIF_IMAGE, NULL, nMode, INDEXTOSTATEIMAGEMASK(nMode), LVIS_STATEIMAGEMASK, 0);

	return fAlarm;
}

bool CViewMonitor::ModifySignal(long tid, UINT state)
{
	bool fAlarm = false;
	TERMINAL_STATE	ts; memset(&ts, 0, sizeof(TERMINAL_STATE));
	ts.state = state;

	int		nItem;
	char	strId[10];
	CString	strTerminalName; strTerminalName = _T("");

	strcpy(strId, Val2Str(tid, sc.tidCipher));
	
#if 1	//hwang: 20151116
	nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_WRAP);
#else
	nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_PARTIAL);
#endif
	if(nItem < 0) return false; // 해당 단말기 없음

	
	// 우선 순위별로 텍스트 및 아이콘 표시
	long	nMode = -1;
	CString	strState;
	if(ts.each.conn == 0) // 단절
	{
		nMode = LED_MODE_DISCONNECT;
		strState = theApp.multiLang->GetTextItem(TDS_DISCONNECT);
	}
	else if(ts.each.fire == 1) // 화재
	{
		nMode = LED_MODE_FIRE;
		strState = theApp.multiLang->GetTextItem(TDC_FIRE);
	}
	else if(ts.each.panic == 1) // 패닉
	{
		nMode = LED_MODE_PANIC;
		strState = theApp.multiLang->GetTextItem(TDC_PANIC);
	}
	else if(ts.each.crisis == 1) // 비상
	{
		nMode = LED_MODE_CRISIS;
		strState = theApp.multiLang->GetTextItem(TDC_CRISIS);
	}
	else if(ts.each.door == 3) // 침입
	{
		if(sc.almDoorPick == 1) //알람처리
		{
			fAlarm  = true;
			nMode = LED_MODE_DOORPICK;
			strState = theApp.multiLang->GetTextItem(TDC_DOOR_PICK);
		}
		else // 알람 미처리 ==> 단순 문열림
		{
			fAlarm  = false;
			nMode = LED_MODE_OPEN;
			strState = theApp.multiLang->GetTextItem(TDS_OPEN);
		}
	}
	else if(ts.each.cover == 1 && sc.almCoverOpen == 1 ) // 커버열림
	{
		fAlarm  = true;
		nMode = LED_MODE_COVER;
		strState = theApp.multiLang->GetTextItem(TDS_MARK_COVER);
	}
	else if(ts.each.door == 4) // 방치
	{
		if(sc.almNotClose == 1) //알람처리
		{
			fAlarm  = true;
			nMode = LED_MODE_NOTCLOSE;
			strState = theApp.multiLang->GetTextItem(TDC_NOT_CLOSE);
		}
		else // 알람 미처리 ==> 단순 문열림
		{
			fAlarm  = false;
			nMode = LED_MODE_OPEN;
			strState = theApp.multiLang->GetTextItem(TDS_OPEN);
		}
	}
	else if(ts.each.dlock == 1 && sc.almLockError == 1) // 락 고장
	{
		fAlarm  = true;
		nMode = LED_MODE_LOCKERROR;
		strState = theApp.multiLang->GetTextItem(TDC_LOCK_ERROR);
	}
	else if(ts.each.tlock == 1) // 단말 잠김
	{
		nMode = LED_MODE_TLOCK;
		strState = theApp.multiLang->GetTextItem(TDS_LOCKED);
	}
	else if(ts.each.tlock == 2) // 단말 폐쇄
	{
		nMode = LED_MODE_SHUTDOWN;
		strState = theApp.multiLang->GetTextItem(TDC_SHUTDOWN);
	}
	else if(ts.each.extnal1 == 1) // 외부 접점 1
	{
		nMode = LED_MODE_CHECK;
		strState = theApp.multiLang->GetTextItem(TDC_EXTNAL_SIGN);
	}
	else if(ts.each.extnal2 == 1) // 외부 접점 2
	{
		nMode = LED_MODE_CHECK;
		strState = theApp.multiLang->GetTextItem(TDC_EXTNAL_SIGN);
	}
	else if(ts.each.extnal3 == 1) // 외부 접점 3
	{
		nMode = LED_MODE_CHECK;
		strState = theApp.multiLang->GetTextItem(TDC_EXTNAL_SIGN);
	}
	else if(ts.each.extnal4 == 1) // 외부 접점 4
	{
		nMode = LED_MODE_CHECK;
		strState = theApp.multiLang->GetTextItem(TDC_EXTNAL_SIGN);
	}
	else if(ts.each.door == 1) // 열림
	{
		nMode = LED_MODE_OPEN;
		strState = theApp.multiLang->GetTextItem(TDS_OPEN);
	}
	else if(ts.each.door == 0) // 닫힘 시정/해정 표시
	{
		strState = theApp.multiLang->GetTextItem(TDS_CLOSE);
		if(ts.each.dopt == 0)
		{
			nMode = LED_MODE_CLOSE;
		}
		else
		{
			nMode = LED_MODE_UNLOCK;
		}
	}
	else if(ts.each.door == 2) // 미체크시 ==> 해정시 표시, 시정시는 연결
	{
		strState = theApp.multiLang->GetTextItem(TDS_CONNECT);
		if(ts.each.dopt == 0)
		{
			nMode = LED_MODE_CONNECT;
		}
		else
		{
			nMode = LED_MODE_UNLOCK;
		}
	}
	else // 연결
	{
		nMode = LED_MODE_CONNECT;
		strState = theApp.multiLang->GetTextItem(TDS_CONNECT);
	}

	char TerminalID[SIZE_TERMINALIDSTR];
	char tFormat[100];
	sprintf(tFormat, "%%0%dd", sc.tidCipher);
	sprintf(TerminalID, tFormat, tid);
	int ntItem = ((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist.FindItemWithColumnID(1, TerminalID);
	if(ntItem >= 0)
	{
		int type = ((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist.GetItemData(ntItem);
		
		if(type == TERMINAL_TYPE_MCP040 && nMode != LED_MODE_DISCONNECT && nMode != LED_MODE_COVER)
		{
			nMode = LED_MODE_CONNECT;
			strState = theApp.multiLang->GetTextItem(TDS_CONNECT);
		}
	}

	SingControl(nItem, nMode, tid);
	m_lcterminal.SetItemText(nItem, TSL_STATUS, strState);
	if(strState == theApp.multiLang->GetTextItem(TDS_DISCONNECT))
	{
		KillTimer(tid*1000);
		m_lcterminal.SetItem(nItem, 1, LVIF_IMAGE | LVIF_TEXT, "", 15, NULL, LVIS_STATEIMAGEMASK, 0);
	}

	// E-Map으로 아이콘 상태 전송
	if(theApp.pChildView[VIEW_MAPIMAGE] != NULL)
		((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SetMapSignal(tid, nMode);

	return fAlarm;
}

bool CViewMonitor::IsGateNewVersion(char *id)
{
	int nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, id, LVFI_PARTIAL);
	if(nItem < 0) return(false);

	char ver[5]={0,};
	m_lcterminal.GetItemText(nItem, TSL_VERSION, ver, sizeof(ver));
	
	if(strcmp(ver, "2.10") > 0)
		return(true);
	else
		return(false);
}

bool CViewMonitor::IsGateConnection(char *id)
{
	int nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, id, LVFI_PARTIAL);
	if(nItem < 0) return(false);

	if(m_lcterminal.GetItemText(nItem, TSL_STATUS) == theApp.multiLang->GetTextItem(TDS_DISCONNECT))
		return(false);
	else
		return(true);
}

void CViewMonitor::SingControl(long nItem, int nMode, long tid)
{
	if(nItem < 0 || nMode < 0) return;
	m_lcterminal.SetItem(nItem, TSL_ICON, LVIF_IMAGE, NULL, nMode, INDEXTOSTATEIMAGEMASK(nMode), LVIS_STATEIMAGEMASK, 0);
}

HBRUSH CViewMonitor::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewMonitor::SortPopupWindow()
{
	for(int i=sc.maxpopup-1; i>=0; i--)
	{
		if(m_pPictureDlg[i] != NULL) 
		{
			if(i == sc.maxpopup-1)
			{
				// 마지막 오브젝트는 포지션을 저장후 삭제한다.
				m_pPictureDlg[i]->SavePosition();
				m_pPictureDlg[i]->DestroyWindow();
				delete m_pPictureDlg[i];
				m_pPictureDlg[i] = NULL;
				continue;
			}
			else
			{
				m_pPictureDlg[i]->SavePosition();
				m_pPictureDlg[i]->m_Index++;
				m_pPictureDlg[i]->DisplayWindow();
				m_pPictureDlg[i+1] = m_pPictureDlg[i];
				m_pPictureDlg[i] = NULL;
			}
		}
	}
}

void CViewMonitor::SortAlarmPopupWindow()
{
	for(int i=sc.almPopupMax-1; i>=0; i--)
	{
		if(m_pAlarmDlg[i] != NULL) 
		{
			if(i == sc.almPopupMax-1)
			{
				//m_pAlarmDlg[i]->SavePosition();
				m_pAlarmDlg[i]->DestroyWindow();
				delete m_pAlarmDlg[i];
				m_pAlarmDlg[i] = NULL;
				continue;
			}
			else
			{
				//m_pAlarmDlg[i]->SavePosition();
				m_pAlarmDlg[i]->m_Index++;
				m_pAlarmDlg[i]->DisplayWindow();
				m_pAlarmDlg[i+1] = m_pAlarmDlg[i];
				m_pAlarmDlg[i] = NULL;
			}
		}
	}
}

void CViewMonitor::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	if(after_initial)
	{
		int baseleft = 150;
		CRect rcClient, rcControl;
		GetClientRect(&rcClient);

		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, rcClient.right - rcClient.left, rcControl.bottom - rcControl.top);

		if(sc.monitorClient && !sc.monitorTerminal)  // Client 만 있음
		{
			m_lcclient.MoveWindow(0, 60, sc.monitorWidth + baseleft + 10, rcClient.Height() - 60);
			GetDlgItem(IDC_ST_CLIENT)->MoveWindow(0, 60-15, sc.monitorWidth, 15);

			m_splitterLeft.ShowWindow(SW_HIDE);
		}
		else if(!sc.monitorClient && sc.monitorTerminal) // Terminal 만 있음
		{
			m_lcterminal.MoveWindow(0, 60, sc.monitorWidth + baseleft + 10, rcClient.Height() - 60);
			m_ctl_StTerminal.MoveWindow(0, 60 - 15, sc.monitorWidth, 15);

			m_splitterLeft.ShowWindow(SW_HIDE);
		}
		else if(!sc.monitorClient && !sc.monitorTerminal)
		{
			m_splitterLeft.ShowWindow(SW_HIDE);	
		}
		else												//둘다 있음
		{
			m_lcclient.GetWindowRect(&rcControl);
			m_lcclient.MoveWindow(0, 60, sc.monitorWidth + baseleft + 10,  (rcClient.Height() - 60)/3);
			GetDlgItem(IDC_ST_CLIENT)->MoveWindow(0, 60 - 15, 100/*sc.monitorWidth*/, 15);			

			m_lcterminal.MoveWindow(0, 60 + (rcClient.Height() - 60)/3 + 45,sc.monitorWidth + baseleft + 10, rcClient.Height() - rcControl.Height() - 105);
			GetDlgItem(IDC_ST_TERMINAL)->MoveWindow(0, 60 + (rcClient.Height() - 60 - 10)/3 + 30,100/*sc.monitorWidth*/,15);

			//좌측 가로 분할바
			ScreenToClient(&rcControl);			
			m_splitterLeft.MoveWindow(0, 60 + (rcClient.Height() - 60)/3, sc.monitorWidth + baseleft + 10, 6);			
			m_splitterLeft.SetRange( ((rcClient.Height() - 60 - 10)/3 + 10) - (rcControl.top) , 300, 60 + (rcClient.Height() - 60 - 10)/3 + 10);			
		}

		if(sc.monitorClient || sc.monitorTerminal) // 둘중 하나라도 있으면
		{
			//인증기록
			m_lcresult.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_lcresult.MoveWindow(sc.monitorWidth + baseleft + 16, rcControl.top, rcClient.Width()-(sc.monitorWidth + baseleft + 17), (rcClient.Height() - 60 - 10)*2/3);
			GetDlgItem(IDC_ST_RESULT)->MoveWindow(sc.monitorWidth + baseleft + 15, rcControl.top-15, 200,15);			
			
			//이벤트
			m_lcresult.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_lcevent.MoveWindow(sc.monitorWidth + baseleft + 16, rcControl.top + rcControl.Height() + 45, rcClient.Width()-(sc.monitorWidth + baseleft + 16), rcClient.Height() - rcControl.Height() - 105);
			GetDlgItem(IDC_ST_EVENT)->MoveWindow(sc.monitorWidth + baseleft + 15, rcControl.top + rcControl.Height() + 30, 200,15);			

			//우측 가로 분할바
			m_lcresult.GetWindowRect(&rcControl);			
			ScreenToClient(&rcControl);
			m_splitterRight.MoveWindow(sc.monitorWidth + baseleft + 15, rcControl.top + ((rcClient.Height() - 60 - 10)*2/3) , rcClient.Width() - (sc.monitorWidth + baseleft + 15), 6);	
			m_splitterRight.SetRange(300, 200, rcControl.top + ((rcClient.Height() - 60 - 10)*2/3));

			//센터세로 분할바 
			m_splitterCenter.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_splitterCenter.MoveWindow(sc.monitorWidth + baseleft + 10, 30, rcControl.Width(), rcClient.Height());
			m_splitterCenter.SetRange(sc.monitorWidth, rcClient.Width() - (rcClient.Width()*2/3), sc.monitorWidth + baseleft + 20);
		}
		else // 둘다 없다면(전체화면)
		{		
			m_splitterCenter.ShowWindow(SW_HIDE);			

			m_lcresult.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_lcresult.MoveWindow(0, rcControl.top, rcClient.Width(), (rcClient.Height() - 60 - 10)/2 - 20);
			GetDlgItem(IDC_ST_RESULT)->MoveWindow(0, rcControl.top-15, 200,15);

			//이벤트 로그
			m_lcevent.MoveWindow(0, rcClient.Height() - (rcControl.Height()) - rcControl.top + 10 + 45, rcClient.Width(), rcClient.Height() - rcControl.Height() - 50);
			GetDlgItem(IDC_ST_EVENT)->MoveWindow(0, rcClient.Height() - (rcControl.Height()) - rcControl.top + 10 + 30, 200,15);

			//우측 가로 분할바
			m_lcresult.GetWindowRect(&rcControl);			
			ScreenToClient(&rcControl);
			m_splitterRight.MoveWindow(0, rcClient.Height() - (rcControl.Height()) - rcControl.top + 10 , rcClient.Width(), 6);
			m_splitterRight.SetRange(200, 200, rcClient.Height() - rcControl.Height() - rcControl.top + 10);
		}

		// Reset Button 위치
		m_btnResetColumn.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top, rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);

	}
}

void CViewMonitor::StartAlarmProcess(LPCSTR strID, LPCSTR tname, LPCSTR strTime, LPCSTR strEvent, LPCSTR strRemark)
{
	if(sc.almPopupMax <= 0) return;

	SortAlarmPopupWindow();
	m_pAlarmDlg[0] = new CPopupAlarmDlg(this);
	m_pAlarmDlg[0]->Create(CPopupAlarmDlg::IDD, GetDesktopWindow());
	m_pAlarmDlg[0]->m_Index = 0;
	m_pAlarmDlg[0]->InitData(strID, tname, strTime, strEvent, strRemark);
	m_pAlarmDlg[0]->ShowWindow(SW_SHOW);

	if(bAlarmStatus == false)  //부저/사운드 시작
	{
		if(sc.almSoundType == 1)  // 부저
		{
			bAlarmStatus = true;
			buzzFreq = 400;
			buzzDura = 500;
			buzzTime = 1000;
			SetTimer(1, 100, NULL);
		}
		else if(sc.almSoundType == 2)  // 사운드
		{
			bAlarmStatus = true;
			sndPlaySound(sc.almSoundFile, SND_ASYNC | SND_LOOP);
		}
	}
}

void CViewMonitor::OnAlarmWindowClosed(WPARAM wParam, LPARAM nIndex)
{
	if(m_pAlarmDlg[nIndex]) SAFE_DELETE(m_pAlarmDlg[nIndex]);
	
	for(int i=nIndex; i<=sc.almPopupMax-1; i++)
	{
		if(m_pAlarmDlg[i+1] != NULL)
		{
			//m_pAlarmDlg[i+1]->SavePosition();
			m_pAlarmDlg[i] = m_pAlarmDlg[i+1];
			m_pAlarmDlg[i]->m_Index--;
			m_pAlarmDlg[i]->DisplayWindow();
			m_pAlarmDlg[i+1] = NULL;
		}
	}
	
	bAlarmStatus = false;
	for(i=0; i<sc.almPopupMax;i++)
	{
		if(m_pAlarmDlg[i] != NULL) bAlarmStatus = true;
	}
	if(!bAlarmStatus)
	{
		sndPlaySound(NULL, SND_ASYNC);
	}
}

void CViewMonitor::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == 1) // 부저음
	{
		KillTimer(1);
		if(bAlarmStatus) // 계속 알람
		{ 
			Beep(buzzFreq, buzzDura);
			SetTimer(1, buzzTime, NULL);
		}
	}

	CFormView::OnTimer(nIDEvent);
}

void CViewMonitor::SetTerminalStatus(BYTE type, long gateId, char *gateName, UINT state, LPCSTR strIP,  LPCSTR strVer, LPCSTR strMacAddr)
{
	int		nItem;
	char	strId[10];
	CString strTemp;
	CString	strTerminalName; strTerminalName = _T("");;

	sprintf(strId, Val2Str(gateId, sc.tidCipher));
	
#if 1	//hwang: 20151116
	nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_WRAP);
#else
	nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_PARTIAL);
#endif

	switch (type)
	{
	case 'L': // Terminal List
		if(nItem < 0) return; // Gate Id 없음
		if(strIP) m_lcterminal.SetItemText(nItem, TSL_IP, strIP);
		if(strMacAddr) m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
		if(strVer) m_lcterminal.SetItemText(nItem, TSL_VERSION, strVer);
		((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(gateId, TNL_NAME, strTerminalName);
		ModifySignal(gateId, state); // 시그날 변경
		// Event에는 삽입 없음.
		break;
	case 'T': //Terminal Log OFF
		if(nItem < 0) return; // Gate Id 없음
		ModifySignal(gateId, state); // 시그날 변경
		break;
	case 'C': // Client에 의한 Gete Cut ==> 시그날은 표시하되 이벤트는 남기지 않음
		if(gateId == 0) // All Gate
		{
			TERMINAL_STATE	ts;
			ts.state = 0;
			ts.each.conn = 0;
			for(nItem=0; nItem<m_lcterminal.GetItemCount();nItem++)
			{
				m_lcterminal.GetItemText(nItem, TSL_TERMINAL, strId, sizeof(strId));
				ModifySignal(atol(strId), ts.state);
			}
		}
		else // Select Gate
		{
			if(nItem < 0) return;
			TERMINAL_STATE	ts;
			ts.state = 0;
			ts.each.conn = 0;
			ModifySignal(gateId, ts.state);
		}
		break;
	case 'A': // Gate Info Add
		if(nItem < 0) // 기존 없음
		{
			strTemp.Format("%s %s", strId, gateName);
			int nItem = m_lcterminal.InsertItem(0, "", 0);
			m_lcterminal.SetItemText(nItem, TSL_TERMINAL, strTemp);
			if(strMacAddr) m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
			m_lcterminal.SetItem(nItem, TSL_TRAFFIC, LVIF_IMAGE | LVIF_TEXT, "", 15, NULL, LVIS_STATEIMAGEMASK, 0);	
			m_lcterminal.SortTextItems(TSL_TERMINAL, TRUE);
			
			//단말기 대수가 많을경우 프로그램 로딩 시간에 영향줌, 필요시 TerminalListSortTextItems() 호출사용. by cider 2012.05.16
			//m_lcterminal.SortTextItems(0, TRUE);
			TERMINAL_STATE	ts;
			ts.state = 0;
			ts.each.conn = 0; // 단절
			ModifySignal(atol(strId), ts.state);
		}
		break;
	case 'M': // Gate Info Modify
		if(nItem < 0) return; // Gate Id 없음
		strTemp.Format("%s %s", strId, gateName);
		m_lcterminal.SetItemText(nItem, TSL_TERMINAL, strTemp);
		break;
	case 'D': // Gate Info Delete
		if(nItem < 0) return; // Gate Id 없음
		m_lcterminal.DeleteItem(nItem);
		break;
	}
}


void CViewMonitor::TerminalListSortTextItems()
{
	m_lcterminal.SortTextItems(TSL_TERMINAL, TRUE);
}

LRESULT CViewMonitor::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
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
		case CMD_NOTIFY_TERMINAL_STATE:
		{
			// 일반 단말기 상태
			long log_class = HIWORD(ph.Param2);
			long log_detail = LOWORD(ph.Param2);
			TIME_INFO	tm;
			if(log_class != 3) // 사용자 조작은 예외
			{
				if(log_class == 4 && log_detail == 48)
				{
					// 협박 지문은 예외
				}
				else
				{
					TERMINAL_STATE	ts;
					ts.state = ph.Param1;
					ModifySignal(ph.TerminalID, ts.state); // 사용자 조작외 ==> 시그날 변경
				}
			}
			memcpy(&tm, ph.Param3, sizeof TIME_INFO);
			InsertEventList(tm, ph.TerminalID, ph.Param1, log_class, log_detail);
			// E-Map으로 이벤트 전달
			if(theApp.pChildView[VIEW_MAPIMAGE] != NULL)
				((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->InsertEventList(tm, ph.TerminalID, ph.Param1, log_class, log_detail);
			break;
		}
		case CMD_NOTIFY_ACU_STATE:
		{
			break;
		}
		case CMD_NOTIFY_ACU_ALARM: // Only ACU(MCP-040) 알람 이벤트 처리
		{
			// Real-Time Alarm Event
			long logClass = HIWORD(ph.Param2);
			long logDetail = LOWORD(ph.Param2);
			ALARM_DATA  data; memcpy(&data, &rcvBuf[LEN_HEADER], ph.ExtraDataLen);
			TIME_INFO	tm;
			memcpy(&tm, ph.Param3, sizeof TIME_INFO);
			InsertEventList(tm, ph.TerminalID, 0, logClass, logDetail, data.Source);
			// E-Map으로 이벤트 전달
			if(theApp.pChildView[VIEW_MAPIMAGE] != NULL)
				((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->InsertEventList(tm, ph.TerminalID, 0, logClass, logDetail, data.Source);
			//StartAlarmProcess(strID, strName, strEventTime, theApp.multiLang->GetTextItem(TDC_OVER_PEOPLE_PASS));
			break;
		}
		case CMD_NOTIFY_EMERGENCY: // 사용하지 않음
			break;
		case CMD_REQUEST_TERMINALLIST_2:
		{
			int idx = BLOCKHEADSIZE;

			while(idx < BLOCKHEADSIZE + ph.ExtraDataLen)
			{
				TERMINAL_STATUS_2 tst2;
				memcpy(&tst2, &recvData[idx], sizeof(TERMINAL_STATUS_2));

				char szTerminalVer[50];
				sprintf(szTerminalVer, "(F)%d.%d(P)%d.%d(C)%d.%d", 
					tst2.Firmware.MajorVer, tst2.Firmware.MinorVer,
					tst2.Protocol.MajorVer, tst2.Protocol.MinorVer,
					tst2.CardReader.MajorVer, tst2.CardReader.MinorVer);
				char szTerminalIP[20];
				sprintf(szTerminalIP, "%d.%d.%d.%d", 
					tst2.TerminalIP[3],
					tst2.TerminalIP[2],
					tst2.TerminalIP[1],
					tst2.TerminalIP[0]);

				//상태 display
				SetTerminalStatus('L', tst2.TerminalID, NULL, tst2.ts.state, szTerminalIP, szTerminalVer);
				idx += sizeof(TERMINAL_STATUS_2);
			}
			break;
		}
		case CMD_REQUEST_CLIENTLIST:
		{
			int idx = BLOCKHEADSIZE;
			long cid, lid;
			CString logonName;

			while(idx < BLOCKHEADSIZE + ph.ExtraDataLen)
			{
				memcpy(&cid, &recvData[idx], 4);
				memcpy(&lid, &recvData[idx+4], 4);
				if(lid == 0)
				{
					logonName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN); // 마스타 로그온
				}
				else 
				{
					int nItem = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(lid, EMP_NAME, logonName);
					if(nItem < 0) return 0L; // 내가 볼수 없음
				}
				// Version
				char ver[5] = {0,};
				wsprintf(ver, "%d.%d", recvData[idx+8], recvData[idx+9]);
				// IP Address
				char ip[20]={0,};
				wsprintf(ip, "%d.%d.%d.%d", recvData[idx+10], recvData[idx+11], recvData[idx+12], recvData[idx+13]);
				SetClientStatus(CLIENT_STATUS, cid, lid, logonName, ip, ver);
				idx += 14;
			}
			break;
		}
		case CMD_REQUEST_CLIENTLIST_2: // Full Version
		{
			if(ph.Param2 == 0) m_lcclient.DeleteAllItems(); // 최초 Data ==> 리스트 삭제
			
			int idx = BLOCKHEADSIZE;
			long cid, lid;
			CString logonName;

			while(idx < BLOCKHEADSIZE + ph.ExtraDataLen)
			{
				memcpy(&cid, &recvData[idx], 4);
				memcpy(&lid, &recvData[idx+4], 4);
				if(lid == 0)
				{
					logonName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN); // 마스타 로그온
				}
				else 
				{
					int nItem = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(lid, EMP_NAME, logonName);
					if(nItem < 0)
					{
						idx += 76;
						continue; // 내가 볼수 없음 ==> 건너뜀
					}
				}
				// IP Address
				char ip[20]={0,};
				wsprintf(ip, "%d.%d.%d.%d", recvData[idx+8], recvData[idx+9], recvData[idx+10], recvData[idx+11]);
				// Version
				char szVersion[SIZE_APP_VERSION+1] = {0,};
				memcpy(szVersion, &recvData[idx+12], SIZE_APP_VERSION);
				SetClientStatus(CLIENT_STATUS, cid, lid, logonName, ip, szVersion);
				idx += 76;
			}
			break;
		}
		case CMD_BROADCAST_CLIENT_ONOFF: // Log ON/OFF 알림
		{
			if(ph.Param3[0] == 0) // 로그 OFF
			{
				SetClientStatus(CLIENT_DELETE, ph.ClientID, 0, "", "", "");
			}
			else // 로그 ON
			{
				long cid, lid;
				CString logonName;

				cid = ph.ClientID;
				lid = ph.Param1;
				if(lid == 0)
				{
					logonName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN); // 마스타 로그온
				}
				else 
				{
					int nItem = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(lid, EMP_NAME, logonName);
					if(nItem < 0) return 0L; // 내가 볼수 없음
				}
				// IP Address
				char ip[20];
				strcpy(ip, ipLongToStr(ph.Param2));
				// Version
				char szVersion[SIZE_APP_VERSION+1] = {0,};
				if(ph.ExtraDataLen > 0) // Server Version
				{
					memcpy(szVersion, (char*)&rcvBuf[BLOCKHEADSIZE], ph.ExtraDataLen);
				}
				SetClientStatus(CLIENT_STATUS, cid, lid, logonName, ip, szVersion);
			}
			break;
		}
		case CMD_REQUEST_CLIENTLOGON:
		{
			int idx = BLOCKHEADSIZE;
			long cid, lid;
			CString logonName;

			cid = ph.ClientID;
			lid = ph.Param1;
			if(lid == 0)
			{
				logonName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN); // 마스타 로그온
			}
			else 
			{
				int nItem = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(lid, EMP_NAME, logonName);
				if(nItem < 0) return 0L; // 내가 볼수 없음
			}
			
			// IP Address
			char ip[20];
			strcpy(ip, ipLongToStr(ph.Param2));
			
			// Version
			char szVersion[SIZE_APP_VERSION+1] = {0,};
			if(ph.ExtraDataLen > 0) // Server Version
			{
				memcpy(szVersion, (char*)&rcvBuf[BLOCKHEADSIZE], ph.ExtraDataLen);
			}
			SetClientStatus(CLIENT_STATUS, cid, lid, logonName, ip, szVersion);
			break;
		}
		case CMD_NOTIFY_CLIENTLOGOFF:
		{
			memcpy(&ph, recvData, BLOCKHEADSIZE);
			SetClientStatus(CLIENT_DELETE, ph.ClientID, 0, "", "", "");
			break;
		}
		case CMD_NOTIFY_CERTIFIED_RESULT_2:
		{
			memcpy(&ph, recvData, BLOCKHEADSIZE);
			PK_LOG_DATA_30 LogData;
			memcpy(&LogData, &recvData[BLOCKHEADSIZE], sizeof(PK_LOG_DATA_30));
			BYTE *pPictureData = NULL;
			if(ph.Param3[3] == 0x01)
			{
				// 이미지 첨부
				pPictureData = &recvData[BLOCKHEADSIZE+sizeof(PK_LOG_DATA_30)];
				long PictureDataLen = rcvLen - (BLOCKHEADSIZE+sizeof(PK_LOG_DATA_30));
				if(IsValidPicture(pPictureData, PictureDataLen) == FALSE) pPictureData = NULL;
			}
			
			if(ph.Param3[5] == 0x01)
			{
				// 서버 인증에 대한 사진
				UpdateCertifyResult(ph.TerminalID, &LogData, pPictureData);
			}
			else
			{
				// 현재 로딩된 View에서 해당 로그의 사용자/단말기 정보 얻음(없는 경우 권한 체크필요)
				bool bShowUser, bShowTerminal;
				CString strTerminalName;
				CString	strUserID, strUserName;
				CString strUnique, strAccess;
				long	nUserType = 1; // 기본 방문객
				CString str;

				// 단말기 정보
				if(((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(ph.TerminalID, strTerminalName))
				{
					bShowTerminal = true;
				}
				else // 권한 없는 단말기는 == > ID만 표시(단말기명:****)
				{
					bShowTerminal = false;
					strTerminalName = NONE_DEFINED;
				}
				
				// 사용자 정보(사원검색, 방문객검색, 블랙리스트 검색)
				if(LogData.UserID > 0)
				{
					long nIdx = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(LogData.UserID, EMP_NAME, strUserName);
					if(nIdx >= 0) // 사원정보 있음
					{
						nUserType = 0;
						strUnique = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetItemString(nIdx, EMP_UNIQUE);
						strAccess = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetItemString(nIdx, EMP_ACCESS);
					}
					else // 사원정보 없음 ==> 방문객 검색
					{
						nIdx = ((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetListItemWithID(LogData.UserID, VST_NAME, strUserName);
						if(nIdx >= 0)
						{
							nUserType = 1;
							strUnique = ((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetItemString(nIdx, VST_UNIQUE);
							strAccess = ((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->GetItemString(nIdx, VST_ACCESS);
						}
						else // 방문객 정보 없음 ==> 블랙리스트 검색
						{ 
							nIdx = ((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->GetListItemWithID(LogData.UserID, BLK_NAME, strUserName);
							if(nIdx >= 0)
							{
								str = ((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->GetItemString(nIdx, BLK_CLASS);
								if(str == theApp.multiLang->GetTextItem(TDS_USER)) nUserType = 0;
								else nUserType = 1;
								strUnique = ((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->GetItemString(nIdx, BLK_UNIQUE);
								strAccess = ((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->GetItemString(nIdx, BLK_ACCESS);
							}
							else
							{
								bShowUser = false;
								strUserName = NONE_DEFINED;
								strUnique = "";
								strAccess = "";
							}
						}
					}
				}
				else // 인증실패(해당 소속 단말기만 보임)
				{
					bShowUser = false;
					nUserType = 1;
					strUserID = NONE_DEFINED;
					strUserName = "";
					strUnique = "";
					strAccess = "";
				}

				if(bShowTerminal == false && bShowUser == false) break; // 정보표시 제한시킴


				AddCertifyResult(ph.TerminalID, &LogData, pPictureData, strTerminalName, strUserName, strUnique, strAccess, nUserType);

				int k = 0;
				k = 1;
				k = 2;
				if(sc.almMatchFail == 0x01 &&
					LogData.Result != 0x00 && 
					LogData.Result != 0x20 && // Soft Passback
					LogData.Result != 0x21)   // Duress Finger
				{
					// 인증실패시 알람처리
					CString strEventTime;
					strEventTime.Format("%04d-%02d-%02d %02d:%02d:%02d", 
						LogData.TimeInfo.year, LogData.TimeInfo.mon, LogData.TimeInfo.day, LogData.TimeInfo.hour, LogData.TimeInfo.min, LogData.TimeInfo.sec);
					CString strID;
					if(LogData.UserID < 0)
					{
						strID.Format("%s: ********", theApp.multiLang->GetTextItem(TDS_USERID));
					}
					else
					{
						strID.Format("%s: %s", theApp.multiLang->GetTextItem(TDS_USERID), Val2Str(LogData.UserID, sc.uidCipher));
					}
					StartAlarmProcess(strID, strUserName, strEventTime, theApp.multiLang->GetTextItem(TDC_MATCHING_FAIL));
				}
			}
			
			break;
		}
		case CMD_NOTIFY_LOGON:
		{	
			memcpy(&ph, recvData, BLOCKHEADSIZE);
			if(!memcmp(ph.ErrorCode, "0000", 4)) // Logon OK
			{
				char szTerminalVer[20] = {0,};
				char szTerminalIP[20]={0,};	// 초기화 2006.12.08 by kkk
				BYTE IPArrary[5]={0,};
				char szMacAddr[SIZE_MAC_ADDR+1]={0,};
				memcpy(IPArrary, &ph.Param1, LEN_PARAM1);
				wsprintf(szTerminalIP, "%d.%d.%d.%d", IPArrary[3], IPArrary[2], IPArrary[1], IPArrary[0]);
				wsprintf(szTerminalVer, "(F)%d.%d(P)%d.%d(C)%d.%d", ph.Param3[2], ph.Param3[3], ph.Param3[4], ph.Param3[5], ph.Param3[6], ph.Param3[7]);
			
				TERMINAL_STATE	ts; ts.state = 0;
				TERMINAL_TYPE tType;
				memcpy(&tType, &ph.Param2, sizeof(ph.Param2));

				if(ph.ExtraDataLen == sizeof(PK_TERMINAL_INFO_EX))
				{
					PK_TERMINAL_INFO_EX tinfo; memcpy(&tinfo, &recvData[LEN_HEADER], sizeof(PK_TERMINAL_INFO_EX));
					sprintf(szMacAddr, "%02x%02x%02x%02x%02x%02x", tinfo.MacAddr[0], tinfo.MacAddr[1], tinfo.MacAddr[2], tinfo.MacAddr[3], tinfo.MacAddr[4], tinfo.MacAddr[5]);
				}

				if(tType.Type == TERMINAL_TYPE_MCP040)
				{
					ts.each.conn = 1;
					ts.each.door = 2; // 미체크
				}
				else
				{
					ts.each.conn = 1; // 연결
					ts.each.tlock = ph.Param3[0]; // 단말 상태
					ts.each.door = ph.Param3[1]; // 도어 상태
				}
				//상태 display
				SetTerminalStatus('L', ph.TerminalID, NULL, ts.state, szTerminalIP, szTerminalVer, szMacAddr);
				// 단말기의 IP 및 펌웨어 버전 정보를 변경.
				((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->ModifyViewItemWithID(ph.TerminalID);
			}
		}	break;
		case CMD_NOTIFY_LOGOFF:
		{
			TERMINAL_STATE	ts;
			ts.state = 0;
			ts.each.conn = 0; // 단절
			//상태 display
			SetTerminalStatus('T', ph.TerminalID, NULL, ts.state, NULL, NULL, NULL);
		}	break;
		case CMD_SEND_OPENDOOR:
		{
			//AfxMessageBox("Open Door");
/*
			CFileDialog dlg( TRUE, "BIN", "*.bin",
							 OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
							 "bin files (*.bin)|*.bin|All Files (*.*)|*.*||",
							 this ) ;


			if (dlg.DoModal() == IDOK)
			{
			}*/

			CString strMsg, strName;
			// 관리 단말기에 한하여 메세지 뿌림
			if(((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(ph.TerminalID, TNL_NAME, strName) >= 0)
			{
				switch(ph.Param3[1]) // Door Status(0:닫힘, 1:열림, 2:미체크, 3:비정상 문열림, 4:문열림 방치)
				{
					case 1:	// 열림
						strMsg.Format("%s (%s %s : %s)", theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL21), 
							theApp.multiLang->GetTextItem(TDS_TERMINAL), Val2Str(ph.TerminalID, sc.tidCipher) , strName);
						break;
					case 3:	// 강제 문열림
						strMsg.Format("%s (%s %s : %s)", theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL25), 
							theApp.multiLang->GetTextItem(TDS_TERMINAL), Val2Str(ph.TerminalID, sc.tidCipher) , strName);
						break;
					case 4:	// 문열림 방치
						strMsg.Format("%s (%s %s : %s)", theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL26),
							theApp.multiLang->GetTextItem(TDS_TERMINAL), Val2Str(ph.TerminalID, sc.tidCipher) , strName);
						break;
				}
				switch(ph.Param3[3]) // Lock Status(0:정상, 1:고장)
				{
					case 1:	// 고장
						strMsg.Format("%s (%s %s : %s)", theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL28), 
							theApp.multiLang->GetTextItem(TDS_TERMINAL), Val2Str(ph.TerminalID, sc.tidCipher) , strName);
						break;
				}
			}
			if(strMsg.GetLength() > 0) m_pWndStatusBar->SetWindowText(strMsg);
			break;
		}

		case CMD_BYPASS_TO_IBOX:
		{
			
		}

	}
	return 0L;
}


void CViewMonitor::UpdateCertifyResult(int TerminalID, PK_LOG_DATA_30 * pLogData, BYTE *pPictureData)
{

	CString strEventTime;

	strEventTime.Format("%04d-%02d-%02d %02d:%02d:%02d", pLogData->TimeInfo.year,pLogData->TimeInfo.mon, pLogData->TimeInfo.day, pLogData->TimeInfo.hour, pLogData->TimeInfo.min, pLogData->TimeInfo.sec);
	for(int i = 0; i < m_lcresult.GetItemCount(); i ++)
	{
		char szEventTime[20] = {0,};
		char szTerminalID[SIZE_TERMINALIDSTR+1] = {0,};
		char szUserName[SIZE_NAME+1] = {0,};
		CString strUserID;
		long nUserID;

		m_lcresult.GetItemText(i, MNT_TIME, szEventTime, sizeof(szEventTime));
		if(strcmp(strEventTime, szEventTime) == 0)
		{
			m_lcresult.GetItemText(i, MNT_TERMINAL, szTerminalID, sizeof(szTerminalID));
			strUserID = m_lcresult.GetItemText(i, MNT_USERID);
			if(strUserID == NONE_DEFINED) nUserID = -1;
			else nUserID = atol(strUserID);

			if(TerminalID == atoi(szTerminalID) && pLogData->UserID == nUserID)
			{
				if(pPictureData)
				{
					m_lcresult.SetItem(i, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);

					//m_lcresult.SetItem(0, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
					// 사진 이미지가 올라온 경우 팝업
					if(sc.maxpopup > 0 && sc.FindItem(TerminalID))
					{
						for(int j = 0; j < sc.maxpopup; j ++)
						{
							if(m_pPictureDlg[j])
							{
								if(strcmp(m_pPictureDlg[j]->m_szTime, szEventTime) == 0 && m_pPictureDlg[j]->m_TerminalID == TerminalID)
								{
									m_pPictureDlg[j]->InitImage(pPictureData);
									return;
								}
							}
						}
						
						m_lcresult.GetItemText(i, 3, szUserName, sizeof(szUserName));
						SortPopupWindow();
						m_pPictureDlg[0] = new CPopupPictureDlg(this);
						if(sc.almPopupMax > 10) m_pPictureDlg[0]->startY = 350; // 알람 사용시 사진은 300 이상부터에서 출력
						else if(sc.almPopupMax > 0) m_pPictureDlg[0]->startY = 250; 
						else m_pPictureDlg[0]->startY = 0;
						m_pPictureDlg[0]->Create(CPopupPictureDlg::IDD, GetDesktopWindow());
						m_pPictureDlg[0]->m_Index = 0;
						m_pPictureDlg[0]->InitData(TerminalID, pLogData->UserID, szUserName, strEventTime, pPictureData);
						m_pPictureDlg[0]->ShowWindow(SW_SHOW);
					}
				}
				break;
			}
		}
	}

}

void CViewMonitor::AddCertifyResult(int TerminalID, PK_LOG_DATA_30 * pLogData, byte* pPictureData, LPCSTR strTName, LPCSTR strUName, LPCSTR strUnique, LPCSTR strAccess, long nUserType)
{
	CString strEventTime;

	CString str, strTemp;
	char szQuery[1024]={0,};

	// 모니터링에 로그 표시
	if(m_lcresult.GetItemCount() >= sc.maxListNum) m_lcresult.DeleteItem(m_lcresult.GetItemCount()-1);
	// 인증 시각
	strEventTime.Format("%04d-%02d-%02d %02d:%02d:%02d", pLogData->TimeInfo.year,pLogData->TimeInfo.mon, pLogData->TimeInfo.day, pLogData->TimeInfo.hour, pLogData->TimeInfo.min, pLogData->TimeInfo.sec);

	// 테일게이트 검사 2012-03-27 kyc
	if(pLogData->MatchingType==0xA1/*0x00:insert , 0xA1:update*/)
	{			
		char szQuery[1024]={0,};


		for (int i=0; i<50; i++)
		{
			CString strTerminalID, strDate, strUserID;
			strDate = m_lcresult.GetItemText(i, MNT_TIME);
			strUserID = m_lcresult.GetItemText(i, MNT_USERID);
			strTerminalID = m_lcresult.GetItemText(i, MNT_TERMINAL);

			if(strcmp(strEventTime.GetBuffer(0), strDate.GetBuffer(0))==0)
			{
				strTerminalID =	strTerminalID.Left(sc.tidCipher);
				if(pLogData->JobCode/*TerminalID*/==atoi(strTerminalID))
				{
					if(pLogData->UserID==atol(strUserID))
					{
						CString strPassCount;
						strPassCount.Format("%d", pLogData->InCount/*OverCount*/);
						m_lcresult.SetItemText(i, MNT_OVERCOUNT, strPassCount);
						if(sc.almTailGate)
							StartAlarmProcess(_T("Terminal ID: ")+strTerminalID, _T("IBox ID: ")+strUserID, strDate, _T("Unauthorized access"));

						CRect  rectListView;
						CStatic *pStatic;
 						pStatic= (CStatic *)GetDlgItem(IDC_LC_RESULT); 
						pStatic->GetWindowRect(rectListView);
						ScreenToClient(&rectListView);	

						InvalidateRect(rectListView,TRUE);
						return;
					}
				}
			}
		}
		return;		
	}
	// 테일게이트 검사 끝

	m_lcresult.InsertItem(0, strEventTime); 
	
	// 단말기 정보 표시
	str.Format("%s : %s", Val2Str(TerminalID, sc.tidCipher), strTName);
	m_lcresult.SetItemText(0, MNT_TERMINAL, str); 


	// 사용자 ID
	if(pLogData->UserID > 0)
		str = Val2Str(pLogData->UserID, sc.uidCipher);
	else
		str = NONE_DEFINED;
	m_lcresult.SetItemText(0, MNT_USERID, str); 

	// User Info
	m_lcresult.SetItemText(0, MNT_USERNAME, strUName); 

	m_lcresult.SetItemText(0, MNT_UNIQUE, strUnique); 

	m_lcresult.SetItemText(0, MNT_GROUP, strAccess); 

	//인증모드
	DWORD dwError, dwLen;

	d_FnWork = 0;
	d_FnMeal = 0;
	d_FnSchool = 0;
	sprintf(szQuery, " where L_ID = %d", TerminalID);
	dwError = theApp.udb.dbRecordRead("tTerminal", 3, szQuery, 
		"L_FnWork", COL_LONG, &d_FnWork, sizeof(LONG), &dwLen,
		"L_FnMeal", COL_LONG, &d_FnMeal, sizeof(LONG), &dwLen,
		"L_FnSchool", COL_LONG, &d_FnSchool, sizeof(LONG), &dwLen);

	if(d_FnMeal)
	{
		// 사용자 구분 ==> 식사 구분으로 사용(방문객은 무조건 인증 실패)
		switch(pLogData->TimeInfo.dummy) 
		{
			case 0x00:
				m_lcresult.SetItemText(0,MNT_CLASS,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_1)); 
				break;
			case 0x01:
				m_lcresult.SetItemText(0,MNT_CLASS,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_2)); 
				break;
			case 0x02:
				m_lcresult.SetItemText(0,MNT_CLASS,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_3)); 
				break;
			case 0x03:
				m_lcresult.SetItemText(0,MNT_CLASS,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_4)); 
				break;
			case 0x04:
				m_lcresult.SetItemText(0,MNT_CLASS,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_MEAL_5)); 
				break;
			default:
				m_lcresult.SetItemText(0,MNT_CLASS,NONE_DEFINED);
				break;
		}

		// Function Mode (메뉴 선택 모드)
		if(pLogData->Mode == 1)
			str = "Meal 1";
		else if(pLogData->Mode == 2)
			str = "Meal 2";
		else if(pLogData->Mode == 4)
			str = "Meal 3";
		else if(pLogData->Mode == 5)
			str = "Meal 4";
		else
			str = NONE_DEFINED;
		m_lcresult.SetItemText(0, MNT_MODE, str); 
	}
	else
	{
		// 사용자 구분
		if(nUserType == USER_EMPLOYE)
			str = theApp.multiLang->GetTextItem(TDS_USER);
		else // 모두 방문자로 처리
			str = theApp.multiLang->GetTextItem(TDS_VISITOR);
		m_lcresult.SetItemText(0, MNT_CLASS, str); 


		switch(pLogData->Mode)
		{
		case 0x01:
			if(d_FnWork)
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_1)); 
			else
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1)); 
			break;
		case 0x02:
			if(d_FnWork)
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_2)); 
			else
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2)); 
			break;
		case 0x03:
			m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_ACCESS)); 
			break;
		case 0x04:
			if(d_FnWork)
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_3)); 
			else
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_3)); 
			break;
		case 0x05:
			if(d_FnWork)
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_4)); 
			else
				m_lcresult.SetItemText(0,MNT_MODE,theApp.multiLang->GetTextItem(TDS_AUTH_MODE_4)); 
			break;

		default: // Invalid Value
			{
				// Double Function

				switch(pLogData->Mode)
				{
					case 0xF1:
						m_lcresult.SetItemText(0,MNT_MODE, "In");
						break;
					case 0xF2:
						m_lcresult.SetItemText(0,MNT_MODE, "Out");
						break;
					case 0x30: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_0)); break;
					case 0x31: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_1)); break;
					case 0x32: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_2)); break;
					case 0x33: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_3)); break;
					case 0x34: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_4)); break;
					case 0x35: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_5)); break;
					case 0x36: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_6)); break;
					case 0x37: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_7)); break;
					case 0x38: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_8)); break;
					case 0x39: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_9)); break;
					case 0x40: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_0)); break;
					case 0x41: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_1)); break;
					case 0x42: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_2)); break;
					case 0x43: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_3)); break;
					case 0x44: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_4)); break;
					case 0x45: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_5)); break;
					case 0x46: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_6)); break;
					case 0x47: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_7)); break;
					case 0x48: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_8)); break;
					case 0x49: m_lcresult.SetItemText(0,MNT_MODE, theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_9)); break;
					default:
						if(pLogData->Mode > 0x64/*100*/ && pLogData->Mode <= 0xA0/*160*/)
						{
							str.Format("Ext:%02d", pLogData->Mode-0x64);
							m_lcresult.SetItemText(0,MNT_MODE, str); break;
						}
				}

			}
		}
#ifdef _SHIFT_MODE
		switch(pLogData->Mode)
		{
		case 1: // Start Shift
			str.Format("F1"); break;
		case 5: // Start Break
			str.Format("F2"); break;
		case 101: // Start Meal
			str.Format("F3"); break;
		case 2: // End Shift
			str.Format("F4"); break;
		case 4: // End Break
			str.Format("F5"); break; 
		case 102: // End Meal
			str.Format("F6"); break; 
		}		
		m_lcresult.SetItemText(0,MNT_MODE, str);
#endif

	}

	// 인증 타입
	switch(pLogData->MatchingType)
	{
	case 0x00:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0)); break;
	case 0x01:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1)); break;
	case 0x02:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2)); break;
	case 0x03:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3)); break;
	case 0x04:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE4)); break;
	case 0x05:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5)); break; // 1:N FACE
	case 0x06:
		m_lcresult.SetItemText(0,MNT_TYPE,theApp.multiLang->GetTextItem(TDS_RESULT_TYPE6)); break; // 1:1 FACE
	case 0x07:
		m_lcresult.SetItemText(0,MNT_TYPE, theApp.multiLang->GetTextItem(TDC_MOBILEKEY)); break;
	case 0x08:
		m_lcresult.SetItemText(0,MNT_TYPE, theApp.multiLang->GetTextItem(TDS_RESULT_TYPE_8)); break;
	case 0x09:
		m_lcresult.SetItemText(0,MNT_TYPE, theApp.multiLang->GetTextItem(TDS_RESULT_TYPE_9)); break;
	case 0xFF:
		m_lcresult.SetItemText(0,MNT_TYPE,"People Count"); break;
	case 0x10: // RFID for People Count
		m_lcresult.SetItemText(0,MNT_TYPE,"RFID"); break;
	case 0xF0: // Inside Open Switch
		m_lcresult.SetItemText(0,MNT_TYPE,"Inside"); break;
	default: // Invalid Value
		m_lcresult.SetItemText(0,MNT_TYPE,"####"); break;
	}


	switch(pLogData->Result)
	{
		case 0x00: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_SUCCESS));break;
		case 0x01: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_INVALID_USER));break;
		case 0x02: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_MATCHING_FAILED));break;
		case 0x03: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_NO_PERMISSION));break;
		case 0x04: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_CAPTURE_FAILED));break;
		case 0x05: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_DUPLICATE));break;
		case 0x06: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_BAD_PASSBACK));break;
		case 0x09: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FACE_DETECTION));break;
		case 0x0a: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));break;
		case 0x0b: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MEALPAY));break;
		case 0x0c: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MEALTIME));break;
		case 0x0d: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_NOT_EXISTS_MEALCODE));break;
		case 0x0e: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_PERIOD));break;
		case 0x0f: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MEAL_LIMIT));break;
		case 0x10: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_DAY_LIMIT));break;
		case 0x11: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL_MONTH_LIMIT));break;
		case 0x20: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_SOFT_PASSBACK_SUCCESS));break;
		case 0x21: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));break;
		case 0x22: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_RESULT_LOW_ISSUECOUNT));break;
		case 0x23: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_RESULT_MKEY_EXPIRED));break;
		case 0x24: m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_RESULT_PHONE_MISMATCH));break;
		default:
			m_lcresult.SetItemText(0,MNT_RESULT,theApp.multiLang->GetTextItem(TDS_FAIL));
	}



	CString strPassCount;
	strPassCount.Format("%d", pLogData->Zone/*OverCount*/);
	m_lcresult.SetItemText(0,MNT_OVERCOUNT,strPassCount);


/*
	if(pLogData->MatchedTime > 0)
		str.Format("%.3f/%d", (float)((float)pLogData->MatchedTime/1000), pLogData->TemplateCount);
	else
		str.Format("%.3f/%d", (float)0, pLogData->TemplateCount);
*/

	if(pLogData->Device == 0)
		str = "";
	else if(pLogData->Device == 1)
		str = theApp.multiLang->GetTextItem(TDC_DUMMY_READER);
	else if(pLogData->Device-2 >= 0 && pLogData->Device-2 < 8)
	{
		// MCP-040 Reader ID
		long ReaderID = pLogData->Device-2;
		str.Format("%s %d", theApp.multiLang->GetTextItem(TDS_READER), ReaderID);
		
	}
	else if(pLogData->Device-2 >= 8 && pLogData->Device-2 <= 11)
	{
		// Wiegand 1 ~ 4
		long WiegandID = pLogData->Device-2 - 7;
		str.Format("Wiegand %d", WiegandID);
	}
		
	m_lcresult.SetItemText(0,MNT_REMARK, str);


	//hwang: CCTV	
	char strCCTV_DateTime[30 + 1] = {0,} ;
	char strCCTV_Terminal[100] = {0,};
	char strCCTV_UserID[20] = {0,};
	char strCCTV_UserName[50] = {0,};
	char strCCTV_Unique[50] = {0,};
	char strCCTV_Group[30] = {0,};
	char strCCTV_Class[30] = {0,};	
	char strCCTV_Type[10] = {0,};
	char strCCTV_Result[10] = {0,};

	strcpy(strCCTV_DateTime, strEventTime);	//hwang: CCTV
	strcpy(strCCTV_Terminal, m_lcresult.GetItemText(0, MNT_TERMINAL));	//hwang: CCTV
	strcpy(strCCTV_UserID, m_lcresult.GetItemText(0, MNT_USERID));	//hwang: CCTV
	strcpy(strCCTV_UserName, m_lcresult.GetItemText(0, MNT_USERNAME));	//hwang: CCTV
	strcpy(strCCTV_Unique, m_lcresult.GetItemText(0, MNT_UNIQUE));	//hwang: CCTV
	strcpy(strCCTV_Group, m_lcresult.GetItemText(0, MNT_GROUP));	//hwang: CCTV
	strcpy(strCCTV_Type, m_lcresult.GetItemText(0, MNT_TYPE));	//hwang :CCTV
	strcpy(strCCTV_Result, m_lcresult.GetItemText(0, MNT_RESULT));	//hwang: CCTV

//#if !defined(_NO_NVR) && !defined(_PEOPLE_COUNT)
#ifdef _NVR
	((CViewCCTVLive*)theApp.pChildView[VIEW_CCTVLIVE])->InsertEventLog(strCCTV_DateTime, strCCTV_Terminal, strCCTV_UserID, strCCTV_UserName, strCCTV_Unique, strCCTV_Group, strCCTV_Class, strCCTV_Type, strCCTV_Result);
	//~hwang
#endif

	memset(d_RegPicture, 0, sizeof(d_RegPicture)); l_RegPicture = 0;
	//CString strQuery;
	//strQuery.Format("where L_UID = %d", pLogData->UserID);
	sprintf(szQuery, " where L_UID = %d", pLogData->UserID);
	dwError = theApp.udb.dbRecordRead("iUserPicture", 1, szQuery, "B_Picture", COL_LVBINARY, d_RegPicture, sizeof d_RegPicture, &l_RegPicture);

	//char szMSG[1024]={0,};
	//sprintf(szMSG,"UserID:%d, UserName:%s, RegPictureLen:%d", pLogData->UserID, strUserName, l_RegPicture); 
	//message_output(szMSG);

	if(pPictureData || IsValidPicture(d_RegPicture, l_RegPicture))
	{
		if(pPictureData)
			m_lcresult.SetItem(0, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
		// 사진 이미지가 올라온 경우 팝업
		if(sc.maxpopup > 0 && sc.FindItem(TerminalID))
		{
			SortPopupWindow();
			m_pPictureDlg[0] = new CPopupPictureDlg(this);
			if(sc.almPopupMax > 10) m_pPictureDlg[0]->startY = 350; // 알람 사용시 사진은 300 이상부터에서 출력
			else if(sc.almPopupMax > 0) m_pPictureDlg[0]->startY = 250; 
			else m_pPictureDlg[0]->startY = 0;
			m_pPictureDlg[0]->Create(CPopupPictureDlg::IDD, GetDesktopWindow());
			m_pPictureDlg[0]->m_Index = 0;
			m_pPictureDlg[0]->InitData(TerminalID, pLogData->UserID, strUName, strEventTime, pPictureData);
			if(IsValidPicture(d_RegPicture, l_RegPicture) == TRUE) m_pPictureDlg[0]->LoadRegPicture(&d_RegPicture[sizeof(PICTURE_HEADER)], l_RegPicture-sizeof(PICTURE_HEADER));
			m_pPictureDlg[0]->ShowWindow(SW_SHOW);
		}
	}

}


void CViewMonitor::OnPictureWindowClosed(WPARAM wParam, LPARAM nIndex)
{
	// 닫힌 창 이후의 창들을 왼쪽으로 한깐씩 시프트
	if(m_pPictureDlg[nIndex]) SAFE_DELETE(m_pPictureDlg[nIndex]);
	
	for(int i=nIndex; i<=sc.maxpopup-1; i++)
	{
		if(m_pPictureDlg[i+1] != NULL)
		{
			m_pPictureDlg[i+1]->SavePosition();
			m_pPictureDlg[i] = m_pPictureDlg[i+1];
			m_pPictureDlg[i]->m_Index--;
			m_pPictureDlg[i]->DisplayWindow();
			m_pPictureDlg[i+1] = NULL;
		}
	}
}

void CViewMonitor::OnPeopleWindowClosed(WPARAM wParam, LPARAM nIndex)
{
}

void CViewMonitor::OnDblclkLcResult(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	// TODO: Add your control notification handler code here
	//if(pNMListView->uNewState == 3)
	{
		int nItem = m_lcresult.GetNextItem(-1, LVNI_SELECTED);
		if(nItem < 0) return;
#ifdef _TAIL_GATE		
		CString str;
		str = m_lcresult.GetItemText(nItem, MNT_OVERCOUNT);
#ifndef _DEBUG
//		if(atoi(str) > 1)
#endif
		{

			char szFileName[MAX_PATH+1]={0,};
			CString strTerminalID, strDate, strUserID;
			strDate = m_lcresult.GetItemText(nItem, MNT_TIME);
			strUserID = m_lcresult.GetItemText(nItem, MNT_USERID);
			strTerminalID = m_lcresult.GetItemText(nItem, MNT_TERMINAL);
			
// Tailgate용 추가
			char szQuery[1024]={0,};
			long d_VTerminalID;
			long len;
			DWORD retVal;

			sprintf(szQuery, " where L_ID=%d", atoi(strTerminalID));
			retVal = theApp.udb.dbRecordRead("tTerminal", 1, szQuery,
						"L_VTerminalID", COL_LONG, &d_VTerminalID, sizeof(LONG), &len);
			if(retVal == RSP_OK)
			{
				//strTerminalID=d_Remark;
				//strTerminalID.Format("%d",d_Remark);
			}
			else
			{
				//strTerminalID
			}
// End Tailgate용 추가			

			strDate.Remove('-');
			strDate.Remove(':');
			strDate.Remove(' ');			

			sprintf(m_szFileName,"%s-%s-%08d-%08d.avi", strDate.Mid(0,8), strDate.Mid(8,6), atoi(strTerminalID), atoi(strUserID));
			sprintf(m_szFilePath, "c:\\%s", m_szFileName);
			
			IBOX_MOVIE_INFO mvInfo; memset(&mvInfo, 0, sizeof(IBOX_MOVIE_INFO));
			mvInfo.TimeInfo.year = atoi(strDate.Mid(0,4));
			mvInfo.TimeInfo.mon = atoi(strDate.Mid(4,2));
			mvInfo.TimeInfo.day = atoi(strDate.Mid(6,2));
			mvInfo.TimeInfo.hour = atoi(strDate.Mid(8,2));
			mvInfo.TimeInfo.min = atoi(strDate.Mid(10,2));
			mvInfo.TimeInfo.sec = atoi(strDate.Mid(12,2));
			mvInfo.TerminalID = d_VTerminalID;
			mvInfo.UserID = atoi(strUserID);			

			((CMainFrame*)AfxGetMainWnd())->RequestMoiveToIBox(&mvInfo);

		}
#endif
		
		//DVR		
		CString str, strYear, strMonth, strDay, strHour, strMinute, strSecond, strTid;
		str = m_lcresult.GetItemText(nItem, 0);
		strYear= str.Mid(0,4);
		strMonth= str.Mid(5,2);
		strDay= str.Mid(8,2);
		strHour= str.Mid(11,2);
		strMinute= str.Mid(14,2);
		strSecond= str.Mid(17,2);
		str = m_lcresult.GetItemText(nItem, 1);
		strTid=str.Mid(0, GetCodeSize(str));
		
		ExcuteDVRPlayer(atoi(strTid), atoi(strYear), atoi(strMonth), atoi(strDay), atoi(strHour), atoi(strMinute), atoi(strSecond));
		//~DVR		


	}

	*pResult = 0;
}
void CViewMonitor::OnClickLcResult(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lcresult.GetNextItem(-1, LVNI_SELECTED);

	if(((CMainFrame*)AfxGetMainWnd())->m_pSavedPicDlg == NULL)
	{
		if(nItem < 0) return;
		
		((CMainFrame*)AfxGetMainWnd())->RequestPictureToServer(m_lcresult, nItem, "Monitor Result");
	}


//#ifdef _TAIL_GATE
//#endif
	*pResult = 0;
}

void CViewMonitor::OnItemchangedLcResult(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	// TODO: Add your control notification handler code here
	if(pNMListView->uNewState == 3)
	{
		int nItem = m_lcresult.GetNextItem(-1, LVNI_SELECTED);
		if(nItem < 0) return;
		((CMainFrame*)AfxGetMainWnd())->RequestPictureToServer(m_lcresult, nItem, "Monitor Result");


//#ifdef _TAIL_GATE		
		/*
		CString str;
		str = m_lcresult.GetItemText(nItem, MNT_OVERCOUNT);
#ifndef _DEBUG
		if(atoi(str) > 1)
#endif
		{
			char szFileName[MAX_PATH+1]={0,};
			CString strDate, strUserID;
			strDate = m_lcresult.GetItemText(nItem, MNT_TIME);
			strUserID = m_lcresult.GetItemText(nItem, MNT_USERID);
			strTerminalID = m_lcresult.GetItemText(nItem, MNT_TERMINAL);
			strDate.Remove('-');
			strDate.Remove(':');
			strDate.Remove(' ');
			sprintf(m_szFileName,"%s-%s-%08d-%08d.avi", strDate.Mid(0,8), strDate.Mid(8,6), atoi(strTerminalID), atoi(strUserID));
			sprintf(m_szFilePath, "c:\\%s", m_szFileName);
			
			IBOX_MOVIE_INFO mvInfo; memset(&mvInfo, 0, sizeof(IBOX_MOVIE_INFO));
			mvInfo.TimeInfo.year = atoi(strDate.Mid(0,4));
			mvInfo.TimeInfo.mon = atoi(strDate.Mid(4,2));
			mvInfo.TimeInfo.day = atoi(strDate.Mid(6,2));
			mvInfo.TimeInfo.hour = atoi(strDate.Mid(8,2));
			mvInfo.TimeInfo.min = atoi(strDate.Mid(10,2));
			mvInfo.TimeInfo.sec = atoi(strDate.Mid(12,2));
			mvInfo.TerminalID = atoi(strTerminalID);
			mvInfo.UserID = atoi(strUserID);
			
			((CMainFrame*)AfxGetMainWnd())->RequestMoiveToIBox(&mvInfo);
		}
		*/
//#endif
	}
	
	*pResult = 0;
}



void CViewMonitor::OnRclickLcTerminal(NMHDR* pNMHDR, LRESULT* pResult) 
{

	if(sc.doorRemoteCtrl == 1) return;  // 원격제어 사용안함
	

	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	long tid = atol(m_lcterminal.GetItemText(nItem, TSL_TERMINAL));
	CString strRemote;
	((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(tid, TNL_REMOTE, strRemote);
	if(strRemote == "") strRemote = "0"; // 기본값
	
	if(strRemote == "1") return; // 해당 출입문 원격제어 기능 사용 막음

	CString	str;
	str.Format(" where L_ID = %d", tid);
	long d_type = 0;							
	long l_type = 0;
	if(tid > 0)
	{
		BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 1, str, "L_Type", COL_LONG, &d_type, sizeof d_type, &l_type);
		if(retVal != RSP_OK)
		{
			d_type = TERMINAL_TYPE_NORMAL;
		}
	}

	POINT pp;
	GetCursorPos(&pp);

	CMenu menu;
	CMenu *pPopup;
	if(d_type == TERMINAL_TYPE_MCP040)
	{
		menu.LoadMenu( IDR_POPUP_ACU );
		pPopup = menu.GetSubMenu(0);
		pPopup->ModifyMenu(0, MF_BYPOSITION | MF_STRING, IDM_OPEN, theApp.multiLang->GetTextItem(TDM_OPEN_DOOR));
		pPopup->ModifyMenu(1, MF_BYPOSITION | MF_STRING, IDM_DOOR_UNLOCK, theApp.multiLang->GetTextItem(TDM_DOOR_UNLOCK));
		pPopup->ModifyMenu(2, MF_BYPOSITION | MF_STRING, IDM_DOOR_LOCK, theApp.multiLang->GetTextItem(TDM_DOOR_LOCK));
		pPopup->ModifyMenu(3, MF_BYPOSITION | MF_STRING, IDM_DOOR_LOCK, theApp.multiLang->GetTextItem(TDM_ARM));
		pPopup->ModifyMenu(4, MF_BYPOSITION | MF_STRING, IDM_DOOR_LOCK, theApp.multiLang->GetTextItem(TDM_DISARM));
		pPopup->ModifyMenu(5, MF_BYPOSITION | MF_STRING, IDM_ACU_STATUS, theApp.multiLang->GetTextItem(TDM_STATUS));

		CString str;
		for(int i = 0; i < MAX_ACU_DOOR; i ++)
		{
			str.Format("%s %d", theApp.multiLang->GetTextItem(TDS_DOOR), i+1);
			pPopup->ModifyMenu(IDM_OPEN_DOOR1+i, MF_BYCOMMAND | MF_STRING, IDM_OPEN_DOOR1+i, str);
			pPopup->ModifyMenu(IDM_DOOR1_UNLOCK+i, MF_BYCOMMAND | MF_STRING, IDM_DOOR1_UNLOCK+i, str);
			pPopup->ModifyMenu(IDM_DOOR1_LOCK+i, MF_BYCOMMAND | MF_STRING, IDM_DOOR1_LOCK+i, str);

			str.Format("%s %d", theApp.multiLang->GetTextItem(TDS_PARTITION), i+1);
			pPopup->ModifyMenu(IDM_DOOR1_DISARM+i, MF_BYCOMMAND | MF_STRING, IDM_DOOR1_DISARM+i, str);
			pPopup->ModifyMenu(IDM_DOOR1_ARM+i, MF_BYCOMMAND | MF_STRING, IDM_DOOR1_ARM+i, str);
		}

		if(sc.doorRemoteCtrl == 2 || strRemote == "2") // 출입문 일시 개방만 사용 ==> 시정/해정 삭제
		{
			pPopup->DeleteMenu(1, MF_BYPOSITION);
			pPopup->DeleteMenu(2, MF_BYPOSITION);
		}

	}
	else
	{
		menu.LoadMenu( IDR_POPUP_TERMINAL );
		pPopup = menu.GetSubMenu(0);
		pPopup->ModifyMenu(IDM_OPEN, MF_BYCOMMAND | MF_STRING, IDM_OPEN, theApp.multiLang->GetTextItem(TDM_OPEN_DOOR));
		pPopup->ModifyMenu(IDM_DOOR_UNLOCK, MF_BYCOMMAND | MF_STRING, IDM_DOOR_UNLOCK, theApp.multiLang->GetTextItem(TDM_DOOR_UNLOCK));
		pPopup->ModifyMenu(IDM_DOOR_LOCK, MF_BYCOMMAND | MF_STRING, IDM_DOOR_LOCK, theApp.multiLang->GetTextItem(TDM_DOOR_LOCK));

		if(sc.doorRemoteCtrl == 2 || strRemote == "2") // 출입문 일시 개방만 사용 ==> 시정/해정 삭제
		{
			pPopup->DeleteMenu(IDM_DOOR_UNLOCK, MF_BYCOMMAND);
			pPopup->DeleteMenu(IDM_DOOR_LOCK, MF_BYCOMMAND);
		}

	}

	pPopup->TrackPopupMenu(TPM_LEFTALIGN | TPM_RIGHTBUTTON, pp.x, pp.y, this, NULL);
	
	*pResult = 0;
}

void CViewMonitor::OnMenuOpenTerminal() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 0);
}

void CViewMonitor::OnMenuDoorUnlock() 
{
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 1);
}

void CViewMonitor::OnMenuDoorLock() 
{
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 2);
}

void CViewMonitor::OnDblclkLcTerminal(NMHDR* pNMHDR, LRESULT* pResult) 
{
	if(sc.logon.uid != 0) return; // 마스타만 허용
	
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	CString strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);
	//CString	strName = m_lcterminal.GetItemText(nItem, 1);

	// TODO: Add your control notification handler code here

	*pResult = 0;
}

void CViewMonitor::InsertEventList(TIME_INFO tm, long tid, long uid, long log_class, long log_detail, char* pszEvent)
{
	bool	fAlarm = false;

	// 권한 있는 단말기만 처리
	CString	strTerminalID;
   	CString	strTerminalName;
	if(!((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(tid, strTerminalName)) return; 

	if(m_lcevent.GetItemCount() >= sc.maxListNum) m_lcevent.DeleteItem(m_lcevent.GetItemCount()-1);

	strTerminalID = Val2Str(tid, sc.tidCipher);

	CString	strClass, strDetail, strRemark;
	strRemark = _T("");
	CString strName;

	CString strSource(pszEvent);
	int nIcon = GetMapEventString(log_class, log_detail, strClass, strDetail, strSource);

	switch (log_class)
	{
		case 3:
		{
			if(log_detail == 39) // 블랙리스트 인증시도
			{
				strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3);
				if(uid == 0) // 마스타
				{
					strName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN);
				}
				else 
				{
					((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->GetListItemWithID(uid, BLK_NAME, strName);
				}
			}
			else // 일반 출입문 조작
			{
				strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3);
				if(uid == 0) // 마스타
				{
					strName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN);
				}
				else 
				{
					((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(uid, EMP_NAME, strName);
				}
			}			
			strRemark.Format("USER(%s:%s)", Val2Str(uid, sc.uidCipher), strName);
		}	break;
		case 6: // 피플카운트
		{
			if(HIBYTE(log_detail) == 70)
			{
				strDetail = theApp.multiLang->GetTextItem(TDS_COUNTER_ERROR);
				strRemark.Format("ZoneID : %d", LOBYTE(log_detail));
			}
			else if(HIBYTE(log_detail) == 71)
			{
				strDetail = theApp.multiLang->GetTextItem(TDS_COUNTER_RECOVERY);
				strRemark.Format("ZoneID : %d", LOBYTE(log_detail));
			}
			break;
		}
		case 100: // ACU Alarm 이벤트 // Medical Alarm 
		case 110: // ACU Alarm 이벤트 // Fire Alarm
		case 120: // ACU Alarm 이벤트 // Panic Alarm
		case 130: // ACU Alarm 이벤트 // Burglar Alarm
		case 140: // ACU Alarm 이벤트 // General Alarm
		case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
		case 200: // ACU Alarm 이벤트 // Fire Supervisory
		case 300: // ACU Alarm 이벤트 // System Trouble
		case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
		case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
		case 350: // ACU Alarm 이벤트 // Communication Troubles
		case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
		case 380: // ACU Alarm 이벤트 // Sensor Trouble
		case 400: // ACU Alarm 이벤트 // Open/Close
		case 410: // ACU Alarm 이벤트 // Remote Access
		case 420: // ACU Alarm 이벤트 // Access Control
		case 500: // ACU Alarm 이벤트 // System Disable
		case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
		case 530: // ACU Alarm 이벤트 // System Peripheral Disable
		case 550: // ACU Alarm 이벤트 // Communication Disable
		case 570: // ACU Alarm 이벤트 // Bypass
		case 600: // ACU Alarm 이벤트 // Test/Misc.
		case 700:
		{
			CString str(pszEvent);
			strRemark.Format("%s 18 %s %s %s %s", str.Left(4), str.Mid(6,1), str.Mid(7,3), str.Mid(10,2), str.Mid(12,3));
			break;
		}
	}


	switch (log_detail)
	{
		case 11: if(sc.almDisconnect == 1) fAlarm = true;
			break;
		case 15: if(sc.almCoverOpen == 1) fAlarm = true;
			break;
		case 25: if(sc.almDoorPick == 1) fAlarm = true;
			break;
		case 26: if(sc.almNotClose == 1) fAlarm = true; 
			break;
		case 28: if(sc.almLockError == 1) fAlarm = true; 
			break;
		case 39: if(sc.almBlacklist == 1) fAlarm = true; 
			break;
		case 41: case 42: case 43: case 44: case 45: case 46:
			fAlarm = true; // 무조건 알람(긴급상황)
			break;
		case 48: if(sc.panicDuress == 1) fAlarm = true; 
			break;
		case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: 
			fAlarm = true; // 무조건 알람(외부신호)
			break;
		case 65: if(sc.almTailGate == 1) fAlarm = true; 
			break;
		case 70: case 71:
			if(sc.almCounterError == 1) fAlarm = true;
			break;
		default :
			break;
	}

	if(log_detail >= 100 )
	{
		// ACU Alarm
		fAlarm = true;
	}


	CString	strEventTime;
	strEventTime.Format("%04d-%02d-%02d %02d:%02d:%02d", tm.year, tm.mon, tm.day, tm.hour, tm.min, tm.sec);
	//CString strMapCode, strMapName;
	//GetMapCodeName(tid, strMapCode, strMapName);
	ALARM_DATA data; memset(&data, 0, sizeof(ALARM_DATA));
	CString strQualifier, strAccount, strPartition, strTargetID;
	if(pszEvent)
	{
		ParsingACUAlarmString(pszEvent, &data);
		if(data.Qualifier == 1)
			strQualifier = theApp.multiLang->GetTextItem(TDS_ALARM);
		else if(data.Qualifier == 3)
			strQualifier = theApp.multiLang->GetTextItem(TDS_RESTORE);

		strAccount.Format("%04d", data.Account);
		strPartition.Format("%02d", data.Partition);
		strTargetID.Format("%03d", data.TargetID);
	}
	m_lcevent.InsertItem(0, strEventTime);
	m_lcevent.SetItemText(0, EVL_TERMINALID, strTerminalID);
	m_lcevent.SetItemText(0, EVL_TERMINALNAME, strTerminalName);
	//m_lcevent.SetItemText(0, 3, strMapCode);
	//m_lcevent.SetItemText(0, 4, strMapName);
	m_lcevent.SetItemText(0, EVL_CLASS, strClass);
	m_lcevent.SetItemText(0, EVL_EVENT, strDetail);
	m_lcevent.SetItemText(0, EVL_QUALIFIER, strQualifier);
	m_lcevent.SetItemText(0, EVL_ACCOUNT, strAccount);
	m_lcevent.SetItemText(0, EVL_PARTITION, strPartition);
	m_lcevent.SetItemText(0, EVL_TARGETID, strTargetID);
	m_lcevent.SetItemText(0, EVL_REMARK, strRemark);
	m_lcevent.SetItem(0, 0, LVIF_IMAGE, NULL, nIcon, INDEXTOSTATEIMAGEMASK(nIcon), LVIS_STATEIMAGEMASK, 0);

	// Alarm Process
	/* Alarm은 ViewMapImage의 InsertEventList에서 팝업
	if(fAlarm)
	{
		CString strID;
		strID.Format("%s: %s", theApp.multiLang->GetTextItem(TDS_TERMINALID), strTerminalID);
#ifdef _KOREA_ELECTRIC
		((CViewMonitor_KoreaElectric*)theApp.pChildView[VIEW_MONITOR])->StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strRemark);
#else
		((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strRemark);
#endif
	}
	CString strMsg;
	strMsg.Format("%s (%s: %s %s)", strDetail, theApp.multiLang->GetTextItem(TDS_TERMINAL), strTerminalID, strTerminalName);
	CStatusBar *pWndStatusBar = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	pWndStatusBar->SetWindowText(strMsg);
	*/
}



/*
void CViewMonitor::LoadRecentEvent()
{
	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return;
	}

	bool bResult = true;
	CString	str,strQuery;

	char d_date[SIZE_DATEONLY+1]={0,};		long l_date;
	char d_time[SIZE_TIMEONLY+1]={0,};		long l_time;
	long d_tid;								long l_tid;
	long d_uid;								long l_uid;
	char d_name[SIZE_NAME+1]={0,};			long l_name;
	char d_unique[SIZE_UNIQUEID+1]={0,};	long l_unique;
	long d_user;							long l_user;
	long d_mode;							long l_mode;
	long d_type;							long l_type;
	long d_result;							long l_result;
	char d_web[5]={0,};						long l_web = 0;
	char d_remark[256]={0,};				long l_remark = 0;
	long d_OverCount=0;						long l_OverCount;

	int		idx = 0;
	BYTE retVal;

	char d_recordName[40]={0,};		long l_recordName;
	int maxSearchNum=100;

	//strQuery += " order by C_Date asc, C_Time asc";

	//retVal = theApp.udb.dbFetchRead("(select top 100 * from tenter order by tEnter.C_Date desc, tEnter.C_Time desc)", 12, "",
	retVal = theApp.udb.dbFetchRead("(select top 100 * from tenter order by tEnter.C_Date desc, tEnter.C_Time desc) t", 12, "",
				"t.C_Date", COL_CHAR, d_date, sizeof d_date, &l_date,
				"t.C_Time", COL_CHAR, d_time, sizeof d_time, &l_time,
				"t.L_TID", COL_LONG, &d_tid, sizeof d_tid, &l_tid,
				"t.L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid,
				"t.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"t.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
				"t.L_UserType", COL_LONG, &d_user, sizeof LONG, &l_user,
				"t.L_Mode", COL_LONG, &d_mode, sizeof LONG, &l_mode,
				"t.L_MatchingType", COL_LONG, &d_type, sizeof LONG, &l_type,
				"t.L_Result", COL_LONG, &d_result, sizeof LONG, &l_result,
				"t.L_OverCount", COL_LONG, &d_OverCount, sizeof LONG, &l_OverCount,
				"t.C_RecordDataTime", COL_VCHAR, d_recordName, sizeof d_recordName, &l_recordName);
	

	while(retVal == RSP_OK)
	{
		if(idx >= maxSearchNum)
		{
			idx = -1;
			break;
		}

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			BYTE retVal2;
			char szQuery[1024]={0.};	DWORD dwLen;
			long d_FnWork = 0, d_FnMeal = 0, d_FnSchool = 0;
			char szUserName[SIZE_NAME+1]={0,}, szUniqueID[SIZE_UNIQUEID+1]={0,};
			long lUserName, lUniqueID;
			sprintf(szQuery, " where L_ID=%d", d_uid);


			retVal2 = udb2.dbRecordRead("tUser", 2, szQuery,
						"C_Name", COL_VCHAR, szUserName, sizeof szUserName, &lUserName,
						"C_Unique", COL_VCHAR, szUniqueID, sizeof szUniqueID, &lUniqueID);

			if(retVal2 == RSP_NODATA)
			{

			}

			// List에 아이템을 Insert한다
			str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", &d_date[0], &d_date[4], &d_date[6], &d_time[0], &d_time[2], &d_time[4]);
			m_lcresult.InsertItem(idx, str);

			// 부서 추가
			char d_Name[SIZE_NAME+1]={0,};
			long len;

			sprintf(szQuery, " where a.L_UID=%d and a.C_Post=b.C_Code", d_uid);
			retVal2 = udb2.dbRecordRead("tEmploye a, cPost b", 1, szQuery,
						"b.C_Name", COL_VCHAR, d_Name, sizeof d_Name, &len);
			if(retVal2 == RSP_OK)
			{
				m_lcresult.SetItemText(idx, MNT_DEPARTMENTNAME, d_Name); 
			}
			
			// 단말기 위치 추가
			char d_TerminalName[SIZE_NAME+1]={0,};
			memset(szQuery,0,sizeof(szQuery));
			sprintf(szQuery, " where L_ID=%d", d_tid);
			retVal2 = udb2.dbRecordRead("tTerminal", 1, szQuery,
						"C_Name", COL_VCHAR, d_TerminalName, sizeof d_TerminalName, &len);
			if(retVal2 == RSP_OK)
			{
				m_lcresult.SetItemText(idx, MNT_TERMINAL, d_TerminalName); 
			}

			//출입자 NAME
			if(strlen(d_name) == 0) sprintf(d_name, "%s", szUserName);
			m_lcresult.SetItemText(idx, MNT_USERNAME, d_name);
			//출입자 사번
			if(strlen(d_unique) == 0) sprintf(d_unique, "%s", szUniqueID);
			m_lcresult.SetItemText(idx, MNT_UNIQUE, d_unique);

			if(d_user == USER_EMPLOYE)  str = theApp.multiLang->GetTextItem(TDS_USER);
			else if(d_user == USER_VISITOR)str = theApp.multiLang->GetTextItem(TDS_VISITOR);
			else if(d_user == 2)
				str.Format("계약직");
			else if(d_user == 3)
				str.Format("협력직");
			else str = NONE_DEFINED;
			m_lcresult.SetItemText(idx, MNT_CLASS, str);
			
			//출입 Mode
			if(d_mode == 1) 
			{
//				if(d_FnWork)
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_1);
// 				else
// 					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_1);
			}
			else if(d_mode == 2) 
			{
//				if(d_FnWork)
					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_2);
//				else
//					str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_2);
			}
			else if(d_mode == 3) 
			{
				str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_ACCESS);
			}
			else str = NONE_DEFINED;
			m_lcresult.SetItemText(idx, MNT_MODE, str);
				
			str.Format("%d", d_OverCount);
			m_lcresult.SetItemText(idx, MNT_OVERCOUNT, str);

			m_lcresult.SetItemText(idx, MNT_EVENTNAME, d_recordName);

		}
		idx++;
	}
	theApp.udb.dbFetchEnd();

	udb2.dbDisconnect();
	udb2.svrDisconnect();
}
*/

LRESULT CViewMonitor::DefWindowProc(UINT message, WPARAM wParam, LPARAM lParam) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if (message == WM_NOTIFY)
	{
		if ( wParam == IDC_LEFT_HORIZON )
		{	
			SPC_NMHDR* pHdr = (SPC_NMHDR*) lParam;
			DoResize1(pHdr->delta);
		}
		else if( wParam == IDC_CENTER_VERTICAL )
		{
			SPC_NMHDR* pHdr = (SPC_NMHDR*) lParam;
			DoResize2(pHdr->delta);
		}
		else if( wParam == IDC_RIGHT_HORIZON )
		{
			SPC_NMHDR* pHdr = (SPC_NMHDR*) lParam;
			DoResize3(pHdr->delta);
		}
	}

	return CFormView::DefWindowProc(message, wParam, lParam);
}

void CViewMonitor::DoResize1(int delta)
{
	CSplitterControl::ChangeHeight(&m_lcclient, delta);	
	CSplitterControl::ChangeHeight(&m_lcterminal, -delta, CW_BOTTOMALIGN);
	
	CRect rcTerminal, rcText;
	m_lcterminal.GetWindowRect(&rcTerminal);
	ScreenToClient(&rcTerminal);
	m_ctl_StTerminal.GetWindowRect(&rcText);
	m_ctl_StTerminal.MoveWindow(rcTerminal.left, rcTerminal.top - 20, rcText.Width(), rcText.Height());

	Invalidate();
	UpdateWindow();
}

void CViewMonitor::DoResize2(int delta)
{
	CSplitterControl::ChangeWidth(&m_lcclient, delta);
	CSplitterControl::ChangeWidth(&m_lcterminal, delta);
	CSplitterControl::ChangeWidth(&m_splitterLeft, delta);
	CSplitterControl::ChangeWidth(&m_lcresult, -delta, CW_RIGHTALIGN);
	CSplitterControl::ChangeWidth(&m_splitterRight, -delta, CW_RIGHTALIGN);	
	CSplitterControl::ChangeWidth(&m_lcevent, -delta, CW_RIGHTALIGN);

	CRect rcResult, rcText;
	m_lcresult.GetWindowRect(&rcResult);
	ScreenToClient(&rcResult);
	m_ctl_StResult.GetWindowRect(&rcText);
	m_ctl_StResult.MoveWindow(rcResult.left, rcResult.top - 20, rcText.Width(), rcText.Height());

	m_lcevent.GetWindowRect(&rcResult);
	ScreenToClient(&rcResult);
	GetDlgItem(IDC_ST_EVENT)->GetWindowRect(&rcText);
	GetDlgItem(IDC_ST_EVENT)->MoveWindow(rcResult.left, rcResult.top - 20, rcText.Width(), rcText.Height());

	Invalidate();
	UpdateWindow();
}

void CViewMonitor::DoResize3(int delta)
{
	CSplitterControl::ChangeHeight(&m_lcresult, delta);	
	CSplitterControl::ChangeHeight(&m_lcevent, -delta, CW_BOTTOMALIGN);	

	CRect rcEvent, rcText;
	m_lcevent.GetWindowRect(&rcEvent);
	ScreenToClient(&rcEvent);
	GetDlgItem(IDC_ST_EVENT)->GetWindowRect(&rcText);
	GetDlgItem(IDC_ST_EVENT)->MoveWindow(rcEvent.left, rcEvent.top - 20, rcText.Width(), rcText.Height());

	Invalidate();
	UpdateWindow();
}

int CViewMonitor::GetAlarmIcon(long logClass, long logDetail)
{
	int nIcon = ALARM_CLASS_UNKNOWN;

	if(logClass > 0 && logClass < 10)
	{
		return nIcon;
	}
	
	switch(logClass) 
	{
		case 100: // Medical Alarm
			nIcon = ALARM_CLASS_MEDICAL; break;
		case 110: // Fire Alarms
			nIcon = ALARM_CLASS_FIRE; break;
		case 120: // Panics Alarms
			nIcon = ALARM_CLASS_PANIC; break;
		case 130: // Burglar Alarms
			nIcon = ALARM_CLASS_BURFLAR; break;
		case 140: // General Alarms
			nIcon = ALARM_CLASS_GENERAL; break;
		case 150: // 24H Non-Burglary
		case 160: // 24H Non-Burglary
			nIcon = ALARM_CLASS_UNKNOWN; break;
		case 200: // Fire Supervisory
		case 210: // Fire Supervisory
			nIcon = ALARM_CLASS_FIRE_SUPER; break;
		case 300: // System Trouble
		case 310: // System Trouble
			nIcon = ALARM_CLASS_SYSTEM_TROUBLE; break;
		case 320: // Sounder/Relay Troubles
			nIcon = ALARM_CLASS_SOUNDER_TROUBLE; break;
		case 330: // System Peripheral Troubles
		case 340:
			nIcon = ALARM_CLASS_PERIPHERAL_TROUBLE; break;
		case 350: // Communication Troubles
		case 360:
			nIcon = ALARM_CLASS_COMMUNICAION_TROUBLE; break;
		case 370: // Protection Loop Trouble
			nIcon = ALARM_CLASS_PROTECTION_TROUBLE; break;
		case 380: // Sensor Trouble
			nIcon = ALARM_CLASS_SENSOR_TROUBLE; break;
		case 400: // Open/Close
			nIcon = ALARM_CLASS_OPEN_CLOSE; break;
		case 410: // Remote Access
			nIcon = ALARM_CLASS_REMOTE_ACCESS; break;
		case 420: // Access Control
			nIcon = ALARM_CLASS_ACCESS_CONTROL; break;
		case 500: // System Disable
		case 510:
			nIcon = ALARM_CLASS_SYSTEM_DISABLE; break;
		case 520: // Sounder/Relay Disable
			nIcon = ALARM_CLASS_SOUNDER_DISABLE; break;
		case 530: // System Peripheral
		case 540: 
			nIcon = ALARM_CLASS_PERIPHERAL_DISABLE; break;
		case 550: // Communication Disable
		case 560:
			nIcon = ALARM_CLASS_COMMUNICATION_DISABLE; break;
		case 570: // Bypasses
			nIcon = ALARM_CLASS_BYPASS; break;
		case 600: // Test/Misc.
			nIcon = ALARM_CLASS_TEST_MISC; break;
		case 700: // Test/Misc.
			nIcon = ALARM_CLASS_EXPANSION; break;
		default:
			nIcon = ALARM_CLASS_UNKNOWN;
	};

	return nIcon;

}

void CViewMonitor::OnOpenACUDoor1() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 0, 1);	
}

void CViewMonitor::OnOpenACUDoor2() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 0, 2);		
}

void CViewMonitor::OnOpenACUDoor3() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 0, 3);		
}

void CViewMonitor::OnOpenACUDoor4() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 0, 4);		
}

void CViewMonitor::OnOUnlockACUDoor1() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 1, 1);	
}

void CViewMonitor::OnOUnlockACUDoor2() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 1, 2);		
}

void CViewMonitor::OnOUnlockACUDoor3() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 1, 3);		
}

void CViewMonitor::OnOUnlockACUDoor4() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 1, 4);		
}

void CViewMonitor::OnOLockACUDoor1() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 2, 1);	
}

void CViewMonitor::OnOLockACUDoor2() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 2, 2);		
}

void CViewMonitor::OnOLockACUDoor3() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 2, 3);		
}

void CViewMonitor::OnOLockACUDoor4() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 2, 4);		
}

void CViewMonitor::OnDisarmACUDoor1() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 4, 1);	
}

void CViewMonitor::OnDisarmACUDoor2() 
{
	// TODO: Add your command handler code here
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 4, 2);		
}

void CViewMonitor::OnDisarmACUDoor3() 
{
	// TODO: Add your command handler code here
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 4, 3);		
}

void CViewMonitor::OnDisarmACUDoor4() 
{
	// TODO: Add your command handler code here
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 4, 4);		
}

void CViewMonitor::OnArmACUDoor1() 
{
	// TODO: Add your command handler code here
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 3, 1);		
}

void CViewMonitor::OnArmACUDoor2() 
{
	// TODO: Add your command handler code here
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 3, 2);		
}

void CViewMonitor::OnArmACUDoor3() 
{
	// TODO: Add your command handler code here
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 3, 3);		
}

void CViewMonitor::OnArmACUDoor4() 
{
	// TODO: Add your command handler code here
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	// E-Map으로 보내서 처리함.
	((CViewMapImage*)theApp.pChildView[VIEW_MAPIMAGE])->SendDoorOpenCommand(atol(strId), sc.logon.uid, 3, 4);		
}

void CViewMonitor::OnAcuDetailStatus() 
{
	// TODO: Add your command handler code here
	
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;
	CString	strId = m_lcterminal.GetItemText(nItem, TSL_TERMINAL);

	/*
	CACUDetailStatusDlg dlg;
	dlg.m_TerminalID = atoi(strId);
	dlg.m_strTerminal = strId;
	dlg.DoModal();
	*/

	if(m_pACUStatusDlg) 
	{
		m_pACUStatusDlg->DestroyWindow();
		SAFE_DELETE(m_pACUStatusDlg);
	}

	m_pACUStatusDlg = new CACUDetailStatusDlg(this);
	m_pACUStatusDlg->m_TerminalID = atoi(strId);
	m_pACUStatusDlg->m_strTerminal = strId;
	m_pACUStatusDlg->Create(CACUDetailStatusDlg::IDD, GetDesktopWindow());
	m_pACUStatusDlg->ShowWindow(SW_SHOW);

}


LRESULT CViewMonitor::OnPingResult(WPARAM wParam, LPARAM lParam)
{

	PING_RESULT pngResult;
	memcpy(&pngResult, (PING_RESULT*)wParam, sizeof(PING_RESULT));
	int nIcon = 0;
	CString strReplay;
	char szTerminalID[SIZE_TERMINALIDSTR];
	char tFormat[100];
	sprintf(tFormat, "%%0%dd", sc.tidCipher);
	sprintf(szTerminalID, tFormat, pngResult.key);

	if(pngResult.time <= 50)
		nIcon = 19;	//4칸
	else if( pngResult.time <= 100 )
		nIcon = 18;
	else if( pngResult.time <= 500 )
		nIcon = 17;
	else
		nIcon = 16;
		
	if(pngResult.err != PINGERR_NONE || IsGateConnection(szTerminalID) == FALSE) 
	{
		nIcon = 15; // None
		strReplay = "";
	}
	else
	{
		strReplay.Format("%d", pngResult.time);
		strReplay += "ms";
	}
	
	int nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, szTerminalID, LVFI_PARTIAL);
	if(nItem >= 0)
	{
		//m_lcterminal.SetItem(nItem, TSL_TRAFFIC, LVIF_IMAGE | LVIF_TEXT, strReplay, nIcon, NULL, LVIS_STATEIMAGEMASK, 0);	
		m_lcterminal.SetItem(nItem, TSL_TRAFFIC, LVIF_IMAGE, NULL, nIcon, NULL, LVIS_STATEIMAGEMASK, 0);	
		m_lcterminal.SetItemText(nItem, TSL_TRAFFIC, strReplay);
	}
	return 0;
}


void CViewMonitor::OnACUStatusWindowClosed(WPARAM wParam, LPARAM nIndex)
{
	if(m_pACUStatusDlg) SAFE_DELETE(m_pACUStatusDlg);
}

//DVR
void CViewMonitor::ExcuteDVRPlayer(int tid, int year, int month, int day, int hour, int minute, int second) 
{
	// TODO: Add your control notification handler code here
	
	BOOL rc = FALSE;

	STARTUPINFO si = { 0 };
	si.cb = sizeof(si);
	si.dwFlags = STARTF_USESHOWWINDOW;
	si.wShowWindow = SW_SHOW;// SW_HIDE;
	
	PROCESS_INFORMATION pi = { 0 };
	char  szCmdLine[1024];
	
	char m_szProgramDir[MAX_PATH+1];
	if(GetProgramDirectory(m_szProgramDir) == FALSE)
	sprintf(m_szProgramDir, ".\\");
	sprintf(szCmdLine, "%sDVRPlayer.exe", m_szProgramDir);

	rc = ::CreateProcess(NULL, (LPTSTR)szCmdLine, NULL, NULL, FALSE, 
		NORMAL_PRIORITY_CLASS, NULL, NULL, &si, &pi);
	
	// close process and thread handles now (app will continue to run)
	if (pi.hProcess)
		::CloseHandle(pi.hProcess);
	if (pi.hThread)
		::CloseHandle(pi.hThread);

	Sleep(200);

	stDVRConfig m_dvrConfig;
	
	TERMINAL_DVR_INFO *pTerminalDVRInfo = theApp.m_mapTerminalDVRInfo[tid];
	if(pTerminalDVRInfo)
	{			
		DVRINFO *pDVRInfo = theApp.m_mapDVRInfo[pTerminalDVRInfo->dvrID];
		if(pDVRInfo)
		{
			strcpy(m_dvrConfig.ip , pDVRInfo->dvrIP);
			m_dvrConfig.port = pDVRInfo->dvrPort;
			strcpy(m_dvrConfig.id , pDVRInfo->dvrLoginID);
			strcpy(m_dvrConfig.pwd , pDVRInfo->dvrLoginPW);

			COleDateTime evtTime;
			evtTime.SetDateTime(year, month, day, hour, minute, second);
			evtTime -= COleDateTimeSpan (0, 0, 0, pDVRInfo->prevTime);			

			m_dvrConfig.ti.year = evtTime.GetYear();
			m_dvrConfig.ti.mon = evtTime.GetMonth();
			m_dvrConfig.ti.day = evtTime.GetDay();
			m_dvrConfig.ti.hour = evtTime.GetHour();
			m_dvrConfig.ti.min = evtTime.GetMinute();
			m_dvrConfig.ti.sec = evtTime.GetSecond();
			m_dvrConfig.ti.dummy = 0;

			m_dvrConfig.channel[0] = pTerminalDVRInfo->chnl[0];
			m_dvrConfig.channel[1] = pTerminalDVRInfo->chnl[1];

			COPYDATASTRUCT cds;
			cds.dwData = WM_DVR_START;
			cds.cbData = sizeof(stDVRConfig);
			cds.lpData = &m_dvrConfig;
			
			CString strCaption;
			strCaption.Format("DVRPlayer");
			HWND hWndTemp = ::FindWindow(NULL, strCaption);
			
			if(::IsWindow(hWndTemp))
			{
				::SendMessage(hWndTemp, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
			}
		}	
	}
}
//~DVR

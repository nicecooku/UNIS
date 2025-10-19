// FSControlDlg.cpp : implementation file
//

#include "stdafx.h"
#include "FSControl.h"
#include "FSControlDlg.h"
#include "Util.h"

#include <winsvc.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

char myComputerName[MAX_COMPUTERNAME_LENGTH + 1];
/////////////////////////////////////////////////////////////////////////////
// CFSControlDlg dialog

CFSControlDlg::CFSControlDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CFSControlDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CFSControlDlg)
	m_statusUNIS = _T("");
	m_statusUDB = _T("");
	//}}AFX_DATA_INIT
	m_TrayIcon = NULL;
}

void CFSControlDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CFSControlDlg)
	DDX_Text(pDX, IDC_STATUS_UNIS, m_statusUNIS);
	DDX_Text(pDX, IDC_STATUS_UDB, m_statusUDB);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CFSControlDlg, CDialog)
	//{{AFX_MSG_MAP(CFSControlDlg)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_START_UNIS, OnStartUNIS)
	ON_BN_CLICKED(IDC_START_UDB, OnStartUDB)
	ON_BN_CLICKED(IDC_STOP_UNIS, OnStopUNIS)
	ON_BN_CLICKED(IDC_STOP_UDB, OnStopUDB)
	ON_BN_CLICKED(IDC_AUTO_START_UDB, OnAutoStartUDB)
	ON_WM_SIZE()
	ON_COMMAND(ID_MENU_ACTIVE, OnMenuActive)
	ON_BN_CLICKED(IDC_SET_SERVICE_LOGON_UDB, OnSetServiceLogonUDB)
	ON_BN_CLICKED(IDC_AUTO_START_UNIS, OnAutoStartUNIS)
	ON_BN_CLICKED(IDC_SET_SERVICE_LOGON_UNIS, OnSetServiceLogonUNIS)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CFSControlDlg message handlers

BOOL CFSControlDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	InitW32();

	UDB_ServiceName.Format("UDBServerService");
	UDB_ProcessClass.Format("UDBServerClasss");
	UDB_ExeFilePath.Format("%sUDBServer.exe", theApp.strInstallFold);

	UNIS_ServiceName.Format("UNIS_Server");
	UNIS_ProcessClass.Format("UNIS_ServerClass");
	UNIS_ExeFilePath.Format("%sUNIS_Server.exe", theApp.strInstallFold);

	statusServiceUNIS = 0; // Error
	statusServiceUDB = 0; // Error

	DWORD dwSize = sizeof myComputerName;
	GetComputerName(myComputerName, &dwSize);

	((CButton*)GetDlgItem(IDC_AUTO_START_UNIS))->SetCheck(TRUE);
	bAutoStartUNIS = true;
	((CButton*)GetDlgItem(IDC_AUTO_START_UDB))->SetCheck(TRUE);
	bAutoStartUDB = true;

	((CButton*)GetDlgItem(IDC_SET_SERVICE_LOGON_UNIS))->SetCheck(FALSE);
	bSetServiceLogonUNIS = false;
	((CButton*)GetDlgItem(IDC_SET_SERVICE_LOGON_UDB))->SetCheck(FALSE);
	bSetServiceLogonUDB = false;

	jobTypeUNIS = JOB_READY;
	jobTypeUDB = JOB_READY;

	// UNIS 상태 얻기
	GetDlgItem(IDC_START_UNIS)->EnableWindow(FALSE);
	GetDlgItem(IDC_STOP_UNIS)->EnableWindow(FALSE);
	cntTimerUNIS = 0;
	SetTimer(TIMER_UNIS_STATUS, 1000, NULL); // 초단위로 UNIS 상태 얻기

	// UDB 상태 얻기
	GetDlgItem(IDC_START_UDB)->EnableWindow(FALSE);
	GetDlgItem(IDC_STOP_UDB)->EnableWindow(FALSE);
	cntTimerUDB = 0;
	SetTimer(TIMER_UDB_STATUS, 1000, NULL); // 초단위로 UDB 상태 얻기

	return TRUE;  // return TRUE  unless you set the focus to a control
}

BOOL CFSControlDlg::DestroyWindow() 
{
	WSACleanup();
	if(m_TrayIcon != NULL) delete m_TrayIcon;

	return CDialog::DestroyWindow();
}

void CFSControlDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_UNIS_STATUS) // UNIS Service 상태
	{
		KillTimer(TIMER_UNIS_STATUS);
		cntTimerUNIS++;
		statusServiceUNIS = GetServiceStatus(UNIS_ServiceName);
		m_statusUNIS = GetStatusString(statusServiceUNIS, cntTimerUNIS);
		UpdateData(FALSE);
		if(statusServiceUNIS == 0) // Error
		{
			message_output("Fail to get service status.!!!");
			return;
		}
		else if(statusServiceUNIS == 1) // Uninstall
		{
			message_output("UNIS is not installed.!!!");
			return;
		}
		else if(statusServiceUNIS == 2 || statusServiceUNIS == 3) // Processing, Running
		{
		}
		else if(statusServiceUNIS == 4) // Stopped
		{
		}
		else if(statusServiceUNIS == 5) // Paused
		{
		}
		else // Panding 중임 ==> 좀더 기둘려
		{
		}

		// Job Process 진행
		if(jobTypeUNIS == JOB_READY)
		{
			if(statusServiceUNIS == 2 || statusServiceUNIS == 3) // Processing, Running
			{
				GetDlgItem(IDC_START_UNIS)->EnableWindow(FALSE);
				GetDlgItem(IDC_STOP_UNIS)->EnableWindow(TRUE);
			}
			else if(statusServiceUNIS == 4) // Stopped
			{
				GetDlgItem(IDC_START_UNIS)->EnableWindow(TRUE);
				GetDlgItem(IDC_STOP_UNIS)->EnableWindow(FALSE);
			}
			// UNIS Holding Check
			bool bWatchDog = GetWatchDogEnableUNIS(bSetServiceLogonUNIS);
			if(bWatchDog)
			{
				CString str;
				str = GetWatchDogValueUNIS(bSetServiceLogonUNIS);
				if(strLastRegistUNIS != str)
				{
					if(cntTimerUNIS > TIMEOUT_UNIS_MESSAGE) // UNIS는 1분 이상이면 일단 로그기록해 둠 ==> by kks
					{
						m_statusUNIS.Format("UNIS : Waiting Process.(%d)", cntTimerUNIS);
						message_output(m_statusUNIS);
						UpdateData(FALSE);
					}
					strLastRegistUNIS = str;
					cntTimerUNIS = 0;
				}

				if(cntTimerUNIS > TIMEOUT_UNIS_HOLDING) // 지정시간 Holding ==> Service Stop
				{
					m_statusUNIS.Format("UNIS : Holding Process.(%d)", cntTimerUNIS);
					message_output(m_statusUNIS);
					UpdateData(FALSE);
					OnStopUNIS();
				}
			}
			else
			{
				cntTimerUNIS = 0;
			}

			if(bAutoStartUNIS && jobTypeUNIS == JOB_READY && statusServiceUNIS == 4) // 자동 실행함.
			{
				OnStartUNIS();
			}
		}
		else if(jobTypeUNIS == JOB_START)
		{
			if(cntTimerUNIS > TIMEOUT_START_ERROR) // 5분간 타임아웃 대기
			{
				m_statusUNIS = "UNIS : Start Process Time Out";
				message_output(m_statusUNIS);
				UpdateData(FALSE);
				jobTypeUNIS = JOB_READY;
			}
			if(statusServiceUNIS == 4) // Service Stopped ==> Start
			{
				if(!FindBackgroundProcess(UNIS_ServiceName)) // BK Process 멈추고나서 실행
				{
					if(!ServiceStart(UNIS_ServiceName))
					{
						// 서비스 중단상태
						GetDlgItem(IDC_START_UNIS)->EnableWindow(TRUE);
						m_statusUNIS = "Fail to start service.!!!";
						message_output(m_statusUNIS);
						UpdateData(FALSE);
						jobTypeUNIS = JOB_READY;
					}
				}
			}
			else if(statusServiceUNIS == 3) // Running ==> 작업완료
			{
				GetDlgItem(IDC_STOP_UNIS)->EnableWindow(TRUE);
				cntTimerUNIS = 0;
				jobTypeUNIS = JOB_READY;
			}
		}
		else if(jobTypeUNIS == JOB_STOP)
		{
			if(cntTimerUNIS > TIMEOUT_STOP_ERROR) // 5분간 타임아웃 대기
			{
				m_statusUNIS = "UNIS : Stop Process Time Out";
				message_output(m_statusUNIS);
				UpdateData(FALSE);
				jobTypeUNIS = JOB_READY;
			}
			if(statusServiceUNIS == 2) // Backgroud Process
			{
				RemoveProcess(m_hWnd, UNIS_ProcessClass);
			}
			if(statusServiceUNIS == 3) // Running ==> 작업완료
			{
				ServiceStop(UNIS_ServiceName);
			}
			if(statusServiceUNIS == 4) // Service Stopped ==> 작업완료
			{
				GetDlgItem(IDC_START_UNIS)->EnableWindow(TRUE);
				cntTimerUNIS = 0;
				jobTypeUNIS = JOB_READY;
			}
		}
		SetTimer(TIMER_UNIS_STATUS, 1000, NULL);
	}
	
	if(nIDEvent == TIMER_UDB_STATUS) // UDB Service 상태
	{
		KillTimer(TIMER_UDB_STATUS);
		cntTimerUDB++;
		statusServiceUDB = GetServiceStatus(UDB_ServiceName);
		m_statusUDB = GetStatusString(statusServiceUDB, cntTimerUDB);
		UpdateData(FALSE);
		if(statusServiceUDB == 0) // Error
		{
			message_output("Fail to get service status.!!!");
			return;
		}
		else if(statusServiceUDB == 1) // Uninstall
		{
			message_output("UDB is not installed.!!!");
			return;
		}
		else if(statusServiceUDB == 2 || statusServiceUDB == 3) // Processing, Running
		{
		}
		else if(statusServiceUDB == 4) // Stopped
		{
		}
		else if(statusServiceUDB == 5) // Paused
		{
		}
		else // Panding 중임 ==> 좀더 기둘려
		{
		}

		// Job Process 진행
		if(jobTypeUDB == JOB_READY)
		{
			if(statusServiceUDB == 2 || statusServiceUDB == 3) // Processing, Running
			{
				GetDlgItem(IDC_START_UDB)->EnableWindow(FALSE);
				GetDlgItem(IDC_STOP_UDB)->EnableWindow(TRUE);
			}
			else if(statusServiceUDB == 4) // Stopped
			{
				GetDlgItem(IDC_START_UDB)->EnableWindow(TRUE);
				GetDlgItem(IDC_STOP_UDB)->EnableWindow(FALSE);
			}
			// UDB Holding Check
			bool bWatchDog = GetWatchDogEnableUDB(bSetServiceLogonUDB);
			if(bWatchDog)
			{
				CString str;
				str = GetWatchDogValueUDB(bSetServiceLogonUDB);
				if(strLastRegistUDB != str)
				{
					if(cntTimerUDB > TIMEOUT_UDB_MESSAGE) // UDB는 30초 이상이면 일단 로그기록해 둠 ==> by kks 
					{
						m_statusUDB.Format("UDB : Waiting Process.(%d)", cntTimerUDB);
						message_output(m_statusUDB);
						UpdateData(FALSE);
					}
					strLastRegistUDB = str;
					cntTimerUDB = 0;
				}

				if(cntTimerUDB > TIMEOUT_UDB_HOLDING) // 지정시간 Holding ==> Service Stop
				{
					m_statusUDB.Format("UDB : Holding Process.(%d)", cntTimerUDB);
					message_output(m_statusUDB);
					UpdateData(FALSE);
					OnStopUDB();
				}
			}
			else
			{
				cntTimerUDB = 0;
			}

			if(bAutoStartUDB && jobTypeUDB == JOB_READY && statusServiceUDB == 4) // 자동 실행함.
			{
				OnStartUDB();
			}
		}
		else if(jobTypeUDB == JOB_START)
		{
			if(cntTimerUDB > TIMEOUT_START_ERROR) // 5분간 타임아웃 대기
			{
				m_statusUDB = "UDB : Start Process Time Out";
				message_output(m_statusUDB);
				UpdateData(FALSE);
				jobTypeUDB = JOB_READY;
			}
			if(statusServiceUDB == 4) // Service Stopped ==> Start
			{
				if(!FindBackgroundProcess(UDB_ServiceName)) // BK Process 멈추고나서 실행
				{
					if(!ServiceStart(UDB_ServiceName))
					{
						// 서비스 중단상태
						GetDlgItem(IDC_START_UDB)->EnableWindow(TRUE);
						m_statusUDB = "Fail to start service.!!!";
						message_output(m_statusUDB);
						UpdateData(FALSE);
						jobTypeUDB = JOB_READY;
					}
				}
			}
			else if(statusServiceUDB == 3) // Running ==> 작업완료
			{
				GetDlgItem(IDC_STOP_UDB)->EnableWindow(TRUE);
				cntTimerUDB = 0;
				jobTypeUDB = JOB_READY;
			}
		}
		else if(jobTypeUDB == JOB_STOP)
		{
			if(cntTimerUDB > TIMEOUT_STOP_ERROR) // 5분간 타임아웃 대기
			{
				m_statusUDB = "UDB : Stop Process Time Out";
				message_output(m_statusUDB);
				UpdateData(FALSE);
				jobTypeUDB = JOB_READY;
			}
			if(statusServiceUDB == 2) // Backgroud Process
			{
				RemoveProcess(m_hWnd, UDB_ProcessClass);
			}
			if(statusServiceUDB == 3) // Running ==> 작업완료
			{
				ServiceStop(UDB_ServiceName);
			}
			if(statusServiceUDB == 4) // Service Stopped ==> 작업완료
			{
				GetDlgItem(IDC_START_UDB)->EnableWindow(TRUE);
				cntTimerUDB = 0;
				jobTypeUDB = JOB_READY;
			}
		}
		SetTimer(TIMER_UDB_STATUS, 1000, NULL);
	}
	CDialog::OnTimer(nIDEvent);
}

void CFSControlDlg::OnStartUNIS() 
{
	GetDlgItem(IDC_START_UNIS)->EnableWindow(FALSE);
	GetDlgItem(IDC_STOP_UNIS)->EnableWindow(FALSE);

	message_output("Try UNIS Service Start.!!!!");

	jobTypeUNIS = JOB_START;
	cntTimerUNIS = 0;
}

void CFSControlDlg::OnStartUDB() 
{
	GetDlgItem(IDC_START_UDB)->EnableWindow(FALSE);
	GetDlgItem(IDC_STOP_UDB)->EnableWindow(FALSE);

	message_output("Try UDB Service Start.!!!!");

	jobTypeUDB = JOB_START;
	cntTimerUDB = 0;
}

void CFSControlDlg::OnStopUNIS() 
{
	GetDlgItem(IDC_START_UNIS)->EnableWindow(FALSE);
	GetDlgItem(IDC_STOP_UNIS)->EnableWindow(FALSE);

	message_output("Try UNIS Service Stop.!!!!");

	cntTimerUNIS = 0;
	jobTypeUNIS = JOB_STOP;
}

void CFSControlDlg::OnStopUDB() 
{
	GetDlgItem(IDC_START_UDB)->EnableWindow(FALSE);
	GetDlgItem(IDC_STOP_UDB)->EnableWindow(FALSE);

	message_output("Try UDB Service Stop.!!!!");

	cntTimerUDB = 0;
	jobTypeUDB = JOB_STOP;
}

void CFSControlDlg::OnAutoStartUNIS() 
{
	if(((CButton*)GetDlgItem(IDC_AUTO_START_UNIS))->GetCheck() == 0) bAutoStartUNIS = false;
	else bAutoStartUNIS = true;
}

void CFSControlDlg::OnAutoStartUDB() 
{
	if(((CButton*)GetDlgItem(IDC_AUTO_START_UDB))->GetCheck() == 0) bAutoStartUDB = false;
	else bAutoStartUDB = true;
}

void CFSControlDlg::OnSize(UINT nType, int cx, int cy) 
{
	CDialog::OnSize(nType, cx, cy);
	if(nType == SIZE_MINIMIZED)
	{
		TrayIcon();
	}
}

void CFSControlDlg::TrayIcon() 
{
	// TODO: Add your control notification handler code here
	if(m_TrayIcon == NULL)
	{
		m_TrayIcon = new CSystemTray;
		if(m_TrayIcon->Create(NULL,               // Parent window
                              WM_ICON_NOTIFY,     // Icon notify message to use
                              _T("UNIS_Control"), // tooltip
							  ::LoadIcon(AfxGetApp()->m_hInstance, MAKEINTRESOURCE(IDR_MAINFRAME)),  // Icon to use
                              IDR_POPUP_MENU))    // ID of tray icon
		{
			m_TrayIcon->SetMenuDefaultItem(0, TRUE);
		}
		else
		{
			delete m_TrayIcon;
			m_TrayIcon = NULL;
			return;
		}
	}

	ShowWindow(SW_HIDE);
}

void CFSControlDlg::OnMenuActive() 
{
	ShowWindow(SW_NORMAL);
}

void CFSControlDlg::OnSetServiceLogonUDB() 
{
	if(((CButton*)GetDlgItem(IDC_SET_SERVICE_LOGON_UDB))->GetCheck() == 0) bSetServiceLogonUDB = false;
	else bSetServiceLogonUDB = true;
}


void CFSControlDlg::OnSetServiceLogonUNIS() 
{
	if(((CButton*)GetDlgItem(IDC_SET_SERVICE_LOGON_UNIS))->GetCheck() == 0) bSetServiceLogonUNIS = false;
	else bSetServiceLogonUNIS = true;
}

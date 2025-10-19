// UDBTest.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "UDBTest.h"
#include "UDBTestDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CUDBTestApp

BEGIN_MESSAGE_MAP(CUDBTestApp, CWinApp)
	//{{AFX_MSG_MAP(CUDBTestApp)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG
	ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUDBTestApp construction

CUDBTestApp::CUDBTestApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CUDBTestApp object

CUDBTestApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CUDBTestApp initialization

BOOL CUDBTestApp::InitInstance()
{
	AfxEnableControlContainer();

	// Standard initialization
	// If you are not using these features and wish to reduce the size
	//  of your final executable, you should remove from the following
	//  the specific initialization routines you do not need.

#ifdef _AFXDLL
	Enable3dControls();			// Call this when using MFC in a shared DLL
#else
	Enable3dControlsStatic();	// Call this when linking to MFC statically
#endif

	// Standard initialization
#ifdef _IPV6
	// IPV6 사용을 위해 winsock library 2.x를 로드한다. winsock 2.x를 사용하기 위해서는 ws2_32.lib 를 로드해야한다.
	WSADATA          wsd;
	if (WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		log_message("Fail to WSAStartup.!!!");
		return FALSE;
	}
#else
	if(!AfxSocketInit())  // Your addition starts here
	{
	    return FALSE;
	}
#endif

	CUDBTestDlg dlg;
	m_pMainWnd = &dlg;
	int nResponse = dlg.DoModal();
	if (nResponse == IDOK)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with OK
	}
	else if (nResponse == IDCANCEL)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with Cancel
	}

	// Since the dialog has been closed, return FALSE so that we exit the
	//  application, rather than start the application's message pump.
	return FALSE;
}

// TerminalFinder.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "TerminalFinder.h"
#include "TerminalFinderDlg.h"
#include "SEED256.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderApp

BEGIN_MESSAGE_MAP(CTerminalFinderApp, CWinApp)
	//{{AFX_MSG_MAP(CTerminalFinderApp)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG
	ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderApp construction

CTerminalFinderApp::CTerminalFinderApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CTerminalFinderApp object

CTerminalFinderApp theApp;
// Seed
BYTE		g_pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
				 0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
DWORD		g_pdwRoundKey[48];
/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderApp initialization

BOOL CTerminalFinderApp::InitInstance()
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
	SeedRoundKey(g_pdwRoundKey, g_pbUserKey);	

	WSADATA wsaData;
	if(WSAStartup(MAKEWORD(2,2), &wsaData) != 0)
	{
//		ErrorMessage(hWnd, "WSAStartup() Failure!!!", WSAGetLastError());
		return FALSE;
	}

	CTerminalFinderDlg dlg;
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

int CTerminalFinderApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	WSACleanup();
	return CWinApp::ExitInstance();
}

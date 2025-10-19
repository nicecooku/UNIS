// ConvertDB.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "ConvertDB.h"
#include "ConvertDBDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CConvertDBApp

BEGIN_MESSAGE_MAP(CConvertDBApp, CWinApp)
	//{{AFX_MSG_MAP(CConvertDBApp)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG
	ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CConvertDBApp construction

CConvertDBApp::CConvertDBApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CConvertDBApp object

CConvertDBApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CConvertDBApp initialization

BOOL CConvertDBApp::InitInstance()
{
	// Standard initialization
	// If you are not using these features and wish to reduce the size
	//  of your final executable, you should remove from the following
	//  the specific initialization routines you do not need.

#ifdef _AFXDLL
	Enable3dControls();			// Call this when using MFC in a shared DLL
#else
	Enable3dControlsStatic();	// Call this when linking to MFC statically
#endif

   // Create Critical Section
	InitializeCriticalSection(&g_dbcs_UNIS_CUR);
   InitializeCriticalSection(&g_dbcs_UNIS_EXT);

	CConvertDBDlg dlg;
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

int CConvertDBApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	if(g_hdbc_UNIS_CUR)
	{
		SQLDisconnect(g_hdbc_UNIS_CUR);
		SQLFreeConnect(g_hdbc_UNIS_CUR);
		g_hdbc_UNIS_CUR = NULL;
	}
	if(hEnv_UNIS_CUR)
	{
		SQLFreeEnv(hEnv_UNIS_CUR);
		hEnv_UNIS_CUR = NULL;
	}
	
   DeleteCriticalSection(&g_dbcs_UNIS_CUR);

   if(g_hdbc_UNIS_EXT)
	{
		SQLDisconnect(g_hdbc_UNIS_EXT);
		SQLFreeConnect(g_hdbc_UNIS_EXT);
		g_hdbc_UNIS_EXT = NULL;
	}
	if(hEnv_UNIS_EXT)
	{
		SQLFreeEnv(hEnv_UNIS_EXT);
		hEnv_UNIS_EXT = NULL;
	}
	
   DeleteCriticalSection(&g_dbcs_UNIS_EXT);
   
	return CWinApp::ExitInstance();
}

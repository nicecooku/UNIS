// FSControl.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "FSControl.h"
#include "FSControlDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CFSControlApp

BEGIN_MESSAGE_MAP(CFSControlApp, CWinApp)
	//{{AFX_MSG_MAP(CFSControlApp)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG
	ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CFSControlApp construction

CFSControlApp::CFSControlApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CFSControlApp object

CFSControlApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CFSControlApp initialization

BOOL CFSControlApp::InitInstance()
{
	// Single Program Process
	BOOL bFound = FALSE;
    HANDLE hMutexOneInstance = CreateMutex(NULL,TRUE,_T("UNIS_Control_Mutex"));
    if(GetLastError() == ERROR_ALREADY_EXISTS)
        bFound = TRUE;
    if(hMutexOneInstance) 
        ReleaseMutex(hMutexOneInstance);
    if(bFound == TRUE) return FALSE;

#ifdef _AFXDLL
	Enable3dControls();			// Call this when using MFC in a shared DLL
#else
	Enable3dControlsStatic();	// Call this when linking to MFC statically
#endif

	if(!GetUNISDirectory(strInstallFold))
	{
		AfxMessageBox("Fail to get UNIS Installed Fold.!!!");
		return FALSE;
	}

	CFSControlDlg dlg;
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

	return FALSE;
}

BOOL CFSControlApp::GetUNISDirectory(char * pszDir)
{
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szPath[MAX_PATH+1]; ZeroMemory(szPath, sizeof szPath);

	if(RegOpenKey(HKEY_LOCAL_MACHINE, _T("SOFTWARE\\UNIS"), &hKey) == ERROR_SUCCESS)
	{
		RegQueryValueEx(hKey, "PATH", NULL, &dwType, (LPBYTE)szPath, &dwSize);
		RegCloseKey(hKey);
		if(szPath[strlen(szPath)-1] != '\\') strcat(szPath, "\\");
		strcpy(pszDir, szPath);
		return TRUE;
	}
	return FALSE;
}


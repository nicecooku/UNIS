// ServiceManager.h : main header file for the SERVICEMANAGER application
//

#if !defined(AFX_SERVICEMANAGER_H__E681873A_A3F2_432C_AE4F_99935FD9A3AF__INCLUDED_)
#define AFX_SERVICEMANAGER_H__E681873A_A3F2_432C_AE4F_99935FD9A3AF__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols
#include "PreDefine.h"		// Pre Define symbols
#include "ListenSocket.h"
#include "ClientSocket.h"
/////////////////////////////////////////////////////////////////////////////
// CServiceManagerApp:
// See ServiceManager.cpp for the implementation of this class
//

class CServiceManagerApp : public CWinApp
{
public:
	CRITICAL_SECTION	m_cs;

	BOOL	m_bDebugMessage;

	char	m_szAppVersion[SIZE_APP_VERSION+1];

	char m_szInstallDir[MAX_PATH + 1];
	char m_szINIPath[MAX_PATH+1];
	
	BOOL m_bAutoStartUNIS;
	BOOL m_bSetStopUNIS;

	BOOL m_bAutoStartUDB;
	BOOL m_bSetStopUDB;

	BOOL m_bAutoStartCMD;
	BOOL m_bSetStopCMD;

	BOOL m_bAutoStartWORK;
	BOOL m_bSetStopWORK;

	//DB 정보 변경으로 인한 처리관련 변수
	BOOL m_bDBChange;		//DB 정보 변경 여부
	BOOL m_bAllServiceRestart;

	CListenSocket *	m_pListenSocket;
	long			m_ListenPort;
	int				m_nSocketCount;
	bool			bDebugSocket;
	bool			bDebugDatabase;

	BYTE	statusServiceUNIS;
	BYTE	statusServiceUDB;
	BYTE	statusServiceCMD;
	BYTE	statusServiceWORK;

public:
	BOOL GetProgramDirectory(char *pszDir);
	CServiceManagerApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CServiceManagerApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CServiceManagerApp)
	afx_msg void OnAppAbout();
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

extern CServiceManagerApp theApp;

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SERVICEMANAGER_H__E681873A_A3F2_432C_AE4F_99935FD9A3AF__INCLUDED_)

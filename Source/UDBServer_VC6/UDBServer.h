// UDBServer.h : main header file for the UDBSERVER application
//

#if !defined(AFX_UDBSERVER_H__341233BD_D662_4504_93F5_1B36ACFC603D__INCLUDED_)
#define AFX_UDBSERVER_H__341233BD_D662_4504_93F5_1B36ACFC603D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "../Common/UDBClient/UDBDefine.h"
#include "PreDefine.h"
#include "ListenSocket.h"
#include "ClientSocket.h"

class CMainFrame;
/////////////////////////////////////////////////////////////////////////////
// CUDBServerApp:
// See UDBServer.cpp for the implementation of this class
//

class CUDBServerApp : public CWinApp
{
public:
	CUDBServerApp();
	char			m_szAppVersion[SIZE_APP_VERSION+1];

	int CloseClientSocket(CClientSocket *pSock);

	CMainFrame		*pMainFrm;

	CListenSocket *	pListenSocket;
	UINT			nPortNumber;
	char			szInstallDir[MAX_PATH+1];
	char			szINIPath[MAX_PATH+1];
//	char			szLogFilePath[MAX_PATH+1];
	int				nSocketCount;
	bool			bDebugSocket;
	bool			bDebugDatabase;
	

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUDBServerApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CUDBServerApp)
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

extern CUDBServerApp theApp;

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UDBSERVER_H__341233BD_D662_4504_93F5_1B36ACFC603D__INCLUDED_)

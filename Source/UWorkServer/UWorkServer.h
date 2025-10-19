// UWorkServer.h : main header file for the UWORKSERVER application
//

#if !defined(AFX_UWORKSERVER_H__DF1D6B3C_71FA_478C_ADDA_6A3F00FA72C0__INCLUDED_)
#define AFX_UWORKSERVER_H__DF1D6B3C_71FA_478C_ADDA_6A3F00FA72C0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols
#include "PreDefine.h"
#include "Util.h"
#include "../Common/UDBClient/UDBClient.h"
#include "../common/UWorkProc/UWorkProc.h"
#include "../Common/Cryptography/Seed256/SEED256.h"

/////////////////////////////////////////////////////////////////////////////
// CUWorkServerApp:
// See UWorkServer.cpp for the implementation of this class
//

class CUWorkServerApp : public CWinApp
{
public:
	CUWorkServerApp();

// Overrides
	CUDBClient	udb;
	char		m_szInstallDir[MAX_PATH+1];
	char		m_szLogPath[MAX_PATH+1];
	char		m_szINIPath[MAX_PATH+1];
	bool		udbConnect;

	DWORD pdwRoundKey[48];

	DATABASE_INFO			dbMainInfo;

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUWorkServerApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CUWorkServerApp)
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

extern CUWorkServerApp theApp;
extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UWORKSERVER_H__DF1D6B3C_71FA_478C_ADDA_6A3F00FA72C0__INCLUDED_)

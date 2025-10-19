// RNativeLib.h : main header file for the RNATIVELIB DLL
//

#if !defined(AFX_RNATIVELIB_H__4DFDFABF_40F9_4A97_B3E2_01DD8C3BB33C__INCLUDED_)
#define AFX_RNATIVELIB_H__4DFDFABF_40F9_4A97_B3E2_01DD8C3BB33C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols
#include "RNativeAPI.h"
#include "PreDef.h"
#include "UWorkProc.h"
#include "Util.h"
#include "DBFunc.h"
#include "../Common/Cryptography/Seed256/SEED256.h"
/////////////////////////////////////////////////////////////////////////////
// CRNativeLibApp
// See RNativeLib.cpp for the implementation of this class
//
class CRNativeLibApp : public CWinApp
{
public:
	CRNativeLibApp();
	RNativeAPI_CALLBACK_SOCKET_SEND m_pCallbackSend;
	RNativeAPI_CALLBACK_VIEW_REQUEST m_pCallbackViewRequest;
	RNativeAPI_CALLBACK_NOTIFY m_pCallbackNotify;
	
	CUWorkProc		uwp;
	CUDBClient		udb;
	
	char	m_szUDBVersion[SIZE_APP_VERSION+1];
	DWORD	pdwRoundKey[48];
	
public:
	BOOL UDBConnect(LPCSTR pOdbcName, LPCSTR pLogonID, LPCSTR pLogonPW);
	//BOOL UDBDisconnect(CUDBClient* udb = NULL);
	BOOL UDBDisconnect();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRNativeLibApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

	//{{AFX_MSG(CRNativeLibApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////
extern CRNativeLibApp theApp;

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_RNATIVELIB_H__4DFDFABF_40F9_4A97_B3E2_01DD8C3BB33C__INCLUDED_)

// ImkeySerialManager.h : main header file for the IMKEYSERIALMANAGER application
//

#if !defined(AFX_IMKEYSERIALMANAGER_H__14D5FC45_9E33_49C2_9156_FDF6A4F7BC33__INCLUDED_)
#define AFX_IMKEYSERIALMANAGER_H__14D5FC45_9E33_49C2_9156_FDF6A4F7BC33__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CImkeySerialManagerApp:
// See ImkeySerialManager.cpp for the implementation of this class
//

#include "Predefine.h"
#include "../Common/Cryptography/Seed256/SEED256.h"
#include "../Common/UCSocketClient/UCSocketClient.h"


#define ODBCERP_NAME		"NEOE"
#define ODBCERP_ID			"NEOE"
#define ODBCERP_PW			"NEOE"

class CImkeySerialManagerApp : public CWinApp
{
public:
	BOOL ExportDBConnect();
	void GetProgramDirectory();
	void GetDatabaseInfo();
	CImkeySerialManagerApp();

	DWORD pdwRoundKey[48];
	GCS_SOCKET	cSocket, tSocket;
	GCS_INFO	gcs[GCS_TOTALCOUNT];
	char m_szAppVersion[SIZE_APP_VERSION+1];
	
	CString m_sModulePath;
	char m_szINIPath[MAX_PATH+1];	

	char m_szUDBServerIP[20];
	char m_UDBServerPort[20];

	DATABASE_INFO			dbMainInfo;
	CUDBClient				udbMain;	
	
	// Export Database
	EXPORT_DATABASE_INFO	m_ExportDbInfo;

	BOOL m_bConnect;

	char szMobileKeyUrl[256];
	char szServerDNS[256];

	char m_szUploadSynchTime[10];
	char m_szPartnerSynchTime[10];

	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CImkeySerialManagerApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CImkeySerialManagerApp)
	afx_msg void OnAppAbout();
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

extern CImkeySerialManagerApp theApp;

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_IMKEYSERIALMANAGER_H__14D5FC45_9E33_49C2_9156_FDF6A4F7BC33__INCLUDED_)

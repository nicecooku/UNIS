// CmdProcess.h : main header file for the CMDPROCESS application
//

#if !defined(AFX_CMDPROCESS_H__B57614DE_2346_4BA0_839B_6A1530BDCDE4__INCLUDED_)
#define AFX_CMDPROCESS_H__B57614DE_2346_4BA0_839B_6A1530BDCDE4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "../Common/Cryptography/AES256/Rijndael.h"
#include "../Common/Cryptography/Seed256/SEED256.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "resource.h"       // main symbols

#include "ListenSocket.h"
#include "ClientSocket.h"
/////////////////////////////////////////////////////////////////////////////
// CCmdProcessApp:
// See CmdProcess.cpp for the implementation of this class
//
class CListenSocket;
class CClientSocket;


class CCmdProcessApp : public CWinApp
{
public:

	long					m_nPollingCount;
	long					m_cid;

	long					idxProc;		// 시스템에서 유일한 Processing Index : 중복 방지위해 사용함 (1~99999999)

	// AES 암호화
	CRijndael oRijndael;

	SERVER_CONFIG			m_sc;			// 서버 설정 정보

	DATABASE_INFO			dbMainInfo;
	
	char m_szInstallDir[MAX_PATH + 1];

	GCS_INFO	gcs[GCS_TOTALCOUNT];
	GCS_SOCKET	cSocket, tSocket;


	DWORD pdwRoundKey[48];
	char	m_szAppVersion[SIZE_APP_VERSION+1];
	char				m_szINIPath[MAX_PATH+1];
	
	CUDBClient				udbMain;			// 단말기 커맨드 처리 전용 UDB (tAutoDown, tCommandDown 사용)	
	CUDBClient				udbSub;
	CUCSocketClient*		pSocket;
	
	BOOL					m_bConnect;
	BOOL					m_bLogon;
	BOOL					m_bDebugMessage;
	BOOL					m_bSend;  //대전
	
	char m_szUDBServerIP[20];
	char m_UDBServerPort[20];
	char m_szUNISServerIP[20];
	char m_UNISServerPort[20];

	char m_UDBVersion[SIZE_APP_VERSION + 1];

	long					dbSynchTime;	// 1일 1회 수행하는 DB관련 작업 수행 시각(00:00 기준 분단위 처리)
	long					nMaxCmdDown;	// tCommandDown의 최대 Command 갯수(초과시 AutoDown 처리안함)
	long					nAlterMax;

	CListenSocket *	m_pListenSocket;
	long			m_ListenPort;
	int				m_nSocketCount;
	bool			bDebugSocket;
	bool			bDebugDatabase;

public:

	BOOL GetDatabaseInfo();
	void SvrConnect();
	BOOL GetProgramDirectory(char *pszDir);
	CCmdProcessApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCmdProcessApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CCmdProcessApp)
	afx_msg void OnAppAbout();
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

extern CCmdProcessApp theApp;




/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CMDPROCESS_H__B57614DE_2346_4BA0_839B_6A1530BDCDE4__INCLUDED_)

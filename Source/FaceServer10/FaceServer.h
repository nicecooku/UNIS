// FaceServer.h : main header file for the FACESERVER application
//

#if !defined(AFX_FACESERVER_H__8846E735_406B_43EA_BBF9_FCA0E9D7124F__INCLUDED_)
#define AFX_FACESERVER_H__8846E735_406B_43EA_BBF9_FCA0E9D7124F__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "../Common/Cryptography/Seed256/SEED256.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "resource.h"       // main symbols

//#include "ListenSocket.h"
//#include "ClientSocket.h"

/////////////////////////////////////////////////////////////////////////////
// CFaceServerApp:
// See FaceServer.cpp for the implementation of this class
//

//class CListenSocket;
class CClientSocket;

class CFaceServerApp : public CWinApp
{
public:
	//Config
	long				m_nFaceServerAuth;
	char				m_szFaceSerial[40 + 1];

	long				m_nPollingCount;
	long				m_cid;
	long				idxProc;
	SERVER_CONFIG			m_sc;			// 서버 설정 정보
	
	DATABASE_INFO			dbMainInfo;
	
	char m_szInstallDir[MAX_PATH + 1];
	
	GCS_INFO	gcs[GCS_TOTALCOUNT];
	GCS_SOCKET	cSocket, tSocket;
	
	
	DWORD pdwRoundKey[48];
	char	m_szAppVersion[SIZE_APP_VERSION+1];
	char				m_szINIPath[MAX_PATH+1];
	
	CUDBClient				udbMain;			// 단말기 커맨드 처리 전용 UDB (tAutoDown, tCommandDown 사용)	
	CUCSocketClient*		pSocket;
	
	BOOL					m_bUserLoad;
	BOOL					m_bConnect;
	BOOL					m_bLogon;
	BOOL					m_bDebugMessage;
	
	char m_szUDBServerIP[20];
	char m_UDBServerPort[20];
	char m_szUNISServerIP[20];
	char m_UNISServerPort[20];
	
	char m_UDBVersion[SIZE_APP_VERSION + 1];
	
	long					dbSynchTime;	// 1일 1회 수행하는 DB관련 작업 수행 시각(00:00 기준 분단위 처리)
	long					nMaxCmdDown;	// tCommandDown의 최대 Command 갯수(초과시 AutoDown 처리안함)
	
//	CListenSocket *	m_pListenSocket;
	long			m_ListenPort;
	int				m_nSocketCount;
	bool			bDebugSocket;
	bool			bDebugDatabase;

	
	BOOL GetDatabaseInfo();
	void SvrConnect();
	BOOL GetProgramDirectory(char *pszDir);
	CFaceServerApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CFaceServerApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CFaceServerApp)
	afx_msg void OnAppAbout();
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};
extern CFaceServerApp theApp;

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_FACESERVER_H__8846E735_406B_43EA_BBF9_FCA0E9D7124F__INCLUDED_)

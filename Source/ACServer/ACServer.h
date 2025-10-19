// ACServer.h : main header file for the ACServer application
//

#if !defined(AFX_ACSERVER_H__24FD3C5F_85D7_4A91_9715_A5E0E5C9C2AC__INCLUDED_)
#define AFX_ACSERVER_H__24FD3C5F_85D7_4A91_9715_A5E0E5C9C2AC__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols
#include "OdbcObject.h"
#include "../../inc/CommonDefine.h"
#include "../Common/UDBClient/UDBClient.h"
#include "MainFrame.h"
#include "Customize.h"
#include "../Common/Cryptography/Seed256/SEED256.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/UCMultiLang/UCMultiLangDef.h"
/////////////////////////////////////////////////////////////////////////////
// CACServerApp:
// See ACServer.cpp for the implementation of this class
//

///////////////////// 메가락 함수 선언부 시작
#ifdef __cplusplus						
	extern "C" {
#endif	
	unsigned int  lock_comm(unsigned int op1, unsigned int op2);
	unsigned int  lock_init(unsigned int op1);
	unsigned int  lock_init_ex(unsigned int op1);
	unsigned int  lock_init_usb(unsigned int op1);
    unsigned char lock_auto(unsigned char op1);
    unsigned char lock_func0(unsigned char op1, unsigned char op2); 
	unsigned char lock_func1(unsigned char op1, unsigned char op2); 
    unsigned char lock_func2(unsigned char op1, unsigned char op2); 
    unsigned char lock_func3(unsigned char op1, unsigned char op2); 
    unsigned char lock_write(unsigned char op1, unsigned char op2); 
    unsigned char lock_read(unsigned char op1, unsigned char op2); 
	unsigned char lock_version(void);
	unsigned int lock_error_cnt(void);

	//패러럴형에서 사용
	BOOL lock_DriverCheck(void) ;			// whc드라이버 확인
	BOOL Make_WnsdrvrFile(unsigned char*) ;  //드라이브 설치
	BOOL lock_GetPortStatus(void);
	long lock_GetPrtStatus(LPTSTR, int);
	BOOL lock_SetPrtPause(LPTSTR);
	BOOL lock_SetPrtResume(LPTSTR, long);
#ifdef __cplusplus
	}
#endif

class CACServerApp : public CWinApp
{
public:
	CACServerApp();
	bool GetString(void *pAddr);
	bool GetUSBLockOption(LPCSTR strKey);

	CRITICAL_SECTION	cs_db; // 단말기,사용자 수량체크를 위한 DB 선점에 대한 권한 부여(크리티컬 섹션 부여)
	GCS_INFO	gcs[GCS_TOTALCOUNT];
	GCS_SOCKET	cSocket, tSocket;

	
	DWORD pdwRoundKey[48];

	CUCMultiLang *m_pMultiLang;

// Overrides
	// 시스템 정보
	char	systemAddr[30];	// system IP Address
	char	systemName[256]; //MAX_COMPUTERNAME_LENGTH+1]; // system Name
	long	idxProc;		// 시스템에서 유일한 Processing Index : 중복 방지위해 사용함 (1~99999999)
	BYTE	systemMac[6];
	char	systemMacStr[13];


	char	m_szAppVersion[SIZE_APP_VERSION+1];
	char	m_szInstallDir[MAX_PATH+1];
	char	m_szINIPath[MAX_PATH+1];

	//CUCMultiLang* multiLang;
	

	int		m_nNvrCheck;

	SERVER_CONFIG			m_sc;			// 서버 설정 정보
	CUDBClient				udbMain;		// UNIS Main UDB 
	CUDBClient				udbLog;			// 로그 처리 전용 UDB (tEnter 사용)
	CUDBClient				udbCmd;			// 단말기 커맨드 처리 전용 UDB (tAutoDown, tCommandDown 사용)
	CUDBClient				udbSynch;		// Synch전용 UDB(Customize 사용)
	CUDBClient				udbEnter;		// UNIS_Enter와 연동할 UDB
	CUDBClient				udbTrans;		// UNIS_Trans와 연동할 UDB
	COdbcObject				udbTemp;		// UNIS_Temp와 연동할 Local ODBC
	bool					m_bDebugMessage;// 별도 메세지 처리에 대한 플래그
	long					dbSynchTime;	// 1일 1회 수행하는 DB관련 작업 수행 시각(00:00 기준 분단위 처리)
	long					nMaxCmdDown;	// tCommandDown의 최대 Command 갯수(초과시 AutoDown 처리안함)

	CUDBClient				udbWorker;		// 2015-12-10 황덕하: tChangedInfo 처리 전용


	char	oneProcDate[9];	// YYYYMMDD
	char	oneProcTime[7]; // HHmmSS
	long    nUserSynchSecond;
	// UNIS_Enter 의 경우는 다른 DB이므로 로그온 정보가 가변해야함(unis.ini에서 읽음)
	char	unisEnterID[129];
	char	unisEnterPW[129];

	// UNIS_Trans 의 경우는 다른 DB이므로 로그온 정보가 가변해야함(unis.ini에서 읽음)
	char	unisTransID[129];
	char	unisTransPW[129];

	
	// Main Database Info
	DATABASE_INFO			dbMainInfo;

	// Export Database
	EXPORT_DATABASE_INFO	dbExportInfo;

	// Alias Database
	ALIAS_DATABASE_INFO		dbAliasInfo;

	// 메일 관련 Text
	CString strNoneDefined;
	CString strTestSubject;
	CString strTerminal, strUser;
	CString strOccurTime, strTransTime;
	CString strMatchingFail;
	CString strNoPermission;
	CString strDetail11, strDetail15, strDetail25, strDetail26, strDetail28;
	CString strDetail39;
	CString strDetail41, strDetail42, strDetail43, strDetail44, strDetail45, strDetail46, strDetail49;
	CString	strDetail51, strDetail52, strDetail53, strDetail54, strDetail55, strDetail56, strDetail57, strDetail58, strDetail70, strDetail71;

	bool GetUSBLockString(CString& strLock);
	bool CompareUSBLockKey(CString strLock, CString strKey);
	bool CheckUSBLock();

	//황덕하 : 2016-01-11
	char szMobileKeyUrl[256];

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CACServerApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CACServerApp)
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

extern CACServerApp theApp;
/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACSERVER_H__24FD3C5F_85D7_4A91_9715_A5E0E5C9C2AC__INCLUDED_)

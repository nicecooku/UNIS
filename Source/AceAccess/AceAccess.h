// AceAccess.h : main header file for the ACEACCESS application
//

#if !defined(AFX_ACEACCESS_H__B841EB3E_0C82_4195_9EAA_E434DFD2D866__INCLUDED_)
#define AFX_ACEACCESS_H__B841EB3E_0C82_4195_9EAA_E434DFD2D866__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols
#include "Customize.h"
#include "Predef.h"

#include "ListCtrlEx.h"
#include "XPGroupBox.h"
#include "ColorButton.h"
#include "ImageStone.h"
#include "GlobalFunc.h"
#include "DBFunc.h"
#include "Util.h"
#include "PopupIntroDlg.h"

#include "./GuiLib/GuiLib.h"
#include "../Common/UCMultiLang/UCMultiLangDef.h"
#include "../Common/UDBClient/UDBClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/Cryptography/Seed256/SEED256.h"

/////////////////////////////////////////////////////////////////////////////
// CAceAccessApp:
// See AceAccess.cpp for the implementation of this class
//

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


//DVR
	typedef struct 		
	{
		long dvrID;
		char dvrIP[100 + 1];
		long dvrPort;
		char dvrLoginID[100 + 1];
		char dvrLoginPW[100 + 1];		
		long prevTime;		
	}DVRINFO;

	typedef struct
	{
		long dvrID;
		long chnl[2];
	}TERMINAL_DVR_INFO;
//~DVR

	
class CUCSocketClient;
class CUCMultiLang;
class CIntroDlg;

class CAceAccessApp : public CWinApp
{
public:
	CAceAccessApp();
	bool InitializeFastSearchEngine();
	bool GetUSBLockOption(LPCSTR strKey); // 사용안함. 2013.11.26 이재우 변경
	bool GetUSBLockString(CString& strLock);
	bool CompareUSBLockKey(CString strLock, CString strKey);
	bool CheckUSBLock(); // 단순히 USB Lock이 꼽혀있는지만 체크. 속도 빠름

//DVR
	int CompareUSBLockKey2(CString strLock, CString strKey);
	void GetDVRInfo();
	void FreeDVRInfo();

	map<long, DVRINFO *> m_mapDVRInfo;
	map<long, DVRINFO *>::iterator m_DVRInfoIter;
	
	map<long, TERMINAL_DVR_INFO *> m_mapTerminalDVRInfo;
	map<long, TERMINAL_DVR_INFO *>::iterator m_TerminalDVRIter;
//~DVR


// Overrides
	DWORD pdwRoundKey[48];

	HBRUSH dlgBkBrush;
	char m_szAppVersion[SIZE_APP_VERSION+1];
	char m_szSvrVersion[SIZE_APP_VERSION+1];
	char m_szUDBVersion[SIZE_APP_VERSION+1];
	long				defcustom;
	CUDBClient			udb;
	CUCSocketClient*	pSocket;
	CUCMultiLang *		multiLang;
	CUCMultiLang *		customLang;

	CView*				pChildView[VIEW_COUNT];
	char				m_szProgramDir[MAX_PATH+1];
	char				m_szINIPath[MAX_PATH+1];
	char				m_szMapFold[MAX_PATH+1];

	DATABASE_INFO			dbMainInfo;
	EXPORT_DATABASE_INFO	dbExportInfo;

	CPopupIntroDlg *		m_pIntroDlg;
	void SvrConnect();

	// 필수 입력 항목 지정(항목 최대 100)
	long	nfCntEmploye; 
	long	nfCntVisitor; 
	long	nfCntTerminal; 
	stNecessityField	nfEmploye[MAX_FIELD_COUNT];
	stNecessityField	nfVisitor[MAX_FIELD_COUNT];
	stNecessityField	nfTerminal[MAX_FIELD_COUNT];

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAceAccessApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CAceAccessApp)
	afx_msg void OnAppAbout();
	afx_msg void OnAbout();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
private:
	void SetResourceOfLangID(void);
};

extern CAceAccessApp theApp;
extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACEACCESS_H__B841EB3E_0C82_4195_9EAA_E434DFD2D866__INCLUDED_)

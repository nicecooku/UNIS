// MainFrame.h : interface of the CMainFrame class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MAINFRAME_H__7C5C32AC_7326_466E_A525_2D9AB5410069__INCLUDED_)
#define AFX_MAINFRAME_H__7C5C32AC_7326_466E_A525_2D9AB5410069__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#include "Predefine.h"
#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView


class CNTServiceThread;
class CTerminalSocketPool;
class CTerminal;
class CUser;
class CCmdDownThread;
class CCmdMakeThread;

class CMainFrame : public CFrameWnd
{
	
protected: // create from serialization only
//	CMainFrame();
	DECLARE_DYNCREATE(CMainFrame)

// Attributes
public:

	CMainFrame();

	UCBioAPI_HANDLE	m_hUCBioAPI;
//	UCBioAPI_HANDLE	m_hUCBioAPIForVerify;

	CNTServiceThread * m_pNTServiceThread;	
	HANDLE			m_hNTServiceEvent;
	ARG				m_Arg;
	bool	bStopProcess; // 모든 작업을 중단시도함

	BOOL			m_bTerminate;
	bool				bCheckThread;

	CCmdDownThread*		m_pCmdDownThread;
	CCmdMakeThread*		m_pCmdMakeThread;


	BOOL			m_fInitializeServer;

	long			m_nCmdIndex;

	DWORD		 m_dwPlatformId;
	CTerminalSocketPool*	m_pTerminalPool;

	CUser *					m_pUser;
	CTerminal *				m_pTerminal;

	


// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	//}}AFX_VIRTUAL

// Implementation
public:
	bool ChangeUserInfo(DWORD dwJob, long UserID, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2, DWORD * dwImkeyStatus = NULL);
	BOOL ChangeTerminalInfo(DWORD dwJob, long TerminalID);
	USER_DATA * GetUserInfoFromDB(long uid);
	void RequestTerminalInfo();
	void RequestLogon();
	DWORD AllocFingerprintData();
	DWORD AllocUserData();
	DWORD AllocTerminal();
	void DestoryObjects();
	void TerminateThreads();
	void CreateThreads();
	BOOL GetServerConfig();
	BOOL InitializeServer();
	DWORD GetOsVersion();
	virtual ~CMainFrame();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:  // control bar embedded members
	CStatusBar  m_wndStatusBar;
	CToolBar    m_wndToolBar;

// Generated message map functions
protected:
	//{{AFX_MSG(CMainFrame)
	afx_msg LRESULT OnThreadMessage(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnSocketClose(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnSocketReceive(WPARAM wParam, LPARAM lParam);

	afx_msg LRESULT OnServerInitialize(WPARAM wParam, LPARAM lParam);

	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg BOOL OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct);
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnClose();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAINFRAME_H__7C5C32AC_7326_466E_A525_2D9AB5410069__INCLUDED_)

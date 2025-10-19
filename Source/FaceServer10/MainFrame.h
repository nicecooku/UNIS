// MainFrame.h : interface of the CMainFrame class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MAINFRAME_H__B2781184_6BA2_4E1A_B996_328AA5D76606__INCLUDED_)
#define AFX_MAINFRAME_H__B2781184_6BA2_4E1A_B996_328AA5D76606__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "../ACServer/Predefine.h"
#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView

#include <map>
#include <NCore.hpp>
#include <NBiometricClient.hpp>
#include <NBiometrics.hpp>
#include <NLicensing.hpp>
#include <IO/NBuffer.hpp>

class CNTServiceThread;
//class CTerminalSocketPool;
//class CTerminal;
class CUser;
class CCmdDownThread;
class CAuthThread;

using namespace std;
using namespace Neurotec;
using namespace Neurotec::Licensing;
using namespace Neurotec::Biometrics;
using namespace Neurotec::Biometrics::Client;
using namespace Neurotec::IO;

class CMainFrame : public CFrameWnd
{	
protected: // create from serialization only
	//CMainFrame();
	DECLARE_DYNCREATE(CMainFrame)

// Attributes
public:

	CMainFrame();
	
	UCBioAPI_HANDLE	m_hUCBioAPI;
	UCBioAPI_HANDLE	m_hUCBioAPIForVerify;
	
	CNTServiceThread * m_pNTServiceThread;	
	HANDLE			m_hNTServiceEvent;
	ARG				m_Arg;
	bool	bStopProcess; // 모든 작업을 중단시도함
	
	HANDLE			m_hAuthEvent;

	BOOL			m_bTerminate;
	bool			bCheckThread;
	
	CCmdDownThread*	m_pCmdDownThread;
	CAuthThread*	m_pAuthThread;
	
	BOOL			m_fInitializeServer;
	long			m_nCmdIndex;
	DWORD			m_dwPlatformId;
	
	CUser *			m_pUser;
	NBiometricClient biometricClient;
	BOOL			m_bLicense;

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	//}}AFX_VIRTUAL

// Implementation
public:
	void DeleteTemplate(long uid);
	void ClearTemplate();
	BOOL ChangeUserInfo(DWORD dwJob, long UserID, CHANGED_USERDATA_PROPERTY_1 *up1, CHANGED_USERDATA_PROPERTY_2 *up2);
	void AllDeleteVerifyObject();
	MATCH_INFO * GetNextVerifyObject();
	DWORD AllocUserData();
	void DestoryObjects();
	BOOL InitializeServer();
	DWORD GetOsVersion();
	void RequestLogon();
	void SendProcDuplFaceResult(PACKET_HEADER ph, MATCH_INFO *pMatchInfo);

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
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg BOOL OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct);
	afx_msg void OnClose();
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MainFrame_H__B2781184_6BA2_4E1A_B996_328AA5D76606__INCLUDED_)

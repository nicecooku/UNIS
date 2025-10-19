// MainFrm.h : interface of the CMainFrame class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MAINFRM_H__D28B2E13_123C_4CC3_8F61_3ABC12FA9336__INCLUDED_)
#define AFX_MAINFRM_H__D28B2E13_123C_4CC3_8F61_3ABC12FA9336__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "ClientSocket.h"
#include "ListenSocket.h"

class CMainFrame : public CFrameWnd
{
	
protected: // create from serialization only
	DECLARE_DYNCREATE(CMainFrame)
	DWORD GetOsVersion(void);	

// Attributes
public:
	CWinThread * m_pSrvThd; 

	UINT		tmr_schedule;
	UINT		gap_schedule;
	CPtrList	lstEmploye;
	bool WriteToFile(CString exeDate);
	
// Operations
public:
	CMainFrame();
	bool AutoWorkProcess(LPCSTR exeDate);

// SaeAll System
public:
	CListenSocket	*m_pListenSocket;
	CClientSocket	*m_pClientSocket;
	BYTE	recvData[110];
	UINT	iRecvLen;
	UINT    iTotalRecvLen;
	UINT	m_portnum;	

	UINT	m_iTimer;

	void ClientRecvData();
	void ClientClose();
	void ClientSetTimer();
	void ClientKillTimer();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	//}}AFX_VIRTUAL

// Implementation
public:
	void WriteOutputFile(char * szPath, char * szData);
	void SaveFileWorkResult();
	void WriteToSidoFile(CString strYesterDay);			// 시도행정 기능 추가 otk
	virtual ~CMainFrame();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

// Generated message map functions
protected:
	//{{AFX_MSG(CMainFrame)
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg void OnDestroy();
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAINFRM_H__D28B2E13_123C_4CC3_8F61_3ABC12FA9336__INCLUDED_)

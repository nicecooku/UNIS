// MainFrm.h : interface of the CMainFrame class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MAINFRM_H__4D246C1A_6AD8_4708_880E_81C3E0FE892E__INCLUDED_)
#define AFX_MAINFRM_H__4D246C1A_6AD8_4708_880E_81C3E0FE892E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000



#include "Predefine.h"
class CNTServiceThread;

class CMainFrame : public CFrameWnd
{
	enum
	{
		IDX_UDB,
		IDX_UNIS,
		IDX_CMD,
		IDX_WORK
	};
public:

	char m_strTempTime[256];

	BOOL			m_bTerminate;
	bool			bCheckThread; // DB Check Tread °¨ÁöÇÔ
	
	ARG				m_Arg;
	CNTServiceThread * m_pNTServiceThread;		
	HANDLE			m_hNTServiceEvent;

	CString UDB_ServiceName;
	CString	UDB_ProcessClass;
	CString	UDB_ExeFilePath;
	
	CString	UNIS_ServiceName;
	CString	UNIS_ProcessClass;
	CString	UNIS_ExeFilePath;

	CString	CMD_ServiceName;
	CString	CMD_ProcessClass;
	CString	CMD_ExeFilePath;

	CString	WORK_ServiceName;
	CString	WORK_ProcessClass;
	CString	WORK_ExeFilePath;
	


	BYTE	jobTypeUNIS;
	BYTE	jobTypeUDB;
	BYTE	jobTypeCMD;
	BYTE	jobTypeWORK;

	long	cntTimerUNIS;
	long	cntTimerUDB;
	long	cntTimerCMD;
	long	cntTimerWORK;
	long	cntTimerCHECK;

	BOOL	bSetServiceLogonUNIS;
	BOOL	bSetServiceLogonUDB;
	BOOL	bSetServiceLogonCMD;
	BOOL	bSetServiceLogonWORK;

	CString	strLastRegistUNIS;
	CString	strLastRegistUDB;
	CString strLastRegistCMD;
	CString strLastRegistWORK;

	CString m_statusUNIS;
	CString m_statusUDB;
	CString m_statusCMD;
	CString m_statusWORK;
protected: // create from serialization only
	
	DECLARE_DYNCREATE(CMainFrame)

// Attributes
public:

// Operations

public:
	CMainFrame();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	public:
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	virtual BOOL DestroyWindow();
	//}}AFX_VIRTUAL

// Implementation
public:
	void WORKCheckStatus();
	void CMDCheckStatus();
	void UNISCheckStatus();
	void UDBCheckStatus();
	void ProcessDBInfoChanged();
	void SetStatusINI(int nType, int nStatus);
	void GetCheckWatchDog();
	void StopUWORK();
	void StartUWORK();
	void StartCMD();
	void StopCMD();
	void StartUDB();
	void StartUNIS();
	void StopUDB();
	void StopUNIS();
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
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAINFRM_H__4D246C1A_6AD8_4708_880E_81C3E0FE892E__INCLUDED_)

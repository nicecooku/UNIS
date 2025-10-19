// FSControlDlg.h : header file
//

#if !defined(AFX_FSCONTROLDLG_H__1FF4FCC6_98AA_4E32_B3BF_772F82B94818__INCLUDED_)
#define AFX_FSCONTROLDLG_H__1FF4FCC6_98AA_4E32_B3BF_772F82B94818__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "systemtray.h"

#define	WM_ICON_NOTIFY	   WM_USER+10

/////////////////////////////////////////////////////////////////////////////
// CFSControlDlg dialog

class CFSControlDlg : public CDialog
{
// Construction
public:
	CFSControlDlg(CWnd* pParent = NULL);	// standard constructor
	void  TrayIcon();

// Dialog Data
	CString UDB_ServiceName;
	CString	UDB_ProcessClass;
	CString	UDB_ExeFilePath;

	CString	UNIS_ServiceName;
	CString	UNIS_ProcessClass;
	CString	UNIS_ExeFilePath;

	// Watch Dog Data
	int		wdEnable;
	int		wdTime;
	CString	wdVaue;

	CString	strLastRegistUNIS;
	CString	strLastRegistUDB;

	BYTE	jobTypeUNIS; // 0:READY, 1:START, 2:STOP
	BYTE	jobTypeUDB; // 0:READY, 1:START, 2:STOP

	// 0:Error, 1:Uninstall, 2:Process, 3:Service Runing, 4:Service Stopped, 5:Service Paused
	// 11:Start Pending, 12:Stop Pending, 13:Pause Pending, 14:Continue Pending, 99:Processing
	BYTE	statusServiceUNIS;
	BYTE	statusServiceUDB;

	long	cntTimerUNIS;
	long	cntTimerUDB;
	bool	bAutoStartUNIS;
	bool	bAutoStartUDB;
	bool	bSetServiceLogonUDB;
	bool	bSetServiceLogonUNIS;

	CSystemTray*	m_TrayIcon;

	//{{AFX_DATA(CFSControlDlg)
	enum { IDD = IDD_FSCONTROL_DIALOG };
	CString	m_statusUNIS;
	CString	m_statusUDB;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CFSControlDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	// Generated message map functions
	//{{AFX_MSG(CFSControlDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnStartUNIS();
	afx_msg void OnStartUDB();
	afx_msg void OnStopUNIS();
	afx_msg void OnStopUDB();
	afx_msg void OnAutoStartUDB();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnMenuActive();
	afx_msg void OnSetServiceLogonUDB();
	afx_msg void OnAutoStartUNIS();
	afx_msg void OnSetServiceLogonUNIS();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_FSCONTROLDLG_H__1FF4FCC6_98AA_4E32_B3BF_772F82B94818__INCLUDED_)

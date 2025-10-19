#if !defined(AFX_SETALARMDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_)
#define AFX_SETALARMDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetAlarmDlg.h : header file
//
#include "ListCtrlEx.h"

// Client Config Function
bool GetAlarmConfig();
bool SetAlarmConfig();

/////////////////////////////////////////////////////////////////////////////
// CSetAlarmDlg dialog

class CSetAlarmDlg : public CDialog
{
// Construction
public:
	CSetAlarmDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();	
// Dialog Data
	//{{AFX_DATA(CSetAlarmDlg)
	enum { IDD = IDD_SET_ALARM };
	CXPGroupBox	m_frSetCrisis;
	CXPGroupBox	m_frSound;
	CXPGroupBox	m_frPopup;
	CXPGroupBox	m_frSelect;
	CXPGroupBox	m_frSetFire;
	CXPGroupBox	m_frSetPanic;
	CColorButton	m_btnModify;
	long	m_nPopupMax;
	long	m_nPopupSize;
	long	m_nPopupTime;
	CString	m_sSoundFile;
	int		m_nSoundType;
	BOOL	m_bCoverOpen;
	BOOL	m_bDoorPick;
	BOOL	m_bLockError;
	BOOL	m_bNotClose;
	BOOL	m_bDisconnect;
	BOOL	m_bMatchFail;
	int		m_nFireRange;
	int		m_nPanicRange;
	BOOL	m_bFireAlarm;
	BOOL	m_bFireOpen;
	BOOL	m_bFireFinish;
	BOOL	m_bPanicAlarm;
	BOOL	m_bPanicFinish;
	BOOL	m_bPanicOpen;
	int		m_nCrisisRange;
	BOOL	m_bCrisisFinish;
	BOOL	m_bCrisisOpen;
	BOOL	m_bCrisisAlarm;
	BOOL	m_bBlacklist;
	BOOL	m_bCounterError;
	BOOL	m_bTailGate;
	BOOL	m_bPanicDuress;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetAlarmDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetAlarmDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);	
	afx_msg void OnBtModify();
	afx_msg void OnBtFind();
	afx_msg void OnRbSoundType();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETALARMDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_)

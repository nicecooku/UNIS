#if !defined(AFX_SETELSECONFIGDLG_H__457414EF_EFCB_4D26_93AC_E1C935EFB152__INCLUDED_)
#define AFX_SETELSECONFIGDLG_H__457414EF_EFCB_4D26_93AC_E1C935EFB152__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetElseConfigDlg.h : header file
//
bool DBGetWorkConfig();
bool DBSetWorkConfig();

/////////////////////////////////////////////////////////////////////////////
// CSetElseConfigDlg dialog

class CSetElseConfigDlg : public CDialog
{
// Construction
public:
	void SetRemoteAccessConfig();
	void GetRemoteAccessConfig();
	CSetElseConfigDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714

	//Neis
	CString m_strInitDir;

// Dialog Data
	//{{AFX_DATA(CSetElseConfigDlg)
	enum { IDD = IDD_SET_ELSE_CONFIG };
	BOOL	m_bAutoExec;
	COleDateTime	m_tLastAttDate;
	COleDateTime	m_tLastSumDate;
	long	m_nMoneyDigit;
	int		m_nTimeShape;
	int		m_nSumPeriodType;
	int		m_nSumStartDay;
	CString	m_sSumStartDay;
	CString	m_sAutoExecTime;
	long	m_nMinuteDigit;
	BOOL	m_bMobAccess;
	BOOL	m_bMobDoor;
	BOOL	m_bWebAccess;
	BOOL	m_bWebDoor;
	CString	m_strNeisSavePath;
	BOOL	m_bUseNeis;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetElseConfigDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	
	// Generated message map functions
	//{{AFX_MSG(CSetElseConfigDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtCancel();
	afx_msg void OnBtModify();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbSumPeriodType();
	afx_msg void OnChAutoExec();
	afx_msg void OnSelchangeCbTimeShape();
	afx_msg void OnChMobAccess();
	afx_msg void OnChWebAccess();
	afx_msg void OnBtnNeisSavePath();
	afx_msg void OnChUseNeis();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETELSECONFIGDLG_H__457414EF_EFCB_4D26_93AC_E1C935EFB152__INCLUDED_)

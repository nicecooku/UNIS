#if !defined(AFX_SETWORKCONFIGDLG_H__09C2940B_8C8E_4FF7_BB38_E52E1FAA4109__INCLUDED_)
#define AFX_SETWORKCONFIGDLG_H__09C2940B_8C8E_4FF7_BB38_E52E1FAA4109__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetWorkConfigDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetWorkConfigDlg dialog

bool SetWorkConfig();
bool GetWorkConfig();

class CSetWorkConfigDlg : public CDialog
{
// Construction
public:
	void RefreshControls();
	CSetWorkConfigDlg(CWnd* pParent = NULL);   // standard constructor

	CWnd *pDlg; // Parent Dlg

// Dialog Data
	//{{AFX_DATA(CSetWorkConfigDlg)
	enum { IDD = IDD_SET_WORK_CONFIG };
	BOOL	m_bAutoExec;
	CString	m_sAutoExecTime;
	long	m_nMoneyDigit;
	int		m_nTimeShape;
	long	m_nMinuteDigit;
	int		m_nSumPeriodType;
	int		m_nSumStartDay;
	CString	m_sSumStartDay;
	COleDateTime	m_tLastAttDate;
	COleDateTime	m_tLastSumDate;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetWorkConfigDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetWorkConfigDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtModify();
	afx_msg void OnChAutoexec();
	afx_msg void OnSelchangeCbTimeShape();
	afx_msg void OnSelchangeCbSumperiodType();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETWORKCONFIGDLG_H__09C2940B_8C8E_4FF7_BB38_E52E1FAA4109__INCLUDED_)

#if !defined(AFX_SETPASSWORDDLG_H__6DF822E8_0F1E_4755_A886_47ABAFD99CD0__INCLUDED_)
#define AFX_SETPASSWORDDLG_H__6DF822E8_0F1E_4755_A886_47ABAFD99CD0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetPasswordDlg.h : header file
//
extern stPasswordConfig pc;

bool DBGetPasswordConfig();
bool DBSetPasswordConfig();

/////////////////////////////////////////////////////////////////////////////
// CSetPasswordDlg dialog

class CSetPasswordDlg : public CDialog
{
// Construction
public:
	BOOL RefreshData();
	void RefreshControls();
	CSetPasswordDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetPasswordDlg)
	enum { IDD = IDD_SET_PASSWORD };
	CComboBox	m_cbInitMethod;
	BOOL	m_bCharLimitOption;
	BOOL	m_bFirstChange;
	BOOL	m_bNotAllowDupChar;
	BOOL	m_bNotAllowOldPwd;
	BOOL	m_bNotAllowSameID;
	BOOL	m_bOptionLower;
	BOOL	m_bOptionNumeric;
	BOOL	m_bOptionSymbol;
	BOOL	m_bOptionUpper;
	BOOL	m_bUpperLowerSame;
	long	m_nDayLimit;
	CString	m_sInitPassword;
	long	m_nLengthMax;
	long	m_nLengthMin;
	long	m_nWrongLimit;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetPasswordDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetPasswordDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbInitMethod();
	afx_msg void OnChCharOption();
	afx_msg void OnBtModify();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETPASSWORDDLG_H__6DF822E8_0F1E_4755_A886_47ABAFD99CD0__INCLUDED_)

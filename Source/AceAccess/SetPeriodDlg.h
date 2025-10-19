#if !defined(AFX_SETPERIODDLG_H__45555E6D_0DA5_4489_A32A_0A92ACAA588A__INCLUDED_)
#define AFX_SETPERIODDLG_H__45555E6D_0DA5_4489_A32A_0A92ACAA588A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetPeroidDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetPeriodDlg dialog

class CSetPeriodDlg : public CDialog
{
// Construction
public:
	CSetPeriodDlg(CWnd* pParent = NULL);   // standard constructor


// Dialog Data
	//{{AFX_DATA(CSetPeriodDlg)
	enum { IDD = IDD_SET_PERIOD };
	CDateTimeCtrl	m_dttime2;
	CDateTimeCtrl	m_dttime1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetPeriodDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetPeriodDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETPERIODDLG_H__45555E6D_0DA5_4489_A32A_0A92ACAA588A__INCLUDED_)

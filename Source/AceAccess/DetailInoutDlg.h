#if !defined(AFX_DETAILINOUTDLG_H__7B649F55_4471_4BDE_8D6D_5B524F9CB6ED__INCLUDED_)
#define AFX_DETAILINOUTDLG_H__7B649F55_4471_4BDE_8D6D_5B524F9CB6ED__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DetailInoutDlg.h : header file
//
#define KKS_TDC_AUTO_RECORD			"자동 기록 생성"

/////////////////////////////////////////////////////////////////////////////
// CDetailInoutDlg dialog

class CDetailInoutDlg : public CDialog
{
// Construction
public:
	CDetailInoutDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshData();

// Dialog Data
	stShiftData	sd;
	//{{AFX_DATA(CDetailInoutDlg)
	enum { IDD = IDD_DETAIL_INOUT };
	CXPGroupBox	m_frMultiRange;
	CXPGroupBox	m_frExceptTime;
	CXPGroupBox	m_frExceptRecord;
	CXPGroupBox	m_frAutoRecord;
	CColorButton	m_btSet;
	CColorButton	m_btCancel;
	BOOL	m_bAutoIn;
	BOOL	m_bAutoOut;
	BOOL	m_bExceptExit;
	BOOL	m_bExceptOut;
	BOOL	m_bRange1;
	BOOL	m_bRange2;
	BOOL	m_bRange3;
	CString	m_sAutoInTime;
	CString	m_sAutoOutTime;
	CString	m_sExcept1TM1;
	CString	m_sRange1TM1;
	CString	m_sRange1TM2;
	CString	m_sRange2TM1;
	CString	m_sRange2TM2;
	CString	m_sRange3TM1;
	CString	m_sRange3TM2;
	CString	m_sExcept1TM2;
	CString	m_sExcept2TM2;
	CString	m_sExcept3TM2;
	CString	m_sExcept2TM1;
	CString	m_sExcept3TM1;
	int		m_nExceptInMode;
	int		m_nExceptRtnMode;
	BOOL	m_bRange4;
	CString	m_sRange4TM1;
	CString	m_sRange4TM2;
	BOOL	m_bExcept1;
	BOOL	m_bExcept2;
	BOOL	m_bExcept3;
	BOOL	m_bExcept4;
	BOOL	m_bExcept5;
	CString	m_sExcept4TM1;
	CString	m_sExcept4TM2;
	CString	m_sExcept5TM1;
	CString	m_sExcept5TM2;
	CString	m_sRangeTime1;
	CString	m_sRangeTime2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDetailInoutDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDetailInoutDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSet();
	afx_msg void OnBtCancel();
	afx_msg void OnChAutoIn();
	afx_msg void OnChAutoOut();
	afx_msg void OnChExceptExit();
	afx_msg void OnChExceptOut();
	afx_msg void OnChRange1();
	afx_msg void OnChRange2();
	afx_msg void OnChRange3();
	afx_msg void OnChExcept1();
	afx_msg void OnChExcept2();
	afx_msg void OnChExcept3();
	afx_msg void OnChExcept4();
	afx_msg void OnChExcept5();
	afx_msg void OnChRange4();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DETAILINOUTDLG_H__7B649F55_4471_4BDE_8D6D_5B524F9CB6ED__INCLUDED_)

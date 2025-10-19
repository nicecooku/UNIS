#if !defined(AFX_TRANSWORKRESULTDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)
#define AFX_TRANSWORKRESULTDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// TransWorkResultDlg.h : header file
//
#include "../Common/UDBClient/UDBClient.h"

/////////////////////////////////////////////////////////////////////////////
// CTransWorkResultDlg dialog

class CTransWorkResultDlg : public CDialog
{
// Construction
public:
	CTransWorkResultDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool TransWorkResult();
	bool TransWorkSummary();
	bool TransExceptRecord();

// Dialog Data
	CUDBClient	udbWork;
	char		UnisWorkID[129], UnisWorkPW[129];

	//{{AFX_DATA(CTransWorkResultDlg)
	enum { IDD = IDD_TRANS_WORK_RESULT };
	CEdit	m_edStatus;
	CColorButton	m_btProcess;
	CColorButton	m_btClose;
	int		m_nTransData;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	CString	m_strStatus;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CTransWorkResultDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CTransWorkResultDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnBtProcess();
	afx_msg void OnBtClose();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_TRANSWORKRESULTDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)

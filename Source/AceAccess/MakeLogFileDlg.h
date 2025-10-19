#if !defined(AFX_MAKELOGFILEDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)
#define AFX_MAKELOGFILEDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MakeLogFileDlg.h : header file
//
/////////////////////////////////////////////////////////////////////////////
// CMakeLogFileDlg dialog

class CMakeLogFileDlg : public CDialog
{
// Construction
public:
	CMakeLogFileDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool TransWorkResult();
	bool TransWorkSummary();
	bool TransExceptRecord();

// Dialog Data
	CUDBClient	udbWork;
	char		UnisWorkID[129], UnisWorkPW[129];

	//{{AFX_DATA(CMakeLogFileDlg)
	enum { IDD = IDD_MAKE_LOG_FILE };
	CColorButton	m_btCreate;
	CString	m_strStatus;
	COleDateTime	m_date1;
	COleDateTime	m_date2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMakeLogFileDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMakeLogFileDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtCreate();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAKELOGFILEDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)

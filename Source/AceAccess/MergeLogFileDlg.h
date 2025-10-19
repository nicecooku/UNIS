#if !defined(AFX_MERGELOGFILEDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)
#define AFX_MERGELOGFILEDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MergeLogFileDlg.h : header file
//
/////////////////////////////////////////////////////////////////////////////
// CMergeLogFileDlg dialog

class CMergeLogFileDlg : public CDialog
{
// Construction
public:
	CMergeLogFileDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool TransWorkResult();
	bool TransWorkSummary();
	bool TransExceptRecord();

// Dialog Data
	CUDBClient	udbWork;
	char		UnisWorkID[129], UnisWorkPW[129];

	//{{AFX_DATA(CMergeLogFileDlg)
	enum { IDD = IDD_MERGE_LOG_FILE };
	CColorButton	m_btFind;
	CString	m_strStatus;
	CString	m_strPath;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMergeLogFileDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMergeLogFileDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtFind();
	afx_msg void OnBtMerge();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MERGELOGFILEDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)

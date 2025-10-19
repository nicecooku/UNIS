#if !defined(AFX_USERFILEDOWNLOADDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)
#define AFX_USERFILEDOWNLOADDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// UserFileDownloadDlg.h : header file
//
/////////////////////////////////////////////////////////////////////////////
// CUserFileDownloadDlg dialog

class CUserFileDownloadDlg : public CDialog
{
// Construction
public:
	CUserFileDownloadDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool TransWorkResult();
	bool TransWorkSummary();
	bool TransExceptRecord();

// Dialog Data
	CUDBClient	udbWork;
	char		UnisWorkID[129], UnisWorkPW[129];

	//{{AFX_DATA(CUserFileDownloadDlg)
	enum { IDD = IDD_USERFILE_DOWNLOAD };
	CColorButton	m_btClose;
	CColorButton	m_btFind;
	CColorButton	m_btDownload;
	int		m_nType;
	CString	m_strFilePath;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUserFileDownloadDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CUserFileDownloadDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDownload();
	afx_msg void OnBtFind();
	afx_msg void OnBtClose();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_USERFILEDOWNLOADDLG_H__9B6FD012_4091_40BF_B1D4_3D022FF37E55__INCLUDED_)

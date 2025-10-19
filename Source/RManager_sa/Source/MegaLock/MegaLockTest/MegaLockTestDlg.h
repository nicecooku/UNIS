// MegaLockTestDlg.h : header file
//

#if !defined(AFX_MEGALOCKTESTDLG_H__6801638D_B2F6_4742_B682_B22DF0502AEC__INCLUDED_)
#define AFX_MEGALOCKTESTDLG_H__6801638D_B2F6_4742_B682_B22DF0502AEC__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CMegaLockTestDlg dialog

class CMegaLockTestDlg : public CDialog
{
// Construction
public:
	CMegaLockTestDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	//{{AFX_DATA(CMegaLockTestDlg)
	enum { IDD = IDD_MEGALOCKTEST_DIALOG };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMegaLockTestDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CMegaLockTestDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnButton1();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MEGALOCKTESTDLG_H__6801638D_B2F6_4742_B682_B22DF0502AEC__INCLUDED_)

#if !defined(AFX_PLEASEWAITDLG_H__8D530F97_2135_42F3_863B_101C840BB9C8__INCLUDED_)
#define AFX_PLEASEWAITDLG_H__8D530F97_2135_42F3_863B_101C840BB9C8__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// PleaseWaitDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CPleaseWaitDlg dialog

class CPleaseWaitDlg : public CDialog
{
// Construction
public:
	CPleaseWaitDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CPleaseWaitDlg)
	enum { IDD = IDD_PLEASEWAIT };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CPleaseWaitDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CPleaseWaitDlg)
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_PLEASEWAITDLG_H__8D530F97_2135_42F3_863B_101C840BB9C8__INCLUDED_)

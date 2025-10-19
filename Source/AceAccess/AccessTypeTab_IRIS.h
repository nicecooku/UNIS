#if !defined(AFX_ACCESSTYPETAB_IRIS_H__5B9DDC97_63B9_4B69_B521_9BD5D0A9465E__INCLUDED_)
#define AFX_ACCESSTYPETAB_IRIS_H__5B9DDC97_63B9_4B69_B521_9BD5D0A9465E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTypeTab_IRIS.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_IRIS dialog

class CAccessTypeTab_IRIS : public CDialog
{
// Construction
public:
	CWnd	*pDlg;		//Parent Dlg
	CAccessTypeTab_IRIS(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CAccessTypeTab_IRIS)
	enum { IDD = IDD_ACCESSTYPE_TAB_IRIS };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTypeTab_IRIS)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTypeTab_IRIS)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTYPETAB_IRIS_H__5B9DDC97_63B9_4B69_B521_9BD5D0A9465E__INCLUDED_)

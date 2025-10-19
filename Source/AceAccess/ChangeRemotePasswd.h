#if !defined(AFX_CHANGEREMOTEPASSWD_H__D879CB51_D26E_4D1E_975B_00768591EEAA__INCLUDED_)
#define AFX_CHANGEREMOTEPASSWD_H__D879CB51_D26E_4D1E_975B_00768591EEAA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ChangeRemotePasswd.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CChangeRemotePasswd dialog

class CChangeRemotePasswd : public CDialog
{
// Construction
public:
	bool CheckRemotePassword();
	void RefreshControls();
	CChangeRemotePasswd(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CChangeRemotePasswd)
	enum { IDD = IDD_CHANGE_REMOTE_PASSWD };
	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;
	CString	m_sPwd0;
	CString	m_sPwd1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CChangeRemotePasswd)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CChangeRemotePasswd)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual void OnOK();
	virtual void OnCancel();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CHANGEREMOTEPASSWD_H__D879CB51_D26E_4D1E_975B_00768591EEAA__INCLUDED_)

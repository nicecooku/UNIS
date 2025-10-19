#if !defined(AFX_MASTERREGISTDLG_H__D5F6A823_7F1B_4D4C_8CFD_E8E04919B5B1__INCLUDED_)
#define AFX_MASTERREGISTDLG_H__D5F6A823_7F1B_4D4C_8CFD_E8E04919B5B1__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MasterRegistDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMasterRegistDlg dialog

class CMasterRegistDlg : public CDialog
{
// Construction
public:
	CMasterRegistDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();

// Dialog Data
	//{{AFX_DATA(CMasterRegistDlg)
	enum { IDD = IDD_MASTER_REGIST };
	CString	m_pwd0;
	CString	m_pwd1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMasterRegistDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMasterRegistDlg)
	virtual BOOL OnInitDialog();
	virtual void OnOK();
	virtual void OnCancel();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MASTERREGISTDLG_H__D5F6A823_7F1B_4D4C_8CFD_E8E04919B5B1__INCLUDED_)

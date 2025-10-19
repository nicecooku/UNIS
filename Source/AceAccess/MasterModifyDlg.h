#if !defined(AFX_MASTERMODIFYDLG_H__1ED76FF5_B640_4C35_B693_3BD6DB397BD5__INCLUDED_)
#define AFX_MASTERMODIFYDLG_H__1ED76FF5_B640_4C35_B693_3BD6DB397BD5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MasterModifyDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMasterModifyDlg dialog

class CMasterModifyDlg : public CDialog
{
// Construction
public:
	CMasterModifyDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();	//by_sohn_20080714
	void SetColorButton();

	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;
// Dialog Data
	//{{AFX_DATA(CMasterModifyDlg)
	enum { IDD = IDD_MASTER_MODIFY };
//	CColorButton	m_btnCancel;
//	CColorButton	m_btnOK;
	CString	m_pwd;
	CString	m_pwd0;
	CString	m_pwd1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMasterModifyDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMasterModifyDlg)
	virtual void OnOK();
	virtual void OnCancel();
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MASTERMODIFYDLG_H__1ED76FF5_B640_4C35_B693_3BD6DB397BD5__INCLUDED_)

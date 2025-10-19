#if !defined(AFX_EXTERNALCONTROLTAB_SET_H__BDC67662_3B29_4F3D_A66F_BD350C4BA7BD__INCLUDED_)
#define AFX_EXTERNALCONTROLTAB_SET_H__BDC67662_3B29_4F3D_A66F_BD350C4BA7BD__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ExternalControlTab_Set.h : header file
//
  
/////////////////////////////////////////////////////////////////////////////
// CExternalControlTab_Set dialog

class CExternalControlTab_Set : public CDialog
{
// Construction 
public:
	CExternalControlTab_Set(CWnd* pParent = NULL);   // standard constructor
	void GetConfig();
	void SetConfig();

// Dialog Data
	//{{AFX_DATA(CExternalControlTab_Set)
	enum { IDD = IDD_EXTERNALCONTROL_TAB_SET };
	CButton	m_chkBatch;
	CButton	m_chkUse;
	CComboBox	m_cbControlType;
	CString	m_strBatchTime;
	CString	m_strRemoteHost;
	int		m_nRemotePort;
	CString	m_strUserName;
	CString	m_strUserPassword;
	CString	m_status;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CExternalControlTab_Set)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CExternalControlTab_Set)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtApply();
	afx_msg void OnBtCancel();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EXTERNALCONTROLTAB_SET_H__BDC67662_3B29_4F3D_A66F_BD350C4BA7BD__INCLUDED_)

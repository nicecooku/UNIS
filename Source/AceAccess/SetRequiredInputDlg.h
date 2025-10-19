#if !defined(AFX_REQUIREDINPUTDLG_H__C4A9D041_70BE_434F_BD7B_FC5F4B37929E__INCLUDED_)
#define AFX_REQUIREDINPUTDLG_H__C4A9D041_70BE_434F_BD7B_FC5F4B37929E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetRequiredInputDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetRequiredInputDlg dialog

class CSetRequiredInputDlg : public CDialog
{
// Construction
public:
	bool WriteRequiredInput(long nType);
	bool SetRequiredInputConfig();
	bool GetRequiredInputConfig();
	void RefreshControls();
	CSetRequiredInputDlg(CWnd* pParent = NULL);   // standard constructor

	CWnd *pDlg;

// Dialog Data
	//{{AFX_DATA(CSetRequiredInputDlg)
	enum { IDD = IDD_SET_REQUIRED_INPUT };
	BOOL	m_name;
	BOOL	m_unique;
	BOOL	m_office;
	BOOL	m_post;
	BOOL	m_staff;
	BOOL	m_authority;
	BOOL	m_accessgroup;
	BOOL	m_work;
	BOOL	m_meal;
	BOOL	m_money;
	BOOL	m_phone;
	BOOL	m_email;
	BOOL	m_address;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetRequiredInputDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetRequiredInputDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtModify();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REQUIREDINPUTDLG_H__C4A9D041_70BE_434F_BD7B_FC5F4B37929E__INCLUDED_)

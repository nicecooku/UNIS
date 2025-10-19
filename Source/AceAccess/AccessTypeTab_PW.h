#if !defined(AFX_ACCESSTYPETAB_PW_H__9A38E00D_9B45_4C49_A01D_61CA74129C05__INCLUDED_)
#define AFX_ACCESSTYPETAB_PW_H__9A38E00D_9B45_4C49_A01D_61CA74129C05__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTypeTab_PW.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_PW dialog

class CAccessTypeTab_PW : public CDialog
{
// Construction
public:
	void Initialize();
	char * GetDataFromView();
	void SetDataToView(char * pPassword);
	void RefreshControls();
	CAccessTypeTab_PW(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CAccessTypeTab_PW)
	enum { IDD = IDD_ACCESSTYPE_TAB_PW };
	CString	m_pwd0;
	CString	m_pwd1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTypeTab_PW)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTypeTab_PW)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTYPETAB_PW_H__9A38E00D_9B45_4C49_A01D_61CA74129C05__INCLUDED_)

#if !defined(AFX_LISTCOLUMNEDIT_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_)
#define AFX_LISTCOLUMNEDIT_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CListColumnEdit window
class CListColumnEdit : public CEdit
{
// Construction
public:
	CListColumnEdit();

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CListColumnEdit)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CListColumnEdit();

	// Generated message map functions
protected:
	//{{AFX_MSG(CListColumnEdit)
	afx_msg void OnKillFocus(CWnd* pNewWnd);
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTCOLUMNEDIT_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_)

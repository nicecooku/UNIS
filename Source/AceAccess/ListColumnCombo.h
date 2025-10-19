#if !defined(AFX_LISTCOLUMNCOMBO_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_)
#define AFX_LISTCOLUMNCOMBO_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ListColumnCombo.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CListColumnCombo window
class CListColumnCombo : public CComboBox
{
// Construction
public:
	CListColumnCombo();

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CListColumnCombo)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CListColumnCombo();

	// Generated message map functions
protected:
	//{{AFX_MSG(CListColumnCombo)
	afx_msg void OnKillFocus(CWnd* pNewWnd);
	afx_msg void OnSelchange();
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTCOLUMNCOMBO_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_)

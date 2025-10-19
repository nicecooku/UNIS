#if !defined(AFX_SEARCHMETHODDLG_H__0B2B11BF_FB13_4E38_81BD_AAC6A4A86E94__INCLUDED_)
#define AFX_SEARCHMETHODDLG_H__0B2B11BF_FB13_4E38_81BD_AAC6A4A86E94__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SearchMethodDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CSearchMethodDlg dialog


class CSearchMethodDlg : public CDialog
{
// Construction
public:
	CSearchMethodDlg(CWnd* pParent = NULL);   // standard constructor
	void DisplayEmployeList();
	void DisplayVisitorList();
	bool FindListItem(long baseIndex, bool fDirection);

// Dialog Data
	CListCtrlView *pViewList;
	
	long	jobType;
	CStringArray		m_strAuthArray;
	//{{AFX_DATA(CSearchMethodDlg)
	enum { IDD = IDD_SEARCH_METHOD };
	CColorButton	m_btSearch;
	CColorButton	m_btClose;
	CListCtrlEx		m_lcList;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSearchMethodDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSearchMethodDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnBtSearch();
	afx_msg void OnBtClose();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSetfocusEditFind();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SEARCHMETHODDLG_H__0B2B11BF_FB13_4E38_81BD_AAC6A4A86E94__INCLUDED_)

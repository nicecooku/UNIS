#if !defined(AFX_VIEWACCESS_H__317E6DCF_A3D2_480D_A49B_5867F822C91B__INCLUDED_)
#define AFX_VIEWACCESS_H__317E6DCF_A3D2_480D_A49B_5867F822C91B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewAccess.h : header file
//
#include "AccessTabCtrl.h"
#include "StaticViewTitle.h"
/////////////////////////////////////////////////////////////////////////////
// CViewAccess form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewAccess : public CFormView
{
public:
	CViewAccess();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewAccess)

// Form Data
public:
	//{{AFX_DATA(CViewAccess)
	enum { IDD = IDD_VIEW_ACCESS };
	CStaticViewTitle	m_stViewTitle;
	CAccessTabCtrl		m_tabCtrl;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar	*	m_ctlmsg;
	bool			after_initial;
// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewAccess)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewAccess();
	void RefreshControls();
	bool ModifyViewItemWithCode(char* pszCode);
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewAccess)
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWACCESS_H__317E6DCF_A3D2_480D_A49B_5867F822C91B__INCLUDED_)

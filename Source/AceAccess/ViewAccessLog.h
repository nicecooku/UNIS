#if !defined(AFX_VIEWACCESSLOG_H__FC0AD8B2_3C27_4AF9_8B61_FEBD352F613C__INCLUDED_)
#define AFX_VIEWACCESSLOG_H__FC0AD8B2_3C27_4AF9_8B61_FEBD352F613C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewAccessLog.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CViewAccessLog form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewAccessLog : public CFormView
{
protected:
	CViewAccessLog();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewAccessLog)

// Form Data
public:
	//{{AFX_DATA(CViewAccessLog)
	enum { IDD = IDD_VIEW_ACCESSLOG };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewAccessLog)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewAccessLog();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewAccessLog)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWACCESSLOG_H__FC0AD8B2_3C27_4AF9_8B61_FEBD352F613C__INCLUDED_)

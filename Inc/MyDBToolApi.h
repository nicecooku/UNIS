#if !defined(AFX_MYDBTOOLAPI_H__36DBD0AC_11C9_4F69_992F_C137B57D7BFA__INCLUDED_)
#define AFX_MYDBTOOLAPI_H__36DBD0AC_11C9_4F69_992F_C137B57D7BFA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MyDBToolApi.h : header file
//

#include "../include/dbtoolapi.h"

class CProgressDlg;

/////////////////////////////////////////////////////////////////////////////
// CMyDBToolApi window

class CMyDBToolApi : public CDBToolApi
{
// Construction
public:
	CMyDBToolApi();

// Attributes
public:

// Operations
public:
	CProgressDlg* m_pProgress;

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMyDBToolApi)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CMyDBToolApi();
	BOOL	OnAppendProgress(DWORD dwTotalWSCount, WORD wWSRatio, LPCTSTR szWSName);

	// Generated message map functions
protected:
	//{{AFX_MSG(CMyDBToolApi)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MYDBTOOLAPI_H__36DBD0AC_11C9_4F69_992F_C137B57D7BFA__INCLUDED_)

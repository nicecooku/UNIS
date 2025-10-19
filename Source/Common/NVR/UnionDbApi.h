#if !defined(AFX_UNIONDBAPI_H__DE294C65_6609_4C7C_8D2B_3E7F1A7E092E__INCLUDED_)
#define AFX_UNIONDBAPI_H__DE294C65_6609_4C7C_8D2B_3E7F1A7E092E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// UnionDbApi.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CUnionDbApi window
#include "LogClass.h"

class AFX_EXT_CLASS CUnionDbApi : public CWnd
{
// Construction
public:
	CUnionDbApi();

// Attributes
private:
	static CLogClass						m_Log;

public:

// Operations
public:
	// create or append
	static void MakeDB(DWORD dwBasketCount[26]);
	// delete
	static void DeleteDB();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUnionDbApi)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CUnionDbApi();

	// Generated message map functions
protected:
	//{{AFX_MSG(CUnionDbApi)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UNIONDBAPI_H__DE294C65_6609_4C7C_8D2B_3E7F1A7E092E__INCLUDED_)

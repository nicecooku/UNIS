// ConvertDB.h : main header file for the CONVERTDB application
//

#if !defined(AFX_CONVERTDB_H__3B074829_2679_47B5_9F8E_6CE8FF4C341E__INCLUDED_)
#define AFX_CONVERTDB_H__3B074829_2679_47B5_9F8E_6CE8FF4C341E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

#include "dbfunc.h"
#include "Predef.h"

extern HDBC	g_hdbc_UNIS_CUR;
extern HENV	hEnv_UNIS_CUR;
extern CRITICAL_SECTION g_dbcs_UNIS_CUR;	
extern HDBC	g_hdbc_UNIS_EXT;
extern HENV	hEnv_UNIS_EXT;
extern CRITICAL_SECTION g_dbcs_UNIS_EXT;	
extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CConvertDBApp:
// See ConvertDB.cpp for the implementation of this class
//

class CConvertDBApp : public CWinApp
{
public:
	CConvertDBApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CConvertDBApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CConvertDBApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CONVERTDB_H__3B074829_2679_47B5_9F8E_6CE8FF4C341E__INCLUDED_)

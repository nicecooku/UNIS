// TerminalFinder.h : main header file for the TERMINALFINDER application
//

#if !defined(AFX_TERMINALFINDER_H__A324D933_7DC3_4A51_AABC_C414D986B6CC__INCLUDED_)
#define AFX_TERMINALFINDER_H__A324D933_7DC3_4A51_AABC_C414D986B6CC__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderApp:
// See TerminalFinder.cpp for the implementation of this class
//

class CTerminalFinderApp : public CWinApp
{
public:
	CTerminalFinderApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CTerminalFinderApp)
	public:
	virtual BOOL InitInstance();
	virtual int ExitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CTerminalFinderApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_TERMINALFINDER_H__A324D933_7DC3_4A51_AABC_C414D986B6CC__INCLUDED_)

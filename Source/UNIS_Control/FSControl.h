// FSControl.h : main header file for the FSCONTROL application
//

#if !defined(AFX_FSCONTROL_H__1A4C0992_40F3_4E09_9EAB_1F72A31A1AD2__INCLUDED_)
#define AFX_FSCONTROL_H__1A4C0992_40F3_4E09_9EAB_1F72A31A1AD2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols
#include "PreDefine.h"		// Pre Define symbols

/////////////////////////////////////////////////////////////////////////////
// CFSControlApp:
// See FSControl.cpp for the implementation of this class
//

class CFSControlApp : public CWinApp
{
public:
	CFSControlApp();
	BOOL GetUNISDirectory(char * pszDir);

// Overrides
	char strInstallFold[MAX_PATH+1];
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CFSControlApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CFSControlApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

extern CFSControlApp theApp;
/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_FSCONTROL_H__1A4C0992_40F3_4E09_9EAB_1F72A31A1AD2__INCLUDED_)

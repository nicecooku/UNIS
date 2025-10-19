// MegaLockTest.h : main header file for the MEGALOCKTEST application
//

#if !defined(AFX_MEGALOCKTEST_H__76671B35_C861_49A8_9FA5_3715AC9F306D__INCLUDED_)
#define AFX_MEGALOCKTEST_H__76671B35_C861_49A8_9FA5_3715AC9F306D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

/////////////////////////////////////////////////////////////////////////////
// CMegaLockTestApp:
// See MegaLockTest.cpp for the implementation of this class
//

class CMegaLockTestApp : public CWinApp
{
public:
	CMegaLockTestApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMegaLockTestApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CMegaLockTestApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MEGALOCKTEST_H__76671B35_C861_49A8_9FA5_3715AC9F306D__INCLUDED_)

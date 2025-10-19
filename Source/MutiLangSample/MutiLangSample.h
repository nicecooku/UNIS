// MutiLangSample.h : main header file for the MUTILANGSAMPLE application
//

#if !defined(AFX_MUTILANGSAMPLE_H__D54CFACF_D5F5_4F3D_A6B7_71E8392C121F__INCLUDED_)
#define AFX_MUTILANGSAMPLE_H__D54CFACF_D5F5_4F3D_A6B7_71E8392C121F__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

/////////////////////////////////////////////////////////////////////////////
// CMutiLangSampleApp:
// See MutiLangSample.cpp for the implementation of this class
//

class CMutiLangSampleApp : public CWinApp
{
public:
	CMutiLangSampleApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMutiLangSampleApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CMutiLangSampleApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MUTILANGSAMPLE_H__D54CFACF_D5F5_4F3D_A6B7_71E8392C121F__INCLUDED_)

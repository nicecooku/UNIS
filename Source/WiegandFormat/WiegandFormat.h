// WiegandFormat.h : main header file for the WIEGANDFORMAT application
//

#if !defined(AFX_WIEGANDFORMAT_H__873E4705_9E4F_4D2B_8BC8_9A7960793B50__INCLUDED_)
#define AFX_WIEGANDFORMAT_H__873E4705_9E4F_4D2B_8BC8_9A7960793B50__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

/////////////////////////////////////////////////////////////////////////////
// CWiegandFormatApp:
// See WiegandFormat.cpp for the implementation of this class
//

class CWiegandFormatApp : public CWinApp
{
public:
	CWiegandFormatApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWiegandFormatApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CWiegandFormatApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WIEGANDFORMAT_H__873E4705_9E4F_4D2B_8BC8_9A7960793B50__INCLUDED_)

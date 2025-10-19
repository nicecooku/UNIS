// stdafx.h : include file for standard system include files,
//  or project specific include files that are used frequently, but
//      are changed infrequently
//

#if !defined(AFX_STDAFX_H__74475D0C_41E0_41D4_8084_34B7DB477336__INCLUDED_)
#define AFX_STDAFX_H__74475D0C_41E0_41D4_8084_34B7DB477336__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#define VC_EXTRALEAN		// Exclude rarely-used stuff from Windows headers

#include <afxwin.h>         // MFC core and standard components
#include <afxext.h>         // MFC extensions
#include <afxdisp.h>        // MFC Automation classes
#include <afxdtctl.h>		// MFC support for Internet Explorer 4 Common Controls
#ifndef _AFX_NO_AFXCMN_SUPPORT
#include <afxcmn.h>			// MFC support for Windows Common Controls
#endif // _AFX_NO_AFXCMN_SUPPORT

//#include <afxsock.h>		// MFC socket extensions


#pragma warning (disable: 4786)
#define APP_HEADER_FILE		"FaceServer.h"

#include "../../inc/CommonDefine.h"
#include "util.h"
#include <WinSvc.h>

// Timer definition
#define TIMER_ID_WATCH_DOG				1
#define TIMER_ID_CHECK_PROCESS			4
#define TIMER_ID_CHECK_SOCKET			100	

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_STDAFX_H__74475D0C_41E0_41D4_8084_34B7DB477336__INCLUDED_)

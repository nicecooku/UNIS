// stdafx.h : include file for standard system include files,
//  or project specific include files that are used frequently, but
//      are changed infrequently
//

#if !defined(AFX_STDAFX_H__AEBD10BC_F97B_454D_BA77_44AA3F86B27C__INCLUDED_)
#define AFX_STDAFX_H__AEBD10BC_F97B_454D_BA77_44AA3F86B27C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#pragma warning(disable : 4251)
#pragma warning(disable : 4786)

//#define VC_EXTRALEAN		// Exclude rarely-used stuff from Windows headers
#define WIN32_LEAN_AND_MEAN

#include <afxwin.h>         // MFC core and standard components
#include <afxext.h>         // MFC extensions
#include <afxdisp.h>        // MFC Automation classes
#include <afxdtctl.h>		// MFC support for Internet Explorer 4 Common Controls
#ifndef _AFX_NO_AFXCMN_SUPPORT
#include <afxcmn.h>			// MFC support for Windows Common Controls
#endif // _AFX_NO_AFXCMN_SUPPORT

#include <winsock2.h>
#include "../../inc/CommonDefine.h"
#include "DBFunction.h"

#include <afxdb.h>			// MFC ODBC
#include <wininet.h>		// FTP

#import <msxml.dll> named_guids
using namespace MSXML;

#include <Iphlpapi.h>
#pragma comment(lib, "iphlpapi.lib")

#include "util.h"
//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_STDAFX_H__AEBD10BC_F97B_454D_BA77_44AA3F86B27C__INCLUDED_)

/*****************************************************************************/
/* Copyright (C) 2007 UNIONCOMMUNITY Co.,Ltd. All rights reserved.           */
/*****************************************************************************/
/*****************************************************************************/
/* $Id: porttype.h,v 1.1 2007/05/23 11:46:20 dzenly Exp $ 
 *
 * Platform dependant type definitions.
 *****************************************************************************/

#ifndef _PORTTYPE_H_INCLUDED
#define _PORTTYPE_H_INCLUDED

#ifdef __cplusplus
extern "C" {
#endif

#if defined (WIN32)
#define WSEAPI __stdcall

//#include <windows.h>
#include <stdio.h>
#include <stdlib.h>

#define DllImport       __declspec( dllimport )
#define DllExport       __declspec( dllexport )

#else

#define WSEAPI
#define DllImport
#define DllExport
#define __declspec( attr )
#define __stdcall
#define IN 
#define OUT
#define OPTIONAL

#endif /* WIN32 */

/// The separator of entries in the PATH environment variable.
#define PATH_SEPARATOR ';'
#define DIRECTORY_SEPARATOR '\\'
#define DIRECTORY_SEPARATOR_STRING "\\"

// C99 types, not all compilers typedef those
typedef unsigned char  uint8_t;
typedef signed char    sint8_t;
typedef signed char    int8_t;
typedef unsigned short uint16_t;
typedef short          sint16_t;
typedef short          int16_t;
typedef unsigned int   uint32_t;
typedef int            sint32_t;
typedef int            int32_t;

typedef  __int64           sint64_t;
typedef unsigned __int64   uint64_t;

#ifdef __cplusplus
}
#endif

#endif  /* _PORTTYPE_H_INCLUDED */

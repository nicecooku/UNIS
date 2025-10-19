
#ifndef _WSEAPI_H_INCLUDED
#define _WSEAPI_H_INCLUDED

#include "wseapi_type.h"
#include "wseapi_err.h"

// The following ifdef block allows to build either DLL (BioAPI Framework) that 
// exports the API functions or an application that imports them. 
// The application should not have the BIOAPI_EXPORTS defined


#ifdef WSEAPI_EXPORTS
#define DLLAPI DllExport
#else
#define DLLAPI DllImport
#endif


#include "wseapi_api.h"

#define BioAPI_MAJOR    3
#define BioAPI_MINOR    0

#endif  /* _WSEAPI_H_INCLUDED */
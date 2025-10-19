

#ifndef _WSEAPI_TYPE_H_INCLUDED
#define _WSEAPI_TYPE_H_INCLUDED

#include "wseapi_porttype.h"

#ifdef __cplusplus
extern "C" {
#endif

#define IN          
#define OUT         
#define OPTIONAL        


typedef uint32_t WSEAPI_RETURN;
#define WSEAPI_OK   (0)

typedef WSEAPI_RETURN  (CALLBACK * WSEAPI_EventHandler) (DWORD message, DWORD key, void* wparam, DWORD lparam);


#ifdef __cplusplus
}
#endif

#endif  /* _WSEAPI_TYPE_H_INCLUDED */

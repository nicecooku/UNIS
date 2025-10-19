


#ifndef _WSEAPI_API_H_INCLUDED
#define _WSEAPI_API_H_INCLUDED

#include "wseapi_type.h"
#include "wseapi_err.h"

#ifdef __cplusplus
extern "C" {
#endif

//DLLAPI  
WSEAPI_RETURN WSEAPI WSEAPI_ServerStart(
	IN const uint32_t dwMaxClient,
	IN const uint32_t nPort,						// 단말기 접속을 위한 소켓 포트
	IN const int nReserved,
	IN WSEAPI_EventHandler pSocketNotifyCallback);	// Reserved 포트

WSEAPI_RETURN WSEAPI WSEAPI_ServerStart(
	IN const uint32_t dwMaxClient,
	IN const uint32_t nPort,						// 단말기 접속을 위한 소켓 포트
	IN const int nReserved,
	IN WSEAPI_EventHandler pSocketNotifyCallback);	// Reserved 포트

typedef WSEAPI_RETURN (WSEAPI *WSEAPI_ServerStart_PTR) (
	IN const uint32_t dwMaxClient,
	IN const uint32_t nPort,						// 단말기 접속을 위한 소켓 포트
	IN const int nReserved,
	IN WSEAPI_EventHandler pSocketNotifyCallback);	// Reserved 포트

//DLLAPI 
WSEAPI_RETURN WSEAPI WSEAPI_ServerStop(IN const uint32_t Port);
typedef WSEAPI_RETURN (WSEAPI *WSEAPI_ServerStop_PTR) (IN const uint32_t Port);

//DLLAPI  
WSEAPI_RETURN WSEAPI WSEAPI_SendData(
	IN const uint32_t hSocket, 
	IN const uint8_t* SendBuf, 
	IN const int32_t SendLen,
	IN const int32_t SendFlag);

typedef WSEAPI_RETURN (WSEAPI *WSEAPI_SendData_PTR) (
	IN const uint32_t hSocket, 
	IN const uint8_t* SendBuf, 
	IN const int32_t SendLen,
	IN const int32_t SendFlag);

//DLLAPI  
WSEAPI_RETURN WSEAPI WSEAPI_CloseSocket(uint32_t hSocket);
typedef WSEAPI_RETURN (WSEAPI *WSEAPI_CloseSocket_PTR)(uint32_t hSocket);

#ifdef __cplusplus
}
#endif

#endif


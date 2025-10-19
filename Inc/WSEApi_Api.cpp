#include "stdafx.h"
#include "wseapi.h"
#include "Server.h"
#include <list>

using namespace std;
///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Internal 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
CRITICAL_SECTION	g_csServer;

list<CServer*>		g_lstServer;	// Server object list

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Internal 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////


extern "C"  DLLAPI 
WSEAPI_RETURN WSEAPI WSEAPI_ServerStart(
	const uint32_t MaxClient, 
	const uint32_t Port, 
	const int Reserved, 
	WSEAPI_EventHandler lpEventHandler)
{
	if(lpEventHandler == NULL) return WSEAPIERR_INVALID_POINTER;

	// Variabl declaration
	CServer* pServer = new CServer(1, Port);
	g_lstServer.push_back(pServer);
	pServer->m_pWSEAPINotifyCallback = lpEventHandler;
	
	pServer->CreateSocketPool(MaxClient);
	if(pServer->Create(Port))
	{
		if(!pServer->Listen())
		{
			WSEAPI_ServerStop(Port);
			return WSEAPIERR_INTERNAL_ERROR;
		}
	}
	else
	{
		return WSEAPIERR_INTERNAL_ERROR;
	}
	
	
	return WSEAPIERR_NONE;

	/*
	BOOL ret = pServer->Start();

	if(ret)
		return WSEAPIERR_NONE;
	else
		return WSEAPIERR_INTERNAL_ERROR;
	*/

}


extern "C"  DLLAPI 
WSEAPI_RETURN WSEAPI WSEAPI_ServerStop(IN const uint32_t Port)
{
	EnterCriticalSection(&g_csServer);
	list<CServer*>::iterator iter = g_lstServer.begin();
	for (; iter != g_lstServer.end(); *iter++)
	{
		CServer* pServer = *iter;

		if(pServer->m_nPort == Port || Port == 0)
		{
			g_lstServer.remove(pServer);

			pServer->ClearSocketPool();
			pServer->Close();
			delete pServer;
			pServer = NULL;
		}
	}
	LeaveCriticalSection(&g_csServer);	
	return WSEAPIERR_NONE;
}

extern "C"  DLLAPI 
WSEAPI_RETURN WSEAPI WSEAPI_SendData(
	IN const uint32_t hSocket, 
	IN const uint8_t* SendBuf, 
	IN const int32_t SendLen,
	IN const int32_t SendFlag)
{
	int32_t SendCount = 0;

	if(hSocket == INVALID_SOCKET) return WSEAPIERR_ERROR;

	EnterCriticalSection(&g_csServer);
	list<CServer*>::iterator iter = g_lstServer.begin();
	for (; iter != g_lstServer.end(); *iter++)
	{
		CServer* pServer = *iter;
		CClient * pClient = pServer->FindClientObject(hSocket);
		if(pClient != NULL)
		{
			if(pClient->m_hSocket != INVALID_SOCKET && pClient->m_IsConnect == TRUE)
			{
				if(pClient->SendData((int8_t*)SendBuf, SendLen, 0) != SendLen)
				{
					// 끊긴것으로 간주하여 삭제한다.
					//pClient->m_hSocket = INVALID_SOCKET;
					pClient->m_IsConnect = FALSE;
				}
				else
				{
					SendCount ++;
				}
			}
		}
	}
	LeaveCriticalSection(&g_csServer);	

	
	if(SendCount)
		return WSEAPIERR_NONE;
	else
		return WSEAPIERR_ERROR;

}


extern "C"  DLLAPI 
WSEAPI_RETURN WSEAPI WSEAPI_CloseSocket(uint32_t hSocket)
{
	EnterCriticalSection(&g_csServer);
	list<CServer*>::iterator iter = g_lstServer.begin();
	for (; iter != g_lstServer.end(); *iter++)
	{
		CServer* pServer = *iter;
		if(pServer)
		{
			CClient * pClient = pServer->FindClientObject(hSocket);
			if(pClient)
			{
				//pClient->Close();
				//pClient->m_hSocket = INVALID_SOCKET;
				pClient->m_IsConnect = FALSE;
			}
		}
	}
	LeaveCriticalSection(&g_csServer);	

	
	return WSEAPIERR_NONE;
}




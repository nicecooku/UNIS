// WorkerThread.cpp: implementation of the CSocketThreadForClient class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ACServer.h"
#include "ClientSocket.h"
#include "ClientSocketPool.h"
#include "SocketThreadForClient.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
//extern  CPtrList				g_Connections[2];	// Terminal, Client Socket connections

CSocketThreadForClient::CSocketThreadForClient(CClientSocketPool& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CSocketThreadForClient::~CSocketThreadForClient()
{
	m_br = FALSE;
	SetEvent(m_rMain.m_hThreadEvent);
	WaitForTermination();

#ifdef _MULTI_THREAD
	// 모든 Packet 데이터 삭제
	m_rMain.m_PacketData.Clear();
#endif
}

void CSocketThreadForClient::Run()
{
#ifdef _MULTI_THREAD
	char msg[1000];
	int ret;
	while(m_br)
	{
		ret = WaitForSingleObject(m_rMain.m_hThreadEvent, INFINITE);
		if (ret == WAIT_FAILED || ret == WAIT_TIMEOUT)
		{
			ResetEvent(m_rMain.m_hThreadEvent);
			continue;
		}
		else
		{
			PACKET_DATA_PTR pObject = NULL;
			while(pObject = m_rMain.m_PacketData.GetNextObject(0))
			{
				//PACKET_HEADER ph; memcpy(&ph, pObject->pData, 32);
				//sprintf(msg, "Client Thread Packet size(%d), len(%d), cmd(%02x), exlen(%d)", m_rMain.m_PacketData.GetPacketSize(), pObject->DataLen, ph.Command, ph.ExtraDataLen);
				
				//message_output(msg);

				CClientSocket* pClient = m_rMain.Find(pObject->hSocket);
				if(pClient)
				{
					
					if(pClient->m_ConnectionStatus == STATUS_CONNECTED || pClient->m_ConnectionStatus == STATUS_LOGON)
					{
						pClient->ProcessPendingRead(pObject->hSocket, pObject->pData, pObject->DataLen);
					}
					SAFE_DELETE(pObject->pData);
					SAFE_DELETE(pObject);
					//m_rMain.m_PacketData.Delete(pObject);
				}

				
			}
		}
		ResetEvent(m_rMain.m_hThreadEvent);
	}
#endif
}


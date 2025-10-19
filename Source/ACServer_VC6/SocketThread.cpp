// WorkerThread.cpp: implementation of the CSocketThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ACServer.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
#include "SocketThread.h"

#include "../../Inc/WSEAPI.h"
#include "Util.h"

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
//extern  CPtrList				g_Connections[2];	// Terminal, Client Socket connections


CSocketThread::CSocketThread(CTerminalSocketPool& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CSocketThread::~CSocketThread()
{
	m_br = FALSE;
	SetEvent(m_rMain.m_hThreadEvent);
	WaitForTermination();

#ifdef _MULTI_THREAD
	// 모든 Packet 데이터 삭제
	m_rMain.m_PacketData.Clear();
#endif
}

void CSocketThread::Run()
{
#ifdef _MULTI_THREAD	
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
				//message_output("Terminal Thread Packet size", m_rMain.m_PacketData.GetPacketSize());
				CTerminalSocket* pTerminal = m_rMain.Find(pObject->hSocket);

				if(pTerminal)
				{
					if(pTerminal->m_ConnectionStatus == STATUS_CONNECTED || pTerminal->m_ConnectionStatus == STATUS_LOGON)
					{
						pTerminal->ProcessPendingRead(pObject->hSocket, pObject->pData, pObject->DataLen);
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


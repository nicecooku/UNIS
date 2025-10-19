// WorkerThread.cpp: implementation of the CSocketThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "FaceServer.h"
//#include "TerminalSocket.h"
#include "SocketThread.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
//extern  CPtrList				g_Connections[2];	// Terminal, Client Socket connections

CSocketThread::CSocketThread(CTerminalSocket& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CSocketThread::~CSocketThread()
{
	m_br = FALSE;
//	SetEvent(m_rMain.m_hThreadEvent);
	WaitForTermination();
#ifdef UNIS_MULTI_THREAD
	// 모든 Packet 데이터 삭제
	m_rMain.m_PacketData.Clear();
#endif
}

void CSocketThread::Run()
{
#ifdef UNIS_MULTI_THREAD	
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
			while(pObject = m_rMain.m_PacketData.GetNextObject(m_rMain.m_TerminalInfo.TerminalID))
			{
				if(m_rMain.m_ConnectionStatus == STATUS_CONNECTED || m_rMain.m_ConnectionStatus == STATUS_LOGON)
				{
					m_rMain.ProcessPendingRead(pObject->hSocket, pObject->pData, pObject->DataLen);
				}
				if(pObject->pData) SAFE_DELETE(pObject->pData);
				SAFE_DELETE(pObject);
				//m_rMain.m_PacketData.Delete(pObject);
			}
		}
		ResetEvent(m_rMain.m_hThreadEvent);
	}
#endif
}


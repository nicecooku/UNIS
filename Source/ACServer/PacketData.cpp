// PacketData.cpp: implementation of the CPacketData class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "PacketData.h"

#include "util.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CPacketData::CPacketData()
{
	InitializeCriticalSection(&m_cs);
}

CPacketData::~CPacketData()
{
	DeleteCriticalSection(&m_cs);
}

void CPacketData::Add(PACKET_DATA_PTR pObject)
{
	EnterCriticalSection(&m_cs);
	if(pObject) m_lstPacket.push_back(pObject);
	LeaveCriticalSection(&m_cs);
}

void CPacketData::Delete(PACKET_DATA_PTR pTagetObject)
{
	EnterCriticalSection(&m_cs);
	list<PACKET_DATA_PTR>::iterator iter = m_lstPacket.begin();
	for (; iter != m_lstPacket.end(); *iter++)
	{
		PACKET_DATA_PTR pObject = *iter;
		if(pObject != NULL && pObject == pTagetObject)	
		{
			m_lstPacket.erase(iter);
			if(pObject->pData) SAFE_DELETE(pObject->pData);
			SAFE_DELETE(pObject);
			break;
		}
	}
	LeaveCriticalSection(&m_cs);	
}

void CPacketData::Clear()
{
#ifdef _MULTI_THREAD
	EnterCriticalSection(&m_cs);
	list<PACKET_DATA_PTR>::iterator iter = m_lstPacket.begin();
	for (; iter != m_lstPacket.end(); *iter++)
	{
		PACKET_DATA_PTR pObject = *iter;
		if(pObject)	
		{
			if(pObject->pData) SAFE_DELETE(pObject->pData);
			SAFE_DELETE(pObject);
		}
	}

	m_lstPacket.clear();
	LeaveCriticalSection(&m_cs);
#endif
}

PACKET_DATA_PTR CPacketData::GetNextObject(long TerminalID)
{
	PACKET_DATA_PTR pRetObject = NULL;
#ifdef _MULTI_THREAD
	EnterCriticalSection(&m_cs);
	
	//message_output(TerminalID, "Client Thread Packet data", m_lstPacket.size());
	
	list<PACKET_DATA_PTR>::iterator iter = m_lstPacket.begin();
	for (; iter != m_lstPacket.end(); *iter++)
	{
		PACKET_DATA_PTR pObject = *iter;
		if(pObject)	
		{
			m_lstPacket.erase(iter);
			pRetObject = pObject;
			break;
		}
	}
	LeaveCriticalSection(&m_cs);
#endif
	return pRetObject;

}

int CPacketData::GetPacketSize()
{
	EnterCriticalSection(&m_cs);
	int size  = m_lstPacket.size();
	LeaveCriticalSection(&m_cs);

	return size;
}
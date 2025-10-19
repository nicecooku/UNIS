// RFID.cpp: implementation of the CRFID class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "MainFrame.h"
#include "RFID.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
CRFID::CRFID()
{
	InitializeCriticalSection(&m_cs);
	m_RFIDPool = new CMemoryPool<RFID_INFO>();
	m_RFIDPool->Create(DEFAULT_RFID);	
}

CRFID::~CRFID()
{
	SAFE_DELETE(m_RFIDPool);
	DeleteCriticalSection(&m_cs);
}

void CRFID::Add(RFID_INFO * pInputRFID)
{
	EnterCriticalSection(&m_cs);
	RFID_INFO* pRFID = m_RFIDPool->Allocate();
	pRFID->UserID = pInputRFID->UserID;
	memcpy(pRFID->szRFID, pInputRFID->szRFID, SIZE_CARDNUM);

	m_lstRFID.push_back(pRFID);

	LeaveCriticalSection(&m_cs);
}

void CRFID::Modify(RFID_INFO * pInputRFID)
{
	EnterCriticalSection(&m_cs);
	RFID_INFO* pRFID = GetRFID(pInputRFID->UserID);
	if(pRFID)
	{
		memcpy(pRFID->szRFID, pInputRFID->szRFID, sizeof(pInputRFID->szRFID));
	}
	LeaveCriticalSection(&m_cs);
}

void CRFID::Delete(long UserID)
{
	EnterCriticalSection(&m_cs);
	list<RFID_INFO*>::iterator iter = m_lstRFID.begin();
	for (; iter != m_lstRFID.end(); )
	{
		RFID_INFO* pRFID = *iter;
		if(pRFID->UserID == UserID)
		{
			m_RFIDPool->DeAllocate(pRFID);
			iter = m_lstRFID.erase(iter);
		}
		else
		{
			*iter++;
		}
	}
	LeaveCriticalSection(&m_cs);
}

long CRFID::CompareRFID(char* pszRFID)
{
	EnterCriticalSection(&m_cs);
	list<RFID_INFO*>::iterator iter = m_lstRFID.begin();
	for (; iter != m_lstRFID.end(); *iter++)
	{
		RFID_INFO* pRFID = *iter;
		if(strcmp((char*)pRFID->szRFID, pszRFID) == 0)
		{
			LeaveCriticalSection(&m_cs);
			return ERR_NONE;
		}
	}

	LeaveCriticalSection(&m_cs);
	return ERR_INVALID_USER;
}

long CRFID::CompareRFIDWithUserID(long UserID, char* pszRFID)
{
	EnterCriticalSection(&m_cs);
	list<RFID_INFO*>::iterator iter = m_lstRFID.begin();
	for (; iter != m_lstRFID.end(); *iter++)
	{
		RFID_INFO* pRFID = *iter;
		if(pRFID->UserID == UserID)
		{
			if(strcmp((char*)pRFID->szRFID, pszRFID) == 0)
			{
				LeaveCriticalSection(&m_cs);
				return ERR_NONE;
			}
		}
	}
	
	LeaveCriticalSection(&m_cs);
	if(UserID > 0)  
		return ERR_MATCHING; // 1:1 일 경우 인증 실패 
	else
		return ERR_INVALID_USER; // 1:N 일 경우 유요하지 않는 사용자
}

void CRFID::Clear(void)
{
	EnterCriticalSection(&m_cs);
	list<RFID_INFO*>::iterator iter = m_lstRFID.begin();
	for (; iter != m_lstRFID.end(); *iter++)
	{
		RFID_INFO* pRFID = *iter;
		m_RFIDPool->DeAllocate(pRFID);
	}
	m_lstRFID.clear();
	LeaveCriticalSection(&m_cs);
}


long CRFID::FindUser(char* pszRFID)
{
	EnterCriticalSection(&m_cs);
	list<RFID_INFO*>::iterator iter = m_lstRFID.begin();
	for (; iter != m_lstRFID.end(); *iter++)
	{
		RFID_INFO* pRFID = *iter;
		if(strcmp((char*)pRFID->szRFID, pszRFID) == 0)
		{
			LeaveCriticalSection(&m_cs);
			return pRFID->UserID;
		}
	}

	LeaveCriticalSection(&m_cs);
	return -1;
}


RFID_INFO* CRFID::GetRFID(long UserID)
{
	EnterCriticalSection(&m_cs);
	list<RFID_INFO*>::iterator iter = m_lstRFID.begin();
	for (; iter != m_lstRFID.end(); *iter++)
	{
		RFID_INFO* pRFID = *iter;
		if(pRFID->UserID == UserID)
		{
			LeaveCriticalSection(&m_cs);
			return pRFID;
		}
	}
	LeaveCriticalSection(&m_cs);	

	return NULL;
}

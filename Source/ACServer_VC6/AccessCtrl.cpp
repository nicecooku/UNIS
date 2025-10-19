// AccessCtrl.cpp: implementation of the CAccessCtrl class.
//
//////////////////////////////////////////////////////////////////////


#include "stdafx.h"
#include "AccessCtrl.h"
#include "util.h"

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CAccessCtrl::CAccessCtrl()
{
	InitializeCriticalSection(&m_cs);
	m_mpAccessGroup = new CMemoryPool<ACCESS_GROUP_S>();
	m_mpAccessGroup->Create(MAX_ACCESS_GROUP);
	m_mpAccessArea = new CMemoryPool<ACCESS_AREA>();
	m_mpAccessArea->Create(MAX_ACCESS_AREA);
	m_mpAccessTime = new CMemoryPool<ACCESSCTRL_TIME>();
	m_mpAccessTime->Create(MAX_ACCESSCTRL_TIME);
	m_mpHolidays = new CMemoryPool<HOLIDAYS>();
	m_mpHolidays->Create(MAX_HOLIDAYS);
	m_mpTimezone = new CMemoryPool<TIMEZONE>();
	m_mpTimezone->Create(MAX_TIMEZONE);

}

CAccessCtrl::~CAccessCtrl()
{
	SAFE_DELETE(m_mpAccessGroup);
	SAFE_DELETE(m_mpAccessArea);
	SAFE_DELETE(m_mpAccessTime);
	SAFE_DELETE(m_mpHolidays);
	SAFE_DELETE(m_mpTimezone);
	DeleteCriticalSection(&m_cs);
}


void CAccessCtrl::Clear(void)
{
	EnterCriticalSection(&m_cs);

	list<ACCESS_GROUP_S*>::iterator iter1 = m_lstAccessGroup.begin();
	for (; iter1 != m_lstAccessGroup.end(); *iter1++)
	{
		ACCESS_GROUP_S* pObject = *iter1;
		m_mpAccessGroup->DeAllocate(pObject);
	}
	m_lstAccessGroup.clear();

	list<ACCESS_AREA*>::iterator iter2 = m_lstAccessArea.begin();
	for (; iter2 != m_lstAccessArea.end(); *iter2++)
	{
		ACCESS_AREA* pObject = *iter2;
		m_mpAccessArea->DeAllocate(pObject);
	}
	m_lstAccessArea.clear();

	list<ACCESSCTRL_TIME*>::iterator iter3 = m_lstAccessTime.begin();
	for (; iter3 != m_lstAccessTime.end(); *iter3++)
	{
		ACCESSCTRL_TIME* pObject = *iter3;
		m_mpAccessTime->DeAllocate(pObject);
	}
	m_lstAccessTime.clear();

	list<HOLIDAYS*>::iterator iter4 = m_lstHolidays.begin();
	for (; iter4 != m_lstHolidays.end(); *iter4++)
	{
		HOLIDAYS* pObject = *iter4;
		m_mpHolidays->DeAllocate(pObject);
	}
	m_lstHolidays.clear();

	list<TIMEZONE*>::iterator iter5 = m_lstTimezone.begin();
	for (; iter5 != m_lstTimezone.end(); *iter5++)
	{
		TIMEZONE* pObject = *iter5;
		m_mpTimezone->DeAllocate(pObject);
	}
	m_lstTimezone.clear();
	LeaveCriticalSection(&m_cs);
}

void CAccessCtrl::Add(ACCESS_GROUP_S * pAccessGroup)
{
	EnterCriticalSection(&m_cs);
	ACCESS_GROUP_S* pInfo = m_mpAccessGroup->Allocate();
	memcpy(pInfo, pAccessGroup, sizeof(ACCESS_GROUP_S));
	m_lstAccessGroup.push_back(pInfo);
	LeaveCriticalSection(&m_cs);
}

void CAccessCtrl::Add(ACCESS_AREA * pAccessArea)
{
	EnterCriticalSection(&m_cs);
	ACCESS_AREA* pInfo = m_mpAccessArea->Allocate();
	memcpy(pInfo, pAccessArea, sizeof(ACCESS_AREA));
	m_lstAccessArea.push_back(pInfo);
	LeaveCriticalSection(&m_cs);
}

void CAccessCtrl::Add(ACCESSCTRL_TIME * pAccessTime)
{
	EnterCriticalSection(&m_cs);
	ACCESSCTRL_TIME* pInfo = m_mpAccessTime->Allocate();
	memcpy(pInfo, pAccessTime, sizeof(ACCESSCTRL_TIME));
	m_lstAccessTime.push_back(pInfo);
	LeaveCriticalSection(&m_cs);
}

void CAccessCtrl::Add(HOLIDAYS * pHolidays)
{
	EnterCriticalSection(&m_cs);
	HOLIDAYS* pInfo = m_mpHolidays->Allocate();
	memcpy(pInfo, pHolidays, sizeof(HOLIDAYS));
	m_lstHolidays.push_back(pInfo);
	LeaveCriticalSection(&m_cs);
}

void CAccessCtrl::Add(TIMEZONE * pTimezone)
{
	EnterCriticalSection(&m_cs);
	TIMEZONE* pInfo = m_mpTimezone->Allocate();
	memcpy(pInfo, pTimezone, sizeof(TIMEZONE));
	m_lstTimezone.push_back(pInfo);
	LeaveCriticalSection(&m_cs);
}

void* CAccessCtrl::Find(char* szCode, char Target)
{
	EnterCriticalSection(&m_cs);

	if(Target == 'Z')
	{
		list<TIMEZONE*>::iterator iter = m_lstTimezone.begin();
		for (; iter != m_lstTimezone.end(); *iter++)
		{
			TIMEZONE* pObject = *iter;
			if(strncmp((char*)&pObject->TimezoneCode.szCode, szCode, SIZE_CODE4) == 0)
			{
				LeaveCriticalSection(&m_cs);
				return pObject;
			}
		}
	} 
	else if(Target == 'G')
	{
		list<ACCESS_GROUP_S*>::iterator iter = m_lstAccessGroup.begin();
		for (; iter != m_lstAccessGroup.end(); *iter++)
		{
			ACCESS_GROUP_S* pObject = *iter;
			if(strncmp((char*)&pObject->AccessGroupCode.szCode, szCode, SIZE_CODE4) == 0)
			{
				LeaveCriticalSection(&m_cs);
				return pObject;
			}
		}
	}
	else if(Target == 'A')
	{
		list<ACCESS_AREA*>::iterator iter = m_lstAccessArea.begin();
		for (; iter != m_lstAccessArea.end(); *iter++)
		{
			ACCESS_AREA* pObject = *iter;
			if(strncmp((char*)&pObject->AccessAreaCode.szCode, szCode, SIZE_CODE4) == 0)
			{
				LeaveCriticalSection(&m_cs);
				return pObject;
			}
		}
	}
	else if(Target == 'T')
	{
		list<ACCESSCTRL_TIME*>::iterator iter = m_lstAccessTime.begin();
		for (; iter != m_lstAccessTime.end(); *iter++)
		{
			ACCESSCTRL_TIME* pObject = *iter;
			if(strncmp((char*)&pObject->AccessTimeCode.szCode, szCode, SIZE_CODE4) == 0)
			{
				LeaveCriticalSection(&m_cs);
				return pObject;
			}
		}
	}
	else if(Target == 'H')
	{
		list<HOLIDAYS*>::iterator iter = m_lstHolidays.begin();
		for (; iter != m_lstHolidays.end(); *iter++)
		{
			HOLIDAYS* pObject = *iter;
			if(strncmp((char*)&pObject->HolidaysCode.szCode, szCode, SIZE_CODE4) == 0)
			{
				LeaveCriticalSection(&m_cs);
				return pObject;
			}
		}
	}	
	LeaveCriticalSection(&m_cs);
	return NULL;
}

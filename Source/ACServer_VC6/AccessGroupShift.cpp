// AccessGroupShift.cpp: implementation of the CAccessGroupShift class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "MainFrame.h"
#include "AccessGroupShift.h"
#include "util.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CAccessGroupShift::CAccessGroupShift(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);
	// User 정보를 위한 메모리 풀
	m_GroupPool = new CMemoryPool<ACCESS_GROUP_SHIFT_SCHEDULE>();
	m_GroupPool->Create(1);
}

CAccessGroupShift::~CAccessGroupShift()
{
	SAFE_DELETE(m_GroupPool);
	DeleteCriticalSection(&m_cs);
}

ACCESS_GROUP_SHIFT_SCHEDULE* CAccessGroupShift::Add(ACCESS_GROUP_SHIFT_SCHEDULE * pGroupData)
{
	ACCESS_GROUP_SHIFT_SCHEDULE* pObject = NULL;

	EnterCriticalSection(&m_cs);

	if(pGroupData)
	{
		pObject = m_GroupPool->Allocate();
		memcpy(pObject, pGroupData, sizeof(ACCESS_GROUP_SHIFT_SCHEDULE));
		m_lstGroupShift.push_back(pObject);
	}

	LeaveCriticalSection(&m_cs);

	return pObject;
}


void CAccessGroupShift::Clear(void)
{
	EnterCriticalSection(&m_cs);
	list<ACCESS_GROUP_SHIFT_SCHEDULE*>::iterator iter = m_lstGroupShift.begin();
	for (; iter != m_lstGroupShift.end(); *iter++)
	{
		ACCESS_GROUP_SHIFT_SCHEDULE* pObject = *iter;
		m_GroupPool->DeAllocate(pObject);
	}
	m_lstGroupShift.clear();
	LeaveCriticalSection(&m_cs);
}

ACCESS_GROUP_SHIFT_SCHEDULE* CAccessGroupShift::Find(char *pDate, char *pBeforeGroup)
{
	EnterCriticalSection(&m_cs);

	ACCESS_GROUP_SHIFT_SCHEDULE* pRetObject = NULL;
	list<ACCESS_GROUP_SHIFT_SCHEDULE*>::iterator iter = m_lstGroupShift.begin();
	for (; iter != m_lstGroupShift.end(); *iter++)
	{
		ACCESS_GROUP_SHIFT_SCHEDULE* pObject = *iter;
		if(pObject)
		{
			char szDate[SIZE_DATEONLY+1]={0,};
			sprintf(szDate, "%s", pObject->BasicDate);
			if(strncmp(pDate, szDate, SIZE_DATEONLY) >= 0 && 
			   strncmp(pObject->TargetGroup, pBeforeGroup, SIZE_CODE4) == 0)
			{
				pRetObject = pObject;
				break;
			}
		}
	}
	LeaveCriticalSection(&m_cs);

	return pRetObject;
}

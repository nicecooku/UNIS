// User.cpp: implementation of the CUser class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "FaceServer.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"
#include "MainFrame.h"
#include "User.h"
#include "Util.h"
//#include "CmdDownThread.h"
//#include "Terminal.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

extern BYTE FaceData[EXTRA_DATASIZE*2];
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
CUser::CUser(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);
}

CUser::~CUser()
{
	Clear();
	DeleteCriticalSection(&m_cs);
}


void CUser::Add(LONG uid, USER_TEMPLATE * pUser)
{
	EnterCriticalSection(&m_cs);
	
	m_mapUser[uid] = pUser;

	LeaveCriticalSection(&m_cs);
}

void CUser::Delete(long UserID)
{
	EnterCriticalSection(&m_cs);

	USER_TEMPLATE *pUserTemplate = NULL;
	m_mapUserIter = m_mapUser.find(UserID);
	if(m_mapUserIter != m_mapUser.end())
	{		
		pUserTemplate = m_mapUserIter->second;
		
		if(pUserTemplate != NULL)
		{
			for(int i = 0; i < pUserTemplate->faceCount; i++)
			{
				delete [] pUserTemplate->faceIdx[i].face;
				pUserTemplate->faceIdx[i].face = NULL;
			}
			
			delete [] pUserTemplate->faceIdx;
			pUserTemplate->faceIdx = NULL;
			
			delete pUserTemplate;	
			pUserTemplate = NULL;
			
			m_mapUser.erase(m_mapUserIter);
		}
	}

	LeaveCriticalSection(&m_cs);
}

void CUser::Clear(void)
{
	message_output("User::Clear - Start");

	EnterCriticalSection(&m_cs);
	if(m_mapUser.size() > 0)
	{
		for(m_mapUserIter = m_mapUser.begin(); m_mapUserIter != m_mapUser.end(); )
		{
			USER_TEMPLATE *pUserTemplate = m_mapUserIter->second;
			if(pUserTemplate != NULL)
			{
				for(int i = 0; i < pUserTemplate->faceCount; i++)
				{
					delete [] pUserTemplate->faceIdx[i].face;
				}
				
				delete [] pUserTemplate->faceIdx;
				
				delete pUserTemplate;
			}
			m_mapUser.erase(m_mapUserIter++);
		}			
	}
	LeaveCriticalSection(&m_cs);
	message_output("User::Clear - End");
}

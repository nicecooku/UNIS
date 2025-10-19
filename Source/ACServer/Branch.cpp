// Branch.cpp: implementation of the CBranch class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"


#include "../../Inc/PeopleCountDefine.h"


#include "Branch.h"
#include "TerminalSocketPool.h"
#include "TerminalSocket.h"



#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

extern CMainFrame*			g_MainFrame;
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CBranch::CBranch(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);
	m_BranchPool = new CMemoryPool<DB_BRANCH_INFO>();
	m_BranchPool->Create(DEFAULT_BRANCH);	
}

CBranch::~CBranch()
{
	SAFE_DELETE(m_BranchPool);
	DeleteCriticalSection(&m_cs);
}


void CBranch::Add(DB_BRANCH_INFO* pInputBranch)
{
	EnterCriticalSection(&m_cs);
	DB_BRANCH_INFO* pBranch = m_BranchPool->Allocate();
	memcpy(pBranch, pInputBranch, sizeof(DB_BRANCH_INFO));

	m_lstBranch.push_back(pBranch);

	LeaveCriticalSection(&m_cs);
}

void CBranch::Modify(DB_BRANCH_INFO * pInputBranch)
{
	EnterCriticalSection(&m_cs);
	DB_BRANCH_INFO* pBranch = GetBranch(pInputBranch->Code);
	if(pBranch)
	{
		memcpy(pBranch, pInputBranch, sizeof(DB_BRANCH_INFO));
	}
	LeaveCriticalSection(&m_cs);
}

void CBranch::Delete(char* pszBranchCode)
{
	EnterCriticalSection(&m_cs);
	list<DB_BRANCH_INFO*>::iterator iter = m_lstBranch.begin();
	for (; iter != m_lstBranch.end(); )
	{
		DB_BRANCH_INFO* pBranch = *iter;
		if(strcmp(pBranch->Code, pszBranchCode) == 0)
		{
			m_BranchPool->DeAllocate(pBranch);
			iter = m_lstBranch.erase(iter);
		}
		else
		{
			*iter++;
		}
	}
	LeaveCriticalSection(&m_cs);
}

void CBranch::Clear(void)
{
	EnterCriticalSection(&m_cs);
	list<DB_BRANCH_INFO*>::iterator iter = m_lstBranch.begin();
	for (; iter != m_lstBranch.end(); *iter++)
	{
		DB_BRANCH_INFO* pBranch = *iter;
		m_BranchPool->DeAllocate(pBranch);
	}
	m_lstBranch.clear();
	LeaveCriticalSection(&m_cs);
}


DB_BRANCH_INFO* CBranch::GetBranch(char* pszBranchCode)
{
	EnterCriticalSection(&m_cs);
	list<DB_BRANCH_INFO*>::iterator iter = m_lstBranch.begin();
	for (; iter != m_lstBranch.end(); *iter++)
	{
		DB_BRANCH_INFO* pBranch = *iter;
		if(strcmp(pBranch->Code, pszBranchCode) == 0)
		{
			LeaveCriticalSection(&m_cs);
			return pBranch;
		}
	}
	LeaveCriticalSection(&m_cs);	

	return NULL;
}

void CBranch::MakeZoneInfo(void)
{
	// Make Zone Info List
	DWORD dwLen;
	list<DB_BRANCH_INFO*>::iterator branch = m_lstBranch.begin();
	for (; branch != m_lstBranch.end(); *branch++)
	{
		DB_BRANCH_INFO* pObject = *branch;
		long nCount = 0;
		if(pObject)
		{
			char limit[1024];
			long ZoneID = 0;
			long TerminalID = 0;

			sprintf(limit, "where l_tid = tt.l_id and tt.c_Office = '%s' and l_zone > 0 order by l_zone", pObject->Code);
			
			BYTE retVal = theApp.udbMain.dbFetchRead("izoneinfo z, tterminal tt", 2, limit,
				"z.l_zone", COL_LONG, &ZoneID, sizeof LONG, &dwLen,
				"z.l_tid", COL_LONG, &TerminalID, sizeof LONG, &dwLen);
			
			if(RSP_OK == retVal)
			{
				while(theApp.udbMain.dbFetchGet() == RSP_OK)
				{
					pObject->ZoneID[nCount] = ZoneID;
					pObject->TerminalID[nCount] = TerminalID;
					nCount ++;
				}
			}

			theApp.udbMain.dbFetchEnd();
			pObject->ZoneCount = nCount;
		}
	}
}

void CBranch::SetLastRcvTime(char* pszBranchCode, int ZoneID)
{
	DB_BRANCH_INFO* pBranch = GetBranch(pszBranchCode);
	if(pBranch)
	{
		for(int i = 0; i < MAX_ZONE_NUMBER; i ++)
		{
			if(pBranch->ZoneID[i] == ZoneID)
			{
				//pBranch->LastRcvTm[i] = CTime::GetCurrentTime();
				break;
			}
		}
	}
}

void CBranch::CheckSensorStatus(void)
{
	/*
	CTerminalSocket* pTerminal = NULL;
	TERMINAL_STATE	ts; memset(&ts, 0, sizeof(TERMINAL_STATE));

	list<DB_BRANCH_INFO*>::iterator branch = m_lstBranch.begin();
	for (; branch != m_lstBranch.end(); *branch++)
	{
		DB_BRANCH_INFO* pObject = *branch;
		for(int i = 0; i < MAX_ZONE_NUMBER; i ++)
		{
			if(pObject->ZoneID[i] > 0)
			{
				// 근무시간 중 한시간 이상 카운트가 없는 센서 체크하여 Warning 및 이메일
				CTime CurrTime = CTime::GetCurrentTime();
				CString strCurrTime;
				strCurrTime.Format("%2d%02d", CurrTime.GetHour(), CurrTime.GetMinute());
				CString strWorkTime;
				strWorkTime = pObject->WorkTimeInfo.WorkTime[CurrTime.GetDayOfWeek()-1].Period;
				int curr = atoi(strCurrTime);
				int start = atoi(strWorkTime.Mid(0,4));
				int end = atoi(strWorkTime.Mid(4,4));

				if(curr < start && end > 2400) curr += 2400;
				if(curr >= start && curr < end)
				{
					// 근무시간.
					CTimeSpan TimeSpan = CurrTime - pObject->LastRcvTm[i];
					long Interval = TimeSpan.GetTotalSeconds();

					pTerminal = g_MainFrame->m_pTerminalPool->FindWithID(pObject->TerminalID[i]);
					if(pTerminal)
					{
						if(Interval > 60)//60*60) // 1시간
						{
							// 한시간 동안 Sensor 카운트 없음.
							ts.state = pTerminal->m_curState.state;
							ts.each.counter = 1;
						}
						else
						{
							ts.state = pTerminal->m_curState.state;
							ts.each.counter = 0;
						}

						pTerminal->m_curState.state = pTerminal->ProcTerminalState(pTerminal->m_TerminalInfo.TerminalID, pTerminal->m_curState, ts);
					}
				}
			}
		}
	}
	*/
}

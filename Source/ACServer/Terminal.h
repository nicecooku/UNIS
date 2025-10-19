// Terminal.h: interface for the CTerminal class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_TERMINAL_H__05B27C42_36F3_450A_B813_6894200984F5__INCLUDED_)
#define AFX_TERMINAL_H__05B27C42_36F3_450A_B813_6894200984F5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#include "Predefine.h"
#include "MemoryPool.h"
#include <list>
#include <atlcoll.h>

using namespace std;

class CTerminal  
{
public:
	CMemoryPool<TERMINAL_INFO>*		m_TerminalPool;
//	list<TERMINAL_INFO*>			m_lstTerminal;
	CAtlMap<long, TERMINAL_INFO*>	m_mapTerminal;
public:
	CTerminal();
	virtual ~CTerminal();
	void Add(TERMINAL_INFO * pTermainl);
	void Modify(TERMINAL_INFO * pTerminal);
	void Delete(long TerminalID);
	long GetInfoCount();

	TERMINAL_INFO* Find(long TerminalID);
	void Clear(void);
	long GetBlankTerminalID();

	// 커스터마이징 버전에서 사용
	bool AddTerminalCommandForInsertUser(CMainFrame& rMain, long uid, LPCSTR strName, LPCSTR strUnique, LPCSTR strCard);
	bool AddTerminalCommandForInsertUser(CMainFrame& rMain, long uid);
	void ProcessEmergencyStatus(CMainFrame *pMain, long tid, long emType);

	// 정식 버전에서 사용
	bool CreateCommandForInsertUser(CMainFrame& rMain, long uid, long process, LPCSTR accessGroup, LPCSTR officeCode);
	bool CreateCommandForDeleteUser(CMainFrame& rMain, long uid);
	bool CreateCommandForInsertBlacklist(CMainFrame& rMain, long uid);
	bool CreateCommandForDeleteBlacklist(CMainFrame& rMain, long uid);

	bool CreateCommandForTimezoneData(CMainFrame& rMain, long tid, BYTE *pTZ, long lenTZ);
	bool CreateCommandForHolidayData(CMainFrame& rMain, long tid, BYTE *pHD, long lenHD);
	bool CreateCommandForAccessTimeData(CMainFrame& rMain, long tid, BYTE *pAT, long lenAT);
	bool CreateCommandForAccessGroupData(CMainFrame& rMain, long tid, BYTE *pAG, long lenAG);

protected:
	CRITICAL_SECTION	m_cs;
};

#endif // !defined(AFX_TERMINAL_H__05B27C42_36F3_450A_B813_6894200984F5__INCLUDED_)

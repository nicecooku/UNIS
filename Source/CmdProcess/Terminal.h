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
using namespace std;

class CTerminal  
{
public:
	CMemoryPool<TERMINAL_INFO>*		m_TerminalPool;
	list<TERMINAL_INFO*>			m_lstTerminal;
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


	// 정식 버전에서 사용
	bool CreateCommandForInsertUser(CMainFrame& rMain, long uid, long process, LPCSTR accessGroup, LPCSTR officeCode);
	bool CreateCommandForDeleteUser(CMainFrame& rMain, long uid, LPCSTR officeCode);
	bool CreateCommandForInsertBlacklist(CMainFrame& rMain, long uid, long process);
	bool CreateCommandForDeleteBlacklist(CMainFrame& rMain, long uid);

protected:
	CRITICAL_SECTION	m_cs;
};

#endif // !defined(AFX_TERMINAL_H__05B27C42_36F3_450A_B813_6894200984F5__INCLUDED_)

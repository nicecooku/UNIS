// CmdDownThread.h: interface for the CCmdDownThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_CMDDOWNTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)
#define AFX_CMDDOWNTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"

class CMainFrame;

class CCmdDownThread : public CThread   
{
public:
	CCmdDownThread(CMainFrame& rMain);
	virtual ~CCmdDownThread();
	
	void Run();

public:
	BOOL	m_br;
	long	nProcessCount;


private:
	CMainFrame&		m_rMain;
};

class CCmdMakeThread : public CThread   
{
public:
	CCmdMakeThread(CMainFrame& rMain);
	virtual ~CCmdMakeThread();
	
	void Run();
	
public:
	BOOL	m_br;
	long	nProcessCount;
	
	
private:
	CMainFrame&		m_rMain;
};

bool OverCountMaxCommandDown();
bool CheckChangedInfo(CMainFrame& m_rMain);
bool ProcessAutoDown(CMainFrame& rMain);
bool InsertAutoDownList(UINT Target, UINT Process, long id, LPCSTR AccessGroup, LPCSTR OffceCode, bool bForce = false);
bool InsertAutoDownList(UINT Target, UINT Process, long tid, long uid, LPCSTR AccessGroup, LPCSTR OffceCode, bool bForce = false);
bool DeleteAutoDownCommand(UINT Target, long id);
bool ProcessCommandDeleteAllTerminalUser(CMainFrame& rMain, long tid);

#endif // !defined(AFX_CMDDOWNTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)

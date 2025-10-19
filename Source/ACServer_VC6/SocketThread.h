// WorkerThread.h: interface for the CSocketThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_SOCKETTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)
#define AFX_SOCKETTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"
#include "Predefine.h"	// Added by ClassView
//#include "TerminalSocketPool.h"

class CTerminalSocketPool;

class CSocketThread : public CThread   
{
public:
	CSocketThread(CTerminalSocketPool& rMain);
	virtual ~CSocketThread();
	void Run();

	BOOL			m_br;

private:
	CTerminalSocketPool&		m_rMain;
};

#endif // !defined(AFX_SOCKETTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)

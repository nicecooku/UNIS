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

class CTerminalSocket;

class CSocketThread : public CThread   
{
public:
	CSocketThread(CTerminalSocket& rMain);
	virtual ~CSocketThread();
	
	void Run();
public:
	BOOL			m_br;

private:
	CTerminalSocket&		m_rMain;
};

#endif // !defined(AFX_WORKERTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)

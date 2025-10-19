// WorkerThread.h: interface for the CSocketThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_SOCKETTHREADFORCLIENT_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)
#define AFX_SOCKETTHREADFORCLIENT_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"
#include "Predefine.h"	// Added by ClassView

class CClientSocketPool;

class CSocketThreadForClient : public CThread   
{
public:
	CSocketThreadForClient(CClientSocketPool& rMain);
	virtual ~CSocketThreadForClient();
	
	void Run();
public:
	BOOL			m_br;

private:
	CClientSocketPool&		m_rMain;
};

#endif // !defined(AFX_SOCKETTHREADFORCLIENT_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)

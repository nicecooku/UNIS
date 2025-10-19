// MsgOutThread.h: interface for the CMsgOutThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_MSGOUTTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)
#define AFX_MSGOUTTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"

class CMainFrame;

class CMsgOutThread : public CThread   
{
public:
	CMsgOutThread(CMainFrame& rMain);
	virtual ~CMsgOutThread();
	
	void Run();

public:
	BOOL			m_br;

private:
	CMainFrame&		m_rMain;
	DWORD			m_nLogCount;
};

#endif // !defined(AFX_MSGOUTTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)

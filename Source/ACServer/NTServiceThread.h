// NTServiceThread.h: interface for the CNTServiceThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_NTSERVICETHREAD_H__55EE1584_9CBB_43AC_9403_D03BA2749A4A__INCLUDED_)
#define AFX_NTSERVICETHREAD_H__55EE1584_9CBB_43AC_9403_D03BA2749A4A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"

class CMainFrame;
class CNTService;

class CNTServiceThread  : public CThread  
{
public:
	CNTServiceThread(CMainFrame& rMain);
	virtual ~CNTServiceThread();
	CNTService * pMyService;
	void Stop();
	void Run();

private:	
	CMainFrame&		m_rMain;
	BOOL			m_br;
};

#endif // !defined(AFX_NTSERVICETHREAD_H__55EE1584_9CBB_43AC_9403_D03BA2749A4A__INCLUDED_)

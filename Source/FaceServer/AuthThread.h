// AuthThread.h: interface for the CAuthThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_AUTHTHREAD_H__0BE9E4DF_B05F_4A31_97C6_430E8CB54DF8__INCLUDED_)
#define AFX_AUTHTHREAD_H__0BE9E4DF_B05F_4A31_97C6_430E8CB54DF8__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"

class CAuthThread : public CThread 
{
public:
	void SendResult(MATCH_INFO *pMatchInfo);
	CAuthThread();
	CAuthThread(CMainFrame& rMain);
	virtual ~CAuthThread();

	void Run();
private:
	CMainFrame&			m_rMain;
	BOOL				m_br;

};

#endif // !defined(AFX_AUTHTHREAD_H__0BE9E4DF_B05F_4A31_97C6_430E8CB54DF8__INCLUDED_)

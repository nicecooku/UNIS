// AuthThread.h: interface for the CAuthThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_AUTHTHREAD_H__73556036_5530_4A34_9D33_E60C3840A7A0__INCLUDED_)
#define AFX_AUTHTHREAD_H__73556036_5530_4A34_9D33_E60C3840A7A0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"

class CAuthThread : public CThread  
{
public:
	CAuthThread();
	CAuthThread(CMainFrame& rMain);
	virtual ~CAuthThread();

	void Run();
	void VerfiyMatch(MATCH_INFO* pVerifyInfo);
	void IdentifyMatch(MATCH_INFO* pVerifyInfo);
	void SendResult(MATCH_INFO* pMatchInfo);
	
public:
	SOCKET				m_hSocket;
private:
	CMainFrame&			m_rMain;
	BOOL				m_br;
};

#endif // !defined(AFX_AUTHTHREAD_H__73556036_5530_4A34_9D33_E60C3840A7A0__INCLUDED_)

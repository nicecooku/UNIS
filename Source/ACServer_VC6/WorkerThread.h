// WorkerThread.h: interface for the CWorkerThread class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_WORKERTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)
#define AFX_WORKERTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Thread.h"
#include "../../inc/DDNS.h"

class CMainFrame;
class CDDNSSocket;


struct stWorkTime
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	date[SIZE_DATEONLY+1];	
	char	time[SIZE_TIMEONLY+1];	
};

class CWorkerThread : public CThread   
{
public:
	CWorkerThread(CMainFrame& rMain);
	virtual ~CWorkerThread();
	
	void Run();

	// 로그데이터 업로드 체크
	void CheckLogUploads(void);
	// 외부 APP로부터 DB 정보가 변경되었는 확인
	void CheckChangedInfo(CMainFrame& m_rMain);

	void DynamicUpdate();

public:
	BOOL				m_br;

	// DDNS
	int		IsDDNS;
	char	HostName[SIZE_HOSTNAME+1];
	char	ContractNo[SIZE_CONTRACTNO+1];
	int		UpdateTerm;

private:
	CMainFrame&			m_rMain;
	DWORD				m_nLogCount;
	DWORD				m_nLastTick;
	CDDNSSocket*		m_pDDNSSock;


};

#endif // !defined(AFX_WORKERTHREAD_H__B9D46006_790A_40A4_A3C2_F0BDD75B06F6__INCLUDED_)

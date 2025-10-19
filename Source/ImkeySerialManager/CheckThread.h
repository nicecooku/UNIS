#ifndef CHECKTHREAD_H_HEADER
#define CHECKTHREAD_H_HEADER

#include "MainFrame.h"
#include "Thread.h"



#define CHECK_TIME_DATABASE			10		// 10 초당 1회 Check
#define CHECK_TIME_IMKEY			30		// 60초당 1회 check

class CMainFrame;
class CCheckThread : public CThread   
{
public:
	CCheckThread(CMainFrame& rMain);
	virtual ~CCheckThread();
	
	void Run();
	
public:
	BOOL CheckYesterdayTime();
	BOOL CheckPartnerSynchTime();
	BOOL CheckUploadSynchTime();
	BOOL CheckDatabaseProcess(CMainFrame &rMain);
	BOOL	m_br;

	long	ctDatabase;		//Main DB 체크타임

	long    ctMobileServer;	//모바일키 서버 연동 체크
	
private:
	CMainFrame&		rMain;
};





#endif
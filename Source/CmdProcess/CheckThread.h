#ifndef CHECKTHREAD_H_HEADER
#define CHECKTHREAD_H_HEADER

#include "MainFrame.h"
#include "Predefine.h"
#include "Thread.h"

#define CHECK_TIME_DATABASE			1		// 10 초당 1회 Check

#define CHECK_TIME_UNISSERVER		50		// 10 초당 1회 UNIS 서버 체크.. 10번이상 응답 없을시 UNIS 서버 연결 끊겼다고 판단함.

class CMainFrame;
class CCheckThread : public CThread   
{
public:
	CCheckThread(CMainFrame& rMain);
	virtual ~CCheckThread();
	
	void Run();

public:
	void SendUnisPolling();
	BOOL CheckDatabaseProcess(CMainFrame& rMain);
	bool ProcessDatabaseManagement(CMainFrame& rMain, long yy, long mm, long dd);
	BOOL	m_br;
	long	oldCheckHour;
	bool	bToDoProcess;

	long	ctDatabase;	// Main DB 체크타임
	long	ctSynchTerminalPool;	// Terminal Info Synch처리
	long	ctSynchUserPool;		// User Info Synch처리

private:
	CMainFrame&		rMain;
	bool DeleteOvertimeData(long yy, long mm, long dd);
};

#endif  // End of CHECKTHREAD_H_HEADER

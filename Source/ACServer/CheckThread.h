#ifndef CHECKTHREAD_H_HEADER
#define CHECKTHREAD_H_HEADER

#include "MainFrame.h"
#include "Predefine.h"
#include "Thread.h"

#define CHECK_TIME_DATABASE			10		// 10 초당 1회 Check

class CMainFrame;
class CCheckThread : public CThread   
{
public:
	CCheckThread(CMainFrame& rMain);
	virtual ~CCheckThread();
	
	void Run();

public:
	BOOL	m_br;
	long	oldCheckHour;
	bool	bToDoProcess;

	long	ctDatabase;	// Main DB 체크타임
	long	ctSynchTerminalPool;	// Terminal Info Synch처리
	long	ctSynchUserPool;		// User Info Synch처리

private:
	CMainFrame&		rMain;
	bool CheckDatabaseProcess(CMainFrame& rMain);
	bool ProcessDatabaseManagement(CMainFrame& rMain, long yy, long mm, long dd);
	bool ProcessSynchTerminalPool(CMainFrame& rMain);
	bool ProcessSynchUserPool(CMainFrame& rMain);
	bool DeleteOvertimeData(long yy, long mm, long dd);
};

#endif  // End of CHECKTHREAD_H_HEADER

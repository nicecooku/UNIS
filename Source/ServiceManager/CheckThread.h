#ifndef CHECKTHREAD_H_HEADER
#define CHECKTHREAD_H_HEADER

#include "MainFrame.h"
#include "Thread.h"



#define CHECK_TIME_DATABASE			10		// 10 √ ¥Á 1»∏ Check

class CMainFrame;
class CCheckThread : public CThread   
{
public:
	CCheckThread(CMainFrame& rMain);
	virtual ~CCheckThread();
	
	void Run();
	
public:
	BOOL	m_br;
	
private:
	CMainFrame&		rMain;
};





#endif
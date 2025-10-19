#ifndef MOBILEKEYSYNCTHREAD_H_HEADER
#define MOBILEKEYSYNCTHREAD_H_HEADER

#include "MainFrame.h"
#include "Predefine.h"
#include "Thread.h"


#ifdef _DEBUG
#define IMKEY_SYNCH_SEC		120*60*1000			//2시간에 한번 체크함.
#else
#define IMKEY_SYNCH_SEC		720000			//2시간에 한번 체크함.
#endif


class CMainFrame;
class CMobileKeySyncThread : public CThread   
{
public:
	CMobileKeySyncThread(CMainFrame& rMain);
	virtual ~CMobileKeySyncThread();
	
	void Run();
	
public:
	BOOL			m_br;
	
private:
	CMainFrame&		m_rMain;
};

#endif  // End of Customize

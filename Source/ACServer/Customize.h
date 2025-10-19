#ifndef CUSTOMIZE_H_HEADER
#define CUSTOMIZE_H_HEADER

#include "MainFrame.h"
#include "Predefine.h"
#include "Thread.h"

#define TIME_CUSTOM_THREAD_SEC			1	// 1√ ¥Á 1»∏

class CMainFrame;
class CCustomThread : public CThread   
{
public:
	CCustomThread(CMainFrame& rMain);
	virtual ~CCustomThread();
	
	void Run();

public:
	BOOL			m_br;

private:
	CMainFrame&		m_rMain;
};

#endif  // End of Customize

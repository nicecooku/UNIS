#ifndef TRANSTHREAD_H_HEADER
#define TRANSTHREAD_H_HEADER

#include "MainFrame.h"
#include "Predefine.h"
#include "Thread.h"

class CMainFrame;
class CTransThread : public CThread   
{
public:
	CTransThread(CMainFrame& rMain);
	virtual ~CTransThread();
	void Run();

public:
	BOOL	m_br;

private:
	CMainFrame&		rMain;
};

BYTE ProcessTransEnterLog(CMainFrame& rMain);


#endif  // End of TRANSTHREAD_H_HEADER

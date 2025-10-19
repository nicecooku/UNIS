#ifndef TEMPLOGTHREAD_H_HEADER
#define TEMPLOGTHREAD_H_HEADER

#include "MainFrame.h"
#include "Predefine.h"
#include "Thread.h"

class CMainFrame;
class CTempLogThread : public CThread   
{
public:
	CTempLogThread(CMainFrame& rMain);
	virtual ~CTempLogThread();
	void Run();

public:
	BOOL	m_br;

private:
	CMainFrame&		rMain;
};

BYTE ProcessFromTempToMain(CMainFrame& rMain);
#endif  // End of TEMPLOGTHREAD_H_HEADER

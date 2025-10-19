
#pragma once

#include <windows.h>
#include <winbase.h>
#include <process.h>
#include <time.h>

class CThread
{
public:
	CThread(UINT nStackSize = 0, UINT nPriority = THREAD_PRIORITY_NORMAL);
	virtual ~CThread();
	
public:
	void	Start();

	BOOL	WaitForTermination(DWORD dwMilliSeconds = INFINITE);
	
	// Thread Priority
	void	SetPriority(int nPriority);
	int		GetPriority() const;
		
	// Main Function of 
public:
	virtual void Run() = 0;
	
private:
	static unsigned __stdcall __THREAD_ENTRY_POINT(void*);

	
protected:
	DWORD	m_dwThreadID;
	HANDLE	m_hThread;
	int		m_nStackSize;
	int		m_nPriority;
};

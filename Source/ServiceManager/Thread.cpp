#include "Thread.h"

#include "MemoryLeakFinder.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


unsigned __stdcall CThread::__THREAD_ENTRY_POINT(void* pVoid)
{
	CThread* pThis = (CThread*) pVoid;
	pThis->Run();
	return 0;
}


/*
UINT __THREAD_ENTRY_POINT(LPVOID lpParam)
{
	CThread* pThis = (CThread*) lpParam;
	pThis->Run();
	return 0;
}
*/

CThread::CThread( UINT nStackSize, UINT nPriority)
{
	m_hThread = NULL;
	m_nStackSize = nStackSize;
	m_nPriority = nPriority;
}

CThread::~CThread()
{
	::CloseHandle(m_hThread);
	m_hThread = NULL;
}

void CThread::Start()
{
	m_hThread = (HANDLE) _beginthreadex( 0, m_nStackSize, CThread::__THREAD_ENTRY_POINT, this, 0, (unsigned *)&m_dwThreadID);
//	m_hThread = CreateThread(NULL, 0, (LPTHREAD_START_ROUTINE)__THREAD_ENTRY_POINT, (LPVOID)this, 0, NULL);
}

BOOL CThread::WaitForTermination(DWORD dwMilliSeconds /*= INFINITE*/)
{
	if (WAIT_OBJECT_0 != ::WaitForSingleObject(m_hThread, dwMilliSeconds))
	{
		::TerminateThread(m_hThread, 0);		
	}

	return TRUE;
}

void CThread::SetPriority(int nPriority)
{
	m_nPriority = nPriority;
	::SetThreadPriority( m_hThread, nPriority );
}


int CThread::GetPriority() const
{
	return ::GetThreadPriority( m_hThread );
}

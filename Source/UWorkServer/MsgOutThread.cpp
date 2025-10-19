// MsgOutThread.cpp: implementation of the CMsgOutThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "MainFrm.h"
#include "MsgOutThread.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"
//#include "TerminalSocket.h"
//#include "ClientSocket.h"

extern CPtrList	g_lstMsgOut;
extern HANDLE	g_hEventMsgOut;
extern char		g_szInstallPath[MAX_PATH+1];
extern CRITICAL_SECTION g_csMsgOut;

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CMsgOutThread::CMsgOutThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	m_nLogCount = 0;
	Start();
}

CMsgOutThread::~CMsgOutThread()
{
	m_br = FALSE;
	SetEvent(g_hEventMsgOut);
	WaitForTermination();
}

void CMsgOutThread::Run()
{
	int ret;

	CString strDir;
	FILE*	fp;

	while(m_br)
	{
		ret = WaitForSingleObject(g_hEventMsgOut, INFINITE);

		if(WAIT_TIMEOUT == ret || WAIT_FAILED == ret || WAIT_ABANDONED == ret)
		{
			continue;
		}
		else
		{
			while(g_lstMsgOut.GetCount())
			{
				char *pBuff = (char*)g_lstMsgOut.GetHead();
				if(pBuff)
				{
					strDir.Format("%sLog\\UWorkServer_Log_%.10s.txt", g_szInstallPath, pBuff);
					fp = fopen(strDir, "a+b");
					if(fp)
					{
						fwrite(pBuff, strlen(pBuff), 1, fp);
						fclose(fp);
					}
					free(pBuff);
					EnterCriticalSection(&g_csMsgOut);
					g_lstMsgOut.RemoveHead();
					LeaveCriticalSection(&g_csMsgOut);
				}
				else
				{
					message_write("Zero address in message list.!!!");
				}
			}
			ResetEvent(g_hEventMsgOut);
		}
	}
}


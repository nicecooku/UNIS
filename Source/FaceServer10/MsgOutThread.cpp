// MsgOutThread.cpp: implementation of the CMsgOutThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "MainFrame.h"
#include "MsgOutThread.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"
//#include "TerminalSocket.h"
//#include "ClientSocket.h"

extern CPtrList	g_lstMsgOut;
extern HANDLE	g_hEventMsgOut;
extern char		g_szInstallPath[MAX_PATH+1];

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
#ifdef _SAMSUNG_SDS
					strDir.Format("D:\\SS\\SS_AT\\Log\\NVR_Server_Log_%.10s.txt", pBuff);
#else
					strDir.Format("%sLog\\UNIS_FaceServer_Log_%.10s.txt", g_szInstallPath, pBuff);
#endif

#ifdef _DEBUG
	OutputDebugString(pBuff);
#endif
					fp = fopen(strDir, "a+b");
					if(fp)
					{
						fwrite(pBuff, strlen(pBuff), 1, fp);
						fclose(fp);
					}
					free(pBuff);

					EnterGCS(GCS_MSGOUT);
					g_lstMsgOut.RemoveHead();
					LeaveGCS(GCS_MSGOUT);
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


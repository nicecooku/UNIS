// ClientSocket.cpp : implementation file
//

#include "stdafx.h"
#include "UDBServer.h"
#include "ClientSocket.h"
#include "Util.h"
#include "UDBFunc.h"
#include "MainFrm.h"

#include <process.h>    /* _beginthread, _endthread */
#include <stddef.h>
#include <stdlib.h>
#include <conio.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern CPtrList	listSocket;
DWORD udbThreadFunc(void *pParam);

/////////////////////////////////////////////////////////////////////////////
// CClientSocket

CClientSocket::CClientSocket()
{
	flagDoing = false;
	InitializeCriticalSection(&csThread);
	InitializeCriticalSection(&csParam);

	listSocket.AddTail(this);
	theApp.nSocketCount++;
	if(theApp.bDebugSocket) message_output("Create Client Socket", theApp.nSocketCount);

	errType = PMT_NORMAL;
	errCode = "";
	dbType = DB_UNKNOWN;
	fIsolate = false; // 기본 연동형( * mdb에서만 유효함, 타 DB의 경우 connect시 독립형으로 변경됨)
	pCS = NULL;
//	hEnv = NULL;
	hDbc = NULL;
	hStmt = NULL;
	sockThread = NULL;
	procEvent = NULL;
	recvData = NULL;
	recvLen = 0;
	stopFlag = false;

	procEvent = CreateEvent(NULL, FALSE, FALSE, NULL);
	if(procEvent == NULL)
	{
		errType = PMT_ERRORSYS;
		errCode = GetLastErrorCode();
		ErrorProcess(errType, errCode);
		return;
	}

	DWORD	trdID;

	sockThread = CreateThread(0, 0, (LPTHREAD_START_ROUTINE)udbThreadFunc, this, 0, &trdID);
	if(sockThread == NULL)
	{
		errType = PMT_ERRORSYS;
		errCode = GetLastErrorCode();
		ErrorProcess(errType, errCode);
		return;
	}
}

CClientSocket::~CClientSocket()
{
	if (theApp.bDebugSocket) message_output("Start Remove Client Socket", theApp.nSocketCount);

	CString	strmsg = "";

	if (recvLen > MAX_SOCKETBUFSIZE && recvData != NULL)
	{
		strmsg.Format("~CClientSocket:recvData alloced size =%d", _msize(recvData));
		message_output(strmsg);
		free(recvData);
		recvData = NULL;
	}

	CString strm = "";

	if (sockThread)
	{
		stopFlag = true;
		SetEvent(procEvent);
		//DWORD ret = WaitForSingleObject(sockThread, 60000);
		DWORD ret = 0;
		while (1)
		{
			int nCount = 0;

			ret = WaitForSingleObject(sockThread, 0); // 대기상태 없이 즉시 반환
			if (ret == WAIT_OBJECT_0)
			{
				// 정상 종료
				break;

			}
			else
			{
				nCount++;
				GFSleep(1000); // 메시지 펌프하면서 1초 대기
				SetEvent(procEvent);
				strmsg.Format("~CClientSocket:Thread waiting result = %d", ret);
				//message_output(strmsg);
				if (nCount == 60)
				{
					break;
				}
			}
		}

		CloseHandle(sockThread);
		sockThread = NULL;
	}

	if (procEvent)
	{
		CloseHandle(procEvent);
		procEvent = NULL;
	}

	// 모든 DB 작업 종료시키고 Disconnect 시킴
	if (hDbc)
	{
		if (hStmt)
		{
			if (SQLFreeStmt(hStmt, SQL_DROP) != SQL_SUCCESS) message_output("[delete] Fail FreeStmt.!!!");
			hStmt = NULL;
		}

		// MDB 는 연합 HDBC 인 경우 1개만 연결하므로 최종까지 살려둠
		if (dbType == DB_ACCESS && fIsolate == false)
		{
			pCS = NULL;
			hDbc = NULL;
		}
		else
		{
			SQLDisconnect(hDbc);
			SQLFreeConnect(hDbc);
			hDbc = NULL;
		}
	}

	// Remove List Item
	RemoveParamList(&rPacket, csParam);

	RemoveParamList(&sPacket, csParam);

	RemoveColumnList(colList);

	RemoveBindingList(bindList);

	// Remove Socket List
	POSITION pos = listSocket.GetHeadPosition();
	while (pos)
	{
		if (this == listSocket.GetAt(pos))
		{
			listSocket.RemoveAt(pos);
			break;
		}
		listSocket.GetNext(pos);
	}
	theApp.nSocketCount--;
	if (theApp.bDebugSocket)
	{
		message_output("Remove Client Socket", theApp.nSocketCount);

		if (theApp.nSocketCount != listSocket.GetCount())
		{
			CString str;
			str.Format("Mismatch Socket Number. SocketNum = %d, listCount = %d", theApp.nSocketCount, listSocket.GetCount());
			message_output(str);
		}
	}
	DeleteCriticalSection(&csParam);
	DeleteCriticalSection(&csThread);

	if (theApp.bDebugSocket) message_output("Finish Remove Client Socket", theApp.nSocketCount);


	// 기존 UDB (사용안함) - 190226 otk
	/*if(theApp.bDebugSocket) message_output("Start Remove Client Socket", theApp.nSocketCount);
	
	if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);

	if(sockThread)
	{
		stopFlag = true;
		SetEvent(procEvent);
		WaitForSingleObject(sockThread, 60000);
		CloseHandle(sockThread);
		sockThread = NULL;
	}

	if(procEvent)
	{
		CloseHandle(procEvent);
		procEvent = NULL;
	}

	// 모든 DB 작업 종료시키고 Disconnect 시킴
	if(hDbc)
	{
		if(hStmt)
		{
			if(SQLFreeStmt(hStmt, SQL_DROP) != SQL_SUCCESS) message_output("[delete] Fail FreeStmt.!!!");
			hStmt = NULL;
		}

		// MDB 는 연합 HDBC 인 경우 1개만 연결하므로 최종까지 살려둠
		if(dbType == DB_ACCESS && fIsolate == false)
		{
			pCS = NULL;
			hDbc = NULL;
		}
		else
		{
			SQLDisconnect(hDbc);
			SQLFreeConnect(hDbc);
			hDbc = NULL;
		}
	}

	// Remove List Item
	RemoveParamList(&rPacket, csParam);
	RemoveParamList(&sPacket, csParam);
	RemoveColumnList(colList);
	RemoveBindingList(bindList);
	
	// Remove Socket List
	POSITION pos = listSocket.GetHeadPosition();
	while(pos)
	{
		if(this == listSocket.GetAt(pos))
		{
			listSocket.RemoveAt(pos);
			break;
		}
		listSocket.GetNext(pos);
	}
	theApp.nSocketCount--;
	if(theApp.bDebugSocket)
	{
		message_output("Remove Client Socket", theApp.nSocketCount);

		if(theApp.nSocketCount != listSocket.GetCount())
		{
			CString str;
			str.Format("Mismatch Socket Number. SocketNum = %d, listCount = %d", theApp.nSocketCount, listSocket.GetCount());
			message_output(str);
		}
	}
	DeleteCriticalSection(&csParam);
	DeleteCriticalSection(&csThread);
	
	if(theApp.bDebugSocket) message_output("Finish Remove Client Socket", theApp.nSocketCount);
	*/
}

/////////////////////////////////////////////////////////////////////////////
// CClientSocket member functions
void CClientSocket::OnClose(int nErrorCode) 
{
	message_output("ClientSocket Closed.!!!");
	Close();
	CMySocket::OnClose(nErrorCode);
	delete this; // Delete Class
}

void CClientSocket::OnReceive(int nErrorCode) 
{
	CMySocket::OnReceive(nErrorCode);

	long	len;
	if(recvLen == 0) // 패킷 처음 ==> Length 부분을 일단 받자
	{
		recvData = recvBuf;
		recvIndex = 0;

		while(recvIndex < 4)
		{
			len = Receive(&recvData[recvIndex], 4 - recvIndex);
			if(len == 0) // Socket Closed
			{
				message_output("Receive Length len = 0 .!!!");
				memset(recvData, 0, sizeof(recvData));
				recvLen = 0; recvIndex = 0;
				errType = PMT_ERRORETC;
				errCode = ERR_SOCKCLOSED;
				ErrorProcess(errType, errCode);
				return;
			}
			else if(len < 0) // Socket Error
			{
				message_output("Receive Length len < 0 .!!!");
				memset(recvData, 0, sizeof(recvData));
				recvLen = 0; recvIndex = 0;
				errType = PMT_ERRORSOCK;
				errCode = GetLastErrorCode();
				ErrorProcess(errType, errCode);
				return;
			}
			recvIndex += len;
		}
		memcpy(&recvLen, recvData, 4);

		if(recvLen > MAX_SOCKETBUFSIZE)
		{
			recvData = (BYTE*)malloc(recvLen);
			if(recvData) 
			{
				memcpy(recvData, &recvBuf[0], 4);
			}
			else
			{
				message_output("Fail to alloc memory.!!!");
				// 메모리 할당 오류시 버버를 클리어 한다.
				recvData = recvBuf;
				int remainLen = recvLen-recvIndex;
				while(remainLen)
				{
					if(remainLen > MAX_SOCKETBUFSIZE)
						len = Receive(&recvData[0], MAX_SOCKETBUFSIZE);
					else
						len = Receive(&recvData[0], remainLen);
					remainLen -= len;
					if(len == 0) 
					{
						memset(recvData, 0, sizeof(recvData));
						recvLen = 0; recvIndex = 0;
						errType = PMT_ERRORETC;
						errCode = ERR_SOCKCLOSED;
						ErrorProcess(errType, errCode);
						return;
					}
					if(len == SOCKET_ERROR)
					{
						memset(recvData, 0, sizeof(recvData));
						recvLen = 0; recvIndex = 0;
						errType = PMT_ERRORSOCK;
						errCode = GetLastErrorCode();
						ErrorProcess(errType, errCode);
						return;
					}
				}
				memset(recvBuf, 0, sizeof(recvBuf));
				recvLen = 0; recvIndex = 0;
				errType = PMT_ERRORSYS;
				errCode = ERR_MEMORY;
				ErrorProcess(errType, errCode);
				/*
				RemoveParamList(&rPacket);
				sPacket.type = RSP_ERROR;
				AddParamList(&sPacket, errType, errCode.GetLength()+1, errCode.GetBuffer(0));
				SendPacket(this, &sPacket);
				RemoveParamList(&sPacket);
				*/
				return;
			}
		}
	}
	else // 패킷 전송 중 ==> 패킷 완성때 까정 데이타 받자
	{
		len = Receive(&recvData[recvIndex], recvLen - recvIndex);
		if(len == 0)
		{
			message_output("Receive Data len = 0 .!!!");
			if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);	
			memset(recvBuf, 0, sizeof(recvBuf));
			recvLen = 0; recvIndex = 0;
			errType = PMT_ERRORETC;
			errCode = ERR_SOCKCLOSED;
			ErrorProcess(errType, errCode);
			return;
		}
		else if(len < 0)
		{
			message_output("Receive Data len < 0 .!!!");
			if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);	
			memset(recvBuf, 0, sizeof(recvBuf));
			recvLen = 0; recvIndex = 0;
			errType = PMT_ERRORSOCK;
			errCode = GetLastErrorCode();
			ErrorProcess(errType, errCode);
			return;
		}
		recvIndex += len;
		if(recvIndex == recvLen) // 패킷 수신완료
		{
			ParsingPacket(&rPacket, recvData, recvLen, csParam);
			if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);		
			memset(recvBuf, 0, sizeof(recvBuf));
			recvLen = 0; recvIndex = 0;
			if(sockThread)
			{
				while(flagDoing) Sleep(1);
				SetEvent(procEvent);
			}
			else // Thread Error
			{
				message_output("Thread Error.!!!");
				RemoveParamList(&rPacket, csParam);
				sPacket.type = RSP_ERROR;
				AddParamList(&sPacket, errType, errCode.GetLength()+1, errCode.GetBuffer(0), csParam);
				SendPacket(this, &sPacket, csParam);
				RemoveParamList(&sPacket, csParam);
			}
		}
	}
}

DWORD udbThreadFunc(void *pParam)
{
	CClientSocket *pSock = (CClientSocket*)pParam;

	DWORD	ret;
	while(true)
	{
		ret = WaitForSingleObject(pSock->procEvent, INFINITE);
		if(ret == WAIT_FAILED)
		{
			// Thread Error
			message_output("Socket Thread WAIT_FAILED.!!!");
			theApp.pMainFrm->PostMessage(UM_SOCKET_THREAD, (WPARAM)WAIT_FAILED, (LPARAM)pSock);
			pSock->flagDoing = false;
			return 0;
		}
		if(pSock->stopFlag)
		{
			message_output("Stop Flag is Setted.!!!");
			RemoveParamList(&pSock->rPacket, pSock->csParam);
			RemoveParamList(&pSock->sPacket, pSock->csParam);
			pSock->flagDoing = false;
			return 0;
		}
		pSock->flagDoing = true;

		if(pSock->rPacket.type != CMD_DISCONNECT) // Disconnect는 섹션막힘 없이 바로 처리해야함
		{
			EnterCriticalSection(&pSock->csThread);
		}

		if(pSock->rPacket.type != CMD_SVRCONNECT && pSock->rPacket.type != CMD_DBCONNECT && pSock->rPacket.type != CMD_DISCONNECT)
		{
			if(pSock->pCS) EnterCriticalSection(pSock->pCS);
		}

		pSock->errType = PMT_NORMAL;
		pSock->errCode = "";
		switch(pSock->rPacket.type)
		{
		case CMD_SVRCONNECT:
			pSock->sPacket.type = RSP_OK;
			// 프로그램 버전 리턴
			AddParamList(&pSock->sPacket, PMT_STRING, theApp.m_szAppVersion, pSock->csParam);
			break;
		case CMD_ODBCGETSOURCE:
			odbcGetSource(pSock);
			break;
		case CMD_ODBCSETENTRY:
			odbcSetEntry(pSock);
			break;
		case CMD_CONNECTOPT:
			udbConnectOption(pSock);
			break;
		case CMD_DBCONNECT:
			udbConnect(pSock);
			break;
		case CMD_DISCONNECT:
			udbDisconnect(pSock);
			break;
		case CMD_RECORDREAD:
			udbRecordRead(pSock);
			break;
		case CMD_RECORDWRITE:
			udbRecordWrite(pSock);
			break;
		case CMD_RECORDUPDATE:
			udbRecordUpdate(pSock);
			break;
		case CMD_FETCHBINDCOL:
			udbFetchBindCol(pSock);
			break;
		case CMD_FETCHREAD:
			udbFetchRead(pSock);
			break;
		case CMD_FETCHGET:
			udbFetchGet(pSock);
			break;
		case CMD_FETCHWRITE:
			udbFetchWrite(pSock);
			break;
		case CMD_FETCHPUT:
			udbFetchPut(pSock);
			break;
		case CMD_FETCHEND:
			udbFetchEnd(pSock);
			break;
		case CMD_SETTRANSACTMODE: // 독립형 hdbc에서는 에러처리함(ERR_ISOLATETRANSACT)
			udbSetTransactMode(pSock);
			break;
		case CMD_GETRECORDCOUNT:
			udbGetRecordCount(pSock);
			break;
		case CMD_GETFIELDLENGTH:
			udbGetFieldLength(pSock);
			break;
		case CMD_EXECUTEQUERY:
			udbExecuteQuery(pSock);
			break;
		case CMD_EXECUTETRANSACT: // 독립형 hdbc에서는 에러처리함(ERR_ISOLATETRANSACT)
			udbExecuteTransact(pSock);
			break;
		case CMD_BACKUPDB:
			udbBackupDatabase(pSock);
			break;
		case CMD_GETMDBPATH : // mdb의 경우만 처리됨(단 connect 상태에서 처리됨)
			udbGetMDBPath(pSock);
			break;
		case CMD_CALLPROCDIRECT:
			udbCallProcDirect(pSock);
			break;
		case CMD_CALLPROCBINDING:
			udbCallProcBinding(pSock);
			break;
		case CMD_TESTFUNC:
//			theApp.pMainFrm->SendMessage(WM_CLOSE, 0, 0);
//			udbTestFunc(pSock);
//			Sleep(40000);
			break;
		default : 
			pSock->errType = PMT_ERRORCMD;
			pSock->errCode = ERR_COMMAND;
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			break;
		}

		// Response 보내기전에 Critical 해제함(아니면 해제전에 다음 명령 올수 있음)
		if(pSock->rPacket.type != CMD_SVRCONNECT && pSock->rPacket.type != CMD_DBCONNECT && pSock->rPacket.type != CMD_DISCONNECT)
		{
			if(pSock->pCS) LeaveCriticalSection(pSock->pCS);
		}

		RemoveParamList(&pSock->rPacket, pSock->csParam);
		SendPacket(pSock, &pSock->sPacket, pSock->csParam);
		RemoveParamList(&pSock->sPacket, pSock->csParam);

		if(pSock->rPacket.type != CMD_DISCONNECT)
		{
			LeaveCriticalSection(&pSock->csThread);
		}
		pSock->flagDoing = false;
	}
}


// ClientSocket.cpp : implementation file
//

#include "stdafx.h"
#include "FaceServer.h"
#include "ClientSocket.h"
#include "Util.h"
#include "MainFrame.h"

#include <process.h>    /* _beginthread, _endthread */
#include <stddef.h>
#include <stdlib.h>
#include <conio.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//extern CPtrList	listSocket;

/////////////////////////////////////////////////////////////////////////////
// CClientSocket

CClientSocket::CClientSocket()
{
	flagDoing = false;

//	listSocket.AddTail(this);
	theApp.m_nSocketCount++;
	if(theApp.bDebugSocket) message_output("Create Client Socket", theApp.m_nSocketCount);

	errCode = "";
	recvData = NULL;
	recvLen = 0;
}

CClientSocket::~CClientSocket()
{
	if(theApp.bDebugSocket) message_output("Start Remove Client Socket", theApp.m_nSocketCount);
	
	if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);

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

	theApp.m_nSocketCount--;
	if(theApp.bDebugSocket)
	{
		message_output("Remove Client Socket", theApp.m_nSocketCount);

		if(theApp.m_nSocketCount != listSocket.GetCount())
		{
			CString str;
			str.Format("Mismatch Socket Number. SocketNum = %d, listCount = %d", theApp.m_nSocketCount, listSocket.GetCount());
			message_output(str);
		}
	}

	if(theApp.bDebugSocket) message_output("Finish Remove Client Socket", theApp.m_nSocketCount);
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
			//ParsingPacket(&rPacket, recvData, recvLen, csParam);
			RcvDataProcess(m_hSocket, recvData, recvLen);
			if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);		
			memset(recvBuf, 0, sizeof(recvBuf));
			recvLen = 0; recvIndex = 0;
		}
	}
}

long CClientSocket::RcvDataProcess(SOCKET hSocket, BYTE *recvData, long recvLen)
{
	
	int nLen = 0;
	
	return nLen;
}

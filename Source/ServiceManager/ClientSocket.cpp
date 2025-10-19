// ClientSocket.cpp : implementation file
//

#include "stdafx.h"
#include "ServiceManager.h"
#include "ClientSocket.h"
#include "Util.h"
#include "MainFrame.h"

#include <process.h>    /* _beginthread, _endthread */
#include <stddef.h>
#include <stdlib.h>
#include <conio.h>

#include "../Common/UCSocketClient/UCSocketClientType.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern CPtrList	listSocket;
extern CServiceManagerApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CClientSocket

CClientSocket::CClientSocket()
{
	flagDoing = false;

	listSocket.AddTail(this);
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
	if(recvLen < LEN_HEADER)	return -1;
	PACKET_HEADER ph;		memset(&ph, 0x00, sizeof(ph));

	memcpy(&ph, &recvData[4], LEN_HEADER);

	switch(ph.Command)
	{
	case CMD_SERVICE_CONTROL:
		{
			if(ph.Param3[0] == 0)	// Get
			{
				SERVICE_CONTROL_INFO scinfo;
				memset(&scinfo, 0x00, sizeof(SERVICE_CONTROL_INFO));
				char szTemp[2];
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_AutoStart = szTemp[0]; //szTemp[0] > 0 ? szTemp[0] : 'Y';
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_SetStop = szTemp[0];
//				GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				sprintf(szTemp, "%d", theApp.statusServiceUNIS);
				scinfo.UServer_Status = szTemp[0];
				
				GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_AutoStart = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_SetStop = szTemp[0];
//				GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				sprintf(szTemp, "%d", theApp.statusServiceUDB);
				scinfo.UDBServer_Status = szTemp[0];
				
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_AutoStart = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_SetStop = szTemp[0];
//				GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				sprintf(szTemp, "%d", theApp.statusServiceCMD);
				scinfo.CMDServer_Status = szTemp[0];
				
				GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_AutoStart= szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_SetStop= szTemp[0];
//				GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				sprintf(szTemp, "%d", theApp.statusServiceWORK);
				scinfo.UWORKServer_Status= szTemp[0];
				
				ph.ExtraDataLen = sizeof(SERVICE_CONTROL_INFO);
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&scinfo, ph.ExtraDataLen);

				BYTE extData[MAX_SOCKET_BUFFSIZE] = {0,};
				memcpy(&extData, &ph, sizeof(PACKET_HEADER));
				memcpy(&extData[LEN_HEADER], &scinfo, sizeof(SERVICE_CONTROL_INFO));
				this->Send(extData, LEN_HEADER + sizeof(SERVICE_CONTROL_INFO));
			}
			else if(ph.Param3[0] == 1)	//Set
			{
				SERVICE_CONTROL_INFO scinfo;
				memcpy(&scinfo, &recvData[4 + LEN_HEADER], sizeof(SERVICE_CONTROL_INFO));

				char szTemp[2];
				sprintf(szTemp, "%c",scinfo.UServer_AutoStart );
				WritePrivateProfileString(WATCHDOG_INI, "UNIS_Server_AutoStart", szTemp, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.UDBServer_AutoStart );
				WritePrivateProfileString(WATCHDOG_INI, "UDBServerService_AutoStart", szTemp, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.CMDServer_AutoStart );
				WritePrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_AutoStart", szTemp, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.UWORKServer_AutoStart );
				WritePrivateProfileString(WATCHDOG_INI, "UWorkServer_AutoStart", szTemp, theApp.m_szINIPath);
				
				sprintf(szTemp, "%c",scinfo.UServer_SetStop );
				WritePrivateProfileString(WATCHDOG_INI, "UNIS_Server_SetStop", szTemp, theApp.m_szINIPath);				
				sprintf(szTemp, "%c",scinfo.UDBServer_SetStop );
				WritePrivateProfileString(WATCHDOG_INI, "UDBServerService_SetStop", szTemp, theApp.m_szINIPath);				
				sprintf(szTemp, "%c",scinfo.CMDServer_SetStop );
				WritePrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_SetStop", szTemp, theApp.m_szINIPath);				
				sprintf(szTemp, "%c",scinfo.UWORKServer_SetStop );
				WritePrivateProfileString(WATCHDOG_INI, "UWorkServer_SetStop", szTemp, theApp.m_szINIPath);

				/*
				// 상태값 전송
				//SERVICE_CONTROL_INFO scinfo;
				memset(&scinfo, 0x00, sizeof(SERVICE_CONTROL_INFO));
				//char szTemp[2];
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_AutoStart = szTemp[0]; //szTemp[0] > 0 ? szTemp[0] : 'Y';
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_SetStop = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_Status = szTemp[0];
				
				GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_AutoStart = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_SetStop = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_Status = szTemp[0];
				
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_AutoStart = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_SetStop = szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_Status = szTemp[0];
				
				GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_AutoStart= szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_SetStop= szTemp[0];
				GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_Status= szTemp[0];
				
				ph.Param3[0] = 0x00; // Get
				ph.ExtraDataLen = sizeof(SERVICE_CONTROL_INFO);
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&scinfo, ph.ExtraDataLen);
				
				BYTE extData[MAX_SOCKET_BUFFSIZE] = {0,};
				memcpy(&extData, &ph, sizeof(PACKET_HEADER));
				memcpy(&extData[LEN_HEADER], &scinfo, sizeof(SERVICE_CONTROL_INFO));
				this->Send(extData, LEN_HEADER + sizeof(SERVICE_CONTROL_INFO));
				*/
			}
		}	
		break;
	}

	
	return 0;
}

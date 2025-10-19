#if !defined(AFX_CLIENTSOCKET_H__CDB4A0E6_C473_11D4_BB36_0048543B2090__INCLUDED_)
#define AFX_CLIENTSOCKET_H__CDB4A0E6_C473_11D4_BB36_0048543B2090__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ClientSocket.h : header file
//

#include "stdafx.h"
#include "predefine.h"
/*
#include "PacketData.h"
#include "SocketThreadForClient.h"
*/
class CMainFrame;
class CSocketThreadForClient;
/*********************************** 전문형식 ********************************************/
/*																				         */
/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 8Byte     4Byte	    4Byte    */
/*  -------------------------------------------------------------------------------------*/
/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
/*																			             */
/*****************************************************************************************/
class CClientSocket
{
public:
	long		m_nType;					//0 : Remote Manager,  1: CmdProcess

	CMainFrame* m_pMain;

	SOCKET		m_hSocket;					// Socket handle

	BYTE		m_ClientIP[4];				// 연결된 IP주소
	long        m_ClientID;					// Client ID
	long		m_AdminID;					// 관리자 ID

	// v1.4.0에서 WSEngine.dll의 Receive Buffer를 그대로 사용하도록 수정됨.
//	BYTE		m_ReceiveBuf[MAX_SOCKETBUFSIZE];	// Receive 버퍼
//	long		m_ReceiveBytes;
//	long		m_nRecvLen;
	BYTE        m_ConnectionStatus;				// 1:connect, 2:logon, 3:logoff, 4:disconnect
//	BYTE		m_RemoveFlag;			// Socket close 요구
	TIME_INFO   m_ti;
	char		m_szVersion[SIZE_APP_VERSION+1];
	BYTE		m_Version[4];			// [0]Client Version(Major) [1]Client Version(Minor)
										// [2]Protocol Version(Major) [3]Protocol Version(Minor)
	MV_CHANNEL_INFO m_mvChannel[MAX_CHANNEL];
	/*
#ifdef _MULTI_THREAD
	CSocketThreadForClient*	m_pSocketThread;
	//BYTE		m_RecvBuf[MAX_SOCKETBUFSIZE];	// Receive 버퍼
	//long		m_nRecvBufLen;
	HANDLE		m_hThreadEvent;
	CPacketData m_PacketData;
#endif
	*/

public:
#ifdef _NVR
	long RcvDataProcess_NVR(SOCKET hSocket, BYTE *pOrgBuf, long nOrgLen);
	void ProcessPendingRead_NVR(SOCKET hSocket, BYTE *pRecvData, long nRecvLen);
#endif	//_NVR

	CClientSocket();
	CClientSocket(CMainFrame * pMain);
	virtual ~CClientSocket();
	
	void InitializeData(void);
	void ProcessPendingRead(SOCKET hSocket, BYTE* pBuf, long nLen);
	long RcvDataProcess(SOCKET hSocket, BYTE *pBuf, long nlen);
//	long MakeTmInfo(BYTE * tmInfo);
	BYTE* FindPictureFromLocalDisk(PICTURE_INFO* pi);
	BOOL ParsingReceiveAccessLogData_USB(BYTE *recvData, int recvLen);
	BOOL SaveReceiveAccessLogData(PACKET_HEADER ph, BYTE *extData, long extLen);
	BOOL ResponseMovieToManager(BYTE* pData, long DataLen);
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CLIENTSOCKET_H__CDB4A0E6_C473_11D4_BB36_0048543B2090__INCLUDED_)

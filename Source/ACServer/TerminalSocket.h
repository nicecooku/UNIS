#if !defined(AFX_TERMINALSOCKET_H__CDB4A0E6_C473_11D4_BB36_0048543B2090__INCLUDED_)
#define AFX_TERMINALSOCKET_H__CDB4A0E6_C473_11D4_BB36_0048543B2090__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// TerminalSocket.h : header file
//

#include "stdafx.h"
#include "predefine.h"
#include "SocketThread.h"
/*
#include "PacketData.h"
*/
#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView


// 소켓 메시지 Define
#define CS_READ         0x01
#define CS_WRITE        0x02
#define CS_OOB          0x04
#define CS_ACCEPT       0x08
#define CS_CONNECT      0x10
#define CS_CLOSE        0x20
#define LS_CLOSE		0x30 // Server Socket Closed

class CMainFrame;
class CSocketThread;
/*********************************** 전문형식 ********************************************/
/*																				         */
/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 8Byte     4Byte	    4Byte    */
/*  -------------------------------------------------------------------------------------*/
/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
/*																			             */
/*****************************************************************************************/
class CTerminalSocket
{
public:
	CMainFrame*	m_pMain;
	SOCKET		m_hSocket;							// Socket handle
	
	BYTE	doorState;	// 0:닫힘, 1:열림, 2:미체크, 3:침입, 4:방치
	long	lastUID;	// 마지막 인증성공 UID ==> 문열림시 passback 적용(인증시 열림, 미체크, 방치 경우 passback 바로 적용)
	char	lastTime[SIZE_DATETIME+1]; //마지막 인증성공 로그 시각
	int     m_nVersion;
	//BYTE *		m_pRecvData;
	//long			m_nRecvLen;
	// v1.4.0에서 WSEngine.dll의 Receive Buffer를 그대로 사용하도록 수정됨.
	//long		m_ReceiveBytes;
	//long		m_nRecvLen;

	TERMINAL_STATUS_1	m_TerminalInfo;
	TERMINAL_STATE		m_curState;
	ACU_STATUS			m_curACUStatus; // ACU(MCP-040) 상태
	
	long m_CounterID[MAX_ZONE_PER_TERMINAL];



	CTime			m_LastRcvTm;			// Client로 부터 마지막으로 데이터를 받은 시간.

	BYTE			m_ConnectionStatus;		// 1:connect, 2:logon, 3:logoff, 4:disconnect
	char			m_ConnectTime[15];		// Logon Time
	int				m_logCount;
	int				m_logBase;
    char			m_LastUp[15];
	int				m_dntry;
	long			m_UserID;
	char			m_Result;
	DWORD			m_LogReqInterval;			// 폴링 간격 * MAX_GETLOG_DELAY 시간 마다 Request 한다.
	DWORD			m_LogReqCount;
#ifdef _PEOPLE_COUNT
	PEOPLE_COUNT	m_PeopleCount;
#endif
	CString			m_strBranchCode;

	// Command Down 변수
	COMMAND_DOWN	m_cmdDown;
	long			m_cntCommandDown;	// COMMAND Down Count

	// 지문 이미지 얻기
	BOOL		m_ReceiveFPImage;
	CTime		m_LastRcvImageTime;
	BYTE*		m_pFingerImage;
	long		m_FingerImageLen;
	long		m_RecvFingerLen;
	long		m_FingerImageFormat;
	
/*
#ifdef _MULTI_THREAD
	CSocketThread*	m_pSocketThread;
	//BYTE		m_RecvBuf[MAX_SOCKETBUFSIZE];	// Receive 버퍼
	//long		m_nRecvBufLen;
	CPacketData		m_PacketData;
	HANDLE			m_hThreadEvent;
#endif
*/

#ifdef _DEBUG
	BYTE		m_InputFP[256*292];
	BYTE		m_InputFM[400];
#endif




	// 사용자 인증정보 자동 업로드 변수
	int		m_nCardCount;
	int		m_nFPCount;
	char	m_szCardNumber[12][SIZE_CARDNUM+1];
	PK_USER_INFO	m_UserInfo;
	long	d_id;
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			long l_textfir;
	char    d_password[SIZE_PASSWORD+1];	long l_password;
	BYTE		d_DuressFinger[MAX_FINGER];		long l_DuressFinger;

	// Picture Data(Binary)
	//BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture;
	//BYTE*	d_picture;	long l_picture;
	
	list<BLOCK_DATA*>		m_lstBlockData; // Wifi Block Data object
	list<COMMAND_DOWN_RECORD*>		m_lstCmdRecord; // pack #1.

// 	BOOL 
public:
	void SendReqSerialOfTerminal(long nTid);

	void SendMKeyServerKey(long nTid);	//MobileKey 20150909

	int GetAuthType(USER_PROPERTY UserProperty);
	BYTE InsertEmployeInfo();
	BYTE InsertUserInfo();
	BOOL InitAntipassbackStatus(void);
	// by kks
	void DeleteTerminalDownCommand(CMainFrame* pMain, CTerminalSocket *pTSocket);

	BOOL SaveFile(CString strFileName, BYTE* pRawData, long nRawDataLen);
	BOOL SaveJPGFile(CString strFileName, BYTE* pRawData, long nRawDataLen);
	BOOL SaveBMPFile(CString strFileName, BYTE* pRawData, long RawDataLen);
	void SendGetCapturedFingerprintImage(PK_LOG_DATA_30* pLogData);
	void SendGetCapturedFingerprintImage_Debug(PK_LOG_DATA_30* pLogData);
	void InitializeData(void);
	void RemoveData(void);
	UINT ProcTerminalState(long tid, TERMINAL_STATE ts0, TERMINAL_STATE ts1, long SensorNo = 0);
	UINT ProcACUState(long tid, ACU_STATE as0, ACU_STATE as1); // 2013.5.1 이재우 추가
	UINT ProcACUState(long tid, ACU_STATUS& status); // 2013.5.1 이재우 추가
	UINT ProcACUAlarm(long tid, LPCSTR pAlarmString, int DataLen, int Type = 0); // 2013.5.1 이재우 추가

#ifdef _PEOPLE_COUNT
	void UpdatePeopleCount(PK_LOG_DATA_30* pLogData);
#endif

	CTerminalSocket();
	CTerminalSocket(CMainFrame* pMain);
	virtual ~CTerminalSocket();

	void MakeHeader(PACKET_HEADER * pHeader, BYTE bCommand);
	void ProcessPendingRead(SOCKET hSocket, BYTE* pBuf, long nLen);
	long RcvDataProcess(SOCKET hSocket, BYTE *pBuf, long nLen);
	long SendUserMinData(BYTE admin, LPTSTR id, BYTE* min, LPTSTR date);
	long SendCommand(BYTE type);

	void RemoveRemainAuthListObject(SOCKET s);
	void SetLastRcvTime(void);
	
	void ParsingReceiveLogData(BYTE *recvData, int recvLen);

	//이재우
	void ParsingReceiveAccessLogData_Manual(BYTE *recvData, int recvLen);
	void ParsingReceiveAuditLogData_Manual(BYTE *recvData, int recvLen);
	BOOL GetWorkingTimeWithTerminalID(void);

	//이재우(이미지 얻기)
	void ProcessFPImage(BYTE *recvData, int recvLen);
	void ProcessFPImage_Debug(BYTE *recvData, int recvLen);


	int ClearCommandDownList(void); // pack #1
	
private:
	void SendGetFirmwareVersion();
	BOOL ProcessExtraData(BYTE* pExtraData, int ExtraDataLen, long nUid = -1, BYTE cmd = 0x2A);	//hwang: UID  추가
	BYTE AddUserInfo();
	BYTE AddCardInfo();
	BYTE AddFingerInfo();
	// Wifi Object
	BLOCK_DATA* GetBlockObject(BYTE Tag);
	BOOL DelBlockObject(BYTE Tag);
	BOOL ClearBlockObject();

};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_TERMINALSOCKET_H__CDB4A0E6_C473_11D4_BB36_0048543B2090__INCLUDED_)

#include "stdafx.h"
#include "CmdProcess.h"
#include "MainFrame.h"
#include "Terminal.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
//#include "ClientSocket.h"
//#include "ClientSocketPool.h"
#include "User.h"
//#include "Branch.h"
#include "Util.h"
#include "../common/ZipCompress/zlib.h"
#include "../common/ImageLib/JPEG.H"
#include "../common/ImageLib/Jpegfile.h"
#include "../../Inc/WSEAPI.h"
#include "CmdDownThread.h"


#include "../Common/UCSocketClient/UCSocketClientType.h"

//#include "MobileKeyProcessor.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//extern CPtrList				g_AuthList;
extern CMainFrame*		g_MainFrame;
extern HANDLE			g_hWaitEvent;

char g_szReaderType[25][24] ={
	"CPMASTER",
	"VSR20DSC",
	"VSR20DRF",
	"ACF100",
	"AC1000",
	"AC2100",
	"AC4000",
	"AC5000",
	"AC6000",
	"SR100",
	"WIEGAND",
	"UNKNOWN",
	"OEM",
	"AC7000",
	"AC2200",
	"HID",
	"FMD",
	"SW101 M2",
	"eNBioAccess-T1",
	"eNBioAccess-T2",
	"eNBioAccess-T3",
	"AC1100",
	"UNKNOWN",
	"UNKNOWN",
	"UNKNOWN"
	};  

CTerminalSocket::CTerminalSocket()
{
}

CTerminalSocket::CTerminalSocket(CMainFrame* pMain)
{
	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(S)Create Terminal Socket Data", (long)this, m_hSocket);

	m_pMain = pMain;
	m_pFingerImage = NULL;
	doorState = 0;	// 기본 닫힘
	lastUID = 0;

	InitializeData();
#ifdef _MULTI_THREAD
	m_hThreadEvent = CreateEvent(NULL, FALSE, FALSE, NULL);
	m_pSocketThread = new CSocketThread(*this);
#endif

	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(E)Create Terminal Socket Data", (long)this, m_hSocket);
}

CTerminalSocket::~CTerminalSocket()
{
	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(S)Delete Terminal Socket Data", (long)this, m_hSocket);

#ifdef _MULTI_THREAD
	if(m_pSocketThread) delete m_pSocketThread;
	if(m_hThreadEvent) CloseHandle(m_hThreadEvent);
#endif

	SAFE_DELETE(m_pFingerImage);
	m_FingerImageLen = 0;
	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(E)Delete Terminal Socket Data", (long)this, m_hSocket);
}

void CTerminalSocket::InitializeData(void)
{
	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(S)Initialize Terminal Socket Data", (long)this, m_hSocket);
	ClearCommandDownList(); // pack #1.

	SetLastRcvTime();
	memset(&m_TerminalInfo, 0, sizeof(TERMINAL_STATUS_1));
	m_hSocket = INVALID_SOCKET;
	m_ConnectionStatus = STATUS_NONE;


#ifdef _MULTI_THREAD
	if(m_hThreadEvent) ResetEvent(m_hThreadEvent);
	//memset(m_RecvBuf, 0 , sizeof(m_RecvBuf));	// Receive 버퍼
	//m_nRecvBufLen = 0;
	m_PacketData.Clear();
#endif
	m_logBase = 0;
	m_logCount = 0;
	memset(&m_cmdDown, 0x00, sizeof(COMMAND_DOWN));
	m_cntCommandDown = 0;
	m_dntry = 0;
	m_LogReqInterval = 0;
	m_LogReqCount = 0;
	m_ReceiveFPImage = FALSE;
	SAFE_DELETE(m_pFingerImage);
	m_FingerImageLen = 0;
#ifdef _PEOPLE_COUNT
	memset(&m_PeopleCount, 0, sizeof(PEOPLE_COUNT));
#endif
	m_curState.state = 0; // 단말상태 초기화
	memset(&m_curACUStatus, 0, sizeof(m_curACUStatus)); // ACU 상태 초기화

	
	memset(m_CounterID, 0, sizeof(m_CounterID));

	ClearBlockObject();

	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(E)Initialize Terminal Socket Data", (long)this, m_hSocket);
}

void CTerminalSocket::RemoveData(void)
{
	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(S)Remove Terminal Socket Data", (long)this, m_hSocket);

	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(E)Remove Terminal Socket Data", (long)this, m_hSocket);
}


void CTerminalSocket::MakeHeader(PACKET_HEADER * ph, BYTE bCommand)
{
	ph->Start = START_MARK;											// Start
	ph->Command = bCommand;										// Command
	memset(&ph->ClientID, 0x00, LEN_CID);						// CID
	memcpy(&ph->TerminalID, &m_TerminalInfo.TerminalID, LEN_TID);						// TID
	memset(&ph->Param1, 0x00, LEN_PARAM1);						// Param1
	memcpy(&ph->Param2, m_TerminalInfo.TerminalIP, LEN_PARAM2);					// Param2
	memset(&ph->Param3, 0x00, LEN_PARAM3);
	ChangeErrorCodeLongToChar(ERR_NONE, ph->ErrorCode);
	memset(&ph->ExtraDataLen, 0x00, LEN_EXTRADATA);				// ExtraData
	ph->HeaderCheckSum = GetHeaderCheckSum((BYTE*)ph);
	ph->ExtraCheckSum = 0;
}

void CTerminalSocket::SetLastRcvTime()
{
	m_LastRcvTm = CTime::GetCurrentTime();
}

void CTerminalSocket::ProcessPendingRead(SOCKET hSocket, BYTE* pRecvData, long nRecvLen)
{
	if(hSocket == INVALID_SOCKET)
	{
		message_output(m_TerminalInfo.TerminalID, "INVALID_SOCKET");
		return;
	}
	if(pRecvData == NULL)
	{
		message_output(m_TerminalInfo.TerminalID, "Recv Data Point = NULL");
		return;
	}
	if(nRecvLen == 0)
	{
		message_output(m_TerminalInfo.TerminalID, "Recv Length = 0");
		return;
	}

	SetLastRcvTime();

	// WSEngin.dll에서 생성한 RecvData Buffer를 그대로 사용한다.
	RcvDataProcess(hSocket, pRecvData, nRecvLen);
}

void CTerminalSocket::ProcessFPImage(BYTE *recvData, int recvLen)
{
// 	PACKET_HEADER	ph;
// 	long			nBlock = 0;
// 	long			Ret = 0;
// 	BOOL			bResult = FALSE;
// 	SYSTEMTIME		st;
// 
// 	memcpy(&ph, recvData, LEN_HEADER);
// 
// 	//GetLocalTime(&st);
// 	m_pMain->GetNativeTime(ph.TerminalID, &st);
// 
// 	CString strFolder;
// 	strFolder.Format("%s\\%04d%02d%02d", theApp.m_sc.FingerPath, st.wYear, st.wMonth, st.wDay);
// 
// 	if(ph.ErrorCode[0] == '0')
// 	{
// 		switch(ph.Param3[0])
// 		{
// 			case 0x01:
// 				if(m_pFingerImage != NULL) SAFE_DELETE(m_pFingerImage);
// 				m_FingerImageLen = ph.Param2;
// 				m_RecvFingerLen = 0;
// 				m_FingerImageFormat = ph.Param3[2]; // 0=Raw, 1=Zip, 2=JPG
// 				m_pFingerImage = new BYTE[m_FingerImageLen];
// 				memset(m_pFingerImage, 0, m_FingerImageLen);
// 				nBlock = 0;
// 				CreateDirectory(strFolder, NULL);
// 				break;
// 			case 0x02:
// 				nBlock = ph.Param2;
// 				memcpy(&m_pFingerImage[m_RecvFingerLen], &recvData[LEN_HEADER], ph.ExtraDataLen);
// 				nBlock ++;
// 				m_RecvFingerLen += ph.ExtraDataLen;
// 				m_LastRcvImageTime = CTime::GetCurrentTime();
// 				
// 				if(ph.Param2 == ph.Param1-1)
// 				{
// 					// last block
// 					if(m_FingerImageLen == m_RecvFingerLen)
// 					{
// 						BYTE* pDestBuf = new BYTE[304*344];
// 						ULONG DestLen = 304*344;
// 						
// 						CString     strFileName;
// 						// Save BMP
// 						//strFileName.Format("%s\\%02d%02d%02d_%08d_%08d_%d.bmp", strFolder, st.wHour, st.wMinute, st.wSecond, m_UserID, m_TerminalInfo.TerminalID, m_Result);
// 						//SaveBMPFile(strFileName, pDestBuf, DestLen);
// 
// 						int ret = 0;
// 						switch(m_FingerImageFormat)
// 						{
// 							case 0: // Raw
// 								strFileName.Format("%s\\%02d%02d%02d_%08d_%08d_%d.raw", strFolder, st.wHour, st.wMinute, st.wSecond, m_UserID, m_TerminalInfo.TerminalID, m_Result);									
// 								SaveFile(strFileName, m_pFingerImage, m_FingerImageLen);
// 								break;
// 							case 1: // Zip
// 								ret = uncompress(pDestBuf, &DestLen, m_pFingerImage, m_FingerImageLen);
// 								if(ret == 0)
// 								{
// 									strFileName.Format("%s\\%02d%02d%02d_%08d_%08d_%d.jpg", strFolder, st.wHour, st.wMinute, st.wSecond, m_UserID, m_TerminalInfo.TerminalID, m_Result);
// 									SaveJPGFile(strFileName, pDestBuf, DestLen);
// 								}
// 								break;
// 							case 2: // jpg
// 								strFileName.Format("%s\\%02d%02d%02d_%08d_%08d_%d.jpg", strFolder, st.wHour, st.wMinute, st.wSecond, m_UserID, m_TerminalInfo.TerminalID, m_Result);
// 								SaveFile(strFileName, m_pFingerImage, m_FingerImageLen);
// 								break;
// 
// 						}
// 
// 						SAFE_DELETE(pDestBuf);
// 					}
// 					
// 					m_ReceiveFPImage = FALSE;
// 					if(m_pFingerImage != NULL) SAFE_DELETE(m_pFingerImage);
// 					m_FingerImageLen = 0;
// 					return;
// 				}
// 				break;
// 
// 		}
// 
// 		ph.Command = CMD_RECEIVE_FP_IMAGE2;
// 		ph.Param1 = 0x02;
// 		ph.Param2 = nBlock;
// 		ph.Param3[0] = 0x02;
// 		ph.Param3[1] = 0x03;
// 		memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 		ph.ExtraDataLen = 0;
// 		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 		ph.ExtraCheckSum = 0;
// 
// 		m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 	}
// 	else
// 	{
// 		m_ReceiveFPImage = FALSE;
// 	}
}


void CTerminalSocket::ProcessFPImage_Debug(BYTE *recvData, int recvLen)
{
#ifdef _DEBUG
/*
	PACKET_HEADER	ph;
	DWORD			dwOffset = 0, dwBlock = 0;
	DWORD			dwRet = 0;
	DWORD			dwImageSize = 0;
	BOOL			bResult = FALSE;
	memcpy(&ph, recvData, LEN_HEADER);

	switch(ph.Param3[0])
	{
		case 0x01:
			dwBlock = 0;
			dwOffset = 0;
			ZeroMemory(m_InputFP, sizeof m_InputFP);
			ZeroMemory(m_InputFM, sizeof m_InputFM);
			break;
		case 0x02:
			dwBlock = ph.Param2;
			dwOffset = dwBlock * 1024;
			
			if(ph.Param2 == ph.Param1) // 6000
			//if(ph.Param2 == ph.Param1-1) // 2100
			{
				int index = 0, score = 0, count = 0, score_value = 0, fail_uid = 0;
				// last block
				dwImageSize = dwOffset + ph.ExtraDataLen; // - 400 마지막에 특징점 데이터가 이어서 온다;

				SYSTEMTIME  st;
				char		szfile[MAX_PATH+1]={0};
				GetLocalTime(&st);

				dwOffset = 0;
				dwBlock = 0;

				switch(dwImageSize)
				{
				case 224*256:
				case 256*292:
					memcpy(&m_InputFP[dwOffset], &recvData[LEN_HEADER], ph.ExtraDataLen);
					break;
				case 224*256+412:
				case 256*292+412:
					dwImageSize -= 412;
					memcpy(&m_InputFP[dwOffset], &recvData[LEN_HEADER], ph.ExtraDataLen-412);
					memcpy(m_InputFM, &recvData[LEN_HEADER+ph.ExtraDataLen-412], 400);
					memcpy(&index, &recvData[LEN_HEADER+ph.ExtraDataLen-12], 4);
					memcpy(&score, &recvData[LEN_HEADER+ph.ExtraDataLen-8], 4);
					memcpy(&count, &recvData[LEN_HEADER+ph.ExtraDataLen-4], 4);
					break;

				case 224*256+420:
				case 256*292+420:
					dwImageSize -= 420;
					memcpy(&m_InputFP[dwOffset], &recvData[LEN_HEADER], ph.ExtraDataLen-420);
					memcpy(m_InputFM, &recvData[LEN_HEADER+ph.ExtraDataLen-420], 400);
					memcpy(&index, &recvData[LEN_HEADER+ph.ExtraDataLen-20], 4);
					memcpy(&score, &recvData[LEN_HEADER+ph.ExtraDataLen-16], 4);
					memcpy(&count, &recvData[LEN_HEADER+ph.ExtraDataLen-12], 4);
					memcpy(&fail_uid, &recvData[LEN_HEADER+ph.ExtraDataLen-8], 4);
					memcpy(&score_value, &recvData[LEN_HEADER+ph.ExtraDataLen-4], 4);
					break;

				}

				if(m_Result != 0)
					m_UserID = fail_uid;

				wsprintf(szfile, "c:\\_debug\\%04d-%02d-%02d_%02d%02d%02d TID(%04d) UID(%08d) R(%d) I(%d) S(%d) C(%d) SV(%d).raw", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, m_TerminalInfo.TerminalID, m_UserID, m_Result, index, score, count, score_value);
				FILE * fp = NULL;
				if((fp = fopen(szfile, "w+b")) != NULL )
				{
					fwrite(m_InputFP, dwImageSize, 1, fp);
					fclose(fp);
					fp = NULL;
				}

				wsprintf(szfile, "c:\\_debug\\%04d-%02d-%02d_%02d%02d%02d TID(%04d) UID(%08d) R(%d) I(%d) S(%d) C(%d) SV(%d).min", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, m_TerminalInfo.TerminalID, m_UserID, m_Result, index, score, count, score_value);
				if((fp = fopen(szfile, "w+b")) != NULL )
				{
					fwrite(m_InputFM, 400, 1, fp);
					fclose(fp);
					fp = NULL;
				}
				m_ReceiveFPImage = FALSE;
				if(m_pFingerImage != NULL) SAFE_DELETE(m_pFingerImage);
				m_FingerImageLen = 0;
				return;

			}
			else
			{
				memcpy(&m_InputFP[dwOffset], &recvData[LEN_HEADER], ph.ExtraDataLen);
				dwBlock ++;
			}
			
			break;

	}

	ph.Command = 0x22;
	ph.Param1 = 0x02;
	ph.Param2 = dwBlock;
	ph.Param3[0] = 0x02;
	ph.Param3[1] = 0x03;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	//SendData((char*)&ph, LEN_HEADER, 0);
	m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
//	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);

*/
#endif
}


UINT CTerminalSocket::ProcACUAlarm(long tid, LPCSTR pAlarmString, int DataLen, int Type)
{
// 	if(pAlarmString == NULL) return 0;
// 	if(DataLen != SIZE_ACU_ALARM_DATA) return 0;
// 	
// 	int param1 = 0;
// 	SYSTEMTIME	st;
// 	GetLocalTime(&st);
// 
// //	TIME_INFO tm;
// 	long logClass, logDetail;
// 	ALARM_DATA data; memset(&data, 0, sizeof(ALARM_DATA));
// 
// 	data.Time.year = st.wYear;
// 	data.Time.mon = st.wMonth;
// 	data.Time.day = st.wDay;
// 	data.Time.hour = st.wHour;
// 	data.Time.min = st.wMinute;
// 	data.Time.sec = st.wSecond;
// 
// 	ParsingACUAlarmString(pAlarmString, &data);
// 	memcpy(data.Source, pAlarmString, SIZE_ACU_ALARM_DATA);
// 	
// 	// DB에 내용 저장
// //	CString strEventTime;
// //	strEventTime.Format("%04d%02d%02d%02d%02d%02d", tm.year, tm.mon, tm.day, tm.hour, tm.min, tm.sec);
// 	if(!m_pMain->SaveACUAlarm(tid, data, Type)) return false;
// 
// 	logClass = GetACUAlarmLogClass(data.Event);
// 	logDetail = data.Event;
// 
// 	if(logClass == 0) return false;
// 	m_pMain->SendToClientACUAlarm(0, tid, data, logClass, logDetail);

	return true;

}

UINT CTerminalSocket::ProcACUState(long tid, ACU_STATUS& stat)
{
	ACU_STATUS status; memcpy(&status, &stat, sizeof(ACU_STATUS));

	BOOL fSave = FALSE;
	int i;
	for(i = 0; i < MAX_ACU_PARTITION; i ++)
	{
		if(m_curACUStatus.partition[i] != status.partition[i])
		{
			fSave = TRUE;
			break;
		}
	}
	for(i = 0; i < MAX_ACU_ZONE; i ++)
	{
		if(m_curACUStatus.zone[i] != status.zone[i])
		{
			fSave = TRUE;
			break;
		}
	}	
	for(i = 0; i < MAX_ACU_LOCK; i ++)
	{
		if(m_curACUStatus.lock[i] != status.lock[i])
		{
			fSave = TRUE;
			break;
		}
	}	
	
	for(i = 0; i < MAX_ACU_READER; i ++)
	{
		if(m_curACUStatus.reader[i] != status.reader[i])
		{
			fSave = TRUE;
			break;
		}
		
		if(m_curACUStatus.reader_ver[i].ver.hw != status.reader_ver[i].ver.hw ||
		   m_curACUStatus.reader_ver[i].ver.major != status.reader_ver[i].ver.major ||
		   m_curACUStatus.reader_ver[i].ver.minor != status.reader_ver[i].ver.minor ||
		   m_curACUStatus.reader_ver[i].ver.custom1 != status.reader_ver[i].ver.custom1 ||
		   m_curACUStatus.reader_ver[i].ver.custom2 != status.reader_ver[i].ver.custom2 ||
		   m_curACUStatus.reader_ver[i].ver.order != status.reader_ver[i].ver.order ||
		   m_curACUStatus.reader_ver[i].reader_type != status.reader_ver[i].reader_type)
		{
			fSave = TRUE;
			break;
		}
	}	

	if(fSave == FALSE) return 0;
		
	char szPartition[13]={0,};
	char szZone[25]={0,};
	char szLock[13]={0,};
	char szReader[25]={0,};
	char szReaderVer[MAX_ACU_READER][129]={0,};

	sprintf(szPartition, "%d%d%d%d", status.partition[0], status.partition[1], status.partition[2], status.partition[3]);
	sprintf(szZone, "%d%d%d%d%d%d%d%d", status.zone[0], status.zone[1], status.zone[2], status.zone[3], status.zone[4], status.zone[5], status.zone[6], status.zone[7]);
	sprintf(szLock, "%d%d%d%d", status.lock[0], status.lock[1], status.lock[2], status.lock[3]);
	sprintf(szReader, "%d%d%d%d%d%d%d%d", status.reader[0], status.reader[1], status.reader[2], status.reader[3], status.reader[4], status.reader[5], status.reader[6], status.reader[7]);
	

	for(i = 0; i < MAX_ACU_READER; i++)
	{
		if(status.reader_ver[i].reader_type == 0xff || status.reader_ver[i].reader_type > 25) 
		{
			status.reader_ver[i].reader_type = 11; // set unknown
			memset(szReaderVer[i], 0, 129);
		}
		else
		{
			sprintf(szReaderVer[i], "Reader %d = %s v%02x.%02x.%02x-%02x.%02x.%02x", 
				//status.reader_ver[i].id+1,
				status.reader_ver[i].id,
				(char*)g_szReaderType[status.reader_ver[i].reader_type],
				status.reader_ver[i].ver.hw,
				status.reader_ver[i].ver.major,
				status.reader_ver[i].ver.minor,
				status.reader_ver[i].ver.custom1,
				status.reader_ver[i].ver.custom2,
				status.reader_ver[i].ver.order);
		}
	}
	
	CString strQ; strQ.Format("where L_ID=%d", tid);
	BYTE retVal = theApp.udbMain.dbRecordUpdate("tTerminal", 12, strQ, 
		"C_PartitionStatus", COL_VCHAR, szPartition, strlen(szPartition),
		"C_ZoneStatus", COL_VCHAR, szZone, strlen(szZone),
		"C_LockStatus", COL_VCHAR, szLock, strlen(szLock),
		"C_ReaderStatus", COL_VCHAR, szReader, strlen(szReader),
		"C_ReaderVer1", COL_VCHAR, szReaderVer[0], strlen(szReaderVer[0]),
		"C_ReaderVer2", COL_VCHAR, szReaderVer[1], strlen(szReaderVer[1]),
		"C_ReaderVer3", COL_VCHAR, szReaderVer[2], strlen(szReaderVer[2]),
		"C_ReaderVer4", COL_VCHAR, szReaderVer[3], strlen(szReaderVer[3]),
		"C_ReaderVer5", COL_VCHAR, szReaderVer[4], strlen(szReaderVer[4]),
		"C_ReaderVer6", COL_VCHAR, szReaderVer[5], strlen(szReaderVer[5]),
		"C_ReaderVer7", COL_VCHAR, szReaderVer[6], strlen(szReaderVer[6]),
		"C_ReaderVer8", COL_VCHAR, szReaderVer[7], strlen(szReaderVer[7]));

	return retVal; // 신규 상태 리턴
}

/* 실시간 상태 전송용 함수
UINT CTerminalSocket::ProcACUState(long tid, ACU_STATE as0, ACU_STATE as1)
{
	ACU_STATE	tmask; //memset(&tmask, 0, sizeof(TERMINAL_STATE));
	tmask.state = GetDiffACUState(as0, as1);
	if(tmask.state == 0) return as1.state; // 변경없음

	long logClass, logDetail;

	//////////////////////////////////////////////////////////////////////////////////////////////////
	//Partition Status
	//Partition은 물리적인 area을 구분하는 단위이다.
	//MCP-040에서 지원하는 최대 partition은 4개 이다.
	//////////////////////////////////////////////////////////////////////////////////////////////////
	if(tmask.each.partition1)
	{
		logClass = 20; // Partition
		if(as1.each.partition1 == 0) logDetail = 800; // disarm
		else if(as1.each.partition1 == 1) logDetail = 801; // arm
		else if(as1.each.partition1 == 2) logDetail = 802; // alarm
		m_pMain->SendToClientACUState(0, tid, as1.state, 1,logClass, logDetail, true);
	}
	if(tmask.each.partition2)
	{
		logClass = 20; // Partition
		if(as1.each.partition2 == 0) logDetail = 800; // disarm
		else if(as1.each.partition2 == 1) logDetail = 801; // arm
		else if(as1.each.partition2 == 2) logDetail = 802; // alarm
		m_pMain->SendToClientACUState(0, tid, as1.state, 2, logClass, logDetail, true);
	}
	if(tmask.each.partition3)
	{
		logClass = 20; // Partition
		if(as1.each.partition3 == 0) logDetail = 800; // disarm
		else if(as1.each.partition3 == 1) logDetail = 801; // arm
		else if(as1.each.partition3 == 2) logDetail = 802; // alarm
		m_pMain->SendToClientACUState(0, tid, as1.state, 3, logClass, logDetail, true);
	}
	if(tmask.each.partition4)
	{
		logClass = 20; // Partition
		if(as1.each.partition4 == 0) logDetail = 800; // disarm
		else if(as1.each.partition4 == 1) logDetail = 801; // arm
		else if(as1.each.partition4 == 2) logDetail = 802; // alarm
		m_pMain->SendToClientACUState(0, tid, as1.state, 4, logClass, logDetail, true);
	}

	////////////////////////////////////////////////////////////////////////////////////////////////// 
	//Zone Status
	//Zone은 MCP-040에 연결된 inpurt sensor 이며 이의 상태 값을 담고 있다.
	//input sensor는 door mornitoring 을 포함하여 각종 센서를 말한다.
	//MCP-040에서 지원하는 최대 zone은 8개 이다.
	//////////////////////////////////////////////////////////////////////////////////////////////////

	if(tmask.each.zone1)
	{
		logClass = 21; // Zone
		if(as1.each.zone1 == 0) logDetail = 810; // normal
		else if(as1.each.zone1 == 1) logDetail = 811; // closed
		else if(as1.each.zone1 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}
	if(tmask.each.zone2)
	{
		logClass = 21; // Zone
		if(as1.each.zone2 == 0) logDetail = 810; // normal
		else if(as1.each.zone2 == 1) logDetail = 811; // closed
		else if(as1.each.zone2 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}	
	if(tmask.each.zone3)
	{
		logClass = 21; // Zone
		if(as1.each.zone3 == 0) logDetail = 810; // normal
		else if(as1.each.zone3 == 1) logDetail = 811; // closed
		else if(as1.each.zone3 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}	
	if(tmask.each.zone4)
	{
		logClass = 21; // Zone
		if(as1.each.zone4 == 0) logDetail = 810; // normal
		else if(as1.each.zone4 == 1) logDetail = 811; // closed
		else if(as1.each.zone4 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}	
	if(tmask.each.zone5)
	{
		logClass = 21; // Zone
		if(as1.each.zone5 == 0) logDetail = 810; // normal
		else if(as1.each.zone5 == 1) logDetail = 811; // closed
		else if(as1.each.zone5 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}	
	if(tmask.each.zone6)
	{
		logClass = 21; // Zone
		if(as1.each.zone6 == 0) logDetail = 810; // normal
		else if(as1.each.zone6 == 1) logDetail = 811; // closed
		else if(as1.each.zone6 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}	
	if(tmask.each.zone7)
	{
		logClass = 21; // Zone
		if(as1.each.zone7 == 0) logDetail = 810; // normal
		else if(as1.each.zone7 == 1) logDetail = 811; // closed
		else if(as1.each.zone7 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}
	if(tmask.each.zone8)
	{
		logClass = 21; // Zone
		if(as1.each.zone8 == 0) logDetail = 810; // normal
		else if(as1.each.zone8 == 1) logDetail = 811; // closed
		else if(as1.each.zone8 == 2) logDetail = 812; // trouble
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}	
	if(tmask.each.lock1)
	{
		logClass = 22; // Lock
		if(as1.each.lock1 == 0) logDetail = 820; // closed
		else if(as1.each.lock1 == 1) logDetail = 821; // opened
		m_pMain->SendToClientACUState(0, tid, as1.state, 1, logClass, logDetail, true);
	}
	if(tmask.each.lock2)
	{
		logClass = 22; // Lock
		if(as1.each.lock2 == 0) logDetail = 820; // closed
		else if(as1.each.lock2 == 1) logDetail = 821; // opened
		m_pMain->SendToClientACUState(0, tid, as1.state, 2, logClass, logDetail, true);
	}

	//////////////////////////////////////////////////////////////////////////////////////////////////
	//Lock Status
	//Lock의 Open, Close 상태를 표시한다.
	//MCP-040에서 지원하는 최대 Lock은 4개이이다.
	//////////////////////////////////////////////////////////////////////////////////////////////////
	if(tmask.each.lock3)
	{
		logClass = 22; // Lock
		if(as1.each.lock3 == 0) logDetail = 820; // closed
		else if(as1.each.lock3 == 1) logDetail = 821; // opened
		m_pMain->SendToClientACUState(0, tid, as1.state, 3, logClass, logDetail, true);
	}
	if(tmask.each.lock4)
	{
		logClass = 22; // Lock
		if(as1.each.lock4 == 0) logDetail = 820; // closed
		else if(as1.each.lock4 == 1) logDetail = 821; // opened
		m_pMain->SendToClientACUState(0, tid, as1.state, 4, logClass, logDetail, true);
	}
	return as1.state; // 신규 상태 리턴
}
*/

UINT CTerminalSocket::ProcTerminalState(long tid, TERMINAL_STATE ts0/*current*/, TERMINAL_STATE ts1, long param1)
{
// 	TERMINAL_STATE	tmask; //memset(&tmask, 0, sizeof(TERMINAL_STATE));
// 	tmask.state = GetDiffTerminalState(ts0, ts1);
// 	if(tmask.state == 0) return ts1.state; // 변경없음
// 
// 	long logClass, logDetail;
// 
// 	if(tmask.each.conn)
// 	{
// 		logClass = 1;
// 		if(ts1.each.conn == 0)
// 		{
// 			logDetail = 11; //단절
// 			if(theApp.m_bDebugMessage) message_output(tid, "Terminal State Disconnected");
// 			DBSaveTerminalStatus(tid, 0);
// 		}
// 		else
// 		{
// 			logDetail = 12; //연결
// 			if(theApp.m_bDebugMessage) message_output(tid, "Terminal State Connected");
// 			DBSaveTerminalStatus(tid, 1);
// 		}
// 
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true);
// 	}
// 
// 	if(tmask.each.tlock)
// 	{
// 		logClass = 1;
// 		if(ts1.each.tlock == 1) logDetail = 13; // 잠김
// 		else if(ts1.each.tlock == 2) logDetail = 17; // 폐쇄
// 		else logDetail = 14; // 해제
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 
// 	if(tmask.each.cover)
// 	{
// 		logClass = 1;
// 		if(ts1.each.cover == 0) logDetail = 16; // 결합
// 		else logDetail = 15; // 분리
// 
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 
// 	if(tmask.each.door)
// 	{
// 		logClass = 2;
// 		// 정상 문열림/닫힘에 대한 로그 저장 처리
// 		bool saveFlag = true;
// 		if(ts1.each.door == 0)
// 		{
// 			if(theApp.m_sc.DoorEvent == 0)
// 			{
// 				// 정상상태에서 문만 닫힘
// 				if(ts0.each.door == 1) // 이전 상태가 열림인 경우는 저장안함
// 				{
// 					saveFlag = false;
// 				}
// 			}
// 			logDetail = 22; //닫힘
// 		}
// 		else if(ts1.each.door == 1)
// 		{
// 			if(theApp.m_sc.DoorEvent == 0)
// 			{
// 				// 정상상태에서 문만 열림
// 				if(ts0.each.door == 0)// 이전 상태가 닫힘인 경우는 저장안함
// 				{
// 					saveFlag = false;
// 				}
// 			}
// 			logDetail = 21; // 열림
// 		}
// 		else if(ts1.each.door == 3) logDetail = 25; // 침입
// 		else if(ts1.each.door == 4) logDetail = 26; // 방치
// 		else logDetail = 29; // 미감시
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, saveFlag);
// 	}
// 
// 	if(tmask.each.dlock)
// 	{
// 		logClass = 2;
// 		if(ts1.each.dlock == 0) logDetail = 27; // 정상
// 		else logDetail = 28; // 고장
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 
// 	if(tmask.each.dopt)
// 	{
// 		logClass = 2;
// 		if(ts1.each.dopt == 0) logDetail = 24; // 시정
// 		else logDetail = 23; // 해정
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.fire)
// 	{
// 		if(ts1.each.fire) 
// 		{
// 			// 화재 상황 해제시 모든 사용자의 안티패스백 상태를 초기화
// 			InitAntipassbackStatus();
// 		}
// 		logClass = 4;
// 		if(ts1.each.fire == 0) logDetail = 42; // 화재 감지 종료
// 		else logDetail = 41; // 화재 감지 시작
// 		m_pMain->m_pTerminal->ProcessEmergencyStatus(m_pMain, tid, logDetail); // 연관 단말기 긴급 조치 전송
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.panic)
// 	{
// 		logClass = 4;
// 		if(ts1.each.panic == 0) logDetail = 44; // 패닉 감지 종료
// 		else logDetail = 43; // 패닉 감지 시작
// 		m_pMain->m_pTerminal->ProcessEmergencyStatus(m_pMain, tid, logDetail); // 연관 단말기 긴급 조치 전송
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.duress)
// 	{
// 		logClass = 4;
// 		if(ts1.each.duress == 1) logDetail = 48; 
// 		//m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 		m_pMain->SendToClientTerminalState(0, tid, param1, logClass, logDetail, true );
// 	}
// 	if(tmask.each.crisis)
// 	{
// 		logClass = 4;
// 		if(ts1.each.crisis == 0) logDetail = 46; // 비상 감지 종료
// 		else logDetail = 45; // 비상 감지 시작
// 		m_pMain->m_pTerminal->ProcessEmergencyStatus(m_pMain, tid, logDetail); // 연관 단말기 긴급 조치 전송
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.extnal1)
// 	{
// 		logClass = 5;
// 		if(ts1.each.extnal1 == 0) logDetail = 52; // 외부신호 1 종료
// 		else logDetail = 51; // 외부신호 1 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.extnal2)
// 	{
// 		logClass = 5;
// 		if(ts1.each.extnal2 == 0) logDetail = 54; // 외부신호 2 종료
// 		else logDetail = 53; // 외부신호 2 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.extnal3)
// 	{
// 		logClass = 5;
// 		if(ts1.each.extnal3 == 0) logDetail = 56; // 외부신호 3 종료
// 		else logDetail = 55; // 외부신호 3 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.extnal4)
// 	{
// 		logClass = 5;
// 		if(ts1.each.extnal4 == 0) logDetail = 58; // 외부신호 4 종료
// 		else logDetail = 57; // 외부신호 4 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.counter1)
// 	{
// 		logClass = 6; // 외부 신호
// 		if(ts1.each.counter1 == 0) logDetail = MAKEWORD(param1, 71); // 외부신호 5 종료
// 		else logDetail = MAKEWORD(param1, 70); // 외부신호 4 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.counter2)
// 	{
// 		logClass = 6; // 외부 신호
// 		if(ts1.each.counter2 == 0) logDetail = MAKEWORD(param1, 71); // 외부신호 5 종료
// 		else logDetail = MAKEWORD(param1, 70); // 외부신호 4 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.counter3)
// 	{
// 		logClass = 6; // 외부 신호
// 		if(ts1.each.counter3 == 0) logDetail = MAKEWORD(param1, 71); // 외부신호 5 종료
// 		else logDetail = MAKEWORD(param1, 70); // 외부신호 4 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.counter4)
// 	{
// 		logClass = 6; // 외부 신호
// 		if(ts1.each.counter4 == 0) logDetail = MAKEWORD(param1, 71); // 외부신호 5 종료
// 		else logDetail = MAKEWORD(param1, 70); // 외부신호 4 시작
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}
// 	if(tmask.each.tailgate)
// 	{
// 		logClass = 7; // Tail Gate 출입인원 초과
// 		logDetail = 65; 
// 		m_pMain->SendToClientTerminalState(0, tid, ts1.state, logClass, logDetail, true );
// 	}

	return ts1.state; // 신규 상태 리턴
}

long CTerminalSocket::RcvDataProcess(SOCKET hSocket, BYTE *pOrgBuf, long nOrgLen)
{
	if(nOrgLen < LEN_HEADER) return -1;
	/*********************************** 전문형식 ********************************************/
	/*																				         */
	/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 8Byte     4Byte	    4Byte    */
	/*  -------------------------------------------------------------------------------------*/
	/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
	/*																			             */
	/*****************************************************************************************/

	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	memcpy(&ph, pOrgBuf, LEN_HEADER);

	BYTE	buf[MAX_SOCKET_BUFFSIZE]={0,};

	BYTE	tempBuff[MAX_SOCKET_BUFFSIZE]={0,};
	
	BLOCK_DATA*	pB6Data = NULL;
	
	long	nLen=0;
// #ifdef _DEBUG
// 	char szLog[1024];
// 	if(ph.Start == '#' || ph.Start == '!')
// 	{
// 		sprintf(szLog, "s<--t start=%c, tid=%d,cmd=%02x,extlen=%d", ph.Start, ph.TerminalID, ph.Command, ph.ExtraDataLen);
// 		message_output(szLog);
// 	}
// #endif
// 	// Wifi command parsing
// 	if(ph.Start == START_MARK && ph.Command == CMD_WIFI)
// 	{
// 		memcpy(tempBuff, pOrgBuf, nOrgLen);
// 		BLOCK_DATA* pData = GetBlockObject(ph.Param3[0]);
// 		if(ph.Param2 == 0)
// 		{
// 			//First Block
// 			memset(pData, 0, sizeof(BLOCK_DATA));
// 		}
// 		pData->Tag = ph.Param3[0];
// 		pData->TotalSize = ph.Param1;
// 		//pData->Offset = ph.Param2;
// 		pData->Tick = GetTickCount();
// 
// 		if(ph.ExtraDataLen > 0)
// 		{
// 			if(pData->Offset < ph.Param2 || ph.Param2 == 0) pData->RecvLen += ph.ExtraDataLen;
// 			memcpy(&pData->buf[ph.Param2], &tempBuff[LEN_HEADER], ph.ExtraDataLen);
// 			pData->Offset = ph.Param2;
// 			memset(tempBuff, 0, sizeof(tempBuff));
// 		}
// 
// 		ph.ExtraDataLen = 0;
// 		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 		ph.ExtraCheckSum = 0;
// 		m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 		if(pData->TotalSize == pData->RecvLen)
// 		{
// 			// Last Block
// 			//char szDebug[1024]; sprintf(szDebug, "Last s=%d, tSize=%d, Tag=%d", m_hSocket, ph.Param1, pData->Tag); display_status(szDebug, m_lstBlockData.size());
// 			pB6Data = pData;
// 			memcpy(&ph, pB6Data->buf, LEN_HEADER);
// 			nOrgLen = pB6Data->TotalSize;
// 			pOrgBuf = pB6Data->buf;
// 		}
// 		else
// 		{
// 			return 0;
// 		}
// 	}
// 
// 	if(ph.Start == '#')
// 	{
// 		if(ph.ExtraDataLen > 0) // 암호화 풀어서 처리하자
// 		{
// 			memcpy(tempBuff, pOrgBuf, nOrgLen);
// 			int idx = LEN_HEADER;
// 			int cryptoCount = ph.ExtraDataLen / 16;
// 
// 			for(int i=0; i<cryptoCount; i++)
// 			{
// 				SeedDecrypt(&tempBuff[idx], theApp.pdwRoundKey);
// 				idx+= 16;
// 			}
// 
// 			ph.Start = START_MARK; // 일반 전문으로 전환
// 			memcpy(&ph.ExtraDataLen, &tempBuff[LEN_HEADER], 2);
// 			memcpy(&buf[nLen], &ph, LEN_HEADER); nLen += LEN_HEADER;
// 			memcpy(&buf[nLen], &tempBuff[LEN_HEADER+4], ph.ExtraDataLen); nLen += ph.ExtraDataLen;
// 		}
// 		else // 헤드부만 전송(일반 전문으로 전환)
// 		{
// 			ph.Start = START_MARK;
// 			memcpy(buf, &ph, LEN_HEADER);
// 			nLen = LEN_HEADER;
// 		}
// 	}
// 	else
// 	{
// 		memcpy(buf, pOrgBuf, nOrgLen);
// 		nLen = nOrgLen;
// 	}
// 
// 
// 	if(strncmp((char*)ph.ErrorCode, "1030", LEN_ERRORCODE) == 0)
// 	{
// 		// 체크섬 에러시 그냥 리턴한다.
// 		return 0;
// 	}
// 
// 	switch( buf[1] ) // Command, buf[0] = START_MARK
// 	{
// 		case 0x70: // 서버에 IBox동영상 저장
// 		{
// 			int size = 0;
// 			int ret = 0;
// 			int idxChannel = ph.Param3[2]; // 0 ~ 3
// 
// 			if(!memcmp(ph.ErrorCode, "0000", 4))
// 			{
// 				char EventName[46]={0,}; 
// 				memcpy(EventName, &buf[BLOCKHEADSIZE], 45);
// 				char szPath[MAX_PATH+1];
// 				char szDir[MAX_PATH+1];
// 				CString strDate(EventName);
// 				sprintf(szDir, "%s\\%s", theApp.m_sc.RecordingPath, strDate.Mid(0,8));
// 				sprintf(szPath, "%s\\%s-%d.avi", szDir, EventName, idxChannel+1);
// 				if(ph.Param2 == 0) 
// 				{
// 					// 첫번째 데이터
// 					DeleteFile(szPath);
// 					CreateDirectoryWithFullPath(szDir);
// 				}
// 
// 				// Save File
// 				FILE* fps = fopen(szPath, "a+b");
// 				if(fps)
// 				{
// 					if(ph.ExtraDataLen > 0)
// 					{
// 						fseek(fps, 0, SEEK_END);
// 						size = ftell(fps);
// 						ret = fwrite(&buf[BLOCKHEADSIZE+45], ph.ExtraDataLen-45, 1, fps);
// 						fclose(fps);
// 						//m_mvSize[nChannel] += ph.ExtraDataLen;
// 					}
// 				}
// 
// 				if(ph.Param1 == ph.Param2+1)
// 				{
// 					// 마지막
// 					CString strQ; strQ.Format("where C_RecordDataTime='%s'", EventName);
// 					CString strCol; strCol.Format("L_EventSize%d", idxChannel+1);
// 					long EventSize = size + ph.ExtraDataLen-45;
// 					BYTE retVal = theApp.udbMain.dbRecordUpdate("tEnter", 1, strQ, strCol, COL_LONG, &EventSize, sizeof(LONG));
// 				}
// 				else
// 				{
// 
// 					//ph.ClientID = sc.cid;
// 					ph.Param2 = ph.Param2 + 1;
// 					//ph.TerminalID = atoi(strTerminalID);
// 					ph.ExtraDataLen = 0;
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 				}
// 			}
// 			break;
// 		}
// 		
// 
// 		case CMD_RECEIVE_DEBUG_LOG:
// 			if(ph.ExtraDataLen > 0)
// 			{
// 				CString strTerminalID;
// 				char tFormat1[30]={0,};
// 				sprintf(tFormat1, "%%0%dd", theApp.m_sc.TIDCipher);
// 				strTerminalID.Format(tFormat1, ph.TerminalID);
// 				SaveDebuggingLog(strTerminalID.GetBuffer(0), &buf[LEN_HEADER], ph.ExtraDataLen, ph.Param2, ph.Param1);
// 				ph.ExtraDataLen = 0;
// 				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 				ph.ExtraCheckSum = 0;
// 				m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 			}
// 			break;
// 		case CMD_NOTIFY_LOGON:	// Terminal Logon
// 		{
// 			if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(S)Receive Terminal Logon...", (long)this, m_hSocket);
// 			
// 			// 처리후 모든 클라이언트로 BYPASS.
// 			m_LogReqInterval = 0;
// 			m_LogReqCount = 0;
// 
// 			memset(&m_TerminalInfo, 0, sizeof(TERMINAL_STATUS_1));
// 			m_TerminalInfo.TerminalID = ph.TerminalID;
// 
// 			memcpy(&m_TerminalInfo.TerminalIP, &ph.Param1, LEN_PARAM1);
// 
// 			m_TerminalInfo.ModelNo = ph.Param2;
// 			m_TerminalInfo.LockStatus = ph.Param3[0];			// Door Lock Status
// 			m_TerminalInfo.DoorStatus = ph.Param3[1];			// Door Status
// 			m_TerminalInfo.Firmware.MajorVer = ph.Param3[2];	// Firmware Version (Major)
// 			m_TerminalInfo.Firmware.MinorVer = ph.Param3[3];	// Firmware Version (Minor)
// 			m_TerminalInfo.Protocol.MajorVer = ph.Param3[4];	// Protocol Version (Major)	
// 			m_TerminalInfo.Protocol.MinorVer = ph.Param3[5];	// Protocol Version (Minor)
// 			m_TerminalInfo.CardReader.MajorVer = ph.Param3[6];	// CardReader Version (Major)
// 			m_TerminalInfo.CardReader.MinorVer = ph.Param3[7];	// CardReader Version (Minor)
// 			memcpy(&m_TerminalInfo.TerminalType, &ph.Param2, 4); // 2013.4.22 이재우 추가
// 
// 			doorState = m_TerminalInfo.DoorStatus;
// 
// 			ph.Command = 0x01;
// 			DWORD dwLen = 0;
// 			long  uid = 0;
// 
// 
// 
// 			char szMacAddr[SIZE_MAC_ADDR+1]={0,};
// 
// 			if(m_pMain->IsValidTerminal(m_TerminalInfo.TerminalID))
// 			{
// 				if(m_pMain->m_pTerminalPool->IsExistConnection(m_TerminalInfo.TerminalID, m_TerminalInfo.TerminalIP, this) == TRUE)
// 				{
// 					// 동일 ID의 단말 접속이 이미 존재함. 현재 접속을 종료.
// 					// Server --> All Client 로 Broadcast
// 					ph.Param1 = m_TerminalInfo.TerminalID;
// 					ph.ExtraDataLen = 0;
// 					memcpy(ph.ErrorCode, "3002", LEN_ERRORCODE);
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
// 					m_pMain->m_pTerminalPool->DeleteSocket(this);
// 					message_output(m_TerminalInfo.TerminalID, "Already Connected ...", (long)this, m_hSocket);
// 					break;
// 				}
// 				else //logon 성공
// 				{
// 					// 단말기 로그온 정상적으로 수락함
// 					message_output(m_TerminalInfo.TerminalID, "Terminal Logon OK", (long)this, m_hSocket);
// 
// 					if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(S) Success Logon Process", (long)this, m_hSocket);
// 
// 					CString strIP;
// 					strIP.Format("%d.%d.%d.%d", m_TerminalInfo.TerminalIP[3],m_TerminalInfo.TerminalIP[2],m_TerminalInfo.TerminalIP[1],m_TerminalInfo.TerminalIP[0]);
// 					// 단말기 IP 주소 저장
// 
// 					long d_Type = 0;
// 					long d_AuthType = 0;
// 					if(m_TerminalInfo.TerminalType.Type >= TERMINAL_TYPE_NORMAL && m_TerminalInfo.TerminalType.Type <= TERMINAL_TYPE_DUMMY)
// 						d_Type = m_TerminalInfo.TerminalType.Type;
// 					else
// 						d_Type = TERMINAL_TYPE_NORMAL;
// 					
// 					// Server --> Terminal 로 Ack
// 					
// 					if(ph.ExtraDataLen > 0)
// 					{
// 						if(ph.ExtraDataLen == sizeof(PK_TERMINAL_INFO_EX))
// 						{
// 							memcpy(&m_TerminalInfo.InfoEx, &buf[LEN_HEADER], sizeof(PK_TERMINAL_INFO_EX));
// 							memcpy(&d_AuthType, &m_TerminalInfo.InfoEx.AuthType, sizeof(m_TerminalInfo.InfoEx.AuthType));
// 							sprintf(szMacAddr, "%02x%02x%02x%02x%02x%02x", m_TerminalInfo.InfoEx.MacAddr[0], m_TerminalInfo.InfoEx.MacAddr[1], m_TerminalInfo.InfoEx.MacAddr[2], 
// 								m_TerminalInfo.InfoEx.MacAddr[3], m_TerminalInfo.InfoEx.MacAddr[4], m_TerminalInfo.InfoEx.MacAddr[5]);
// 						}
// 						else
// 						{
// 							// AC6000의 Trobleshoot data를 수시함.
// 							SaveTroubleshootLog(m_TerminalInfo.TerminalID, &buf[LEN_HEADER], ph.ExtraDataLen);
// 						}
// 						ph.ExtraDataLen = 0;
// 					}
// 
// 					CString strQuery;
// 					strQuery.Format("where L_ID=%d", ph.TerminalID);
// 					BYTE dwError = theApp.udbMain.dbRecordUpdate("tTerminal", 4, strQuery, 
// 						"C_IPAddr", COL_VCHAR, strIP.GetBuffer(0), strIP.GetLength(),
// 						"C_MacAddr", COL_CHAR, szMacAddr, SIZE_MAC_ADDR,
// 						"L_Type", COL_LONG, &d_Type, sizeof(LONG),
// 						"L_AuthType", COL_LONG, &d_AuthType, sizeof(LONG)); // 2013.4.22 이재우 추가
// 
// 					//20150731	hwang:단말기 인증수단 메모리에도 저장추가
// 					TERMINAL_INFO* pTerminal = m_pMain->m_pTerminal->Find(ph.TerminalID);
// 					if(pTerminal)
// 					{
// 						unsigned short at = (unsigned short) d_AuthType;
// 						memcpy(&pTerminal->AuthType , &at, sizeof(at));
// 					}
// 
// 					
// 					// Logon 시각 저장
// 					SYSTEMTIME	st;
// 					GetLocalTime(&st);
// 					sprintf(m_ConnectTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
// 
// 					// Client들에게 단말기 접속을 알린다.
// 					memcpy(&ph.Param1, m_TerminalInfo.TerminalIP, LEN_PARAM1);
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 
// 					//m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
// 					m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0); // 2013.06.07 이재우 수정, Client로 Extradata 전송하기위함
// 
// 
// 					TERMINAL_STATE	ts;
// 
// 					
// 
// 					if(m_TerminalInfo.TerminalType.Type == TERMINAL_TYPE_MCP040)
// 					{
// 						ts.state = m_curState.state = 0;
// 						ts.each.conn = m_curState.each.conn = 1;
// 						ts.each.door = m_curState.each.door = 2;
// 					}
// 					else
// 					{
// 						ts.state = m_curState.state;
// 						ts.each.conn = 1; // 연결
// 						ts.each.tlock = ph.Param3[0];
// 						ts.each.door = ph.Param3[1];
// 					}
// 					doorState = ts.each.door;
// 
// 					m_curState.state = ProcTerminalState(m_TerminalInfo.TerminalID, m_curState, ts);
// 					// 단말기에 로그온 결과를 전송한다.
// 					ph.Param2 = theApp.m_sc.PollTime;
// 					memset(ph.Param3, 0, 8);
// 					ph.Param3[0] = MAJOR_PROTOCOL_VER;
// 					ph.Param3[1] = MINOR_PROTOCOL_VER; // Protocol version이 3.1에서는 단말기 펌웨어 버전을 long string을 전송한다
// 					ph.Param3[7] = 0;
// 					if (theApp.m_sc.encryptedPacket)
// 					{
// 						ph.Param3[7] = 1;
// 					}
// 
// 					m_ConnectionStatus = STATUS_LOGON; // 단말기로 성공보낸뒤 처리 연결 인정 : by kks
// 
// 					memcpy(ph.ErrorCode, "0000", LEN_ERRORCODE);
// 					ph.ExtraDataLen = 0;
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 
// 
// 					// 펌웨어 버전 요청
// 					SendGetFirmwareVersion();
// 					// For People Count
// 					GetWorkingTimeWithTerminalID();
// 
// //					//모바일키 ServerKey를 단말기에 전송한다.
// //					SendMKeyServerKey(ph.TerminalID);
// 				}
// 				if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(E) Success Logon Process", (long)this, m_hSocket);
// 			}
// 			else //존재하지 않는 id로 logon
// 			{
// 				message_output(m_TerminalInfo.TerminalID, "Invalid Terminal ID", (long)this, m_hSocket);
// 				// Server --> Terminal 로 Ack
// 				ph.ExtraDataLen = 0;
// 				ChangeErrorCodeLongToChar(ERR_NOREG_TERMINAL, ph.ErrorCode);
// 				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 				ph.ExtraCheckSum = 0;
// 				m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 				// Server --> All Client 로 Broadcast
// 				memcpy(&ph.Param1, m_TerminalInfo.TerminalIP, LEN_PARAM1);
// 				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 				ph.ExtraCheckSum = 0;
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
// 				//m_RemoveFlag = 2;
// 				m_pMain->m_pTerminalPool->DeleteSocket(this);
// 				break;
// 			}
// 			if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "(E)Receive Terminal Logon...", (long)this, m_hSocket);
// 			break;
// 		}
// 		case CMD_NOTIFY_LOGOFF: // Terminal 접속 종료
// 		{
// 			if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "Receive Terminal LogOFF", (long)this, m_hSocket);
// 			m_ConnectionStatus = STATUS_LOGOFF;
// 			
// 			TERMINAL_STATE	ts;
// 			ts.state = m_curState.state;
// 			ts.each.conn = 0; // 단절
// 			m_curState.state = ProcTerminalState(m_TerminalInfo.TerminalID, m_curState, ts);
// 
// 		}	break;
// 		case CMD_SET_IBOX_INFO: // Get / Set IBox Info
// 		{
// 			break;
// 		}
// 		case CMD_SEND_TIMEREQUIRE: // Server의 현재시각 가져오기
// 		{
// 			TIME_INFO ti; memset(&ti, 0, sizeof(TIME_INFO));
// 			
// 			// 2011-03-22 타임존 정보가 등록되지 않은 단말기로 시간정보 안보내는 문제 있었음. 수정됨
// 			//if(m_pMain->GetNativeTime(ph.TerminalID, &ti) == TRUE) memcpy(ph.Param3, &ti, sizeof(TIME_INFO));
// 			
// 			TIME_ZONE_INFORMATION tziNative; memset(&tziNative, 0, sizeof(TIME_ZONE_INFORMATION));
// 			BOOL ret = m_pMain->GetNativeTime(ph.TerminalID, &ti, &tziNative);
// 			memcpy(ph.Param3, &ti, sizeof(TIME_INFO));
// 
// 			if(ret == TRUE)
// 			{
// 				ph.ExtraDataLen = sizeof(TIME_ZONE_INFORMATION);
// 				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&tziNative, ph.ExtraDataLen);
// 			}
// 			else
// 			{
// 				ph.ExtraDataLen = 0;
// 				ph.ExtraCheckSum = 0;
// 			}
// 
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 
// 			if(ret==TRUE) m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph, (BYTE*)&tziNative);
// 			else m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 			break;
// 		}
// 		case CMD_NOTIFY_STATUS: // Terminal 주기적인 상태 알림(상태변경시 주기와 상관없이 바로 전송옮)
// 		{	
// 			TERMINAL_STATE	ts;
// //			ACU_STATE		as;
// 			long			extlen = 0;
// 
// 
// 			m_TerminalInfo.TerminalStatus = ph.Param3[0];		// Door Lock Status
// 			m_TerminalInfo.DoorStatus = ph.Param3[1];			// Door Status
// 			m_TerminalInfo.CoverStatus = ph.Param3[2];			// Cover Status
// 			m_TerminalInfo.LockStatus = ph.Param3[3];			// Lock Status
// 			m_TerminalInfo.ExtSignal[0] = ph.Param3[4];			// ExtSignal 1 Status
// 			m_TerminalInfo.ExtSignal[1] = ph.Param3[5];			// ExtSignal 2 Status
// 			m_TerminalInfo.ExtSignal[2] = ph.Param3[6];			// ExtSignal 3 Status
// 
// 			extlen = ph.ExtraDataLen;
// 			ph.ExtraDataLen = 0;
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = 0;
// 		
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph); // pack #1.
// 			
// //			m_pMain->m_pTerminalPool->SendPacketToTerminalWithID(ph.TerminalID, ph);
// 			//m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
// 			//m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 
// 			// 단말기 및 출입문 상태 변경 체크 by kks
// 			ts.state = m_curState.state;
// 			ts.each.tlock = ph.Param3[0];
// 			ts.each.door = ph.Param3[1];
// 			ts.each.cover = ph.Param3[2];
// 			ts.each.dlock = ph.Param3[3];
// 			ts.each.dopt = ph.Param3[4];
// 	
// 
// 			if(m_TerminalInfo.TerminalType.Type == TERMINAL_TYPE_MCP040 && extlen == sizeof(ACU_STATUS)) 
// 			{
// 				// ACU(MCP-040) 상태
// 				ACU_STATUS status;
// 				memcpy(&status, &buf[LEN_HEADER], sizeof(ACU_STATUS));
// 				ProcACUState(ph.TerminalID, status);
// 				memcpy(&m_curACUStatus, &status, sizeof(ACU_STATUS));
// 				m_curState.state = ProcTerminalState(ph.TerminalID, m_curState, ts);
// 			}
// 			else if(m_TerminalInfo.TerminalType.Type != TERMINAL_TYPE_MCP040)
// 			{
// 				doorState = ts.each.door;
// 				if(doorState == 1) // 문열림
// 				{
// 					if(lastUID > 0) // 적용대기 passback 있음
// 					{
// 						TERMINAL_INFO* pTerminal = m_pMain->m_pTerminal->Find(m_TerminalInfo.TerminalID);
// 						if(pTerminal)
// 						{
// 							m_pMain->SavePassbackStatus(lastUID, pTerminal->AreaIn, lastTime);
// 						}
// 						lastUID = 0;
// 					}
// 				}
// 
// 				m_curState.state = ProcTerminalState(ph.TerminalID, m_curState, ts);
// 			}
// 
// 			//2007.05.30 added by jaewoo,lee
// 			if(m_LogReqInterval++ > MAX_GETLOG_DELAY) 
// 			{
// 				m_LogReqInterval = 0;
// 
// 				if(m_LogReqCount < 3)
// 				{
// 					m_LogReqCount++;
// 					m_pMain->AddLogReqObject(m_TerminalInfo.TerminalID, m_hSocket);
// 				}
// 				else
// 				{
// 					if(m_LogReqCount++ > 30) 
// 						m_LogReqCount = 2;
// 				}
// 
// 			}	
// 		}	break;
// 		case CMD_NOTIFY_SENSING_DEVICE: // 외부 센서 감지
// 		{
// 			TERMINAL_STATE	ts;
// 			ts.state = m_curState.state;
// 			switch(ph.Param3[0])
// 			{
// 				case 0: ts.each.extnal1 = ph.Param3[1]; break;
// 				case 1: ts.each.extnal2 = ph.Param3[1]; break;
// 				case 2: ts.each.extnal3 = ph.Param3[1]; break;
// 				case 3: ts.each.extnal4 = ph.Param3[1]; break;
// 			}
// 			m_curState.state = ProcTerminalState(m_TerminalInfo.TerminalID, m_curState, ts);
// 
// 			if(ph.ClientID == 0)
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 			else
// 				m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 		}	break;
// 
// 		case CMD_NOTIFY_EMERGENCY: // 긴급 상황 감지(Fire, Panic, Crisis)
// 		{
// 
// 			TERMINAL_STATE	ts;
// 			CString		strEventTime;
// 			ts.state = m_curState.state;
// 
// 			switch(ph.Param3[0])
// 			{
// 				case 0x01: ts.each.fire = ph.Param3[1]; break;
// 				case 0x02: ts.each.panic = ph.Param3[1]; break;
// 				case 0x03: ts.each.crisis = ph.Param3[1]; break;
// 				case 0x05:	ts.each.tailgate = ph.Param3[1]; break;
// 				case 0x04: 
// 				{
// 					for(int i = 0; i < MAX_ZONE_PER_TERMINAL; i++) 
// 					{
// 						if(m_CounterID[i] == ph.Param1 || m_CounterID[i] == 0) 
// 						{
// 							m_CounterID[i] = ph.Param1;break;
// 						}
// 					}
// 					if(m_CounterID[0] == ph.Param1)	ts.each.counter1 = ph.Param3[1]; 
// 					else if(m_CounterID[1] == ph.Param1)	ts.each.counter2 = ph.Param3[1]; 
// 					else if(m_CounterID[2] == ph.Param1)	ts.each.counter3 = ph.Param3[1]; 
// 					else if(m_CounterID[3] == ph.Param1)	ts.each.counter4 = ph.Param3[1]; 
// 					break;	// 피플카운트 센서 상태
// 				}
// 				case 0x06: // Duress Finger
// 					ts.each.duress = 1;
// 					break;
// 				case 0x10: // ACU(MCP-040) 알람 이벤트
// 				{
// 					// Real-Time Alarm Event
// 					ProcACUAlarm(ph.TerminalID, (LPCSTR)&buf[LEN_HEADER], ph.ExtraDataLen, 0);
// 					break;
// 				}
// 			}
// 
// 			if(ph.Param3[0] != 0x10) // ACU 알람은 처리하지 않는다.
// 				m_curState.state = ProcTerminalState(m_TerminalInfo.TerminalID, m_curState, ts, ph.Param1);
// 
// 			/*
// 			if(ph.ClientID == 0)
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 			else
// 				m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			*/
// 
// 			ph.ExtraDataLen = 0;
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = 0;
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph); // pack #1.
// 
// 			m_curState.each.duress = 0;
// 			//m_pMain->m_pTerminalPool->SendPacketToTerminalWithID(ph.TerminalID, ph);
// 
// 		}	break;
// 
// 		case CMD_REQUEST_AUTH_METHOD: // 서버로의 인증 수단 요청(0x1B)
// 		{
// 			// 1x1B
// 			MATCH_INFO		mi;	memset(&mi, 0, sizeof(MATCH_INFO));
// 			USER_DATA*		pUserData = NULL;
// 
// 			mi.UserID = ph.Param1;
// 			mi.TerminalID	= m_TerminalInfo.TerminalID;
// 			mi.bMode= ph.Param3[3];
// 			mi.PassbackLevel = ph.Param3[4];
// 			mi.MatchedResult.Result = RESULT_INVALID_USER;
// 			//mi.IsPicture = ph.Param3[5];
// 			mi.Device = ph.Param3[5];
// 			mi.MatchedResult.UserID = -1;
// 			mi.IsSaveLog = ph.Param3[6];
// 			mi.DoorID = ph.Param3[7] > 0 ? ph.Param3[7] - 1: 0; // 2015.11.10 이재우
// 
// 			long KeyType = ph.Param3[2]; // 0=UserID, 1=Card, 2=UniqueID
// 			BOOL IsLastAuth = FALSE;
// 		
// 			//모바일키 관련 변수
// 			byte byUUID[SIZE_UUID];		memset(&byUUID, 0x00, sizeof(byUUID));
// 			char sPhoneNo[SIZE_MOBILEPHONE + 1] = {0,};
// 
// 			memcpy(&mi.TerminalType, &m_TerminalInfo.TerminalType, sizeof(TERMINAL_TYPE));
// 
// 			// MCP040 인경우 Reader별 Passback 정보를 가져온다.
// 			if(mi.TerminalType.Type == TERMINAL_TYPE_MCP040)
// 			{
// 				mi.ACUReaderID = mi.Device - 2;
// 			}
// 
// 			if(KeyType == 1)
// 			{
// 				// Input RFID	// RFID 입력인 경우 RFID 등록 사용자를 찾아 인증 후 그 결과를 단말기로 전송한다.
// 				mi.bMatchingType = MATCHING_TYPE_CARD;
// 				memcpy(mi.RFID, &buf[LEN_HEADER], ph.ExtraDataLen);
// 				mi.RFIDLen = ph.ExtraDataLen;
// 				pUserData = (USER_DATA*)m_pMain->FindUserWithRFID(mi.RFID, mi.RFIDLen);
// 				if(pUserData)
// 				{
// 					mi.MatchedResult.UserID = pUserData->UserInfo.UserID;
// 					mi.Property = pUserData->UserInfo.Property;					
// 					mi.PropertyEx = pUserData->UserInfo.PropertyEx;	//20150727
// 					mi.IsVisitor = m_pMain->IsVisitor(mi.MatchedResult.UserID);
// 					memcpy(mi.MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
// 					memcpy(mi.MatchedResult.UniqueID, pUserData->UserInfo.UniqueID, SIZE_UNIQUEID);
// 					mi.MatchedResult.Result = RESULT_MATCHING_FAIL;
// 
// 					if(IsValidAuthType(&mi))
// 					{
// 						if(m_pMain->CompareRFID(mi.RFID) == ERR_NONE)
// 						{
// 							if(m_pMain->CheckBlackList(pUserData) == TRUE)
// 								mi.MatchedResult.Result = RESULT_BLACK_LIST;
// 							else
// 								mi.MatchedResult.Result = RESULT_AUTHORIZED; // 매칭 성공
// 							memcpy(mi.MatchedResult.RFID, mi.RFID, SIZE_CARDNUM);
// 
// 							if(mi.MatchedResult.Result == RESULT_AUTHORIZED)
// 								mi.MatchedResult.Result = ChangeCodeErrorToResult(m_pMain->CheckAccessPermission(&mi));
// 						}
// 					}
// 				}
// 				else
// 				{
// 					if(mi.UserID > 0)  mi.MatchedResult.UserID = mi.UserID; // 단말기에서 보낸 ID( by kks)
// 					else mi.MatchedResult.UserID = -1;
// 				}
// 				IsLastAuth = IsLastAuthentication(&mi);
// 			}
// 			else if(KeyType == 3)	//모바일키 체크
// 			{
// 				if(theApp.m_bDebugMessage)	message_output("0x1B MobileKey Server Authentication Start~~~~\n");
// 				mi.MatchedResult.Result = RESULT_MATCHING_FAIL;
// 
// 				PK_NO_MODE_MKEY_INFO nomode_mkey_info;
// 				memset(&nomode_mkey_info, 0x00, sizeof(PK_NO_MODE_MKEY_INFO));
// 
// 				mi.bMatchingType = MATCHING_TYPE_MOBILEKEY;
// 				memcpy(&nomode_mkey_info, &buf[LEN_HEADER], ph.ExtraDataLen);
// 
// // 				char tmpUUID[SIZE_UUID + 1] = {0,};
// // 				memcpy(&tmpUUID, &nomode_mkey_info.uuid, sizeof(nomode_mkey_info.uuid));				
// 
// 				memcpy(&byUUID, &nomode_mkey_info.uuid, sizeof(nomode_mkey_info.uuid));
// 				memcpy(&sPhoneNo, &nomode_mkey_info.realInfo.phone_num, sizeof(nomode_mkey_info.realInfo.phone_num));
// 
// 				pUserData = (USER_DATA*)m_pMain->FindUserWithUUID(byUUID);
// 
// 				if(pUserData)
// 				{
// 					mi.MatchedResult.UserID = pUserData->UserInfo.UserID;
// 					mi.Property = pUserData->UserInfo.Property;					
// 					mi.PropertyEx = pUserData->UserInfo.PropertyEx;	
// 					mi.IsVisitor = m_pMain->IsVisitor(mi.MatchedResult.UserID);
// 					memcpy(mi.MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
// 					memcpy(mi.MatchedResult.UniqueID, pUserData->UserInfo.UniqueID, SIZE_UNIQUEID);
// 					mi.MatchedResult.Result = RESULT_MATCHING_FAIL;
// 					
// 					if(IsValidAuthType(&mi))   
// 					{
// 						//발급차수 비교
// 						if(pUserData->UserInfo.ImkeyInfo.IssueCount > nomode_mkey_info.issuecount)
// 						{						
// 							mi.MatchedResult.Result = RESULT_ISSUECOUNT;	//발급차수 낮음
// 						}
// 						else
// 						{
// 							mi.MatchedResult.Result = m_pMain->CompareMobileKey(&mi, nomode_mkey_info);
// 							if(mi.MatchedResult.Result == RESULT_AUTHORIZED)
// 							{							
// 								if(pUserData->UserInfo.ImkeyInfo.IssueCount < nomode_mkey_info.issuecount)	//가지고있는 사용자의 발급차수보다 인증요청 발급차수가 더 크다면 : 갱신처리
// 								{
// 									pUserData->UserInfo.ImkeyInfo.IssueCount = nomode_mkey_info.issuecount;
// 									m_pMain->m_pUser->UpdateIssueCount(pUserData->UserInfo.UserID, pUserData->UserInfo.ImkeyInfo.IssueCount);
// 								}
// 
// 								mi.MatchedResult.Result = ChangeCodeErrorToResult(m_pMain->CheckAccessPermission(&mi));	//20151118 권한 체크 추가
// 							}
// 						}
// 					}					
// 				}
// 				else
// 				{
// 					if(mi.UserID > 0)  mi.MatchedResult.UserID = mi.UserID; 
// 					else mi.MatchedResult.UserID = -1;
// 				}				
// 			}
// 			else 
// 			{
// 				// 1:1 지문 또는 비밀번호 인증
// 				if(KeyType == 2)
// 				{
// 					// Input UniqueID : UniqueID로 UserID를 구한다.
// 					char szUniqueID[20]={0,};
// 					memcpy(szUniqueID, &buf[LEN_HEADER], ph.ExtraDataLen);
// 					USER_DATA* pUserData = m_pMain->m_pUser->GetUserWithUnique(szUniqueID);
// 					if(pUserData)
// 						mi.MatchedResult.UserID = pUserData->UserInfo.UserID;
// 					else
// 						mi.MatchedResult.UserID = -1;
// 				}
// 				else
// 				{
// 					// Input UserID
// 					mi.MatchedResult.UserID = mi.UserID;
// 				}
// 
// 				mi.bMatchingType = MATCHING_TYPE_INVALID; // Input UserID or UniqueID 때문임.
// 				// UserID is key
// 				pUserData = (USER_DATA*)m_pMain->FindUserWithUID(mi.MatchedResult.UserID);
// 				if(pUserData)
// 				{
// 					mi.MatchedResult.UserID = pUserData->UserInfo.UserID;//mi.UserID = pUserData->UserInfo.UserID;
// 					mi.Property = pUserData->UserInfo.Property;
// 					mi.PropertyEx = pUserData->UserInfo.PropertyEx;	//20150727
// 					mi.IsVisitor = m_pMain->IsVisitor(mi.UserID);
// 					memcpy(mi.MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
// 					memcpy(mi.MatchedResult.UniqueID, pUserData->UserInfo.UniqueID, SIZE_UNIQUEID);
// 					
// 					/*
// 					// AuthType 유효성 검사
// 					if(IsValidAuthTypeWithTimezone(&mi, pUserData) && IsValidAuthType(&mi))
// 						mi.MatchedResult.Result = RESULT_AUTHORIZED;
// 					else
// 						mi.MatchedResult.Result = RESULT_MATCHING_FAIL;
// 					*/
// 					if(IsValidAuthType(&mi))
// 						mi.MatchedResult.Result = RESULT_AUTHORIZED;
// 					else
// 						mi.MatchedResult.Result = RESULT_MATCHING_FAIL;
// 
// 					// 출입권한 체크 : changed by jwlee, 2010-12-08 v2.2.1
// 					if(mi.MatchedResult.Result == RESULT_AUTHORIZED)
// 						mi.MatchedResult.Result = ChangeCodeErrorToResult(m_pMain->CheckAccessPermission(&mi));
// 
// 				}
// 				else
// 				{
// 					IsLastAuth = TRUE;
// 					mi.MatchedResult.Result = RESULT_INVALID_USER;
// 				}
// 			}
// 			
// 			// 이중인증 방지 체크(최종 인증 결과에만 적용)
// 			if(IsLastAuth && mi.MatchedResult.Result == RESULT_AUTHORIZED && mi.MatchedResult.UserID > 0 && theApp.m_sc.blockingTime > 0)
// 			{
// 				TIME_INFO ti; memset(&ti, 0, sizeof(TIME_INFO));
// 				m_pMain->GetNativeTime(m_TerminalInfo.TerminalID, &ti);
// 				if(!IsOverBlockingTime(mi.MatchedResult.UserID, ti))
// 				{
// 					mi.MatchedResult.Result = RESULT_DUPLICATED_AUTHENTICATION; //이중인증
// 				}
// 			}
// 
// 			// 오직 카드 인증 이거나 인증 실패시에는 인증 로그를 기록한다.
// 			/*
// 			SYSTEMTIME	time;
// 			GetLocalTime(&time);
// 			char szTime[20]; ZeroMemory(szTime, sizeof szTime);
// 			wsprintf(szTime, "%04d%02d%02d%02d%02d%02d", time.wYear, time.wMonth, time.wDay, time.wHour, time.wMinute, time.wSecond);
// 			*/
// 
// 			PK_LOG_DATA_30	LogData30;
// 			memset(&LogData30, 0, sizeof PK_LOG_DATA_30);
// 			LogData30.MatchingType = mi.bMatchingType;
// 			LogData30.Mode = mi.bMode;
// 			LogData30.Device = ph.Param3[5]; // 장비 0:Main, 1:Dummy, 2~11:MCP040 Reader ID (2씩 빼준다)
// 			memcpy(LogData30.RFID, mi.RFID, SIZE_CARDNUM);
// 			m_pMain->GetNativeTime(m_TerminalInfo.TerminalID, &LogData30.TimeInfo);
// 			LogData30.TimeInfo.dummy = 0xff;
// 			LogData30.Result = mi.MatchedResult.Result;
// 
// 			if(KeyType == 3)	//모바일키라면 카드번호 위치에 UUID를 저장,   그 뒤에 카드번호를 저장
// 			{
// 				memcpy(&LogData30.RFID, &byUUID, 16);
// 				memcpy(&LogData30.MatchedTime, &sPhoneNo, 12);
// 			}
// 
// 			/*
// 			LogData30.TimeInfo.year = time.wYear;
// 			LogData30.TimeInfo.mon = time.wMonth;
// 			LogData30.TimeInfo.day = time.wDay;
// 			LogData30.TimeInfo.hour = time.wHour;
// 			LogData30.TimeInfo.min = time.wMinute;
// 			LogData30.TimeInfo.sec = time.wSecond;
// 			LogData30.TimeInfo.dummy = 0xff;
// 			*/
// 			LogData30.UserID = mi.MatchedResult.UserID;
// 
// 			// 로그저장여부 체크
// 			if(IsLastAuth == TRUE || (mi.MatchedResult.Result != RESULT_AUTHORIZED && mi.MatchedResult.Result != RESULT_SOFTPASSBACK))
// 			{
// 			
// 				TERMINAL_INFO *pTerminal = m_pMain->m_pTerminal->Find(m_TerminalInfo.TerminalID);
// 				if(pTerminal->fnMeal) 
// 				{
// 
// 					long nResult = m_pMain->IsValidMeal(mi.MatchedResult.UserID, NULL, NULL, &mi.nMealType, mi.MatchedResult.Result);
// 
// 					mi.IsMealMode = TRUE;
// //					if(LogData30.Result != RESULT_INVALID_USER || nResult != RESULT_FAIL_NOT_EXISTS_MEALCODE)
// //					{
// 						LogData30.Result = nResult;
// 						mi.MatchedResult.Result = nResult;
// //					}
// 					LogData30.TimeInfo.dummy = mi.nMealType;
// 
// 				}
// 				// 모든 클라이언트로 인증 결과 전송
// 				m_pMain->SendMatchedResult(&LogData30, &mi);
// 
// 
// 				BOOL bPassback = FALSE;
// 				ACU_PASSBACK* pacuPassback = NULL;
// 				if(m_TerminalInfo.TerminalType.Type == TERMINAL_TYPE_MCP040)
// 				{
// 					bPassback = m_pMain->UseAntipassbackForACU(mi.TerminalID, mi.ACUReaderID, &mi.acuPassback);
// 					pacuPassback = &mi.acuPassback;
// 				}
// 				else
// 				{
// 					bPassback = m_pMain->UseAntipassback(mi.TerminalID, mi.PassbackLevel);
// 				}
// 				if(bPassback)
// 				{
// 					// 안티패스백 사용시 구역 저장
// 					if(LogData30.Result == ERR_NONE)
// 					{
// 						char logTime[SIZE_DATETIME+1];
// 						sprintf(logTime, "%04d%02d%02d%02d%02d%02d", 
// 							LogData30.TimeInfo.year,LogData30.TimeInfo.mon,LogData30.TimeInfo.day,
// 							LogData30.TimeInfo.hour,LogData30.TimeInfo.min,LogData30.TimeInfo.sec);
// 						m_pMain->ChangeAnitpassbackStatus(LogData30.UserID, m_TerminalInfo.TerminalID, this, logTime, pacuPassback);
// 					}
// 				}
// 				LOG_PROPERTY	lp;
// 				lp.creator = '0'; // 서버인증
// 				lp.savetype = '0'; // 실시간저장
// 				lp.viatemp = '0'; // UNIS_Temp 안거침
// 				lp.actadmin = '0'; // 관리자 개입없음
// 
// 
// 				// 서버 카드 인증 결과 저장
// 				if(mi.IsSaveLog == 0) // 이경우 단말기는 0x13으로 별도 인증 기록 전송함.
// 				{
// 					if(m_pMain->SaveTerminalAccessLog(mi.TerminalID, (BYTE*)&LogData30, 1, JOB_PROC_INSERT, mi.IsPicture, lp, this) != 1)
// 					{
// 						if(mi.MatchedResult.Result == 0) mi.MatchedResult.Result = ERR_DB_ACCESS;
// 					}
// 				}
// 
// 				//m_pMain->DBInsertEnter();
// 				//DBInsertEnter(ctime, mi.gid, mi.UserID, mi.uname, mi.idno, mi.grpid, mi.who, mi.mode, mi.matchingtype, mi.MatchedResult ? '1' : '0');
// 
// 			}
// 			
// 			ph.Command = 0x1B;
// 			ph.Param1 = mi.MatchedResult.UserID;			
// 
// 			if(mi.PropertyEx.mobilekey)	//모바일키의 인증수단의 경우 리턴값을 정의한 대로 여러개 둔다.
// 			{
// 				ph.Param3[0] = mi.MatchedResult.Result;
// 			}
// 			else
// 			{
// 				ph.Param3[0] = mi.MatchedResult.Result ? 1 : 0;
// 			}
// 			
// 			ph.Param3[1] = ConvertUserPropertyToAuthValue(mi.Property);
// 			ph.Param3[2] = ConvertUserPropertyExToAuthValue(mi.PropertyEx);	//20150727
// 			ChangeErrorCodeLongToChar(ChangeCodeResultToError(mi.MatchedResult.Result), ph.ErrorCode);
// 			ph.ExtraDataLen = sizeof(TIME_INFO);
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&LogData30.TimeInfo, ph.ExtraDataLen);
// 
// 			// Server --> Terminal 로 Ack
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph, (BYTE*)&LogData30.TimeInfo);
// 			break;
// 		}
// 		case CMD_REQUEST_SERVER_AUTH: // 서버로의 인증 요청 
// 		{
// 			MATCH_INFO * mi;
// 
// 			mi = (MATCH_INFO*) malloc(sizeof(MATCH_INFO));
// 			memset(mi, 0, sizeof(MATCH_INFO));
// 
// 			mi->dwRequest = GetTickCount();
// 
// 			mi->pTerminalSocket	= this;
// 			mi->UserID			= ph.Param1;
// 			mi->TerminalID		= m_TerminalInfo.TerminalID;
// 			mi->dwInputUserIDLen	= ph.Param2;
// 			mi->bMode			= ph.Param3[0];
// 			mi->bMatchingType	= ph.Param3[1];
// 			mi->IsSaveLog = ph.Param3[2];
// 			mi->SecuLevel.identify	= ph.Param3[3] >> 4;
// 			mi->SecuLevel.verify	= ph.Param3[3] & 15;
// 			mi->DoorID = ph.Param3[4] > 0 ? ph.Param3[4]-1: 0; // 2015.11.10 이재우
// 			mi->PassbackLevel			= ph.Param3[6];
// 			mi->MatchedResult.UserID = mi->UserID;
// 			
// 			//mi->MatchedResult.UserID = -1; v1.3.7에서 1:1 서버 인증시 Invalid User 나오는 문제의 원인.
// 			AUTH_INFO ai; memset(&ai, 0, sizeof(AUTH_INFO));
// 			memcpy(&ai, &buf[LEN_HEADER], ph.ExtraDataLen);
// 			//mi->pSample = (BYTE *)malloc(ai.AuthDataLength);
// 			memset(mi->AuthData, 0, ai.AuthDataLength);
// 			mi->AuthDataLength = ai.AuthDataLength;
// 			
// 			//20150209 : hwang: 스마트폰 좌표
// 			memcpy(&mi->fLatitude, &ai.Reserved[0], 4);
// 			memcpy(&mi->fLongitude, &ai.Reserved[4], 4);
// 
// 
// 			if(ph.Param3[7] == 1)
// 			{
// 				USER_DATA* pUserData = m_pMain->m_pUser->GetUserWithUnique(ai.szUniqueID);
// 				if(pUserData)
// 				{
// 					mi->UserID = pUserData->UserInfo.UserID;
// 					memcpy(&mi->Property, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
// 					memcpy(&mi->PropertyEx, &pUserData->UserInfo.PropertyEx, sizeof(USER_PROPERTY_EX));	//20150804: hwang
// 				}
// 			}
// 			else
// 			{
// 				// 2013.12.07 else절에 다음 코드가 빠져있어 서버 인증시 ID를 입력한 경우 로그가 생성 되지 않음. 이재우
// 				USER_DATA* pUserData = m_pMain->m_pUser->GetUserWithID(mi->UserID);
// 				if(pUserData)
// 				{
// 					memcpy(&mi->Property, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
// 					memcpy(&mi->PropertyEx, &pUserData->UserInfo.PropertyEx, sizeof(USER_PROPERTY_EX)); //20150804: hwang
// 				}
// 			}
// 			memcpy(mi->AuthData, ai.AuthData, ai.AuthDataLength);
// 			mi->Device = ai.DeviceType;
// #ifdef _DEBUG
// 
// 			//FILE* fp = fopen("d:\\Inpurt.min", "wb");
// 			//if(fp) fwrite(ai.AuthData, 1, ai.AuthDataLength,fp); fclose(fp);
// #endif
// 			mi->bProgress = 0;
// 			mi->IsVisitor = m_pMain->IsVisitor(mi->UserID);
// 			mi->bMultiVerify = ph.Param3[5];
// 
// 			TERMINAL_INFO *pTerminal = m_pMain->m_pTerminal->Find(m_TerminalInfo.TerminalID);
// 			if(pTerminal!=NULL && pTerminal->fnMeal)
// 			{
// 				mi->IsMealMode = TRUE;
// 			}
// 			else
// 			{
// 				mi->IsMealMode = FALSE;
// 			}
// 
// 			g_AuthList.AddTail(mi);
// 			SetEvent(m_pMain->m_hAuthEvent);
// 			break;
// 		}
// 
// 		case CMD_NOTIFY_CERTIFIED_RESULT_2: // 서버로의 실시간 인증결과 알림
// 		{
// 			char szName[SIZE_NAME+1] ={0,};
// 			long PassbackLevel = ph.Param3[4];			
// 			PK_LOG_DATA_30	LogData30;
// 			PK_PEOPLECOUNT_LOG_DATA ppLog;
// 			memcpy(&LogData30, &buf[LEN_HEADER], sizeof PK_LOG_DATA_30);
// 
// 			memcpy(&ppLog, &buf[LEN_HEADER+sizeof PK_LOG_DATA_30], sizeof PK_PEOPLECOUNT_LOG_DATA);
// 			BOOL IsPicture = ph.Param3[3];
// 
// 			// 테일게이트 검사 2012-03-27 kyc
// 			if(LogData30.MatchingType==0xA1) // 테일게이트 업데이트
// 			{			
// 				DWORD   retVal;					
// 				char d_Date[9]={0,};
// 				char d_Time[7]={0,};
// 				char szQuery[1024];
// 
// 				sprintf(szQuery, "where L_ID=%d",LogData30.JobCode);
// 				retVal = theApp.udbMain.dbRecordUpdate("tTerminal", 1, szQuery,
// 					"L_VTerminalID", COL_LONG, &ph.TerminalID, sizeof(LONG));	
// 				if(retVal == RSP_OK)
// 				{
// 					// 성공 
// 				}
// 
// 				sprintf(d_Date, "%04d%02d%02d", LogData30.TimeInfo.year, LogData30.TimeInfo.mon, LogData30.TimeInfo.day);
// 				sprintf(d_Time, "%02d%02d%02d", LogData30.TimeInfo.hour, LogData30.TimeInfo.min, LogData30.TimeInfo.sec);
// 				
// 				sprintf(szQuery, "where C_Date = '%s' and C_Time = '%s' and L_TID = %d", d_Date, d_Time, LogData30.Zone/*TerminalID*/);
// 				retVal = theApp.udbMain.dbRecordUpdate("tEnter", 1, szQuery,
// 					"L_OverCount", COL_LONG, &LogData30.InCount, sizeof(LONG));	
// 
// 				if(retVal == RSP_OK)
// 				{
// 					LOG_PROPERTY	lp;
// 					lp.creator = '1'; // 단말인증
// 					lp.savetype = '0'; // 실시간저장
// 					lp.viatemp = '0'; // UNIS_Temp 안거침
// 					lp.actadmin = '0'; // 관리자 개입없음
// 
// 					ph.ExtraDataLen = 0;
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&buf[LEN_HEADER], ph.ExtraDataLen);
// 					
// 					//m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 				
// // 					BYTE		Data[4069]={0,};
// // 					memcpy(&Data[BLOCKHEADSIZE], &buf, BLOCKHEADSIZE);
// // 					LogData30.Reserved2[0]=0xA1;
// // 					memcpy(&Data[BLOCKHEADSIZE+sizeof(LogData30)], &LogData30, sizeof(PK_LOG_DATA_30));
// 
// 					m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 				}
// 				else //(retVal != RSP_OK)
// 				{
// 					message_output("fail update tEnter");
// 					//bResult = false;
// 				}
// 				break;
// 			}
// 
// 			if(LogData30.MatchingType == 0xFF)
// 			{
// 				// People Count
// 				//UpdatePeopleCount(LogData30.Zone, LogData30.InTotalCount, LogData30.OutTotalCount);
// 
// 				if(ph.Param3[0] == 0xA0) // hotzone create 2012-04-05 by kyc
// 				{
// 
// 				}
// 				else
// 				{
// 					UpdatePeopleCount(&LogData30);
// 				}
// 
// 				if(ph.Param3[0] == 0) 
// 				{
// 					// Modified by jwlee 28 February, 2011
// 					// ph.Param3[0] == 1인경우는 실시간 차트에만 적용하며, 저장은 하지 않는다.
// 					// 저장 레코드의 양을 줄이이기 위해 단말기는 레코드 생성단위(분)로 레코드를 생성하여 저장한다.
// 					m_pMain->SavePeopleCountLog(m_TerminalInfo.TerminalID, &LogData30);
// 				}
// 
// 
// 				// Send Ack
// 				ph.ExtraDataLen = 0;
// 				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 				ph.ExtraCheckSum = 0;
// 				ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&buf[LEN_HEADER], ph.ExtraDataLen);
// 				m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 				// Send All Clients
// 				PACKET_HEADER	Header; memset(&Header, 0, sizeof(PACKET_HEADER));
// 				Header.Start = START_MARK;
// 				Header.Command = 0x14;
// 				Header.TerminalID = m_TerminalInfo.TerminalID;
// 				memcpy(Header.ErrorCode, "0000", LEN_ERRORCODE);
// 				Header.ExtraDataLen = sizeof(PEOPLE_COUNT);
// 				Header.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&Header);
// 				Header.ExtraCheckSum = 0;
// 				Header.ExtraCheckSum += GetExtraCheckSum((BYTE*)&m_PeopleCount, Header.ExtraDataLen);
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)&Header, LEN_HEADER, 0);
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)&m_PeopleCount, sizeof(PEOPLE_COUNT), 0);
// 				break;
// 			}
// 
// 			if(ph.Param3[5] == 0x01)
// 			{
// 				// 이미지만 저장함. 서버 인증에 따른 이미지 추가 전송을 구분한다.
// 				if(IsPicture == TRUE)
// 				{					
// 					m_pMain->WritePictureProc(m_TerminalInfo.TerminalID, &buf[LEN_HEADER]);
// 					memcpy(ph.ErrorCode, "0000", LEN_ERRORCODE);
// 				}
// 			}
// 			else
// 			{
// 				
// 				BOOL bPassback = FALSE;
// 				ACU_PASSBACK acuPassback; memset(&acuPassback, 0, sizeof ACU_PASSBACK);
// 				ACU_PASSBACK* pacuPassback = NULL;
// 				if(m_TerminalInfo.TerminalType.Type == TERMINAL_TYPE_MCP040)
// 				{
// 					// MCP040
// 					
// 					UINT ReaderID = LogData30.Device - 2;
// 					m_pMain->GetACUPassbackWithReaderID(ph.TerminalID, ReaderID, &acuPassback);
// 					bPassback = m_pMain->UseAntipassbackForACU(ph.TerminalID, ReaderID, &acuPassback);
// 					pacuPassback = &acuPassback;
// 					
// 				}
// 				else
// 				{
// 					bPassback = m_pMain->UseAntipassback(ph.TerminalID, PassbackLevel);
// 				}
// 
// 				if(bPassback == TRUE)
// 				{
// 					if(LogData30.Result == ERR_NONE)
// 					{
// 						char logTime[SIZE_DATETIME+1];
// 						sprintf(logTime, "%04d%02d%02d%02d%02d%02d", 
// 							LogData30.TimeInfo.year,LogData30.TimeInfo.mon,LogData30.TimeInfo.day,
// 							LogData30.TimeInfo.hour,LogData30.TimeInfo.min,LogData30.TimeInfo.sec);
// 						// MCP040인경우 ReaderID 가 필요하다.
// 						m_pMain->ChangeAnitpassbackStatus(LogData30.UserID, ph.TerminalID, this, logTime, pacuPassback);
// 					}
// 				}
// 
// 				LOG_PROPERTY	lp;
// 				lp.creator = '1'; // 단말인증
// 				lp.savetype = '0'; // 실시간저장
// 				lp.viatemp = '0'; // UNIS_Temp 안거침
// 				lp.actadmin = '0'; // 관리자 개입없음
// 
// //				LogData30.Device = 7; memcpy(&buf[LEN_HEADER], &LogData30, sizeof(LogData30));
// 				// 단말기 인증 결과 저장
// 				if(m_pMain->SaveTerminalAccessLog(ph.TerminalID, &buf[LEN_HEADER], 1, JOB_PROC_INSERT, IsPicture, lp, this) == 1)
// 					memcpy(ph.ErrorCode, "0000", LEN_ERRORCODE);
// 				else
// 					ChangeErrorCodeLongToChar(ERR_DB_ACCESS, ph.ErrorCode);
// 
// 			}
// 			ph.ExtraDataLen = 0;
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = 0;
// 			ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&buf[LEN_HEADER], ph.ExtraDataLen);
// 			
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 			m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 
// 			if(ph.Param3[5] == 0x01) break; // 사진만 전송
// 			
// 			// 공지 사항 전송
// 			USER_DATA* pUserData = m_pMain->m_pUser->GetUserWithID(LogData30.UserID);
// 			if(pUserData)
// 			{
// 				int isMessage;
// 				long tid = ph.TerminalID;
// 				isMessage = pUserData->UserInfo.IsMessage;
// 
// 				//if(LogData30.Result == 0x00 && isMessage)
// 				if(isMessage == TRUE && LogData30.UserID != -1) // 2013.07.18 이재우 수정
// 				{
// 					PRIVATE_NOTICE_MESSAGE Private; memset(&Private, 0, sizeof(PRIVATE_NOTICE_MESSAGE));
// 					Private.Length = sizeof(PRIVATE_NOTICE_MESSAGE);
// 					Private.DisplayTime = 10;
// 					memcpy(Private.Message, pUserData->UserInfo.Message, SIZE_PRIVATE_MESSAGE);
// 
// 					PACKET_HEADER ph;
// 					memset(&ph, 0, sizeof(PACKET_HEADER));
// 					ph.Start = START_MARK;
// 					ph.Command = CMD_SEND_PRIVATE_NOTICE;
// 					ph.ClientID = 0;
// 					ph.TerminalID = tid;
// 					memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 					ph.ExtraDataLen = pUserData->UserInfo.IsMessage ? sizeof(PRIVATE_NOTICE_MESSAGE) : 0;
//  					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&Private, ph.ExtraDataLen);
// 					m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph, (BYTE*)&Private);
// 				}
// 			}	
// 			SendGetCapturedFingerprintImage(&LogData30);
// 			SendGetCapturedFingerprintImage_Debug(&LogData30);
// 			break;
// 		}
// 		case CMD_SEND_TERMINAL_CONFIG_CHANGE: // Terminal 시스템 변경에 대한 통보
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = 0;
// 			ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&buf[LEN_HEADER], ph.ExtraDataLen);
// 			m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 			break;
// 		case CMD_TERMINAL_LOCK_CONTROL: // 단말을 Lock 상태 제어하기
// 		case CMD_SEND_CONFIG: // Terminal 시스템 정보 얻기 
// 		case CMD_SEND_CONFIG_EX: // Terminal 시스템 정보 변경 
// 		{
// 			ph.Param2 = m_TerminalInfo.ModelNo;
// 			memcpy(buf, &ph, sizeof(PACKET_HEADER));
// 		}
// 		case CMD_SEND_TIMESET: // Terminal 시각 설정
// 			m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			break;
// 		case CMD_SEND_OPENDOOR: // 강제 Door Open
// 		{
// 			// 단말기 및 출입문 상태 변경 체크 by kks
// 			TERMINAL_STATE	ts;
// 
// 			ts.state = m_curState.state;
// 			ts.each.tlock = ph.Param3[0];
// 			ts.each.door = ph.Param3[1];
// 			ts.each.cover = ph.Param3[2];
// 			ts.each.dlock = ph.Param3[3];
// 
// 			doorState = ts.each.door;
// 
// 			m_curState.state = ProcTerminalState(ph.TerminalID, m_curState, ts);
// 			m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 		}	break;
// 		case CMD_NOTIFY_ACCESSLOG2: // 출입 로그 정보 얻기
// 		{
// 			//2007.05.30 added by jaewoo,lee
// 			m_LogReqInterval = 0;
// 			
// 			if(ph.ClientID == 0)
// 			{
// 				// 자동 업로드
// 				if(m_pMain->m_dwManualUpload == 0)
// 					ParsingReceiveLogData((BYTE*)buf, nLen);
// 				
// 				//m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen);
// 			}
// 			else
// 			{
// 				// 수동 업로드
// 				m_pMain->m_dwManualUpload++;
// 				ParsingReceiveAccessLogData_Manual((BYTE*)buf, nLen);
// 
// 				/////////////////////////////////////////////////////////////////////////////
// 				// 로그데이터는 서버에서 저장하기 때문에 Extradata는 Client로 보내지 않는다.
// 				// 2012.11.22 수정함. 이재우
// 				PACKET_HEADER phi; memcpy(&phi, pOrgBuf, LEN_HEADER);
// 				phi.ExtraDataLen = 0;
// 				phi.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&phi);
// 				phi.ExtraCheckSum = 0;
// 				memcpy(pOrgBuf, &phi, LEN_HEADER);
// 				nOrgLen = LEN_HEADER;
// 				//////////////////////////////////////////////////////////////////////////////
// 				m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			}
// 			break;
// 		}
// 		case CMD_REQUEST_MEAL_DATA: // 식수 카운트(월, 일, 끼니)
// 		{
// 			char szWhere[1000] = {0,};
// 			char szDate[5] = {0,};
// 			char szToday[5] = {0,};
// 			long nMealType = -1;
// 			long nLen = 0;
// 			WORD nMonthCount = 0;
// 			BYTE nDayCount = 0;
// 			BYTE nMealCount = 0;
// 
// 			SYSTEMTIME	st;
// 			GetLocalTime(&st);
// 			sprintf(szToday, "%04d%02d%02d", st.wYear, st.wMonth, st.wDay);
// 
// 			sprintf(szWhere, " where a.C_Date like '%04d%02d%%' and b.L_Result = 0 " \
// 				" and a.C_Date = b.C_Date and a.C_Time = b.C_Time and a.L_TID = b.L_TID and a.L_UID = b.L_UID " \
// 				" order by a.C_Date, a.C_Time ", 
// 				st.wYear, st.wMonth);
// 
// 			BYTE retVal = theApp.udbMain.dbFetchRead("tMealEnter a, tEnter b", 2, szWhere
// 				, "a.C_Date",		COL_CHAR, szDate,		sizeof(szDate), &nLen
// 				, "a.L_MealType",	COL_LONG, &nMealType,	sizeof(LONG),	&nLen
// 			);
// 
// 			while (retVal == RSP_OK) {
// 				
// 				memset(szDate, 0, sizeof(szDate));
// 				nMealType = -1;
// 
// 				retVal = theApp.udbMain.dbFetchGet();
// 				if (retVal == RSP_OK) {
// 					nMonthCount++;
// 					if (!strcmp(szToday, szDate)) {
// 						nDayCount++;
// 						if (nMealType == ph.Param3[0]) {
// 							nMealCount++;
// 						}
// 					}
// 				}
// 			}
// 			theApp.udbMain.dbFetchEnd();
// 
// 			
// 			memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 
// 			memcpy(&ph.Param3[0], &nMonthCount, sizeof(WORD));
// 			ph.Param3[2] = nDayCount;
// 			ph.Param3[3] = nMealCount;
// 
// 			ph.ExtraDataLen = 0;
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = 0;
// 			
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 			break;
// 		}
// 		case CMD_NOTIFY_AUDITLOG: // Audit 로그 정보 얻기
// 			ParsingReceiveAuditLogData_Manual((BYTE*)buf, nLen);
// 			m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			break;
// 		case CMD_REQUEST_PASSBACK_STATUS: // 안티패스백 상태 요청
// 		{
// 			char szErr[5]={0,};
// 			MATCH_INFO MatchInfo; memset(&MatchInfo, 0, sizeof(MATCH_INFO));
// 			MatchInfo.TerminalID = ph.TerminalID;
// 			MatchInfo.MatchedResult.UserID = ph.Param1;
// 			MatchInfo.PassbackLevel = PASSBACK_LEVEL_ALLOWED;
// 			MatchInfo.TerminalType.Type = m_TerminalInfo.TerminalType.Type;
// 
// 			if(m_TerminalInfo.TerminalType.Type == TERMINAL_TYPE_MCP040)
// 			{
// 				MatchInfo.ACUReaderID = ph.Param3[0]-2;
// 			}
// 
// 			int retVal = m_pMain->CheckAntipassback(&MatchInfo);
// 			if(retVal == ERR_ANTIPASSBACK)
// 			{
// 				if(m_TerminalInfo.TerminalType.Type == TERMINAL_TYPE_MCP040)
// 				{
// 					if(MatchInfo.acuPassback.Type == MCP040_PASSBACK_LEVEL_SOFT)
// 						retVal = ERR_SOFTPASSBACK;				
// 				}
// 				else
// 				{
// 					TERMINAL_INFO* pTerminal = m_pMain->m_pTerminal->Find(m_TerminalInfo.TerminalID);
// 					if(pTerminal->SoftPassback == TRUE)
// 						retVal = ERR_SOFTPASSBACK;
// 				}
// 			}
// 			
// 			ChangeErrorCodeLongToChar(retVal, ph.ErrorCode);
// 			ph.ExtraDataLen = 0;
// 			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 			ph.ExtraCheckSum = 0;
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 			break;
// 		}
// 		case CMD_REQUEST_USERDOWN: //단말기로부터 사용자 다운로드 요청
// 		{	
// 			if(ph.Param2 == 0) // 최초전문 ==> 준비, 카운트 전송
// 			{
// 				TIME_INFO	ti;
// 				memcpy(&ti, ph.Param3, sizeof(TIME_INFO));
// 				CString strDate;
// 				strDate.Format("%04d%02d%02d%02d%02d%02d",ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec); 
// 				long nCount = GetUserCountAfterDate(strDate);
// 				if(nCount < 0) // Error
// 				{
// 					ph.Param1 = 0;
// 					ph.Param2 = 0; // 최초전문
// 					memcpy(ph.ErrorCode, "2003", 4); // DB Error, 
// 					ph.ExtraDataLen = 0;
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 				}
// 				else
// 				{
// 					ph.Param1 = nCount;
// 					ph.Param2 = 0; // 최초전문
// 					ph.ExtraDataLen = 0;
// 					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 					ph.ExtraCheckSum = 0;
// 					m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 
// 					// 사용자 다운로드 전문 생성(해당일자 이후의 자료만 전송함)
// 					InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_DOWNLOAD, ph.TerminalID, NONE_DEFINED, strDate, true);
// 				}
// 			}
// 			else // 최종전문 ==> tCommand 삭제
// 			{
// 				if(m_cntCommandDown > 0)
// 				{
// 					// 커맨드 삭제 ==> 프로세서 초기화
// 					DeleteTerminalDownCommand(m_pMain, this);
// 				}
// 			}
// 			break;
// 		}
// 		case CMD_SEND_USER: // Terminal 사용자 Database 관리
// 		{
// 			m_dntry = 0;
// 			
// 			//char szTemp[1024];
// 			if((ph.Param3[0] == 0x01/*Add User*/ || ph.Param3[0] == 0x02/*Delete User*/) && strncmp((char*)ph.ErrorCode, "0000", LEN_ERRORCODE) == 0 && ph.ClientID == 0)
// 			{
// 				//wsprintf(szTemp, "delete from tcommand where c_key = %d and c_gid = %d", ph.Param1, m_TerminalInfo.TerminalID);
// 				//DBExecuteSql(szTemp);
// 			}
// 			else if(ph.Param3[0] == 0x07)
// 			{
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 			}
// 			break;
// 		}
// 		case CMD_SEND_FW: // Terminal 프로그램 Upgrade
// 		case CMD_REQUEST_FWVERSION: // Terminal 버젼 체크
// 		{
// 			if(ph.ExtraDataLen)
// 			{
// 				char szVer[SIZE_VERSION+1]={0,};
// 				memcpy(szVer, &buf[LEN_HEADER], ph.ExtraDataLen);
// 				CString str;
// 				str.Format("where L_ID=%d", ph.TerminalID);
// 				BYTE dwError = theApp.udbMain.dbRecordUpdate("tTerminal", 1, str, "C_Version", COL_VCHAR, szVer, ph.ExtraDataLen);
// 
// #if 1		//20150731 : 임시로 사용 => 추후 삭제처리 
// 				long d_AuthType = 0;				
// 				CString strVer;
// 				strVer.Format("%s", szVer);
// 				if( strVer.Find("AC7000") < 0 )
// 				{
// 					dwError = theApp.udbMain.dbRecordUpdate("tTerminal", 1, str, "L_AuthType", COL_LONG, &d_AuthType, sizeof(LONG));					
// 					
// 					//20150731	hwang:단말기 인증수단 메모리에도 저장추가
// 					TERMINAL_INFO* pTerminal = m_pMain->m_pTerminal->Find(ph.TerminalID);
// 					if(pTerminal)
// 					{
// 						unsigned short at = (unsigned short) d_AuthType;
// 						memcpy(&pTerminal->AuthType , &at, sizeof(at));
// 					}
// 				}
// 
// 				//모바일키 ServerKey를 단말기에 전송한다.
// 				SendMKeyServerKey(ph.TerminalID);
// #endif
// 			}
// 			if(ph.ClientID == 0)
// //				m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)pOrgBuf, nOrgLen, 0);
// 			else
// 				m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			break;
// 		}
// 		case CMD_SEND_USER3: // 사용자 다운로드
// 		case CMD_SEND_USER3_FACE: // 사용자 다운로드
// 		{
// 			if(ph.ClientID == 0) // 서버에서 다운로드(tCommandDown이용)
// 			{
// 				if((m_cmdDown.cmd == 0x27 || m_cmdDown.cmd == 0x2c) && m_cntCommandDown > 0)
// 				{
// 					// 커맨드 삭제 ==> 프로세서 초기화
// 					DeleteTerminalDownCommand(m_pMain, this);
// 					break;
// 				}
// 			}
// 
// 			if(ph.ClientID == 0)
// //				m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)pOrgBuf, nOrgLen, 0);
// 			else
// 				m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			break;
// 		}
// 		case CMD_USER_AUTO_UPLOAD:
// 			if(ph.ClientID == 0)
// 			{
// 				// 단말기에서 사용자 정보 변경 자동 알림.
// 				// 서버에 해당 사용자의 인증 정보가 없는경우 업데이트 한다. (1차 아워홈 버전)
// 				// 향후 표준품에 적용 할것.
// 				if(nLen >= BLOCKHEADSIZE + sizeof(PK_USER_INFO))
// 				{
// 					memset(m_szCardNumber, 0, sizeof(m_szCardNumber));
// 					d_iswidechar = 0; l_iswidechar = 0;
// 					memset(d_textfir, 0, sizeof(d_textfir)); l_textfir = 0;
// 					//memset(d_picture, 0, sizeof(d_picture)); l_picture = 0;
// 					//if(d_picture) delete d_picture; d_picture = NULL;
// 					memset(&m_UserInfo, 0, sizeof(PK_USER_INFO));
// 					memcpy(&m_UserInfo, &buf[BLOCKHEADSIZE], sizeof(PK_USER_INFO));
// 
// 					memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 					char szQuery[1024], d_name[SIZE_NAME+1];
// 					DWORD dwLen;
// 
// 
// 					sprintf(szQuery, "where L_ID = %d", m_UserInfo.UserID);
// 					// 이미 등록된 사용자 인지 검사
// 					int retCode = theApp.udbMain.dbRecordRead("tUser", 1, szQuery, "C_Name", COL_VCHAR, d_name, sizeof(d_name), &dwLen);
// 	
// 				
// 					if(retCode == RSP_OK)
// 					{
// 						if(ph.Param3[2] == 0x01)
// 						{
// 							if(ProcessExtraData(&buf[BLOCKHEADSIZE+sizeof(PK_USER_INFO)], ph.ExtraDataLen) == TRUE)
// 							{
// 								bool bResult = false;
// 								
// 								d_id = ph.Param1;
// 								
// 								theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
// 								
// 								if(AddUserInfo() == RSP_OK) // 단지 비밀번호만 업데이트한다.
// 								{
// 									if(AddCardInfo() == RSP_OK)
// 									{
// 										if(AddFingerInfo() == RSP_OK)
// 										{
// 											bResult = true;
// 											theApp.udbMain.dbExecuteTransact(SQL_COMMIT);
// 											theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 											m_pMain->ChangeUserInfo(3, m_UserInfo.UserID, NULL, NULL);
// 											BroadcastClientModify(*m_pMain, JOB_CLASS_EMPLOYE, 3, m_UserInfo.UserID, 0, 0);
// 										}
// 									}
// 								}
// 								
// 								if(bResult == false)
// 								{
// 									theApp.udbMain.dbExecuteTransact(SQL_ROLLBACK);
// 									theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 									memcpy(ph.ErrorCode, "2003", 4); // DB Error
// 								}
// 							}							
// 						}
// 						else
// 						{
// 							memcpy(ph.ErrorCode, "2003", 4); // DB Error
// 						}
// 					}
// 					else if(retCode == RSP_NODATA) // 미등록 사용자 ==> Error Log
// 					{
// // 						message_output("No User Info for Terminal Upload User.!!!", m_UserInfo.UserID);
// // 						memcpy(ph.ErrorCode, "3004", 4); // Invalid User
// 
// 						BOOL bResult = TRUE;
// 						if(ProcessExtraData(&buf[BLOCKHEADSIZE+sizeof(PK_USER_INFO)], ph.ExtraDataLen) == TRUE)
// 						{
// 							theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
// 							if(InsertUserInfo() == RSP_OK)
// 							{
// 								if(InsertEmployeInfo() == RSP_OK)
// 								{
// 									if(AddCardInfo() == RSP_OK)
// 									{
// 										if(AddFingerInfo() == RSP_OK)
// 										{
// 											bResult = TRUE;
// 											theApp.udbMain.dbExecuteTransact(SQL_COMMIT);
// 											theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 											m_pMain->ChangeUserInfo(2, m_UserInfo.UserID, NULL, NULL);
// 											BroadcastClientModify(*m_pMain, JOB_CLASS_EMPLOYE, 2, m_UserInfo.UserID, 0, 0);
// 										}
// 									}
// 								}
// 							}
// 
// 							if(bResult == false)
// 							{
// 								theApp.udbMain.dbExecuteTransact(SQL_ROLLBACK);
// 								theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 								memcpy(ph.ErrorCode, "2003", 4); // DB Error
// 							}	
// 						}
// 					}
// 					else // Error
// 					{
// 						message_output(theApp.udbMain.ErrorString("[R:tUser] Fail to get User Info.!!!"), m_UserInfo.UserID);
// 						memcpy(ph.ErrorCode, "2003", 4); // DB Error
// 					}
// 				}
// 				ph.ExtraDataLen = 0;
// 				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 				ph.ExtraCheckSum = 0;
// 				m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 				break;
// 			}
// 			break;
// 		case CMD_USER_AUTO_UPLOAD2:
// 			if(ph.ClientID == 0)
// 			{
// 				// 단말기에서 사용자 정보 변경 자동 알림.
// 				// 서버에 해당 사용자의 인증 정보가 없는경우 업데이트 한다. (1차 아워홈 버전)
// 				// 향후 표준품에 적용 할것.
// 				if(nLen >= BLOCKHEADSIZE + sizeof(PK_USER_INFO))
// 				{
// 					m_nCardCount = 0;
// 					m_nFPCount = 0;
// 					memset(m_szCardNumber, 0, sizeof(m_szCardNumber));
// 					d_iswidechar = 0; l_iswidechar = 0;
// 					memset(d_textfir, 0, sizeof(d_textfir)); l_textfir = 0;
// 					//memset(d_picture, 0, sizeof(d_picture)); l_picture = 0;
// 					//if(d_picture) delete d_picture; d_picture = NULL;
// 					memset(&m_UserInfo, 0, sizeof(PK_USER_INFO));
// 					
// 					memcpy(&m_UserInfo, &buf[BLOCKHEADSIZE], sizeof(PK_USER_INFO));
// 					char szQuery[1024], d_name[SIZE_NAME+1];
// 					DWORD dwLen;
// 					sprintf(szQuery, "where L_ID = %d", m_UserInfo.UserID);
// 					// 이미 등록된 사용자 인지 검사
// 					int retCode = theApp.udbMain.dbRecordRead("tUser", 1, szQuery, "C_Name", COL_VCHAR, d_name, sizeof(d_name), &dwLen);
// 					if(retCode == RSP_OK)
// 					{
// 						if(ProcessExtraData(&buf[BLOCKHEADSIZE+sizeof(PK_USER_INFO)], ph.ExtraDataLen, m_UserInfo.UserID, 0x2B) == TRUE)
// 						{
// 							BOOL bResult = FALSE;
// 							d_id = ph.Param1;
// 							theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
// 							if(AddUserInfo() == RSP_OK) // 단지 비밀번호만 업데이트한다.
// 							{
// 								if(AddCardInfo() == RSP_OK)
// 								{
// 									if(AddFingerInfo() == RSP_OK)
// 									{
// 										bResult = TRUE;
// 
// 										theApp.udbMain.dbExecuteTransact(SQL_COMMIT);
// 										theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 					
// 										InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, m_UserInfo.UserID, NONE_DEFINED, NONE_DEFINED, true);
// 
// 										/*
// 										CHANGED_USERDATA_PROPERTY_1 up1;
// 										memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
// 										if(m_nFPCount) up1.finger = 1;
// 										if(m_nCardCount) up1.rfid = 1;
// 										*/
// 									}
// 								}
// 							}
// 							if(bResult == FALSE)
// 							{
// 								theApp.udbMain.dbExecuteTransact(SQL_ROLLBACK);
// 								theApp.udbMain.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
// 							}
// 						}
// 						else
// 						{
// 							message_output("ProcessExtraData() fail");
// 								
// 						}
// 					}
// 				}				
// 			}	
// 			break;		
// 		case CMD_SEND_MOBILE_SERVERKEY:	//MobileKey
// 			{
// 				message_output("Receive ServerKey");
// 			}
// 			break;
// 
// /*
// 		case CMD_RECEIVE_FP_IMAGE1: // Image 얻기 디버깅용
// 			//m_ReceiveFPImage = TRUE;
// 			//ProcessFPImage_Debug((BYTE*)buf, nLen);
// 			break;
// 		case CMD_RECEIVE_FP_IMAGE2: // Image 얻기
// 			m_ReceiveFPImage = TRUE;
// 			ProcessFPImage((BYTE*)buf, nLen);
// 			break;
// */		case CMD_REQUEST_CARDNUMBER: // 카드등록
// 		default:
// 			if(ph.ClientID == 0)
// //				m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 0);
// 				m_pMain->m_pClientPool->SendToAllClient((BYTE*)pOrgBuf, nOrgLen, 0);
// 			else
// 				m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
// 			break;
// 	}
// 
// 	
// 	if(pB6Data) 
// 	{
// 		//char szDebug[1024]; sprintf(szDebug, "delete Tag=%d", pB6Data->Tag); display_status(szDebug, m_lstBlockData.size());		
// 		DelBlockObject(pB6Data->Tag);
// 	}

	return nLen;

}

void CTerminalSocket::DeleteTerminalDownCommand(CMainFrame* pMain, PACKET_HEADER ph)
{
	CString strQ;
// 	strQ.Format("delete from tCommandDown where C_RegTime = '%s' and L_UID = %d and L_TID = %d and L_Index = %d",			//by cider
// 		m_cmdDown.regTime, m_cmdDown.uid, m_cmdDown.tid, m_cmdDown.index);

//	strQ.Format("delete from tCommandDown where L_TID = %d and L_UID = %d and L_CMD= %d", ph.TerminalID, ph.Param1, ph.Command);
//	BYTE retVal = theApp.udbMain.dbExecuteQuery(strQ);
	strQ.Format("rev> tid=%d, uid=%d, cmd=%d", ph.TerminalID, ph.Param1, ph.Command);
	message_output(strQ.GetBuffer(0));

// 	char szLog[1024];
// 	sprintf(szLog, "recv> tid=%d,cmd=%02x, extlen=%d, uid=%d, cid=%d", 
// 		pTSocket->m_TerminalInfo.TerminalID, pTSocket->m_cmdDown.cmd, pTSocket->m_cmdDown.dataLen, pTSocket->m_cmdDown.uid, pTSocket->m_cmdDown.cid);
// 	/*if(theApp.m_bDebugMessage)*/ message_output(szLog);

	//pTSocket->m_cntCommandDown = 0; // 전송없음
	if(ph.Param1 == m_cmdDown.uid)
	{
		m_cntCommandDown = 0; // 전송없음
		SetEvent(g_hWaitEvent);
	}

}

//2007.05.30 added by jaewoo,lee
void CTerminalSocket::ParsingReceiveLogData(BYTE *recvData, int recvLen)
{
// 	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
// 	memcpy(&ph, recvData, LEN_HEADER);
// 	BOOL	IsPicture = FALSE;
// 
// 	if(ph.Command == 0x16)
// 	{
// 		if(strncmp((char*)ph.ErrorCode, "0000", LEN_ERRORCODE) == 0)
// 		{
// 			switch(ph.Param3[0]) 
// 			{
// 				case 0x01: // Get Log Count
// 					m_logBase = 0;
// 					m_logCount = ph.Param2;
// 					m_pMain->m_dwLogCount = 0;
// 					if(m_logCount > 0)
// 					{
// 						memset(&ph, 0x00, LEN_HEADER);
// 						ph.Start = START_MARK;
// 						ph.Command = 0x16;
// 						ph.ClientID = 0;
// 						ph.TerminalID = m_TerminalInfo.TerminalID;
// 						ph.Param1 = m_logBase;
// 
// 						if((m_logCount - m_logBase) > MAX_GET_LOG_COUNT)
// 							ph.Param2 = MAX_GET_LOG_COUNT;
// 						else
// 							ph.Param2 = m_logCount - m_logBase;
// 
// 						ph.Param3[0] = 0x02; // User Insert
// 						memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 						ph.ExtraDataLen = 0;
// 						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 						ph.ExtraCheckSum = 0;
// 						m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 					}
// 					else // None Log Data
// 					{
// 						m_logCount = 0;
// 						m_logBase = 0;
// 						SetEvent(m_pMain->m_hLogWaitEvent);
// 						m_pMain->m_dwLogCount = 0;
// 						/*
// 						DWORD dwLen = 14;
// 						char where[20];
// 						wsprintf(where, " where id = %d", m_TerminalInfo.TerminalID);
// 						GetLocalTime(&st);
// 						wsprintf(m_LastUp, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
// 						DBUpdateFieldData("tgate", where, 1, "lastup", SQL_C_CHAR, g_dataType[g_dbType][T_CHAR], m_LastUp, &dwLen);	
// 						*/
// 						return;
// 					}
// 					break;
// 				case 0x02: // 자동 로그 업로드 저장
// 					IsPicture = ph.Param3[3];
// 					LOG_PROPERTY	lp;
// 					lp.creator = '1'; // 단말인증
// 					lp.savetype = '1'; // 자동업로드
// 					lp.viatemp = '0'; // UNIS_Temp 안거침
// 					lp.actadmin = '0'; // 관리자 개입없음
// 
// 					if(ph.Param2 == 0) // 2015.02.11 AC7000에서 logCount=0 인경우가 발생함. by 이재우
// 					{
// 						m_logCount = 0;
// 						m_logBase = 0;
// 						break;
// 					}
// 
// 					if(m_pMain->SaveTerminalAccessLog(m_TerminalInfo.TerminalID, &recvData[LEN_HEADER], ph.Param2, JOB_PROC_UPLOAD, IsPicture, lp, this) == ph.Param2)
// 					{
// 						m_logBase = ph.Param1 + ph.Param2;
// 						if(m_logCount > m_logBase)
// 						{
// 							memset(&ph, 0x00, LEN_HEADER);
// 							ph.Start = START_MARK;
// 							ph.Command = 0x16;
// 							ph.ClientID = 0;
// 							ph.TerminalID = m_TerminalInfo.TerminalID;
// 							ph.Param1 = m_logBase;
// 
// 							if((m_logCount - m_logBase) > MAX_GET_LOG_COUNT)
// 								ph.Param2 = MAX_GET_LOG_COUNT;
// 							else
// 								ph.Param2 = m_logCount - m_logBase;
// 
// 							ph.Param3[0] = 0x02; // User Insert
// 							memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 							ph.ExtraDataLen = 0;
// 							ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 							ph.ExtraCheckSum = 0;
// 							
// 							m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 						}
// 						else
// 						{
// 							memset(&ph, 0x00, LEN_HEADER);
// 							ph.Start = START_MARK;
// 							ph.Command = 0x16;
// 							ph.ClientID = 0;
// 							ph.TerminalID = m_TerminalInfo.TerminalID;
// 							ph.Param3[0] = 0x03; // Del Log Count
// 							memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 							ph.ExtraDataLen = 0;
// 							ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 							ph.ExtraCheckSum = 0;
// 
// 							m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 						}
// 					}
// 					else
// 					{
// 						m_logCount = 0;
// 						m_logBase = 0;
// 					}
// 					break;
// 				case 0x03: // Log Deleted
// 					// 로그 업로드 성공
// 					SetEvent(m_pMain->m_hLogWaitEvent);
// 					m_pMain->m_dwLogCount = 0;
// 
// 					/*
// 					DWORD dwLen = 14;
// 					char where[20];
// 					wsprintf(where, " where id = %d", m_TerminalInfo.TerminalID);
// 					GetLocalTime(&st);
// 					wsprintf(m_LastUp, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
// 					DBUpdateFieldData("tgate", where, 1, "lastup", SQL_C_CHAR, g_dataType[g_dbType][T_CHAR], m_LastUp, &dwLen);	
// 					*/
// 					break;
// 			}
// 		}
// 		else // Error 
// 		{
// 			SetEvent(m_pMain->m_hLogWaitEvent);
// 			m_pMain->m_dwLogCount = 0;
// 		}
// 	}
}

//2007.05.30 added by jaewoo,lee
void CTerminalSocket::ParsingReceiveAccessLogData_Manual(BYTE *recvData, int recvLen)
{
// 	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
// 	memcpy(&ph, recvData, LEN_HEADER);
// 	int i = 0;
// 	/*
// 	CString strDebug;
// 	strDebug.Format("Command(%X), Index(%d),/Read(%d)--Error(%s), recvLen(%d)", ph.Command, ph.Param1, ph.Param2, ph.ErrorCode, recvLen);
// 	message_logging_debug(strDebug.GetBuffer(0));
// 	*/
// 
// 	if(ph.Command == 0x16)
// 	{
// 		if(strncmp((char*)ph.ErrorCode, "0000", LEN_ERRORCODE) == 0)
// 		{
// 			switch(ph.Param3[0]) 
// 			{
// 				case 0x01: // Get Log Count
// 					break;
// 				case 0x02: // 수동 로그 업로드 저장
// 					LOG_PROPERTY	lp;
// 					lp.creator = '1'; // 단말인증
// 					lp.savetype = '2'; // 수동업로드
// 					lp.viatemp = '0'; // UNIS_Temp 안거침
// 					lp.actadmin = '0'; // 관리자 개입없음
// 					if(m_pMain->SaveTerminalAccessLog(m_TerminalInfo.TerminalID, &recvData[LEN_HEADER], ph.Param2, JOB_PROC_UPLOAD, ph.Param3[3], lp, this) == ph.Param2)
// 					{
// 						// 저장 성공
// 					}
// 					else
// 					{
// 						// 저장 실패
// 					}
// 					/*
// 					for(i = 0; i < ph.Param2; i ++)
// 					{
// 						g_LogCount ++;
// 					}
// 					*/
// 					break;
// 				case 0x03: // Log Deleted
// 					// 로그 업로드 성공
// 					m_pMain->m_dwManualUpload = 0;
// 					/*
// 					DWORD dwLen = 14;
// 					char where[20];
// 					wsprintf(where, " where id = %d", m_TerminalInfo.TerminalID);
// 					GetLocalTime(&st);
// 					wsprintf(m_LastUp, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
// 					DBUpdateFieldData("tgate", where, 1, "lastup", SQL_C_CHAR, g_dataType[g_dbType][T_CHAR], m_LastUp, &dwLen);	
// 					*/
// 					break;
// 			}
// 		}
// 		else // Error 
// 		{
// 
// 		}
// 	}
}


//2007.05.30 added by jaewoo,lee
void CTerminalSocket::ParsingReceiveAuditLogData_Manual(BYTE *recvData, int recvLen)
{
// 	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
// 	memcpy(&ph, recvData, LEN_HEADER);
// 	int i = 0;
// 
// 	if(ph.Command == 0x17)
// 	{
// 		if(strncmp((char*)ph.ErrorCode, "0000", LEN_ERRORCODE) == 0)
// 		{
// 			switch(ph.Param3[0]) 
// 			{
// 				case 0x01: // Get Log Count
// 					break;
// 				case 0x02: // Log Info
// 					if(m_pMain->SaveTerminalAuditLog(m_TerminalInfo.TerminalID, &recvData[LEN_HEADER], ph.Param2) == ph.Param2)
// 					{
// 						// 저장 성공
// 					}
// 					else
// 					{
// 						// 저장 실패
// 					}
// 					/*
// 					for(i = 0; i < ph.Param2; i ++)
// 					{
// 						g_LogCount ++;
// 					}
// 					*/
// 					break;
// 				case 0x03: // Log Deleted
// 					// 로그 업로드 성공
// 					//m_pMain->m_dwManualUpload = 0;
// 					break;
// 			}
// 		}
// 		else // Error 
// 		{
// 
// 		}
// 	}
}

void CTerminalSocket::RemoveRemainAuthListObject(SOCKET s)
{
// 	// 사용 안함.
// 	for(POSITION pos = g_AuthList.GetHeadPosition(); pos != NULL && !g_AuthList.IsEmpty();)
// 	{
// 		MATCH_INFO * pmi = (MATCH_INFO *)g_AuthList.GetAt(pos);
// 		
// //		if(hSoc != pmi->hSocket)
// 		{
// 			if(pmi->bProgress == PROCESS_WAIT)
// 			{
// 				pmi->bProgress = PROCESS_CANCEL; //취소함
// 			}
// 		}
// 
// 		g_AuthList.GetNext(pos);
// 	}

}

void CTerminalSocket::SendGetFirmwareVersion()
{
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_FWVERSION;
	ph.ClientID = 0;
	ph.TerminalID = m_TerminalInfo.TerminalID;
	ph.ExtraDataLen = 0;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
 	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	
	m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
}

#ifdef _PEOPLE_COUNT
//void CTerminalSocket::UpdatePeopleCount(long Zone, long nInCount, long nOutCount)
void CTerminalSocket::UpdatePeopleCount(PK_LOG_DATA_30* pLogData)
{
	if(pLogData->Zone > 0 && pLogData->Zone < MAX_ZONE_NUMBER)
	{
		m_PeopleCount.nZoneID = pLogData->Zone;
		//m_PeopleCount.Zone[pLogData->Zone-1].nIn = pLogData->InTotalCount;
		m_PeopleCount.nInCount = pLogData->InTotalCount;
		//m_PeopleCount.Zone[pLogData->Zone-1].nOut = pLogData->OutTotalCount;
		m_PeopleCount.nOutCount = pLogData->OutTotalCount;
	}
}
#endif


BOOL CTerminalSocket::GetWorkingTimeWithTerminalID(void)
{
	return TRUE; // 현재 사용하지 않음.

	/*
	CString strCode;
	CString strQuery;
	char	d_office[SIZE_CODE4+1]={0,};
	DWORD dwLen = 0, dwError = 0;

	strQuery.Format("where L_ID = %d", m_TerminalInfo.TerminalID);
	dwError = theApp.udbMain.dbRecordRead("tTerminal", 1, strQuery,
		"C_Office",	COL_CHAR,  d_office, sizeof(d_office), &dwLen);

	if(dwError == RSP_OK)
	{
		strQuery.Format("where c_code = '%s'", d_office);
		memset(&m_WorkTime, 0, sizeof DB_WORKING_TIME);
		dwError = theApp.udbMain.dbRecordRead("iWorkTime", 7, strQuery,
			"C_Mon",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_MON].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen,
			"C_Tue",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_TUE].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen,
			"C_Wed",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_WED].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen,
			"C_Thu",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_THU].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen,
			"C_Fri",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_FRI].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen,
			"C_Sat",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_SAT].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen,
			"C_Sun",	COL_CHAR,  m_WorkTime.WorkTime[INDEX_SUN].Period,	sizeof(m_WorkTime.WorkTime[INDEX_MON].Period), &dwLen);
	}

	if(dwError == RSP_OK)
		return TRUE;

	*/

	return FALSE;
}


void CTerminalSocket::SendGetCapturedFingerprintImage(PK_LOG_DATA_30* pLogData)
{
//	if(pLogData->MatchingType != 0) return;

// 	if((theApp.m_sc.IsAuthorizedFingerSave == TRUE && pLogData->Result == ERR_NONE) ||
// 	   (theApp.m_sc.IsUnAuthorizedFingerSave == TRUE  && pLogData->Result != ERR_NONE))
// 	{
// 		CTime currTm = CTime::GetCurrentTime();
// 		CTimeSpan second = currTm - m_LastRcvImageTime;
// 		long interval = second.GetTotalSeconds();
// 		if(interval > 10000) 
// 		{
// 			m_ReceiveFPImage = FALSE;
// 			SAFE_DELETE(m_pFingerImage);
// 			m_FingerImageLen = 0;
// 		}
// 
// 		if(m_ReceiveFPImage == FALSE)
// 		{
// 			PACKET_HEADER ph;
// 			memset(&ph, 0, sizeof PACKET_HEADER);	
// 			ph.Start = START_MARK;
// 			ph.Command = CMD_RECEIVE_FP_IMAGE2;
// 			ph.ClientID = 0x00;
// 			ph.TerminalID = m_TerminalInfo.TerminalID;
// 			ph.Param1 = 0x02;
// 			ph.Param2 = 0x00;
// 			ph.Param3[0] = 0x01;
// 			ph.Param3[1] = 0x03;
// 			memcpy(ph.ErrorCode, "0000", 4); // Server Response TimeOut
// 			ph.ExtraDataLen = 0;
// 
// 			m_UserID = pLogData->UserID;
// 			m_Result = pLogData->Result;
// 			m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
// 		}
// 	}
}

void CTerminalSocket::SendGetCapturedFingerprintImage_Debug(PK_LOG_DATA_30* pLogData)
{
#ifdef _DEBUG
/*
	CTime currTm = CTime::GetCurrentTime();
	CTimeSpan second = currTm - m_LastRcvImageTime;
	long interval = second.GetTotalSeconds();
	if(interval > 10000) 
	{
		m_ReceiveFPImage = FALSE;
		SAFE_DELETE(m_pFingerImage);
		m_FingerImageLen = 0;
	}

	if(m_ReceiveFPImage == FALSE)
	{
		PACKET_HEADER ph;
		ZeroMemory(&ph, sizeof PACKET_HEADER);	
		ph.Start = START_MARK;
		ph.Command = 0x22;
		ph.ClientID = 0x00;
		ph.TerminalID = m_TerminalInfo.TerminalID;
		ph.Param1 = 0x02;
		ph.Param2 = 0x00;
		ph.Param3[0] = 0x01;
		ph.Param3[1] = 0x03;
		memcpy(ph.ErrorCode, "0000", 4); // Server Response TimeOut
		ph.ExtraDataLen = 0;

		m_UserID = pLogData->UserID;
		m_Result = pLogData->Result;
		m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph);
	}
*/
#endif
}

BOOL CTerminalSocket::SaveBMPFile(CString strFileName, BYTE* pRawData, long RawDataLen)
{
     BYTE* imgBuf;
     DWORD imgBufSize = 0;

     // Convert to BMP from RAW data.
     BITMAPFILEHEADER bmpHeader;
     memset(&bmpHeader, 0, sizeof(bmpHeader));

     UINT bmpInfoSize = sizeof(BITMAPINFOHEADER) + 256*sizeof(RGBQUAD);
     UINT headerSize = sizeof(bmpHeader) + bmpInfoSize;

	 int nImgWidth, nImgHeight;
	 switch(RawDataLen)
	 {
		case 256*292:
			nImgWidth = 256;
			nImgHeight = 292;
			break;
		case 304*344:
			nImgWidth = 304;
			nImgHeight = 344;
			break;
	 }
     bmpHeader.bfType = ((WORD)('M'<<8) | 'B');
     bmpHeader.bfSize = nImgWidth * nImgHeight + headerSize;
     bmpHeader.bfOffBits = headerSize;

     LPBITMAPINFO     bmpInfo = (LPBITMAPINFO)malloc(bmpInfoSize);
     if (bmpInfo) 
     {
        memset(bmpInfo, 0, sizeof(bmpInfo));

        bmpInfo->bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
        bmpInfo->bmiHeader.biWidth = nImgWidth;
        bmpInfo->bmiHeader.biHeight = nImgHeight;
        bmpInfo->bmiHeader.biPlanes = 1;
        bmpInfo->bmiHeader.biBitCount = 8;
        bmpInfo->bmiHeader.biCompression = BI_RGB;
     	bmpInfo->bmiHeader.biSizeImage = nImgWidth * nImgHeight;
        bmpInfo->bmiHeader.biXPelsPerMeter = 2834;
        bmpInfo->bmiHeader.biYPelsPerMeter = 2834;
	    bmpInfo->bmiHeader.biClrUsed = 256;
	    bmpInfo->bmiHeader.biClrImportant = 256;

        int i, j = 0;
        for(i = 0; i < 256; i++)
	     {
		     bmpInfo->bmiColors[i].rgbRed = i;
		     bmpInfo->bmiColors[i].rgbGreen = i;
		     bmpInfo->bmiColors[i].rgbBlue = i;
		     bmpInfo->bmiColors[i].rgbReserved = 0;
	     }

        imgBufSize = sizeof(bmpHeader) + bmpInfoSize + (nImgWidth * nImgHeight);
        imgBuf = new BYTE[imgBufSize];

        memcpy(imgBuf, &bmpHeader, sizeof(bmpHeader));
        memcpy(imgBuf + sizeof(bmpHeader), bmpInfo, bmpInfoSize);

        for (i = nImgHeight-1; i >= 0; i--) 
        {
           memcpy(imgBuf + sizeof(bmpHeader) + bmpInfoSize + (j * nImgWidth), &(pRawData[i*nImgWidth]), nImgWidth);
           j++;
        }
     
        free(bmpInfo);
     }

     // Save BMP if filetype is 1
     FILE* fp = fopen(strFileName, "wb");
     if ( fp )
     {
        fwrite(imgBuf, imgBufSize, 1, fp);
		fclose(fp);
     }
	 else
	 {
		 delete [] imgBuf;
		 return FALSE;
	 }
	 delete [] imgBuf;
	 return TRUE;
}

BOOL CTerminalSocket::SaveJPGFile(CString strFileName, BYTE *pRawData, long nRawDataLen)
{
// 	 int nImgWidth, nImgHeight;
// 	 switch(nRawDataLen)
// 	 {
// 		case 256*292:
// 			nImgWidth = 256;
// 			nImgHeight = 292;
// 			break;
// 		case 304*344:
// 			nImgWidth = 304;
// 			nImgHeight = 344;
// 			break;
// 	 }
// 	 
//      BYTE* rgb = new BYTE[nImgWidth * nImgHeight * 3];
//      
//      // Convert to RGB from 1bit image.
//      long i = 0;
//      for ( i = 0 ; i < nImgWidth * nImgHeight ; i++ )
//      {
//         memcpy(rgb + i * 3, pRawData + i, sizeof(BYTE));
//         memcpy(rgb + i * 3 + 1, pRawData + i, sizeof(BYTE));
//         memcpy(rgb + i * 3 + 2, pRawData + i, sizeof(BYTE));
//      }
//      
//      // Save JPG
//      BOOL bRet = JpegFile::RGBToJpegFile(strFileName.GetBuffer(0), rgb, nImgWidth, nImgHeight, FALSE, 75);
//      delete [] rgb;
// 
// 	 return bRet;
	return TRUE; //hwang:임시
}

BOOL CTerminalSocket::SaveFile(CString strFileName, BYTE *pRawData, long nRawDataLen)
{
     // Save BMP if filetype is 1
     FILE* fp = fopen(strFileName, "wb");
     if ( fp )
     {
        fwrite(pRawData, nRawDataLen, 1, fp);
		fclose(fp);
     }
	 else
	 {
		 return FALSE;
	 }
	 return TRUE;
}


BOOL CTerminalSocket::ProcessExtraData(BYTE* pExtraData, int ExtraDataLen, long nUid, BYTE cmd)
{
// 	BYTE		bDataType = 0x00;
// 	DWORD		dwLen = 0;
// 	int			Index = 0;
// 	int			Pos = 0;
// 	DWORD		dwRet = 0;
// 	int			nExistFinger = 0;
// 
// 	UCBioAPI_FIR_TEXTENCODE TextFIR;
// 	UCBioAPI_FIR_HANDLE hFIR = NULL;
// 	UCBioAPI_EXPORT_DATA ExportData;
// 	memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
// 
// 	m_nCardCount = 0;
// 	m_nFPCount = 0;
// 	
// 	memset(d_textfir, 0, sizeof d_textfir);
// 	l_iswidechar = sizeof(LONG);
// 	l_textfir = 0;
// //	l_picture = 0;
// 
// 	memset(d_DuressFinger, 0, sizeof(d_DuressFinger));
// 	l_DuressFinger = 0;
// 
// //	if(m_UserInfo.Property.finger == 1 || m_UserInfo.Property.card == 1)
// //	{
// 		Index += sizeof(PK_USER_INFO);
// 
// 		if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400;
// 		else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE500;
// 		else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE600;
// 		else ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)
// 
// 		ExportData.Length = sizeof(UCBioAPI_EXPORT_DATA);
// 		ExportData.FingerInfo = new UCBioAPI_FINGER_BLOCK[MAX_FINGER];
// 		ExportData.FingerNum = 0;
// 		
// 		while(ExtraDataLen > Index)
// 		{
// 			short DataLen = 0;
// 			if(ExtraDataLen < 3) break;
// 			bDataType = pExtraData[Pos]; Pos++;
// 			memcpy(&DataLen, &pExtraData[Pos], 2); Pos += 2;
// 			if(ExtraDataLen < DataLen+3) break;
// 			
// 			if(bDataType == 0x01)
// 			{
// 				// 지문
// 				ExportData.FingerNum ++;
// 				ExportData.SamplesPerFinger = 2;
// 				ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
// 				ExportData.FingerInfo[m_nFPCount].FingerID = ExportData.FingerNum;
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Length = 400;
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data = new UCBioAPI_UINT8[400];
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Length = 400;
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data = new UCBioAPI_UINT8[400];
// 				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data, &pExtraData[Pos], 400); 
// 				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data, &pExtraData[Pos+400], 400);
// 				m_nFPCount ++;
// 			}
// 			else if(bDataType == 0x06) // 지문 정보 자료
// 			{
// 				// 지문정보(type:1, finger:1, 지문종류:1, dummy:1, fpdata(n)
// 				ExportData.FingerNum++;
// 				ExportData.SamplesPerFinger = 2;
// 				ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
// 				ExportData.FingerInfo[m_nFPCount].FingerID = pExtraData[Pos+1];
// 				d_DuressFinger[ExportData.FingerInfo[m_nFPCount].FingerID-1] = pExtraData[Pos+2];
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Length = 400;
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data = new UCBioAPI_UINT8[400];
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Length = 400;
// 				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data = new UCBioAPI_UINT8[400];
// 				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data, &pExtraData[Pos+4], 400); 
// 				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data, &pExtraData[Pos+400+4], 400);
// 				m_nFPCount ++;
// 			}
// 			else if(bDataType == 0x02)
// 			{
// 				// 카드(최대 10개만)
// 				if(m_nCardCount < 10)
// 				{
// 					memset(m_szCardNumber[m_nCardCount], 0, sizeof(m_szCardNumber[m_nCardCount]));
// 					memcpy(m_szCardNumber[m_nCardCount], &pExtraData[Pos], DataLen); 
// 					m_nCardCount ++;
// 				}
// 			}
// 			else if(bDataType == 0x03)
// 			{
// 				// 사진
// 				/*
// 				d_picture = new BYTE[SIZE_PICTURE_BUFF];
// 				memset(d_picture, 0, sizeof(d_picture));
// 				memcpy(d_picture, &pExtraData[Pos], DataLen); 
// 				l_picture = DataLen;
// 				*/
// 	
// 				/*
// 				memset(d_picture, 0, sizeof(d_picture));
// 				memcpy(d_picture, &pExtraData[Pos], DataLen); 
// 				l_picture = DataLen;
// 				*/
// 			}
// 			else if(bDataType == 0x04) // User Message
// 			{
// 			}
// 
// 			Pos += DataLen;
// 			Index += DataLen + 3;
// 		}
// 
// 		if(m_nFPCount)
// 		{
// 			dwRet = UCBioAPI_ImportDataToFIR(m_pMain->m_hUCBioAPI, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hFIR);
// 			if(dwRet == UCBioAPIERROR_NONE)
// 			{
// 				dwRet = UCBioAPI_GetTextFIRFromHandle(hFIR, &TextFIR, FALSE);
// 				if(dwRet != UCBioAPIERROR_NONE)
// 					return FALSE;
// 			}
// 			else
// 			{
// 				return FALSE;
// 			}
// 
// 			if (ExportData.FingerInfo) 
// 			{
// 				for (UCBioAPI_UINT8 i = 0; i < ExportData.FingerNum; i++) 
// 				{
// 					if (ExportData.FingerInfo[i].TemplateInfo) 
// 					{
// 						for (UCBioAPI_UINT8 j = 0; j < ExportData.SamplesPerFinger; j++) 
// 						{
// 							if (ExportData.FingerInfo[i].TemplateInfo[j].Data) 
// 							{
// 								delete[] ExportData.FingerInfo[i].TemplateInfo[j].Data;
// 							}
// 						}
// 						delete[] ExportData.FingerInfo[i].TemplateInfo;	
// 					}
// 				}
// 				delete[] ExportData.FingerInfo;
// 			}
// 
// 			l_textfir = strlen(TextFIR.TextFIR);
// 			memcpy(d_textfir, TextFIR.TextFIR, l_textfir);
// 			d_iswidechar = TextFIR.IsWideChar;
// 			UCBioAPI_FreeTextFIR(&TextFIR);
// 			UCBioAPI_FreeFIRHandle(hFIR);
// 		}
// //	}
// //	if(m_IsUpdate == TRUE)
// 	{
// 
// 		if(m_UserInfo.Property.operation == 1)
// 		{
// 			// AND
// 			if(m_UserInfo.Property.finger)
// 			{
// 				if(l_textfir == 0) return FALSE;
// 			}
// 
// 			if(m_UserInfo.Property.card || m_UserInfo.Property.cardid)
// 			{
// 				if(m_nCardCount == 0) return FALSE;
// 			}
// 		}
// 		else
// 		{
// 			// OR
// 			if(m_UserInfo.Property.finger)
// 			{
// 				if(l_textfir > 0) return TRUE;
// 			}
// 
// 			if(m_UserInfo.Property.card || m_UserInfo.Property.cardid)
// 			{
// 				if(m_nCardCount > 0) return TRUE;
// 			}
// 
// 			if(m_UserInfo.Property.password) return TRUE;
// 			return FALSE;
// 		}
// 	}
	return TRUE;
}

BYTE CTerminalSocket::AddUserInfo() 
{
	BYTE retVal = RSP_OK;

	char d_name[SIZE_NAME + 1] = {0,};
	//long d_accesstype;				
	long d_authvalue;
	long d_identify = 0;

	d_identify = m_UserInfo.Property.identify;

	memcpy(&d_name, &m_UserInfo.UserName, sizeof(m_UserInfo.UserName));


//	d_accesstype = GetAuthType(m_UserInfo.Property);	
	byte bProperty, bPropertyEx;
	memcpy(&bProperty, &m_UserInfo.Property, sizeof(USER_PROPERTY));
	memcpy(&bPropertyEx, &m_UserInfo.Property_Ex, sizeof(USER_PROPERTY_EX));

	d_authvalue = bProperty;
	d_authvalue += bPropertyEx << 8;

	memcpy(&d_password, &m_UserInfo.Password, sizeof(m_UserInfo.Password));


	CString str;
	str.Format("where L_ID = %d", d_id);
	retVal = theApp.udbMain.dbRecordUpdate("tUser", 4, str, 
			"C_Name", COL_VCHAR, d_name, strlen(d_name),
			"L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG),
			//"L_AccessType", COL_LONG, &d_accesstype, sizeof(LONG),
			"C_Password", COL_VCHAR, d_password, strlen(d_password),
			"L_Identify", COL_LONG, &d_identify, sizeof(LONG));

	if(retVal != RSP_OK)
	{
		message_output("AddUserInfo() tUser Update Fail!");
	}

	return retVal;
}

BYTE CTerminalSocket::AddCardInfo() 
{
	BYTE retVal = RSP_OK;


	//if(m_IsUpdate == TRUE)
	{
		if(!m_UserInfo.Property.card && !m_UserInfo.Property.cardid) return RSP_OK;
		CString str;
		str.Format("where L_UID=%d", d_id);
		theApp.udbMain.dbRecordDelete("iUserCard", str);
	}


	for(int i = 0; i < m_nCardCount; i ++)
	{
		char d_cardnum[SIZE_CARDNUM+1];		
		long l_cardnum;

		l_cardnum = sprintf(d_cardnum, "%s", m_szCardNumber[i]);
		
		if(l_cardnum > 0)
		{

			retVal = theApp.udbMain.dbRecordWrite("iUserCard", 2,
				"C_CardNum", COL_VCHAR, d_cardnum, l_cardnum,
				"L_UID", COL_LONG, &d_id, sizeof(LONG));
			
			if(retVal != RSP_OK) return retVal;
		}
	}

	return retVal;
}

BYTE CTerminalSocket::AddFingerInfo() 
{
	BYTE retVal = 0;

//	if(m_IsUpdate == TRUE)
	{
		if(!m_UserInfo.Property.finger) return RSP_OK;
		CString str;
		str.Format("where L_UID=%d", d_id);
		theApp.udbMain.dbRecordDelete("iUserFinger", str);
	}
	// 지문 정보 등록
	l_textfir = strlen(d_textfir);
	if(l_textfir > 0)
	{
		retVal = theApp.udbMain.dbRecordWrite("iUserFinger", 3,
					"L_UID", COL_LONG, &d_id, sizeof(LONG),
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof(LONG),
					"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
	}

	return retVal;

	/*
	// 사진 정보 등록
	retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
				"L_UID", COL_LONG, &d_id, l_id,
				"B_Picture", COL_LVBINARY, d_picture, l_picture);
	if(retVal != RSP_OK)
	{
		message_output(theApp.udb.ErrorString("[W:iUserPicture] Fail to Regist Employe");
	}
	*/

	return retVal;
}

BOOL CTerminalSocket::InitAntipassbackStatus()
{
	// 화재 발생후 해제시 사용자의 안티패스백 상태를 출입가능하도록 초기화 한다.
	// theApp.m_sc.fireRange == 0(사용안함), 1(사업장 사용자), 2(전체사용자)

// 	CString strCode = "";
// 	CString strQuery;
// 	CString strOffice;
// 	char	d_office[SIZE_CODE4+1]={0,};
// 	DWORD	dwLen = 0;
// 	BYTE	retVal;
// 
// 	if(theApp.m_sc.fireRange == 0) 
// 	{
// 		// 제어 안함
// 		return TRUE;
// 	}
// 	else if(theApp.m_sc.fireRange == 1)
// 	{
// 		// 사업장에 제한됨
// 		strQuery.Format("where L_ID = %d", m_TerminalInfo.TerminalID);
// 		retVal = theApp.udbMain.dbRecordRead("tTerminal", 1, "",
// 			"C_Office",	COL_VCHAR,  d_office, sizeof(d_office), &dwLen);
// 
// 		if(retVal == RSP_OK)
// 		{
// 			strOffice = d_office;
// 			strQuery.Format("update tUser a, tEmploye b set a.C_PassbackStatus = '%s' where a.L_ID = b.L_UID and b.C_Office = '%s'", NONE_DEFINED, strOffice);
// 
// 		}
// 	}
// 	else if(theApp.m_sc.fireRange == 2)
// 	{
// 		// 전체 사업장
// 		strQuery.Format("update tUser set C_PassbackStatus = '%s'", NONE_DEFINED);
// 	}
// 
// 	retVal = theApp.udbMain.dbExecuteQuery(strQuery);
// 	if(retVal == RSP_OK) return TRUE;
//	else return FALSE;
return TRUE;	//hwang : 임시

}

BLOCK_DATA* CTerminalSocket::GetBlockObject(BYTE Tag)
{
	DWORD Tick = GetTickCount();
	DWORD mSec = 0;
	list<BLOCK_DATA*>::iterator iter = m_lstBlockData.begin();
	for (; iter != m_lstBlockData.end(); )
	{
		BLOCK_DATA* pData = *iter;
		if(pData->Tag == Tag)
		{
			return pData;
		}
		else
		{
			mSec = Tick - pData->Tick;
			if(mSec >= 20*1000)
			{
				// timeout(10초) object
				iter = m_lstBlockData.erase(iter);
				//char szDebug[1024]; sprintf(szDebug, "----------->timeout Tag=%d", pData->Tag); display_status(szDebug, m_lstBlockData.size());
				delete pData;
			}
			else
			{
				*iter++;
			}
		}
	}

	BLOCK_DATA* pData = new BLOCK_DATA;
	memset(pData, 0, sizeof(BLOCK_DATA));
	pData->Tag = Tag;
	pData->Tick = GetTickCount();
	m_lstBlockData.push_back(pData);
	return pData;
}

BOOL CTerminalSocket::DelBlockObject(BYTE Tag)
{
	list<BLOCK_DATA*>::iterator iter = m_lstBlockData.begin();
	for (; iter != m_lstBlockData.end(); *iter++)
	{
		BLOCK_DATA* pData = *iter;
		if(pData->Tag == Tag)
		{
			delete pData;
			m_lstBlockData.erase(iter);
			return TRUE;
		}
	}
	return FALSE;
}
BOOL CTerminalSocket::ClearBlockObject()
{
	list<BLOCK_DATA*>::iterator iter = m_lstBlockData.begin();
	for (; iter != m_lstBlockData.end(); )
	{
		BLOCK_DATA* pData = *iter;
		delete pData;
		iter = m_lstBlockData.erase(iter);
	}

	return TRUE;
}

int CTerminalSocket::ClearCommandDownList() // pack #1. New Function
{
	int nCmdCount = 0;
	if(m_lstCmdRecord.size() > 0)
	{
		EnterGCS(GCS_TCMDDOWN,"ClearCommandDownList");
		list<COMMAND_DOWN_RECORD*>::iterator iter = m_lstCmdRecord.begin();
		for (; iter != m_lstCmdRecord.end(); *iter++)
		{
			COMMAND_DOWN_RECORD* pRecord = *iter;

			iter = m_lstCmdRecord.erase(iter);
			//if(pRecord->data) delete pRecord->data;
			//delete pRecord;
			if(pRecord->data) free(pRecord->data);
			free(pRecord);
			nCmdCount ++;
		}
		LeaveGCS(GCS_TCMDDOWN);
	}
	if(theApp.m_bDebugMessage) message_output(m_TerminalInfo.TerminalID, "CommandDownList cleared");
	
	return nCmdCount;
}

BYTE CTerminalSocket::InsertUserInfo()
{
	BYTE retVal = 0;
	char	d_name[SIZE_NAME+1];			long l_name;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
#if 1	//인증수단 확장
	long    d_authvalue;					long l_authvalue = 0;
#else
	long    d_accesstype;					long l_accesstype = 0;
#endif
	long	d_type;							long l_type;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	long	d_optdatelimit;					long l_optdatelimit;
	char    d_datelimit[SIZE_PERIOD+1];		long l_datelimit;
	char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
	long	d_verifylevel;					long l_verifylevel;
	char	d_accessgroup[SIZE_CODE4+1];	long l_accessgroup;
	char	d_notice[SIZE_MESSAGE+1];		long l_notice;
	long	d_isnotice;						long l_isnotice;
	long	d_identify;						long l_identify = 0;
	long    d_Partition;					long l_Partition; // ACU 파티션 접근 정보
	long	d_Face1toN;						long l_Face1toN = 0;
//	BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture = 0;


	d_id = m_UserInfo.UserID;

	d_identify = m_UserInfo.Property.identify;
#if 1	//인증수단 확장
	byte bProperty, bPropertyEx;
	memcpy(&bProperty, &m_UserInfo.Property, sizeof(USER_PROPERTY));
	memcpy(&bPropertyEx, &m_UserInfo.Property_Ex, sizeof(USER_PROPERTY_EX));

	d_authvalue = bProperty;
	d_authvalue += bPropertyEx << 8;
#else
	d_accesstype = GetAuthType(m_UserInfo.Property);
#endif

#ifdef _AC7000

#if 1	//인증수단 확장
#else
	if(m_UserInfo.AuthTypeEx > 0) d_accesstype = m_UserInfo.AuthTypeEx-1; 
#endif

#endif

	memset(d_name, 0, sizeof(d_name));
	memcpy(d_name, m_UserInfo.UserName, SIZE_TUSERNAME); l_name = strlen(d_name);
	memset(d_unique, 0, sizeof(d_unique));
	memcpy(d_unique, m_UserInfo.Unique, SIZE_UNIQUEID); l_unique = strlen(d_unique);
	//l_name = sprintf(d_name, (char*)m_UserInfo.UserName);
	//l_unique = sprintf(d_unique, (char*)m_UserInfo.Unique);
	d_type = 0; l_type = sizeof(LONG);
	SYSTEMTIME	st;
	GetLocalTime(&st);
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	
	
	d_optdatelimit = m_UserInfo.OptDateLimit; l_optdatelimit = sizeof(LONG);
	if(d_optdatelimit == 0)
	{
		l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wYear, st.wMonth, st.wDay);
	}
	else
	{
		short StartYear=0, EndYear=0;
		memcpy(&StartYear, m_UserInfo.StartDate, 2);
		memcpy(&EndYear, m_UserInfo.EndDate, 2);
		l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", StartYear, m_UserInfo.StartDate[2], m_UserInfo.StartDate[3], EndYear, m_UserInfo.EndDate[2], m_UserInfo.EndDate[3]);
	}
	l_passbackstatus = sprintf(d_passbackstatus, NONE_DEFINED);
	
	memset(d_password, 0, sizeof(d_password));

	//if(m_UserInfo.Property.password == 1) 
	//if(m_IsUpdate == TRUE) // 수정 by 이재우 2014.07.21
	{
		/*
		CString strQ;
		strQ.Format("where L_ID=%d", m_UserInfo.UserID);
		retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
			"C_Password", COL_LONG, &nCount, sizeof LONG, &dwLen);
		*/
		char szPassword[SIZE_PASSWORD+1]={0,};
		memcpy(szPassword, m_UserInfo.Password, SIZE_PASSWORD);
		if(strlen(szPassword) > 0) 
		{
			memcpy(d_password, m_UserInfo.Password, SIZE_PASSWORD);
			//l_password = strlen(d_password);
			l_password = SIZE_PASSWORD;
		}
		else
		{
			l_password = 0; // 서버 데이터 보존
		}
	}		
	//else
	//{
	//	l_password = 0;
	//}
	d_verifylevel = m_UserInfo.SecuLevel.verify; l_verifylevel = sizeof(LONG);
	l_accessgroup = sprintf(d_accessgroup, NONE_DEFINED);
	if(m_UserInfo.AccessGroup[0] != 0)
	{
		memcpy(d_accessgroup, m_UserInfo.AccessGroup, SIZE_CODE4);
	}
	
	d_isnotice = 0;
	l_isnotice = 4;
	l_notice = sprintf(d_notice, "");
	
	d_Partition = m_UserInfo.Partition; l_Partition = 4;
	
	// 사용자 정보 등록
	retVal = theApp.udbMain.dbRecordWrite("tUser", 18,
		"L_ID", COL_LONG, &d_id, sizeof(LONG),
		"C_Name", COL_VCHAR, d_name, strlen(d_name),
		"C_Unique", COL_VCHAR, d_unique, strlen(d_unique),
		"L_Type", COL_LONG, &d_type, sizeof(LONG),
		"C_Regdate", COL_CHAR, d_regdate, strlen(d_regdate),
		"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof(LONG),
		"C_DateLimit", COL_CHAR, d_datelimit, strlen(d_datelimit),
#if 1	//인증수단 확장
		"L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG),
#else
		"L_AccessType", COL_LONG, &d_accesstype, sizeof(LONG),
#endif
		"C_Password", COL_VCHAR, d_password, strlen(d_password),
		"L_Identify", COL_LONG, &d_identify, sizeof(LONG), 
		"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof(LONG),
		"C_AccessGroup", COL_CHAR, d_accessgroup, strlen(d_accessgroup),
		"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
		"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
		"C_Notice", COL_VCHAR, d_notice, l_notice,
		"L_Partition", COL_LONG, &d_Partition, sizeof(LONG),
		"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof(LONG),
		"B_DuressFinger", COL_LVBINARY, d_DuressFinger, sizeof(d_DuressFinger));
	
	if(retVal != RSP_OK)
	{		
		message_output("InsertUserInfo() Write Fail", d_id);
	}

	return retVal;
}

BYTE CTerminalSocket::InsertEmployeInfo()
{	
	BYTE retVal = 0;
	char    d_office[SIZE_OFFICE_CODE+1];			long l_office;
	char    d_post[SIZE_POST_CODE+1];			long l_post;
	char    d_staff[SIZE_STAFF_CODE+1];			long l_staff;
	char    d_authority[SIZE_CODE4+1];		long l_authority;
	char    d_work[SIZE_CODE4+1];			long l_work;
	char    d_meal[SIZE_CODE4+1];			long l_meal;
	char    d_money[SIZE_CODE4+1];			long l_money;
	char    d_phone[SIZE_PHONE+1];			long l_phone;
	char    d_email[SIZE_EMAIL+1];			long l_email;
	char    d_address[SIZE_ADDRESS+1];		long l_address;
	char    d_remark[SIZE_REMARK+1];		long l_remark;

	l_office = sprintf(d_office, NONE_DEFINED);
	l_post = sprintf(d_post, NONE_DEFINED);
	l_staff = sprintf(d_staff, NONE_DEFINED);
	if(m_UserInfo.Property.admin)
		l_authority = sprintf(d_authority, "2000");
	else
		l_authority = sprintf(d_authority, NONE_DEFINED);
	l_work = sprintf(d_work, NONE_DEFINED);
	l_meal = sprintf(d_meal, NONE_DEFINED);
	l_money = sprintf(d_money, NONE_DEFINED);
	l_phone = sprintf(d_phone, "");
	l_email = sprintf(d_email, "");
	l_address = sprintf(d_address, "");
	l_remark = sprintf(d_remark, "");
	
	// 사원정보 등록
	retVal = theApp.udbMain.dbRecordWrite("tEmploye", 12,
		"L_UID", COL_LONG, &d_id, sizeof(LONG),
		"C_Office", COL_VCHAR, d_office, l_office,
		"C_Post", COL_VCHAR, d_post, l_post,
		"C_Staff", COL_VCHAR, d_staff, l_staff,
		"C_Authority", COL_CHAR, d_authority, l_authority,
		"C_Work", COL_CHAR, d_work, l_work,
		"C_Meal", COL_CHAR, d_meal, l_meal,
		"C_Money", COL_CHAR, d_money, l_money,
		"C_Phone", COL_VCHAR, d_phone, l_phone,
		"C_Email", COL_VCHAR, d_email, l_email,
		"C_Address", COL_VCHAR, d_address, l_address,
		"C_Remark", COL_VCHAR, d_remark, l_remark);
	
	if(retVal != RSP_OK)
	{
		//theApp.udb.ErrorMessage("[W:tEmploye] Fail to Regist Employe");
	}
	
	return retVal;
}

int CTerminalSocket::GetAuthType(USER_PROPERTY UserProperty)
{
	int AuthType = 0;
	
	BYTE vtype = 0x00;
	vtype |= UserProperty.operation << 5;
	vtype |= UserProperty.cardid << 4;
	vtype |= UserProperty.card << 3;
	vtype |= UserProperty.password << 2;
	vtype |= UserProperty.fpcard << 1;
	vtype |= UserProperty.finger << 0;
	
	switch(vtype)
	{
	case 1: // FP
		AuthType = 0;
		break;
	case 2: // FPCard
		AuthType = 1;
		break;
	case 4: // PW
		AuthType = 2;
		break;
	case 8: // Card
		AuthType = 3;
		break;
	case 9: // Card or FP
		AuthType = 4;
		break;
	case 41: // Card and FP
		AuthType = 5;
		break;
	case 12: // Card or PW
		AuthType = 6;
		break;
	case 44: // Card and PW
		AuthType = 7;
		break;
	case 17: // (ID and FP) or (Card and FP)
		AuthType = 8;
		break;
	case 20: // (ID and PW) or (Card and PW)
		AuthType = 9;
		break;
	case 37:
		AuthType = 10;
		break;
	case 5: // FP and PW
		AuthType = 11;
		break;
	case 45: // Car and PW and FP
		AuthType = 12;
	default: 
		AuthType = 12; 
		break;
		
	}
	return AuthType;
}

void CTerminalSocket::SendMKeyServerKey(long nTid)
{
// 	//string serverkey = m_pMain->m_pMobileKeyProcessor->GetSendServerKey();
// 
// 	PK_MKEY_SERVERKEY mkey_serverkey;
// 	memset(&mkey_serverkey, 0x00, sizeof(PK_MKEY_SERVERKEY));
// 
// 	char sSiteCode[5 + 1] = {0,};
// 	strcpy(sSiteCode, m_pMain->m_pMobileKeyProcessor->GetSiteCode());
// 
// 	if(strlen(sSiteCode) <= 0)	//만일 사이트 코드가 없다면 전송하지 않음
// 	{
// 		if(theApp.m_bDebugMessage)	message_output("SendMKeyServerKey() - Not SiteCode : ", sSiteCode);
// 		return ;
// 	}
// 
// 	if(theApp.m_bDebugMessage)	message_output("SendMKeyServerKey() - Send SiteCode : ", sSiteCode);
// 
// 	StrToHex((byte *)m_pMain->m_pMobileKeyProcessor->GetSendServerKey(), mkey_serverkey.serverkey, 32);
// 	memcpy(&mkey_serverkey.terminalName[0], &sSiteCode, 5);
// //	memcpy(&mkey_serverkey.terminalName[0], "ABCD5", 5);	//임시테스트용
// 	
// 
// 	char sTemp[10] = {0,};
// 	sprintf(sTemp, "%08d", nTid);
// 	memcpy(&mkey_serverkey.terminalName[5], &sTemp, 8);
// 
// 	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
// 	ph.Start = START_MARK;
// 	ph.Command = CMD_SEND_MOBILE_SERVERKEY;
// 	ph.ClientID = 0;
// 	ph.TerminalID = nTid;
// 	ph.ExtraDataLen = sizeof(PK_MKEY_SERVERKEY);
// 	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
// 	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 	ph.ExtraCheckSum = GetExtraCheckSum((BYTE *)&mkey_serverkey, ph.ExtraDataLen);
// 	m_pMain->m_pTerminalPool->SendPacketToTerminal(this, ph, (BYTE *)&mkey_serverkey);	 
}
// Terminal.cpp: implementation of the CTerminal class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"
#include "Terminal.h"
#include "Util.h"
#include "TerminalSocketPool.h"

#include "User.h"
#include "CmdDownThread.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

BYTE FaceData[EXTRA_DATASIZE*2];
BYTE IrisData[EXTRA_DATASIZE * 2];
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CTerminal::CTerminal()
{
	InitializeCriticalSection(&m_cs);
	m_TerminalPool = new CMemoryPool<TERMINAL_INFO>();
	m_TerminalPool->Create(MAX_TERMINAL);

}

CTerminal::~CTerminal()
{
	SAFE_DELETE(m_TerminalPool);
	DeleteCriticalSection(&m_cs);
}


void CTerminal::Add(TERMINAL_INFO * pTerminal)
{
	EnterCriticalSection(&m_cs);
	if(Find(pTerminal->TerminalID))
	{
		Modify(pTerminal);
	}
	else
	{
		TERMINAL_INFO* pInfo = m_TerminalPool->Allocate();
		memcpy(pInfo, pTerminal, sizeof(TERMINAL_INFO));
		//m_lstTerminal.push_back(pInfo);
		m_mapTerminal.SetAt(pInfo->TerminalID, pInfo);
	}
	
	LeaveCriticalSection(&m_cs);
}

void CTerminal::Modify(TERMINAL_INFO * pTerminal)
{
	TERMINAL_INFO* pInfo = Find(pTerminal->TerminalID);
	if(pInfo)
	{
		memcpy(pInfo, pTerminal, sizeof(TERMINAL_INFO));
	}
}

void CTerminal::Delete(long TerminalID)
{
	EnterCriticalSection(&m_cs);

	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); )
	//{
	//	TERMINAL_INFO* pTerminal = *iter;
	//	if(pTerminal->TerminalID == TerminalID)
	//	{
	//		m_TerminalPool->DeAllocate(pTerminal);
	//		iter = m_lstTerminal.erase(iter);
	//	}
	//	else
	//	{
	//		*iter++;
	//	}
	//}
	TERMINAL_INFO* pTerminal = NULL;
	if (m_mapTerminal.Lookup(TerminalID, pTerminal) == true)
	{
		m_TerminalPool->DeAllocate(pTerminal);
		m_mapTerminal.RemoveKey(TerminalID);
	}
	LeaveCriticalSection(&m_cs);
}

long CTerminal::GetInfoCount()
{
	long nCount = 0;
	EnterCriticalSection(&m_cs);

	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++) nCount++;
	nCount = m_mapTerminal.GetCount();
	LeaveCriticalSection(&m_cs);
	return nCount;
}

TERMINAL_INFO* CTerminal::Find(long TerminalID)
{
	TERMINAL_INFO* pInfo = NULL;

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	//{
	//	TERMINAL_INFO* pTerminal = *iter;
	//	if(pTerminal->TerminalID == TerminalID)
	//	{
	//		pInfo = pTerminal;
	//		break;
	//	}
	//}
	if (m_mapTerminal.Lookup(TerminalID, pInfo) == true)
	{

	}

	LeaveCriticalSection(&m_cs);
	return pInfo;
}


void CTerminal::Clear(void)
{
	EnterCriticalSection(&m_cs);

	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	//{
	//	TERMINAL_INFO* pTerminal = *iter;
	//	m_TerminalPool->DeAllocate(pTerminal);
	//}
	//m_lstTerminal.clear();
	POSITION pos = m_mapTerminal.GetStartPosition();
	while (pos != NULL)
	{
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos);
		
		m_TerminalPool->DeAllocate(pTerminal);
	}
	m_mapTerminal.RemoveAll();

	LeaveCriticalSection(&m_cs);
}

long CTerminal::GetBlankTerminalID()
{
	EnterCriticalSection(&m_cs);
	
	vector<long> vctTerminalID;
	BOOL IsFindID = FALSE;

	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos = m_mapTerminal.GetStartPosition();
	while (pos != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos);
		if(pTerminal)
		{
			vctTerminalID.push_back(pTerminal->TerminalID);
		}
	}

	sort(vctTerminalID.begin(), vctTerminalID.end());

	long BlankID = 0;
	while(1)
	{
		BlankID ++;
		IsFindID = FALSE;
		vector<long>::iterator iter = vctTerminalID.begin();
		for (; iter != vctTerminalID.end(); *iter++)
		{
			long TerminalID = *iter;
			if(BlankID == TerminalID) 
			{
				IsFindID = TRUE;
				break;
			}
		}
		if(IsFindID == FALSE) break;
	}

	vctTerminalID.clear();
	LeaveCriticalSection(&m_cs);

	return BlankID;
}

// 카드 사용자 전용 커맨드 생성 ==> 기타 다른 인증수단 필요시 수정바람.
bool CTerminal::AddTerminalCommandForInsertUser(CMainFrame& rMain, long uid, LPCSTR strName, LPCSTR strUnique, LPCSTR strCard)
{
	bool bResult = true;

	// User_Info 생성
	PK_USER_INFO ui;
	memset(&ui, 0, sizeof PK_USER_INFO);
	ui.UserID = uid;
	ui.Property.admin = 0; // 일반사용자
	ui.Property.card = 1;  // 카드
	ui.SecuLevel.verify = 0;
	ui.OptDateLimit = 0;
	ui.Property.identify = 0;
	ui.AccessFlag.Face1toN = 0;
	ui.AccessFlag.Iris1toN = 0;
	ConvertDateLimit(ui.StartDate, (BYTE*)"20010101"); // 기본 2001년 1월 1일
	ConvertDateLimit(ui.EndDate, (BYTE*)"20010101"); // 기본 2001년 1월 1일
	strncpy((char*)ui.AccessGroup, NONE_DEFINED, SIZE_CODE4);
	strncpy((char*)ui.UserName, strName, SIZE_TUSERNAME);
	strncpy((char*)ui.Unique, strUnique, SIZE_UNIQUEID);

	// User_Data : 인증수단 자료(카드)
	BYTE	ud[20000];
	long	udLen = 0;
	long	cardSize = SIZE_CARDNUM;
	BYTE	cardData[SIZE_CARDNUM] = {0,};
	strncpy((char*)cardData, strCard, cardSize);

	ud[udLen] = 0x02; udLen +=1; // Type : 카드 Data
	memcpy(&ud[udLen], &cardSize, 2); udLen += 2;
	memcpy(&ud[udLen], cardData, cardSize);	udLen += cardSize;

	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.uid = uid;
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	cmdDown.dataLen = sizeof(PACKET_HEADER); // 데이타는 추후 완성해서 삽입
	// User_Info : 사용자 속성
	memcpy(&cmdData[cmdDown.dataLen], &ui, sizeof(PK_USER_INFO)); cmdDown.dataLen += sizeof(PK_USER_INFO);
	// User_Data : 인증수단 자료
	memcpy(&cmdData[cmdDown.dataLen], ud, udLen); cmdDown.dataLen += udLen;

	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x01; // User Insert
	ph.Param3[1] = 0x01; // Overwrite
	ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);
	ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos = m_mapTerminal.GetStartPosition();
	while (pos != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos);
		// 데이타 완성 ==> 저장
		cmdDown.tid = ph.TerminalID = pTerminal->TerminalID;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
		memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성
		cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

		// tCommandDown 테이블에 레코드삽입
		BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
					"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
					"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
					"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
					"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
					"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
					"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
					"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
					"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
					"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
					"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
		if(retCode != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbCmd.ErrorString("[U:tCommandDown] Fail to add command(Insert User).!!!"));
			break;
		}
	}
	
	LeaveCriticalSection(&m_cs);
	
	
	return bResult;
}

// 사용자 ID기준 커맨드 추가 ==> DB에서 정보 읽어서 생성
bool CTerminal::AddTerminalCommandForInsertUser(CMainFrame& rMain, long uid)
{
	USER_DATA *pUserData;
	pUserData = rMain.m_pUser->GetUserWithID(uid);
	if(pUserData == NULL)
	{
		message_output("Fail to get User_Data for Create Command(Insert_User).!!!", uid);
		return false;
	}
	USER_DATA UserData;
	memcpy(&UserData, pUserData, sizeof(USER_DATA)); // UserData 복사본 만들어 사용함(현재의 값이 최종임)

	// User Info 완성
	PK_USER_INFO pkUserInfo;
	memset(&pkUserInfo, 0, sizeof PK_USER_INFO);

	// 사용자 정보 생성
	if(!MakeUserInfo(&UserData, &pkUserInfo))
	{
		message_output("Fail to MakeUserInfo for Create Command(Insert_User).!!!", uid);
		return false;
	}

	bool bResult = true;
	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.uid = uid;
	cmdDown.cmd = CMD_SEND_USER3;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
	// 인증수단 자료 생성
	int extraLen = MakeExtraData(rMain, uid, &cmdData[cmdDown.dataLen]);
	if(extraLen < 0) return false;
	cmdDown.dataLen += extraLen;

	int nMultiPacket = 0;
#ifdef _AC7000_MULTI
	// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
	int faceLen = 0;
	memset(FaceData, 0, sizeof(FaceData));
	faceLen  = MakeFaceData(uid, NULL, FaceData);

	
	int nPacketSize = (EXTRA_DATASIZE) / 2 + 10000;
	if(faceLen > 0)
	{
		nMultiPacket = faceLen / nPacketSize;
		if(faceLen % nPacketSize) nMultiPacket++;
	}
#endif
	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x01; // User Insert
	ph.Param3[1] = 0x01; // Overwrite
	
	ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos = m_mapTerminal.GetStartPosition();
	while (pos != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos);

		// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
		ph.Command = CMD_SEND_USER3;
		cmdDown.cmd = CMD_SEND_USER3;
		ph.Param3[0] = 0x01; // Insert

		// User Info 완성
		pkUserInfo.Property.admin = IsAdmin(pTerminal->TerminalID, uid); // 일반사용자 or 단말관리자

		if(pkUserInfo.AuthTypeEx > 0 && pTerminal->AuthProperty.Face == 0)
		{
			// 얼굴인증을 지원하지 않는 단말기에는 얼굴 데이터를 보내지 않는다.
			//GetUserPropertyFromAuthTypeEx(&pkUserInfo);
			pkUserInfo.AuthTypeEx = 0; // AuthtypeEx > 0 인경우 단말기에서는 Property는 무시되기 때문이다.
			nMultiPacket = 0;
			if(pkUserInfo.Property.card+pkUserInfo.Property.finger+pkUserInfo.Property.password+pkUserInfo.Property.fpcard+pkUserInfo.Property_Ex.mobilekey == 0)
			{
				// 인증 수단이 없는 경우 삭제 추리
				ph.Param3[0] = 0x02; // User Delete
				cmdDown.dataLen = sizeof(PACKET_HEADER); // 삭제시는 패킷만 보냄
				ph.ExtraDataLen = 0;
			}
		}
		//hwang : 20150601 얼굴지원 단말기에서 얼굴데이터가 있는 사용자가 FA 연관없는 인증수단을 선택시 얼굴데이터 내리지 않음.
		else if (pTerminal->AuthProperty.Face == 0 && pkUserInfo.Property_Ex.face == 0)
		{
			nMultiPacket = 0;
		}
				//~hwang
		memcpy(&cmdData[sizeof(PACKET_HEADER)], &pkUserInfo, sizeof(PK_USER_INFO));

		// 패킷 데이타 완성 ==> 저장
		ph.Param3[5] = nMultiPacket;
		cmdDown.tid = ph.TerminalID = pTerminal->TerminalID;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
		ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
		memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

		cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;


		// tCommandDown 테이블에 레코드삽입
		BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
					"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
					"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
					"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
					"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
					"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
					"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
					"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
					"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
					"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
					"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
		if(retCode != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbCmd.ErrorString("[U:tCommandDown] Fail to add command(Insert User).!!!"));
#ifdef _AC7000_MULTI
			// 얼굴 데이터를 별도로 보낸다.
			if(faceLen > 0 && pkUserInfo.Property_Ex.face == 1)
			{
				int idx = 0;
				for(int i = nMultiPacket; i > 0; i --)
				{
					ph.Command = CMD_SEND_USER3_FACE; //CMD_SEND_USER3;
					cmdDown.cmd = CMD_SEND_USER3_FACE;

					//cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
					cmdDown.dataLen = sizeof(PACKET_HEADER);

					ph.Param2 = i - 1;

					int extraLen = 0;
					if(faceLen > nPacketSize)
					{
						extraLen = nPacketSize;
						faceLen = faceLen - nPacketSize;
					}
					else
					{
						extraLen = faceLen;
					}
					memcpy(&cmdData[cmdDown.dataLen], FaceData, extraLen);
					cmdDown.dataLen += extraLen;
					ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
					ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
					memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

					cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;
					cmdDown.cmd = CMD_SEND_USER3_FACE;
					retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
							"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
							"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
							"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
							"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
							"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
							"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
							"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
							"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
							"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
							"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
					if(retCode != RSP_OK)
					{
						bResult = false;
						message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User Face).!!!"), uid);
					}
					idx += ph.ExtraDataLen;
				}
			}
#endif
			break;
		}
	}
	
	LeaveCriticalSection(&m_cs);
	
	return bResult;
}

void CTerminal::ProcessEmergencyStatus(CMainFrame *pMain, long tid, long emType)
{
	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = 0x62; // 긴급 상황 설정
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = 0; // 상황에 따라 나중삽입
	ph.Param2 = 0; // 상황에 따라 나중삽입
	ph.ExtraDataLen = 0;
	ph.ExtraCheckSum = 0;

	long range = 0;
	if(emType == 41) // 화재 시작
	{
		if(theApp.m_sc.fireRange == 0) return;
		else
		{
			range = theApp.m_sc.fireRange;
			ph.Param1 = 1; // 시작
			ph.Param2 = 1; // 화재
			ph.Param3[0] = theApp.m_sc.fireOpen;
			ph.Param3[1] = theApp.m_sc.fireAlarm;
		}
	}
	else if(emType == 42) // 화재 종료
	{
		if(theApp.m_sc.fireRange == 0 || theApp.m_sc.fireFinish == 0) return; // 수동종료
		else
		{
			range = theApp.m_sc.fireRange;
			ph.Param1 = 0; // 종료
			ph.Param2 = 1; // 화재
		}
	}
	else if(emType == 43) // 패닉 시작
	{
		if(theApp.m_sc.panicRange == 0) return;
		else
		{
			range = theApp.m_sc.panicRange;
			ph.Param1 = 1; // 시작
			ph.Param2 = 2; // 패닉
			ph.Param3[0] = theApp.m_sc.panicOpen;
			ph.Param3[1] = theApp.m_sc.panicAlarm;
		}
	}
	else if(emType == 44) // 패닉 종료
	{
		if(theApp.m_sc.panicRange == 0 || theApp.m_sc.panicFinish == 0) return; // 수동종료
		else
		{
			range = theApp.m_sc.panicRange;
			ph.Param1 = 0; // 종료
			ph.Param2 = 2; // 패닉
		}
	}
	else if(emType == 45) // 비상 시작
	{
		if(theApp.m_sc.crisisRange == 0) return;
		else
		{
			range = theApp.m_sc.crisisRange;
			ph.Param1 = 1; // 시작
			ph.Param2 = 3; // 비상
			ph.Param3[0] = theApp.m_sc.crisisOpen;
			ph.Param3[1] = theApp.m_sc.crisisAlarm;
		}
	}
	else if(emType == 46) // 비상 종료
	{
		if(theApp.m_sc.crisisRange == 0 || theApp.m_sc.crisisFinish == 0) return; // 수동종료
		else
		{
			range = theApp.m_sc.crisisRange;
			ph.Param1 = 0; // 종료
			ph.Param2 = 3; // 비상
		}
	}
	else return;

	CString strOfficeCode;
	// 연관 단말기 확인하여 명령 전송함
	TERMINAL_INFO* pInfo = pMain->m_pTerminal->Find(tid);
	if(pInfo == NULL) return;
	strOfficeCode = pInfo->officeCode;

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos = m_mapTerminal.GetStartPosition();
	while (pos != NULL)
	{
		//pInfo = *iter;
		pInfo = m_mapTerminal.GetNextValue(pos);
		// 감지된 단말기도 동일하게 모든 단말기에게 보냄
		//if(pInfo->TerminalID != tid) // 자신은 제외  
		//{
			if( (range == 2) || (range == 1 && strOfficeCode == pInfo->officeCode) ) // 전체 || 동일사업장 범위
			{
				// 데이타 완성 ==> 전송
				ph.TerminalID = pInfo->TerminalID;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성

				pMain->m_pTerminalPool->SendPacketToTerminalWithID(pInfo->TerminalID, ph);
			}
		//}
	}
	LeaveCriticalSection(&m_cs);

	return;
}

// 단말기 다운로드 커맨드 생성 ==> 사용자 ID기준
bool CTerminal::CreateCommandForInsertUser(CMainFrame& rMain, long uid, long process, LPCSTR accessGroup, LPCSTR officeCode)
{
	USER_DATA * pUserData;
	pUserData = rMain.m_pUser->GetUserWithID(uid);
	if(pUserData == NULL)
	{
		message_output("Fail to get User_Data for Create Command(User).!!!", uid);
		return false;
	}
	USER_DATA UserData;
	memcpy(&UserData, pUserData, sizeof(USER_DATA)); // UserData 복사본 만들어 사용함(현재의 값이 최종임)

	// User Info 완성
	PK_USER_INFO pkUserInfo;
	memset(&pkUserInfo, 0, sizeof PK_USER_INFO);

	// 사용자 정보 생성
	if(!MakeUserInfo(&UserData, &pkUserInfo))
	{
		message_output("Fail to MakeUserInfo for Create Download Command(User).!!!", uid);
		return false;
	}

	// 인증수단 자료 생성
	BYTE AuthData[SOCKET_BUFFSIZE];
	int  AuthDataLen = MakeExtraData(rMain, uid, AuthData);
	int  _AuthDataLen = AuthDataLen;
	if(AuthDataLen < 0)
	{
		message_output("Fail to MakeExtraData for Create Download Command(User).!!!", uid);
		return false;
	}

	int nMultiPacket = 0, _nMultiPacket = 0;
#ifdef _AC7000_MULTI
	// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
	int faceLen = 0;
	memset(FaceData, 0, sizeof(FaceData));
	faceLen  = MakeFaceData(uid, NULL, FaceData);

	int nPacketSize = (EXTRA_DATASIZE) / 2 + 10000;
	if(faceLen > 0)
	{
		nMultiPacket = faceLen / nPacketSize;
		if(faceLen % nPacketSize) nMultiPacket++;
	}

#endif

	bool bResult = true;

	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = 0;	// 추후 생성
	cmdDown.uid = uid;
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음

	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x01; // User Insert ==>나중에 완성
	ph.Param3[1] = 0x01; // Overwrite ==> 나중에 완성
	memcpy(ph.ErrorCode, "0000", 4);

	// Terminal 리스트 생성(정상적인 고정식 단말기만)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos0 = m_mapTerminal.GetStartPosition();
	while (pos0 != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
			memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
			lstTerminal.AddTail(pTerminalData);
		}
	}
	LeaveCriticalSection(&m_cs);

//	theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	POSITION	pos;
	// 임시 저장소로 사용한다. 얼굴인증을 지원하지 않는  단말기에서 AuthTypeEx를 초기화 하기 때문에 다음 단말기부터 얼굴 데이터 전송이 안됨. // by 이재우 2015.02.04
	BYTE		tmpAuthTypeEx=pkUserInfo.AuthTypeEx;	
	//int         tmpnMultiPacket= nMultiPacket; // 위와 같은 이유

	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pkUserInfo.AuthTypeEx = tmpAuthTypeEx;

		// 2016.03.01 이재우 추가
		_nMultiPacket = nMultiPacket;
		_AuthDataLen = AuthDataLen;

		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			ph.Command = CMD_SEND_USER3;
			cmdDown.cmd = CMD_SEND_USER3;
			ph.Param3[0] = 0x01; // Insert

			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;

			long downloadType = 0; // 다운로드 타입 ==> 0:삭제(불가), 1:추가(일반), 2:추가(Admin)
			if(!CheckValidAccess(cmdDown.tid, uid, accessGroup, &downloadType))
			{
				message_output("Fail to check for Create Download Command(User).!!!", uid);
				bResult = false;
				break;
			}

			if(downloadType == 0) //  출입불가(사용자 삭제)
			{
				ph.Param3[0] = 0x02; // User Delete
				cmdDown.dataLen = sizeof(PACKET_HEADER); // 삭제시는 패킷만 보냄
				/* 아래 코드는 심각한 버그
				ph.ExtraDataLen = 0;
				nMultiPacket = 0;		//20150805
				AuthDataLen = 0;
				*/
				_nMultiPacket = 0;
				_AuthDataLen = 0;
			}
			else // 출입허용(사용자 추가)
			{
				// User Info 완성
				if(downloadType == 2) pkUserInfo.Property.admin = 1; // 단말기 관리자
				else pkUserInfo.Property.admin = 0; // 일반 사용자			// 일반사용자 변환하지 않아 관리자로 추가되는 현상 160726 otk
				if(pkUserInfo.Property_Ex.face == 0) _nMultiPacket = 0;			
				//if(pkUserInfo.AuthTypeEx > 0 && pTerminalData->AuthType.Face == 0)
				if (pkUserInfo.Property_Ex.face == 1 && pTerminalData->AuthProperty.Face == 0)
				{
					// 얼굴인증을 지원하지 않는 단말기에는 얼굴 데이터를 보내지 않는다.
					//GetUserPropertyFromAuthTypeEx(&pkUserInfo);
					pkUserInfo.AuthTypeEx = 0; // AuthtypeEx > 0 인경우 단말기에서는 Property는 무시되기 때문이다.
					_nMultiPacket = 0;

					if(pkUserInfo.Property.card+pkUserInfo.Property.finger+pkUserInfo.Property.password+pkUserInfo.Property.fpcard+pkUserInfo.Property_Ex.mobilekey == 0)
					{
						// 인증 수단이 없는 경우 삭제 처리
						ph.Param3[0] = 0x02; // User Delete
						cmdDown.dataLen = sizeof(PACKET_HEADER); // 삭제시는 패킷만 보냄
						//ph.ExtraDataLen = 0;
						_AuthDataLen = 0;
						//if(theApp.bDebugCommandDown) message_output("Add Command(Delete User)", cmdDown.tid, cmdDown.uid);
					}
				}
				//hwang : 20150601 얼굴지원 단말기에서 얼굴데이터가 있는 사용자가 FA 연관없는 인증수단을 선택시 얼굴데이터 내리지 않음.
// 				else if(pTerminalData->AuthType.Face == 0 && pkUserInfo.Property_Ex.face == 0)
// 				{
// 					_nMultiPacket = 0;
// 				}
				//~hwang

				if(ph.Param3[0] != 0x02) // User Delete
				{
					memcpy(&cmdData[sizeof(PACKET_HEADER)], &pkUserInfo, sizeof(PK_USER_INFO));
					cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
					memcpy(&cmdData[cmdDown.dataLen], AuthData, _AuthDataLen);
					cmdDown.dataLen += _AuthDataLen;
					//ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);

					ph.Param3[0] = 0x01; // User Insert
					ph.Param3[1] = 0x01; // Overwrite
					//if(theApp.bDebugCommandDown) message_output("Add Command(Insert User)", cmdDown.tid, cmdDown.uid);
				}
			}

			// 패킷 데이타 완성 ==> 저장
			if(ph.Param3[0] == 0x02) ph.ExtraDataLen = 0;
			else ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);

			ph.Param3[5] = _nMultiPacket;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

// 			//////////////
// 			CString strMsg;
// 			strMsg.Format("Tid:[%d], UID:[%d], cmd:[%d], index:[%d]", cmdDown.tid, cmdDown.uid, cmdDown.cmd, cmdDown.index);
// 			message_output(strMsg);
// 			///////////////

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode == RSP_OK)
			{

#ifdef _AC7000_MULTI
				// 얼굴 데이터를 별도로 보낸다.
				if(faceLen > 0 && pkUserInfo.Property_Ex.face == 1)
				{
					int tempFaceLen = faceLen;
					int idx = 0;
					for(int i = _nMultiPacket; i > 0; i --)
					{
						ph.Command = CMD_SEND_USER3_FACE; //CMD_SEND_USER3;
						cmdDown.cmd = CMD_SEND_USER3_FACE;
						cmdDown.dataLen = sizeof(PACKET_HEADER); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
						ph.Param2 = i - 1;

						int extraLen = 0;
						if(tempFaceLen > nPacketSize)
						{
							extraLen = nPacketSize;
							tempFaceLen = tempFaceLen - nPacketSize;
						}
						else
						{
							extraLen = tempFaceLen;
						}
						memcpy(&cmdData[cmdDown.dataLen], &FaceData[idx], extraLen);
						cmdDown.dataLen += extraLen;
						ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);
						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
						ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
						memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

						cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;
						cmdDown.cmd = CMD_SEND_USER3_FACE;

// 						//////////////
// 						CString strMsg;
// 						strMsg.Format("Tid:[%d], UID:[%d], cmd:[%d], index:[%d]", cmdDown.tid, cmdDown.uid, cmdDown.cmd, cmdDown.index);
// 						message_output(strMsg);
// 						///////////////

						retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
								"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
								"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
								"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
								"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
								"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
								"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
								"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
								"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
								"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
								"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
						if(retCode != RSP_OK)
						{
							bResult = false; 
							message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User Face).!!!"), uid);
						}
						idx += ph.ExtraDataLen;
					}
				}
#endif
			}
			else
			{
				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
				break;
			}
		}

		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	if(bResult)
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_COMMIT);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	else
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_ROLLBACK);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

bool CTerminal::CreateCommandForDeleteUser(CMainFrame& rMain, long uid)
{
	bool bResult = true;

	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];
	
	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.uid = uid;
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	cmdDown.dataLen = sizeof(PACKET_HEADER); // 데이타는 추후 완성해서 삽입

	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x02; // User Delete
	memcpy(ph.ErrorCode, "0000", 4);

	ph.ExtraDataLen = 0;
	ph.ExtraCheckSum = 0;

	// Terminal 리스트 생성( 정상적인 고정식 단말기만 생성)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos0 = m_mapTerminal.GetStartPosition();
	while (pos0 != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
			memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
			lstTerminal.AddTail(pTerminalData);
		}
	}
	LeaveCriticalSection(&m_cs);


//	theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	POSITION	pos;
	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// 데이타 완성 ==> 저장
			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	if(bResult)
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_COMMIT);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	else
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_ROLLBACK);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

// 단말기 다운로드 커맨드 생성 ==> 사용자 ID기준
bool CTerminal::CreateCommandForInsertBlacklist(CMainFrame& rMain, long uid)
{
	// uid 는 지정되어서 옴
	// 모든 단말기 대상으로 블랙리스트 사용자 전송
	USER_DATA *pUserData;
	pUserData = rMain.m_pUser->GetUserWithID(uid);
	if(pUserData == NULL)
	{
		message_output("Fail to get UserData for Command(InsertBlacklist).!!!", uid);
		return false;
	}
	USER_DATA UserData;
	memcpy(&UserData, pUserData, sizeof(USER_DATA)); // UserData 복사본 만들어 사용함(현재의 값이 최종임)

	// User Info 완성
	PK_USER_INFO pkUserInfo;
	memset(&pkUserInfo, 0, sizeof PK_USER_INFO);

	// 사용자 정보 생성
	if(!MakeUserInfo(&UserData, &pkUserInfo))
	{
		message_output("Fail to make UserInfo for Command(InsertBlacklist).!!!", uid);
		return false;
	}

	// 인증수단 자료 생성
	BYTE	AuthData[SOCKET_BUFFSIZE];
	int		AuthDataLen = MakeExtraData(rMain, uid, AuthData);
	int		_AuthDataLen = AuthDataLen;

	if(AuthDataLen < 0)
	{
		message_output("Fail to make ExtraData for Command(InsertBlacklist).!!!", uid);
		return false;
	}

	int nMultiPacket = 0, _nMultiPacket = 0;
#ifdef _AC7000_MULTI
	// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
	int faceLen = 0;
	memset(FaceData, 0, sizeof(FaceData));
	faceLen  = MakeFaceData(uid, NULL, FaceData);
	
	int nPacketSize = (EXTRA_DATASIZE) / 2 + 10000;
	if(faceLen > 0)
	{
		nMultiPacket = faceLen / nPacketSize;
		if(faceLen % nPacketSize) nMultiPacket++;
	}
#endif
		
	bool bResult = true;

	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = 0;	// 추후 생성
	cmdDown.uid = uid;
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음

	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x01; // User Insert ==>나중에 완성
	ph.Param3[1] = 0x01; // Overwrite ==> 나중에 완성
	memcpy(ph.ErrorCode, "0000", 4);

	// Terminal 리스트 생성(정상적인 고정식 단말기만 리스트 작성)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos0 = m_mapTerminal.GetStartPosition();
	while (pos0 != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
			memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
			lstTerminal.AddTail(pTerminalData);
		}
	}
	LeaveCriticalSection(&m_cs);

//	theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	POSITION	pos;
	// 임시 저장소로 사용한다. 얼굴인증을 지원하지 않는  단말기에서 AuthTypeEx를 초기화 하기 때문에 다음 단말기부터 얼굴 데이터 전송이 안됨. // by 이재우 2015.02.04
	BYTE		_AuthTypeEx=pkUserInfo.AuthTypeEx;	
	//int         tmpnMultiPacket= nMultiPacket; // 위와 같은 이유

	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pkUserInfo.AuthTypeEx = _AuthTypeEx;
		_nMultiPacket = nMultiPacket;
		_AuthDataLen = AuthDataLen;

		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			ph.Command = CMD_SEND_USER3;
			cmdDown.cmd = CMD_SEND_USER3;
			ph.Param3[0] = 0x01; // Insert

			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;
			
			long downloadType = 1; // 모든 블랙리스트는 일반사용자 추가커맨드(인증에서 실패처리됨)0:삭제(불가), 1:추가(일반), 2:추가(Admin)
			
			// User Info 완성
			if(downloadType == 2) pkUserInfo.Property.admin = 1; // 단말기 관리자
			if(pkUserInfo.Property_Ex.face == 0) _nMultiPacket = 0;			
			//if(pkUserInfo.AuthTypeEx > 0 && pTerminalData->AuthType.Face == 0)
			if (pkUserInfo.Property_Ex.face == 1 && pTerminalData->AuthProperty.Face == 0)
			{
				// 얼굴인증을 지원하지 않는 단말기에는 얼굴 데이터를 보내지 않는다.
				//GetUserPropertyFromAuthTypeEx(&pkUserInfo);
				pkUserInfo.AuthTypeEx = 0;
				_nMultiPacket = 0;
				if(pkUserInfo.Property.card+pkUserInfo.Property.finger+pkUserInfo.Property.password+pkUserInfo.Property.fpcard+pkUserInfo.Property_Ex.mobilekey == 0)
				{
					// 인증 수단이 없는 경우 삭제 추리
					ph.Param3[0] = 0x02; // User Delete
					cmdDown.dataLen = sizeof(PACKET_HEADER); // 삭제시는 패킷만 보냄
					//ph.ExtraDataLen = 0;
					_AuthDataLen = 0;
				}
			}
			//hwang : 20150601 얼굴지원 단말기에서 얼굴데이터가 있는 사용자가 FA 연관없는 인증수단을 선택시 얼굴데이터 내리지 않음.
// 			else if(pTerminalData->AuthType.Face == 0 && pkUserInfo.Property_Ex.face == 0)
// 			{
// 				_nMultiPacket = 0;
// 			}
			//~hwang

			if(ph.Param3[0] != 0x02) // User Delete
			{
				memcpy(&cmdData[sizeof(PACKET_HEADER)], &pkUserInfo, sizeof(PK_USER_INFO));
				cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
				memcpy(&cmdData[cmdDown.dataLen], AuthData, _AuthDataLen);
				cmdDown.dataLen += _AuthDataLen;
				//ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);

				ph.Param3[0] = 0x01; // User Insert
				ph.Param3[1] = 0x01; // Overwrite
			}

			// 패킷 데이타 완성 ==> 저장
			if(ph.Param3[0] == 0x02) ph.ExtraDataLen = 0;
			else ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);

			ph.Param3[5] = _nMultiPacket;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
#ifdef _AC7000_MULTI
				// 얼굴 데이터를 별도로 보낸다.
				if(faceLen > 0 && pkUserInfo.Property_Ex.face == 1)
				{
					int idx = 0;
					for(int i = _nMultiPacket; i > 0; i --)
					{
						ph.Command = CMD_SEND_USER3_FACE; //CMD_SEND_USER3;
						cmdDown.cmd = CMD_SEND_USER3_FACE;
						//cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
						cmdDown.dataLen = sizeof(PACKET_HEADER);
						ph.Param2 = i - 1;

						int extraLen = 0;
						if(faceLen > nPacketSize)
						{
							extraLen = nPacketSize;
							faceLen = faceLen - nPacketSize;
						}
						else
						{
							extraLen = faceLen;
						}
						memcpy(&cmdData[cmdDown.dataLen], FaceData, extraLen);
						cmdDown.dataLen += extraLen;
						ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);
						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
						ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
						memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

						cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;
						cmdDown.cmd = CMD_SEND_USER3_FACE;
						retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
								"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
								"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
								"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
								"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
								"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
								"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
								"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
								"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
								"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
								"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
						if(retCode != RSP_OK)
						{
							bResult = false;
							message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User Face).!!!"), uid);
						}
						idx += ph.ExtraDataLen;
					}
				}
#endif
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	if(bResult)
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_COMMIT);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	else
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_ROLLBACK);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

bool CTerminal::CreateCommandForDeleteBlacklist(CMainFrame& rMain, long uid)
{
	bool bResult = true;

	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];
	
	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.uid = uid;
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	cmdDown.dataLen = sizeof(PACKET_HEADER); // 데이타는 추후 완성해서 삽입

	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x02; // User Delete
	memcpy(ph.ErrorCode, "0000", 4);

	ph.ExtraDataLen = 0;
	ph.ExtraCheckSum = 0;

	// Terminal 리스트 생성(정상 고정식만 생성)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;

	EnterCriticalSection(&m_cs);
	//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	//for (; iter != m_lstTerminal.end(); *iter++)
	POSITION pos0 = m_mapTerminal.GetStartPosition();
	while (pos0 != NULL)
	{
		//TERMINAL_INFO* pTerminal = *iter;
		TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
			memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
			lstTerminal.AddTail(pTerminalData);
		}
	}
	LeaveCriticalSection(&m_cs);


//	theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	POSITION	pos;
	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// 데이타 완성 ==> 저장
			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	if(bResult)
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_COMMIT);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	else
	{
//		theApp.udbCmd.dbExecuteTransact(SQL_ROLLBACK);
//		theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

// Timezone Data 단말기 다운로드 커맨드 생성
bool CTerminal::CreateCommandForTimezoneData(CMainFrame& rMain, long tid, BYTE *pTZ, long lenTZ)
{
	// Terminal 리스트 생성(정상적인 고정식 단말기만)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;
	if(tid > 0) // 지정 단말기
	{
		EnterCriticalSection(&m_cs);
//		list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
//		for (; iter != m_lstTerminal.end(); *iter++)
//		{
			TERMINAL_INFO* pTerminal = NULL;
//			if(pTerminal != NULL && pTerminal->TerminalID == tid)
			if (m_mapTerminal.Lookup(tid, pTerminal) == true)
			{
				if(pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
				{
					pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
					memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
					lstTerminal.AddTail(pTerminalData);
				}
//				break;
			}
//		}
		LeaveCriticalSection(&m_cs);
	}
	else // 전체단말기
	{
		EnterCriticalSection(&m_cs);
		//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
		//for (; iter != m_lstTerminal.end(); *iter++)
		POSITION pos0 = m_mapTerminal.GetStartPosition();
		while (pos0 != NULL)
		{
			//TERMINAL_INFO* pTerminal = *iter;
			TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
			if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
			{
				pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
				memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
				lstTerminal.AddTail(pTerminalData);
			}
		}
		LeaveCriticalSection(&m_cs);
	}

	bool bResult = true;
	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = 0;	// 추후 생성
	cmdDown.uid = 0;
	cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	memcpy(&cmdData[sizeof(PACKET_HEADER)], pTZ, lenTZ);
	cmdDown.dataLen = sizeof(PACKET_HEADER) + lenTZ; // 패킷해더 + Timezone Data
	
	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param2 = (lenTZ / sizeof(TIMEZONE)); // nCount
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x00; // Timezone
	ph.ExtraDataLen = lenTZ;
	memcpy(ph.ErrorCode, "0000", 4);

	POSITION	pos;
	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
			cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
			ph.Param3[0] = 0x01; // Set
			ph.Param3[1] = 0x00; // Timezone

			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;

			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{

				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(ACCESS-Timezone).!!!"));
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	return bResult;
}

// Hodiday Data 단말기 다운로드 커맨드 생성
bool CTerminal::CreateCommandForHolidayData(CMainFrame& rMain, long tid, BYTE *pHD, long lenHD)
{
	// Terminal 리스트 생성(정상적인 고정식 단말기만)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;
	if(tid > 0) // 지정 단말기
	{
		EnterCriticalSection(&m_cs);
//		list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
//		for (; iter != m_lstTerminal.end(); *iter++)
//		{
			TERMINAL_INFO* pTerminal = NULL;
//			if(pTerminal != NULL && pTerminal->TerminalID == tid)
			if (m_mapTerminal.Lookup(tid, pTerminal) == true)
			{
				if(pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
				{
					pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
					memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
					lstTerminal.AddTail(pTerminalData);
				}
//				break;
			}
//		}
		LeaveCriticalSection(&m_cs);
	}
	else // 전체단말기
	{
		EnterCriticalSection(&m_cs);
		//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
		//for (; iter != m_lstTerminal.end(); *iter++)
		POSITION pos0 = m_mapTerminal.GetStartPosition();
		while (pos0 != NULL)
		{
			//TERMINAL_INFO* pTerminal = *iter;
			TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
			if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
			{
				pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
				memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
				lstTerminal.AddTail(pTerminalData);
			}
		}
		LeaveCriticalSection(&m_cs);
	}


	bool bResult = true;
	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = 0;	// 추후 생성
	cmdDown.uid = 0;
	cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	memcpy(&cmdData[sizeof(PACKET_HEADER)], pHD, lenHD);
	cmdDown.dataLen = sizeof(PACKET_HEADER) + lenHD; // 패킷해더 + Holiday Data
	
	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param2 = (lenHD / sizeof(HOLIDAYS)); // nCount
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x01; // Holiday
	ph.ExtraDataLen = lenHD;
	memcpy(ph.ErrorCode, "0000", 4);

	POSITION	pos;
	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
			cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
			ph.Param3[0] = 0x01; // Set
			ph.Param3[1] = 0x01; // Holiday

			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;

			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{

				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(ACCESS-Timezone).!!!"));
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	return bResult;
}

// AccessTime Data단말기 다운로드 커맨드 생성
bool CTerminal::CreateCommandForAccessTimeData(CMainFrame& rMain, long tid, BYTE *pAT, long lenAT)
{
	// Terminal 리스트 생성(정상적인 고정식 단말기만)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;
	if(tid > 0) // 지정 단말기
	{
		EnterCriticalSection(&m_cs);
//		list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
//		for (; iter != m_lstTerminal.end(); *iter++)
//		{
			TERMINAL_INFO* pTerminal = NULL;
//			if(pTerminal != NULL && pTerminal->TerminalID == tid)
			if (m_mapTerminal.Lookup(tid, pTerminal) == true)
			{
				if(pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
				{
					pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
					memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
					lstTerminal.AddTail(pTerminalData);
				}
//				break;
			}
//		}
		LeaveCriticalSection(&m_cs);
	}
	else // 전체단말기
	{
		EnterCriticalSection(&m_cs);
		//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
		//for (; iter != m_lstTerminal.end(); *iter++)
		POSITION pos0 = m_mapTerminal.GetStartPosition();
		while (pos0 != NULL)
		{
			//TERMINAL_INFO* pTerminal = *iter;
			TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
			if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
			{
				pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
				memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
				lstTerminal.AddTail(pTerminalData);
			}
		}
		LeaveCriticalSection(&m_cs);
	}


	bool bResult = true;
	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = 0;	// 추후 생성
	cmdDown.uid = 0;
	cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	memcpy(&cmdData[sizeof(PACKET_HEADER)], pAT, lenAT);
	cmdDown.dataLen = sizeof(PACKET_HEADER) + lenAT; // 패킷해더 + AccessTime Data
	
	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param2 = (lenAT / sizeof(ACCESSCTRL_TIME)); // nCount
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x02; // AcccessTime
	ph.ExtraDataLen = lenAT;
	memcpy(ph.ErrorCode, "0000", 4);

	POSITION	pos;
	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
			cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
			ph.Param3[0] = 0x01; // Set
			ph.Param3[1] = 0x02; // AcccessTime

			cmdDown.tid = ph.TerminalID = pTerminalData->TerminalID;

			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
			ph.ExtraCheckSum = GetExtraCheckSum(&cmdData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{

				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(ACCESS-Timezone).!!!"));
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	return bResult;
}

// AccessGroup코드만 공용사용하고 출입그룹내 AccessTime 코드는 단말기마다 달라짐
// 각 단말기마다 다운로드 커맨드 완성시킴(단말기마다 전송데이타 달라짐)
bool CTerminal::CreateCommandForAccessGroupData(CMainFrame& rMain, long tid, BYTE *pAG, long lenAG)
{
	// Terminal 리스트 생성(정상적인 고정식 단말기만)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;
	if(tid > 0) // 지정 단말기
	{
		EnterCriticalSection(&m_cs);
//		list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
//		for (; iter != m_lstTerminal.end(); *iter++)
//		{
			TERMINAL_INFO* pTerminal = NULL;
//			if(pTerminal != NULL && pTerminal->TerminalID == tid)
			if (m_mapTerminal.Lookup(tid, pTerminal) == true)
			{
				if(pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
				{
					pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
					memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
					lstTerminal.AddTail(pTerminalData);
				}
//				break;
			}
//		}
		LeaveCriticalSection(&m_cs);
	}
	else // 전체단말기
	{
		EnterCriticalSection(&m_cs);
		//list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
		//for (; iter != m_lstTerminal.end(); *iter++)
		POSITION pos0 = m_mapTerminal.GetStartPosition();
		while (pos0 != NULL)
		{
			//TERMINAL_INFO* pTerminal = *iter;
			TERMINAL_INFO* pTerminal = m_mapTerminal.GetNextValue(pos0);
			if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
			{
				pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
				memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
				lstTerminal.AddTail(pTerminalData);
			}
		}
		LeaveCriticalSection(&m_cs);
	}


	int nCount = lenAG / sizeof(ACCESS_GROUP_C);

	bool bResult = true;
	// Data 완성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = 0;	// 추후 생성
	cmdDown.uid = 0;
	cmdDown.cmd = 0x42;  //  CMD_SEND_ACCESSINFO
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	
	// Packet Data 는 실제 저장시 생성(단말기 ID 모름)
	DWORD dwError = 0, dwLen = 0;

	POSITION	pos;
	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.GetAt(pos);
		if(pTerminalData)
		{
			for(int i = 0; i < nCount; i ++)
			{
				// Access Group에 포함 된 Access Time Code list 작성
				char szQuery[1024];
				char szCode[SIZE_CODE4+1]={0,};
				char szAreaCode[SIZE_CODE4+1]={0,};
				char szAccessTime[MAX_ACU_DOOR][SIZE_CODE4+1]={0,};
				memcpy(szCode, &pAG[sizeof(ACCESS_GROUP_C)*i], SIZE_CODE4);
				//L_Type == 1 : Access Area만 조회
				sprintf(szQuery, "Where a.C_Code='%s' and a.L_Type=1 and a.C_AccessCode=b.C_Code and a.C_AccessCode=c.C_Code and b.L_TID=%d", szCode, pTerminalData->TerminalID);

				dwError = theApp.udbCmd.dbFetchRead("iAccessGroup a, iAccessArea b, cAccessArea c", 5, szQuery,
					"c.C_Code", COL_CHAR, szAreaCode, sizeof szAreaCode, &dwLen,
					"c.C_AccessTime", COL_CHAR, szAccessTime[0], sizeof szAccessTime[0], &dwLen,
					"c.C_AccessTime2", COL_CHAR, szAccessTime[1], sizeof szAccessTime[1], &dwLen,
					"c.C_AccessTime3", COL_CHAR, szAccessTime[2], sizeof szAccessTime[2], &dwLen,
					"c.C_AccessTime4", COL_CHAR, szAccessTime[3], sizeof szAccessTime[3], &dwLen); // Access Area Code

				if(RSP_OK == dwError)
				{
					int j = 0;
					while(theApp.udbCmd.dbFetchGet() == RSP_OK)
					{
						// 해당 단말기에 전송할 그룹에 포함된 출입구역 개수 만큼 반복. 출입 구역당 최대 4개(Door개수) 의 출입 시간 갖음.
						memcpy(&pAG[(i*sizeof(ACCESS_GROUP_C))+(j*4+4)], szAccessTime[0], SIZE_CODE4);
						memcpy(&pAG[(i*sizeof(ACCESS_GROUP_C))+(j*4+8)], szAccessTime[1], SIZE_CODE4);
						memcpy(&pAG[(i*sizeof(ACCESS_GROUP_C))+(j*4+12)], szAccessTime[2], SIZE_CODE4);
						memcpy(&pAG[(i*sizeof(ACCESS_GROUP_C))+(j*4+16)], szAccessTime[3], SIZE_CODE4);
						break; // 2013.4.12 이재우 수정.
					}
				}
				theApp.udbCmd.dbFetchEnd();
			}

			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			PACKET_HEADER ph;
			memset(&ph, 0x00, sizeof PACKET_HEADER);
			ph.Start = START_MARK; // START_MARK;
			ph.Command = 0x42;  //  CMD_SEND_ACCESSINFO
			ph.ClientID = 0; // 서버에서 다운
			ph.TerminalID = pTerminalData->TerminalID;
			ph.Param2 = nCount; // nCount(lenAG / sizeof(ACCESS_GROUP_C))
			ph.Param3[0] = 0x01; // Set
			ph.Param3[1] = 0x03; // AcccessGroup
			memcpy(ph.ErrorCode, "0000", 4);
			ph.ExtraDataLen = lenAG;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)pAG, ph.ExtraDataLen);

			cmdDown.tid = pTerminalData->TerminalID;
			memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성
			memcpy(&cmdData[sizeof(PACKET_HEADER)], pAG, lenAG);
			cmdDown.dataLen = sizeof(PACKET_HEADER) + lenAG; // 패킷해더 + AccessGroup Data

			cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
						"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
						"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
						"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
						"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
						"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
						"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
						"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
						"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
						"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
						"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
			if(retCode != RSP_OK)
			{

				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(ACCESS-Timezone).!!!"));
				break;
			}
		}
		lstTerminal.GetNext(pos);
	}

	// Terminal List 메모리 해제
	while(!lstTerminal.IsEmpty()) // Remove ALL
	{
		pTerminalData = (TERMINAL_INFO*)lstTerminal.RemoveTail();
		if(pTerminalData != NULL) free(pTerminalData);
	}

	return bResult;
}


// Terminal.cpp: implementation of the CTerminal class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "CmdProcess.h"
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
		m_lstTerminal.push_back(pInfo);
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

	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); )
	{
		TERMINAL_INFO* pTerminal = *iter;
		if(pTerminal->TerminalID == TerminalID)
		{
			m_TerminalPool->DeAllocate(pTerminal);
			iter = m_lstTerminal.erase(iter);
		}
		else
		{
			*iter++;
		}
	}

	LeaveCriticalSection(&m_cs);
}

long CTerminal::GetInfoCount()
{
	long nCount = 0;
	EnterCriticalSection(&m_cs);

	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++) nCount++;
	LeaveCriticalSection(&m_cs);
	return nCount;
}

TERMINAL_INFO* CTerminal::Find(long TerminalID)
{
	TERMINAL_INFO* pInfo = NULL;

	EnterCriticalSection(&m_cs);
	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
		if(pTerminal->TerminalID == TerminalID)
		{
			pInfo = pTerminal;
			break;
		}
	}
	LeaveCriticalSection(&m_cs);
	return pInfo;
}


void CTerminal::Clear(void)
{
	EnterCriticalSection(&m_cs);

	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
		m_TerminalPool->DeAllocate(pTerminal);
	}
	m_lstTerminal.clear();

	LeaveCriticalSection(&m_cs);
}

long CTerminal::GetBlankTerminalID()
{
	EnterCriticalSection(&m_cs);
	
	vector<long> vctTerminalID;
	BOOL IsFindID = FALSE;

	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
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


// 단말기 다운로드 커맨드 생성 ==> 사용자 ID기준
bool CTerminal::CreateCommandForInsertUser(CMainFrame& rMain, long uid, long process, LPCSTR accessGroup, LPCSTR officeCode)
{
	BOOL bRet = TRUE;
	USER_DATA UserData; memset(&UserData, 0, sizeof(USER_DATA));

#ifdef _USE_MEMDB
	/*
	 *_USE_MEMDB(사용안함) 정의는 사용자 정보를 메모리 DB로부터 가져와서 처리하는 방식.
	  <단점> 
	   -메모리 DB Sync 문제 발생으로 사용자를 단말로 전송 시 Sync 문제 해결을 위해 적정 시간을 Sleep하여야 하기 때문에 대용량 사용자 전송시 누적 지연 발생
      <개선방안> 
	   -단말기 정보 변경 시에는 속도 개선을 위해 메모리 DB로 부터 전송을 시도하며, 사용자 정보 변경 시에는 그 때마다 DB로 부터 읽어 전송함.
	    이 방법은 메모리 DB를 사용 하지 않기 때문에 Sync 문제가 없기 때문에 Sleep 필요 없음.
	*/
	USER_DATA * pUserData;
	pUserData = rMain.m_pUser->GetUserWithID(uid);
	if(pUserData == NULL)
	{
		message_output("Fail to get User_Data for Create Command(User).!!!", uid);
		return false;
	}

	if(theApp.m_bDebugMessage)
	{
		if(memcmp(pUserData->UserInfo.Authority.AccessGroup, accessGroup, 4) != 0)
		{
			message_output("[sync test] 사용자 그룹 데이터 상이함", uid);
		}
	}

	memcpy(&UserData, pUserData, sizeof(USER_DATA)); // UserData 복사본 만들어 사용함(현재의 값이 최종임)
#else
	bRet = GetUserInfoFromDB(uid, &UserData);
	if(bRet == FALSE) return bRet;
// 	switch(process)		//by cider
// 	{
// 		case JOB_PROC_INSERT:
// 			rMain.m_pUser->Add(&UserData); 
// 			break;
// 		case JOB_PROC_MODIFY:
// 		case JOB_PROC_BLACKLIST:
// 		case JOB_PROC_RELEASE:
// 			rMain.m_pUser->Modify(&UserData);
// 			break;
// 	}

#endif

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
	BYTE	AuthData[SOCKET_BUFFSIZE];
	int		AuthDataLen = MakeExtraData(rMain, uid, AuthData, &UserData);
	int		_AuthDataLen = AuthDataLen;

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

	if (faceLen <= 20034 || pkUserInfo.AuthTypeEx <= 0 || faceLen > 72298)	// by cider  사진 1장 템플릿
	{
		if (faceLen > 72298) message_output("faceLen > 72298", uid, faceLen);
		faceLen = 0;
	}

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
	cmdDown.cid = theApp.m_cid; // 서버에서 다운  by cider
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
	ph.ClientID = theApp.m_cid; // 서버에서 다운
	ph.TerminalID = 0; // 나중삽입 ==> CheckSum 완성
	ph.Param1 = uid;
	ph.Param3[0] = 0x01; // User Insert ==>나중에 완성
	ph.Param3[1] = 0x01; // Overwrite ==> 나중에 완성
	memcpy(ph.ErrorCode, "0000", 4);

	// Terminal 리스트 생성(정상적인 고정식 단말기만)
	CPtrList lstTerminal; TERMINAL_INFO *pTerminalData;

	EnterCriticalSection(&m_cs);
	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			// 사업장 별로 내려보는건 커스커마이징 일때만 사용 확인 예정 일단 현장대응 부터 - 191209 otk
			//if (strcmp(pTerminal->officeCode, UserData.UserInfo.Office) != 0)		//다른 점포는 안내림 by cider 
			//{
			//	continue;
			//}

			if(theApp.m_sc.AutoDownOnlyConnTerminal)
			{
				CTerminalSocket* terminal = rMain.m_pTerminalPool->FindWithID(pTerminal->TerminalID);
				if(terminal == NULL) continue;
			}

			pTerminalData = (TERMINAL_INFO*)malloc(sizeof(TERMINAL_INFO));
			memcpy(pTerminalData, pTerminal, sizeof(TERMINAL_INFO));
			lstTerminal.AddTail(pTerminalData);
		}
	}
	LeaveCriticalSection(&m_cs);

//	theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	POSITION	pos;
	// 임시 저장소로 사용한다. 얼굴인증을 지원하지 않는  단말기에서 AuthTypeEx를 초기화 하기 때문에 다음 단말기부터 얼굴 데이터 전송이 안됨. // by 이재우 2015.02.04
	BYTE		_AuthTypeEx = pkUserInfo.AuthTypeEx;	
	//int         tmpnMultiPacket= nMultiPacket; // 위와 같은 이유

	for(pos=lstTerminal.GetHeadPosition(); pos != NULL; )
	{
		pkUserInfo.AuthTypeEx = _AuthTypeEx;
		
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
			//if(!CheckValidAccess(cmdDown.tid, uid, accessGroup, &downloadType))    
			if(!CheckValidAccess(cmdDown.tid, uid, UserData.UserInfo.Authority.AccessGroup, &downloadType))		//by cider   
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
				if(pkUserInfo.Property_Ex.face == 0) _nMultiPacket = 0;			
				//if(pkUserInfo.AuthTypeEx > 0 && pTerminalData->AuthType.Face == 0)
				if(pkUserInfo.Property_Ex.face == 1 && pTerminalData->AuthProperty.Face == 0)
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
				/*
				else if(pTerminalData->AuthType.Face == 0 && pkUserInfo.Property_Ex.face == 0)
				{
					_nMultiPacket = 0;
				}
				*/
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
// 			if(memcmp(pUserData->UserInfo.Authority.AccessGroup, "W001", 4) != 0)
// 			{
// 				int a = 0;
// 			}
			
			// 이전 데이터 삭제 by cider
			CString strQ;
			strQ.Format("delete from tCommandDown where L_UID = %d and L_TID = %d", cmdDown.uid, cmdDown.tid);
			BYTE retVal = theApp.udbMain.dbExecuteQuery(strQ);

			// tCommandDown 테이블에 레코드삽입
			BYTE retCode = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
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

						retCode = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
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
							message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(User Face).!!!"), uid);
						}
						idx += ph.ExtraDataLen;
					}
				}
#endif
			}
			else
			{
				bResult = false;
				message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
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

bool CTerminal::CreateCommandForDeleteUser(CMainFrame& rMain, long uid, LPCSTR officeCode)
{
	bool bResult = true;

#ifndef _USE_MEMDB
	rMain.m_pUser->Delete(uid);
#endif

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
	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
		//if (strcmp(pTerminal->officeCode, officeCode) == 0)		//by cider 부처코드 같은 경우는 삭제안함
		//{
		//	continue;
		//}

		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			if(theApp.m_sc.AutoDownOnlyConnTerminal)
			{
				CTerminalSocket* terminal = rMain.m_pTerminalPool->FindWithID(pTerminal->TerminalID);
				if(terminal ==NULL) continue;
			}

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
			BYTE retCode = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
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
				message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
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
bool CTerminal::CreateCommandForInsertBlacklist(CMainFrame& rMain, long uid, long process)
{
	// uid 는 지정되어서 옴
	// 모든 단말기 대상으로 블랙리스트 사용자 전송

	BOOL bRet = TRUE;
	USER_DATA UserData; memset(&UserData, 0, sizeof(USER_DATA));

#ifdef _USE_MEMDB
	/*
	 *_USE_MEMDB(사용안함) 정의는 사용자 정보를 메모리 DB로부터 가져와서 처리하는 방식.
	  <단점> 
	   -메모리 DB Sync 문제 발생으로 사용자를 단말로 전송 시 Sync 문제 해결을 위해 적정 시간을 Sleep하여야 하기 때문에 대용량 사용자 전송시 누적 지연 발생
      <개선방안> 
	   -단말기 정보 변경 시에는 속도 개선을 위해 메모리 DB로 부터 전송을 시도하며, 사용자 정보 변경 시에는 그 때마다 DB로 부터 읽어 전송함.
	    이 방법은 메모리 DB를 사용 하지 않기 때문에 Sync 문제가 없기 때문에 Sleep 필요 없음.
	*/
	USER_DATA *pUserData;
	pUserData = rMain.m_pUser->GetUserWithID(uid);
	if(pUserData == NULL)
	{
		message_output("Fail to get UserData for Command(InsertBlacklist).!!!", uid);
		return false;
	}
	memcpy(&UserData, pUserData, sizeof(USER_DATA)); // UserData 복사본 만들어 사용함(현재의 값이 최종임)
#else
	bRet = GetUserInfoFromDB(uid, &UserData);
	if(bRet == FALSE) return bRet;
	switch(process)
	{
	case JOB_PROC_INSERT:
		rMain.m_pUser->Add(&UserData); 
		break;
	case JOB_PROC_MODIFY:
	case JOB_PROC_BLACKLIST:
	case JOB_PROC_RELEASE:
		rMain.m_pUser->Modify(&UserData);
		break;
	}
#endif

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
	BYTE AuthData[SOCKET_BUFFSIZE];
	int AuthDataLen = MakeExtraData(rMain, uid, AuthData, &UserData);
	int _AuthDataLen = AuthDataLen;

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
	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			if(theApp.m_sc.AutoDownOnlyConnTerminal)
			{
				CTerminalSocket* terminal = rMain.m_pTerminalPool->FindWithID(pTerminal->TerminalID);
				if(terminal ==NULL) continue;
			}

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
			if(pkUserInfo.Property_Ex.face == 1 && pTerminalData->AuthProperty.Face == 0)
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
					//AuthDataLen = 0;
					_AuthDataLen = 0;

				}
			}
			//hwang : 20150601 얼굴지원 단말기에서 얼굴데이터가 있는 사용자가 FA 연관없는 인증수단을 선택시 얼굴데이터 내리지 않음.
			/*
			else if(pTerminalData->AuthType.Face == 0 && pkUserInfo.Property_Ex.face == 0)
			{
				_nMultiPacket = 0;
			}
			*/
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
			BYTE retCode = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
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
				message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
#ifdef _AC7000_MULTI
				// 얼굴 데이터를 별도로 보낸다.
				if(faceLen > 0 && pkUserInfo.Property_Ex.face == 1)
				{
					int idx = 0;
					for(int i = _nMultiPacket; i > 0; i --)
					{
						ph.Command = CMD_SEND_USER3_FACE; //CMD_SEND_USER3;
						cmdDown.cmd = CMD_SEND_USER3_FACE;
						cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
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
						retCode = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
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
							message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(User Face).!!!"), uid);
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
#ifndef _USE_MEMDB
	rMain.m_pUser->Delete(uid);
#endif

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
	list<TERMINAL_INFO*>::iterator iter = m_lstTerminal.begin();
	for (; iter != m_lstTerminal.end(); *iter++)
	{
		TERMINAL_INFO* pTerminal = *iter;
		if(pTerminal != NULL && pTerminal->install != 1) // 이동식 단말기는 커맨드 생성없음 ==> 패스
		{
			if(theApp.m_sc.AutoDownOnlyConnTerminal)
			{
				CTerminalSocket* terminal = rMain.m_pTerminalPool->FindWithID(pTerminal->TerminalID);
				if(terminal ==NULL) continue;
			}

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
			BYTE retCode = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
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
				message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(User).!!!"), uid);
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

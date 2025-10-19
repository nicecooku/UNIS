// User.cpp: implementation of the CUser class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"
#include "MainFrame.h"
#include "User.h"
#include "Util.h"
#include "CmdDownThread.h"
#include "Terminal.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

extern BYTE FaceData[EXTRA_DATASIZE*2];
extern BYTE IrisData[EXTRA_DATASIZE * 2];
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
CUser::CUser(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);
	// User 정보를 위한 메모리 풀
	m_UserPool = new CMemoryPool<USER_DATA>();
	m_UserPool->Create(DEFAULT_USER);
}

CUser::~CUser()
{
	SAFE_DELETE(m_UserPool);
	DeleteCriticalSection(&m_cs);
}

bool CUser::GetUserExtraInfo()
{
	bool bResult = true;
	
	CString strQ;
	BYTE	retVal;
	long	len;
	EnterCriticalSection(&m_cs);

	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		strQ.Format("where L_UID = %d", pUserData->UserInfo.UserID);
		if(pUserData->UserInfo.UserType == 0) // 사원
		{
			retVal = theApp.udbMain.dbRecordRead("tEmploye", 3, strQ, 
							"C_Office", COL_VCHAR, pUserData->UserInfo.Office, sizeof(pUserData->UserInfo.Office), &len,
							"C_Post", COL_VCHAR, pUserData->UserInfo.Post, sizeof(pUserData->UserInfo.Post), &len,
							"C_Authority", COL_CHAR, pUserData->UserInfo.authCode, sizeof(pUserData->UserInfo.authCode), &len);

		}
		else // 방문객
		{
			retVal = theApp.udbMain.dbRecordRead("tVisitor", 2, strQ, 
							"C_Office", COL_VCHAR, pUserData->UserInfo.Office, sizeof(pUserData->UserInfo.Office), &len,
							"C_Post", COL_VCHAR, pUserData->UserInfo.Post, sizeof(pUserData->UserInfo.Post), &len);
		}
		if(retVal != RSP_OK)
		{
			bResult = false;
			message_output("Fail to Alloc User ExtraInfo.", pUserData->UserInfo.UserID);
			//break;  사용자정보 없을경우 다음사람 정보 읽어 오도록 수정 2019-07-19
		}
	}
	LeaveCriticalSection(&m_cs);	

	return bResult;
}

USER_DATA* CUser::Add(USER_DATA * pUser)
{
	USER_DATA* pUserData = NULL;

	EnterCriticalSection(&m_cs);

	if(GetUserWithID(pUser->UserInfo.UserID))
	{
		pUserData = Modify(pUser);
	}
	else
	{
		pUserData = m_UserPool->Allocate();
		memcpy(pUserData, pUser, sizeof(USER_DATA));
		//m_lstUser.push_back(pUserData);
		m_mapUser.SetAt(pUserData->UserInfo.UserID, pUserData);
	}

	LeaveCriticalSection(&m_cs);

	return pUserData;
}

USER_DATA* CUser::Modify(USER_DATA * pUser)
{
	EnterCriticalSection(&m_cs);
	USER_DATA* pUserData = GetUserWithID(pUser->UserInfo.UserID);
	if(pUserData)
	{
		memcpy(pUserData, pUser, sizeof(USER_DATA));
		SAFE_DELETE(pUserData->AuthData.pUserFinger);
	}
	LeaveCriticalSection(&m_cs);

	return pUserData;
}

void CUser::Delete(long UserID)
{
	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	//{
	//	USER_DATA* pUserData = *iter;
	//	if(pUserData->UserInfo.UserID == UserID)
	//	{
	//		if(pUserData->AuthData.pUserFinger)
	//		{
	//			free(pUserData->AuthData.pUserFinger);
	//			pUserData->AuthData.pUserFinger = NULL;
	//		}
	//		m_UserPool->DeAllocate(pUserData);

	//		m_lstUser.erase(iter);
	//		LeaveCriticalSection(&m_cs);
	//		return;
	//	}
	//}
	USER_DATA* pUserData = NULL;
	if (m_mapUser.Lookup(UserID, pUserData) == true)
	{
		if (pUserData->AuthData.pUserFinger)
		{
			free(pUserData->AuthData.pUserFinger);
			pUserData->AuthData.pUserFinger = NULL;
		}
		m_UserPool->DeAllocate(pUserData);
		m_mapUser.RemoveKey(UserID);
		
	}
	
	LeaveCriticalSection(&m_cs);
}

long CUser::GetInfoCount()
{
	long nCount = 0;
	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++) nCount++;
	nCount = m_mapUser.GetCount();
	LeaveCriticalSection(&m_cs);

	return nCount;
}

/*
void CUser::SetFIR(long UserID, BYTE * pFIR, DWORD dwFIRLen)
{
	EnterCriticalSection(&m_cs);
	list<USER_DATA*>::iterator iter = m_lstUser.begin();
	for (; iter != m_lstUser.end(); *iter++)
	{
		USER_DATA* pUser = *iter;
		if(pUser->UserInfo.UserID == UserID)
		{
			BYTE* pUserFinger = (BYTE*)malloc(dwFIRLen);
			pUser->AccessData.pUserFinger = pUserFinger;
			pUser->AccessData.dwFingerSize = dwFIRLen;
			break;
		}
	}
	LeaveCriticalSection(&m_cs);
}
*/

void CUser::Clear(void)
{
	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	//{
	//	USER_DATA* pUserData = *iter;
	//	if(pUserData->AuthData.pUserFinger)
	//	{
	//		free(pUserData->AuthData.pUserFinger);
	//		pUserData->AuthData.pUserFinger = NULL;
	//	}
	//	m_UserPool->DeAllocate(pUserData);
	//}
	//m_lstUser.clear();
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(pUserData->AuthData.pUserFinger)
		{
			free(pUserData->AuthData.pUserFinger);
			pUserData->AuthData.pUserFinger = NULL;
		}
		m_UserPool->DeAllocate(pUserData);
	}
	m_mapUser.RemoveAll();
	LeaveCriticalSection(&m_cs);
}

long CUser::ComparePassword(long UserID, char* pszPassword)
{
	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	//{
	//	USER_DATA* pUserData = *iter;
	//	if(pUserData->UserInfo.UserID == UserID)
	//	{
	//		if(memcmp(pUserData->AuthData.Password, pszPassword, SIZE_PASSWORD) == 0)
	//		{
	//			LeaveCriticalSection(&m_cs);	
	//			return ERR_NONE;
	//		}
	//		else
	//		{
	//			LeaveCriticalSection(&m_cs);	
	//			return ERR_MATCHING;
	//		}
	//	}
	//}
	USER_DATA* pUserData = NULL;
	if (m_mapUser.Lookup(UserID, pUserData) == true)
	{
		if(memcmp(pUserData->AuthData.Password, pszPassword, SIZE_PASSWORD) == 0)
		{
			LeaveCriticalSection(&m_cs);	
			return ERR_NONE;
		}
		else
		{
			LeaveCriticalSection(&m_cs);	
			return ERR_MATCHING;
		}
	}
	LeaveCriticalSection(&m_cs);	

	return ERR_INVALID_USER;
}

long CUser::CheckDuressPassword(long UserID, char* pszPassword)
{
	EnterCriticalSection(&m_cs);
	/*list<USER_DATA*>::iterator iter = m_lstUser.begin();
	for (; iter != m_lstUser.end(); *iter++)
	{
		USER_DATA* pUserData = *iter;
		if(pUserData->UserInfo.UserID == UserID)
		{
			// Duress Password 검사. 2015.10.20 이재우
			CString str(pszPassword); str.MakeReverse();
			char szPwd[SIZE_PASSWORD+1]={0,}; sprintf(szPwd, "%s", str);
			if(memcmp(pUserData->AuthData.Password, szPwd, SIZE_PASSWORD) == 0)	
			{
				// Duress Password
				LeaveCriticalSection(&m_cs);
				return ERR_NONE;
			}
			
			else
			{
				LeaveCriticalSection(&m_cs);	
				return ERR_MATCHING;
			}
		}
	}*/
	USER_DATA* pUserData = NULL;
	if (m_mapUser.Lookup(UserID, pUserData) == true)
	{
		// Duress Password 검사. 2015.10.20 이재우
		CString str(pszPassword); str.MakeReverse();
		char szPwd[SIZE_PASSWORD+1]={0,}; sprintf(szPwd, "%s", str);
		if(memcmp(pUserData->AuthData.Password, szPwd, SIZE_PASSWORD) == 0)
		{
			// Duress Password
			LeaveCriticalSection(&m_cs);	
			return ERR_NONE;
		}
		else
		{
			LeaveCriticalSection(&m_cs);	
			return ERR_MATCHING;
		}
	}
	LeaveCriticalSection(&m_cs);	
	
	return ERR_INVALID_USER;
}

USER_DATA* CUser::GetUserWithID(long UserID)
{
	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	//{
	//	USER_DATA* pUser = *iter;
	//	if(pUser->UserInfo.UserID == UserID)
	//	{
	//		LeaveCriticalSection(&m_cs);
	//		return pUser;
	//	}
	//}
	//CAtlMap<long, USER_DATA*>::CPair* pPair = m_mapUser.Lookup(UserID);
	USER_DATA* pUser = NULL;
	if (m_mapUser.Lookup(UserID, pUser) == true)
	{
		LeaveCriticalSection(&m_cs);
		return pUser;
	}
	
	LeaveCriticalSection(&m_cs);	

	return NULL;
}

USER_DATA* CUser::GetUserWithUnique(LPCSTR pszUniqueID)
{
	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		//USER_DATA* pUser = *iter;
		USER_DATA* pUser = m_mapUser.GetNextValue(pos);
		if(strcmp(pUser->UserInfo.UniqueID, pszUniqueID) == 0)
		{
			LeaveCriticalSection(&m_cs);
			return pUser;
		}
	}
	
	LeaveCriticalSection(&m_cs);	

	return NULL;
}


void CUser::MakeFastSearchDB(MATCH_INFO *pMatchInfo)
{
	EnterCriticalSection(&m_cs);

	//list<USER_DATA*>::iterator iter = m_rMain.m_pUser->m_lstUser.begin();
	//for (; iter != m_rMain.m_pUser->m_lstUser.end(); *iter++)
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		//USER_DATA* pUserData = *iter;
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(pUserData)
		{
			if(pUserData->UserInfo.Property.identify && pUserData->UserInfo.Property.finger && pUserData->AuthData.pUserFinger)
			{
				AUTH_PROPERTY ZoneProperty;
				if(m_rMain.CheckAccessPermission(pMatchInfo, &ZoneProperty) == ERR_NONE)
				{
					long IsWideChar = 0;
					UCBioAPI_INPUT_FIR InputFIR;
					UCBioAPI_FIR_TEXTENCODE TextFIR;
					TextFIR.IsWideChar = IsWideChar;
					TextFIR.TextFIR = (UCBioAPI_CHAR_PTR)pUserData->AuthData.pUserFinger;
					InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
					InputFIR.InputFIR.TextFIR = &TextFIR;
					AddFIRToFastSearchEngine(m_rMain.m_hUCBioAPI, &InputFIR, pUserData->UserInfo.UserID, NULL);
				}
			}
		}
	}
	LeaveCriticalSection(&m_cs);
}

BOOL CUser::ChangeAccessGroup(char *pBefore, char *pAfter)
{
	EnterCriticalSection(&m_cs);

	long nCount = 0;

	// DWORD retVal = theApp.udbMain.dbRecordRead("tCommandDown", 1, "", "Count(*)", COL_LONG, &nCount, sizeof(LONG), &dwLen);

//	list<USER_DATA*>::iterator iter = m_lstUser.begin();
//	for (; iter != m_lstUser.end(); *iter++)
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		//USER_DATA* pUserData = *iter;
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(strncmp(pUserData->UserInfo.Authority.AccessGroup, pBefore, SIZE_CODE4) == 0)
		{
			memcpy(pUserData->UserInfo.Authority.AccessGroup, pAfter, SIZE_CODE4);
			/*
			nCount ++;
			COMMAND_DOWN Command; memset(&Command, 0, sizeof(COMMAND_DOWN));
			Command.Seq = nCount; // 실제 전송 시 Client ID로 사용된다.
			CTime RegTime = CTime::GetCurrentTime();
			sprintf(Command.ReservedTime, "00000000000000"); // 즉시 전송
			Command.RetryCount = 0;
			Command.TerminalID = 0; // 모든 단말기로 전송, 실제 전송 시 권한체크하여 권한 실패시 전송 하지 않는다
			Command.UserID = pUserData->UserInfo.UserID;
			Command.Mode = 1; // Add
			Command.Type = 1; // 지정된 UserID에 해당되는 사용자를 지정된 단말기로 전송
			Command.DataLength = 0;
			sprintf(Command.RegTime,"%04d%02d%02d%02d%02d%02d", RegTime.GetYear(), RegTime.GetMonth(), RegTime.GetDay(), RegTime.GetHour(), RegTime.GetMinute(), RegTime.GetSecond());
			retVal = theApp.udbMain.dbRecordWrite("tCommandDown", 17,
				"L_Seq", COL_LONG, &Command.Seq, sizeof LONG,
				"C_ReservedTime", COL_CHAR, Command.ReservedTime, strlen(Command.ReservedTime),
				"L_TID", COL_LONG, &Command.TerminalID, sizeof(LONG),
				"L_UID", COL_LONG, &Command.UserID, sizeof LONG,
				"L_Mode", COL_LONG, &Command.Mode, sizeof LONG,
				"L_Type", COL_LONG, &Command.Type, sizeof LONG,
				"L_DataLen", COL_LONG, &Command.DataLength, sizeof LONG,
				"B_Data", COL_VBINARY, Command.Data, Command.DataLength,
				"L_RetryCount", COL_LONG, &Command.RetryCount, sizeof LONG,
				"C_RegTime", COL_CHAR, &Command.RegTime, strlen(Command.RegTime));
			*/
		}
	}
	LeaveCriticalSection(&m_cs);

	return TRUE;
}

long CUser::GetNextUserID()
{
	EnterCriticalSection(&m_cs);
	
	vector<long> vctUserID;
	long TopID = 1;

	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		//USER_DATA* pUserData = *iter;
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(pUserData)
		{
			if(pUserData->UserInfo.UserID > TopID) TopID = pUserData->UserInfo.UserID;
		}
	}
	LeaveCriticalSection(&m_cs);

	TopID += 1; // 하나 증가
	if(TopID > 99999999) TopID = GetBlankUserID(); // 빈자리 찾아감
	return TopID;
}

// Blank ID찾는 오류있음 : 사용자, 방문객의 범위를 벗어난 사용자가 이미 등록된 경우 문제가 있음( by kks )
/*
long CUser::GetBlankUserID()
{
	EnterCriticalSection(&m_cs);
	
	vector<long> vctUserID;
	long BlankID = 0;
	BOOL IsFindID = FALSE;

	list<USER_DATA*>::iterator iter = m_lstUser.begin();
	for (; iter != m_lstUser.end(); *iter++)
	{
		USER_DATA* pUserData = *iter;
		
		if(pUserData)
		{
			if(pUserData->UserInfo.UserType == 0) // ==> 사용자만 체크할 경우 해당 ID가 방문객이 이미 사용중이면 문제가 됨
				vctUserID.push_back(pUserData->UserInfo.UserID);
		}

	}

	sort(vctUserID.begin(), vctUserID.end());

	while(1)
	{
		BlankID ++;
		IsFindID = FALSE;
		vector<long>::iterator iter = vctUserID.begin();
		for (; iter != vctUserID.end(); *iter++)
		{
			long UserID = *iter;
			if(BlankID == UserID) 
			{
				if(theApp.m_sc.useVid == TRUE && theApp.m_sc.minVid > 0 && theApp.m_sc.maxVid > 0)
				{
					if(UserID < theApp.m_sc.minVid || UserID > theApp.m_sc.maxVid)
					{
						IsFindID = TRUE;
						break;
					}
				}
				else
				{
					IsFindID = TRUE;
					break;
				}
			}
		}
		if(IsFindID == FALSE) break;
	}

	vctUserID.clear();
	LeaveCriticalSection(&m_cs);


	return BlankID;
}

long CUser::GetBlankVisitorID()
{
	if(theApp.m_sc.useVid == FALSE || theApp.m_sc.minVid == 0 || theApp.m_sc.maxVid == 0)
	{
		return GetBlankUserID();
	}

	EnterCriticalSection(&m_cs);
	
	vector<long> vctVisitorID;

	long BlankID = theApp.m_sc.minVid;
	BOOL IsFindID = FALSE;

	list<USER_DATA*>::iterator iter = m_lstUser.begin();
	for (; iter != m_lstUser.end(); *iter++)
	{
		USER_DATA* pUserData = *iter;
		
		if(pUserData)
		{
			if(pUserData->UserInfo.UserType == 1)
				vctVisitorID.push_back(pUserData->UserInfo.UserID);
		}

	}

	sort(vctVisitorID.begin(), vctVisitorID.end());

	while(1)
	{
		IsFindID = FALSE;
		vector<long>::iterator iter = vctVisitorID.begin();
		for (; iter != vctVisitorID.end(); *iter++)
		{
			long UserID = *iter;
			if(BlankID == UserID) 
			{
				if(theApp.m_sc.minVid > 0 && theApp.m_sc.maxVid > 0)
				{
					if(UserID >= theApp.m_sc.minVid && UserID <= theApp.m_sc.maxVid)
					{
						IsFindID = TRUE;
						break;
					}
				}
				else
				{
					IsFindID = TRUE;
					break;
				}
			}
		}
		if(IsFindID == FALSE) break;
		BlankID ++;
	}

	vctVisitorID.clear();
	LeaveCriticalSection(&m_cs);


	return BlankID;
}
*/

long CUser::GetBlankUserID()
{
	EnterCriticalSection(&m_cs);
	vector<long> vctUserID;
	long BlankID = 1; // 찾기 시작은 1부터함.
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		//USER_DATA* pUserData = *iter;
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(pUserData)
		{
			vctUserID.push_back(pUserData->UserInfo.UserID); // 이미 등록된 모든 ID상대로 체크함
		}
	}

	sort(vctUserID.begin(), vctUserID.end());

	// 모든 BlankID마다 vector를 검색하지 않고 둘다 증가시키면서 빈자리 찾아냄(한번만 looping함)
	{
		vector<long>::iterator iter = vctUserID.begin();
		for (; iter != vctUserID.end(); *iter++)
		{
			long UserID = *iter;
			if(BlankID == UserID) // 이미 등록되어 있음
			{
				BlankID++; // 다음 ID 비교(다음 차수에 UserID는 자동 다음으로 증가)
				// 방문객 ID 범위 제한있음 ==> 사용자 ID 구간 건너뜀
				if(theApp.m_sc.useVid == TRUE && theApp.m_sc.minVid > 0 && theApp.m_sc.maxVid > 0)
				{
					if(BlankID >= theApp.m_sc.minVid && BlankID <= theApp.m_sc.maxVid) BlankID = theApp.m_sc.maxVid + 1; // 구간 건너뜀
				}
			}
			else if(BlankID < UserID) break; // 빈자리 찾았음
		}
	}
	vctUserID.clear();
	LeaveCriticalSection(&m_cs);

	if(BlankID > MAX_USERIDNUM) BlankID = 0;  // 자동부여 범위 벗어남
	return BlankID;
}

long CUser::GetBlankVisitorID()
{
	// 방문객 ID 범위 지정없으면 사용자 ID찾기로 시행
	if(theApp.m_sc.useVid == FALSE || theApp.m_sc.minVid == 0 || theApp.m_sc.maxVid == 0)
	{
		return GetBlankUserID();
	}

	EnterCriticalSection(&m_cs);

	vector<long> vctUserID;
	long BlankID = theApp.m_sc.minVid; // 방문객 범위 시작ID부터 찾기 시작
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		//USER_DATA* pUserData = *iter;
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(pUserData)
		{
			vctUserID.push_back(pUserData->UserInfo.UserID); // 이미 등록된 모든 ID상대로 체크함
		}
	}
	
	sort(vctUserID.begin(), vctUserID.end());

	// 모든 BlankID마다 vector를 검색하지 않고 둘다 증가시키면서 빈자리 찾아냄(한번만 looping함)
	{
		vector<long>::iterator iter = vctUserID.begin();
		for (; iter != vctUserID.end(); *iter++)
		{
			long UserID = *iter;
			if(BlankID == UserID) // 이미 등록되어 있음
			{
				if(BlankID < MAX_USERIDNUM)
				{
					BlankID++; // 다음 ID 비교(다음 차수에 UserID는 자동 다음으로 증가)
					// 방문객 ID 범위 제한있음 ==> 최대값 벗어나는지 체크
					if(theApp.m_sc.useVid == TRUE && theApp.m_sc.minVid > 0 && theApp.m_sc.maxVid > 0)
					{
						if(BlankID > theApp.m_sc.maxVid)
						{
							BlankID = 0; // 자동부여 범위 벗어남
							break;
						}
					}
				}
				else
				{
					BlankID = 0;  // 자동부여 범위 벗어남
					break;
				}
			}
			else if(BlankID < UserID) break; // 빈자리 찾았음
		}
	}
	vctUserID.clear();
	LeaveCriticalSection(&m_cs);
	return BlankID;
}

// 단말기 다운로드 커맨드 생성 ==> 단말기 ID기준
bool CUser::CreateCommandForTerminal(CMainFrame& rMain, long tid, long process, LPCSTR accessGroup, LPCSTR officeCode)
{
	if(!theApp.udbCmd.fStateDB) return false;
	
	int faceLen = 0;
	int nMultiPacket = 0;
	int nPacketSize = 0;
	PK_USER_INFO pkUserInfo; memset(&pkUserInfo, 0, sizeof(pkUserInfo));

	// User 리스트 생성
	CPtrList lstUser; USER_DATA *pUserData;

	EnterCriticalSection(&m_cs);
	//list<USER_DATA*>::iterator iter = m_lstUser.begin();
	//for (; iter != m_lstUser.end(); *iter++)
	POSITION pos0 = m_mapUser.GetStartPosition();
	while (pos0 != NULL)
	{
		//USER_DATA *pUser = *iter;
		USER_DATA* pUser = m_mapUser.GetNextValue(pos0);
		if(pUser != NULL && pUser->UserInfo.UserType == 0) // 사원만 저장함
		{
			pUserData = (USER_DATA*)malloc(sizeof(USER_DATA));
			memcpy(pUserData, pUser, sizeof(USER_DATA));
			lstUser.AddTail(pUserData);
		}
	}
	LeaveCriticalSection(&m_cs);

	bool bResult = true;

	// Data 완성
	COMMAND_DOWN	cmdDown; memset(&cmdDown, 0, sizeof(cmdDown));
	BYTE	cmdData[SOCKET_BUFFSIZE];
	BYTE	extData[SOCKET_BUFFSIZE];

	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = 0;
	cmdDown.tid = tid;
	cmdDown.uid = 0; // 추후 완성
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음

	// Packet Data 는 실제 저장시 생성(사용자 ID 모름)
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = tid; 
	ph.Param1 = 0;	// 추후 생성 ==> CheckSum 완성
	ph.Param3[0] = 0x01; // User Insert ==>나중에 완성
	ph.Param3[1] = 0x01; // Overwrite ==> 나중에 완성
	memcpy(ph.ErrorCode, "0000", 4);

//	theApp.udbCmd.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	POSITION	pos;
	for(pos=lstUser.GetHeadPosition(); pos != NULL; )
	{
		pUserData = (USER_DATA*)lstUser.GetAt(pos);
		if(pUserData)
		{
			// For 루프 중간에 변경될 수 있는 항목은  초기화 한다(중요).
			ph.Command = CMD_SEND_USER3;
			cmdDown.cmd = CMD_SEND_USER3;
			ph.Param3[0] = 0x01; // Insert

			cmdDown.uid = ph.Param1 = pUserData->UserInfo.UserID;
			long downloadType = 0; // 다운로드 타입 ==> 0:삭제(불가), 1:추가(일반), 2:추가(Admin)
			if(!CheckValidAccess(tid, cmdDown.uid, pUserData->UserInfo.Authority.AccessGroup, &downloadType))
			{
				message_output("Fail to check for Create Download Command(Terminal).!!!", tid);
				bResult = false;
				break;
			}


			if(downloadType == 0) //  출입불가(사용자 삭제)
			{
				ph.Param3[0] = 0x02; // User Delete
				cmdDown.dataLen = sizeof(PACKET_HEADER); // 삭제시는 패킷만 보냄
				ph.ExtraDataLen = 0;
			}
			else // 출입허용(사용자 추가)
			{
				// User Info 완성
				
				memset(&pkUserInfo, 0, sizeof PK_USER_INFO);
				

				// 사용자 정보 생성
				if(!MakeUserInfo(pUserData, &pkUserInfo))
				{
					message_output("Fail to MakeUserInfo for Create Download Command(Terminal).!!!", tid);
					bResult = false;
					break;
				}

				if(downloadType == 2)
					pkUserInfo.Property.admin = 1;		// 단말기 관리자
				else if(downloadType == 1)
					pkUserInfo.Property.admin = 0;		// 일반 사용자 예외처리 161130 otk

				// 인증수단 자료 생성
				int extLen = MakeExtraData(rMain, cmdDown.uid, extData);
				if(extLen < 0)
				{
					message_output("Fail to MakeExtraData for Create Download Command(Terminal).!!!", tid);
					bResult = false;
					break;
				}
				
				nMultiPacket = 0;						// MultiPaket이 초기화 되지않아 사용자 다운 안되는현상 161130 otk
#ifdef _AC7000_MULTI
				// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
				memset(FaceData, 0, sizeof(FaceData));
				faceLen  = MakeFaceData(cmdDown.uid, NULL, FaceData);

				nPacketSize = (EXTRA_DATASIZE) / 2 + 10000;
				if(faceLen > 0)
				{
					nMultiPacket = faceLen / nPacketSize;
					if(faceLen % nPacketSize) nMultiPacket++;
				}

				TERMINAL_INFO* pTerminalInfo = rMain.m_pTerminal->Find(tid);
				//if(pkUserInfo.AuthTypeEx > 0 && pTerminalInfo->AuthType.Face == 0)
				if(pkUserInfo.Property_Ex.face == 1 && pTerminalInfo->AuthProperty.Face == 0)
				{
					pkUserInfo.AuthTypeEx = 0;
					nMultiPacket = 0;
					if(pkUserInfo.Property.card+pkUserInfo.Property.finger+pkUserInfo.Property.password+pkUserInfo.Property.fpcard+pkUserInfo.Property_Ex.mobilekey == 0)
					{						
						// 인증 수단이 없는 경우 삭제 추리
						ph.Param3[0] = 0x02; // User Delete
						cmdDown.dataLen = sizeof(PACKET_HEADER); // 삭제시는 패킷만 보냄
						ph.ExtraDataLen = 0;
						extLen = 0;
					}
				}
// 				//hwang : 20150601 얼굴지원 단말기에서 얼굴데이터가 있는 사용자가 FA 연관없는 인증수단을 선택시 얼굴데이터 내리지 않음.
// 				else if(pTerminalInfo->AuthType.Face == 0 && pkUserInfo.Property_Ex.face == 0)
// 				{
// 					nMultiPacket = 0;
// 				}
// 				//~hwang
#endif

				if(ph.Param3[0] != 0x02) // User Delete
				{
					memcpy(&cmdData[sizeof(PACKET_HEADER)], &pkUserInfo, sizeof(PK_USER_INFO));
					cmdDown.dataLen = sizeof(PACKET_HEADER) + sizeof(PK_USER_INFO); // 사용자 속성 & 패킷 데이타는 추후 완성해서 삽입(Terminal ID와 연관된 자료임)
					memcpy(&cmdData[cmdDown.dataLen], extData, extLen);
					cmdDown.dataLen += extLen;
					ph.ExtraDataLen = cmdDown.dataLen - sizeof(PACKET_HEADER);

					ph.Param3[0] = 0x01; // User Insert ==>나중에 완성
					ph.Param3[1] = 0x01; // Overwrite ==> 나중에 완성
				}
			}
		
			// 패킷 데이타 완성 ==> 저장
			ph.Param3[5] = nMultiPacket;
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
			if(retCode == RSP_OK)
			{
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
						cmdDown.dataLen = sizeof(PACKET_HEADER); //황덕하: 20160519 패킷오류 수정.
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
							message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(User Face).!!!"), cmdDown.uid);
						}
						idx += ph.ExtraDataLen;
					}
				}
#endif
			}
			else
			{
				bResult = false;
				message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(Terminal).!!!"), tid);
				break;
			}
		}
		lstUser.GetNext(pos);
	}

	// User List 메모리 해제
	while(!lstUser.IsEmpty()) // Remove ALL
	{
		pUserData = (USER_DATA*)lstUser.RemoveTail();
		if(pUserData != NULL) free(pUserData);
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


USER_DATA * CUser::FindUUID(byte * pUUID)
{
	EnterCriticalSection(&m_cs);
//	list<USER_DATA*>::iterator iter = m_lstUser.begin();
//	for (; iter != m_lstUser.end(); *iter++)
//	{
//		USER_DATA* pUserData = *iter;
//		//if(strcmp(pUserData->UserInfo.ImkeyInfo.UUID, pUUID) == 0)
//		if( memcmp(pUserData->UserInfo.ImkeyInfo.UUID, pUUID, SIZE_UUID) == 0 )
//		{
//			LeaveCriticalSection(&m_cs);
//			return pUserData;		
//		}
//	}
	
	POSITION pos = m_mapUser.GetStartPosition();
	while (pos != NULL)
	{
		USER_DATA* pUserData = m_mapUser.GetNextValue(pos);
		if(memcmp(pUserData->UserInfo.ImkeyInfo.UUID, pUUID, SIZE_UUID) == 0)
		{
			LeaveCriticalSection(&m_cs);
			return pUserData;
		}
	}
	LeaveCriticalSection(&m_cs);
	return NULL;
	

// 	EnterCriticalSection(&m_cs);
// 	list<USER_DATA*>::iterator iter = m_lstUser.begin();
// 	for (; iter != m_lstUser.end(); *iter++)
// 	{
// 		USER_DATA* pUserData = *iter;
// 		if(pUserData->UserInfo.ImkeyInfo.UUID == pUUID)
// 		{
// 			if(memcmp(pUserData->UserInfo.ImkeyInfo.UUID, pUUID, SIZE_UUID) == 0)
// 			{
// 				if(pUserData->UserInfo.ImkeyInfo.IssueCount == issuecount)	
// 				{
// 					LeaveCriticalSection(&m_cs);	
// 					return RESULT_AUTHORIZED;
// 				}
// 				else if(pUserData->UserInfo.ImkeyInfo.IssueCount < issuecount)
// 				{
// 					//발급차수를 갱신한다.
// 					pUserData->UserInfo.ImkeyInfo.IssueCount = issuecount;
// 					UpdateIssueCount(pUserData->UserInfo.UserID, issuecount);
// 					LeaveCriticalSection(&m_cs);	
// 					return RESULT_AUTHORIZED;
// 				}
// 				else
// 				{
// 					LeaveCriticalSection(&m_cs);	
// 					return ERR_INVALID_ISSUE_COUNT;		//발급차수 낮음			
// 				}
// 			}
// 			else
// 			{
// 				LeaveCriticalSection(&m_cs);	
// 				return ERR_MATCHING;	//매칭 실패
// 			}
// 		}
// 	}
// 	LeaveCriticalSection(&m_cs);	
// 	
// 	return ERR_MATCHING;	
}

BYTE CUser::UpdateIssueCount(long nUID, long nIssueCount)
{
	CString strQ;
	strQ.Format("where L_UID = %d", nUID);
	BYTE retVal = theApp.udbMain.dbRecordUpdate("iUserMobileKey", 1, strQ,
		"L_IssueCount", COL_LONG, &nIssueCount, sizeof(LONG));
	if(retVal != RSP_OK)
	{
		message_output("UpdateIssueCount() Fail ==>", nUID, nIssueCount);
	}

	return retVal;
}

void CUser::UpdateImkeyInfo(long nUID, BYTE *pUUID, char *KeyNo, long nIssueCount)
{
	EnterCriticalSection(&m_cs);
//	list<USER_DATA*>::iterator iter = m_lstUser.begin();
//	for (; iter != m_lstUser.end(); *iter++)
//	{
//		USER_DATA* pUserData = *iter;
//		if(pUserData->UserInfo.UserID == nUID)
//		{
//			pUserData->UserInfo.ImkeyInfo.IssueCount = nIssueCount;
//			strcpy(pUserData->UserInfo.ImkeyInfo.KeyNo, KeyNo);
//			memcpy(&pUserData->UserInfo.ImkeyInfo.UUID[0], pUUID, SIZE_UUID);
//			break;
//		}
//	}
	USER_DATA* pUserData = NULL;
	if (m_mapUser.Lookup(nUID, pUserData) == true)
	{
		pUserData->UserInfo.ImkeyInfo.IssueCount = nIssueCount;
		strcpy(pUserData->UserInfo.ImkeyInfo.KeyNo, KeyNo);
		memcpy(&pUserData->UserInfo.ImkeyInfo.UUID[0], pUUID, SIZE_UUID);
	}
	LeaveCriticalSection(&m_cs);	
}


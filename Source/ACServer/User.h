// User.h: interface for the CUser class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_USER_H__4FFF9042_D283_4DE7_995C_A9223F3BC2C6__INCLUDED_)
#define AFX_USER_H__4FFF9042_D283_4DE7_995C_A9223F3BC2C6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#include "Predefine.h"
#include "MemoryPool.h"
#include <list>
#include <vector>
#include <algorithm>
#include <atlcoll.h>

using namespace std;

class CMainFrame;

class CUser  
{
public:
	CMemoryPool<USER_DATA>* m_UserPool;
//	list<USER_DATA*>		m_lstUser;
	CAtlMap<long, USER_DATA*> m_mapUser;

public:
	CUser(CMainFrame& rMain);
	virtual ~CUser();

	bool GetUserExtraInfo(); // 사원정보 or 방문객 정보 추가로 얻음
	long GetNextUserID();
	long GetBlankUserID(void);
	long GetBlankVisitorID(void);
	USER_DATA* Add(USER_DATA * pUser);
	USER_DATA* Modify(USER_DATA * pUser);
	void Delete(long UserID);
	long GetInfoCount();

	//void SetFIR(long UserID, BYTE * pFIR, DWORD dwFIRLen);
	void Clear(void);
	long ComparePassword(long UserID, char* pszPassword);
	long CheckDuressPassword(long UserID, char* pszPassword);
	USER_DATA* GetUserWithID(long UserID);
	USER_DATA* GetUserWithUnique(LPCSTR pszUniqueID);
	void MakeFastSearchDB(MATCH_INFO *pMatchInfo);
	BOOL ChangeAccessGroup(char* pBefore, char* pAfter);

	bool CreateCommandForTerminal(CMainFrame& rMain, long tid, long process, LPCSTR accessGroup, LPCSTR officeCode);

	//Mobile Key
	USER_DATA * FindUUID(byte * pUUID);
	BYTE UpdateIssueCount(long nUID, long nIssueCount);
	void UpdateImkeyInfo(long nUID, BYTE *pUUID, char *KeyNo, long nIssueCount);
private:
	CMainFrame&				m_rMain;
protected:
	CRITICAL_SECTION		m_cs;	
};

#endif // !defined(AFX_USER_H__4FFF9042_D283_4DE7_995C_A9223F3BC2C6__INCLUDED_)

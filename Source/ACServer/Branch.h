// Branch.h: interface for the CBranch class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_BRANCH_H__DA4F8182_D5AE_481F_B556_D6B2B5D6F2D5__INCLUDED_)
#define AFX_BRANCH_H__DA4F8182_D5AE_481F_B556_D6B2B5D6F2D5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Predefine.h"
#include "MemoryPool.h"

#include "../../Inc/PeopleCountDefine.h"


#include <list>
using namespace std;

class CMainFrame;

class CBranch  
{
public:
	CMemoryPool<DB_BRANCH_INFO>* m_BranchPool;
	list<DB_BRANCH_INFO*>		m_lstBranch;
public:
	CBranch(CMainFrame& rMain);
	virtual ~CBranch();

	void Add(DB_BRANCH_INFO * pBranch);
	void Modify(DB_BRANCH_INFO * pBranch);
	void Delete(char* pszBranchCode);
	void Clear(void);
	DB_BRANCH_INFO* GetBranch(char* pszBranchCode);
	void MakeZoneInfo(void);
	void SetLastRcvTime(char* pszBranchCode, int ZoneID);
	void CheckSensorStatus(void);
	
private:
	CMainFrame&				m_rMain;
protected:
	CRITICAL_SECTION	m_cs;
};

#endif // !defined(AFX_BRANCH_H__DA4F8182_D5AE_481F_B556_D6B2B5D6F2D5__INCLUDED_)

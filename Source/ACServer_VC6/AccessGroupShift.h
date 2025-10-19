// AccessGroupShift.h: interface for the CAccessGroupShift class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_ACCESSGROUPSHIFT_H__EF71718D_865B_412B_867C_373E9725B8C1__INCLUDED_)
#define AFX_ACCESSGROUPSHIFT_H__EF71718D_865B_412B_867C_373E9725B8C1__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "../../Inc/CommonDefine.h"
#include "MemoryPool.h"

#include <list>
using namespace std;

class CMainFrame;

class CAccessGroupShift  
{
public:
	CMemoryPool<ACCESS_GROUP_SHIFT_SCHEDULE>*	m_GroupPool;
	list<ACCESS_GROUP_SHIFT_SCHEDULE*>			m_lstGroupShift;

public:
	CAccessGroupShift(CMainFrame& rMain);
	virtual ~CAccessGroupShift();

	ACCESS_GROUP_SHIFT_SCHEDULE* Add(ACCESS_GROUP_SHIFT_SCHEDULE * pGroupData);
	ACCESS_GROUP_SHIFT_SCHEDULE* Find(char* pDate, char* pBeforeGroup);
	void Clear(void);
private:
	CMainFrame&				m_rMain;
protected:
	CRITICAL_SECTION		m_cs;
};

#endif // !defined(AFX_ACCESSGROUPSHIFT_H__EF71718D_865B_412B_867C_373E9725B8C1__INCLUDED_)

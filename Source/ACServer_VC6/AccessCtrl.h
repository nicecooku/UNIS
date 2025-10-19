// AccessCtrl.h: interface for the CAccessCtrl class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_ACCESSCTRL_H__E6E58E99_B2B4_4E62_8CEC_8E1F5B082A94__INCLUDED_)
#define AFX_ACCESSCTRL_H__E6E58E99_B2B4_4E62_8CEC_8E1F5B082A94__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#include "Predefine.h"
#include "MemoryPool.h"
#include <list>
using namespace std;

class CAccessCtrl  
{
public:
	CMemoryPool<ACCESS_GROUP_S>*	m_mpAccessGroup;
	CMemoryPool<ACCESS_AREA>*	m_mpAccessArea;
	CMemoryPool<ACCESSCTRL_TIME>*	m_mpAccessTime;
	CMemoryPool<HOLIDAYS>*		m_mpHolidays;
	CMemoryPool<TIMEZONE>*		m_mpTimezone;
	list<ACCESS_GROUP_S*>			m_lstAccessGroup;
	list<ACCESS_AREA*>			m_lstAccessArea;
	list<ACCESSCTRL_TIME*>			m_lstAccessTime;
	list<HOLIDAYS*>				m_lstHolidays;
	list<TIMEZONE*>				m_lstTimezone;
public:
	CAccessCtrl();
	virtual ~CAccessCtrl();

	void Clear(void);
	void Add(ACCESS_GROUP_S * pAccessGroup);
	void Add(ACCESS_AREA * pAccessArea);
	void Add(ACCESSCTRL_TIME * pAccessTime);
	void Add(HOLIDAYS * pHolidays);
	void Add(TIMEZONE * pTimezone);
	void* Find(char* szCode, char Target);
protected:
	CRITICAL_SECTION	m_cs;
};

#endif // !defined(AFX_ACCESSCTRL_H__E6E58E99_B2B4_4E62_8CEC_8E1F5B082A94__INCLUDED_)

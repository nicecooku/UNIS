// User.h: interface for the CUser class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_USER_H__4FFF9042_D283_4DE7_995C_A9223F3BC2C6__INCLUDED_)
#define AFX_USER_H__4FFF9042_D283_4DE7_995C_A9223F3BC2C6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#include "../ACServer/Predefine.h"
#include "MemoryPool.h"
#include <list>
#include <vector>
#include <algorithm>

using namespace std;

class CMainFrame;



typedef struct stFaceTemplate
{
	long faceLen;
	BYTE *face;
}FACE_TEMPLATE, *FACE_TEMPLATE_PTR;

typedef struct stUserTemplate
{
	long uid;
	long faceCount;
	long OnetoN;
	FACE_TEMPLATE_PTR faceIdx;
}USER_TEMPLATE;




class CUser  
{
public:
	map<LONG, USER_TEMPLATE *> m_mapUser;
	map<LONG, USER_TEMPLATE *>::iterator m_mapUserIter;

public:
	CUser(CMainFrame& rMain);
	virtual ~CUser();

	void Add(LONG uid, USER_TEMPLATE * pUser);	
	void Delete(long UserID);
	void Clear(void);

private:
	CMainFrame&				m_rMain;
protected:
	CRITICAL_SECTION		m_cs;	
};

#endif // !defined(AFX_USER_H__4FFF9042_D283_4DE7_995C_A9223F3BC2C6__INCLUDED_)

// Database.h: interface for the CDatabase class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_DATABASE_H__4AF38C14_0B54_4C68_BB5C_C38EA7200552__INCLUDED_)
#define AFX_DATABASE_H__4AF38C14_0B54_4C68_BB5C_C38EA7200552__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

class CUDBClient;

class CDatabase  
{
public:
	BOOL Connect(void);
	CDatabase(CMainFrame& rMain);
	virtual ~CDatabase();

private:	
	CMainFrame&		m_rMain;
};

#endif // !defined(AFX_DATABASE_H__4AF38C14_0B54_4C68_BB5C_C38EA7200552__INCLUDED_)

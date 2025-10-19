// RFID.h: interface for the CRFID class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_RFID_H__3B73991C_FA73_4AD7_A679_FDEF341C4E5C__INCLUDED_)
#define AFX_RFID_H__3B73991C_FA73_4AD7_A679_FDEF341C4E5C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Predefine.h"
#include "MemoryPool.h"

#include <list>
using namespace std;

class CMainFrame;

class CRFID  
{
public:
	CMemoryPool<RFID_INFO>* m_RFIDPool;
	list<RFID_INFO*>		m_lstRFID;
public:
	CRFID();
	virtual ~CRFID();

	void Add(RFID_INFO * pRFID);
	void Modify(RFID_INFO * pRFID);
	void Delete(long UserID);
	long CompareRFID(char* pszRFID);
	long CompareRFIDWithUserID(long UserID, char* pszRFID);
	void Clear(void);
	long FindUser(char* pszRFID);
	RFID_INFO* GetRFID(long UserID);
	
protected:
	CRITICAL_SECTION	m_cs;

};

#endif // !defined(AFX_RFID_H__3B73991C_FA73_4AD7_A679_FDEF341C4E5C__INCLUDED_)

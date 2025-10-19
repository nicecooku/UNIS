// PacketData.h: interface for the CPacketData class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_PACKETDATA_H__B85792E3_01AB_4B8B_84A5_1D1CB9849A45__INCLUDED_)
#define AFX_PACKETDATA_H__B85792E3_01AB_4B8B_84A5_1D1CB9849A45__INCLUDED_

#include "Predefine.h"	// Added by ClassView
#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

class CPacketData  
{
public:
	
	int GetPacketSize();
	PACKET_DATA_PTR GetNextObject(long TerminalID);
	void Clear(void);
	void Delete(PACKET_DATA_PTR pObject);
	void Add(PACKET_DATA_PTR pObject);
	CPacketData();
	virtual ~CPacketData();

protected:
	CRITICAL_SECTION	m_cs;
	list<PACKET_DATA_PTR> m_lstPacket;
};

#endif // !defined(AFX_PACKETDATA_H__B85792E3_01AB_4B8B_84A5_1D1CB9849A45__INCLUDED_)

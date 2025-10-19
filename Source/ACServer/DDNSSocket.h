// DDNSSocket.h: interface for the CDDNSSocket class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_DDNSSOCKET_H__9B492838_5B89_42E7_B3BB_D971B9633FA6__INCLUDED_)
#define AFX_DDNSSOCKET_H__9B492838_5B89_42E7_B3BB_D971B9633FA6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "../Common/MySocket.h"
#include "WorkerThread.h"
#include "MainFrame.h"
#include "ClientSocketPool.h"

class CWorkerThread;
class CMainFrame;

class CDDNSSocket : public CMySocket  
{
public:
	CDDNSSocket();
	//CDDNSSocket(CWorkerThread& rMain);
	CDDNSSocket(CMainFrame& rMain);
	virtual ~CDDNSSocket();
	void SetClient(int ClientID, PK_DDNS_CONFIG& ddns);

	int m_ClientID;
	PK_DDNS_CONFIG m_ddns;
// Overrides
public:

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDDNSSocket)
	public:
	virtual void OnReceive(int nErrorCode);
	virtual void OnClose(int nErrorCode);
	//}}AFX_VIRTUAL

	// Generated message map functions
	//{{AFX_MSG(CDDNSSocket)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

	// Implementation	
private:
	CMainFrame&				m_rMain;
};

#endif // !defined(AFX_DDNSSOCKET_H__9B492838_5B89_42E7_B3BB_D971B9633FA6__INCLUDED_)

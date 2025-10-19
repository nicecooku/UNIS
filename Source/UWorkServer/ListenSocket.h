#if !defined(AFX_LISTENSOCKET_H__A509D24B_E5A5_4FAD_A30E_2F296C7D35D9__INCLUDED_)
#define AFX_LISTENSOCKET_H__A509D24B_E5A5_4FAD_A30E_2F296C7D35D9__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ListenSocket.h : header file
//
//#include <Afxsock.h>
#include "../Common/MySocket.h"

/////////////////////////////////////////////////////////////////////////////
// CListenSocket command target

//class CListenSocket : public CSocket
class CListenSocket : public CMySocket
{
// Attributes
public:
	CWnd	*m_parent;
// Operations
public:
	CListenSocket();
	virtual ~CListenSocket();
	bool SocketInitial(CWnd *parent);

// Overrides
public:
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CListenSocket)
	public:
	virtual void OnAccept(int nErrorCode);
	virtual void OnClose(int nErrorCode);
	//}}AFX_VIRTUAL

	// Generated message map functions
	//{{AFX_MSG(CListenSocket)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

// Implementation
protected:


};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTENSOCKET_H__A509D24B_E5A5_4FAD_A30E_2F296C7D35D9__INCLUDED_)

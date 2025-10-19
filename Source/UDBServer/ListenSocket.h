#if !defined(AFX_LISTENSOCKET_H__A509D24B_E5A5_4FAD_A30E_2F296C7D35D9__INCLUDED_)
#define AFX_LISTENSOCKET_H__A509D24B_E5A5_4FAD_A30E_2F296C7D35D9__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ListenSocket.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CListenSocket command target
#include "../Common/MySocket.h"
class CListenSocket : public CMySocket
{
// Attributes
public:

// Operations
public:
	CListenSocket();
	virtual ~CListenSocket();
	bool			fListenSocket; // 소켓 상태 (TRUE:정상, FALSE:해지)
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

#if !defined(AFX_VISITORTHREAD_H__80337675_6339_4A20_B272_2A77817A4E87__INCLUDED_)
#define AFX_VISITORHTHREAD_H__80337675_6339_4A20_B272_2A77817A4E87__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// VisitorThread.h : header file
//


/////////////////////////////////////////////////////////////////////////////
// CVisitorThread thread

typedef struct {
	long uid;
	char name[SIZE_NAME+1];
	char uniqueid[SIZE_UNIQUEID+1];
	long blacklist;
	char regdate[SIZE_DATETIME+1];
	char company[SIZE_COMPANY+1];
	char info[SIZE_INFO+1];
	char phone[SIZE_PHONE+1];
	char email[SIZE_EMAIL+1];
	char address[SIZE_ADDRESS+1];
	char remark[SIZE_REMARK+1];
} VISITOR_INFO;

class CVisitorThread : public CThread
{
public:
	CVisitorThread();           // protected constructor used by dynamic creation
	CVisitorThread(CMainFrame& rMain);
	virtual ~CVisitorThread();

// Attributes
private:
	BOOL m_br;
	CMainFrame& m_rMain;

// Operations
public:
	void Run();

	bool FinishVisitor();
	bool DeleleVisitor();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CVisitorThread)
	public:
	//}}AFX_VIRTUAL
};

#endif // !defined(AFX_VISITORTHREAD_H__80337675_6339_4A20_B272_2A77817A4E87__INCLUDED_)

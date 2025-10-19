#if !defined(AFX_UDBCLIENT_H__F938A989_8311_45D3_9DF8_F2A2817CCF4B__INCLUDED_)
#define AFX_UDBCLIENT_H__F938A989_8311_45D3_9DF8_F2A2817CCF4B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// UDBClient.h : header file
//
#define SIZE_APP_VERSION	64

#include "../MySocket.h"
#include "UDBDefine.h"

/////////////////////////////////////////////////////////////////////////////
// CUDBClient command target
class CUDBClient : public CMySocket
{
// Attributes
public:
	CRITICAL_SECTION		m_cs;
	long	regState;	// ODBC 등록상태 ==> 0:미확인(확인필요), 1:등록확인(Entry에 있음), 2:미등록확인(Entry에 없음) * 최초 1회만 체크함
	bool	fConnSvr;	// 서버 연결상태 (F:단절, T:연결)
	bool	fStateDB;	// DB 상태(F:비정상=>재접속필요, T:정상)
	long	dbType; // 0:Unknown, 1:Access, 2:MSSQL, 3:Oracle, 4:UNISQL
	BYTE	errType;
	CString	odbcName;
	CString	errCode;
	PacketItem	spi;	// Send Packet Item
	PacketItem	rpi;	// Recv Packet Item
	CPtrList	colList;
	CPtrList	bindList;
	CString		strMsgFold;

// Operations
public:
	CUDBClient();
	virtual ~CUDBClient();

	void ErrorMessage(LPCSTR msg);
	CString ErrorString(LPCSTR msg);
	BYTE GetErrorCode(LPSTR code);

	BYTE svrConnect(LPCSTR ip, UINT port, char *pszVersion=NULL);
	BYTE svrDisconnect();
	BYTE dbGetSource(LPCSTR on, LPCSTR ou, LPCSTR op, PSTR pszDesp=NULL);
	BYTE dbSetEntry(LPCSTR pDSN, long dbType, LPCSTR strPath, LPCSTR strFile);
	BYTE dbConnectOption(long fIsolate, long param2 = 0, long param3 = 0);
	BYTE dbConnect(LPCSTR on, LPCSTR ou, LPCSTR op);
	BYTE dbDisconnect();
	BYTE dbRecordRead(LPCSTR tName, int count, LPCSTR wq, ...);
	BYTE dbRecordWrite(LPCSTR tName, int count, ...);
	BYTE dbRecordUpdate(LPCSTR tName, int count, LPCSTR wq, ...);
	BYTE dbRecordDelete(LPCSTR tName, LPCSTR wq);
	BYTE dbFetchBindCol(LPCSTR wq, int count, ...);
	BYTE dbFetchRead(LPCSTR tName, int count, LPCSTR wq, ...);
	BYTE dbFetchGet();
	BYTE dbFetchWrite(LPCSTR tName, int count, ...);
	BYTE dbFetchPut();
	BYTE dbFetchEnd();
	BYTE dbSetTransactMode(long mode);
	BYTE dbGetRecordCount(LPCSTR tName, LPCSTR wq, long *pRet);
	BYTE dbGetFieldLength(LPCSTR tName, LPCSTR fName, LPCSTR wq, long *pRet);
	BYTE dbExecuteQuery(LPCSTR query);
	BYTE dbExecuteTransact(long endTran);
	BYTE dbBackup(LPCSTR strFileName = "");
	BYTE dbGetMDBPath(PSTR pszPath);
	BYTE dbTestFunc(LPCSTR query);
	BYTE dbCallProcDirect(LPCSTR procQuery, int count, ...);
	BYTE dbCallProcBinding(LPCSTR procName, int count, ...);
	bool IsNeedReconnect();

protected:
	// Internal Function
	bool _AddParamList(PacketItem *ppi, BYTE type, long len, const void *data);
	void _RemoveParamList(PacketItem *ppi);
	void _RemoveColumnList(CPtrList& colList);
	void _RemoveBindingList(CPtrList& bindList);
	bool _SendPacket(PacketItem *ppi);
	bool _RecvPacket(BYTE sendType, PacketItem *ppi);
	CString _GetLastErrorCode();
// Overrides
public:
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUDBClient)
	public:
	virtual void OnClose(int nErrorCode);
	//}}AFX_VIRTUAL

	// Generated message map functions
	//{{AFX_MSG(CUDBClient)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

// Implementation
protected:
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UDBCLIENT_H__F938A989_8311_45D3_9DF8_F2A2817CCF4B__INCLUDED_)

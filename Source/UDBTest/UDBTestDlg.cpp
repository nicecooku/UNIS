// UDBTestDlg.cpp : implementation file
//

#include "stdafx.h"
#include "UDBTest.h"
#include "UDBTestDlg.h"

#include <sqlext.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

void SetText(CWnd* pWnd, LPCSTR str)
{
	pWnd->SetWindowText(str);
	pWnd->UpdateWindow();
}
/////////////////////////////////////////////////////////////////////////////
// CUDBTestDlg dialog

CUDBTestDlg::CUDBTestDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CUDBTestDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CUDBTestDlg)
	m_serverPORT = 0;
	m_msg = _T("");
	m_aaa = _T("");
	m_bbb = 0;
	m_dns = _T("");
	m_id = _T("");
	m_pwd = _T("");
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
}

void CUDBTestDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CUDBTestDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_SERVERIP, m_serverIP);
	DDX_Text(pDX, IDC_ED_SERVERPORT, m_serverPORT);
	DDX_Text(pDX, IDC_ED_MESSAGE, m_msg);
	DDX_Text(pDX, IDC_ED_AAA, m_aaa);
	DDX_Text(pDX, IDC_ED_BBB, m_bbb);
	DDX_Text(pDX, IDC_ED_DNS, m_dns);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_PWD, m_pwd);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CUDBTestDlg, CDialog)
	//{{AFX_MSG_MAP(CUDBTestDlg)
	ON_BN_CLICKED(IDC_BT_SVRCONNECT, OnBtSvrConnect)
	ON_BN_CLICKED(IDC_BT_SVRDISCONNECT, OnBtSvrDisconnect)
	ON_BN_CLICKED(IDC_BT_DBCONNECT, OnBtDbConnect)
	ON_BN_CLICKED(IDC_BT_DBDISCONNECT, OnBtDbDisconnect)
	ON_BN_CLICKED(IDC_BT_RECORDREAD, OnBtRecordRead)
	ON_BN_CLICKED(IDC_BT_FETCHREAD, OnBtFetchRead)
	ON_BN_CLICKED(IDC_BT_RECORDWRITE, OnBtRecordWrite)
	ON_BN_CLICKED(IDC_BT_FETCHWRITE, OnBtFetchWrite)
	ON_BN_CLICKED(IDC_BT_RECORDDELETE, OnBtRecordDelete)
	ON_BN_CLICKED(IDC_BT_EXECUTE, OnBtExecute)
	ON_BN_CLICKED(IDC_BT_RECORDUPDATE, OnBtRecordUpdate)
	ON_BN_CLICKED(IDC_BT_GETSOURCE, OnBtGetSource)
	ON_BN_CLICKED(IDC_BT_SETENTRY, OnBtSetEntry)
	ON_BN_CLICKED(IDC_BT_TEST, OnBtTest)
	ON_BN_CLICKED(IDC_BT_LOOP_START, OnBtLoopStart)
	ON_BN_CLICKED(IDC_BT_LOOP_STOP, OnBtLoopStop)
	ON_BN_CLICKED(IDC_BT_DBCONNECT2, OnBtDbConnect2)
	ON_BN_CLICKED(IDC_BT_DBDISCONNECT2, OnBtDbDisconnect2)
	ON_BN_CLICKED(IDC_BT_SVRCONNECT2, OnBtSvrConnect2)
	ON_BN_CLICKED(IDC_BT_SVRDISCONNECT2, OnBtSvrDisconnect2)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUDBTestDlg message handlers

BOOL CUDBTestDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	m_serverIP.SetAddress(127, 0, 0, 1);
	m_serverPORT = 9872;
	
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, "AAA", LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(1, "BBB", LVCFMT_CENTER, 50);


	m_dns = "test";
	m_id = "testuser";
	m_pwd = "testamho";

//	m_dns = "ucc_jju";
//	m_id = "user_am";
//	m_pwd = "smartcard";

	UpdateData(FALSE);
	return TRUE;  // return TRUE  unless you set the focus to a control
}

void CUDBTestDlg::OnBtSvrConnect()
{
	UpdateData(TRUE);

	BYTE	ip[4];
	char	ipStr[128];
	m_serverIP.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	sprintf(ipStr, "%d.%d.%d.%d", ip[0], ip[1],ip[2],ip[3]);
	retVal = dbsvr.svrConnect(ipStr, m_serverPORT);
	if(retVal == RSP_OK) m_msg = "Server Connect Success !!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Server connect Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}

	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtSvrConnect2()
{
	UpdateData(TRUE);

	BYTE	ip[4];
	char	ipStr[128];
	m_serverIP.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	sprintf(ipStr, "%d.%d.%d.%d", ip[0], ip[1],ip[2],ip[3]);

	// test¿ë 2¿¬°á
	retVal = dbsvr2.svrConnect(ipStr, m_serverPORT);
	if(retVal == RSP_OK) m_msg = "Server Connect 2 Success !!!";
	else
	{
		errType = dbsvr2.GetErrorCode(errCode);
		m_msg.Format("Server connect 2 Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}

	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtSvrDisconnect() 
{
	retVal = dbsvr.svrDisconnect();
	if(retVal == RSP_OK) m_msg = "Server Disconnect Success !!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Server disconn Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}

	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtSvrDisconnect2() 
{
	retVal = dbsvr2.svrDisconnect();
	if(retVal == RSP_OK) m_msg = "Server Disconnect 2 Success !!!";
	else
	{
		errType = dbsvr2.GetErrorCode(errCode);
		m_msg.Format("Server disconn 2 Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtGetSource() 
{
	retVal = dbsvr.dbGetSource(m_dns, m_id, m_pwd);
	if(retVal == RSP_OK) m_msg = "Get ODBC Source OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Get Source Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtSetEntry() 
{
	retVal = dbsvr.dbSetEntry(m_dns, DB_ACCESS, "C:\\aaaa\\", "test.mdb");
	if(retVal == RSP_OK) m_msg = "Set ODBC Set Entry OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Set Entery Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtDbConnect() 
{
	UpdateData(TRUE);

	retVal = dbsvr.dbConnect(m_dns, m_id, m_pwd);
	if(retVal == RSP_OK) m_msg = "Database Connect OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("UDB connect Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtDbConnect2() 
{
	UpdateData(TRUE);

	retVal = dbsvr2.dbConnectOption(1);
//	retVal = dbsvr2.dbConnectOption(0);

	retVal = dbsvr2.dbConnect(m_dns, m_id, m_pwd);
	if(retVal == RSP_OK) m_msg = "Database Connect 2 OK.!!!";
	else
	{
		errType = dbsvr2.GetErrorCode(errCode);
		m_msg.Format("UDB connect 2 Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}


void CUDBTestDlg::OnBtDbDisconnect() 
{
	retVal = dbsvr.dbDisconnect();
	if(retVal == RSP_OK) m_msg = "Database Disconnect OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("UDB Disconnect Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}

	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtDbDisconnect2() 
{
	retVal = dbsvr2.dbDisconnect();
	if(retVal == RSP_OK) m_msg = "Database Disconnect 2 OK.!!!";
	else
	{
		errType = dbsvr2.GetErrorCode(errCode);
		m_msg.Format("UDB Disconnect 2 Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}

	UpdateData(FALSE);
}

/*
void CUDBTestDlg::OnBtRecordRead() 
{
	m_lclist.DeleteAllItems();
	char	a[51];
	long	b;
	long	aLen, bLen;
	char	wq[128];

	sprintf(wq, "");

	memset(a, 0x00, sizeof a);b = 0;
	retVal = dbsvr.dbRecordRead("nTest", 2, wq,
			"aaa", COL_VCHAR, a, sizeof a, &aLen,
			"bbb", COL_LONG, &b, sizeof b, &bLen);
	if(retVal == RSP_OK)
	{
		m_msg = "DB Record Read OK.!!!";
		CString str;
		m_lclist.InsertItem(0, a);
		str.Format("%d", b);
		m_lclist.SetItemText(0, 1, str);
	}
	else if(retVal == RSP_NODATA)
	{
		m_msg = "There is no record.!!!";
	}
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Record Read Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtFetchRead() 
{
	char	a[51];
	long	b;
	long	aLen, bLen;
	char	wq[128];

	m_lclist.DeleteAllItems();
	
	sprintf(wq, "");
	retVal = dbsvr.dbFetchRead("nTest", 2, wq,
			"aaa", COL_VCHAR, a, sizeof a, &aLen,
			"bbb", COL_LONG, &b, sizeof b, &bLen);
	if(retVal == RSP_OK)
	{
		CString str;
		long	count = 0;
		memset(a, 0x00, sizeof a);b = 0;
		while(dbsvr.dbFetchGet() == RSP_OK)
		{
			CString str;
			m_lclist.InsertItem(0, a);
			str.Format("%d", b);
			m_lclist.SetItemText(0, 1, str);
			memset(a, 0x00, sizeof a);b = 0;
		}
		m_msg = "DB Fetch Read OK.!!!";
	}
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Fetch Read Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	
	dbsvr.dbFetchEnd();
	UpdateData(FALSE);
}
*/

void CUDBTestDlg::OnBtRecordRead() 
{
	m_lclist.DeleteAllItems();
	char	a[51];

	TIMESTAMP_STRUCT	b;

	long	aLen, bLen;
	char	wq[128];

	sprintf(wq, "");

	memset(a, 0x00, sizeof a);
	retVal = dbsvr.dbRecordRead("am.am_sub", 2, wq,
			"sub_scid", COL_VCHAR, a, sizeof a, &aLen,
			"sub_updt", COL_TIMESTAMP, &b, sizeof b, &bLen);

	if(retVal == RSP_OK)
	{
		m_msg = "DB Record Read OK.!!!";
		CString str;
		m_lclist.InsertItem(0, a);
		str.Format("%04d-%02d-%02d %02d:%02d:%02d.%04d", b.year, b.month, b.day, b.hour, b.minute, b.second, b.fraction);
		m_lclist.SetItemText(0, 1, str);
	}
	else if(retVal == RSP_NODATA)
	{
		m_msg = "There is no record.!!!";
	}
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Record Read Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtFetchRead() 
{
	char	a[51];
	TIMESTAMP_STRUCT	b;
	long	aLen, bLen;
	char	wq[128];

	m_lclist.DeleteAllItems();
	
	sprintf(wq, "");
	retVal = dbsvr.dbFetchRead("am.am_sub", 2, wq,
			"sub_scid", COL_VCHAR, a, sizeof a, &aLen,
			"sub_updt", COL_TIMESTAMP, &b, sizeof b, &bLen);
	if(retVal == RSP_OK)
	{
		CString str;
		long	count = 0;
		memset(a, 0x00, sizeof a);
		memset(&b, 0x00, sizeof b);
		while(dbsvr.dbFetchGet() == RSP_OK)
		{
			CString str;
			m_lclist.InsertItem(0, a);
			str.Format("%04d-%02d-%02d %02d:%02d:%02d.%04d", b.year, b.month, b.day, b.hour, b.minute, b.second, b.fraction);
			m_lclist.SetItemText(0, 1, str);
			memset(a, 0x00, sizeof a);
			memset(&b, 0x00, sizeof b);
		}
		m_msg = "DB Fetch Read OK.!!!";
	}
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Fetch Read Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	
	dbsvr.dbFetchEnd();
	UpdateData(FALSE);
}


void CUDBTestDlg::OnBtRecordWrite() 
{
	UpdateData(TRUE);

	char	aaa[51];
	strcpy(aaa, "aaaabbbb");
	long	b;

	b = m_bbb;
	retVal = dbsvr.dbRecordWrite("nTest", 2,
			"aaa", COL_VCHAR, aaa, 8,
			"bbb", COL_LONG, &b, 4);

	if(retVal == RSP_OK) m_msg = "DB Record Write OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Record Write Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtFetchWrite() 
{
	UpdateData(TRUE);

	long	b;
	long	aLen, bLen;

	char	aaa[51];
	strcpy(aaa, "aaaabbbb");
	aLen = 8;
	b = m_bbb;
	bLen = 4;

	retVal = dbsvr.dbFetchWrite("nTest", 2,
			"aaa", COL_VCHAR, aaa, 10, &aLen,
			"bbb", COL_LONG, &b, 4, &bLen);
	if(retVal == RSP_OK)
	{
		for(int i = 0; i < m_bbb; i++)
		{
			b = i;
			if(dbsvr.dbFetchPut() != RSP_OK) break;
		}
	}

	dbsvr.dbFetchEnd();

	if(retVal == RSP_OK)
	{
		m_msg = "DB Fetch Write OK.";
	}
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Fetch Write Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	UpdateData(FALSE);
}

/*
void CUDBTestDlg::OnBtRecordUpdate() 
{
	UpdateData(TRUE);
	
	char	wq[128];
	long	ccc = 777;

	sprintf(wq, "where bbb = %d", m_bbb);
	retVal = dbsvr.dbRecordUpdate("nTest", 2, wq,
			"aaa", COL_VCHAR, m_aaa.GetBuffer(0), m_aaa.GetLength(),
			"bbb", COL_LONG, &ccc, sizeof(long));
	if(retVal == RSP_OK) m_msg = "DB Record Update OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Record Update Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	UpdateData(FALSE);
}
*/

void CUDBTestDlg::OnBtRecordUpdate() 
{
	UpdateData(TRUE);
	
	char	wq[128];
	long	ccc = 777;

	TIMESTAMP_STRUCT	b;
	b.year = 2010;
	b.month = 8;
	b.day = 9;
	b.hour = 9;
	b.minute = 9;
	b.second = 9;
	b.fraction = 333000000;

	sprintf(wq, "where sub_scid = '10000'", m_bbb);
	retVal = dbsvr.dbRecordUpdate("am.am_sub", 1, wq,
			"sub_updt", COL_TIMESTAMP, &b, sizeof b);
	if(retVal == RSP_OK) m_msg = "DB Record Update OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Record Update Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	UpdateData(FALSE);
}


void CUDBTestDlg::OnBtRecordDelete() 
{
	UpdateData(TRUE);

	char	wq[128];

	sprintf(wq, "where bbb = %d", m_bbb);
	retVal = dbsvr.dbRecordDelete("nTest", wq);
	if(retVal == RSP_OK) m_msg = "DB Record Delete OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("Record Delete Fail.!!!(Error : %x, %s)", errType, errCode);
		fLoop = false;
		AfxMessageBox(m_msg);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtExecute() 
{
	UpdateData(TRUE);
	
	retVal = dbsvr.dbExecuteQuery(m_aaa.GetBuffer(0));
	if(retVal == RSP_OK) m_msg = "Query Execute OK.!!!";
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("UDB Execute Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtTest() 
{
	UpdateData(TRUE);

	retVal = dbsvr.dbTestFunc("");
	if(retVal == RSP_OK) m_msg.Format("Query Execute OK.!!!");
	else
	{
		errType = dbsvr.GetErrorCode(errCode);
		m_msg.Format("UDB Execute Fail.!!!(Error : %x, %s)", errType, errCode);
	}
	UpdateData(FALSE);
}

void CUDBTestDlg::OnBtLoopStart() 
{
	UpdateData(TRUE);

	fLoop = true;

	int count = 0;
	MSG	msg;

	while(fLoop)
	{
		OnBtSvrConnect();
		OnBtDbConnect();

//		Sleep(20);
		OnBtRecordRead();
//		Sleep(20);
		OnBtRecordWrite();
//		Sleep(20);
		OnBtRecordDelete();
//		Sleep(20);

		OnBtDbDisconnect();
		OnBtSvrDisconnect();

		Sleep(50);

		m_msg.Format("Loop Count = %d", count);
		SetText(GetDlgItem(IDC_ED_MESSAGE), m_msg);
		UpdateData(FALSE);
		count++;

		while(::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}

	}
}

void CUDBTestDlg::OnBtLoopStop() 
{
	fLoop = false;
}


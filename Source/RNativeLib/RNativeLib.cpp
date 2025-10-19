// RNativeLib.cpp : Defines the initialization routines for the DLL.
//

#include "stdafx.h"
#include "RNativeLib.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//
//	Note!
//
//		If this DLL is dynamically linked against the MFC
//		DLLs, any functions exported from this DLL which
//		call into MFC must have the AFX_MANAGE_STATE macro
//		added at the very beginning of the function.
//
//		For example:
//
//		extern "C" BOOL PASCAL EXPORT ExportedFunction()
//		{
//			AFX_MANAGE_STATE(AfxGetStaticModuleState());
//			// normal function body here
//		}
//
//		It is very important that this macro appear in each
//		function, prior to any calls into MFC.  This means that
//		it must appear as the first statement within the 
//		function, even before any object variable declarations
//		as their constructors may generate calls into the MFC
//		DLL.
//
//		Please see MFC Technical Notes 33 and 58 for additional
//		details.
//

/////////////////////////////////////////////////////////////////////////////
// CRNativeLibApp

BEGIN_MESSAGE_MAP(CRNativeLibApp, CWinApp)
	//{{AFX_MSG_MAP(CRNativeLibApp)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRNativeLibApp construction

CRNativeLibApp::CRNativeLibApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
		0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
	SeedRoundKey(pdwRoundKey, pbUserKey);


}

/////////////////////////////////////////////////////////////////////////////
// The one and only CRNativeLibApp object

CRNativeLibApp	theApp;
System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CRNativeLibApp initialization

BOOL CRNativeLibApp::InitInstance()
{
	/*
	if (!AfxSocketInit())
	{
		AfxMessageBox(IDP_SOCKETS_INIT_FAILED);
		return FALSE;
	}
	*/
	AFX_MANAGE_STATE(AfxGetStaticModuleState()); // DLL에서 Dialog를 띄우기 위해 필요
	

	WSADATA          wsd;
	if(WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		AfxMessageBox("Could not initialize Socket");
		return FALSE;
	}
	
	//sc = new System_Config;
	//memset(sc, 0, sizeof(System_Config));

	/*
	sc.listHoliday = new CPtrList();
	sc.listShift = new CPtrList();
	sc.listWork = new CPtrList();
	sc.listMoney = new CPtrList();
	*/
	//uwp.psc = &sc;
	//udb = new CUDBClient();

	uwp.psc = &sc;

	return TRUE;
}

int CRNativeLibApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	//if(udb) delete udb;

	WSACleanup();
	//delete sc;
	/*
	delete sc.listHoliday;
	delete sc.listShift;
	delete sc.listWork;
	delete sc.listMoney;
	*/

	return CWinApp::ExitInstance();
}


BOOL CRNativeLibApp::UDBConnect(LPCSTR pOdbcName, LPCSTR pLogonID, LPCSTR pLogonPW) 
{
	// 기본 Database 연결
	if(theApp.udb.svrConnect(sc.udbServerIP, sc.udbServerPort, theApp.m_szUDBVersion) != RSP_OK)
	{
		theApp.udb.ErrorMessage("[C:UDB] Fail to connect UDB_Server");
		return FALSE;
	}
	if(theApp.udb.dbGetSource(pOdbcName, pLogonID, pLogonPW) != RSP_OK)
	{
		theApp.udb.ErrorMessage("[C:UDB] Fail to get UNIS_Database Source.");
		theApp.udb.svrDisconnect();
		return FALSE;
	}
	
	if(theApp.udb.dbConnect(pOdbcName, pLogonID, pLogonPW) != RSP_OK)
	{
		theApp.udb.ErrorMessage("[C:UDB] Fail to connect UNIS_Database");
		theApp.udb.svrDisconnect();
		return FALSE;
	}
	
	return TRUE;
}

//BOOL CRNativeLibApp::UDBDisconnect(CUDBClient* udb) 
BOOL CRNativeLibApp::UDBDisconnect() 
{
	theApp.udb.dbDisconnect();
	theApp.udb.svrDisconnect();

	/*
	if(udb)
	{
		udb.dbDisconnect();
		udb.svrDisconnect();
	}
	else
	{
		theApp.udb.dbDisconnect();
		theApp.udb.svrDisconnect();
	}
	*/
	return TRUE;
}
// MainFrame.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "ImkeySerialManager.h"

#include "NTServiceThread.h"
#include "MainFrame.h"
#include "MsgOutThread.h"
#include "Util.h"
#include "CheckThread.h"
#include "DBFunction.h"
#include "MobileKeyProcessor.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
HANDLE				g_hEventMsgOut;
CPtrList			g_lstMsgOut;
char				g_szInstallPath[MAX_PATH+1];

CCheckThread		*g_pCheckThread;
CMsgOutThread		*g_pMsgOutThread;

/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_WM_CREATE()
	ON_WM_COPYDATA()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

static UINT indicators[] =
{
	ID_SEPARATOR,           // status line indicator
	ID_INDICATOR_CAPS,
	ID_INDICATOR_NUM,
	ID_INDICATOR_SCRL,
};

/////////////////////////////////////////////////////////////////////////////
// CMainFrame construction/destruction

CMainFrame::CMainFrame()
{
	// TODO: add member initialization code here
	
	m_bTerminate = FALSE;
	g_pMsgOutThread = NULL;
	g_pCheckThread = NULL;
	m_fInitializeServer = false;

	m_pMobileKeyProcessor = NULL;

	g_hEventMsgOut = CreateEvent(NULL, TRUE, FALSE, NULL);
	g_pMsgOutThread = NULL;
	g_lstMsgOut.RemoveAll();

	InitializeGCS(GCS_MSGOUT, "csMsgOut");
}

CMainFrame::~CMainFrame()
{
	SAFE_DELETE(m_pNTServiceThread);
}

int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;

	m_Arg.argc = 2;
	m_Arg.argv[1] = ((CImkeySerialManagerApp *)AfxGetApp())->m_lpCmdLine;
	m_Arg.hWnd = m_hWnd;

	
#ifndef _DEBUG
	m_pNTServiceThread = new CNTServiceThread(*this);
#endif


	g_pCheckThread = new CCheckThread(*this);
	g_pMsgOutThread = new CMsgOutThread(*this);

	m_Arg.argc = 2;
	m_Arg.argv[1] = ((CImkeySerialManagerApp *)AfxGetApp())->m_lpCmdLine;
	m_Arg.hWnd = m_hWnd;
	
	m_fInitializeServer = true;
	
	m_pMobileKeyProcessor = new CMobileKeyProcessor(*this);
	
	if(stricmp(m_Arg.argv[1], "-v") == 0 ||
		stricmp(m_Arg.argv[1], "-i") == 0 ||
		stricmp(m_Arg.argv[1], "-u") == 0)
	{
		if(stricmp(m_Arg.argv[1], "-i") == 0)
		{
			
		}	
		return true;
	}

	
	//Main DB 연결시도
	DBConnect_Main();
	
	return 0;
}

BOOL CMainFrame::PreCreateWindow(CREATESTRUCT& cs)
{
	if( !CFrameWnd::PreCreateWindow(cs) )
		return FALSE;
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// CMainFrame diagnostics

#ifdef _DEBUG
void CMainFrame::AssertValid() const
{
	CFrameWnd::AssertValid();
}

void CMainFrame::Dump(CDumpContext& dc) const
{
	CFrameWnd::Dump(dc);
}

#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CMainFrame message handlers


void CMainFrame::DestoryObjects()
{
	message_output("Stop processing UNIS Server !!!");

	//DB 단절 전에 스레드 종료 작업
	if(g_pCheckThread)
	{
		g_pCheckThread->m_br = FALSE;
		SAFE_DELETE(g_pCheckThread);
	}
	
	SAFE_DELETE(m_pMobileKeyProcessor);
	

	g_pMsgOutThread->m_br = FALSE;
	g_pMsgOutThread->WaitForTermination(5000);

	while(g_lstMsgOut.GetCount())
	{
		free(g_lstMsgOut.GetTail());
		g_lstMsgOut.RemoveTail();
	}
	
	DeleteGCS(GCS_MSGOUT);
	SAFE_DELETE(g_pMsgOutThread);
	CloseHandle(g_hEventMsgOut);
}

BOOL CMainFrame::OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct) 
{
	// TODO: Add your message handler code here and/or call default
	
	switch(pCopyDataStruct->dwData)
	{
	case WM_CLOSE:
		DestoryObjects();
		OnClose();
		break;
	}
	return CFrameWnd::OnCopyData(pWnd, pCopyDataStruct);
}

void CMainFrame::UploadExportBarcode()
{
	if( strlen(m_pMobileKeyProcessor->m_AccessToken.c_str()) <= 0 )
	{
		message_output("UploadExportBarcode() RefreshToken NULL");
		return ;
	}

	CString strQ, strSynchDate = "";
	char d_lastdate[SIZE_DATEONLY + 1];		long l_lastdate;
	
	char d_barcodeno[50 + 1];				long l_barcodeno;
	char d_date[8 + 1];						long l_date;
	char d_login_id[30 + 1];				long l_login_id;
	char d_name[30 + 1];					long l_name;
	char d_factory_cd[200 + 1];				long l_factory_cd;
	char d_factory[200 + 1];				long l_factory;
	char d_no_so[50 + 1];					long l_no_so;
	char d_manager[30 + 1];					long l_manager;
	long d_exist;							long l_exist;
	CString strOrderList, strTemp;
	
	long nLen = 0;
	long nOldCount = 0, nNewCount = 0;
	
	BYTE retVal = theApp.udbMain.dbRecordRead("ExportSynchInfo", 2, "",
		"C_LastSynchDate", COL_CHAR, d_lastdate, sizeof(d_lastdate), &l_lastdate,
		"L_SynchCount", COL_LONG, &nOldCount, sizeof(LONG), &nLen);
	if(retVal != RSP_OK)
	{
		message_output("[BARCODE_MAIN] UploadExportBarcode() SynchInfo Read Fail!");
		return ;
	}

	strQ.Format("where C_Date = '%s' and C_StatusCD = '%s' and C_Factory_CD <> ''", d_lastdate, "주문전표");
	retVal = theApp.udbMain.dbRecordRead("ExportBarcode", 1, strQ,
		"COUNT(1)", COL_LONG, &nNewCount, sizeof(LONG), &nLen);
	if(retVal != RSP_OK)
	{
		message_output("[BARCODE_MAIN] UploadExportBarcode() SynchInfo Get Count Fail!");
		return ;
	}
	
	if(nNewCount >= nOldCount)
	{
		strQ.Format("where C_Date >= '%s' and C_StatusCD = '%s' and C_Factory_CD <> ''", d_lastdate, "주문전표");	
	}
	else
	{
		strQ.Format("where C_Date = '%s' and C_StatusCD = '%s' and C_Factory_CD <> ''", d_lastdate, "주문전표");
	}

	strQ += " order by C_Date";

	strOrderList = "[";

	bool bDateUpdate = false;
	long nRow = 0;
	nNewCount = 0;
	
	if(retVal == RSP_OK)
	{			
		retVal = theApp.udbMain.dbFetchRead("ExportBarcode", 9, strQ,
			"C_BarcodeNo", COL_VCHAR, d_barcodeno, sizeof(d_barcodeno), &l_barcodeno,
			"C_Date", COL_CHAR, d_date, sizeof(d_date), &l_date,
			"C_LoginID", COL_VCHAR, d_login_id, sizeof(d_login_id), &l_login_id,
			"C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
			"C_Factory_CD", COL_VCHAR, d_factory_cd, sizeof(d_factory_cd), &l_factory_cd,
			"C_Factory", COL_VCHAR, d_factory, sizeof(d_factory), &l_factory,
			"C_NO_SO", COL_VCHAR, d_no_so, sizeof(d_no_so), &l_no_so,
			"C_Manager", COL_VCHAR, d_manager, sizeof(d_manager), &l_manager,
			"L_Exist", COL_LONG, &d_exist, sizeof(LONG), &l_exist);

		while(retVal == RSP_OK)
		{
			memset(&d_barcodeno, 0x00, sizeof(d_barcodeno));
			memset(&d_date, 0x00, sizeof(d_date));
			memset(&d_login_id, 0x00, sizeof(d_login_id));
			memset(&d_name, 0x00, sizeof(d_name));
			memset(&d_factory_cd, 0x00, sizeof(d_factory_cd));
			memset(&d_factory, 0x00, sizeof(d_factory));
			memset(&d_no_so, 0x00, sizeof(d_no_so));
			memset(&d_manager, 0x00, sizeof(d_manager));

			retVal = theApp.udbMain.dbFetchGet();

			if(retVal == RSP_OK)
			{
				//업로드 구현

				if( strcmp(d_date, d_lastdate) != 0)
				{
					strcpy(d_lastdate, d_date);
					nNewCount = 0;
					bDateUpdate = true;
					break;
				}
				else
				{
					if(nNewCount < nOldCount)
					{
						nNewCount++;
						continue;
					}
					if(nRow > 100)
					{
						break;
					}
				}
			
				if(nRow > 0)
				{
					strOrderList += ",";
				}

				nRow++;
				nNewCount++;

				strTemp.Format("{\"serialno\":\"%s\", \"clientcd\":\"%s\",\"client\":\"%s\",\"outdate\":\"%s\", \"exist\":\"%d\"}", d_barcodeno, d_factory_cd, d_factory, d_date, d_exist);			
				strOrderList += strTemp;
			}
		}		
	}
	
	theApp.udbMain.dbFetchEnd();
	
	if(retVal == RSP_ERROR)
	{
		message_output("[BARCODE_MAIN] ExportSynchInfo Read Fail!!!");
	}

	if(nRow > 0)
	{
		strOrderList += "]";
	}
	else
	{
		strOrderList = "";
	}
	
	if(nRow > 0 || bDateUpdate == true)
	{
		DWORD dwRet = 0xffff;
		if(nRow > 0)
		{
			dwRet = m_pMobileKeyProcessor->UploadOrderList(strOrderList.GetBuffer(0));
#ifdef _DEBUG
			strOrderList += "\r\n";
			FILE *pFile;
			pFile = fopen("c:\\order.txt", "at");
			if(pFile)
			{
				fwrite(strOrderList.GetBuffer(0), strOrderList.GetLength(), 1, pFile);
				fclose(pFile);
			}
#endif
			if(dwRet != 0)
			{
				message_output("UploadOrderList Error Result => ", dwRet);
			}
		}
		
		if(dwRet == 0 || bDateUpdate == true)
		{
			if(strlen(d_lastdate) <= 0)
			{
				strcpy(d_lastdate, "20000101");
				nNewCount = 0;
				retVal = theApp.udbMain.dbRecordWrite("ExportSynchInfo", 2,
					"C_LastSynchDate", COL_VCHAR, d_lastdate, strlen(d_lastdate),
					"L_SynchCount", COL_LONG, &nNewCount, sizeof(LONG));
			}
			else
			{				
				retVal = theApp.udbMain.dbRecordUpdate("ExportSynchInfo", 2, "",
				"C_LastSynchDate", COL_CHAR, d_lastdate, strlen(d_lastdate),
				"L_SynchCount", COL_LONG, &nNewCount, sizeof(LONG));
			}

			if(retVal != RSP_OK)
			{
				message_output("[BARCODE_MAIN] ExportSynchInfo Update Fail!!!", d_lastdate);
			}
		}
	}
}

BOOL CMainFrame::ProcessPartnerSynch()
{
	if(theApp.m_ExportDbInfo.info[0].IsUsed == 0 || theApp.m_ExportDbInfo.udb[0].fConnSvr == false || theApp.m_ExportDbInfo.udb[0].fStateDB == false) 
	{
		return true;
	}

	if( strlen(m_pMobileKeyProcessor->m_AccessToken.c_str()) <= 0 )
	{
		message_output("ProcessPartnerSynch() RefreshToken NULL");
		return true;
	}

	
	char d_partner_cd[7 + 1];				long l_partner_cd;
	char d_partner_nm[100 + 1];				long l_parner_nm;
	char d_insertdate[SIZE_DATETIME + 1] = {0,};	long l_insertdate;
	char d_lastdate[SIZE_DATETIME + 1] = {0,};		long l_lastdate = 0;
	
	long nLen = 0;
	long nOldCount = 0, nNewCount = 0;


	CString strQ;	
	CString strPartnerList, strTemp;
	
	BYTE retVal = theApp.udbMain.dbRecordRead("PartnerSynchInfo", 2, "",
		"C_LastSynchDate", COL_CHAR, d_lastdate, sizeof(d_lastdate), &l_lastdate,
		"L_SynchCount", COL_LONG, &nOldCount, sizeof(LONG), &nLen);
	if(retVal == RSP_ERROR)
	{
		message_output("[BARCODE_MAIN] ProcessPartnerSynch() PartnerSynchInfo Read Fail!");
		return false;
	}	

	if(strlen(d_lastdate) <= 0)
	{
		strQ.Format("where CD_COMPANY = '%s' and DTS_INSERT is null", "1000");
	}
	else
	{
		strQ.Format("where CD_COMPANY = '%s' and DTS_INSERT = '%s'", "1000", d_lastdate);
	}
	
    retVal = theApp.m_ExportDbInfo.udb[0].dbRecordRead("MA_PARTNER", 1, strQ,
			"COUNT(1)", COL_LONG, &nNewCount, sizeof(LONG), &nLen);

	if(strlen(d_lastdate) <= 0)
	{
		goto JUMP;
	}
	
	if(retVal != RSP_OK)
	{
		message_output("[BARCODE_MAIN] ProcessPartnerSynch() PartnerSynchInfo Get Count Fail!");
		return false;
	}

	if(nNewCount >= nOldCount)
	{
		strQ.Format("where CD_COMPANY = '%s' and DTS_INSERT >= '%s'", "1000", d_lastdate);
	}
	else
	{
		strQ.Format("where CD_COMPANY = '%s' and DTS_INSERT > '%s'", "1000", d_lastdate);
	}

JUMP:
	strQ += " order by DTS_INSERT";


	strPartnerList += "[";

	bool bDateUpdate = false;
	long nRow = 0;	
	nNewCount = 0;
	retVal = theApp.m_ExportDbInfo.udb[0].dbFetchRead("MA_PARTNER", 3, strQ,
		"CD_PARTNER", COL_VCHAR, d_partner_cd, sizeof(d_partner_cd), &l_partner_cd,
		"LN_PARTNER", COL_VCHAR, d_partner_nm, sizeof(d_partner_nm), &l_parner_nm,
		"DTS_INSERT", COL_VCHAR, d_insertdate, sizeof(d_insertdate), &l_insertdate);

	while(retVal == RSP_OK)
	{
		memset(&d_partner_cd, 0x00, sizeof(d_partner_cd));
		memset(&d_partner_nm, 0x00, sizeof(d_partner_nm));
		memset(&d_insertdate, 0x00, sizeof(d_insertdate));

		retVal = theApp.m_ExportDbInfo.udb[0].dbFetchGet();

		if(retVal == RSP_OK)
		{
			if( strcmp(d_insertdate , d_lastdate) != 0)
			{
				strcpy(d_lastdate, d_insertdate);									
				nNewCount = 0;
				bDateUpdate = true;
				break;
				
			}
			else
			{
				if(nNewCount < nOldCount)
				{
					nNewCount++;
					continue;
				}			
				if(nRow > 100)
					break;
			}


			if(nRow > 0)
			{
				strPartnerList += ",";
			}

			nRow++;
			nNewCount++;

			//업로드 구현.		
			strTemp.Format("{\"ptnrcd\":\"%s\", \"ptnr\":\"%s\"}", d_partner_cd, d_partner_nm);			
			strPartnerList += strTemp;						
		}
	}

	theApp.m_ExportDbInfo.udb[0].dbFetchEnd();

	if(retVal == RSP_ERROR)
	{
		message_output("[NEOE] MA_PARTNER Read Fail!");
	}	

	if(nRow > 0)
	{
		strPartnerList += "]";
	}
	else
	{
		strPartnerList = "";
	}

	if(nRow > 0 || bDateUpdate == true)
	{
		DWORD dwRet = 0xffff;
		if(nRow > 0)
		{
			dwRet = m_pMobileKeyProcessor->UploadPartnerList(strPartnerList.GetBuffer(0));
#ifdef _DEBUG
			strPartnerList += "\r\n";
			FILE *pFile;
			pFile = fopen("c:\\list.txt", "at");
			if(pFile)
			{
				fwrite(strPartnerList.GetBuffer(0), strPartnerList.GetLength(), 1, pFile);
				fclose(pFile);
			}
#endif
			if(dwRet != 0)
			{
				message_output("ProcessPartnerSynch Error Result => ", dwRet);
			}			
		}		

		if(dwRet == 0 || bDateUpdate == true)
		{	
			if(strlen(d_lastdate) <= 0)
			{
				strcpy(d_lastdate, "20000101010101");
				nNewCount = 0;
				retVal = theApp.udbMain.dbRecordWrite("PartnerSynchInfo", 2, 
					"C_LastSynchDate", COL_VCHAR, d_lastdate, strlen(d_lastdate),
					"L_SynchCount", COL_LONG, &nNewCount, sizeof(LONG));
			}
			else
			{
				retVal = theApp.udbMain.dbRecordUpdate("PartnerSynchInfo", 2, "",
					"C_LastSynchDate", COL_VCHAR, d_lastdate, strlen(d_lastdate),
					"L_SynchCount", COL_LONG, &nNewCount, sizeof(LONG));			
			}
			if(retVal != RSP_OK)
			{
				message_output("[BARCODE_MAIN] PartnerSynchInfo Update Fail!!!", d_lastdate);
			}
		}
		
	}

	return true;
}


void CMainFrame::CheckRecallList()
{
	//입고 관련 변수
	char d_barcodeno[50 + 1];				long l_barcodeno;
	char d_date[8 + 1];						long l_date;
	long d_exist;							long l_exist;
	long d_gubun;							long l_gubun;

	//출고 관련 변수
	char d_exportdate[8 + 1];				long l_exportdate;
	char d_factory_cd[200 + 1];				long l_factory_cd;
	char d_factory[200 + 1];				long l_factory;	

	BOOL bUpdate = TRUE;

	CUDBClient	udb2;
	if(udb2.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort)) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return;
	}


	COleDateTime NowTime = COleDateTime::GetCurrentTime();	
	COleDateTime PrevTime;
	CString strPrevDate, strNowDate;	
	COleDateTimeSpan Span(-1, 0, 0, 0);		//새벽에 동기화를 할 것이므로 전달데이터를 동기화 체크함.

	PrevTime = NowTime + Span;

	strNowDate.Format("%04d%02d%02d", NowTime.GetYear(), NowTime.GetMonth(), NowTime.GetDay());
	strPrevDate.Format("%04d%02d%02d", PrevTime.GetYear(), PrevTime.GetMonth(), PrevTime.GetDay());

	CString strQ, strQ2;
	strQ.Format("where C_Date = '%s'", strPrevDate);

	long nOrderCount = 0;
	CString strTemp;
	CString strOrderList = "[";

	BYTE retVal = theApp.udbMain.dbFetchRead("ImportBarcode", 4, strQ,
		"C_BarcodeNo", COL_VCHAR, d_barcodeno, sizeof(d_barcodeno), &l_barcodeno,
		"C_Date", COL_VCHAR, d_date, sizeof(d_date), &l_date,
		"L_Exist", COL_LONG, &d_exist, sizeof(LONG), &l_exist,
		"L_Gubun", COL_LONG, &d_gubun, sizeof(LONG), &l_gubun);

	while(retVal == RSP_OK)
	{
		memset(&d_barcodeno, 0x00, sizeof(d_barcodeno));
		memset(&d_date, 0x00, sizeof(d_date));
		d_exist = 0;
		d_gubun = 0;

		memset(&d_exportdate, 0x00, sizeof(d_exportdate));
		memset(&d_factory_cd, 0x00, sizeof(d_factory_cd));
		memset(&d_factory, 0x00, sizeof(d_factory));

		retVal = theApp.udbMain.dbFetchGet();

		if(retVal == RSP_OK)
		{
			if(strlen(d_barcodeno) > 0)
			{
				strQ2.Format("where C_BarcodeNo = '%s'", d_barcodeno);
				
				BYTE retVal2 = udb2.dbRecordRead("ExportBarcode", 3, strQ2,
					"C_Date", COL_VCHAR, d_exportdate, sizeof(d_exportdate), &l_exportdate,
					"C_Factory_CD", COL_VCHAR, d_factory_cd, sizeof(d_factory_cd), &l_factory_cd,
					"C_Factory", COL_VCHAR, d_factory, sizeof(d_factory), &l_factory);
				if( (retVal2 == RSP_OK) && (strcmp(d_date, d_exportdate) > 0) )	//출고 데이터가 존재하고 입고일이 출고일보다 더 최근이라면
				{
					//해당 입고 데이터를 모바일키 서버에 전달함.
					
					if(nOrderCount > 0)
					{
						strOrderList += ",";
					}
					
					nOrderCount++;

					strTemp.Format("{\"serialno\":\"%s\", \"clientcd\":\"%s\",\"client\":\"%s\",\"outdate\":\"%s\", \"exist\":\"%d\"}", d_barcodeno, d_factory_cd, d_factory, d_date, 0);
					strOrderList += strTemp;					
				}
			}
		}
	}

	udb2.dbDisconnect();
	udb2.svrDisconnect();
	
	theApp.udbMain.dbFetchEnd();

	if(retVal == RSP_ERROR)
	{
		message_output("[BARCODE_MAIN] CheckRecallList Read Fail");
	}

	if(nOrderCount > 0)
	{
		strOrderList +="]";

		DWORD dwRet = m_pMobileKeyProcessor->UploadOrderList(strOrderList.GetBuffer(0));		

		if(dwRet == 0)
		{
			message_output("CheckRecallList() - UploadOrderList Success!!", strPrevDate);
		}
		else
		{
			message_output("CheckRecallList() - UploadOrderList Fail!!", strPrevDate);
			bUpdate = FALSE;
		}
	}
	else
	{
		strOrderList = "";
	}

	if(bUpdate)
	{
		WritePrivateProfileString("Import Synch Info", "SynchDate", strNowDate.GetBuffer(0), theApp.m_szINIPath);
	}
}

#include "StdAfx.h"
#include "ImkeySerialManager.h"
#include "CheckThread.h"
#include "DBFunction.h"
#include "MobileKeyProcessor.h"

// 사용중인 모든 DB 상태를 체크함(에러시 재접속함)
CCheckThread::CCheckThread(CMainFrame& rMain): rMain(rMain)
{
	ctDatabase = 0;
	ctMobileServer = 0;

	m_br = TRUE;
	Start();
}

CCheckThread::~CCheckThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CCheckThread::Run()
{
	while(m_br)
	{
		rMain.bCheckThread = true; // WatchDog 변경허용(동작중임)
	
		ctDatabase++;
		ctMobileServer++;

		if(ctDatabase >= CHECK_TIME_DATABASE)	//5초당 한번씩 체크
		{
			ctDatabase = 0;

			if(rMain.m_fInitializeServer)
			{
				CheckDatabaseProcess(rMain);
			}
		}
		
		//모바일키 서버 연동 관련 체크
		if(ctMobileServer >= CHECK_TIME_IMKEY)	
		{
			ctMobileServer = 0;

			if(rMain.m_fInitializeServer)
			{
				DWORD status = rMain.m_pMobileKeyProcessor->GetStatus();
				//if(status == STATUS_MOBILE_KEY_NORMAL)
				if(rMain.m_pMobileKeyProcessor->m_AccessToken.length() > 0)
				{					
					if(CheckUploadSynchTime())	//마지막 출고기록 업로드 관련 체
					{
						rMain.UploadExportBarcode();
					}
					
					if(CheckPartnerSynchTime())
					{
						rMain.ProcessPartnerSynch();
					}

					if(CheckYesterdayTime())
					{
						rMain.CheckRecallList();
					}
				}
			}			
		}

		Sleep(1000);
	}
}

BOOL CCheckThread::CheckDatabaseProcess(CMainFrame &rMain)
{
	if(!CheckDatabaseConnection_Main())
	{
		theApp.udbMain.fStateDB = false;
	}

	if(theApp.udbMain.fStateDB == false)
	{
		if(DBReconnect_Main() == TRUE)
		{
		
		}
	}

	// Export DB 체크
	if(theApp.m_ExportDbInfo.ExportNum > 0)
	{
		for(int i = 0; i < theApp.m_ExportDbInfo.ExportNum; i ++)
		{
			if(theApp.m_ExportDbInfo.info[i].IsUsed)
			{
				if(!CheckDatabaseConnection_Export(i)) theApp.m_ExportDbInfo.udb[i].fStateDB = false;
				if(theApp.m_ExportDbInfo.udb[i].fStateDB == false) DBReconnect_Export(i);
			}
			else
			{
				DBDisconnect_Export(i);
			}
		}
	}
	
	
	return TRUE;
}

BOOL CCheckThread::CheckUploadSynchTime()
{
	if(theApp.udbMain.fStateDB == false)
	{
		return FALSE;
	}

	return TRUE;

// 	char d_lastdate[SIZE_DATEONLY + 1] = {0,};			long l_lastdate;
// 	BYTE retVal = theApp.udbMain.dbRecordRead("SynchInfo", 1, "",
// 		"C_LastSynchDate", COL_CHAR, d_lastdate, sizeof(d_lastdate), &l_lastdate);
// 
// 	if(retVal != RSP_OK)
// 	{
// 		message_output("[BARCODE_MAIN] CheckUploadSynchTime() SynchInfo Read Fail");
// 		return FALSE;
// 	}	
// 	
// 	COleDateTime NowTime = COleDateTime::GetCurrentTime();
// 	COleDateTimeSpan Span(-1, 0, 0, 0);		//새벽에 동기화를 할 것이므로 전달데이터를 동기화 체크함.
// 	CString strNowDate, strNowTime;
// 	
// 	NowTime += Span;
// 	strNowDate.Format("%04d%02d%02d", NowTime.GetYear(), NowTime.GetMonth(), NowTime.GetDay());
// 	strNowTime.Format("%02d%02d", NowTime.GetHour(), NowTime.GetMinute());	
// 
// 	if( (strcmp(d_lastdate, strNowDate) <= 0) &&	//동기화 처리 전날 날짜가 DB에서 마지막 동기화한 날짜가 아니라면 
// 		(strcmp(strNowTime, theApp.m_szUploadSynchTime) == 0) )	//INI 정해진 동기화 시간과 일치한다면  
// 		
// 	{
// 		return TRUE;
// 	}
// 	else
// 	{
// 		return FALSE;
// 	}
}

BOOL CCheckThread::CheckPartnerSynchTime()
{
	return TRUE;

	
// 	COleDateTime NowTime = COleDateTime::GetCurrentTime();
// 
// 	CString strNowTime;
// 	strNowTime.Format("%02d%02d", NowTime.GetHour(), NowTime.GetMinute());
// 
// 	if(strcmp(theApp.m_szPartnerSynchTime, strNowTime) == 0)
// 	{
// 		return TRUE;
// 	}
// 	else
// 	{
// 		return FALSE;
// 	}
}

BOOL CCheckThread::CheckYesterdayTime()
{
	char szTemp[1024] = {0,};
	GetPrivateProfileString("Import Synch Info", "SynchDate", "20160308", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	
	
	COleDateTime NowTime = COleDateTime::GetCurrentTime();
	COleDateTimeSpan Span(-1, 0, 0, 0);		//새벽에 동기화를 할 것이므로 전달데이터를 동기화 체크함.
	CString strNowDate, strNowTime;
	
	NowTime += Span;
	strNowDate.Format("%04d%02d%02d", NowTime.GetYear(), NowTime.GetMonth(), NowTime.GetDay());
	strNowTime.Format("%02d%02d", NowTime.GetHour(), NowTime.GetMinute());	
	
	if( strcmp(szTemp, strNowDate) == 0 ) 
	{
		return TRUE;
	}
	else
	{
		return FALSE;
	}
}

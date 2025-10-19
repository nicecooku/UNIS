#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "TempLogThread.h"
#include "Terminal.h"
#include "User.h"

// UNIS_Temp의 로그를  UNIS로 옮김(udbLog 사용함)
CTempLogThread::CTempLogThread(CMainFrame& rMain): rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CTempLogThread::~CTempLogThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CTempLogThread::Run()

{
	while(m_br)
	{
		BYTE retVal = ProcessFromTempToMain(rMain);

		if(retVal == RSP_NODATA) Sleep(500); // 전송자료 없는 경우 0.5초 대기
		else if(retVal == RSP_ERROR) Sleep(5000); // DB 장애인 경우 5초 대기
		else Sleep(10); // 전송중 0.01초 대기(0.01초 마다 전송)
	}
}

BYTE ProcessFromTempToMain(CMainFrame& rMain)
{
	if(!theApp.udbTemp.fStateDB) return RSP_ERROR;
	if(!theApp.udbLog.fStateDB) return RSP_ERROR;

	char	sDate[9]={0,};
	char	sTime[7]={0,};
	//char    sName[SIZE_NAME+1]={0,};
	char	szUserName[SIZE_USER_NAME+1]={0,};
	//char    sUnique[SIZE_UNIQUEID+1]={0,};
	char	szUserUnique[SIZE_USER_UNIQUEID+1]={0,};
	char	sOffice[SIZE_OFFICE_CODE]={0,}; // 가변길이 적용 ==> kks
	char	sPost[SIZE_POST_CODE]={0,}; // 가변길이 적용 ==> kks
	char    sCard[SIZE_CARDNUM+1]={0,};
	long	nUID=0;
	long	nTID=0;
	long	nMatch=0;
	long	nMode=0;
	long	nResult=0;
	long	nType = 1;
	long	nIsPicture = 0;
	long	nEtc;
	long	len;
	long    nJobCode;
	char	logProperty[SIZE_LOG_PROPERTY+1];
	long	nDevice;
	strcpy(logProperty, "0000");
	
	BYTE retVal = theApp.udbTemp.dbRecordRead("tEnter", 18, "order by C_Date, C_Time", 
		"C_Date", COL_CHAR, sDate, sizeof(sDate), &len,
		"C_Time", COL_CHAR, sTime, sizeof(sTime), &len,
		"L_TID", COL_LONG, &nTID, sizeof(nTID), &len,
		"L_UID", COL_LONG, &nUID, sizeof(nUID), &len,
		"C_Name", COL_CHAR, szUserName, sizeof(szUserName), &len,
		"C_Unique", COL_CHAR, szUserUnique, sizeof(szUserUnique), &len,
		"C_Office", COL_CHAR, sOffice, sizeof(sOffice), &len,
		"C_Post", COL_CHAR, sPost, sizeof(sPost), &len,
		"C_Card", COL_CHAR, sCard, sizeof(sCard), &len,
		"L_UserType", COL_LONG, &nType, sizeof(nType), &len,
		"L_Mode", COL_LONG, &nMode, sizeof(nMode), &len,
		"L_MatchingType", COL_LONG, &nMatch, sizeof(nMatch), &len,
		"L_Result", COL_LONG, &nResult, sizeof(nResult), &len,
		"L_IsPicture", COL_LONG, &nIsPicture, sizeof(nIsPicture), &len,
		"L_Etc", COL_LONG, &nEtc, sizeof(nEtc), &len,
		"L_JobCode", COL_LONG, &nJobCode, sizeof(nJobCode), &len,
		"C_Property", COL_VCHAR, logProperty, sizeof(logProperty), &len,
		"L_Device", COL_LONG, &nDevice, sizeof(nDevice), &len);
	
	if(retVal == RSP_NODATA) return RSP_NODATA;
	else if(retVal == RSP_ERROR)
	{
		message_output("[R:tEnter] Fail to get UNIS_Temp record.!!!");
		return RSP_ERROR;
	}
	
	LOG_PROPERTY lp;
	lp.creator = logProperty[0];
	lp.savetype= logProperty[1];
	lp.viatemp = '1'; // UNIS_Temp 거침
	lp.actadmin= logProperty[3];
	
	char    sName[SIZE_NAME+1]={0,};
	char    sUnique[SIZE_UNIQUEID+1]={0,};
//#ifdef _CRYPTO
	if(theApp.m_sc.encryptedUserinfo)
	{	
		DecrytoString(sName, szUserName);	
		DecrytoString(sUnique, szUserUnique);	
	}
	else
	{
		_snprintf(sName, SIZE_NAME, szUserName);
		_snprintf(sUnique, SIZE_UNIQUEID, szUserUnique);
	}
//#else
//	sprintf(sName, szUserName);
//	sprintf(sUnique, szUserUnique);
//#endif

	// Temp에서 로그 가져오는것은 사진저장 처리 없음(Flag만 그대로 복사함, 사진 실제 데이타는 이미 저장되어 있음)
	bool bSaveMain = rMain.DBSaveAccessLogToUNIS_Main(sDate, sTime, nTID, nUID, sName, sUnique, sOffice, sPost, 
		sCard, nType, nMode, nMatch, nResult, nIsPicture, nEtc, nJobCode, NULL, lp, nDevice);
	
	bool bSaveEnter = rMain.DBSaveAccessLogToUNIS_Enter(sDate, sTime, nTID, nUID, sName, sUnique, sOffice, sPost,
		sCard, nType, nMode, nMatch, nResult, nIsPicture, nEtc, NULL);
	if(bSaveMain && bSaveEnter)
	{
		CString str;
		str.Format("delete from tenter where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTID, nUID);

		retVal = theApp.udbTemp.dbExecuteQuery(str);
		if(retVal == RSP_OK) return RSP_OK;
		else
		{
			message_output("[D:tEnter] Fail to delete UNIS_Temp record.!!!", nTID, nUID);
			return RSP_ERROR;
		}
	}
	else return RSP_ERROR;
}


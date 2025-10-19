#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "TransThread.h"
#include "Terminal.h"
#include "User.h"



// tEnter 테이블의 모든 미전송 자료(L_Trans = 0인 것)를 실시간으로 전송함
CTransThread::CTransThread(CMainFrame& rMain): rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CTransThread::~CTransThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CTransThread::Run()
{
	while(m_br)
	{
		if(theApp.udbTrans.regState == 2)
		{
			m_br = FALSE;// ODBC Entry에 미등록임 ==> 더이상 Trans 안함
			break;
		}
		BYTE retVal = ProcessTransEnterLog(rMain);
	

		if(retVal == RSP_NODATA) Sleep(500); // 전송자료 없는 경우 0.5초 대기
		else if(retVal == RSP_ERROR) Sleep(5000); // DB 장애인 경우 5초 대기
		else Sleep(10); // 전송중 0.01초 대기(0.01초 마다 전송)

	}
}

BYTE ProcessTransEnterLog(CMainFrame& rMain)
{
	if(!theApp.udbMain.fStateDB) return RSP_ERROR;
	if(!theApp.udbTrans.fStateDB) return RSP_ERROR;

	char	sDate[9]={0,};
	char	sTime[7]={0,};
	
	char	 szUserName[SIZE_USER_NAME+1]={0,};
	
	char	 szUserUnique[SIZE_USER_UNIQUEID+1]={0,};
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
	
	BYTE	retVal;
	CString str;
	str.Format("where L_Trans = 0 order by C_Date, C_Time");
	retVal = theApp.udbMain.dbRecordRead("tEnter", 18, str, 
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
	if(retVal == RSP_NODATA)
	{
		return RSP_NODATA;
	}
	else if(retVal == RSP_ERROR)
	{
		theApp.udbMain.fStateDB = false;
		message_output(theApp.udbMain.ErrorString("[R:tEnter] Fail to get Trans Log.!!!"));
		return RSP_ERROR;
	}

	char    sName[SIZE_NAME+1]={0,};
	char    sUnique[SIZE_UNIQUEID+1]={0,};
//	#ifdef _CRYPTO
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

	// 간혹 자료 없는데 RSP_OK가 넘어오기도 함
	if(strlen(sDate) == 0 || strlen(sTime) == 0)
	{
		str.Format("[UNIS_Trans] Record Data Error.!!! (Date:%s, Time:%s, UID:%d, TID:%d", sDate, sTime, nUID, nTID);
		message_output(str);
		return RSP_NODATA;
	}

	// 미전송 자료 있음 ==> 자료 전송 후 성공시 L_Trans Update(9)
	bool	bResult = true;
	long	uid;
	str.Format("where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTID, nUID);
	retVal = theApp.udbTrans.dbRecordRead("tEnter", 1, str,
		"L_UID", COL_LONG, &uid, sizeof LONG, &len);
	if(retVal == RSP_ERROR)
	{
		theApp.udbTrans.fStateDB = false;
		message_output(theApp.udbTrans.ErrorString("[R:tEnter] Fail to check UNIS_Trans.!!!"));
		return RSP_ERROR;
	}
	else if(retVal == RSP_NODATA) // 자료 전송
	{
		// 사진 저장 여부 처리
		long	savePic;
		BYTE	pPicBuff[10000];
		long	nPicSize;
		BYTE	*pPicAddr;
		
		if(theApp.m_sc.transPicture == 0) savePic = 0;
		else
		{
			if(nIsPicture == 0) savePic = 0;
			else // 사진 읽어오기
			{
				nPicSize = GetPictureImage(pPicBuff, sDate, sTime, nTID, nUID);
				if(nPicSize > MAX_PICTURE_SIZE) nPicSize = MAX_PICTURE_SIZE; //최대 크기 
				if(nPicSize == 0)
				{
					savePic = 0; // 사진 저장 없음
					str.Format("[UNIS_Enter] Fail to get picture image[%s,%s,%d,%d].!!!", sDate, sTime, nTID, nUID);
					message_output(str);
				}
				else
				{
					pPicAddr = pPicBuff;
					savePic = 1; // 사진 저장 있음
				}
			}
		}
		if(savePic == 0) nPicSize = 0;
		
		if(savePic == 1) // 사진 저장함
		{
			retVal = theApp.udbTrans.dbRecordWrite("tEnter", 16,
				"C_Date", COL_CHAR, sDate, strlen(sDate),
				"C_Time", COL_CHAR, sTime, strlen(sTime),
				"L_TID", COL_LONG, &nTID, sizeof LONG,
				"L_UID", COL_LONG, &nUID, sizeof LONG,
				"C_Name", COL_VCHAR, sName, strlen(sName),
				"C_Unique", COL_VCHAR, sUnique, strlen(sUnique),
				"C_Office", COL_VCHAR, sOffice, strlen(sOffice),
				"C_Post", COL_VCHAR, sPost, strlen(sPost),
				"C_Card", COL_VCHAR, sCard, strlen(sCard),
				"L_UserType", COL_LONG, &nType, sizeof LONG,
				"L_Mode", COL_LONG, &nMode, sizeof LONG,
				"L_MatchingType", COL_LONG, &nMatch, sizeof LONG,
				"L_Result", COL_LONG, &nResult, sizeof LONG,
				"L_IsPicture", COL_LONG, &savePic, sizeof LONG,
				"L_Etc", COL_LONG, &nEtc, sizeof LONG,
				"B_Picture", COL_LVBINARY, pPicAddr, nPicSize);
		}
		else
		{
			retVal = theApp.udbTrans.dbRecordWrite("tEnter", 15,
				"C_Date", COL_CHAR, sDate, strlen(sDate),
				"C_Time", COL_CHAR, sTime, strlen(sTime),
				"L_TID", COL_LONG, &nTID, sizeof LONG,
				"L_UID", COL_LONG, &nUID, sizeof LONG,
				"C_Name", COL_VCHAR, sName, strlen(sName),
				"C_Unique", COL_VCHAR, sUnique, strlen(sUnique),
				"C_Office", COL_VCHAR, sOffice, strlen(sOffice),
				"C_Post", COL_VCHAR, sPost, strlen(sPost),
				"C_Card", COL_VCHAR, sCard, strlen(sCard),
				"L_UserType", COL_LONG, &nType, sizeof LONG,
				"L_Mode", COL_LONG, &nMode, sizeof LONG,
				"L_MatchingType", COL_LONG, &nMatch, sizeof LONG,
				"L_Result", COL_LONG, &nResult, sizeof LONG,
				"L_IsPicture", COL_LONG, &savePic, sizeof LONG,
				"L_Etc", COL_LONG, &nEtc, sizeof LONG);
		}

		if(retVal == RSP_ERROR) // DB Error
		{
			theApp.udbTrans.fStateDB = false;
			str.Format("[W:tEnter] Fail to Trans LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTID, nUID);
			message_output(theApp.udbTrans.ErrorString(str));
			return RSP_ERROR;
		}
	}

	if(bResult) // L_Trans 값 업데이트 (9)
	{
		str.Format("UPDATE tEnter SET L_Trans = 9 where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTID, nUID);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal == RSP_ERROR)
		{
			theApp.udbMain.fStateDB = false;
			message_output(theApp.udbMain.ErrorString("[U:tEnter] Fail to change Trans Flag.!!!"));
			return RSP_ERROR;
		}
	}
	return RSP_OK;
}


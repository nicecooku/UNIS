// VisitorThread.cpp : implementation file
//

#include "stdafx.h"
#include "acserver.h"
#include "VisitorThread.h"

/////////////////////////////////////////////////////////////////////////////
// CVisitorThread

CVisitorThread::CVisitorThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CVisitorThread::~CVisitorThread()
{
	m_br = FALSE;
}

/////////////////////////////////////////////////////////////////////////////
// CVisitorThread message handlers

void CVisitorThread::Run()
{
	while (m_br)
	{
		Sleep(5000); // 5초
		
		if (theApp.m_sc.isVisitorFinish) FinishVisitor();
		if (theApp.m_sc.isVisitorDelete) DeleleVisitor();
	}
}

bool CVisitorThread::FinishVisitor()
{
	bool bResult = true;

	CPtrList lstVisitor;
	VISITOR_INFO* visitorInfo = NULL;
	POSITION pos = NULL;

	BYTE retVal = RSP_ERROR;
	CString sQuery("");
	
	char szCurrentDate[SIZE_DATEONLY+1] = {0,};

	COleDateTime currentDT = COleDateTime::GetCurrentTime();
	sprintf(szCurrentDate, "%04d%02d%02d", currentDT.GetYear(), currentDT.GetMonth(), currentDT.GetDay());

	// 날짜 체크
	char szLastSynchTime[SIZE_DATEONLY+1] = {0,};
	GetPrivateProfileString("Visitor Config", "LastFinishTime", "20140101", szLastSynchTime, sizeof(szLastSynchTime), theApp.m_szINIPath);

	if (!strcmp(szLastSynchTime, szCurrentDate)) return true;

	if (bResult)
	{
		long d_uid = 0;								long l_uid = 0;
		char d_name[SIZE_NAME+1] = {0,};			long l_name = 0;
		char d_unique[SIZE_UNIQUEID+1] = {0,};		long l_unique = 0;
		long d_blacklist = 0;						long l_blacklist = 0;
		char d_regdate[SIZE_DATETIME+1] = {0,};		long l_regdate = 0;
		char d_company[SIZE_COMPANY+1] = {0,};		long l_company = 0;
		char d_info[SIZE_INFO+1] = {0,};			long l_info = 0;
		char d_phone[SIZE_PHONE+1] = {0,};			long l_phone = 0;
		char d_email[SIZE_EMAIL+1] = {0,};			long l_email = 0;
		char d_address[SIZE_ADDRESS+1] = {0,};		long l_address = 0;
		char d_remark[SIZE_REMARK+1] = {0,};		long l_remark = 0;

		char szUserName[SIZE_USER_NAME+1];
		char szUserUnique[SIZE_USER_UNIQUEID+1];

		//***** 삭제할 방문객 정보 읽어오기 **********************************************************//
		sQuery.Format("WHERE a.L_ID = b.L_UID AND RIGHT(a.C_DateLimit, 8) < '%s'", szCurrentDate);
		retVal = theApp.udbSynch.dbFetchRead("tUser a, tVisitor b", 11, sQuery
				, "a.L_ID"			, COL_LONG	, &d_uid		, sizeof LONG		, &l_uid
				, "a.C_Name"		, COL_VCHAR	, szUserName		, sizeof szUserName		, &l_name
				, "a.C_Unique"		, COL_VCHAR	, szUserUnique		, sizeof szUserUnique	, &l_unique
				, "a.L_Blacklist"	, COL_LONG	, &d_blacklist	, sizeof LONG		, &l_blacklist
				, "a.C_Regdate"		, COL_CHAR	, d_regdate		, sizeof d_regdate	, &l_regdate
				, "b.C_Company"		, COL_VCHAR	, d_company		, sizeof d_company	, &l_company
				, "b.C_Info"		, COL_VCHAR	, d_info		, sizeof d_info		, &l_info
				, "b.C_Phone"		, COL_VCHAR	, d_phone		, sizeof d_phone	, &l_phone
				, "b.C_Email"		, COL_VCHAR	, d_email		, sizeof d_email	, &l_email
				, "b.C_Address"		, COL_VCHAR	, d_address		, sizeof d_address	, &l_address
				, "b.C_Remark"		, COL_VCHAR	, d_remark		, sizeof d_remark	, &l_remark
			);
		while (retVal == RSP_OK)
		{
			d_uid = 0;
			memset(d_name, 0x00, sizeof d_name);
			memset(d_unique, 0x00, sizeof d_unique);
			memset(d_regdate, 0x00, sizeof d_regdate);
			d_blacklist = 0;
			memset(d_company, 0x00, sizeof d_company);
			memset(d_info, 0x00, sizeof d_info);
			memset(d_phone, 0x00, sizeof d_phone);
			memset(d_email, 0x00, sizeof d_email);
			memset(d_address, 0x00, sizeof d_address);
			memset(d_remark, 0x00, sizeof d_remark);

			memset(szUserName, 0x00, sizeof(szUserName));
			memset(szUserUnique, 0x00, sizeof(szUserUnique));

			retVal = theApp.udbSynch.dbFetchGet();
			if (retVal == RSP_OK)
			{
				visitorInfo = new VISITOR_INFO;
				memset(visitorInfo, 0, sizeof VISITOR_INFO);
				
				if(theApp.m_sc.encryptedUserinfo)
				{
					DecrytoString(visitorInfo->name, szUserName);
					DecrytoString(visitorInfo->uniqueid, szUserUnique);
				}
				else
				{
					_snprintf(visitorInfo->name, SIZE_NAME, d_name);
					_snprintf(visitorInfo->uniqueid, SIZE_UNIQUEID, d_unique);
				}

				visitorInfo->uid = d_uid;		
				visitorInfo->blacklist = d_blacklist;
				sprintf(visitorInfo->regdate, d_regdate);
				sprintf(visitorInfo->company, d_company);
				sprintf(visitorInfo->info, d_info);
				sprintf(visitorInfo->phone, d_phone);
				sprintf(visitorInfo->email, d_email);
				sprintf(visitorInfo->address, d_address);
				sprintf(visitorInfo->remark, d_remark);
				
				lstVisitor.AddTail(visitorInfo);
			}
		}
		theApp.udbSynch.dbFetchEnd();
		if (retVal == RSP_ERROR)
		{
			message_output(theApp.udbSynch.ErrorString("[FR:tVisitor] Fail to get Visitor Info.!!!"));
			bResult = false;
		}
	}

	//***** 방문객 삭제 & 방문종료 ***************************************************************//
	if (bResult)
	{
		for (pos = lstVisitor.GetHeadPosition(); pos != NULL && !lstVisitor.IsEmpty();)
		{
			visitorInfo = (VISITOR_INFO*)lstVisitor.GetAt(pos);
			lstVisitor.GetNext(pos);

			retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
			
			//***** 방문객 삭제하기 **************************************************************//
			sQuery.Format("WHERE L_ID = %d", visitorInfo->uid);
			retVal = theApp.udbSynch.dbRecordDelete("tUser", sQuery);
			if (retVal != RSP_OK)
			{
				theApp.udbSynch.ErrorMessage("[D:tUser] Fail to Delete Visitor");
				bResult = false;
			}
			
			sQuery.Format("WHERE L_UID = %d", visitorInfo->uid);
			retVal = theApp.udbSynch.dbRecordDelete("tVisitor", sQuery);
			if (retVal != RSP_OK) 
			{
				theApp.udbSynch.ErrorMessage("[D:tVisitor] Fail to Delete Visitor");
				bResult = false;
			}
			retVal = theApp.udbSynch.dbRecordDelete("iUserFinger", sQuery);
			if (retVal != RSP_OK) 
			{
				theApp.udbSynch.ErrorMessage("[D:iUserFinger] Fail to Delete Visitor");
				bResult = false;
			}
			retVal = theApp.udbSynch.dbRecordDelete("iUserFace", sQuery);
			if (retVal != RSP_OK) 
			{
				theApp.udbSynch.ErrorMessage("[D:iUserFace] Fail to Delete Visitor");
				bResult = false;
			}
			retVal = theApp.udbSynch.dbRecordDelete("iUserCard", sQuery);
			if (retVal != RSP_OK) 
			{
				theApp.udbSynch.ErrorMessage("[D:iUserCard] Fail to Delete Visitor");
				bResult = false;
			}
			retVal = theApp.udbSynch.dbRecordDelete("iUserPicture", sQuery);
			if (retVal != RSP_OK) 
			{
				theApp.udbSynch.ErrorMessage("[D:iUserPicture] Fail to Delete Visitor");
				bResult = false;
			}
			
			//***** 방문 종료하기 ****************************************************************//
			retVal = theApp.udbSynch.dbRecordWrite("tVisited", 10
					, "C_Name"			, COL_VCHAR	, visitorInfo->name			, strlen(visitorInfo->name)
					, "C_Unique"		, COL_VCHAR	, visitorInfo->uniqueid		, strlen(visitorInfo->uniqueid)
					, "C_Regdate"		, COL_CHAR	, visitorInfo->regdate		, strlen(visitorInfo->regdate)
					, "C_LastDate"		, COL_CHAR	, szCurrentDate				, strlen(szCurrentDate)
					, "C_Company"		, COL_VCHAR	, visitorInfo->company		, strlen(visitorInfo->company)
					, "C_Info"			, COL_VCHAR	, visitorInfo->info			, strlen(visitorInfo->info)
					, "C_Phone"			, COL_VCHAR	, visitorInfo->phone		, strlen(visitorInfo->phone)
					, "C_Email"			, COL_VCHAR	, visitorInfo->email		, strlen(visitorInfo->email)
					, "C_Address"		, COL_VCHAR	, visitorInfo->address		, strlen(visitorInfo->address)
					, "C_Remark"		, COL_VCHAR	, visitorInfo->remark		, strlen(visitorInfo->remark)
				);
			if (retVal != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[W:tVisited] Fail to Finish Visitor.!!!"), visitorInfo->uid);
				bResult = false;
			}
			
			if (bResult)
			{
				retVal = theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
				retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				
				CHANGED_USERDATA_PROPERTY_1 up1;
				memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
				up1.finger = FALSE;
				up1.rfid = TRUE;
				m_rMain.ChangeUserInfo(JOB_PROC_DELETE, visitorInfo->uid, &up1, NULL);

				if(visitorInfo->blacklist == 0)
				{
					BroadcastClientModify(m_rMain, JOB_CLASS_VISITOR, JOB_PROC_DELETE, visitorInfo->uid, 0, 0);
				}
				else
				{
					BroadcastClientModify(m_rMain, JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, visitorInfo->uid, 0, 0);
				}
			}
			else
			{
				retVal = theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
				retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			}
		}
	}
	
	if (bResult) WritePrivateProfileString("Visitor Config", "LastFinishTime", szCurrentDate, theApp.m_szINIPath);

	//***** 리스트 해제하기 **************************************************************//
	for (pos = lstVisitor.GetHeadPosition(); pos != NULL && !lstVisitor.IsEmpty(); )
	{
		visitorInfo = (VISITOR_INFO*)lstVisitor.GetAt(pos);
		lstVisitor.GetNext(pos);
		
		delete visitorInfo;
	}
	lstVisitor.RemoveAll();

	return bResult;
}

bool CVisitorThread::DeleleVisitor()
{
	bool bResult = false;

	BYTE retVal = RSP_ERROR;
	CString sQuery("");
	
	char szCurrentDate[SIZE_DATEONLY+1] = {0,};
	char szDeleteDate[SIZE_DATEONLY+1] = {0,};

	COleDateTime currentDT = COleDateTime::GetCurrentTime();
	sprintf(szCurrentDate, "%04d%02d%02d", currentDT.GetYear(), currentDT.GetMonth(), currentDT.GetDay());
	currentDT -= COleDateTimeSpan(theApp.m_sc.VisitorDeleteDays, 0, 0, 0);
	sprintf(szDeleteDate, "%04d%02d%02d", currentDT.GetYear(), currentDT.GetMonth(), currentDT.GetDay());

	// 날짜 체크
	char szLastSynchTime[SIZE_DATEONLY+1] = {0,};
	GetPrivateProfileString("Visitor Config", "LastDeleteTime", "20140101", szLastSynchTime, sizeof(szLastSynchTime), theApp.m_szINIPath);
	
	if (!strcmp(szLastSynchTime, szCurrentDate)) return true;

	// 방문 완료 방문객 삭제
	sQuery.Format("WHERE C_LastDate < '%s'", szDeleteDate);
	retVal = theApp.udbSynch.dbRecordDelete("tVisited", sQuery);
	if (retVal == RSP_OK)
	{
		WritePrivateProfileString("Visitor Config", "LastDeleteTime", szCurrentDate, theApp.m_szINIPath);
	}
	else
	{
		message_output(theApp.udbSynch.ErrorString("[W:tVisited] Fail to Delete Visited.!!!"));
		bResult = false;
	}

	return bResult;
}
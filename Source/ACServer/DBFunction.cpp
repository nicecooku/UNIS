#include "stdafx.h"
#include "ACServer.h"
#include "Util.h"
#include "Predefine.h"

extern DBSERVER_INFO	g_DBServerInfo;




void DBChangeDatabaseLayout()
{
//	SQL 및 Oracle 통합 적용위해 Alter (add, drop) 항목 1개로 모두 분리함 
// 레이아웃 변경시 하단부에 작업하세요(하단에서 Create하는 경우 에러발생함)
// MSSQL에서는 alter 명령으로 필드 추가시 모두 NULL 허용으로 잡힘==>Key로 사용못함(필요시 테이블을 생성해야함)

	bool	bResult = true;
	BYTE	retVal;

	//Voip
	retVal = theApp.udbMain.dbExecuteQuery("create table tOrganization (L_PatternID int , C_PatternName varchar(30), C_ParentName varchar(30), C_Name varchar(30), L_Depth int)");	

	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_VOIPUsed int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_VOIPUsed = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_DoorOpen int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_DoorOpen = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_AutoAnswer int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_AutoAnswer = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_EnableMeta1 int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_EnableMeta1 = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_RingCount1 int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_RingCount1 = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_LoginID1 varchar(20) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_SipAddr1 varchar(36) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_EnableMeta2 int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_EnableMeta2 = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_RingCount2 int NULL");
	if(retVal == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser set L_RingCount2 = 0 ");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_LoginID2 varchar(20) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_SipAddr2 varchar(36) NULL");

	// Log 보존 기일 설정 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_AccessLogDays int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_AccessLogDays = 0 ");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_EventLogDays int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_EventLogDays = 0 ");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_CmdDownDays int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CmdDownDays = 0 ");
	}




	// 인증기록에 외부 장비 필더 추가(UNIS, UNIS_Temp에도 적용)
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add L_Device int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("Update tEnter set L_Device = 0");
	}
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter add L_Device int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("Update tEnter set L_Device = 0");
	}

	// Tail Gate에서 사용
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add L_OverCount int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("Update tEnter set L_OverCount = 0");
	}

	// Tail Gate에서 사용 (Temp)
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter add L_OverCount int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("Update tEnter set L_OverCount = 0");
	}

	// 출입 그룹 변경 스케쥴 관련
	retVal = theApp.udbMain.dbExecuteQuery("create table tAccessShiftSchedule (C_AccessGroup char(4) NOT NULL, C_BasicDate char(8), L_SpinDays int, C_ShiftCode varchar(120))");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tAccessShiftSchedule ADD CONSTRAINT PK_tAccessShiftSchedule PRIMARY KEY (C_AccessGroup)");
	}

	// 관리 권한 추가
	// 블랙리스트 관련 권한 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_ChgBlacklist int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_RelBlacklist int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_ModBlacklist int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_DelBlacklist int");	
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_Customized int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("update cAuthority set L_Customized = 0");
	}
	// cAuthority Field add
	theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_RegAdmin int NULL");
	theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_ModAdmin int NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetShutdown int NULL"); // 단말기 폐쇄 권한
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE cAuthority SET L_SetShutdown = 0 "); // 기본 권한 없음
	
	// UNISv4.0 에서 추가됨
	// 모니터링 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MntMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MntClient int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MntTerminal int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MntAuthLog int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MntEvent int");
	// 단말기 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnAdd int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnMod int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnDel int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnUpgrade int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnOption int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnAdmin int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TmnSendFile int");
	// 사원 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpAdd int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpMod int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpDel int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpSendTerminal int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpTerminalMng int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_EmpRegAdmin int");
	// 방문객 권한	
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_VstMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_VstAdd int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_VstMod int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_VstDel int");
	// 블랙리스트 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_BlckMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_BlckChange int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_BlckRelease int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_BlckDel int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_BlckMod int");
	// 출입통제 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_AccMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_AccSet int");
	// 위치형상화 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MapMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MapSet int");
	// 근태 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaSet int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaSpecial int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaWork int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaOutState int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaOutExcRecord int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaSummary int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaSendResult int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_TnaDelData int");
	// 식수 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MealMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MealOutRecord int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MealDelData int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MealOutDept int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MealOutPerson int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_MealSet int");
	// 로그 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_LogMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_LogOutRecord int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_LogDelRecord int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_DataBackup int");
	// 기타 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetRegInfo int");
	// 설정 권한
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetMgr int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetLocal int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetServer int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetPwd int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetMail int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetWork int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAuthority add L_SetEtc int");

	if( retVal == 0) // 새로 만든다면
	{
		long nMgrScope = 0;
		long nSetValue = 1;
		// 관리권한 초기값 이름 변경
		retVal = theApp.udbMain.dbRecordUpdate("cAuthority", 13, "where c_code = '0001'",
				"L_MgrScope", COL_LONG, &nMgrScope, 4,
				"L_MntMgr", COL_LONG, &nSetValue, 4,
				"L_MntClient", COL_LONG, &nSetValue, 4,
				"L_MntAuthLog", COL_LONG, &nSetValue, 4,
				"L_MntEvent", COL_LONG, &nSetValue, 4,				
				"L_EmpMgr", COL_LONG, &nSetValue, 4,
				"L_EmpAdd", COL_LONG, &nSetValue, 4,
				"L_EmpMod", COL_LONG, &nSetValue, 4,
				"L_EmpDel", COL_LONG, &nSetValue, 4,
				"L_VstMgr", COL_LONG, &nSetValue, 4,
				"L_VstAdd", COL_LONG, &nSetValue, 4,
				"L_VstMod", COL_LONG, &nSetValue, 4,
				"L_VstDel", COL_LONG, &nSetValue, 4
				);	
		nMgrScope = 1;
		retVal = theApp.udbMain.dbRecordUpdate("cAuthority", 15, "where c_code = '0002'",
				"L_MgrScope", COL_LONG, &nMgrScope, 4,	
				"L_MntMgr", COL_LONG, &nSetValue, 4,
				"L_MntTerminal", COL_LONG, &nSetValue, 4,
				"L_MntAuthLog", COL_LONG, &nSetValue, 4,
				"L_MntEvent", COL_LONG, &nSetValue, 4,	
				"L_TmnMgr", COL_LONG, &nSetValue, 4,
				"L_TmnAdd", COL_LONG, &nSetValue, 4,
				"L_TmnMod", COL_LONG, &nSetValue, 4,
				"L_TmnDel", COL_LONG, &nSetValue, 4,
				"L_TmnUpgrade", COL_LONG, &nSetValue, 4,
				"L_TmnOption", COL_LONG, &nSetValue, 4,
				"L_TmnAdmin", COL_LONG, &nSetValue, 4,
				"L_TmnSendFile", COL_LONG, &nSetValue, 4,
				"L_AccMgr", COL_LONG, &nSetValue, 4,
				"L_AccSet", COL_LONG, &nSetValue, 4
				);
		nMgrScope = 1;
		retVal = theApp.udbMain.dbRecordUpdate("cAuthority", 47, "where c_code = '0003'",
				"L_MgrScope", COL_LONG, &nMgrScope, 4,	
				"L_MntMgr", COL_LONG, &nSetValue, 4,
				"L_MntClient", COL_LONG, &nSetValue, 4,
				"L_MntTerminal", COL_LONG, &nSetValue, 4,
				"L_MntAuthLog", COL_LONG, &nSetValue, 4,
				"L_MntEvent", COL_LONG, &nSetValue, 4,
				"L_TmnMgr", COL_LONG, &nSetValue, 4,
				"L_TmnAdd", COL_LONG, &nSetValue, 4,
				"L_TmnMod", COL_LONG, &nSetValue, 4,
				"L_TmnUpgrade", COL_LONG, &nSetValue, 4,
				"L_TmnDel", COL_LONG, &nSetValue, 4,
				"L_TmnOption", COL_LONG, &nSetValue, 4,
				"L_TmnAdmin", COL_LONG, &nSetValue, 4,
				"L_TmnSendFile", COL_LONG, &nSetValue, 4,
				"L_EmpMgr", COL_LONG, &nSetValue, 4,
				"L_EmpAdd", COL_LONG, &nSetValue, 4,
				"L_EmpMod", COL_LONG, &nSetValue, 4,
				"L_EmpDel", COL_LONG, &nSetValue, 4,
				"L_EmpSendTerminal", COL_LONG, &nSetValue, 4,
				"L_EmpTerminalMng", COL_LONG, &nSetValue, 4,
				"L_EmpRegAdmin", COL_LONG, &nSetValue, 4,
				"L_VstMgr", COL_LONG, &nSetValue, 4,
				"L_VstAdd", COL_LONG, &nSetValue, 4,
				"L_VstMod", COL_LONG, &nSetValue, 4,
				"L_VstDel", COL_LONG, &nSetValue, 4,
				"L_AccMgr", COL_LONG, &nSetValue, 4,
				"L_AccSet", COL_LONG, &nSetValue, 4,
				"L_MapMgr", COL_LONG, &nSetValue, 4,
				"L_MapSet", COL_LONG, &nSetValue, 4,
				"L_TnaMgr", COL_LONG, &nSetValue, 4,
				"L_TnaSet", COL_LONG, &nSetValue, 4,
				"L_TnaSpecial", COL_LONG, &nSetValue, 4,
				"L_TnaWork", COL_LONG, &nSetValue, 4,
				"L_TnaOutState", COL_LONG, &nSetValue, 4,
				"L_TnaOutExcRecord", COL_LONG, &nSetValue, 4,
				"L_TnaSummary", COL_LONG, &nSetValue, 4,
				"L_TnaSendResult", COL_LONG, &nSetValue, 4,
				"L_TnaDelData", COL_LONG, &nSetValue, 4,
				"L_MealMgr", COL_LONG, &nSetValue, 4,
				"L_MealOutRecord", COL_LONG, &nSetValue, 4,
				"L_MealDelData", COL_LONG, &nSetValue, 4,
				"L_MealOutDept", COL_LONG, &nSetValue, 4,
				"L_MealOutPerson", COL_LONG, &nSetValue, 4,
				"L_MealSet", COL_LONG, &nSetValue, 4,
				"L_LogMgr", COL_LONG, &nSetValue, 4,
				"L_LogOutRecord", COL_LONG, &nSetValue, 4,
				"L_SetRegInfo", COL_LONG, &nSetValue, 4
				);
		nMgrScope = 2;
		retVal = theApp.udbMain.dbRecordUpdate("cAuthority", 65, "where c_code = '0004'",
				"L_MgrScope", COL_LONG, &nMgrScope, 4,	
				"L_MntMgr", COL_LONG, &nSetValue, 4,
				"L_MntClient", COL_LONG, &nSetValue, 4,
				"L_MntTerminal", COL_LONG, &nSetValue, 4,
				"L_MntAuthLog", COL_LONG, &nSetValue, 4,
				"L_MntEvent", COL_LONG, &nSetValue, 4,
				"L_TmnMgr", COL_LONG, &nSetValue, 4,
				"L_TmnAdd", COL_LONG, &nSetValue, 4,
				"L_TmnMod", COL_LONG, &nSetValue, 4,
				"L_TmnUpgrade", COL_LONG, &nSetValue, 4,
				"L_TmnDel", COL_LONG, &nSetValue, 4,
				"L_TmnOption", COL_LONG, &nSetValue, 4,
				"L_TmnAdmin", COL_LONG, &nSetValue, 4,
				"L_TmnSendFile", COL_LONG, &nSetValue, 4,
				"L_EmpMgr", COL_LONG, &nSetValue, 4,
				"L_EmpAdd", COL_LONG, &nSetValue, 4,
				"L_EmpMod", COL_LONG, &nSetValue, 4,
				"L_EmpDel", COL_LONG, &nSetValue, 4,
				"L_EmpSendTerminal", COL_LONG, &nSetValue, 4,
				"L_EmpTerminalMng", COL_LONG, &nSetValue, 4,
				"L_EmpRegAdmin", COL_LONG, &nSetValue, 4,
				"L_VstMgr", COL_LONG, &nSetValue, 4,
				"L_VstAdd", COL_LONG, &nSetValue, 4,
				"L_VstMod", COL_LONG, &nSetValue, 4,
				"L_VstDel", COL_LONG, &nSetValue, 4,
				"L_AccMgr", COL_LONG, &nSetValue, 4,
				"L_AccSet", COL_LONG, &nSetValue, 4,
				"L_MapMgr", COL_LONG, &nSetValue, 4,
				"L_MapSet", COL_LONG, &nSetValue, 4,
				"L_TnaMgr", COL_LONG, &nSetValue, 4,
				"L_TnaSet", COL_LONG, &nSetValue, 4,
				"L_TnaSpecial", COL_LONG, &nSetValue, 4,
				"L_TnaWork", COL_LONG, &nSetValue, 4,
				"L_TnaOutState", COL_LONG, &nSetValue, 4,
				"L_TnaOutExcRecord", COL_LONG, &nSetValue, 4,
				"L_TnaSummary", COL_LONG, &nSetValue, 4,
				"L_TnaSendResult", COL_LONG, &nSetValue, 4,
				"L_TnaDelData", COL_LONG, &nSetValue, 4,
				"L_MealMgr", COL_LONG, &nSetValue, 4,
				"L_MealOutRecord", COL_LONG, &nSetValue, 4,
				"L_MealDelData", COL_LONG, &nSetValue, 4,
				"L_MealOutDept", COL_LONG, &nSetValue, 4,
				"L_MealOutPerson", COL_LONG, &nSetValue, 4,
				"L_MealSet", COL_LONG, &nSetValue, 4,
				"L_LogMgr", COL_LONG, &nSetValue, 4,
				"L_LogOutRecord", COL_LONG, &nSetValue, 4,
				"L_SetRegInfo", COL_LONG, &nSetValue, 4,
				"L_ChgBlacklist", COL_LONG, &nSetValue, 4,
				"L_RelBlacklist", COL_LONG, &nSetValue, 4,
				"L_ModBlacklist", COL_LONG, &nSetValue, 4,
				"L_DelBlacklist", COL_LONG, &nSetValue, 4,
				"L_LogDelRecord", COL_LONG, &nSetValue, 4,
				"L_DataBackup", COL_LONG, &nSetValue, 4,
				"L_SetMgr", COL_LONG, &nSetValue, 4,
				"L_SetLocal", COL_LONG, &nSetValue, 4,
				"L_SetServer", COL_LONG, &nSetValue, 4,
				"L_SetPwd", COL_LONG, &nSetValue, 4,
				"L_SetMail", COL_LONG, &nSetValue, 4,
				"L_SetWork", COL_LONG, &nSetValue, 4,
				"L_SetEtc", COL_LONG, &nSetValue, 4,			
				"L_BlckMgr", COL_LONG, &nSetValue, 4,
				"L_BlckChange", COL_LONG, &nSetValue, 4,
				"L_BlckRelease", COL_LONG, &nSetValue, 4,
				"L_BlckDel", COL_LONG, &nSetValue, 4,
				"L_BlckMod", COL_LONG, &nSetValue, 4		
				);
	}

	// 로그 Property 적용
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add C_Property varchar(8) NULL");
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter add C_Property varchar(8) NULL");

	// 사용자 테이블에 UserMessage추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_UserMessage varchar(128) NULL");
	
	// tConfig 블랙 리스트 플래그 추가(0:블랙리스트 관리안함, 1:블랙리스트 별도 관리함)
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_Blacklist int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("update tConfig set L_Blacklist = 0"); // 생성시 초기값(0:블랙리스트 관리안함)으로 셋팅
	}
	// 사용자 테이블 블랙리스트 플래그 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_Blacklist int NULL");
	retVal = theApp.udbMain.dbExecuteQuery("update tUser set L_Blacklist = 0 where L_Blacklist is null"); // 미적용 사용자 모두 0으로 셋팅

	// 단말기에 원격제어 필드 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_RemoteCtrl int NULL");

	// 단말기 사용자 자동 다운로드 관련 DB 생성
	retVal = theApp.udbMain.dbExecuteQuery("create table tAutoDown (C_RegTime char(14) NOT NULL, L_CID int NOT NULL, L_Index int NOT NULL, \
		L_Target int, L_Process int, L_TID int, L_UID int, C_AccessGroup char(4), C_OfficeCode varchar(30), L_RetryCount int NOT NULL)");
	if(retVal == RSP_OK) // 신규 생성 ==> 키 설정
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tAutoDown ADD CONSTRAINT PK_tAutoDown PRIMARY KEY (C_RegTime, L_CID, L_Index, L_RetryCount)");
	}

	// 비상 상황 관련 필드 추가
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FireRange int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_FireRange = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FireOpen int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_FireOpen = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FireAlarm int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_FireAlarm = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FireFinish int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_FireFinish = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_PanicRange int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_PanicRange = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_PanicOpen int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_PanicOpen = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_PanicAlarm int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_PanicAlarm = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_PanicFinish int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_PanicFinish = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_CrisisRange int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CrisisRange = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_CrisisOpen int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CrisisOpen = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_CrisisAlarm int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CrisisAlarm = 0");
	if(theApp.udbMain.dbExecuteQuery("alter table tConfig add L_CrisisFinish int") == RSP_OK)
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CrisisFinish = 0");

	// Unis_Temp 에도 동일하게 잡코드 부여함(LOCAL DB임) ==>kks
	if(theApp.udbTemp.fStateDB)
	{
		theApp.udbTemp.dbExecuteQuery("alter table tenter add L_JobCode int NULL");
	}

	
	// 상태체크 테이블 추가 ==> by kks
	retVal = theApp.udbMain.dbExecuteQuery("create table tStatusCheck(L_Status int NULL)");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("Insert into tStatusCheck values (0)");
	}
	// 사진 전송 옵션 필드 추가 ==> by kks
	retVal = 	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_TransPicture int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_TransPicture = 0");
	}
	// Create Wiegand Table by kks
	if(theApp.udbMain.dbType >= DB_ORACLE)
		theApp.udbMain.dbExecuteQuery("create table tWiegand(C_Code char(4) NOT NULL, C_Name varchar(30) NULL, L_Type int NULL, B_FormatData BLOB NULL)");
	else
		theApp.udbMain.dbExecuteQuery("create table tWiegand(C_Code char(4) NOT NULL, C_Name varchar(30) NULL, L_Type int NULL, B_FormatData Image NULL)");

	// Create TeraminalStateLog Table by kks
	theApp.udbMain.dbExecuteQuery("create table tTerminalStateLog(C_EventTime char(14) NOT NULL, L_TID int NULL, L_UID int NULL, L_Class int NULL, L_Detail int NULL)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog add L_SensorNo int NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog ADD CONSTRAINT PK_tTerminalStateLog PRIMARY KEY (C_EventTime, L_TID, L_UID, L_Class, L_Detail)"); //키 추가

	// Modify config table by kks
	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_DoorEvent int NULL");
	theApp.udbMain.dbExecuteQuery("alter table tConfig add C_DBVersion varchar(128) NULL");			// DB Version 확인용
	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_IsUserOverwrite int NULL");			// 단말기 사용자 업로드 시 덮어쓰기
	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_TemplateFormat int NULL");				// 지문 Template Format
	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FingerFormat int NULL");				// 지문 파일 포맷
	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_IsAuthorizedFingerSave int NULL");		// 성공 지문 저장여부
	theApp.udbMain.dbExecuteQuery("alter table tConfig add L_IsUnAuthorizedFingerSave int NULL");	// 실패 지문 저장여부
	theApp.udbMain.dbExecuteQuery("alter table tConfig add C_FingerPath varchar(255) NULL");		// 지문 저장 경로

	if(theApp.udbMain.dbType >= DB_ORACLE)
		theApp.udbMain.dbExecuteQuery("alter table tConfig add B_MainLogoPicture BLOB NULL");		// 메인로고 저장 경로
	else
		theApp.udbMain.dbExecuteQuery("alter table tConfig add B_MainLogoPicture Image NULL");		// 메인로고 저장 경로
   
	// DB Field Insert
	theApp.udbMain.dbExecuteQuery("alter table tenter add L_IsPicture int NULL");
	theApp.udbMain.dbExecuteQuery("alter table tenter add L_JobCode int NULL");
	
	theApp.udbMain.dbExecuteQuery("alter table tconfig add C_PicturePath varchar(255) NULL");
	theApp.udbMain.dbExecuteQuery("Insert into cTimezone values ('****', 'Unassigned', 1, '')");
	theApp.udbMain.dbExecuteQuery("Insert into cHoliday values ('****', 'Unassigned', '')");

	// Database Table Sync
	if(theApp.udbMain.dbType >= DB_ORACLE)
		theApp.udbMain.dbExecuteQuery("create table tMapImage(C_Code char(4) NOT NULL,C_Name varchar(30) NULL,C_FileName varchar(30) NULL, L_FileSize int NULL,B_FileData BLOB NULL)");
	else
		theApp.udbMain.dbExecuteQuery("create table tMapImage(C_Code char(4) NOT NULL,C_Name varchar(30) NULL,C_FileName varchar(30) NULL, L_FileSize int NULL,B_FileData Image NULL)");
	theApp.udbMain.dbExecuteQuery("alter table tMapImage ADD CONSTRAINT PK_C_Code PRIMARY KEY (C_Code)");
	theApp.udbMain.dbExecuteQuery("create table iMapDrawing(C_MapCode char(4),L_PosX int NULL,L_PosY int NULL)");
	theApp.udbMain.dbExecuteQuery("create table iMapTerminal(C_MapCode char(4) NULL,L_TID int NULL,L_Type int NULL,L_PosX int NULL,L_PosY int NULL)");
	theApp.udbMain.dbExecuteQuery("alter table tUser add L_IsNotice int NULL");
	theApp.udbMain.dbExecuteQuery("alter table tUser add C_Notice varchar(128) NULL");
	theApp.udbMain.dbExecuteQuery("alter table tenter add L_Etc int NULL");
	theApp.udbMain.dbExecuteQuery("alter table cAccessArea add C_AccessTime char(4) NULL");
	theApp.udbMain.dbExecuteQuery("alter table iCardLayout add C_AIDCode varchar(16) NULL");
//	theApp.udbMain.dbExecuteQuery("alter table tAuditServer DROP CONSTRAINT PK_tAuditServer"); // 키 해제
//	theApp.udbMain.dbExecuteQuery("alter table tAuditTerminal alter column L_Type int NOT NULL"); //필드 속성 변경
//	theApp.udbMain.dbExecuteQuery("alter table tAuditTerminal alter column L_UserID int NOT NULL"); //필드 속성 변경
//	theApp.udbMain.dbExecuteQuery("alter table tAuditTerminal DROP CONSTRAINT PK_tAuditTerminal"); // 키 해제
//	theApp.udbMain.dbExecuteQuery("alter table tAuditTerminal ADD CONSTRAINT PK_tAuditTerminal PRIMARY KEY (C_EventTime,L_TID,L_AdminID,L_Type,L_UserID)"); //키 추가

	// South Africa
	theApp.udbMain.dbExecuteQuery("create table tAccessGroupShift( L_AdminID int NOT NULL, C_Date char(8) NOT NULL,C_Time char(6) NOT NULL,C_Before char(4) NOT NULL, C_After char(4) NOT NULL,L_Result int NULL)");
	theApp.udbMain.dbExecuteQuery("alter table tAccessGroupShift ADD CONSTRAINT PK_tAccessGroupShift PRIMARY KEY (L_AdminID, C_Date,C_Time,C_Before,C_After)"); //키 추가

	// tCommandDown
	if(theApp.udbMain.dbType >= DB_ORACLE)
		retVal = theApp.udbMain.dbExecuteQuery("create table tCommandDown (C_RegTime char(14) NOT NULL, L_CID int NOT NULL, L_TID int NOT NULL, L_Index int NOT NULL, L_UID int, L_CMD int, L_DataType int, L_DataLen int, B_Data BLOB NULL, L_RetryCount int NOT NULL)");
	else
		retVal = theApp.udbMain.dbExecuteQuery("create table tCommandDown (C_RegTime char(14) NOT NULL, L_CID int NOT NULL, L_TID int NOT NULL, L_Index int NOT NULL, L_UID int, L_CMD int, L_DataType int, L_DataLen int, B_Data image NULL, L_RetryCount int NOT NULL)");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tCommandDown ADD CONSTRAINT PK_tCommandDown PRIMARY KEY (C_RegTime, L_CID, L_TID, L_Index, L_RetryCount)");
	}

	// cTimezone
	theApp.udbMain.dbExecuteQuery("alter table cTimezone add L_AuthType int NULL");
	
	
	retVal=theApp.udbMain.dbExecuteQuery("create table tDailyCount(C_Date char(8) NOT NULL,C_Office varchar(30) NULL,L_TID int NOT NULL,L_Zone int NOT NULL, L_SensorNo int NOT NULL,L_InCount int NULL, L_OutCount int NULL)");
	if(retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("alter table tDailyCount ADD CONSTRAINT PK_tDailyCount PRIMARY KEY (C_Date,L_TID,L_Zone,L_SensorNo)");
	}
	else
	{
		theApp.udbMain.dbExecuteQuery("alter table tDailyCount add L_SensorNo int NULL");
		theApp.udbMain.dbExecuteQuery("alter table tDailyCount add C_Office varchar(30) NULL");
	}
	
	
	theApp.udbMain.dbExecuteQuery("create table iWorkTime(C_Code varchar(30) NOT NULL,C_Mon char(8) NULL,C_Tue char(8) NULL,C_Wed char(8) NULL,C_Thu char(8) NULL,C_Fri char(8) NULL,C_Sat char(8) NULL,C_Sun char(8) NULL)");
	theApp.udbMain.dbExecuteQuery("alter table iWorkTime ADD CONSTRAINT PK_C_Code PRIMARY KEY (C_Code)");

	theApp.udbMain.dbExecuteQuery("create table iZoneInfo(L_TID int NOT NULL, L_Index int NOT NULL, L_Zone int NOT NULL, C_Name varchar(30) NULL)");
	theApp.udbMain.dbExecuteQuery("alter table iZoneInfo ADD CONSTRAINT PK_iZoneInfo PRIMARY KEY (L_TID,L_Index, L_Zone)");

#ifdef _PEOPLE_COUNT
// 	if(theApp.udbMain.dbType == DB_ORACLE)
// 		retVal = theApp.udbMain.dbExecuteQuery("create table tPeopleCountConfig(C_CompanyName varchar(255) NULL, B_CompanyLogo BLOB NULL, L_DataProcess int NULL,L_InColor int NULL,L_OutColor int NULL,L_Zone1Color int NULL,L_Zone2Color int NULL, L_AutoBatch int NULL, L_BatchTime int NULL, L_ProcessDay int NULL)");
// 	else
// 		retVal = theApp.udbMain.dbExecuteQuery("create table tPeopleCountConfig(C_CompanyName varchar(255) NULL, B_CompanyLogo Image NULL, L_DataProcess int NULL,L_InColor int NULL,L_OutColor int NULL,L_Zone1Color int NULL,L_Zone2Color int NULL, L_AutoBatch int NULL, L_BatchTime int NULL, L_ProcessDay int NULL)");

// 	if(retVal != RSP_OK)
// 	{
// 		theApp.udbMain.dbExecuteQuery("alter table tPeopleCountConfig add C_CompanyName varchar(255) NULL");
// 		if(theApp.udbMain.dbType == DB_ORACLE)
// 			theApp.udbMain.dbExecuteQuery("alter table tPeopleCountConfig add B_CompanyLogo BLOB NULL");
// 		else
// 			theApp.udbMain.dbExecuteQuery("alter table tPeopleCountConfig add B_CompanyLogo Image NULL");
//	}

// 	/* 사용 안함
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table iZoneInfo add L_IsProcess int NULL");
// 	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE iZoneInfo SET L_IsProcess = 1");
// 	*/

//	theApp.udbMain.dbExecuteQuery("alter table tPeopleCountConfig add L_AutoBatch int NULL, L_BatchTime int NULL, L_ProcessDay int NULL, L_ProcessTotalSum int NULL");
#endif

	retVal = theApp.udbMain.dbExecuteQuery("create table tHourlyCount(C_Date char(8) NOT NULL, L_Time int NOT NULL, C_Office varchar(30) NOT NULL, L_TID int NOT NULL, L_SensorNo int NOT NULL, L_Zone int NOT NULL, L_InCount int NULL, L_OutCount int NULL, C_CreateDate char(14) NULL)");
	if(retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("alter table tHourlyCount ADD CONSTRAINT PK_tHourlyCount PRIMARY KEY (C_Date,L_Time,C_Office,L_TID,L_Zone)");
	}
	else
	{
		theApp.udbMain.dbExecuteQuery("alter table tHourlyCount add L_TID int NULL"); // 이 경우는 키 설정이 안됨.
		theApp.udbMain.dbExecuteQuery("alter table tHourlyCount add L_SensorNo int NULL");
	}

	// 외부 프로그램으로 부터 DB 정보 변경 시 반영
	retVal = theApp.udbMain.dbExecuteQuery("create table tChangedInfo(C_CreateTime char(14) NOT NULL, L_Target int NOT NULL, L_Procedure int NOT NULL, L_TargetID int NOT NULL, C_TargetCode varchar(30) NULL, L_ClientID int)");
	if(retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("alter table tChangedInfo ADD CONSTRAINT PK_tChangedInfo PRIMARY KEY (C_CreateTime,L_Target,L_Procedure,L_TargetID)");
	}
	else
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tChangedInfo add C_TargetCode varchar(30) NULL");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tChangedInfo add L_ClientID int"); // 이재우: 2016.04.05 
	}

	// 근태 관련 테이블 : 수정
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop L_Unit, L_Early, L_Basic, L_Over, L_Night, L_Holi");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop column L_Unit");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop column L_Early");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop column L_Basic");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop column L_Over");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop column L_Night");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney drop column L_Holi");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add L_PayUnit int, D_WT1Money float, D_WT2Money float, D_WT3Money float, D_WT4Money float, D_WT5Money float, D_WT6Money float");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add L_PayUnit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add D_WT1Money float");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add D_WT2Money float");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add D_WT3Money float");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add D_WT4Money float");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add D_WT5Money float");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMoney add D_WT6Money float");

//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop L_Spin, C_WorkCode, L_InoutMode, L_AutoIn, L_AutoOut, L_LateMargin, L_LackMargin");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column L_Spin");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column C_WorkCode");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column L_InoutMode");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column L_AutoIn");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column L_AutoOut");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column L_LateMargin");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType drop column L_LackMargin");

//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_SpinCount int NULL, C_ShiftCode varchar(60) NULL, C_HoliShift char(2) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_SpinCount int NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add C_ShiftCode varchar(60) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add C_HoliShift char(2) NULL");

//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1Unit int, L_WT1AddTime int, L_WT1AddCondi int, L_WT1DelTime int, L_WT1DelCondi int, L_WT1Min int, L_WT1Max int, L_WT1Rate int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1Unit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT1Rate int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2Unit int, L_WT2AddTime int, L_WT2AddCondi int, L_WT2DelTime int, L_WT2DelCondi int, L_WT2Min int, L_WT2Max int, L_WT2Rate int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2Unit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT2Rate int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3Unit int, L_WT3AddTime int, L_WT3AddCondi int, L_WT3DelTime int, L_WT3DelCondi int, L_WT3Min int, L_WT3Max int, L_WT3Rate int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3Unit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT3Rate int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4Unit int, L_WT4AddTime int, L_WT4AddCondi int, L_WT4DelTime int, L_WT4DelCondi int, L_WT4Min int, L_WT4Max int, L_WT4Rate int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4Unit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT4Rate int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5Unit int, L_WT5AddTime int, L_WT5AddCondi int, L_WT5DelTime int, L_WT5DelCondi int, L_WT5Min int, L_WT5Max int, L_WT5Rate int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5Unit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT5Rate int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6Unit int, L_WT6AddTime int, L_WT6AddCondi int, L_WT6DelTime int, L_WT6DelCondi int, L_WT6Min int, L_WT6Max int, L_WT6Rate int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6Unit int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_WT6Rate int");

//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1AddTime int, L_ST1AddCondi int, L_ST1DelTime int, L_ST1DelCondi int, L_ST1Min int, L_ST1Max int, L_ST1Trans int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST1Trans int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2AddTime int, L_ST2AddCondi int, L_ST2DelTime int, L_ST2DelCondi int, L_ST2Min int, L_ST2Max int, L_ST2Trans int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST2Trans int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3AddTime int, L_ST3AddCondi int, L_ST3DelTime int, L_ST3DelCondi int, L_ST3Min int, L_ST3Max int, L_ST3Trans int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST3Trans int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4AddTime int, L_ST4AddCondi int, L_ST4DelTime int, L_ST4DelCondi int, L_ST4Min int, L_ST4Max int, L_ST4Trans int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST4Trans int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5AddTime int, L_ST5AddCondi int, L_ST5DelTime int, L_ST5DelCondi int, L_ST5Min int, L_ST5Max int, L_ST5Trans int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST5Trans int");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6AddTime int, L_ST6AddCondi int, L_ST6DelTime int, L_ST6DelCondi int, L_ST6Min int, L_ST6Max int, L_ST6Trans int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6AddTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6AddCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6DelTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6DelCondi int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6Min int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6Max int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tWorkType add L_ST6Trans int");

	// 근태 관련 테이블 : 추가
	retVal = theApp.udbMain.dbExecuteQuery("create table wWorkConfig (L_MoneyDigit int, L_TimeShape int, L_MinuteDigit int, L_SumPeriodType int, L_SumStartDay int, L_AutoExecTime int, C_LastResultDate char(8) NULL, C_LastSumDate char(8) NULL, L_LastSumWeek int)");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udbMain.dbExecuteQuery("Insert into wWorkConfig values (0, 0, 0, 0, 1, -1, '20100101', '20100101', 0)");
	}
	retVal = theApp.udbMain.dbExecuteQuery("create table wWorkShift (C_Code char(2) NOT NULL, C_Name varchar(30), L_InoutMode int, L_RangeTime1 int, L_RangeTime2 int, L_IgnoreAbsent int, L_MultiRange int, L_LateTime int, L_LackTime int, L_AutoInTime int, L_AutoOutTime int, \
L_Range1TM1 int, L_Range1TM2 int, L_Range2TM1 int, L_Range2TM2 int, L_Range3TM1 int, L_Range3TM2 int, L_Range4TM1 int, L_Range4TM2 int, L_ExceptExit int, L_ExceptRtnMode int, L_ExceptOut int, L_ExceptInMode int, \
L_Except1TM1 int, L_Except1TM2 int, L_Except2TM1 int, L_Except2TM2 int, L_Except3TM1 int, L_Except3TM2 int, L_Except4TM1 int, L_Except4TM2 int, L_Except5TM1 int, L_Except5TM2 int, \
L_SF1Work int, L_SF1Type int, L_SF1Time1 int, L_SF1Time2 int, L_SF1Range int, L_SF1AutoOut int, L_SF1Unit int, L_SF1Min int, L_SF1Max int, L_SF1Rate int, \
L_SF2Work int, L_SF2Type int, L_SF2Time1 int, L_SF2Time2 int, L_SF2Range int, L_SF2AutoOut int, L_SF2Unit int, L_SF2Min int, L_SF2Max int, L_SF2Rate int, \
L_SF3Work int, L_SF3Type int, L_SF3Time1 int, L_SF3Time2 int, L_SF3Range int, L_SF3AutoOut int, L_SF3Unit int, L_SF3Min int, L_SF3Max int, L_SF3Rate int, \
L_SF4Work int, L_SF4Type int, L_SF4Time1 int, L_SF4Time2 int, L_SF4Range int, L_SF4AutoOut int, L_SF4Unit int, L_SF4Min int, L_SF4Max int, L_SF4Rate int, \
L_SF5Work int, L_SF5Type int, L_SF5Time1 int, L_SF5Time2 int, L_SF5Range int, L_SF5AutoOut int, L_SF5Unit int, L_SF5Min int, L_SF5Max int, L_SF5Rate int) ");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkShift ADD CONSTRAINT PK_wWorkShift PRIMARY KEY (C_Code)");
		retVal = theApp.udbMain.dbExecuteQuery("Insert into wWorkShift values ('**','Unassigned',0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0)");
	}
	retVal = theApp.udbMain.dbExecuteQuery("create table wSpecialShift (C_WorkDate char(8) NOT NULL, L_UID int NOT NULL, C_ShiftCode char(2) )");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table wSpecialShift ADD CONSTRAINT PK_wSpecialShift PRIMARY KEY (C_WorkDate, L_UID)");
	}
	retVal = theApp.udbMain.dbExecuteQuery("create table wExceptRecord (L_UID int, C_Name varchar(30), C_Unique varchar(30), C_OfficeCode varchar(30), C_OfficeName varchar(30), C_PostCode varchar(30), C_PostName varchar(30), C_StaffCode varchar(30), C_StaffName varchar(30), \
C_WorkDate char(8) NOT NULL, C_ShiftCode char(2) NULL, C_ShiftName varchar(30), L_ExceptType int, L_ExceptTM1 int, L_ExceptTM2 int, L_ExceptTime int) ");
	retVal = theApp.udbMain.dbExecuteQuery("create table wWorkResult (C_WorkDate char(8) NOT NULL, L_UID int NOT NULL, C_Name varchar(30), C_Unique varchar(30), C_OfficeCode varchar(30), C_OfficeName varchar(30), C_PostCode varchar(30), C_PostName varchar(30), C_StaffCode varchar(30), C_StaffName varchar(30), \
C_ShiftCode char(2) NULL, C_ShiftName varchar(30), L_Complete int, L_WorkState int, L_InTime int, L_OutTime int, L_LateTime int, L_LackTime int, L_MultiRange int, \
L_WT1In int, L_WT1Out int, L_WT1Late int, L_WT1Lack int, L_WT1Time int, L_WT2In int, L_WT2Out int, L_WT2Late int, L_WT2Lack int, L_WT2Time int, L_WT3In int, L_WT3Out int, L_WT3Late int, L_WT3Lack int, L_WT3Time int, \
L_WT4In int, L_WT4Out int, L_WT4Late int, L_WT4Lack int, L_WT4Time int, L_WT5In int, L_WT5Out int, L_WT5Late int, L_WT5Lack int, L_WT5Time int, L_WT6In int, L_WT6Out int, L_WT6Late int, L_WT6Lack int, L_WT6Time int, \
D_PayMoney float, L_Modify int, C_Remark varchar(255) )");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult ADD CONSTRAINT PK_wWorkResult PRIMARY KEY (C_WorkDate, L_UID)");
	}

	retVal = theApp.udbMain.dbExecuteQuery("create table wWorkSummary (C_SumDate char(8) NOT NULL, L_UID int NOT NULL, C_Name varchar(30), C_Unique varchar(30), C_OfficeCode varchar(30), C_OfficeName varchar(30), C_PostCode varchar(30), C_PostName varchar(30), C_StaffCode varchar(30), C_StaffName varchar(30), \
C_WorkCode char(4), C_WorkName varchar(30), C_Period1 char(8), C_Period2 char(8), L_Latetime int, L_LackTime int, \
L_ST1Late int, L_ST1Lack int, L_ST1Time int, L_ST2Late int, L_ST2Lack int, L_ST2Time int, L_ST3Late int, L_ST3Lack int, L_ST3Time int, L_ST4Late int, L_ST4Lack int, L_ST4Time int, L_ST5Late int, L_ST5Lack int, L_ST5Time int, L_ST6Late int, L_ST6Lack int, L_ST6Time int, \
D_PayMoney float, L_Modify int, C_Remark varchar(255) )");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkSummary ADD CONSTRAINT PK_wWorkSummary PRIMARY KEY (C_SumDate, L_UID)");
	}

	// E-Mail 설정 필드 추가
	retVal = theApp.udbMain.dbExecuteQuery("create table tMailConfig (L_MailFlag int, C_MailServer varchar(125), L_MailPort int, C_MailID varchar(127), C_MailPWD varchar(127), C_MailSender varchar(127), C_MailFROM varchar(127), C_MailTO varchar(255), C_MailCC varchar(255), C_MailBCC varchar(255), C_MailAttach varchar(255), L_Disconnect int, L_CoverOpen int, L_DoorPick int, L_NotClose int, L_LockError int, L_Emergency int, L_External int)");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udbMain.dbExecuteQuery("Insert into tMailConfig values (0, '', 25, '', '', '', '', '', '', '', '', 0, 0, 0, 0, 0, 0, 0)");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_Blacklist int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tMailConfig SET L_Blacklist = 0 ");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_CounterError int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tMailConfig SET L_CounterError = 0 ");
	}
	
#ifdef _TAILGATE
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_TailGateError int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tMailConfig SET L_TailGateError = 0 ");
	}
#endif

	//hwang: Mail 필드 추가 ( 보안설정 )
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_Security int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("Update tMailConfig SET L_Security = 0");
	}
	//~hwang




   

   theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_MacAddr char(12) NULL");

	// 세계표준시 적용
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_tzUseFlag int NULL");
	if(retVal== RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tMailConfig SET L_tzUseFlag = 0 ");

	theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_tzIndex int NULL");
	theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_tzBias int NULL");
	theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_tzKeyName varchar(128) NULL");

	/* ##식수추가##  */
	theApp.udbMain.dbExecuteQuery("create table tMealEnter (C_Date char(8) not null , C_Time char(6) not null, \
		L_TID int not null , L_UID int not null, \
		L_MealType int, C_Menu char(2), \
		L_MealPay int, C_Reason char(2), \
		C_Upmode char(1), \
		L_MealCount int, \
		primary key (C_Date, C_Time, L_TID, L_UID) )");

	theApp.udbMain.dbExecuteQuery("create table iMealPay ( \
		L_MealType int not null, L_Menu1 int, \
		L_Menu2 int, L_Menu3 int, L_Menu4 int, \
		primary key ( L_MealType))");

	theApp.udbMain.dbExecuteQuery("alter table tMealType add L_DayLimit int");
	theApp.udbMain.dbExecuteQuery("alter table tMealType add L_MonthLimit int");
	theApp.udbMain.dbExecuteQuery("alter table tMealType add C_Period char(19)");

	// 이전 DB 사용 시 컬럼 정보가 바뀌지 않아 오류발생 - 191108 otk
	CString strMeal1q = "", strMeal2q = "";
	strMeal1q.Format("alter table iMeal alter column C_MealTime1 char(5)");
	strMeal2q.Format("alter table iMeal alter column C_MealTime2 char(5)");
	theApp.udbMain.dbExecuteQuery(strMeal1q);
	theApp.udbMain.dbExecuteQuery(strMeal2q);

	theApp.udbMain.dbExecuteQuery("create table iMeal (C_Code char(4) not null, C_Name varchar(30) not null, \
		L_MealType int not null, L_MealLimit int, \
		C_MealTime1 char(5), C_MealTime2 char(5), C_StatsDate char(8), \
		primary key(C_Code))");

	theApp.udbMain.dbExecuteQuery("create table tMealInfo (C_Code1 char(4) not null, C_Code2 char(4) not null, \
		primary key(C_Code1, C_Code2))");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_Status int NULL");
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tTerminal SET L_Status = 0 ");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser ADD C_PassbackTime char(14)");
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser SET C_PassbackTime = '20010101000000' ");

	retVal = theApp.udbMain.dbExecuteQuery("create table tConnectServer (C_SystemAddr varchar(30) not null, C_SystemName varchar(128))");
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("alter table tConnectServer ADD CONSTRAINT PK_tConnectServer PRIMARY KEY (C_SystemAddr)");

	retVal = theApp.udbMain.dbExecuteQuery("create table tSynchUser (C_EventTime char(14), L_JobClass int, L_JobProc int, L_UID int, \
		C_Name varchar(30), C_Unique varchar(20), C_CardNum varchar(24), C_UpdateTime char(14), L_Result int, C_Remark varchar(255))");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig ADD C_JpegPath varchar(255)");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser ADD L_ExceptPassback int");
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_ExceptPassback = 0"); // 기존 사용자는 패스백 적용


	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FillFingerEmploye int NULL"); // 최대 등록 지문 갯수 입력 채움(*사원용)
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_FillFingerEmploye = 0 "); // 기본 안채움
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_DownFpNum int NULL"); // 단말기로 다운로드하는 지문 최대 갯수(1~10)
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_DownFpNum = 10 "); // 기본 10(등록갯수와 비교하여 작은만큼만 전송함)


	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_MatchingFail int NULL"); // 인증실패 메일전송
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tMailConfig SET L_MatchingFail = 0 ");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_AttachPicture int NULL"); // 인증실패 메일전송
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tMailConfig SET L_AttachPicture = 0 ");


	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_CryptoPWD int"); // 로그온 비밀번호 암호화 종류(0:미사용, 1:SHA256사용)

#ifdef _CRYPTO
	retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CryptoPWD = 1");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add P_MasterPwd varchar(64)"); // 마스터 비밀번호 Hash 값 저장
	if (retVal == RSP_OK)  // 비밀번호 초기값
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET P_MasterPwd = '6B86B273FF34FCE19D6B804EFF5A3F5747ADA4EAA22F1D49C01E52DDB7875B4B'");
		/*
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser drop column C_Name");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_Name varchar(128)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser drop column C_Unique");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_Unique varchar(128)");

		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter drop column C_Name");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add C_Name varchar(128)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter drop column C_Unique");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add C_Unique varchar(128)");
*/
	}	
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add P_RemotePW varchar(64)"); // 로그온 비밀번호 Hash 값 저장
	retVal = theApp.udbMain.dbExecuteQuery("alter table tPasswdHistory add P_OldRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
	retVal = theApp.udbMain.dbExecuteQuery("alter table tPasswdHistory add P_NewRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
#else
	retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_CryptoPWD = 0");
#endif
	
// 환경설정에서 옵션으로 암호화 적용하기 위해 컬럼 길이 기본으로 변경
	if (theApp.udbMain.dbType >= DB_ORACLE)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser modify C_Name varchar(64)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser modify C_Unique varchar(64)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser modify C_Password varchar(64)"); // 단말기 관리자 비밀번호 
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser modify C_RemotePW varchar(64)"); // 로그온 비밀번호 Hash 값 저장
		retVal = theApp.udbMain.dbExecuteQuery("alter table tPasswdHistory modify C_OldRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
		retVal = theApp.udbMain.dbExecuteQuery("alter table tPasswdHistory modify C_NewRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장

		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter modify C_Name varchar(64)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter modify C_Unique varchar(64)");

	}
	else
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser alter column C_Name varchar(64)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser alter column C_Unique varchar(64)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser alter column C_Password varchar(64)"); // 단말기 관리자 비밀번호 
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser alter column C_RemotePW varchar(64)"); // 로그온 비밀번호 Hash 값 저장
		retVal = theApp.udbMain.dbExecuteQuery("alter table tPasswdHistory alter column C_OldRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
		retVal = theApp.udbMain.dbExecuteQuery("alter table tPasswdHistory alter column C_NewRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장

		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter alter column C_Name varchar(64)");
		retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter alter column C_Unique varchar(64)");
		
	}
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter alter column C_Name varchar(64)");
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter alter column C_Unique varchar(64)");

#ifdef _CRYPTO	// 인증 결과 암호화는 디파인으로 뺌
	//retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter alter column C_Name varchar(128)");
	//retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter alter column C_Unique varchar(128)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter alter column C_Name varchar(64)");	
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter alter column C_Unique varchar(64)");	
#endif
	//


	// 단말기 속성추가(설치유형)
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_InstallType int");
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tTerminal SET L_InstallType = 0"); // 기본 고정식으로

	// 출입기록에 타시스템 전송 플래그 추가(Index기능 추가)
	// Enter Table 변경
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter ADD L_Trans int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET L_Trans = 0"); // 기존 로그는 업로드 진행 안함
		retVal = theApp.udbMain.dbExecuteQuery("CREATE INDEX IDX_TENTER ON tEnter (L_Trans)"); // 인덱스 추가
	}

	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter ADD L_Trans int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("UPDATE tEnter SET L_Trans = 0"); // 기존 로그는 업로드 진행 안함
		retVal = theApp.udbTemp.dbExecuteQuery("CREATE INDEX IDX_TENTER ON tEnter (L_Trans)"); // 인덱스 추가
	}

#ifdef _NVR
	// NVR 녹화 채널 속성 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter ADD L_NvrChannel1 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel1 = 0"); // 기존 로그는 업로드 진행 안함
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter ADD L_NvrChannel2 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel2 = 0"); // 기존 로그는 업로드 진행 안함
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter ADD L_NvrChannel3 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel3 = 0"); // 기존 로그는 업로드 진행 안함
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter ADD L_NvrChannel4 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel4 = 0"); // 기존 로그는 업로드 진행 안함
	}

	// NVR 녹화 채널 속성 추가(Temp)
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter ADD L_NvrChannel1 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel1 = 0"); // 기존 로그는 업로드 진행 안함
	}
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter ADD L_NvrChannel2 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel2 = 0"); // 기존 로그는 업로드 진행 안함
	}
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter ADD L_NvrChannel3 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel3 = 0"); // 기존 로그는 업로드 진행 안함
	}
	retVal = theApp.udbTemp.dbExecuteQuery("alter table tEnter ADD L_NvrChannel4 int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbTemp.dbExecuteQuery("UPDATE tEnter SET L_NvrChannel4 = 0"); // 기존 로그는 업로드 진행 안함
	}
#endif	//_NVR

#ifdef _TAILGATE
	// TAILGATE 
	theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_VTerminalID int NULL");
#endif

	// 단말기 다운로드 손가락 순위 지정
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add C_FingerOrder char(10)");
	if(retVal == RSP_OK)
	{
		CString str;
		str.Format("UPDATE tConfig SET C_FingerOrder = '%s'", DEF_FINGER_ORDER);
		retVal = theApp.udbMain.dbExecuteQuery(str);
	}
	// 데이타 유효성 검사(기타 동기화에 필요한 경우 추가하여 사용바람)
	retVal = theApp.udbMain.dbExecuteQuery("alter table tAutoDown add L_DataCheck int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_DataCheck int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_DataCheck int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iUserCard add L_DataCheck int");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_BlockingTime int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_BlockingTime = 0");
	}

	// 2012.10.04 소프트 패스백 구현을 위해 추가(이재우)
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_SoftPassback int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE tTerminal SET L_SoftPassback = 0");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cPassback add L_ZoneOut int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE L_ZoneOut SET L_ZoneOut = 0");
	
	// 2013.04.11 4 Door 출입권한 설정을 위해 추가(이재우)
	//retVal = theApp.udbMain.dbExecuteQuery("alter table iAccessGroup add C_AccessCode char(4) null");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAccessArea add C_AccessTime2 char(4) null");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAccessArea add C_AccessTime3 char(4) null");
	retVal = theApp.udbMain.dbExecuteQuery("alter table cAccessArea add C_AccessTime4 char(4) null");

	// 2013.4.22 단말기 Type 필드 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_Type int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE tTerminal SET L_Type = 0");

// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_PartitionStatus varchar(12) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ZoneStatus varchar(24) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_LockStatus varchar(12) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderStatus varchar(24) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer1 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer2 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer3 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer4 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer5 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer6 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer7 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderVer8 varchar(128) NULL");
// 
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName0 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName1 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName2 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName3 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName4 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName5 varchar(128) NULL");
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName6 varchar(128) NULL");
//	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add C_ReaderName7 varchar(128) NULL");

	theApp.udbMain.dbExecuteQuery("create table iACUInfo (L_TID int not null, \
	C_PartitionStatus varchar(12) NULL, \
	C_ZoneStatus varchar(24) NULL, \
	C_LockStatus varchar(12) NULL, \
	C_ReaderStatus varchar(24) NULL, \
	C_ReaderVer1 varchar(128) NULL, \
	C_ReaderVer2 varchar(128) NULL, \
	C_ReaderVer3 varchar(128) NULL, \
	C_ReaderVer4 varchar(128) NULL, \
	C_ReaderVer5 varchar(128) NULL, \
	C_ReaderVer6 varchar(128) NULL, \
	C_ReaderVer7 varchar(128) NULL, \
	C_ReaderVer8 varchar(128) NULL, \
	C_ReaderName0 varchar(128) NULL, \
	C_ReaderName1 varchar(128) NULL, \
	C_ReaderName2 varchar(128) NULL, \
	C_ReaderName3 varchar(128) NULL, \
	C_ReaderName4 varchar(128) NULL, \
	C_ReaderName5 varchar(128) NULL, \
	C_ReaderName6 varchar(128) NULL, \
	C_ReaderName7 varchar(128) NULL, \
	C_WiegandName1 varchar(128) NULL, \
	C_WiegandName2 varchar(128) NULL, \
	C_WiegandName3 varchar(128) NULL, \
	C_WiegandName4 varchar(128) NULL, \
	primary key (L_TID) )");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog add L_TargetID int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE tTerminalStateLog SET L_TargetID = 0");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog add L_Partition int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE tTerminalStateLog SET L_Partition = 0");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog add L_Account int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE tTerminalStateLog SET L_Account = 0");
	
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog add L_Qualifier int NULL");
	if (retVal == RSP_OK) theApp.udbMain.dbExecuteQuery("UPDATE tTerminalStateLog SET L_Qualifier = 0");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminalStateLog add C_EventInfo varchar(24)");
	
	// DDNS colume
#ifdef _DDNS
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_DDNS int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_DDNS = 0 ");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add C_HostName varchar(32)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add C_ContractNo varchar(12)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_UpdateTerm int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_UpdateTerm = 0 ");
	}
#endif

	retVal = theApp.udbMain.dbExecuteQuery("alter table tMealEnter add C_StatsDate char(8)");
	
	// 단말기 인증 타입 정보 필드 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_AuthType int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tTerminal SET L_AuthType = 0");
	}

#ifdef _NVR
	// NVR 관련 테이블 생성
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add  L_NvrChannel1 int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add  L_NvrChannel2 int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add  L_NvrChannel3 int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add  L_NvrChannel4 int");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_NvrLivePort int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_NvrLivePort = 6807 ");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_NvrSearchPort int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_NvrSearchPort = 6808 ");
	}
	
	retVal = theApp.udbMain.dbExecuteQuery("create table tNvrChannelConfig (L_ChannelID int NOT NULL, L_IsActive int NOT NULL, C_IPAddr varchar(16) NOT NULL, L_Port int NOT NULL, \
C_ConnectID varchar(64), C_ConnectPwd varchar(64), L_ImageX int NOT NULL, L_ImageY int NOT NULL, L_FPS int NOT NULL, L_BPS int NOT NULL, C_MediaAddr varchar(128), \
L_PreRecord int NOT NULL, L_PostRecord int NOT NULL, L_RecType int NOT NULL)");
	if(retVal == RSP_OK) // 신규 생성 ==> 키 설정
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tNvrChannelConfig ADD CONSTRAINT PK_tNvrChannelConfig PRIMARY KEY (L_ChannelID)");
	}

	retVal = theApp.udbMain.dbExecuteQuery("alter table tNvrChannelConfig add C_Uri varchar(128) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tNvrChannelConfig add C_MediaUri varchar(128) NULL");


	retVal = theApp.udbMain.dbExecuteQuery("create table iNvrDevice (L_ChannelID int NOT NULL, C_Name varchar(64), C_IPAddr varchar(16) NOT NULL, L_Port int NOT NULL, \
C_ConnectID varchar(64), C_ConnectPwd varchar(64), C_URI varchar(128), C_Vendor varchar(32), C_Model varchar(32), C_FirmwareVer varchar(32))");
	if(retVal == RSP_OK) // 신규 생성 ==> 키 설정
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iNvrDevice ADD CONSTRAINT PK_iNvrDevice PRIMARY KEY (L_ChannelID)");
	}
	

	retVal = theApp.udbMain.dbExecuteQuery("create table iNvrCodec (L_ChannelID int NOT NULL, C_Name varchar(128), C_Token varchar(128), L_CodecID int NOT NULL, \
L_ImageX int NOT NULL, L_ImageY int NOT NULL, L_Quality int NOT NULL, L_FPS int NOT NULL, L_BPS int NOT NULL)");
	if(retVal == RSP_OK) // 신규 생성 ==> 키 설정
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iNvrCodec ADD CONSTRAINT PK_iNvrCodec PRIMARY KEY (L_ChannelID)");
	}
#endif //_NVR

	// 암호화된 패킷을 사용할지 여부
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_EncryptedPacket int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_EncryptedPacket = 0");
	}

	// 암호화된 사용자 정보을 사용할지 여부
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_EncryptedUserinfo int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_EncryptedUserinfo = 0");
	}


	if(theApp.udbMain.dbType >= DB_ORACLE)
		retVal = theApp.udbMain.dbExecuteQuery("create table iUserFace (L_UID int , B_Face BLOB NULL)");	
	else
		retVal = theApp.udbMain.dbExecuteQuery("create table iUserFace (L_UID int , B_Face Image NULL)");

	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iUserFace ADD CONSTRAINT PK_iUserFace PRIMARY KEY (L_UID)");
	}

	//이재우.2019-08-02-26
	if (theApp.udbMain.dbType >= DB_ORACLE)
		retVal = theApp.udbMain.dbExecuteQuery("create table iUserIris (L_UID int , B_Iris BLOB NULL)");
	else
		retVal = theApp.udbMain.dbExecuteQuery("create table iUserIris (L_UID int , B_Iris Image NULL)");
	if (retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iUserFace ADD CONSTRAINT PK_iUserIris PRIMARY KEY (L_UID)");
	}

	// MCP-040 Passback 정보 Table 추가. 이재우 2014-05-21
	retVal = theApp.udbMain.dbExecuteQuery("create table iPassback (L_TID int, L_RID int, C_AreaIn varchar(4) NOT NULL, C_AreaOut varchar(4) NOT NULL, L_Type int, C_LockoutTime varchar(6), C_Remark varchar(255))");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iPassback ADD CONSTRAINT PK_iPassback PRIMARY KEY (L_TID, L_RID)");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_Partition int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_Partition = 0");
	}
	
	// 방문개 ID 범위 사용유무 이재우
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_UseVID int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_UseVID = 0");
	}	
	// Face 1:N 사용유무 이재우
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_FaceIdentify int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_FaceIdentify = 0");
	}	
	// Iris 1:N 사용유무 이재우
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_IrisIdentify int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_IrisIdentify = 0");
	}
	// DVR(20150522)
	retVal = theApp.udbMain.dbExecuteQuery("create table iDVRInfo (L_DVRID int, C_DVRIP varchar(100), L_DVRPort int, C_DVRLoginID varchar(100), C_DVRLoginPW varchar(100), L_PrevTime int)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_DVRID int NULL");	
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_Chnl1 int NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tTerminal add L_Chnl2 int NULL");

	//

	//hwang: Duress Finger Info(20141029)
	if(theApp.udbMain.dbType >= DB_ORACLE)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser ADD B_DuressFinger BLOB NULL");
	}
	else
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table tUser ADD B_DuressFinger Image NULL");
	}
	//~hwang

	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_PanicDuress int");
	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_PanicDuress = 1"); // 표시함 기본값

// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_ACUAlarm int");
// 	if(retVal == RSP_OK) retVal = theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_ACUAlarm = -1"); // 표시함 기본값

	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_DuressFinger int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_ACU int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tMailConfig add L_NoPermission int");

	// 출입그룹 미지정자(기본값) 출입 제한 시킴 옵션 추가 ==> kks
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_DefaultNotAccess int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_DefaultNotAccess = 0");
	}

	//20150206 add by hwang : 스마트폰 인증기록(위도,경도) 정보 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add D_Latitude float");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET D_Latitude = 0");
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add D_Longitude float");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET D_Longitude = 0");
	}

// 	//Neis 설정필드
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add C_NeisSavePath varchar(100) NULL");	
 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add L_NeisUsed int NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add L_SaeAllUsed int NULL");

	// 시도행정 필드 생성 - 191209 otk
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add C_SidoSavePath varchar(100) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add L_SidoUsed int NULL");
 	
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_DeductTime1 int NULL");	
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_DeductTime2 int NULL");	
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_DeductTime3 int NULL");	
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_DeductTime4 int NULL");	
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_DeductTime5 int NULL");	
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_DeductTime6 int NULL");	


	//hwang : 인증수단 확장(20150528)
	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_AuthValue int NULL");
	if(retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_AuthValue = -1");
	}

	retVal = theApp.udbMain.dbExecuteQuery("alter table cTimeZone add L_AuthValue int NULL");
	if(retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE cTimeZone SET L_AuthValue = -1");
	}
	//~hwang

	//Mobile Key
	retVal = theApp.udbMain.dbExecuteQuery("alter table tEnter add C_MobilePhone varchar(15)");	//모바일키 전화번호

	//모바일키 관리자 정보
	retVal = theApp.udbMain.dbExecuteQuery("create table iMobileKeyAdmin (C_ServerDNS varchar(100), C_ClientID varchar(45), C_Secret varchar(100), C_EMail varchar(100))");	
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_Password varchar(20)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_CountryCode varchar(4)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_PhoneNo varchar(12)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_SiteCode varchar(5)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_MacAddr varchar(12)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add L_tzIndex int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add L_tzBias int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_tzKeyName varchar(100)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_TimeZone varchar(10)");

	if (theApp.udbMain.dbType >= DB_ORACLE)
		retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin modify C_TimeZone varchar(10)");
	else
		retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin alter column C_TimeZone varchar(10)");



	//사용자 정보의 모바일키 정보
	retVal = theApp.udbMain.dbExecuteQuery("create table iUserMobileKey (L_UID int NOT NULL, C_MobilePhone varchar(16), C_CountryCode varchar(4), L_KeyType int, C_ImkeyPeriod char(24), L_issuecount int, C_KeyNo varchar(18))");		
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iUserMobileKey ADD CONSTRAINT PK_iUserMobileKey PRIMARY KEY (L_UID)");
		theApp.udbMain.dbExecuteQuery("UPDATE iUserMobileKey SET L_KeyType = 1");
		theApp.udbMain.dbExecuteQuery("UPDATE iUserMobileKey SET L_Issuecount = 0");

		retVal = theApp.udbMain.dbExecuteQuery("alter table iUserMobileKey add L_NowIssue int");
		if(retVal == RSP_OK)
		{
			theApp.udbMain.dbExecuteQuery("UPDATE iUserMobileKey SET L_NowIssue = 1");
		}
		
		if (theApp.udbMain.dbType >= DB_ORACLE)
			theApp.udbMain.dbExecuteQuery("alter table iUserMobileKey modify C_ImkeyPeriod varchar(24)");	//컬럼사이즈 수정 by 황덕하(2016.01.15)
		else
			theApp.udbMain.dbExecuteQuery("alter table iUserMobileKey alter column C_ImkeyPeriod varchar(24)");	//컬럼사이즈 수정 by 황덕하(2016.01.15)
	}
	if(theApp.udbMain.dbType >= DB_ORACLE) // MYSQL 도 이걸로 해야 하는데?
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iUserMobileKey ADD B_UUID BLOB NULL");
	}
	else
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table iUserMobileKey ADD B_UUID Image NULL");
	}	

	// 서버에서 Mail 및 MCP040 알림에 따른 언어처리를 위한 설정값 => hwang: 20151022
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_ServerLanguage int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_ServerLanguage = 0");	//English
	}


	//hwang: 20151207 => 근태 수정후  다시 근태처리시 반영되도록 수정함.
	retVal = theApp.udbMain.dbExecuteQuery("create table wTempWorkResult (C_WorkDate varchar(8) not null, L_UID int not null, L_AccessTime int not null, L_Mode int not null)");	
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("alter table wTempWorkResult ADD CONSTRAINT PK_wTempWorkResult PRIMARY KEY (C_WorkDate, L_UID, L_Mode)");
	}
	//~hwang

	//황덕하: 20160212 => 모바일키 구조 변경
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_Company varchar(100)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add C_Country varchar(4)");
	retVal = theApp.udbMain.dbExecuteQuery("alter table iMobileKeyAdmin add L_SiteCode int");

// 	//황덕하: 서버얼굴인증 테스트
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FaceServerAuth int");
// 	if(retVal == RSP_OK)
// 	{
// 		theApp.udbMain.dbExecuteQuery("UPDATE tConfig set L_FaceServerAuth = 0");
// 	}
// 	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add C_FaceSerial varchar(32)");	
// 	if(theApp.udbMain.dbType == DB_ORACLE)
// 	{
// 		retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add B_FaceLicInfo BLOB NULL");
// 	}
// 	else
// 	{
// 		retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add B_FaceLicInfo Image NULL");
// 	}
// 	//~황덕하: 서버얼굴인증 테스트

	retVal = theApp.udbMain.dbExecuteQuery("alter table tUser ADD L_RegServer int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbExecuteQuery("UPDATE tEnter SET L_RegServer = 1"); // 단말기 또는 서버에서 사용자 등록 여부 0:단말기, 1:서버
	}

	retVal = theApp.udbMain.dbExecuteQuery("alter table tAuditServer add C_Remark varchar(128) NULL");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_LFDLevel int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_LoginUniqueID int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_AutoDownOnlyConnTerminal int");

	retVal = theApp.udbMain.dbExecuteQuery("alter table tClientLog add C_IPAddr varchar(16)");
	

	//----------------------------- Client 에서 추가된 내용 -----------------------------//


	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_AuthData int");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_AuthData = 0");
    }
    // 각 인덱스별 의미 :  0 (접속허용), 1 (출입문 제어), ...
    // value : '1' (허용, 사용), '0' (불가, 사용안함)
    retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add C_WebOpen varchar(30)");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET C_WebOpen = '00'");
    }
    retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add C_MobileOpen varchar(30)");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET C_MobileOpen = '00'");
    }
    //retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_RemotePW varchar(30)");
    retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_RemotePW varchar(64)"); // Seed 암호화 적용을 위한 사이즈 조절
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tUser SET C_RemotePW = C_Password ");
    }
    retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_WrongCount int");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_WrongCount = 0 ");
    }
    retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add L_LogonLocked int");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tUser SET L_LogonLocked = 0 ");
    }
    theApp.udbMain.dbExecuteQuery("alter table tUser add C_LogonDateTime char(14)");
    theApp.udbMain.dbExecuteQuery("alter table tUser add C_UdatePassword char(14)");
    retVal = theApp.udbMain.dbExecuteQuery("alter table tUser add C_MustChgPwd char(1)");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tUser SET C_MustChgPwd = 'N' ");
    }

    retVal = theApp.udbMain.dbExecuteQuery("create table tPWConfig (L_LengthMin int , L_LengthMax int , L_DayLimit int , C_NotAllowOldPW char(1) , L_WrongLimit int , C_NotAllowDupChar char(1) , C_FirstChgPW char(1) ,C_UpperLowerSame char(1) , C_NotAllowSameID char(1), C_CreateOpt char(1) , C_OptUpper char(1), C_OptLower char(1), C_OptNumeric char(1) , C_OptSymbol char(1) 	, L_InitValue int , C_InitPwd varchar(30) ) ");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("INSERT INTO tPWConfig (L_LengthMin, L_LengthMax, L_DayLimit, C_NotAllowOldPW , L_WrongLimit , C_NotAllowDupChar , C_FirstChgPW, C_UpperLowerSame , C_NotAllowSameID , C_CreateOpt , C_OptUpper 	, C_OptLower 	, C_OptNumeric , C_OptSymbol 	, L_InitValue 	, C_InitPwd )  values (  0 , 30 , 0 , 'N' 	, 0 , 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 0  , '1234')");
    }

    theApp.udbMain.dbExecuteQuery("create table tPasswdHistory (L_UID int, 	C_OldRemotePW varchar(30), C_NewRemotePW varchar(30), C_Action char(1), 	L_AdminID int, 	C_UDateTime char(14) ) ");

    theApp.udbMain.dbExecuteQuery("create table tLogonHistory (C_DateTime char(14), C_AccessType char(3), L_UID int, C_IP varchar(15), C_LogonSuccess char(1) ) ");
    


#if _DYNIX
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_ShortTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_TargetTime int");
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkResult add L_TotalTime int");
#endif
    
    // 관리자 권한 제한유무(기본:제한없음) by kks
    retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_AdminRestrict int");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_AdminRestrict = 0");
    }

    // Admin Restrict 테이블 생성 by kks
    retVal = theApp.udbMain.dbExecuteQuery("create table iAdminRestrict (L_UID int, C_AccessGroup char(4) NOT NULL)");

    // 필수 입력 항목 지정 테이블 추가 ==> kks
    retVal = theApp.udbMain.dbExecuteQuery("create table iNecessityField (L_Type int, L_Index int)");

    // 위치형상화 단말기 위치 사이즈 추가
    retVal = theApp.udbMain.dbExecuteQuery("alter table iMapTerminal add L_Size int");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE iMapTerminal SET L_Size = 50");
    }

    // 지문으로 사용자 검색
    retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_FindUserByFP int");
    if (retVal == RSP_OK)
    {
        theApp.udbMain.dbExecuteQuery("UPDATE tConfig SET L_FindUserByFP = 0");
    }
    
	// 주 52시간 근무제한 관련 항목 추가
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add L_StartWeekDay int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE wWorkConfig SET L_StartWeekDay = 0"); // 기본값 일요일(0)
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add L_AlarmWeekTotal int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE wWorkConfig SET L_AlarmWeekTotal = 2400"); // 전체근무시간 경고시작 40시간
	}
	retVal = theApp.udbMain.dbExecuteQuery("alter table wWorkConfig add L_AlarmWeekExtra int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("UPDATE wWorkConfig SET L_AlarmWeekExtra = 480"); // 초과근무시간 경고시작 8시간
	}

	// 사용자 추가/변경, 및 삭제 시 기능 저장 - 181122 otk
	CString strHisUser = "";
	strHisUser.Format("Create table tHistoryUser (l_id int, c_name varchar(64), c_unique varchar(64), c_regdate char(14), c_accessgroup varchar(4), L_Authvalue int, c_office varchar(30), c_post varchar(30), c_staff varchar(30), c_authority varchar(4), c_work char(4), c_meal char(4), hisdate char(14), Loginusrnm varchar(64), c_usrstat varchar(200))");
	retVal = theApp.udbMain.dbExecuteQuery(strHisUser);

	//_ELEVATOR	//20180720
	if (theApp.udbMain.dbType >= DB_ORACLE)
	{
		retVal = theApp.udbMain.dbExecuteQuery("create table cAccessLiftOption (C_Code char(4) not null, B_LiftFloor BLOB NULL)");
		if (retVal == RSP_OK)
		{
			retVal = theApp.udbMain.dbExecuteQuery("alter table cAccessLiftOption ADD CONSTRAINT PK_cAccessLiftOption PRIMARY KEY (C_Code)");
		}
	}
	else
	{
		retVal = theApp.udbMain.dbExecuteQuery("create table cAccessLiftOption (C_Code char(4) not null, B_LiftFloor Image NULL)");
		if (retVal == RSP_OK)
		{
			retVal = theApp.udbMain.dbExecuteQuery("alter table cAccessLiftOption ADD CONSTRAINT PK_cAccessLiftOption PRIMARY KEY (C_Code)");
		}
	}

	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_Basement int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("update tconfig set L_Basement = 1");
	}

	retVal = theApp.udbMain.dbExecuteQuery("alter table tConfig add L_Ground int");
	if (retVal == RSP_OK)
	{
		theApp.udbMain.dbExecuteQuery("update tconfig set L_Ground = 10");
	}

	// id -> unique 변경 건 추가 190502 otk
	retVal = theApp.udbMain.dbExecuteQuery("alter table tAuditServer add C_TargetUnique varchar(64)");
}

BOOL DBCheckOdbcEntry_Main()
{
	BYTE retVal;

	retVal = theApp.udbMain.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(retVal != RSP_OK)
	{
		message_output("[UNIS_Main] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbMain.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		retVal = theApp.udbMain.dbSetEntry(theApp.dbMainInfo.OdbcName, DB_ACCESS, "", "unis.mdb");
		if(retVal == RSP_OK)
		{
			message_output("[UNIS_Main] Set ODBC Entry.!!!! [MS-ACCESS]");
		}
		else
		{
			message_output("[UNIS_Main] Fail to set ODBC Entry.!!!!");
		}
	}

	theApp.udbMain.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Main()
{
	if(!theApp.udbMain.fConnSvr) return FALSE;
	if(!theApp.udbMain.fStateDB) return FALSE;

	BYTE retVal = theApp.udbMain.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbMain.fStateDB = false; // 장애상태
		message_output(theApp.udbMain.ErrorString("[UNIS_Main] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBConnect_Main()
{
	CString strOut;

	if(theApp.udbMain.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if(DBCheckOdbcEntry_Main() == FALSE) return FALSE;
	}

	BOOL	bResult = TRUE;
	DWORD	retVal;

	if(theApp.m_bDebugMessage) message_output("[UNIS_Main] DBConnect Try...");
	// Create database object
	retVal = theApp.udbMain.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbMain.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[UNIS_Main] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Main] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Main] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}

	if(bResult == FALSE)
	{
		DBDisconnect_Main(); // 모든 DB 연결 해제
		if(theApp.m_bDebugMessage) message_output("[UNIS_Main] DBConnect Fail...");
	}
	
	return bResult;
}

void DBDisconnect_Main()
{
	theApp.udbMain.dbDisconnect();
	theApp.udbMain.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UNIS_Main] DBDisConnect....");
}

BOOL DBReconnect_Main()
{
	DBDisconnect_Main();

	message_output("[UNIS_Main] Reconnecting...");
	BOOL retVal = DBConnect_Main();
	return retVal;
}

BOOL DBCheckOdbcEntry_Log()
{
	BYTE retVal;

	retVal = theApp.udbLog.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(retVal != RSP_OK)
	{
		message_output("[UNIS_Log] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbLog.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		message_output("[UNIS_Log] Fail to Get Source.!!!!");
	}

	theApp.udbLog.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Log()
{
	if(!theApp.udbLog.fConnSvr) return FALSE;
	if(!theApp.udbLog.fStateDB) return FALSE;

	BYTE retVal = theApp.udbLog.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbLog.fStateDB = false; // 장애상태
		message_output(theApp.udbLog.ErrorString("[UNIS_Log] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBConnect_Log()
{
	CString strOut;

	if(theApp.udbLog.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if(DBCheckOdbcEntry_Log() == FALSE) return FALSE;
	}
	
	if(theApp.m_bDebugMessage) message_output("[UNIS_Log] DBConnect Try...");

	BOOL	bResult = TRUE;
	DWORD	retVal;

	// Log 처리용 udb 별도 연결(독립형 DB로 연결)
	retVal = theApp.udbLog.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbLog.dbConnectOption(1);
		retVal = theApp.udbLog.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[UNIS_Log] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Log] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Log] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}
	// 단말기 커맨드 처리용 udb 별도 연결(독립형 DB로 연결)
	// Synch 전용 UDB연결
	
	if(bResult == FALSE)
	{
		DBDisconnect_Log(); // DB 연결 해제
		if(theApp.m_bDebugMessage) message_output("[UNIS_Log] DBConnect Fail...");
	}
	
	return bResult;
}

void DBDisconnect_Log()
{
	theApp.udbLog.dbDisconnect();
	theApp.udbLog.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UNIS_Log] DBDisConnect....");
}

BOOL DBReconnect_Log()
{
	DBDisconnect_Log();

	message_output("[UNIS_Log] Reconnecting...");
	BOOL retVal = DBConnect_Log();
	return retVal;
}

BOOL DBCheckOdbcEntry_Cmd()
{
	BYTE retVal;

	retVal = theApp.udbCmd.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(retVal != RSP_OK)
	{
		message_output("[UNIS_Cmd] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbCmd.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		message_output("[UNIS_Cmd] Fail to Get Source.!!!!");
	}

	theApp.udbCmd.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Cmd()
{
	if(!theApp.udbCmd.fConnSvr) return FALSE;
	if(!theApp.udbCmd.fStateDB) return FALSE;

	BYTE retVal = theApp.udbCmd.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbCmd.fStateDB = false; // 장애상태
		message_output(theApp.udbCmd.ErrorString("[UNIS_Cmd] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBConnect_Cmd()
{
	CString strOut;

	if(theApp.udbCmd.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if(DBCheckOdbcEntry_Cmd() == FALSE) return FALSE;
	}
	
	if(theApp.m_bDebugMessage) message_output("[UNIS_Cmd] DBConnect Try...");

	BOOL	bResult = TRUE;
	DWORD	retVal;

	// 단말기 커맨드 처리용 udb 별도 연결(독립형 DB로 연결)
	retVal = theApp.udbCmd.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbCmd.dbConnectOption(1);
		retVal = theApp.udbCmd.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[UNIS_Cmd] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Cmd] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Cmd] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}

	if(bResult == FALSE)
	{
		DBDisconnect_Cmd(); // DB 연결 해제
		if(theApp.m_bDebugMessage) message_output("[UNIS_Cmd] DBConnect Fail...");
	}
	
	return bResult;
}

void DBDisconnect_Cmd()
{
	theApp.udbCmd.dbDisconnect();
	theApp.udbCmd.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UNIS_Cmd] DBDisConnect....");
}

BOOL DBReconnect_Cmd()
{
	DBDisconnect_Cmd();

	message_output("[UNIS_Cmd] Reconnecting...");
	BOOL retVal = DBConnect_Cmd();
	return retVal;
}

BOOL DBCheckOdbcEntry_Synch()
{
	BYTE retVal;

	retVal = theApp.udbSynch.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(retVal != RSP_OK)
	{
		message_output("[UNIS_Synch] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbSynch.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		message_output("[UNIS_Synch] Fail to Get Source.!!!!");
	}

	theApp.udbSynch.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Synch()
{
	if(!theApp.udbSynch.fConnSvr) return FALSE;
	if(!theApp.udbSynch.fStateDB) return FALSE;

	BYTE retVal = theApp.udbSynch.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbSynch.fStateDB = false; // 장애상태
		message_output(theApp.udbSynch.ErrorString("[UNIS_Synch] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBConnect_Synch()
{
	CString strOut;

	if(theApp.udbSynch.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if(DBCheckOdbcEntry_Synch() == FALSE) return FALSE;
	}
	
	if(theApp.m_bDebugMessage) message_output("[UNIS_Synch] DBConnect Try...");

	BOOL	bResult = TRUE;
	DWORD	retVal;

	// Synch 전용 UDB연결
	retVal = theApp.udbSynch.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbSynch.dbConnectOption(1);
		retVal = theApp.udbSynch.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[UNIS_Synch] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Synch] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Synch] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}
	
	if(bResult == FALSE)
	{
		DBDisconnect_Synch(); // DB 연결 해제
		if(theApp.m_bDebugMessage) message_output("[UNIS_Synch] DBConnect Fail...");
	}
	
	return bResult;
}

void DBDisconnect_Synch()
{
	theApp.udbSynch.dbDisconnect();
	theApp.udbSynch.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UNIS_Synch] DBDisConnect....");
}

BOOL DBReconnect_Synch()
{
	DBDisconnect_Synch();

	message_output("[UNIS_Synch] Reconnecting...");
	BOOL retVal = DBConnect_Synch();
	return retVal;
}

BOOL DBCheckOdbcEntry_Temp()
{
	BYTE retVal = theApp.udbTemp.SetOdbcEntryForMDB(ODBC_UNISTEMP_NAME, theApp.m_szInstallDir, "unis_Temp.mdb");
	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL DBConnect_Temp()
{
	CString strOut;

	if(theApp.udbTemp.regState != 1)  // 등록확인시만 연결시도함
	{
		message_output("[UNIS_Temp] Not registed on ODBC.!!!(connect)");
		return FALSE;
	}

	if(theApp.m_bDebugMessage) message_output("[UNIS_Temp] DBConnect Try...");

	BYTE retVal = theApp.udbTemp.dbConnect(ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD);
	
	if(retVal == RSP_OK)
	{
		message_output("[UNIS_Temp] DBConnect OK");
		return TRUE;
	}
	else
	{
		strOut.Format("[UNIS_Temp] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD);
		message_output(strOut);
		return FALSE;
	}
}

BOOL CheckDatabaseConnection_Temp()
{
	if(!theApp.udbTemp.fStateDB) return FALSE;

	BYTE retVal = theApp.udbTemp.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbTemp.fStateDB = false; // 장애상태
		message_output("[UNIS_Temp] Check Database is Error.!!!");
		return FALSE;
	}
}

void DBDisconnect_Temp()
{
	if(theApp.m_bDebugMessage) message_output("[UNIS_Temp] DBDisConnect");
	theApp.udbTemp.dbDisConnect();
}

BOOL DBReconnect_Temp()
{
	DBDisconnect_Temp();

	if(theApp.udbTemp.regState != 1)  // 등록확인시만 연결시도함
	{
		message_output("[UNIS_Temp] Not registed on ODBC.!!!(reconnect)");
		return FALSE;
	}
	message_output("[UNIS_Temp] Reconnecting...");
	BOOL retVal = DBConnect_Temp();
	return retVal;
}

BOOL DBCheckOdbcEntry_Enter()
{
	BYTE retVal;

	retVal = theApp.udbEnter.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		// KKS : MDB의 경우 ODBC에 등록만 되어있고 파일이 없는 경우 응답이 오지 않음
		retVal = theApp.udbEnter.dbGetSource(ODBC_UNIS_ENTER, theApp.unisEnterID, theApp.unisEnterPW);
	}
	theApp.udbEnter.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL DBConnect_Enter()
{
	CString strOut;

	// 처음 한번만 DB 정보 얻음
	if(theApp.udbEnter.regState == 0) // 미확인시 한번은 ODBC 등록여부 확인함.
	{
		if(!DBCheckOdbcEntry_Enter()) return FALSE;
	}
	if(theApp.udbEnter.regState == 2) return TRUE;  // UNIS_ENTER 미등록시 정상으로 처리함(단 내부 플래그를 체크함)
	
	if(theApp.m_bDebugMessage) message_output("[UNIS_Enter] DBConnect Try...");

	DWORD ret = 0;
	// Create database object
	ret = theApp.udbEnter.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == ret)
	{
		ret = theApp.udbEnter.dbConnectOption(1); // 독립형 DB로 구성함.
		ret = theApp.udbEnter.dbConnect(ODBC_UNIS_ENTER, theApp.unisEnterID, theApp.unisEnterPW);
		if(RSP_OK == ret)
		{
			message_output("[UNIS_Enter] DBConnect Ok");
			return TRUE;
		}
		else
		{
			theApp.udbEnter.dbDisconnect();
			theApp.udbEnter.svrDisconnect();
			strOut.Format("[UNIS_Enter] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", ODBC_UNIS_ENTER, theApp.unisEnterID, theApp.unisEnterPW);
			message_output(strOut);
		}
	}
	else
	{
		theApp.udbEnter.dbDisconnect();
		theApp.udbEnter.svrDisconnect();
		strOut.Format("[UNIS_Enter] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}	
	return FALSE;
}

void DBDisconnect_Enter()
{
	theApp.udbEnter.dbDisconnect();
	theApp.udbEnter.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UDB_Enter] DBDisConnect....");
}

BOOL DBReconnect_Enter()
{
	DBDisconnect_Enter();

	message_output("[UNIS_Enter] Reconnecting...");
	BOOL ret = DBConnect_Enter();
	return ret;
}

BOOL CheckDatabaseConnection_Enter()
{
	if(!theApp.udbEnter.fConnSvr) return FALSE;
	if(!theApp.udbEnter.fStateDB) return FALSE;

	BYTE retVal;

//	theApp.udbEnter.fStateDB = false; // 상태확인될때 까지는 사용금지

	retVal = theApp.udbEnter.dbExecuteQuery("select L_Status from tStatusCheck");

	if(retVal == RSP_OK)
	{
		theApp.udbEnter.fStateDB = true; // 상태확인 됨
		return TRUE;
	}
	else
	{
		theApp.udbEnter.fStateDB = false; // 장애상태
		return FALSE;
	}
}

BOOL DBCheckOdbcEntry_Trans()
{
	BYTE retVal;

	retVal = theApp.udbTrans.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		// KKS : MDB의 경우 ODBC에 등록만 되어있고 파일이 없는 경우 응답이 오지 않음
		retVal = theApp.udbTrans.dbGetSource(ODBC_UNIS_TRANS, theApp.unisTransID, theApp.unisTransPW);
	}
	theApp.udbTrans.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL DBConnect_Trans()
{
	CString strOut;

	// 처음 한번만 DB 정보 얻음
	if(theApp.udbTrans.regState == 0) // 미확인시 한번은 ODBC 등록여부 확인함.
	{
		if(!DBCheckOdbcEntry_Trans()) return FALSE;
	}
	if(theApp.udbTrans.regState == 2) return TRUE;  // UNIS_Trans 미등록시 정상으로 처리함(단 내부 플래그를 체크함)
	
	if(theApp.m_bDebugMessage) message_output("[UNIS_Trans] DBConnect Try...");

	DWORD ret = 0;
	// Create database object
	ret = theApp.udbTrans.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == ret)
	{
		ret = theApp.udbTrans.dbConnectOption(1); // 독립형 DB로 구성함.
		ret = theApp.udbTrans.dbConnect(ODBC_UNIS_TRANS, theApp.unisTransID, theApp.unisTransPW);
		if(RSP_OK == ret)
		{
			message_output("[UNIS_Trans] DBConnect Ok");
			return TRUE;
		}
		else
		{
			theApp.udbTrans.dbDisconnect();
			theApp.udbTrans.svrDisconnect();
			strOut.Format("[UNIS_Trans] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", ODBC_UNIS_TRANS, theApp.unisTransID, theApp.unisTransPW);
			message_output(strOut);
		}
	}
	else
	{
		theApp.udbTrans.dbDisconnect();
		theApp.udbTrans.svrDisconnect();
		strOut.Format("[UNIS_Trans] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}	
	return FALSE;
}

void DBDisconnect_Trans()
{
	theApp.udbTrans.dbDisconnect();
	theApp.udbTrans.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UDB_Trans] DBDisConnect....");
}

BOOL DBReconnect_Trans()
{
	DBDisconnect_Trans();

	message_output("[UNIS_Trans] Reconnecting...");
	BOOL ret = DBConnect_Trans();
	return ret;
}

BOOL CheckDatabaseConnection_Trans()
{
	if(!theApp.udbTrans.fConnSvr) return FALSE;
	if(!theApp.udbTrans.fStateDB) return FALSE;

	BYTE retVal;

//	theApp.udbTrans.fStateDB = false; // 상태확인될때 까지는 사용금지

	retVal = theApp.udbTrans.dbExecuteQuery("select L_Status from tStatusCheck");

	if(retVal == RSP_OK)
	{
		theApp.udbTrans.fStateDB = true; // 상태확인 됨
		return TRUE;
	}
	else
	{
		theApp.udbTrans.fStateDB = false; // 장애상태
		return FALSE;
	}
}

BOOL DBConnect_Alias()
{
	int idx;
	// Alias UDB 초기화
	for(idx=0; idx<MAX_ALIAS_UDB; idx++) 
	{
		theApp.dbAliasInfo.udbAlias[idx].udb.fStateDB = false;
		theApp.dbAliasInfo.udbAlias[idx].useCount = -1;
	}

	BOOL bResult = TRUE;
	long connCount = 0;
	if(theApp.dbAliasInfo.aliasCount > 0)
	{
		BYTE retVal;
		for(idx=0; idx<theApp.dbAliasInfo.aliasCount; idx++)
		{
			retVal = theApp.dbAliasInfo.udbAlias[idx].udb.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
			if(retVal == RSP_OK)
			{
				retVal = theApp.dbAliasInfo.udbAlias[idx].udb.dbConnectOption(1);
				retVal = theApp.dbAliasInfo.udbAlias[idx].udb.dbConnect(theApp.dbExportInfo.info[0].OdbcName, theApp.dbExportInfo.info[0].LogonID, theApp.dbExportInfo.info[0].LogonPW);
				if(retVal == RSP_OK)
				{
					theApp.dbAliasInfo.udbAlias[idx].udb.fStateDB = true;
					theApp.dbAliasInfo.udbAlias[idx].useCount = 0;
					connCount++;
				}
				else
				{
					theApp.dbAliasInfo.udbAlias[idx].udb.fStateDB = false;
					bResult = false;
				}
			}
			else bResult = false;
		}

		if(bResult)
		{
			theApp.dbAliasInfo.stateAlias = ALIAS_OK;
			message_output("Success connect Alias_UDB", connCount);	
		}
		else
		{
			theApp.dbAliasInfo.stateAlias = ALIAS_ERROR;
			message_output("Fail to connect Alias_UDB", connCount);	
		}
	}
	else theApp.dbAliasInfo.stateAlias = ALIAS_NONE;
	return bResult;
}

void DBDisconnect_Alias()
{
	if(theApp.dbAliasInfo.aliasCount == 0) return;

	int idx;
	for(idx=0; idx<theApp.dbAliasInfo.aliasCount; idx++)
	{
		theApp.dbAliasInfo.udbAlias[idx].udb.dbDisconnect();
		theApp.dbAliasInfo.udbAlias[idx].udb.svrDisconnect();
		theApp.dbAliasInfo.udbAlias[idx].udb.fStateDB = false;
		theApp.dbAliasInfo.udbAlias[idx].udb.fConnSvr = false;
		theApp.dbAliasInfo.udbAlias[idx].useCount = -1;
		if(theApp.m_bDebugMessage) message_output("[UDB_Alias] DBDisConnect....", idx);
	}
	theApp.dbAliasInfo.stateAlias = ALIAS_ERROR; // 단절상태므로 에러처리
}

BOOL CheckDatabaseConnection_Alias()
{
	if(theApp.dbAliasInfo.stateAlias == ALIAS_NONE) return TRUE;
	if(theApp.dbAliasInfo.stateAlias == ALIAS_ERROR) return FALSE;

	// Alias UDB 중 하나라도 장애면 모두 장애 처리함
	int idx = 0;
	for(idx=0; idx < theApp.dbAliasInfo.aliasCount; idx++)
	{
		if(theApp.dbAliasInfo.udbAlias[idx].udb.fStateDB == false)
		{
			message_output("[Alias] UDB state already false...", idx);
			theApp.dbAliasInfo.stateAlias = ALIAS_ERROR;
			return FALSE;
		}
	}
	
	// Alias UDB[0]을 대표로 체크함
	theApp.dbAliasInfo.stateAlias = ALIAS_ERROR; // 상태확인까지는 에러처리
	BYTE retVal = theApp.dbAliasInfo.udbAlias[0].udb.dbExecuteQuery(theApp.dbAliasInfo.QueryForCheck);
	if(retVal == RSP_OK)
	{
		theApp.dbAliasInfo.stateAlias = ALIAS_OK;
		return TRUE;
	}
	else
	{
		message_output("[Alias] Check Database is Error...");
		theApp.dbAliasInfo.stateAlias = ALIAS_ERROR;
		return FALSE;
	}
}

BOOL DBReconnect_Alias()
{
	DBDisconnect_Alias();

	message_output("[Alias] Reconnecting...");
	BOOL ret = DBConnect_Alias();
	return ret;
}

BOOL DBConnect_Export(long nIndex)
{
	CString strOut;

	if(theApp.dbExportInfo.udb[nIndex].regState == 0)
	{
		if(!DBCheckOdbcEntry_Export(nIndex)) return FALSE;
	}

	DWORD ret = 0;

	if(theApp.m_bDebugMessage) message_output("DBConnect_Export(Try)", nIndex);

	ret = theApp.dbExportInfo.udb[nIndex].svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == ret)
	{ 
		if(strcmp(strupr(theApp.dbExportInfo.info[nIndex].SiteName),"S1")==0) //SAMSUNG_SDS S1 Procedure database Connection
		{		

		}
		else
		{	
			ret = theApp.dbExportInfo.udb[nIndex].dbConnectOption(1);
			ret = theApp.dbExportInfo.udb[nIndex].dbConnect(theApp.dbExportInfo.info[nIndex].OdbcName, theApp.dbExportInfo.info[nIndex].LogonID, theApp.dbExportInfo.info[nIndex].LogonPW);
			if(RSP_OK == ret)
			{
				//strOut.Format("DBConnect_Export[%d]-Conn OK : %s", nIndex, theApp.dbExportInfo.info[nIndex].SiteName); message_output(strOut);

				return TRUE;
			}
		}
	}
	strOut.Format("DBConnect_Export[%d]-Conn FAIL : %s", nIndex, theApp.dbExportInfo.info[nIndex].SiteName); message_output(strOut);
	theApp.dbExportInfo.udb[nIndex].dbDisconnect();
	theApp.dbExportInfo.udb[nIndex].svrDisconnect();
	return FALSE;
}

void DBDisconnect_Export(long nIndex)
{
	CString strOut;

	theApp.dbExportInfo.udb[nIndex].dbDisconnect();
	theApp.dbExportInfo.udb[nIndex].svrDisconnect();


	if(theApp.m_bDebugMessage)
	{
		strOut.Format("DBDisConnect_Export[%d] : %s", nIndex, theApp.dbExportInfo.info[nIndex].SiteName); 
		message_output(strOut);
	}
}

BOOL DBReconnect_Export(long nIndex)
{
	CString strOut;

	//strOut.Format("DBReConnect_Export[%d]-try : %s", nIndex, theApp.dbExportInfo.info[nIndex].SiteName); message_output(strOut);
	BOOL ret = FALSE;
	DBDisconnect_Export(nIndex);
	ret = DBConnect_Export(nIndex);
	return ret;
}

BOOL CheckDatabaseConnection_Export(long nIndex)
{
	if(!theApp.dbExportInfo.udb[nIndex].fConnSvr) return FALSE;
	if(!theApp.dbExportInfo.udb[nIndex].fStateDB) return FALSE;

	CString strQ;
	if(strlen(theApp.dbExportInfo.info[nIndex].QueryForCheck) > 0)
	{
		strQ = theApp.dbExportInfo.info[nIndex].QueryForCheck;
	}
	else
	{
		if(theApp.dbExportInfo.udb[nIndex].dbType == DB_ACCESS)
		{
			strQ = "Select 1";
		}
		else if(theApp.dbExportInfo.udb[nIndex].dbType == DB_MSSQL)
		{
			strQ = "Select 1";
		}
		else if(theApp.dbExportInfo.udb[nIndex].dbType >= DB_ORACLE)
		{
			strQ = "Select 1 from dual";
		}
		else // 체크 불가
		{
			theApp.dbExportInfo.udb[nIndex].fStateDB = true; // 상태확인
		}
	}
	BOOL bRet = TRUE;
	if(strQ.GetLength() > 0)
	{
		BYTE retVal = theApp.dbExportInfo.udb[nIndex].dbExecuteQuery(strQ);
		if(retVal == RSP_OK)
		{
			theApp.dbExportInfo.udb[nIndex].fStateDB = true; // 상태확인
			bRet = TRUE;
		}
		else
		{
			theApp.dbExportInfo.udb[nIndex].fStateDB = false; // 장애확인
			bRet = FALSE;
		}
	}
	else // Check 불가
	{
		bRet = TRUE;
	}


	return bRet;
}

BOOL DBCheckOdbcEntry_Export(long nIndex)
{
	BYTE retVal;

	retVal = theApp.dbExportInfo.udb[nIndex].svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(retVal == RSP_OK)
	{
		retVal = theApp.dbExportInfo.udb[nIndex].dbGetSource(theApp.dbExportInfo.info[nIndex].OdbcName, theApp.dbExportInfo.info[nIndex].LogonID, theApp.dbExportInfo.info[nIndex].LogonPW);
	}
	else
	{
		message_output("[UNIS_Export] Fail to connect UDB Server.!!!!", nIndex);
	}
	theApp.dbExportInfo.udb[nIndex].svrDisconnect();
	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

bool DBSaveTerminalStatus(long tid, long newStatus)
{
	bool bResult = true;

	BYTE	retVal;
	CString strQ;
	long	oldStatus = 0;
	long	dwLen;

	strQ.Format("where L_ID = %d", tid);
	retVal = theApp.udbMain.dbRecordRead("tTerminal", 1, strQ, 
		"L_Status", COL_LONG, &oldStatus, sizeof(LONG), &dwLen);
	if(retVal == RSP_OK)
	{
		if(oldStatus != newStatus)
		{
			retVal = theApp.udbMain.dbRecordUpdate("tTerminal", 1, strQ, 
						"L_Status", COL_LONG, &newStatus, sizeof(LONG));
			if(retVal != RSP_OK)
			{
				message_output(theApp.udbMain.ErrorString("[U:tTerminal] Fail to update terminal status.!!!"));
				bResult = false;
			}
		}
	}
	else
	{
		message_output(theApp.udbMain.ErrorString("[R:tTerminal] Fail to get terminal status.!!!"));
		bResult = false;
	}
	return bResult;
}

bool DBInsertConnectSystem()
{
	bool bResult = true;

	if(!strcmp(theApp.systemAddr, "127.0.0.1")) return true; // 네트워크 단절 상태임(Unplug 상태)

	BYTE retVal;
	CString strQ;
	char sysName[129]={0,};
	long dwLen;
	strQ.Format("where C_SystemAddr = '%s'", theApp.systemAddr);
	retVal = theApp.udbMain.dbRecordRead("tConnectServer", 1, strQ,
				"C_SystemName", COL_VCHAR, sysName, sizeof(sysName), &dwLen);
	if(retVal == RSP_OK)
	{
		if(strcmp(sysName, theApp.systemName)) // 시스템 이름 다르면 이름 변경
		{
			retVal = theApp.udbMain.dbRecordUpdate("tConnectServer", 1, strQ,
						"C_SystemName", COL_VCHAR, theApp.systemName, strlen(theApp.systemName));
			if(retVal != RSP_OK)
			{
				message_output(theApp.udbMain.ErrorString("[U:tConnectServer] Fail to update ConnectServer.!!!"), theApp.systemAddr);
				bResult = false;
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		retVal = theApp.udbMain.dbRecordWrite("tConnectServer", 2,
					"C_SystemAddr", COL_VCHAR, theApp.systemAddr, strlen(theApp.systemAddr),
					"C_SystemName", COL_VCHAR, theApp.systemName, strlen(theApp.systemName));
		if(retVal != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbMain.ErrorString("[W:tConnectServer] Fail to write ConnectServer.!!!"), theApp.systemAddr);
		}
	}
	else
	{
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[R:tConnectServer] Fail to read ConnectServer.!!!"), theApp.systemAddr);
	}

	return bResult;
}

bool DBDeleteConnectSystem()
{
	bool bResult = true;
	BYTE retVal;
	CString strQ;
	strQ.Format("where C_SystemAddr = '%s'", theApp.systemAddr);
	retVal = theApp.udbMain.dbRecordDelete("tConnectServer", strQ);
	if(retVal != RSP_OK)
	{
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[D:tConnectServer] Fail to delete ConnectServer.!!!"), theApp.systemAddr);
	}

	return bResult;
}

bool InsertSynchInfo(long jobClass, long jobProc, long uid, LPCSTR name, LPCSTR unique, LPCSTR cardnum, LPCSTR updt, long result, LPCSTR remark)
{
	bool bResult = true;

	BYTE retVal;
	char eventTime[16];
	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(eventTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);

	retVal = theApp.udbSynch.dbRecordWrite("tSynchUser", 10, 
		"C_EventTime", COL_CHAR, eventTime, strlen(eventTime),
		"L_JobClass", COL_LONG, &jobClass, sizeof(LONG),
		"L_JobProc", COL_LONG, &jobProc, sizeof(LONG),
		"L_UID", COL_LONG, &uid, sizeof(LONG),
		"C_Name", COL_VCHAR, name, strlen(name),
		"C_Unique", COL_VCHAR, unique, strlen(unique),
		"C_CardNum", COL_VCHAR, cardnum, strlen(cardnum),
		"C_UpdateTime", COL_CHAR, updt, strlen(updt),
		"L_Result", COL_LONG, &result, sizeof(LONG),
		"C_Remark", COL_VCHAR, remark, strlen(remark));
	if(retVal != RSP_OK)
	{
		bResult = false;
		message_output("[W:tSynchUser] Fail to write Synch User.!!!", uid);
	}
	return bResult;
}


//2015-12-10	황덕하
BOOL CheckDatabaseConnection_Worker()
{
	if(!theApp.udbWorker.fConnSvr) return FALSE;
	if(!theApp.udbWorker.fStateDB) return FALSE;
	
	BYTE retVal = theApp.udbWorker.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbWorker.fStateDB = false; // 장애상태
		message_output(theApp.udbWorker.ErrorString("[UNIS_Worker] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBCheckOdbcEntry_Worker()
{
	BYTE retVal;
	
	retVal = theApp.udbWorker.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(retVal != RSP_OK)
	{
		message_output("[UNIS_Worker] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbWorker.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		retVal = theApp.udbWorker.dbSetEntry(theApp.dbMainInfo.OdbcName, DB_ACCESS, "", "unis.mdb");
		if(retVal == RSP_OK)
		{
			message_output("[UNIS_Worker] Set ODBC Entry.!!!! [MS-ACCESS]");
		}
		else
		{
			message_output("[UNIS_Worker] Fail to set ODBC Entry.!!!!");
		}
	}
	
	theApp.udbWorker.svrDisconnect();
	
	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}


BOOL DBConnect_Worker()
{
	CString strOut;
	
	if(theApp.udbWorker.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if(DBCheckOdbcEntry_Worker() == FALSE) return FALSE;
	}
	
	BOOL	bResult = TRUE;
	DWORD	retVal;
	
	if(theApp.m_bDebugMessage) message_output("[UNIS_Worker] DBConnect Try...");
	// Create database object
	retVal = theApp.udbWorker.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbWorker.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[UNIS_Worker] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Worker] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Worker] svrConnect Failed(IP:%s, Port:%d)", g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort);
		message_output(strOut);
	}
	
	if(bResult == FALSE)
	{
		DBDisconnect_Worker(); // 모든 DB 연결 해제
		if(theApp.m_bDebugMessage) message_output("[UNIS_Worker] DBConnect Fail...");
	}
	
	return bResult;
}

void DBDisconnect_Worker()
{
	theApp.udbWorker.dbDisconnect();
	theApp.udbWorker.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UNIS_Worker] DBDisConnect....");
}

BOOL DBReconnect_Worker()
{
	DBDisconnect_Worker();
	
	message_output("[UNIS_Worker] Reconnecting...");
	BOOL retVal = DBConnect_Worker();
	return retVal;
}

#include "stdafx.h"
#include APP_HEADER_FILE

#include "../Common/UCMultiLang/UCMultiLangDef.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "DBFunc.h"
#include "globalFunc.h"
#include <ODBCINST.h>

extern System_Config sc;
extern BOOL g_bMealDll;

void message_logging(char *date, char *time, long gid, long uid, char *name, char *idno, short grpid, char *user, char *mode, char *type, char *result);

bool DBChangeDatabaseLayout() // DB 연결 직후 작업처리(DB 레이아웃 수정, 기본코드 랭귀지 처리 등)
{
	// 레이아웃 변경시 하단부에 작업하세요(하단에서 Create하는경우 상단에서 Alter하면 에러발생함)
	
	bool bResult = true;
	CString	str;
	BYTE retVal;

	// DB Layout 수정
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_AuthData int");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_AuthData = 0");
	}
	// 각 인덱스별 의미 :  0 (접속허용), 1 (출입문 제어), ...
	// value : '1' (허용, 사용), '0' (불가, 사용안함)
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add C_WebOpen varchar(30)");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tConfig SET C_WebOpen = '00'");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add C_MobileOpen varchar(30)");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tConfig SET C_MobileOpen = '00'");
	}
	//retVal = theApp.udb.dbExecuteQuery("alter table tUser add C_RemotePW varchar(30)");
	retVal = theApp.udb.dbExecuteQuery("alter table tUser add C_RemotePW varchar(64)"); // Seed 암호화 적용을 위한 사이즈 조절
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tUser SET C_RemotePW = C_Password ");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tUser add L_WrongCount int");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tUser SET L_WrongCount = 0 ");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tUser add L_LogonLocked int");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tUser SET L_LogonLocked = 0 ");
	}
	theApp.udb.dbExecuteQuery("alter table tUser add C_LogonDateTime char(14)");
	theApp.udb.dbExecuteQuery("alter table tUser add C_UdatePassword char(14)");
	retVal = theApp.udb.dbExecuteQuery("alter table tUser add C_MustChgPwd char(1)");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tUser SET C_MustChgPwd = 'N' ");
	}

	retVal = theApp.udb.dbExecuteQuery("create table tPWConfig (L_LengthMin int \
								, L_LengthMax int \
								, L_DayLimit int \
								, C_NotAllowOldPW char(1) \
								, L_WrongLimit int \
								, C_NotAllowDupChar char(1) \
								, C_FirstChgPW char(1) \
								, C_UpperLowerSame char(1) \
								, C_NotAllowSameID char(1) \
								, C_CreateOpt char(1) \
								, C_OptUpper char(1) \
								, C_OptLower char(1) \
								, C_OptNumeric char(1) \
								, C_OptSymbol char(1) \
								, L_InitValue int \
								, C_InitPwd varchar(30) ) ");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("INSERT INTO tPWConfig (L_LengthMin \
								, L_LengthMax \
								, L_DayLimit \
								, C_NotAllowOldPW \
								, L_WrongLimit \
								, C_NotAllowDupChar \
								, C_FirstChgPW \
								, C_UpperLowerSame \
								, C_NotAllowSameID \
								, C_CreateOpt \
								, C_OptUpper \
								, C_OptLower \
								, C_OptNumeric \
								, C_OptSymbol \
								, L_InitValue \
								, C_InitPwd )  values ( \
								  0 \
								, 30 \
								, 0 \
								, 'N' \
								, 0 \
								, 'N' \
								, 'N' \
								, 'N' \
								, 'N' \
								, 'N' \
								, 'N' \
								, 'N' \
								, 'N' \
								, 'N' \
								, 0 \
								, '1234')");
	}

	theApp.udb.dbExecuteQuery("create table tPasswdHistory (L_UID int, \
								C_OldRemotePW varchar(30), \
								C_NewRemotePW varchar(30), \
								C_Action char(1), \
								L_AdminID int, \
								C_UDateTime char(14) ) ");

	theApp.udb.dbExecuteQuery("create table tLogonHistory (C_DateTime char(14), \
								C_AccessType char(3), \
								L_UID int, \
								C_IP varchar(15), \
								C_LogonSuccess char(1) ) ");

	// Log 보존 기일 설정 추가
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_AccessLogDays int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_AccessLogDays = 0 ");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_EventLogDays int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_EventLogDays = 0 ");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_CmdDownDays int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_CmdDownDays = 0 ");
	}

	// E-Mail 설정 필드 추가
	retVal = theApp.udb.dbExecuteQuery("create table tMailConfig (L_MailFlag int, C_MailServer varchar(125), L_MailPort int, C_MailID varchar(127), C_MailPWD varchar(127), C_MailSender varchar(127), C_MailFROM varchar(127), \
C_MailTO varchar(255), C_MailCC varchar(255), C_MailBCC varchar(255), C_MailAttach varchar(255), L_Disconnect int, L_CoverOpen int, L_DoorPick int, L_NotClose int, L_LockError int, L_Emergency int, L_External int)");
	if(retVal == RSP_OK) // 신규 생성 ==> 초기값 넣기
	{
		retVal = theApp.udb.dbExecuteQuery("Insert into tMailConfig values (0, '', 25, '', '', '', '', '', '', '', '', 0, 0, 0, 0, 0, 0, 0)");
	}

	retVal = theApp.udb.dbExecuteQuery("alter table tMailConfig add L_Blacklist int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tMailConfig SET L_Blacklist = 0 ");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tMailConfig add L_CounterError int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tMailConfig SET L_CounterError = 0 ");
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tMailConfig add L_TailGateError int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tMailConfig SET L_TailGateError = 0 ");
	}
	// 인증기록에 외부 장비 필더 추가(UNIS만 적용, UNIS_Temp는 서버에서 적용)
	retVal = theApp.udb.dbExecuteQuery("alter table tEnter add L_Device int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("Update tEnter set L_Device = 0");
	}

	// 출입 그룹 변경 스케쥴 관련
	retVal = theApp.udb.dbExecuteQuery("create table tAccessShiftSchedule (C_AccessGroup char(4) NOT NULL, C_BasicDate char(8), L_SpinDays int, C_ShiftCode varchar(120))");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("alter table tAccessShiftSchedule ADD CONSTRAINT PK_tAccessShiftSchedule PRIMARY KEY (C_AccessGroup)");
	}

	// 블랙리스트 관련 권한 추가
	retVal = theApp.udb.dbExecuteQuery("alter table cAuthority add L_ChgBlacklist int");
	retVal = theApp.udb.dbExecuteQuery("alter table cAuthority add L_RelBlacklist int");
	retVal = theApp.udb.dbExecuteQuery("alter table cAuthority add L_ModBlacklist int");
	retVal = theApp.udb.dbExecuteQuery("alter table cAuthority add L_DelBlacklist int");

	// 로그 Property
	retVal = theApp.udb.dbExecuteQuery("alter table tEnter add C_Property varchar(8) NULL");
	
	retVal = theApp.udb.dbExecuteQuery("alter table cAuthority add L_Customized int NULL");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("update cAuthority set L_Customized = 0");
	}

/*******************************************************************************************************/	
	// tConfig 블랙 리스트 플래그 추가(0:블랙리스트 관리안함, 1:블랙리스트 별도 관리함)
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_Blacklist int NULL");
	retVal = theApp.udb.dbExecuteQuery("update tUser set L_Blacklist = 0 where L_Blacklist is null"); // 미적용 사용자 모두 0으로 셋팅

	str = theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE);
	retVal = theApp.udb.dbRecordUpdate("cOffice", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	retVal = theApp.udb.dbRecordUpdate("cPost", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	retVal = theApp.udb.dbRecordUpdate("cStaff", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	retVal = theApp.udb.dbRecordUpdate("cAccessGroup", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("cAccessArea", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("cPassback", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("tMealType", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("cTimezone", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("cHoliday", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("tWorkType", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("wWorkShift", 1, "where c_code = '**'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	retVal = theApp.udb.dbRecordUpdate("tMoney", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());	
	
	// 관리권한 초기값 이름 변경
	str = theApp.multiLang->GetTextItem(TDS_ADMIN_LEVEL0);
	retVal = theApp.udb.dbRecordUpdate("cAuthority", 1, "where c_code = '****'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	str = theApp.multiLang->GetTextItem(TDS_ADMIN_LEVEL1);
	retVal = theApp.udb.dbRecordUpdate("cAuthority", 1, "where c_code = '1000'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	str = theApp.multiLang->GetTextItem(TDS_ADMIN_LEVEL2);
	retVal = theApp.udb.dbRecordUpdate("cAuthority", 1, "where c_code = '2000'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	str = theApp.multiLang->GetTextItem(TDS_ADMIN_LEVEL3);
	retVal = theApp.udb.dbRecordUpdate("cAuthority", 1, "where c_code = '3000'",
			"C_Name", COL_VCHAR, str, str.GetLength());
	str = theApp.multiLang->GetTextItem(TDS_ADMIN_LEVEL4);
	retVal = theApp.udb.dbRecordUpdate("cAuthority", 1, "where c_code = '4000'",
			"C_Name", COL_VCHAR, str, str.GetLength());

	retVal = theApp.udb.dbExecuteQuery("alter table tTerminal add L_Status int NULL");
	if(retVal == RSP_OK) retVal = theApp.udb.dbExecuteQuery("UPDATE tTerminal SET L_Status = 0 ");

	retVal = theApp.udb.dbExecuteQuery("alter table tConfig ADD C_JpegPath varchar(255)");
	retVal = theApp.udb.dbExecuteQuery("alter table tUser ADD L_ExceptPassback int");
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tUser SET L_ExceptPassback = 0"); // 기존 사용자는 패스백 적용
	}

	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_FillFingerEmploye int NULL"); // 최대 등록 지문 갯수 입력 채움(*사원용)
	if(retVal == RSP_OK) retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_FillFingerEmploye = 0 "); // 기본 안채움
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_DownFpNum int NULL"); // 단말기로 다운로드하는 지문 최대 갯수(1~10)
	if(retVal == RSP_OK) retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_DownFpNum = 10 "); // 기본 10(등록갯수와 비교하여 작은만큼만 전송함)

	retVal = theApp.udb.dbExecuteQuery("alter table cAuthority add L_SetShutdown int NULL"); // 단말기 폐쇄 권한
	if(retVal == RSP_OK) retVal = theApp.udb.dbExecuteQuery("UPDATE cAuthority SET L_SetShutdown = 0 "); // 기본 권한 없음

	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_CryptoPWD int"); // 로그온 비밀번호 암호화 종류(0:미사용, 1:SHA256사용)
#ifdef _CRYPTO
	retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_CryptoPWD = 1");
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add P_MasterPwd varchar(64)"); // 마스터 비밀번호 Hash 값 저장
	if (retVal == RSP_OK)  // 비밀번호 초기값
	{
		retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET P_MasterPwd = '6B86B273FF34FCE19D6B804EFF5A3F5747ADA4EAA22F1D49C01E52DDB7875B4B'");
		
/*
		retVal = theApp.udb.dbExecuteQuery("alter table tUser drop column C_Name");
		retVal = theApp.udb.dbExecuteQuery("alter table tUser add C_Name varchar(128)");
		retVal = theApp.udb.dbExecuteQuery("alter table tUser drop column C_Unique");
		retVal = theApp.udb.dbExecuteQuery("alter table tUser add C_Unique varchar(128)");

		retVal = theApp.udb.dbExecuteQuery("alter table tEnter drop column C_Name");
		retVal = theApp.udb.dbExecuteQuery("alter table tEnter add C_Name varchar(128)");
		retVal = theApp.udb.dbExecuteQuery("alter table tEnter drop column C_Unique");
		retVal = theApp.udb.dbExecuteQuery("alter table tEnter add C_Unique varchar(128)");
*/
	}
	retVal = theApp.udb.dbExecuteQuery("alter table tUser add P_RemotePW varchar(64)"); // 로그온 비밀번호 Hash 값 저장
	retVal = theApp.udb.dbExecuteQuery("alter table tPasswdHistory add P_OldRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
	retVal = theApp.udb.dbExecuteQuery("alter table tPasswdHistory add P_NewRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
#else
	retVal = theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_CryptoPWD = 0");
#endif

	// 단말기 속성추가(설치유형)
	retVal = theApp.udb.dbExecuteQuery("alter table tTerminal add L_InstallType int");
	if(retVal == RSP_OK) retVal = theApp.udb.dbExecuteQuery("UPDATE tTerminal SET L_InstallType = 0"); // 기본 고정식으로

	// 단말기 다운로드 손가락 순위 지정
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add C_FingerOrder char(10)");
	if(retVal == RSP_OK)
	{
		str.Format("UPDATE tConfig SET C_FingerOrder = '%s'", DEF_FINGER_ORDER);
		retVal = theApp.udb.dbExecuteQuery(str);
	}

	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_BlockingTime int");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_BlockingTime = 0");
	}

	// 관리자 권한 제한유무(기본:제한없음) by kks
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_AdminRestrict int");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_AdminRestrict = 0");
	}

	// Admin Restrict 테이블 생성 by kks
	retVal = theApp.udb.dbExecuteQuery("create table iAdminRestrict (L_UID int, C_AccessGroup char(4) NOT NULL)");

	// 출입그룹 미지정자(기본값) 출입 제한 시킴 옵션 추가 ==> kks
	retVal = theApp.udb.dbExecuteQuery("alter table tConfig add L_DefaultNotAccess int");
	if (retVal == RSP_OK)
	{
		theApp.udb.dbExecuteQuery("UPDATE tConfig SET L_DefaultNotAccess = 0");
	}

	// 필수 입력 항목 지정 테이블 추가 ==> kks
	retVal = theApp.udb.dbExecuteQuery("create table iNecessityField (L_Type int, L_Index int)");

	return bResult;
}

bool CreateAllCodeNameList()
{
	// 관리자 관리권한 제한 적용
	if(!CreateRestrictAccessGroupList(sc.listAccess)) return false;
	if(!CreateCodeNameList(sc.listOffice, "cOffice")) return false;
	if(!CreateCodeNameList(sc.listPost, "cPost")) return false;
	if(!CreateCodeNameList(sc.listStaff, "cStaff")) return false;
	if(!CreateCodeNameList(sc.listHoliday, "cHoliday")) return false;
	if(!CreateCodeNameList(sc.listAuthority, "cAuthority")) return false;
	if(!CreateCodeNameList(sc.listMeal, "tMealType")) return false;
	if(sc.bUnisWork)
	{
		if(!CreateCodeNameList(sc.listShift, "wWorkShift", CNTYPE_SHIFT)) return false;
		if(!CreateCodeNameList(sc.listWork, "tWorkType", CNTYPE_WORK)) return false;
		if(!CreateCodeNameList(sc.listMoney, "tMoney", CNTYPE_MONEY)) return false;
	}
	else
	{
		if(!CreateCodeNameList(sc.listWork, "tWorkType")) return false;
		if(!CreateCodeNameList(sc.listMoney, "tMoney")) return false;
	}

	// 요일 정보 셋팅
	sc.yoil[0] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK0);
	sc.yoil[1] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK1);
	sc.yoil[2] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK2);
	sc.yoil[3] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK3);
	sc.yoil[4] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK4);
	sc.yoil[5] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK5);
	sc.yoil[6] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK6);
	
	return true;
}

void RemoveAllCodeNameList()
{
	RemoveCodeNameList(sc.listAccess);
	RemoveCodeNameList(sc.listOffice);
	RemoveCodeNameList(sc.listPost);
	RemoveCodeNameList(sc.listStaff);
	RemoveCodeNameList(sc.listHoliday);
	RemoveCodeNameList(sc.listAuthority);
	RemoveCodeNameList(sc.listShift);
	RemoveCodeNameList(sc.listWork);
	RemoveCodeNameList(sc.listMeal);
	RemoveCodeNameList(sc.listMoney);
}

void RemoveCodeNameList(CPtrList& destList)
{
	stCodeName	*pCN;
	while(!destList.IsEmpty())
	{
		pCN = (stCodeName*)destList.RemoveTail();
		if(pCN != NULL)
		{
			if(pCN->pInfo != NULL) free(pCN->pInfo);
			free(pCN);
		}
	}
}

bool CreateCodeNameList(CPtrList& destList, LPCSTR tName, BYTE cnType)
{
	// 코드/이름 을 리스트에 저장하여 필요시 그때그때 사용하자(스피도를 높이기 위해)
	// 매번 추가,수정,삭제시 그때그때 변경하여 최종 리스트 항시 보관하자

	// 생성전에는 항상 모든 기록 삭제후 저장함 ===> kks
	RemoveCodeNameList(destList);

	bool bResult = true;
	BYTE	retVal;
	char	d_code[MAX_CODE_SIZE+1];	long l_code;
	char	d_name[SIZE_NAME+1];		long l_name;
	stCodeName	*pCN;
	long	len;
	long	l_size = 4;

	if(cnType == CNTYPE_SHIFT)
	{
		stShiftData	sd;
		retVal = theApp.udb.dbFetchRead(tName, 83, "order by C_Code",
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size, &len,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size, &len,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size, &len,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size, &len,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size, &len,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size, &len,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size, &len,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size, &len,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size, &len,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size, &len,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size, &len,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size, &len,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size, &len,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size, &len,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size, &len,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size, &len,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size, &len,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size, &len,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size, &len,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size, &len,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size, &len,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size, &len,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size, &len,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size, &len,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size, &len,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size, &len,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size, &len,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size, &len,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size, &len,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size, &len,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size, &len,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size, &len,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size, &len,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size, &len,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size, &len,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size, &len,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size, &len,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size, &len,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size, &len,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size, &len,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size, &len,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size, &len,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size, &len,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size, &len,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size, &len,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size, &len,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size, &len,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size, &len,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size, &len,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size, &len,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size, &len,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size, &len,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size, &len,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size, &len,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size, &len,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size, &len,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size, &len,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size, &len,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size, &len,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size, &len,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size, &len,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size, &len,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size, &len,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size, &len,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size, &len,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size, &len,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size, &len,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size, &len,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size, &len,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size, &len,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size, &len,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size, &len,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size, &len,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size, &len,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size, &len,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size, &len,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size, &len,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size, &len,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size, &len,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size, &len,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size, &len);

		while(retVal == RSP_OK)
		{
			memset(&sd, 0x00, sizeof stShiftData);
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = (stShiftData*)malloc(sizeof stShiftData);
				memcpy(pCN->pInfo, &sd, sizeof stShiftData);
				destList.AddTail(pCN);
			}
		}
	}
	else if(cnType == CNTYPE_WORK)
	{
		stWorkData	wd;
		retVal = theApp.udb.dbFetchRead(tName, 97, "order by C_Code",
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"C_BasicDay", COL_CHAR, wd.BasicDay, sizeof wd.BasicDay, &len,
				"L_SpinCount", COL_LONG, &wd.SpinCount, l_size, &len,
				"C_ShiftCode", COL_VCHAR, wd.ShiftCode, sizeof wd.ShiftCode, &len,
				"C_HoliCode", COL_CHAR, wd.HoliCode, sizeof wd.HoliCode, &len,
				"C_HoliShift", COL_CHAR, wd.HoliShift, sizeof wd.HoliShift, &len,
				"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size, &len,
				"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size, &len,
				"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size, &len,
				"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size, &len,
				"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size, &len,
				"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size, &len,
				"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size, &len,
				"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size, &len,
				"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size, &len,
				"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size, &len,
				"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size, &len,
				"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size, &len,
				"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size, &len,
				"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size, &len,
				"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size, &len,
				"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size, &len,
				"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size, &len,
				"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size, &len,
				"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size, &len,
				"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size, &len,
				"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size, &len,
				"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size, &len,
				"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size, &len,
				"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size, &len,
				"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size, &len,
				"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size, &len,
				"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size, &len,
				"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size, &len,
				"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size, &len,
				"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size, &len,
				"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size, &len,
				"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size, &len,
				"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size, &len,
				"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size, &len,
				"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size, &len,
				"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size, &len,
				"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size, &len,
				"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size, &len,
				"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size, &len,
				"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size, &len,
				"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size, &len,
				"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size, &len,
				"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size, &len,
				"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size, &len,
				"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size, &len,
				"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size, &len,
				"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size, &len,
				"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size, &len,
				"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size, &len,
				"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size, &len,
				"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size, &len,
				"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size, &len,
				"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size, &len,
				"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size, &len,
				"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size, &len,
				"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size, &len,
				"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size, &len,
				"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size, &len,
				"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size, &len,
				"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size, &len,
				"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size, &len,
				"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size, &len,
				"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size, &len,
				"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size, &len,
				"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size, &len,
				"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size, &len,
				"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size, &len,
				"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size, &len,
				"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size, &len,
				"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size, &len,
				"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size, &len,
				"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size, &len,
				"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size, &len,
				"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size, &len,
				"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size, &len,
				"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size, &len,
				"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size, &len,
				"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size, &len,
				"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size, &len,
				"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size, &len,
				"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size, &len,
				"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size, &len,
				"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size, &len,
				"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size, &len,
				"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size, &len,
				"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size, &len,
				"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size, &len,
				"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size, &len,
				"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size, &len,
				"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size, &len);
		while(retVal == RSP_OK)
		{
			memset(&wd, 0x00, sizeof stWorkData);
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = (stWorkData*)malloc(sizeof stWorkData);
				memcpy(pCN->pInfo, &wd, sizeof stWorkData);
				destList.AddTail(pCN);
			}
		}
	}
	else if(cnType == CNTYPE_MONEY)
	{
		stMoneyInfo		mi;
		retVal = theApp.udb.dbFetchRead(tName, 9, "order by C_Code",
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"L_PayUnit", COL_LONG, &mi.payunit, l_size, &len,
				"D_WT1Money", COL_DOUBLE, &mi.wt1, sizeof(double), &len,
				"D_WT2Money", COL_DOUBLE, &mi.wt2, sizeof(double), &len,
				"D_WT3Money", COL_DOUBLE, &mi.wt3, sizeof(double), &len,
				"D_WT4Money", COL_DOUBLE, &mi.wt4, sizeof(double), &len,
				"D_WT5Money", COL_DOUBLE, &mi.wt5, sizeof(double), &len,
				"D_WT6Money", COL_DOUBLE, &mi.wt6, sizeof(double), &len);
		while(retVal == RSP_OK)
		{
			memset(&mi, 0x00, sizeof stMoneyInfo);
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = (stMoneyInfo*)malloc(sizeof stMoneyInfo);
				memcpy(pCN->pInfo, &mi, sizeof stMoneyInfo);
				destList.AddTail(pCN);
			}
		}
	}
	else // 기본적인 Code Name 얻기
	{
		retVal = theApp.udb.dbFetchRead(tName, 2, "order by C_Code",
						"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = NULL;
				destList.AddTail(pCN);
			}
		}
	}

	if(retVal == RSP_ERROR)
	{
		CString	str;
		str.Format("[FR:%s] Fail to get Code Name List.!!!", tName);
		theApp.udb.ErrorMessage(str);
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	return bResult;
}

bool CreateRestrictAccessGroupList(CPtrList& lstAccess)
{
	// 기존 Access Group List 삭제 후 재 생성함
	RemoveCodeNameList(lstAccess); 

	bool bResult = true;
	BYTE retVal;
	CString strQ;
	stCodeName* pCN;
	char	d_code[MAX_CODE_SIZE+1];	long l_code;
	char	d_name[SIZE_NAME+1];		long l_name;

	// 마스타의 경우 전체 출입그룹 리스트 || Admin Restrict 미적용시 ==> 전체 Access Group 리스트 사용
	if(sc.logon.uid == 0 || sc.adminRestrict == 0) 
	{
		retVal = theApp.udb.dbFetchRead("cAccessGroup", 2, "order by C_Code",
						"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = NULL;
				lstAccess.AddTail(pCN);
			}
		}
	}
	else // Admin Restrict 적용시 ==> 허가된 Access Group만 리스트 생성
	{
		// 기본 항목(**** : 미지정) 무조건 추가
		pCN = (stCodeName*)malloc(sizeof stCodeName);
		strcpy(pCN->code, NONE_DEFINED);
		strcpy(pCN->name, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
		pCN->pInfo = NULL;
		lstAccess.AddTail(pCN);

		// 사용가능한 Acccess Group 리스트 생성함
		strQ.Format("where iAdminRestrict.C_AccessGroup = cAccessGroup.C_Code and iAdminRestrict.l_uid = %d order by iAdminRestrict.C_AccessGroup", sc.logon.uid);
		retVal = theApp.udb.dbFetchRead("iAdminRestrict, cAccessGroup", 2, strQ,
						"iAdminRestrict.C_AccessGroup", COL_CHAR, d_code, sizeof d_code, &l_code,
						"cAccessGroup.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = NULL;
				lstAccess.AddTail(pCN);
			}
		}
	}

	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iAdminRestrict] Fail to get Code Name List.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	return bResult;
}

CString	GetWorkTimeName(long wt)
{
	CString str;
	if(wt == 1) str = theApp.multiLang->GetTextItem(TDC_WT1TIME);
	else if(wt == 2) str = theApp.multiLang->GetTextItem(TDC_WT2TIME);
	else if(wt == 3) str = theApp.multiLang->GetTextItem(TDC_WT3TIME);
	else if(wt == 4) str = theApp.multiLang->GetTextItem(TDC_WT4TIME);
	else if(wt == 5) str = theApp.multiLang->GetTextItem(TDC_WT5TIME);
	else if(wt == 6) str = theApp.multiLang->GetTextItem(TDC_WT6TIME);
	else str = theApp.multiLang->GetTextItem(TDC_WT0TIME);
	return str;
}

bool DBDeleteTerminal(long id)
{
	bool bResult = true;
	BYTE retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	CString strQ;
	strQ.Format("where L_ID = %d", id);
	retVal = theApp.udb.dbRecordDelete("tTerminal", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tTerminal] Fail to Delete Terminal");
		bResult = false;
	}
	// 이미지 형상화 테이블 삭제
	strQ.Format("where L_TID = %d", id);
	retVal = theApp.udb.dbRecordDelete("iMapTerminal", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iMapTerminal] Fail to Delete Terminal");
		bResult = false;
	}
	
	
	if(bResult)
	{
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_TERMINAL, JOB_PROC_DELETE, Val2Str(id, sc.tidCipher));
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		BroadcastClientModify(JOB_CLASS_TERMINAL, JOB_PROC_DELETE, id, 0, 0);
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	
	return bResult;
}

bool DBDeleteEmploye(long id)
{
	// 단말기 사용자 삭제
	if(!DBAddCommandDeleteUser(id)) return false;

	bool bResult = true;
	BYTE retVal;
	CString strQ;

	long	blacklist = 0;
	long	dwLen;
	// 블랙리스트인지 아닌지 체크
	strQ.Format("where L_ID = %d", id);
	retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
		"L_Blacklist", COL_LONG, &blacklist, sizeof(blacklist), &dwLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:tUser] Fail to get blaclist value for Delete Employe.!!!");
		return false;
	}

	retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	
	strQ.Format("where L_ID = %d", id);
	retVal = theApp.udb.dbRecordDelete("tUser", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tUser] Fail to Delete Employe");
		bResult = false;
	}

	strQ.Format("where L_UID = %d", id);
	retVal = theApp.udb.dbRecordDelete("tEmploye", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:tEmploye] Fail to Delete Employe");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserFinger", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserFinger] Fail to Delete Employe");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserFace", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserFace] Fail to Delete Employe");
		bResult = false;
	}	

	retVal = theApp.udb.dbRecordDelete("iUserCard", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserCard] Fail to Delete Employe");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserPicture", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserPicture] Fail to Delete Employe");
		bResult = false;
	}

	strQ.Format("where L_UID = %d", id);
	retVal = theApp.udb.dbRecordDelete("iTerminalAdmin", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iTerminalAdmin] Fail to Delete Employe");
		bResult = false;
	}

	//mobilekey
	retVal = theApp.udb.dbRecordDelete("iUserMobileKey", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserMobileKey] Fail to Delete Employe");
		bResult = false;
	}


	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		if(blacklist == 0) // 일반 사원
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, Val2Str(id, sc.uidCipher));
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, id, 0, 0);
		}
		else // 블랙리스트
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, Val2Str(id, sc.uidCipher));
			BroadcastClientModify(JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, id, 0, 0);
		}
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	
	return bResult;
}

bool DBDeleteVisitor(long id)
{
	// 단말기 사용자 삭제
	if(!DBAddCommandDeleteUser(id)) return false;

	bool bResult = true;
	BYTE retVal;
	CString strQ;

	long	blacklist = 0;
	long	dwLen;
	// 블랙리스트인지 아닌지 체크
	strQ.Format("where L_ID = %d", id);
	retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
		"L_Blacklist", COL_LONG, &blacklist, sizeof(blacklist), &dwLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:tUser] Fail to get blaclist value for Delete Employe.!!!");
		return false;
	}

	retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	strQ.Format("where L_ID = %d", id);
	retVal = theApp.udb.dbRecordDelete("tUser", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tUser] Fail to Delete Visitor");
		bResult = false;
	}

	strQ.Format("where L_UID = %d", id);
	retVal = theApp.udb.dbRecordDelete("tVisitor", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:tVisitor] Fail to Delete Visitor");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserFinger", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserFinger] Fail to Delete Visitor");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserFace", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserFace] Fail to Delete Visitor");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserCard", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserCard] Fail to Delete Visitor");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iUserPicture", strQ);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserPicture] Fail to Delete Visitor");
		bResult = false;
	}

	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		if(blacklist == 0) //일반 방문객
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_VISITOR, JOB_PROC_DELETE, Val2Str(id, sc.uidCipher));
			BroadcastClientModify(JOB_CLASS_VISITOR, JOB_PROC_DELETE, id, 0, 0);
		}
		else // 블랙리스트
		{
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, Val2Str(id, sc.uidCipher));
			BroadcastClientModify(JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, id, 0, 0);
		}
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	
	return bResult;
}

UINT CreateFingerDataList(LPVOID pParam)
{
	// 유사지문 체크 안할때는 메모리 풀 안만듦 ==> 로딩 시간 단축위해 by kks
	if(sc.initFastSearch == false) return true;  // 유사지문 등록허용 함 ==> FastSearch Engine 사용안함
	//stFingerData	*pFD;
	CString	str;
	long	d_id;							long l_id;
	long	d_iswidechar;					long l_iswidechar;
	BYTE	d_textfir[SIZE_FINGER+1];		long l_textfir;

	UCBioAPI_ClearFastSearchDB(sc.hUCBioAPI);

	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("iUserFinger", 3, "",
					"L_UID", COL_LONG, &d_id, sizeof d_id, &l_id,
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			UCBioAPI_FIR_TEXTENCODE	tFIR;
			tFIR.IsWideChar = d_iswidechar;
			tFIR.TextFIR = (char*)d_textfir;
			UCBioAPI_INPUT_FIR inFIR;
			inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			inFIR.InputFIR.TextFIR = &tFIR;
			
			UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);

#ifdef _MAKE_TEMPLATE

			// 템프릿을 추출하여 저장
			CreateDirectoryWithFullPath("c:\\Template");

			CString strFile;
			// Text FIR을 따로 저장 by kks
			strFile.Format("c:\\Template\\%08d.fir", d_id);
			FILE* fp = fopen(strFile, "wb");
			if(fp)
			{
				fwrite(d_textfir, 1, l_textfir, fp); 
				fclose(fp);
			}

			UCBioAPI_EXPORT_DATA ExportData; memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));

			if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
			else // 기본 UNION Type
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400); 

			int nIndex = 0;
			for(int i =0; i < ExportData.FingerNum; i ++)
			{
				strFile.Format("c:\\Template\\%08d_%d_0.min", d_id, nIndex);
				FILE* fp = fopen(strFile, "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[0].Data, 1, ExportData.FingerInfo[i].TemplateInfo[0].Length,fp); 
					fclose(fp);
				}
				strFile.Format("c:\\Template\\%08d_%d_1.min", d_id, nIndex);
				fp = fopen(strFile, "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[1].Data, 1, ExportData.FingerInfo[i].TemplateInfo[1].Length,fp); 
					fclose(fp);
				}
				nIndex ++;
			}
			UCBioAPI_FreeExportData(&ExportData);

#endif // _MAKE_TEMPLATE

			/*
			pFD = (stFingerData*)malloc(sizeof stFingerData);
			pFD->uid = d_id;
			pFD->iswidechar = d_iswidechar;
			if(l_textfir > 0)
			{
				pFD->p_textfir = (BYTE*)malloc(l_textfir);
				memcpy(pFD->p_textfir, d_textfir, l_textfir);
			}
			else pFD->p_textfir = NULL;
			pFD->l_textfir = l_textfir;
			sc.listFinger.AddTail(pFD);
			*/
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iUserFinger] Fail to get Finger Data.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();

	AfxEndThread(0, TRUE);
	return 0;
}

void RemoveFingerDataList()
{
	UCBioAPI_RETURN err = UCBioAPI_ClearFastSearchDB(sc.hUCBioAPI);
	/*
	stFingerData	*pFD;
	while(sc.listFinger.GetCount())
	{
		pFD = (stFingerData*)sc.listFinger.GetTail();
		if(pFD->p_textfir) free(pFD->p_textfir);
		free(pFD);
		sc.listFinger.RemoveTail();
	}
	*/
}

void DeleteFpDataFromFastSearchDB(long UserID)
{
	UCBioAPI_RETURN err = UCBioAPI_RemoveUserFromFastSearchDB(sc.hUCBioAPI, UserID);
	/*
	stFingerData *pFD = NULL;
	POSITION	pos;
	for(pos=sc.listFinger.GetHeadPosition(); pos != NULL; )
	{
		pFD = (stFingerData*)sc.listFinger.GetAt(pos);
		if(pFD->uid == uid) break;
		sc.listFinger.GetNext(pos);
	}
	if(pos == NULL) return;  // None List Data
	if(pFD->p_textfir) free(pFD->p_textfir);
	free(pFD);
	sc.listFinger.RemoveAt(pos);
	*/
}

bool DBUpdateAdminAllGateRecord(int aid, BYTE mode)
{
	if(sc.autodown) return true;

	return true;
}

bool DBAddCommandDeleteUser(int uId, int nUser)
{
	if(sc.autodown) return true;

	return true;
}

bool DBAddCommandInsertGate(int gId, char userctrl, char *passtime, BYTE *admin, int adminLen, int nMod)
{
	return true;
}



bool DBAddCommandDeleteGroup(int grpId)
{
	return true;

}

bool DBAddCommandInsertGroup(int grpId, BYTE *grpGate, long grpGateLen, char *grpPassTime)
{
	return true;
}

bool DBAddCommandInsertAdmin(int uId, short grpId, int gId, char *userctrl, char *passtime)
{
	return true;
}
		
bool DBAddCommandDeleteAdmin(int uId, short grpId, int gId, char *userctrl, char *passtime)
{
	return true;
}

bool DBGetListToGateLogCtrl(HWND hCtrl, char* q, int idEditSize)
{
	return true;
}


bool DBGetErrorLogToListCtrl(HWND hCtrl, char* q)
{
	return true;
}


///////////////////////////////////////////////////////////////////////////
//  sqlQuery실행 결과를 ListCtrl로 Add한다

BYTE DBRecordGetNameWithId(LPCSTR tName, long id, LPSTR nameBuff, long nameSize)
{
	long	len;
	CString	str;
	str.Format("where L_Id = %d", id);
	BYTE retVal = theApp.udb.dbRecordRead(tName, 1, str, "C_Name", COL_VCHAR, nameBuff, nameSize, &len);
	return retVal;
}

BYTE DBRecordGetNameWithUnique(LPCSTR tName, LPSTR UniqueID, LPSTR nameBuff, long nameSize, LPSTR wh)
{
	long	len;
	CString	strQuery, strTemp;

	if(wh == NULL)
	{
		strQuery.Format("where C_Unique = '%s'", UniqueID);
	}
	else
	{
		strQuery = wh;
		strTemp.Format(" and C_Unique = '%s'", UniqueID);
		strQuery += strTemp;
	}

	BYTE retVal = theApp.udb.dbRecordRead(tName, 1, strQuery, "C_Name", COL_VCHAR, nameBuff, nameSize, &len);
	return retVal;
}

///////////////////////////////////////////////////////////////////////////
//  sqlQuery실행 결과를 ListCtrl로 Add한다 : GroupDownDlg
bool DBSaveAuditServerLog(long logonID, long section, long process, LPCSTR target, long detail)
{
	CString	sEventTime;

	COleDateTime dt = COleDateTime::GetCurrentTime();
	sEventTime.Format("%04d%02d%02d%02d%02d%02d", 
		dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());

	BYTE retVal = theApp.udb.dbRecordWrite("tAuditServer", 6,
					"C_EventTime", COL_CHAR, sEventTime.GetBuffer(0), sEventTime.GetLength(),
					"L_LogonID", COL_LONG, &logonID, 4,
					"L_Section", COL_LONG, &section, 4,
					"C_Target", COL_VCHAR, target, strlen(target),
					"L_Process", COL_LONG, &process, 4,
					"L_Detail", COL_LONG, &detail, 4);

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:tAuditServer] Fail to save Audit Log");
		return false;
	}

	return true;
}

bool DBSaveClientLog(long logonID, long logType, long result)
{
	CString	sEventTime;

	COleDateTime dt = COleDateTime::GetCurrentTime();
	sEventTime.Format("%04d%02d%02d%02d%02d%02d", 
		dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());

	BYTE retVal = theApp.udb.dbRecordWrite("tClientLog", 4,
					"C_EventTime", COL_CHAR, sEventTime.GetBuffer(0), sEventTime.GetLength(),
					"L_LogonID", COL_LONG, &logonID, 4,
					"L_Type", COL_LONG, &logType, 4,
					"L_Result", COL_LONG, &result, 4);

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:tClintLog] Fail to save Client Log");
		return false;
	}

	return true;
}


void message_logging(char *date, char *time, long gid, long uid, char *name, char *idno, short grpid, char *user, char *mode, char *type, char *result)
{
	char		sline[1024];
	FILE *		fplog;
	char		path[MAX_PATH+1]={0};

	SYSTEMTIME st;
	GetLocalTime(&st);

	wsprintf(path, ".\\log\\%04d%02d%02d_tid(%d)_upload.txt", st.wYear, st.wMonth, st.wDay, gid);

	if((fplog = fopen( path, "a+b")) == NULL )
	{
		return;
	}

	memset(sline, 0, sizeof(sline) );

	char gFormat[30], uFormat[30];
	char szgid[SIZE_STRID+1], szuid[SIZE_STRID+1];

	sprintf(gFormat, "%%0%dd", sc.tidCipher);
	sprintf(uFormat, "%%0%dd", sc.uidCipher);
	sprintf(szgid, gFormat, gid);
	sprintf(szuid, uFormat, uid);

	wsprintf(sline, "%s,%s,%s,%s,%s,%s,%02d,%s,%s,%s,%s\r\n", date, time, szgid, szuid, name, idno, grpid, user, mode, type, result);

	fwrite(sline, strlen(sline), 1, fplog);
	fclose( fplog );
}

bool DBCheckConnectServer()
{
	bool bResult = true;

	long cntServer = 0;
	long dwLen;

	BYTE retVal = theApp.udb.dbRecordRead("tConnectServer", 1, "",
					"COUNT(*)", COL_LONG, &cntServer, sizeof(LONG), &dwLen);
	if(retVal == RSP_OK)
	{
		if(cntServer > 1) // 여러개의 서버가 UNIS에 연결된 상태임
		{
			CString strMsg;

			strMsg = theApp.multiLang->GetTextItem(TDS_MSG_OVERCONNECT_SERVER);
			strMsg += "\r\n===== Server Info(IPAddress : System Name) =====\r\n";

			CString str;
			char sysAddr[30], sysName[128];
			retVal = theApp.udb.dbFetchRead("tConnectServer", 2, "",
					"C_SystemAddr", COL_VCHAR, sysAddr, sizeof sysAddr, &dwLen,
					"C_SystemName", COL_VCHAR, sysName, sizeof sysName, &dwLen);
			while(retVal == RSP_OK)
			{
				memset(sysAddr, 0x00, sizeof sysAddr);
				memset(sysName, 0x00, sizeof sysName);
				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					str.Format("%s : %s \r\n", sysAddr, sysName);
					strMsg += str;
				}
			}
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[FR:tConnectServer] Fail to read Connected Server.!!!");
				bResult = false;
			}
			theApp.udb.dbFetchEnd();
			AfxMessageBox(strMsg);
			bResult = false;
		}
	}
	else // Error
	{
		theApp.udb.ErrorMessage("[R:tConnectServer] Fail to get Connected Server Count.!!!");
		bResult = false;
	}
	return bResult;
}


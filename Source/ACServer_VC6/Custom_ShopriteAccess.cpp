#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
#include "ClientSocket.h"
#include "User.h"
#include "Util.h"
#include "ConvertString.h"
#include "Custom_ShopriteAccess.h"
#include "AccessCtrl.h"
#include "Terminal.h"
#include "CmdDownThread.h"

#ifdef _SHOPRITE_ACCESS

bool ProcessSynchUserFromCenter(CMainFrame& rMain)
{
	// Synch DB, GUNIS(Export1)이 모두 정상일때만 처리함
	// 자기 센터꺼 처리하고 자신이 직접 로그 삭제함(정상시 로그는 항상 비어 있어야 함)
	if(theApp.udbMain.fStateDB == false) return false;
	if(theApp.udbSynch.fStateDB == false) return false;
	if(theApp.dbExportInfo.udb[0].fStateDB == false) return false;

	bool bResult = true;

	CString strQ;
	strQ.Format("where L_RetryCount < 4 order by C_RegTime, L_CID, L_Index");

	char regTime[15]={0,};
	long cid = -1;
	char centerCode[31]={0,};
	char branchCode[31]={0,};
	long uid=-1;
	long jobClass, jobProc;
	long index = 0;
	long retryCount = 0;
	DWORD	dwLen;

	BYTE retVal = theApp.dbExportInfo.udb[0].dbRecordRead("tChangedUser", 7, strQ,
					"C_RegTime", COL_VCHAR, regTime, sizeof regTime, &dwLen, 
					"L_CID", COL_LONG, &cid, sizeof LONG, &dwLen,
					"L_Index", COL_LONG, &index, sizeof LONG, &dwLen,
					"L_JobClass", COL_LONG, &jobClass, sizeof LONG, &dwLen,
					"L_JobProc", COL_LONG, &jobProc, sizeof LONG, &dwLen,
					"L_UID", COL_LONG, &uid, sizeof LONG, &dwLen,
					"L_RetryCount", COL_LONG, &retryCount, sizeof LONG, &dwLen);
	if(retVal == RSP_OK)
	{
		if(jobClass == JOB_CLASS_EMPLOYE)
		{
			if(jobProc == JOB_PROC_INSERT) // 사용자 추가
			{
				if(!DownloadInsertUserInfo(rMain, uid)) bResult = false;
			}
			else if(jobProc == JOB_PROC_MODIFY) // 사용자 변경
			{
				if(!DownloadModifyUserInfo(rMain, uid)) bResult = false;
			}
			else if(jobProc == JOB_PROC_DELETE) // 사용자 삭제
			{
				if(!DownloadDeleteUserInfo(rMain, uid)) bResult = false;
			}
			else bResult = false; // 로그 남겨 뭐가 에러인지 확인
		}
		else if(jobClass == JOB_CLASS_BLACKLIST)
		{
			if(jobProc == JOB_PROC_INSERT) // 블랙리스트 지정 ==> 블랙리스트 처리 및 모든 단말기에 다운예약
			{
				if(!DownloadInsertBlacklist(rMain, uid)) bResult = false;
			}
			else if(jobProc == JOB_PROC_MODIFY) // 블랙리스트 변경 ==> 정보 수정 및 모든 단말기에 다운예약(2013-06-13 수정됨:이전에 없었음 ==> 에러로 처리)
			{
				if(!DownloadModifyBlacklist(rMain, uid)) bResult = false;
			}
			else if(jobProc == JOB_PROC_DELETE) // 블랙리스트 해제(삭제) ==> 사원정보 삭제 및 모든 단말기에 삭제예약
			{
				if(!DownloadDeleteBlacklist(rMain, uid)) bResult = false;
			}
			else bResult = false; // 로그 남겨 뭐가 에러인지 확인
		}
		else bResult = false; // 로그 남겨 뭐가 에러인지 확인

		retryCount++;
		if(bResult)  // 데이타 삭제
		{
			strQ.Format("Delete from tChangedUser where C_RegTime = '%s' and L_CID = %d and L_Index = %d ", regTime, cid, index);
			retVal = theApp.dbExportInfo.udb[0].dbExecuteQuery(strQ);
			if(retVal != RSP_OK)
			{
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[D:tChangedUser] Fail to delete Changed Info.!!!"));
				bResult = false;
			}
		}
		else // retryCount Update
		{
			strQ.Format("UPDATE tChangedUser SET L_RetryCount = %d where C_RegTime = '%s' and L_CID = %d and L_Index = %d", retryCount, regTime, cid, index);
			retVal = theApp.dbExportInfo.udb[0].dbExecuteQuery(strQ);
			if(retVal != RSP_OK)
			{
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[U:tChangedUser] Fail to update Retry Count.!!!"));
				bResult = false;
			}
		}
	}
	else if(retVal == RSP_ERROR)
	{
		bResult = false;
		message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:tChangedUser] Fail to get Changed Info.!!!"));
	}
	return bResult;
}


bool DownloadInsertUserInfo(CMainFrame& rMain, long uid)
{
	BYTE modUserInfo = SynchUserInfoFromCenter(rMain, uid);
	if(modUserInfo == 0) return false; // 장애처리
	if(modUserInfo == 1) // 변경있음
	{
		InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, 0, uid, "", "", true); // 단말기로 사원추가 다운로드
	}
	return true;
}

bool DownloadModifyUserInfo(CMainFrame& rMain, long uid)
{
	BYTE modUserInfo = SynchUserInfoFromCenter(rMain, uid);
	if(modUserInfo == 0) return false; // 장애처리
	if(modUserInfo == 1) // 변경있음
	{
		InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, 0, uid, "", "", true); // 단말기로 사원변경 다운로드
	}
	return true;
}

bool DownloadDeleteUserInfo(CMainFrame& rMain, long uid)
{
	bool bResult = true;

	if(!DeleteCenterUserInfo(rMain, uid)) bResult = false;

	return bResult;
}

bool DownloadDeleteBlacklist(CMainFrame& rMain, long uid)
{
// 1. 사용자 정보 삭제
// 2. 모든 단말기에 사용자 삭제 예약 
	bool bResult = true;

	if(!DeleteCenterBlacklist(rMain, uid)) bResult = false;

	return bResult;
}

bool DownloadInsertBlacklist(CMainFrame& rMain, long uid)
{
// 1. 사용자 정보 동기화
// 2. 모든 단말기에 다운로드 예약
	bool bResult = true;

	if(!SynchBlacklistFromCenter(rMain, uid)) bResult = false;

	return bResult;
}

bool DownloadModifyBlacklist(CMainFrame& rMain, long uid)
{
// 1. 사용자 정보 동기화
// 2. 모든 단말기에 다운로드 예약
	bool bResult = true;

	if(!SynchBlacklistFromCenter(rMain, uid)) bResult = false;

	return bResult;
}

// 0:장애발생, 1:변경함, 2:변경없음
BYTE SynchUserInfoFromCenter(CMainFrame& rMain, long uid)
{
	BYTE	returnValue = 2; // 0:장애, 1:수정, 2:무시
	
	// 없으면 추가하고 있으면 수정일자 비교하여 다른 경우만 가져옴(RegDate사용)
	// 시스템에 변경된 정보만 반영함(단말기로 다운로드 없음)
	// 수정시 하기 정보는 변경에서 제외시킴
	// 출입통제와 관련된 정보 : C_AccessGroup, L_OptDateLimit, C_DateLimit
	// 안티패스백 정보 : C_PassbackStatus

	bool	bResult = true;

	// Source Info(Global Info)
	char	sd_name[SIZE_NAME+1];				long	sl_name;
	char    sd_unique[SIZE_UNIQUEID+1];			long	sl_unique;
	long	sd_type;							long	sl_type;
	char    sd_regdate[SIZE_DATETIME+1];		long	sl_regdate;
	long	sd_optdatelimit;					long	sl_optdatelimit;
	char    sd_datelimit[SIZE_PERIOD+1];		long	sl_datelimit;
	char    sd_office[SIZE_OFFICE_CODE+1];		long	sl_office;
	char    sd_post[SIZE_POST_CODE+1];			long	sl_post;
	char    sd_staff[SIZE_STAFF_CODE+1];		long	sl_staff;
	char	sd_accessgroup[SIZE_CODE4+1];		long	sl_accessgroup;
	char    sd_authority[SIZE_CODE4+1];			long	sl_authority;
	char    sd_work[SIZE_CODE4+1];				long	sl_work;
	char    sd_meal[SIZE_CODE4+1];				long	sl_meal;
	char    sd_money[SIZE_CODE4+1];				long	sl_money;
	char    sd_phone[SIZE_PHONE+1];				long	sl_phone;
	char    sd_email[SIZE_EMAIL+1];				long	sl_email;
	char    sd_address[SIZE_ADDRESS+1];			long	sl_address;
	long    sd_accesstype;						long	sl_accesstype;
	char	sd_password[SIZE_PASSWORD+1];		long	sl_password;
	long	sd_identify;						long	sl_identify;
	long	sd_verifylevel;						long	sl_verifylevel;
	char    sd_remark[SIZE_REMARK+1];			long	sl_remark;
	char    sd_passbackstatus[SIZE_CODE4+1];	long	sl_passbackstatus;
	char	sd_notice[SIZE_MESSAGE+1];			long	sl_notice;
	long	sd_isnotice;						long	sl_isnotice;
	char	sd_usermsg[SIZE_MESSAGE+1];			long	sl_usermsg;
	char	sd_remotepwd[SIZE_REMOTEPWD+1];		long	sl_remotepwd;
	long	sd_logonlocked;						long	sl_logonlocked;
	long	sd_blacklist;						long	sl_blacklist;
	long	sd_useraccess;						long	sl_useraccess;
	long	sd_userhost;						long	sl_userhost;
	long	sd_useroverride;					long	sl_useroverride;
	
	// Target Info(Center Info)
	char    td_regdate[SIZE_DATETIME+1];		long	tl_regdate;
	
	CString strQ;
	strQ.Format("where tUser.L_ID = tEmploye.L_UID and tUser.L_ID = %d", uid);
	// Source(Global)에 해당 정보 있는지 체크
	BYTE retValG = theApp.dbExportInfo.udb[0].dbRecordRead("tUser, tEmploye", 32, strQ,
				"tUser.C_Name",				COL_VCHAR,	sd_name,			sizeof sd_name,				&sl_name,
				"tUser.C_Unique",			COL_VCHAR,	sd_unique,			sizeof sd_unique,			&sl_unique,
				"tUser.L_Type",				COL_LONG,	&sd_type,			sizeof sd_type,				&sl_type,
				"tUser.C_Regdate",			COL_CHAR,	sd_regdate,			sizeof sd_regdate,			&sl_regdate,
				"tUser.L_OptDateLimit",		COL_LONG,	&sd_optdatelimit,	sizeof sd_optdatelimit,		&sl_optdatelimit,
				"tUser.C_DateLimit",		COL_CHAR,	sd_datelimit,		sizeof sd_datelimit,		&sl_datelimit,
				"tUser.L_AccessType",		COL_LONG,	&sd_accesstype,		sizeof sd_accesstype,		&sl_accesstype,
				"tUser.C_Password",			COL_VCHAR,	sd_password,		sizeof sd_password,			&sl_password,
				"tUser.L_Identify",			COL_LONG,	&sd_identify,		sizeof sd_identify,			&sl_identify, 
				"tUser.L_VerifyLevel",		COL_LONG,	&sd_verifylevel,	sizeof sd_verifylevel,		&sl_verifylevel,
				"tUser.C_AccessGroup",		COL_CHAR,	sd_accessgroup,		sizeof sd_accessgroup,		&sl_accessgroup,
				"tUser.C_PassbackStatus",	COL_CHAR,	sd_passbackstatus,	sizeof sd_passbackstatus,	&sl_passbackstatus,
				"tUser.L_IsNotice",			COL_LONG,	&sd_isnotice,		sizeof sd_isnotice,			&sl_isnotice,
				"tUser.C_UserMessage",		COL_VCHAR,	sd_usermsg,			sizeof sd_usermsg,			&sl_usermsg,
				"tUser.C_RemotePW",			COL_VCHAR,	sd_remotepwd,		sizeof sd_remotepwd,		&sl_remotepwd,
				"tUser.L_LogonLocked",		COL_LONG,	&sd_logonlocked,	sizeof sd_logonlocked,		&sl_logonlocked,
				"tUser.C_Notice",			COL_VCHAR,	sd_notice,			sizeof sd_notice,			&sl_notice,
				"tUser.L_Blacklist",		COL_LONG,	&sd_blacklist,		sizeof sd_blacklist,		&sl_blacklist,
				"tUser.L_UserAccess",		COL_LONG,	&sd_useraccess,		sizeof sd_useraccess,		&sl_useraccess,
				"tUser.L_UserHost",			COL_LONG,	&sd_userhost,		sizeof sd_userhost,			&sl_userhost,
				"tUser.L_UserOverride",		COL_LONG,	&sd_useroverride,	sizeof sd_useroverride,		&sl_useroverride,
				"tEmploye.C_Office",		COL_VCHAR,	sd_office,			sizeof sd_office,			&sl_office,
				"tEmploye.C_Post",			COL_VCHAR,	sd_post,			sizeof sd_post,				&sl_post,
				"tEmploye.C_Staff",			COL_VCHAR,	sd_staff,			sizeof sd_staff,			&sl_staff,
				"tEmploye.C_Authority",		COL_CHAR,	sd_authority,		sizeof sd_authority,		&sl_authority,
				"tEmploye.C_Work",			COL_CHAR,	sd_work,			sizeof sd_work,				&sl_work,
				"tEmploye.C_Meal",			COL_CHAR,	sd_meal,			sizeof sd_meal,				&sl_meal,
				"tEmploye.C_Money",			COL_CHAR,	sd_money,			sizeof sd_money,			&sl_money,
				"tEmploye.C_Phone",			COL_VCHAR,	sd_phone,			sizeof sd_phone,			&sl_phone,
				"tEmploye.C_Email",			COL_VCHAR,	sd_email,			sizeof sd_email,			&sl_email,
				"tEmploye.C_Address",		COL_VCHAR,	sd_address,			sizeof sd_address,			&sl_address,
				"tEmploye.C_Remark",		COL_VCHAR,	sd_remark,			sizeof sd_remark,			&sl_remark);
	if(retValG != RSP_OK)
	{
		message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:tUser,tEmploye] Fail to read Global User_Info for Download.!!!"), uid);
		return 0; // 장애
	}
	// Targer(Center) 정보 읽기
	strQ.Format("where L_ID = %d", uid);
	BYTE retValC = theApp.udbSynch.dbRecordRead("tUser", 1, strQ,
				"C_Regdate", COL_CHAR, td_regdate, sizeof td_regdate, &tl_regdate);
	if(retValC == RSP_OK) // 기존 존재함 ==> 변경(인증수단은 제외)
	{
		bool bModify = false;
		if(strcmp(sd_regdate, td_regdate)) bModify = true; // 다른 일자 ==> 변경처리

		if(bModify)
		{
			returnValue = 1; // 수정
			bResult = true;
			theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
			// Center 정보 변경(사원정보)
			strQ.Format("where L_ID = %d", uid);
			retValC = theApp.udbSynch.dbRecordUpdate("tUser" , 14, strQ,
					"C_Name", COL_VCHAR, sd_name, sl_name,
					"C_Unique", COL_VCHAR, sd_unique, sl_unique,
					"L_Type", COL_LONG, &sd_type, sl_type,
					"C_Regdate", COL_CHAR, sd_regdate, sl_regdate,
//					"L_OptDateLimit", COL_LONG, &sd_optdatelimit, sl_optdatelimit,
//					"C_DateLimit", COL_CHAR, sd_datelimit, sl_datelimit,
					"L_AccessType", COL_LONG, &sd_accesstype, sl_accesstype,
					"C_Password", COL_VCHAR, sd_password, sl_password,
					"L_Identify", COL_LONG, &sd_identify, sl_identify, 
					"L_VerifyLevel", COL_LONG, &sd_verifylevel, sl_verifylevel,
//					"C_AccessGroup", COL_CHAR, sd_accessgroup, sl_accessgroup,
//					"C_PassbackStatus", COL_CHAR, sd_passbackstatus, sl_passbackstatus,
					"L_IsNotice", COL_LONG, &sd_isnotice, sl_isnotice,
					"C_UserMessage", COL_VCHAR, sd_usermsg, sl_usermsg,
					"C_RemotePW", COL_VCHAR, sd_remotepwd, sl_remotepwd,
					"L_LogonLocked", COL_LONG, &sd_logonlocked, sl_logonlocked,
					"C_Notice", COL_VCHAR, sd_notice, sl_notice,
					"L_Blacklist", COL_LONG, &sd_blacklist, sl_blacklist);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[U:tUser] Fail to update Center User_Info for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			strQ.Format("where L_UID = %d", uid);
			retValC = theApp.udbSynch.dbRecordUpdate("tEmploye" , 11, strQ,
					"C_Office", COL_VCHAR, sd_office, sl_office,
					"C_Post", COL_VCHAR, sd_post, sl_post,
					"C_Staff", COL_VCHAR, sd_staff, sl_staff,
					"C_Authority", COL_CHAR, sd_authority, sl_authority,
					"C_Work", COL_CHAR, sd_work, sl_work,
					"C_Meal", COL_CHAR, sd_meal, sl_meal,
					"C_Money", COL_CHAR, sd_money, sl_money,
					"C_Phone", COL_VCHAR, sd_phone, sl_phone,
					"C_Email", COL_VCHAR, sd_email, sl_email,
					"C_Address", COL_VCHAR, sd_address, sl_address,
					"C_Remark", COL_VCHAR, sd_remark, sl_remark);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[U:tEmploye] Fail to update Center User_Info for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			// Center 정보 변경(인증 수단) 기존삭제 ==> 추가
			strQ.Format("where L_UID = %d", uid);
			retValC = theApp.udbSynch.dbRecordDelete("iUserFinger", strQ);
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[D:iUserFinger] Fail to delete Center Old User Method for Download.!!!"), uid);
				bResult = false;
			}
			retValC = theApp.udbSynch.dbRecordDelete("iUserPicture", strQ);
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[D:iUserPicture] Fail to delete Center Old User Method for Download.!!!"), uid);
				bResult = false;
			}
			retValC = theApp.udbSynch.dbRecordDelete("iUserCard", strQ);
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[D:iUserCard] Fail to delete Center Old User Method for Download.!!!"), uid);
				bResult = false;
			}

			if(bResult == false) // 삭제 성공시 추가작업 진행
			{
				message_output("Fail to delete Center Old User Method for Download.!!!", uid);
				goto LABEL_NEXT_1;
			}

			char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
			long	d_iswidechar;					long l_iswidechar; // Finger Data(textFIR의 BIN Data)
			char	d_textfir[SIZE_FINGER+1];		long l_textfir;
			BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture; // Picture Data(Binary)

			strQ.Format("where L_UID = %d", uid);
			// iUserFinger 동기화
			l_textfir = 0;
			retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserFinger", 2, strQ,
						"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
			if(retValG == RSP_ERROR)
			{
				bResult = false;
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserFinger] Fail to read Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			if(l_textfir > 0)
			{
				retValC = theApp.udbSynch.dbRecordWrite("iUserFinger", 3,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
							"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
				if(retValC != RSP_OK)
				{
					bResult = false;
					message_output(theApp.udbSynch.ErrorString("[W:iUserFinger] Fail to write Center User Method for Download.!!!"), uid);
					goto LABEL_NEXT_1;
				}
			}
			// iuserPicture 동기화
			l_picture = 0;
			retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserPicture", 1, strQ,
						"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
			if(retValG == RSP_ERROR)
			{
				bResult = false;
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserPicture] Fail to read Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			if(l_picture > 0)
			{
				retValC = theApp.udbSynch.dbRecordWrite("iUserPicture", 2,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
				if(retValC != RSP_OK)
				{
					bResult = false;
					message_output(theApp.udbSynch.ErrorString("[W:iUserPicture] Fail to write Center User Method for Download.!!!"), uid);
					goto LABEL_NEXT_1;
				}
			}
			// iUserCard 동기화
			long	idx, nCardCount;
			nCardCount = 0;
			char	arrayCard[MAX_REG_CARD][SIZE_CARDNUM+1];
			retValG = theApp.dbExportInfo.udb[0].dbFetchRead("iUserCard", 1, strQ,
				"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
			while(retValG == RSP_OK && nCardCount < MAX_REG_CARD)
			{
				memset(d_cardnum, 0x00, sizeof d_cardnum); l_cardnum = 0;
				retValG = theApp.dbExportInfo.udb[0].dbFetchGet();
				if(retValG == RSP_OK)
				{
					if(l_cardnum > 0)
					{
						strcpy(arrayCard[nCardCount], d_cardnum);
						nCardCount++;
					}
				}
			}
			if(retValG == RSP_ERROR)
			{
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[FR:iUserCard] Fail to read User Method for Download.!!!"), uid);
				bResult = false;
			}
			theApp.dbExportInfo.udb[0].dbFetchEnd();
			// 카드값 쓰기
			for(idx=0; idx<nCardCount; idx++)
			{
				retValC = theApp.udbSynch.dbRecordWrite("iUserCard", 2,
								"L_UID", COL_LONG, &uid, sizeof(LONG),
								"C_CardNum", COL_VCHAR, arrayCard[idx], strlen(arrayCard[idx]));
				if(retValC != RSP_OK)
				{
					message_output(theApp.udbSynch.ErrorString("[W:iUserCard] Fail to write User Method for Download.!!!"), uid);
					bResult = false;
					break;
				}
			}
LABEL_NEXT_1:
			if(bResult)
			{
				theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
				theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
				else Sleep(100);
				CHANGED_USERDATA_PROPERTY_1 up1;
				memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
				up1.finger = FALSE;
				up1.rfid = FALSE;
				if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500);
				else Sleep(100);
				rMain.ChangeUserInfo(JOB_PROC_MODIFY, uid, &up1, NULL);
				BroadcastClientModify(rMain, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, uid, &up1, 0);
			}
			else
			{
				theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
				theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			}
		}
		else
		{
			returnValue = 2; // 무시
		}
	}
	else if(retValC == RSP_NODATA) // 없음 ==> 신규 추가
	{
		returnValue = 1; // 추가 ==> 수정

		theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		retValC = theApp.udbSynch.dbRecordWrite("tUser" , 19,
				"L_ID", COL_LONG, &uid, sizeof(LONG),
				"C_Name", COL_VCHAR, sd_name, sl_name,
				"C_Unique", COL_VCHAR, sd_unique, sl_unique,
				"L_Type", COL_LONG, &sd_type, sl_type,
				"C_Regdate", COL_CHAR, sd_regdate, sl_regdate,
				"L_OptDateLimit", COL_LONG, &sd_optdatelimit, sl_optdatelimit,
				"C_DateLimit", COL_CHAR, sd_datelimit, sl_datelimit,
				"L_AccessType", COL_LONG, &sd_accesstype, sl_accesstype,
				"C_Password", COL_VCHAR, sd_password, sl_password,
				"L_Identify", COL_LONG, &sd_identify, sl_identify, 
				"L_VerifyLevel", COL_LONG, &sd_verifylevel, sl_verifylevel,
				"C_AccessGroup", COL_CHAR, sd_accessgroup, sl_accessgroup,
				"C_PassbackStatus", COL_CHAR, sd_passbackstatus, sl_passbackstatus,
				"L_IsNotice", COL_LONG, &sd_isnotice, sl_isnotice,
				"C_UserMessage", COL_VCHAR, sd_usermsg, sl_usermsg,
				"C_RemotePW", COL_VCHAR, sd_remotepwd, sl_remotepwd,
				"L_LogonLocked", COL_LONG, &sd_logonlocked, sl_logonlocked,
				"C_Notice", COL_VCHAR, sd_notice, sl_notice,
				"L_Blacklist", COL_LONG, &sd_blacklist, sl_blacklist);

		if(retValC != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbSynch.ErrorString("[W:tUser] Fail to write Center User_Info for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		retValC = theApp.udbSynch.dbRecordWrite("tEmploye" , 12,
				"L_UID", COL_LONG, &uid, sizeof(LONG),
				"C_Office", COL_VCHAR, sd_office, sl_office,
				"C_Post", COL_VCHAR, sd_post, sl_post,
				"C_Staff", COL_VCHAR, sd_staff, sl_staff,
				"C_Authority", COL_CHAR, sd_authority, sl_authority,
				"C_Work", COL_CHAR, sd_work, sl_work,
				"C_Meal", COL_CHAR, sd_meal, sl_meal,
				"C_Money", COL_CHAR, sd_money, sl_money,
				"C_Phone", COL_VCHAR, sd_phone, sl_phone,
				"C_Email", COL_VCHAR, sd_email, sl_email,
				"C_Address", COL_VCHAR, sd_address, sl_address,
				"C_Remark", COL_VCHAR, sd_remark, sl_remark);
		if(retValC != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbSynch.ErrorString("[W:tEmploye] Fail to write Center User_Info for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		// 인증 수단 정보 삽입
		char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
		long	d_iswidechar;					long l_iswidechar; // Finger Data(textFIR의 BIN Data)
		char	d_textfir[SIZE_FINGER+1];		long l_textfir;
		BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture; // Picture Data(Binary)

		strQ.Format("where L_UID = %d", uid);
		// iUserFinger 동기화
		l_textfir = 0;
		retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserFinger", 2, strQ,
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retValG == RSP_ERROR)
		{
			bResult = false;
			message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserFinger] Fail to read Center User Method for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		if(l_textfir > 0)
		{
			retValC = theApp.udbSynch.dbRecordWrite("iUserFinger", 3,
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[W:iUserFinger] Fail to write Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_2;
			}
		}
		// iuserPicture 동기화
		l_picture = 0;
		retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserPicture", 1, strQ,
					"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
		if(retValG == RSP_ERROR)
		{
			bResult = false;
			message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserPicture] Fail to read Center User Method for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		if(l_picture > 0)
		{
			retValC = theApp.udbSynch.dbRecordWrite("iUserPicture", 2,
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"B_Picture", COL_LVBINARY, d_picture, l_picture);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[W:iUserPicture] Fail to write Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_2;
			}
		}
		// iUserCard 동기화
		long	idx, nCardCount;
		nCardCount = 0;
		char	arrayCard[MAX_REG_CARD][SIZE_CARDNUM+1];
		retValG = theApp.dbExportInfo.udb[0].dbFetchRead("iUserCard", 1, strQ,
			"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
		while(retValG == RSP_OK && nCardCount < MAX_REG_CARD)
		{
			memset(d_cardnum, 0x00, sizeof d_cardnum); l_cardnum = 0;
			retValG = theApp.dbExportInfo.udb[0].dbFetchGet();
			if(retValG == RSP_OK)
			{
				if(l_cardnum > 0)
				{
					strcpy(arrayCard[nCardCount], d_cardnum);
					nCardCount++;
				}
			}
		}
		if(retValG == RSP_ERROR)
		{
			message_output(theApp.dbExportInfo.udb[0].ErrorString("[FR:iUserCard] Fail to read User Method for Download.!!!"), uid);
			bResult = false;
		}
		theApp.dbExportInfo.udb[0].dbFetchEnd();
		// 카드값 쓰기
		for(idx=0; idx<nCardCount; idx++)
		{
			retValC = theApp.udbSynch.dbRecordWrite("iUserCard", 2,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"C_CardNum", COL_VCHAR, arrayCard[idx], strlen(arrayCard[idx]));
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[W:iUserCard] Fail to write User Method for Download.!!!"), uid);
				bResult = false;
				break;
			}
		}
LABEL_NEXT_2:
		if(bResult)
		{
			theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
			theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = FALSE;
			up1.rfid = TRUE;
			if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500);
			else Sleep(100);
			rMain.ChangeUserInfo(JOB_PROC_INSERT, uid, &up1, NULL);
			BroadcastClientModify(rMain, JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, uid, &up1, 0);
		}
		else
		{
			theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
			theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

		}
	}
	else // Error
	{
		message_output(theApp.udbSynch.ErrorString("[R:tUser, tEmploye] Fail to read Center User_Info for Download.!!!"), uid);
		bResult = false;
	}
	if(bResult == false) returnValue = 0; // 장애
	return returnValue;
}

bool SynchBlacklistFromCenter(CMainFrame& rMain, long uid)
{
	// 없으면 추가하고 있으면 수정일자 비교하여 다른 경우만 가져옴(RegDate사용)
	// 단말로 다운로드 예약함 (Insert, Modify 모두 추가로 예약)
	bool bResult = true;

	// Source Info(Global Info)
	char	sd_name[SIZE_NAME+1];				long	sl_name;
	char    sd_unique[SIZE_UNIQUEID+1];			long	sl_unique;
	long	sd_type;							long	sl_type;
	char    sd_regdate[SIZE_DATETIME+1];		long	sl_regdate;
	long	sd_optdatelimit;					long	sl_optdatelimit;
	char    sd_datelimit[SIZE_PERIOD+1];		long	sl_datelimit;
	char    sd_office[SIZE_OFFICE_CODE+1];		long	sl_office;
	char    sd_post[SIZE_POST_CODE+1];			long	sl_post;
	char    sd_staff[SIZE_STAFF_CODE+1];		long	sl_staff;
	char	sd_accessgroup[SIZE_CODE4+1];		long	sl_accessgroup;
	char    sd_authority[SIZE_CODE4+1];			long	sl_authority;
	char    sd_work[SIZE_CODE4+1];				long	sl_work;
	char    sd_meal[SIZE_CODE4+1];				long	sl_meal;
	char    sd_money[SIZE_CODE4+1];				long	sl_money;
	char    sd_phone[SIZE_PHONE+1];				long	sl_phone;
	char    sd_email[SIZE_EMAIL+1];				long	sl_email;
	char    sd_address[SIZE_ADDRESS+1];			long	sl_address;
	long    sd_accesstype;						long	sl_accesstype;
	char	sd_password[SIZE_PASSWORD+1];		long	sl_password;
	long	sd_identify;						long	sl_identify;
	long	sd_verifylevel;						long	sl_verifylevel;
	char    sd_remark[SIZE_REMARK+1];			long	sl_remark;
	char    sd_passbackstatus[SIZE_CODE4+1];	long	sl_passbackstatus;
	char	sd_notice[SIZE_MESSAGE+1];			long	sl_notice;
	long	sd_isnotice;						long	sl_isnotice;
	char	sd_usermsg[SIZE_MESSAGE+1];			long	sl_usermsg;
	char	sd_remotepwd[SIZE_REMOTEPWD+1];		long	sl_remotepwd;
	long	sd_logonlocked;						long	sl_logonlocked;
	long	sd_blacklist;						long	sl_blacklist;
	long	sd_useraccess;						long	sl_useraccess;
	long	sd_userhost;						long	sl_userhost;
	long	sd_useroverride;					long	sl_useroverride;
	
	// Target Info(Center Info)
	char    td_regdate[SIZE_DATETIME+1];		long	tl_regdate;
	long	td_blacklist;						long	tl_blacklist;
	
	CString strQ;
	strQ.Format("where tUser.L_ID = tEmploye.L_UID and tUser.L_ID = %d", uid);
	// Source(Global)에 해당 정보 있는지 체크
	BYTE retValG = theApp.dbExportInfo.udb[0].dbRecordRead("tUser, tEmploye", 32, strQ,
				"tUser.C_Name",				COL_VCHAR,	sd_name,			sizeof sd_name,				&sl_name,
				"tUser.C_Unique",			COL_VCHAR,	sd_unique,			sizeof sd_unique,			&sl_unique,
				"tUser.L_Type",				COL_LONG,	&sd_type,			sizeof sd_type,				&sl_type,
				"tUser.C_Regdate",			COL_CHAR,	sd_regdate,			sizeof sd_regdate,			&sl_regdate,
				"tUser.L_OptDateLimit",		COL_LONG,	&sd_optdatelimit,	sizeof sd_optdatelimit,		&sl_optdatelimit,
				"tUser.C_DateLimit",		COL_CHAR,	sd_datelimit,		sizeof sd_datelimit,		&sl_datelimit,
				"tUser.L_AccessType",		COL_LONG,	&sd_accesstype,		sizeof sd_accesstype,		&sl_accesstype,
				"tUser.C_Password",			COL_VCHAR,	sd_password,		sizeof sd_password,			&sl_password,
				"tUser.L_Identify",			COL_LONG,	&sd_identify,		sizeof sd_identify,			&sl_identify, 
				"tUser.L_VerifyLevel",		COL_LONG,	&sd_verifylevel,	sizeof sd_verifylevel,		&sl_verifylevel,
				"tUser.C_AccessGroup",		COL_CHAR,	sd_accessgroup,		sizeof sd_accessgroup,		&sl_accessgroup,
				"tUser.C_PassbackStatus",	COL_CHAR,	sd_passbackstatus,	sizeof sd_passbackstatus,	&sl_passbackstatus,
				"tUser.L_IsNotice",			COL_LONG,	&sd_isnotice,		sizeof sd_isnotice,			&sl_isnotice,
				"tUser.C_UserMessage",		COL_VCHAR,	sd_usermsg,			sizeof sd_usermsg,			&sl_usermsg,
				"tUser.C_RemotePW",			COL_VCHAR,	sd_remotepwd,		sizeof sd_remotepwd,		&sl_remotepwd,
				"tUser.L_LogonLocked",		COL_LONG,	&sd_logonlocked,	sizeof sd_logonlocked,		&sl_logonlocked,
				"tUser.C_Notice",			COL_VCHAR,	sd_notice,			sizeof sd_notice,			&sl_notice,
				"tUser.L_Blacklist",		COL_LONG,	&sd_blacklist,		sizeof sd_blacklist,		&sl_blacklist,
				"tUser.L_UserAccess",		COL_LONG,	&sd_useraccess,		sizeof sd_useraccess,		&sl_useraccess,
				"tUser.L_UserHost",			COL_LONG,	&sd_userhost,		sizeof sd_userhost,			&sl_userhost,
				"tUser.L_UserOverride",		COL_LONG,	&sd_useroverride,	sizeof sd_useroverride,		&sl_useroverride,
				"tEmploye.C_Office",		COL_VCHAR,	sd_office,			sizeof sd_office,			&sl_office,
				"tEmploye.C_Post",			COL_VCHAR,	sd_post,			sizeof sd_post,				&sl_post,
				"tEmploye.C_Staff",			COL_VCHAR,	sd_staff,			sizeof sd_staff,			&sl_staff,
				"tEmploye.C_Authority",		COL_CHAR,	sd_authority,		sizeof sd_authority,		&sl_authority,
				"tEmploye.C_Work",			COL_CHAR,	sd_work,			sizeof sd_work,				&sl_work,
				"tEmploye.C_Meal",			COL_CHAR,	sd_meal,			sizeof sd_meal,				&sl_meal,
				"tEmploye.C_Money",			COL_CHAR,	sd_money,			sizeof sd_money,			&sl_money,
				"tEmploye.C_Phone",			COL_VCHAR,	sd_phone,			sizeof sd_phone,			&sl_phone,
				"tEmploye.C_Email",			COL_VCHAR,	sd_email,			sizeof sd_email,			&sl_email,
				"tEmploye.C_Address",		COL_VCHAR,	sd_address,			sizeof sd_address,			&sl_address,
				"tEmploye.C_Remark",		COL_VCHAR,	sd_remark,			sizeof sd_remark,			&sl_remark);
	if(retValG != RSP_OK)
	{
		message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:tUser,tEmploye] Fail to read Global User_Info for Download.!!!"), uid);
		return false;
	}
	if(sd_blacklist == 0) // 정상 사원임
	{
		message_output("Mismatch Blacklist Info.!!!", uid);
		return true;
	}
	// Targer(Center) 정보 읽기
	td_blacklist = 0;
	strQ.Format("where L_ID = %d", uid);
	BYTE retValC = theApp.udbSynch.dbRecordRead("tUser", 2, strQ,
				"L_Blacklist", COL_LONG, &td_blacklist, sizeof td_blacklist, &tl_blacklist,
				"C_Regdate", COL_CHAR, td_regdate, sizeof td_regdate, &tl_regdate);
	if(retValC == RSP_OK) // 기존 존재함 ==> 변경(인증수단은 제외)
	{
		bool bModify;
		if(!strcmp(sd_regdate, td_regdate)) bModify = false; // 동일일시(경우없음)
		else bModify = true; // 다른 일자 ==> 변경

		if(bModify)
		{
			bResult = true;
			theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
			// Center 정보 변경(사원정보)
			strQ.Format("where L_ID = %d", uid);
			retValC = theApp.udbSynch.dbRecordUpdate("tUser" , 18, strQ,
					"C_Name", COL_VCHAR, sd_name, sl_name,
					"C_Unique", COL_VCHAR, sd_unique, sl_unique,
					"L_Type", COL_LONG, &sd_type, sl_type,
					"C_Regdate", COL_CHAR, sd_regdate, sl_regdate,
					"L_OptDateLimit", COL_LONG, &sd_optdatelimit, sl_optdatelimit,
					"C_DateLimit", COL_CHAR, sd_datelimit, sl_datelimit,
					"L_AccessType", COL_LONG, &sd_accesstype, sl_accesstype,
					"C_Password", COL_VCHAR, sd_password, sl_password,
					"L_Identify", COL_LONG, &sd_identify, sl_identify, 
					"L_VerifyLevel", COL_LONG, &sd_verifylevel, sl_verifylevel,
					"C_AccessGroup", COL_CHAR, sd_accessgroup, sl_accessgroup,
					"C_PassbackStatus", COL_CHAR, sd_passbackstatus, sl_passbackstatus,
					"L_IsNotice", COL_LONG, &sd_isnotice, sl_isnotice,
					"C_UserMessage", COL_VCHAR, sd_usermsg, sl_usermsg,
					"C_RemotePW", COL_VCHAR, sd_remotepwd, sl_remotepwd,
					"L_LogonLocked", COL_LONG, &sd_logonlocked, sl_logonlocked,
					"C_Notice", COL_VCHAR, sd_notice, sl_notice,
					"L_Blacklist", COL_LONG, &sd_blacklist, sl_blacklist);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[U:tUser] Fail to update Center User_Info for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			strQ.Format("where L_UID = %d", uid);
			retValC = theApp.udbSynch.dbRecordUpdate("tEmploye" , 11, strQ,
					"C_Office", COL_VCHAR, sd_office, sl_office,
					"C_Post", COL_VCHAR, sd_post, sl_post,
					"C_Staff", COL_VCHAR, sd_staff, sl_staff,
					"C_Authority", COL_CHAR, sd_authority, sl_authority,
					"C_Work", COL_CHAR, sd_work, sl_work,
					"C_Meal", COL_CHAR, sd_meal, sl_meal,
					"C_Money", COL_CHAR, sd_money, sl_money,
					"C_Phone", COL_VCHAR, sd_phone, sl_phone,
					"C_Email", COL_VCHAR, sd_email, sl_email,
					"C_Address", COL_VCHAR, sd_address, sl_address,
					"C_Remark", COL_VCHAR, sd_remark, sl_remark);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[U:tEmploye] Fail to update Center User_Info for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			// Center 정보 변경(인증 수단) 기존삭제 ==> 추가
			strQ.Format("where L_UID = %d", uid);
			retValC = theApp.udbSynch.dbRecordDelete("iUserFinger", strQ);
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[D:iUserFinger] Fail to delete Center Old User Method for Download.!!!"), uid);
				bResult = false;
			}
			retValC = theApp.udbSynch.dbRecordDelete("iUserPicture", strQ);
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[D:iUserPicture] Fail to delete Center Old User Method for Download.!!!"), uid);
				bResult = false;
			}
			retValC = theApp.udbSynch.dbRecordDelete("iUserCard", strQ);
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[D:iUserCard] Fail to delete Center Old User Method for Download.!!!"), uid);
				bResult = false;
			}

			if(bResult == false) // 삭제 성공시 추가작업 진행
			{
				message_output("Fail to delete Center Old User Method for Download.!!!", uid);
				goto LABEL_NEXT_1;
			}

			char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
			long	d_iswidechar;					long l_iswidechar; // Finger Data(textFIR의 BIN Data)
			char	d_textfir[SIZE_FINGER+1];		long l_textfir;
			BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture; // Picture Data(Binary)

			strQ.Format("where L_UID = %d", uid);
			// iUserFinger 동기화
			l_textfir = 0;
			retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserFinger", 2, strQ,
						"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
			if(retValG == RSP_ERROR)
			{
				bResult = false;
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserFinger] Fail to read Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			if(l_textfir > 0)
			{
				retValC = theApp.udbSynch.dbRecordWrite("iUserFinger", 3,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
							"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
				if(retValC != RSP_OK)
				{
					bResult = false;
					message_output(theApp.udbSynch.ErrorString("[W:iUserFinger] Fail to write Center User Method for Download.!!!"), uid);
					goto LABEL_NEXT_1;
				}
			}
			// iuserPicture 동기화
			l_picture = 0;
			retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserPicture", 1, strQ,
						"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
			if(retValG == RSP_ERROR)
			{
				bResult = false;
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserPicture] Fail to read Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_1;
			}
			if(l_picture > 0)
			{
				retValC = theApp.udbSynch.dbRecordWrite("iUserPicture", 2,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
				if(retValC != RSP_OK)
				{
					bResult = false;
					message_output(theApp.udbSynch.ErrorString("[W:iUserPicture] Fail to write Center User Method for Download.!!!"), uid);
					goto LABEL_NEXT_1;
				}
			}
			// iUserCard 동기화
			long	idx, nCardCount;
			nCardCount = 0;
			char	arrayCard[MAX_REG_CARD][SIZE_CARDNUM+1];
			retValG = theApp.dbExportInfo.udb[0].dbFetchRead("iUserCard", 1, strQ,
				"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
			while(retValG == RSP_OK && nCardCount < MAX_REG_CARD)
			{
				memset(d_cardnum, 0x00, sizeof d_cardnum); l_cardnum = 0;
				retValG = theApp.dbExportInfo.udb[0].dbFetchGet();
				if(retValG == RSP_OK)
				{
					if(l_cardnum > 0)
					{
						strcpy(arrayCard[nCardCount], d_cardnum);
						nCardCount++;
					}
				}
			}
			if(retValG == RSP_ERROR)
			{
				message_output(theApp.dbExportInfo.udb[0].ErrorString("[FR:iUserCard] Fail to read User Method for Download.!!!"), uid);
				bResult = false;
			}
			theApp.dbExportInfo.udb[0].dbFetchEnd();
			// 카드값 쓰기
			for(idx=0; idx<nCardCount; idx++)
			{
				retValC = theApp.udbSynch.dbRecordWrite("iUserCard", 2,
								"L_UID", COL_LONG, &uid, sizeof(LONG),
								"C_CardNum", COL_VCHAR, arrayCard[idx], strlen(arrayCard[idx]));
				if(retValC != RSP_OK)
				{
					message_output(theApp.udbSynch.ErrorString("[W:iUserCard] Fail to write User Method for Download.!!!"), uid);
					bResult = false;
					break;
				}
			}
LABEL_NEXT_1:
			if(bResult)
			{
				theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
				theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
				else Sleep(100);
				InsertAutoDownList(JOB_CLASS_BLACKLIST, JOB_PROC_MODIFY, 0, uid, "", "", true);
				CHANGED_USERDATA_PROPERTY_1 up1;
				memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
				up1.finger = FALSE;
				up1.rfid = FALSE;
				if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500);
				else Sleep(100);
				rMain.ChangeUserInfo(JOB_PROC_MODIFY, uid, &up1, NULL);
				if(td_blacklist == 0) // 일반 사원 ==> 블랙리스트 전환
					BroadcastClientModify(rMain, JOB_CLASS_EMPLOYE, JOB_PROC_BLACKLIST, uid, &up1, 0);
				else // 블랙리스트 ==> 정보 변경
					BroadcastClientModify(rMain, JOB_CLASS_BLACKLIST, JOB_PROC_MODIFY, uid, &up1, 0);
			}
			else
			{
				theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
				theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			}
		}
	}
	else if(retValC == RSP_NODATA) // 없음 ==> 신규 추가
	{
		theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		retValC = theApp.udbSynch.dbRecordWrite("tUser" , 19,
				"L_ID", COL_LONG, &uid, sizeof(LONG),
				"C_Name", COL_VCHAR, sd_name, sl_name,
				"C_Unique", COL_VCHAR, sd_unique, sl_unique,
				"L_Type", COL_LONG, &sd_type, sl_type,
				"C_Regdate", COL_CHAR, sd_regdate, sl_regdate,
				"L_OptDateLimit", COL_LONG, &sd_optdatelimit, sl_optdatelimit,
				"C_DateLimit", COL_CHAR, sd_datelimit, sl_datelimit,
				"L_AccessType", COL_LONG, &sd_accesstype, sl_accesstype,
				"C_Password", COL_VCHAR, sd_password, sl_password,
				"L_Identify", COL_LONG, &sd_identify, sl_identify, 
				"L_VerifyLevel", COL_LONG, &sd_verifylevel, sl_verifylevel,
				"C_AccessGroup", COL_CHAR, sd_accessgroup, sl_accessgroup,
				"C_PassbackStatus
				", COL_CHAR, sd_passbackstatus, sl_passbackstatus,
				"L_IsNotice", COL_LONG, &sd_isnotice, sl_isnotice,
				"C_UserMessage", COL_VCHAR, sd_usermsg, sl_usermsg,
				"C_RemotePW", COL_VCHAR, sd_remotepwd, sl_remotepwd,
				"L_LogonLocked", COL_LONG, &sd_logonlocked, sl_logonlocked,
				"C_Notice", COL_VCHAR, sd_notice, sl_notice,
				"L_Blacklist", COL_LONG, &sd_blacklist, sl_blacklist);
		if(retValC != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbSynch.ErrorString("[W:tUser] Fail to write Center User_Info for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		retValC = theApp.udbSynch.dbRecordWrite("tEmploye" , 12,
				"L_UID", COL_LONG, &uid, sizeof(LONG),
				"C_Office", COL_VCHAR, sd_office, sl_office,
				"C_Post", COL_VCHAR, sd_post, sl_post,
				"C_Staff", COL_VCHAR, sd_staff, sl_staff,
				"C_Authority", COL_CHAR, sd_authority, sl_authority,
				"C_Work", COL_CHAR, sd_work, sl_work,
				"C_Meal", COL_CHAR, sd_meal, sl_meal,
				"C_Money", COL_CHAR, sd_money, sl_money,
				"C_Phone", COL_VCHAR, sd_phone, sl_phone,
				"C_Email", COL_VCHAR, sd_email, sl_email,
				"C_Address", COL_VCHAR, sd_address, sl_address,
				"C_Remark", COL_VCHAR, sd_remark, sl_remark);
		if(retValC != RSP_OK)
		{
			bResult = false;
			message_output(theApp.udbSynch.ErrorString("[W:tEmploye] Fail to write Center User_Info for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		// 인증 수단 정보 삽입
		char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
		long	d_iswidechar;					long l_iswidechar; // Finger Data(textFIR의 BIN Data)
		char	d_textfir[SIZE_FINGER+1];		long l_textfir;
		BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture; // Picture Data(Binary)

		strQ.Format("where L_UID = %d", uid);
		// iUserFinger 동기화
		l_textfir = 0;
		retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserFinger", 2, strQ,
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retValG == RSP_ERROR)
		{
			bResult = false;
			message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserFinger] Fail to read Center User Method for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		if(l_textfir > 0)
		{
			retValC = theApp.udbSynch.dbRecordWrite("iUserFinger", 3,
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[W:iUserFinger] Fail to write Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_2;
			}
		}
		// iuserPicture 동기화
		l_picture = 0;
		retValG = theApp.dbExportInfo.udb[0].dbRecordRead("iUserPicture", 1, strQ,
					"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
		if(retValG == RSP_ERROR)
		{
			bResult = false;
			message_output(theApp.dbExportInfo.udb[0].ErrorString("[R:iUserPicture] Fail to read Center User Method for Download.!!!"), uid);
			goto LABEL_NEXT_2;
		}
		if(l_picture > 0)
		{
			retValC = theApp.udbSynch.dbRecordWrite("iUserPicture", 2,
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"B_Picture", COL_LVBINARY, d_picture, l_picture);
			if(retValC != RSP_OK)
			{
				bResult = false;
				message_output(theApp.udbSynch.ErrorString("[W:iUserPicture] Fail to write Center User Method for Download.!!!"), uid);
				goto LABEL_NEXT_2;
			}
		}
		// iUserCard 동기화
		long	idx, nCardCount;
		nCardCount = 0;
		char	arrayCard[MAX_REG_CARD][SIZE_CARDNUM+1];
		retValG = theApp.dbExportInfo.udb[0].dbFetchRead("iUserCard", 1, strQ,
			"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
		while(retValG == RSP_OK && nCardCount < MAX_REG_CARD)
		{
			memset(d_cardnum, 0x00, sizeof d_cardnum); l_cardnum = 0;
			retValG = theApp.dbExportInfo.udb[0].dbFetchGet();
			if(retValG == RSP_OK)
			{
				if(l_cardnum > 0)
				{
					strcpy(arrayCard[nCardCount], d_cardnum);
					nCardCount++;
				}
			}
		}
		if(retValG == RSP_ERROR)
		{
			message_output(theApp.dbExportInfo.udb[0].ErrorString("[FR:iUserCard] Fail to read User Method for Download.!!!"), uid);
			bResult = false;
		}
		theApp.dbExportInfo.udb[0].dbFetchEnd();
		// 카드값 쓰기
		for(idx=0; idx<nCardCount; idx++)
		{
			retValC = theApp.udbSynch.dbRecordWrite("iUserCard", 2,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"C_CardNum", COL_VCHAR, arrayCard[idx], strlen(arrayCard[idx]));
			if(retValC != RSP_OK)
			{
				message_output(theApp.udbSynch.ErrorString("[W:iUserCard] Fail to write User Method for Download.!!!"), uid);
				bResult = false;
				break;
			}
		}
LABEL_NEXT_2:
		if(bResult)
		{
			theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
			theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			InsertAutoDownList(JOB_CLASS_BLACKLIST, JOB_PROC_INSERT, 0, uid, "", "", true);
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = FALSE;
			up1.rfid = TRUE;
			if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500);
			else Sleep(100);
			rMain.ChangeUserInfo(JOB_PROC_INSERT, uid, &up1, NULL);
			BroadcastClientModify(rMain, JOB_CLASS_BLACKLIST, JOB_PROC_INSERT, uid, &up1, 0);
		}
		else
		{
			theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
			theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		}
	}
	else // Error
	{
		message_output(theApp.udbSynch.ErrorString("[R:tUser, tEmploye] Fail to read Center User_Info for Download.!!!"), uid);
		bResult = false;
	}
	return bResult;
}

bool DeleteCenterBlacklist(CMainFrame& rMain, long uid)
{
	// 사용자 정보 삭제하고
	// 모든 단말기에 사용자 삭제 다운로드 예약해야 함.
	bool bResult = true;
	BYTE retVal;

	retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	
	CString strQ;
	strQ.Format("where L_UID = %d", uid);
	retVal = theApp.udbSynch.dbRecordDelete("tEmploye", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:tEmploye] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iUserFinger", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iUserFinger] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iUserCard", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iUserCard] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iUserPicture", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iUserPicture] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iTerminalAdmin", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iTerminalAdmin] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	strQ.Format("where L_ID = %d", uid);
	retVal = theApp.udbSynch.dbRecordDelete("tUser", strQ);
	if(retVal != RSP_OK)
	{
		message_output(theApp.udbSynch.ErrorString("[D:tUser] Fail to Delete Employe"));
		bResult = false;
		goto LABEL_NEXT_1;
	}

LABEL_NEXT_1:
	if(bResult)
	{
		retVal = theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		// Update Server Memory for USER
		CHANGED_USERDATA_PROPERTY_1 up1;
		memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
		up1.finger = TRUE;
		up1.rfid = TRUE;
		if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500);
		else Sleep(100);
		rMain.ChangeUserInfo(JOB_PROC_DELETE, uid, &up1, NULL);
		BroadcastClientModify(rMain, JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, uid, &up1, 0);

		if(!InsertAutoDownList(JOB_CLASS_BLACKLIST, JOB_PROC_DELETE, uid, "", "", true)) bResult = false;
	}
	else
	{
		retVal = theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

bool DeleteCenterUserInfo(CMainFrame& rMain, long uid)
{
	// 사용자 정보 삭제하고
	// 이용 브렌치 참고하여 단말로 삭제 다운로드 예약해야 함.
	bool bResult = true;
	BYTE retVal;

	retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	
	CString strQ;
	strQ.Format("where L_UID = %d", uid);
	retVal = theApp.udbSynch.dbRecordDelete("tEmploye", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:tEmploye] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iUserFinger", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iUserFinger] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iUserCard", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iUserCard] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iUserPicture", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iUserPicture] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	retVal = theApp.udbSynch.dbRecordDelete("iTerminalAdmin", strQ);
	if(retVal != RSP_OK) 
	{
		message_output(theApp.udbSynch.ErrorString("[D:iTerminalAdmin] Fail to Delete Employe"), uid);
		bResult = false;
		goto LABEL_NEXT_1;
	}
	strQ.Format("where L_ID = %d", uid);
	retVal = theApp.udbSynch.dbRecordDelete("tUser", strQ);
	if(retVal != RSP_OK)
	{
		message_output(theApp.udbSynch.ErrorString("[D:tUser] Fail to Delete Employe"));
		bResult = false;
		goto LABEL_NEXT_1;
	}

LABEL_NEXT_1:
	if(bResult)
	{
		retVal = theApp.udbSynch.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		// Update Server Memory for USER
		CHANGED_USERDATA_PROPERTY_1 up1;
		memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
		up1.finger = TRUE;
		up1.rfid = TRUE;
		if(theApp.udbSynch.dbType == DB_ACCESS) Sleep(500);
		else Sleep(100);
		rMain.ChangeUserInfo(JOB_PROC_DELETE, uid, &up1, NULL);
		BroadcastClientModify(rMain, JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, uid, &up1, 0);

		if(!InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, uid, "", "", true)) bResult = false;
	}
	else
	{
		retVal = theApp.udbSynch.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udbSynch.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

#endif // END _SHOPRITE_ACCESS

#ifndef _UTIL_H_
#define _UTIL_H_

#include "../AceAccess/PreDef.h"
#include "ClientSocket.h"

// 새올 연동 시작
// define Public Length
#define LENGTH_MSG			 8
#define LENGTH_IFID			10
#define LENGTH_MSGKEY		25
#define LENGTH_TRDT			14
#define LENGTH_RESCODE		 3
#define LENGTH_RESCNT		 8
#define LENGTH_RESERVED		32
// define Req Length
#define LENGTH_INQYMD		 8
#define LENGTH_BSNSE		 1
// define Ack Length
#define LENGTH_USRSID		13
#define LENGTH_EXECWORKYMD	 8
#define LENGTH_WORKSTTM		 4
#define LENGTH_WORKENDTM	 4
#define LENGTH_WORKDTL	   255
#define LENGTH_EXECWORKPD	 4
#define LENGTH_SDPD			 4
#define LENGTH_MAX_ACKMSGBODY 5000 //2000
#define LENGTH_PUBLICHEADER  100


enum ErrorLog
{
	T00, T10, T11, T20, T24, T30, T41, T42, D11, D12, D20, D30
};

struct PublicHeader
{
	BYTE msg_length[LENGTH_MSG]; //00000220
	BYTE if_id[LENGTH_IFID];     //
	BYTE msg_key[LENGTH_MSGKEY];   //임의의 25자리 숫자
	BYTE tr_dt[LENGTH_TRDT];		//20070804091010
	BYTE res_code[LENGTH_RESCODE];
	BYTE res_cnt[LENGTH_RESCNT];
	BYTE reserved[LENGTH_RESERVED];
};

struct ReqMsg
{
	PublicHeader ph;
	BYTE inq_ymd[LENGTH_INQYMD];	//ex)20070804
	BYTE delimiter;					//구분자
	BYTE bsn_se[LENGTH_BSNSE];		//A:출퇴근정보, B:비상소집정보
};

struct AckMsgBody
{
	TCHAR usr_sid[LENGTH_USRSID];
	TCHAR delimiter1;
	TCHAR exce_work_ymd[LENGTH_EXECWORKYMD];
	TCHAR delimiter2;
	TCHAR work_st_tm[LENGTH_WORKSTTM];
	TCHAR delimiter3;
	TCHAR work_end_tm[LENGTH_WORKENDTM];
	TCHAR delimiter4;
//	TCHAR work_dtl[LENGTH_WORKDTL];
	TCHAR delimiter5;
	TCHAR exec_work_pd[LENGTH_EXECWORKPD];
	TCHAR delimiter6;
	TCHAR sd_pd[LENGTH_SDPD];
	TCHAR delimiter7;
};

struct AckMsg
{
	PublicHeader ph;
	AckMsgBody	 bd;
};
// 새올 연동 끝

void debug_message(LPCSTR msg, long val=-9999);
BOOL GetProgramDirectory(char* pszDir);

bool CreateAllCodeNameList();
void RemoveAllCodeNameList();
bool CreateCodeNameList(CPtrList& destList, LPCSTR tName, BYTE cnType = CNTYPE_DEFAULT);
void RemoveCodeNameList(CPtrList& destList);
bool CreateEmployeList(CPtrList& lstEmploye);
void RemoveEmployeList(CPtrList& lstEmploye);

// SaeAll
void ParsingReq(CClientSocket* pClientSocket, TCHAR *buf);
int ProcessOvertime(AckMsgBody *pAckMsgBody, char *reqDate);
void ProcessEmergency();

void message_thread(LPCSTR oneLine, long lenLine);
void message_output(LPCSTR msg);
void message_write(LPCSTR msg);

// 날짜 구분없이 시간분만
CString ConvHHMMfromMinute2(long tm);
bool ConvHHMMfromMinute2(char *str, long tm);

long EncrytoString(char* pDest, LPCSTR pSour);
long DecrytoString(char* pDest, LPCSTR pSour);

void WatchDog_Check();
void WatchDog_Enable(bool fEnable);

#endif
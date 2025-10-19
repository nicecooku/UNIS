///////////////////////////////////////////////////////////////////////////////
// PreDef.h

#ifndef _PREDEF_H_
#define _PREDEF_H_

#include "../../inc/CommonDefine.h"

#include <afxwin.h>

// CodeName Type 정의
#define CNTYPE_DEFAULT		0
#define CNTYPE_OFFICE		1
#define CNTYPE_POST			2
#define CNTYPE_STAFF		3
#define CNTYPE_SHIFT		4
#define CNTYPE_WORK			5
#define CNTYPE_MONEY		6


#define LEN_ERRORCODE   4

struct stCodeName
{
	char	code[MAX_CODE_SIZE+1];
	char	name[SIZE_NAME+1];
	void	*pInfo;	// 추가 정보(없으면 NULL)
};

#pragma warning (disable: 4786)
#include <map>
//using namespace std;

// Define System Config
struct System_Config
{
	// 운영방식(락에 의함)
	long	bUnisWork;			// 근태기능 유무

	// 로컬 옵션
	char	udbServerIP[20];	// UDB_Server IP Address
	long	udbServerPort;		// UDB_Server Socket Port
//	char	unisServerIP[20];	// UNIS_Server IP Address
//	long    unisServerPort;		// UNIS_Server Socket Port

	//요일 변수
	//CString	yoil[7];

	// 근태 관련 Config
	long	moneyDigit;				// 금액 표시 소숫점 자리수
	long	timeShape;				// 시간 표시 형태(0:시분형태, 1:숫자형태)
	long	minuteDigit;			// 시간 숫자 표시 분자리수(1~4) * 0:시간표시 시분형태
	long	sumPeriodType;			// 집계 단위(0:월단위, 1:1주단위, 2:2주단위)
	long	sumStartDay;			// 집계 시작일(월단위:일자, 주단위:요일-1:일요일, 7:토요일)
	long	autoExecTime;			// 자동근태 처리시각(-1:없음, 0~4320:처리함 ==> +:금일 어제 근태 처리함. -:금일 내일 근태 처리함(??))
	char	wLastResultDate[10];	// 마지막 근태 처리일(YYYYMMDD)
	char	wLastSumDate[10];		// 마지막 집계 처리일(YYYYMMDD)
	long	wLastSumWeek;			// 마지막 집계 처리주(주단위 집계에서만 유효)
	
	//근태 Neis 연동설정
//	long    nNeisUsed;				// Neis  사용여부
//	char	NeisSavePath[100];		// Neis 파일 저장 경로

	// Code Name List
	CPtrList	listHoliday;
	CPtrList	listShift;
	CPtrList	listWork;
	CPtrList	listMoney;

};

struct stHolidayInfo // 최대 32개
{
	long	holiCount;	// 갯수
	char	holiday[4*MAX_HOLIDAYS]; // MMDD(최대 32개 ==> 4*32)
};

struct stTimeEvent
{
	BYTE	type;
	long	time;
};

struct stMoneyInfo
{
	long	payunit;
	double	wt1;
	double	wt2;
	double	wt3;
	double	wt4;
	double	wt5;
	double	wt6;
};

struct	stShiftDetail
{
	long	Work;
	long	Type;
	long	Time1;
	long	Time2;
	long	Range;
	long	AutoOut;
	long	Unit;
	long	Min;
	long	Max;
	long	Rate;
};

struct stShiftData
{
	long	InOutMode;	// 출퇴근 모드(0:구분없음, 1:구분함)
	long	RangeTime1;	// 근태처리 시작시각
	long	RangeTime2; // 근태처리 종료시각
	long	IgnoreAbsent;	// 결근시 무시함(휴일시 적용)
	long	MultiRange;	// 다중 출퇴근 처리 구간 사용유무(0:미사용, 1:사용)
	long	LateTime;
	long	LackTime;
	long	AutoInTime;
	long	AutoOutTime;
	long	Range1tm1, Range1tm2;
	long	Range2tm1, Range2tm2;
	long	Range3tm1, Range3tm2;
	long	Range4tm1, Range4tm2;
	long	ExceptExit;
	long	ExceptRtnMode;
	long	ExceptOut;
	long	ExceptInMode;
	long	Except1tm1, Except1tm2;
	long	Except2tm1, Except2tm2;
	long	Except3tm1, Except3tm2;
	long	Except4tm1, Except4tm2;
	long	Except5tm1, Except5tm2;
	stShiftDetail	SF1;
	stShiftDetail	SF2;
	stShiftDetail	SF3;
	stShiftDetail	SF4;
	stShiftDetail	SF5;
};

struct stWorkTimeDetail
{
	long	Unit;
	long	AddTime;
	long	AddCondi;
	long	DelTime;
	long	DelCondi;
	long	Min;
	long	Max;
	long	Rate;
};

struct stSumTimeDetail
{
	long	AddTime;
	long	AddCondi;
	long	DelTime;
	long	DelCondi;
	long	Min;
	long	Max;
	long	Trans;
};

struct stWorkData
{
	char	BasicDay[9];
	long	SpinCount;
	char	ShiftCode[61];
	char	HoliCode[5];
	char	HoliShift[3];
	stWorkTimeDetail	WT1;
	stWorkTimeDetail	WT2;
	stWorkTimeDetail	WT3;
	stWorkTimeDetail	WT4;
	stWorkTimeDetail	WT5;
	stWorkTimeDetail	WT6;
	stSumTimeDetail		ST1;
	stSumTimeDetail		ST2;
	stSumTimeDetail		ST3;
	stSumTimeDetail		ST4;
	stSumTimeDetail		ST5;
	stSumTimeDetail		ST6;
};

struct stSpecialShift
{
	long	uid;
	char	workdate[10]; // YYYYMMDD
	char	shiftcode[5]; // use 2
};

struct stEmployeInfo
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	dInclude[SIZE_DATEONLY+1]; // 입사일
	char	dRetired[SIZE_DATEONLY+1]; // 퇴사일
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	cWork[SIZE_CODE4+1];
	char	nWork[SIZE_NAME+1];
	char	cMoney[SIZE_CODE4+1];
};

struct stExceptRecord
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	dInclude[SIZE_DATEONLY+1]; // 입사일
	char	dRetired[SIZE_DATEONLY+1]; // 퇴사일
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	workDate[SIZE_DATEONLY+1];
	char	cShift[SIZE_CODE2+1];
	char	nShift[SIZE_NAME+1];
	long	excepttype;
	long	excepttm1, excepttm2, excepttime;
};

struct stWorkResult
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	dInclude[SIZE_DATEONLY+1]; // 입사일
	char	dRetired[SIZE_DATEONLY+1]; // 퇴사일
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	workDate[SIZE_DATEONLY+1];
	char	cShift[SIZE_CODE2+1];
	char	nShift[SIZE_NAME+1];
	long	complete; // 근태처리 완성여부(0:완성, 1:미완성)
	long	workState;	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
	long	multiRange; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
	long	intime, outtime; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
	long	latetime, lacktime;
	long	wt1in, wt1out, wt1late, wt1lack, wt1time;
	long	wt2in, wt2out, wt2late, wt2lack, wt2time;
	long	wt3in, wt3out, wt3late, wt3lack, wt3time;
	long	wt4in, wt4out, wt4late, wt4lack, wt4time;
	long	wt5in, wt5out, wt5late, wt5lack, wt5time;
	long	wt6in, wt6out, wt6late, wt6lack, wt6time;
	double	paymoney;
	long	fmodify;
	char	remark[251];
};

struct stWorkSummary
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	cWork[SIZE_CODE4+1];
	char	nWork[SIZE_NAME+1];
	char	sumDate[SIZE_DATEONLY+1];
	char	period1[SIZE_DATEONLY+1], period2[SIZE_DATEONLY+1];
	long	latetime, lacktime;
	long	st1late, st1lack, st1time;
	long	st2late, st2lack, st2time;
	long	st3late, st3lack, st3time;
	long	st4late, st4lack, st4time;
	long	st5late, st5lack, st5time;
	long	st6late, st6lack, st6time;
	double	paymoney;
	long	fmodify;
	char	remark[251];
};

struct stDefContent // 기본 정의 항목(초기화시 사용)
{
	CString	strTitle; // 항목 명칭
	BYTE	nColSize;  // 기본 칼럼 사이즈
	BYTE	nDefIndex; // 기본 위치
	BYTE	fOutput;   // 출력사용 flag(0:미사용, 1:사용)
};

struct stUseContent // 사용자 정의 항목(없을경우 기본정의 사용)
{
	BYTE	nDefIndex; // 기본 정의의 위치
	BYTE	fOutput;   // 출력사용 flag(0:미사용, 1:사용)
};

struct stPasswordConfig {
	long nLengthMin;		// 비밀번호 최소 길이
	long nLengthMax;		// 비밀번호 최대 길이

	long nDayLimit;			// 비밀번호 사용 가능 일 수 (0 이면 제한 없음)
	char szNotAllowOldPW[2];	// 과거 비밀번호 사용불가 'Y', 'N'
	long nWrongLimit;			// 비밀번호 인증 실패 횟수
	char szNotAllowDupChar[2];	// 연속문자 사용불가 
	char szFirstChgPW[2];		// 최초 로그온할 때 비밀번호 변경
	char szUpperLowerSame[2];	// 대소문자 구분안함
	char szNotAllowSameID[2];	// ID와 동일 비밀번호 불가
	char szCreateOpt[2];		//비밀번호 생성 제한 조건 사용
	char szOptUpper[2];			// 대문자 사용
	char szOptLower[2];			// 소문자 사용
	char szOptNumber[2];		// 숫자 사용
	char szOptSymbol[2];		// 특수문자 사용
	long nInitValue;			// 비밀번호 초기화 (0:지정값, 1:사원번호)
	char szInitPwd[SIZE_REMOTEPWD+1];			// 비밀번호 초기화시 설정할 비밀번호

};

#endif


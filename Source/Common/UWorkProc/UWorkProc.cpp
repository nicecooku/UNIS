// UWorkProc.cpp : implementation file
//
//#include "stdafx.h"
#include "UWorkProc.h"
#include "UWorkFunc.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CUWorkProc

CUWorkProc::CUWorkProc()
{
	pudb = NULL;
	psc = NULL;
}

CUWorkProc::~CUWorkProc()
{
	RemoveSpecialShiftList(); // 할당된 메모리 해제
}


// Do not edit the following lines, which are needed by ClassWizard.
#if 0
BEGIN_MESSAGE_MAP(CUWorkProc, CSocket)
	//{{AFX_MSG_MAP(CUWorkProc)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()
#endif	// 0

/////////////////////////////////////////////////////////////////////////////
// CUWorkProc member functions

bool CUWorkProc::SetProcResultEnv(CUDBClient* pUDB, System_Config* pSC, LPCSTR period1, LPCSTR period2)
{
	bool bResult = true;
	pudb = pUDB;
	psc = pSC;
	sPeriod1 = period1;
	sPeriod2 = period2;

	// 휴일 자료 생성
	CreateHolidayInfo();

	// 특별 근무 자료 생성
	if(!CreateSpecialShiftList()) return false;

	return true;
}

bool CUWorkProc::CreateHolidayInfo()
{
	// 일단은 여기서 생성하고 향후 다시 처리해보자
	// 휴일은 최대 32개까지만 처리함.(떡을 칠걸)
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=psc->listHoliday.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)psc->listHoliday.GetAt(pos);
		if(pCN->pInfo == NULL) // 처음 생성
		{
			pCN->pInfo = (void*)malloc(sizeof(stHolidayInfo));
			if(pCN->pInfo == NULL)
			{
				strLastError = TDS_ERR_MEMORY;
				return false;
			}
			if(!MakeHolidayInfo((stHolidayInfo*)pCN->pInfo, pCN->code)) return false;
		}
		psc->listHoliday.GetNext(pos);
	}
	return true;
}

bool CUWorkProc::MakeHolidayInfo(stHolidayInfo* pHI, LPCSTR code)
{
	bool	bResult = true;
	pHI->holiCount = 0;
	CString strQ;
	strQ.Format("where C_Code = '%s'", code);
	
	char	d_holiday[5]; long l_holiday;
	BYTE retVal = pudb->dbFetchRead("iHoliday", 1, strQ,
		"C_Holiday", COL_CHAR, d_holiday, sizeof(d_holiday), &l_holiday);
	while(retVal == RSP_OK)
	{
		memset(d_holiday, 0x00, sizeof d_holiday);
		retVal = pudb->dbFetchGet();
		if(retVal == RSP_OK)
		{
			memcpy(&pHI->holiday[pHI->holiCount * 4], d_holiday, 4);
			pHI->holiCount++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		strLastError = pudb->ErrorString("[FR:iHoliday] Fail to get Holiday Info.!!!");
		bResult = false;
	}
	pudb->dbFetchEnd();
	
	return bResult;
}


bool CUWorkProc::CreateSpecialShiftList()
{
	RemoveSpecialShiftList(); // 일단 이전꺼 모두 삭제하고
	bool	bResult = true;
	CString strQ;
	strQ.Format("where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	
	long	d_uid;			long l_uid;
	char	d_workdate[10]; long l_workdate;
	char	d_shiftcode[5]; long l_shiftcode;

	BYTE retVal = pudb->dbFetchRead("wSpecialShift", 3, strQ,
		"L_UID", COL_LONG, &d_uid, sizeof(d_uid), &l_uid,
		"C_WorkDate", COL_CHAR, d_workdate, sizeof(d_workdate), &l_workdate,
		"C_ShiftCode", COL_CHAR, d_shiftcode, sizeof(d_shiftcode), &l_shiftcode);
	while(retVal == RSP_OK)
	{
		retVal = pudb->dbFetchGet();
		if(retVal == RSP_OK)
		{
			stSpecialShift	*pSS = (stSpecialShift*)malloc(sizeof stSpecialShift);
			if(pSS == NULL)
			{
				strLastError = TDS_ERR_MEMORY;
				bResult = false;
				break;
			}
			pSS->uid = d_uid;
			strcpy(pSS->workdate, d_workdate);
			strcpy(pSS->shiftcode, d_shiftcode);
			lstSpecShift.AddTail(pSS);
		}
	}
	if(retVal == RSP_ERROR)
	{
		strLastError = pudb->ErrorString("[FR:wSpecialShift] Fail to get Special Shift Info.!!!");
		bResult = false;
	}
	pudb->dbFetchEnd();
	
	return bResult;
}

void CUWorkProc::RemoveSpecialShiftList()
{
	stSpecialShift	*pSS;
	while(!lstSpecShift.IsEmpty())
	{
		pSS = (stSpecialShift*)lstSpecShift.RemoveTail();
		if(pSS != NULL) free(pSS);
	}
}

bool CUWorkProc::ProcessUndefinedWork(stEmployeInfo* pEI, BOOL fIgnore)
{
	bool bResult = true;

	// 기간중 제외기록 모두삭제
	if(!DeleteExceptRecord(pEI, sPeriod1, sPeriod2)) bResult = false;

	// 결과값 초기화
	ResetWorkResult();
	strcpy(wr.cShift, NONE_DEFINED2);
	strcpy(wr.nShift, ""); // 일단 이름 없이 처리 ==> 출력시 "미지정" 표시


	strcpy(wr.workDate, sPeriod1);
	while(wr.workDate <= sPeriod2)
	{
		// 고용기간내만 처리함(잔류 기록 삭제)
		// 사원 등록에서 고용기간 작업후 적용
		if((strcmp(wr.workDate, pei->dInclude) < 0) || (strcmp(wr.workDate, pei->dRetired) > 0))
		{
			// 잔류 기록 삭제
			if(!DeleteNotHiredResult(pei->uid, wr.workDate)) bResult = false;
			// 다음날로 이동
			GetDiffDate(wr.workDate, wr.workDate, 1);
			continue;
		}
		
		// 근태 결과 Database에 기록
		if(!WriteWorkResult(pei, wr, fIgnore)) bResult = false;

		GetDiffDate(wr.workDate, wr.workDate, 1);
	}	
	return bResult;
}

bool CUWorkProc::ProcResultOneEmploye(stEmployeInfo* pEI, BOOL fIgnore)
{
	bool bResult = true;
	pei = pEI;

	lstEvent.RemoveAll();

	// 해당 사원의 근태 정보 얻기
	stCodeName*	pCN = FindCodeNameWithCode(psc->listWork, pei->cWork);
	if(pCN == NULL) // 해당 근태 없으면 미지정자로 처리
	{
		strcpy(pei->cWork, NONE_DEFINED);
		strcpy(pei->nWork, ""); // 일단 이름 없이 처리 ==> 출력시 "미지정" 표시
	}

	if(!strcmp(pei->cWork, NONE_DEFINED)) // 근태 미지정자 처리
	{
		bResult = ProcessUndefinedWork(pEI, fIgnore);
		return bResult;
	}
	
	// 실제 근태 처리	
	pwd = (stWorkData*)pCN->pInfo;

	// 마지막 퇴근시간 Event List에 삽입
	if(!SetEventLastOutTime(pei, sPeriod1)) return false;
	// 처리기간 출입 기록을 모두 Event List에 삽입(기간 하루전 ~ 기간 다음날)
	if(!SetEventEnterRecord(pei, sPeriod1, sPeriod2)) return false;

	// 기간중 제외기록 모두삭제
	if(!DeleteExceptRecord(pei, sPeriod1, sPeriod2)) return false;

	// 기준일 날짜계산==>날짜 순환하며 근태 처리 시행
	long	step = GetDiffDays(pwd->BasicDay, sPeriod1);
	step = step % pwd->SpinCount;
	if(step < 0) step += pwd->SpinCount;
	// 주어진 기간동안 Looping
	strcpy(wr.workDate, sPeriod1);
	while(bResult && wr.workDate <= sPeriod2)
	{
		// 고용기간내만 처리함(잔류 기록 삭제)
		// 사원 등록에서 고용기간 작업후 적용
		if((strcmp(wr.workDate, pei->dInclude) < 0) || (strcmp(wr.workDate, pei->dRetired) > 0))
		{
			// 잔류 기록 삭제
			if(!DeleteNotHiredResult(pei->uid, wr.workDate)) return false;
			// 다음날로 이동
			GetDiffDate(wr.workDate, wr.workDate, 1);
			continue;
		}
		// 결과값 초기화
		ResetWorkResult();

		// Shift Data 얻기
		SetTodayShiftCode(pei->uid, pwd, step);
		pCN = FindCodeNameWithCode(psc->listShift, wr.cShift);
		
		if(pCN != NULL)	
		{
			strcpy(wr.nShift, pCN->name);
			psd = (stShiftData*)pCN->pInfo;

			// 출퇴근 시각 계산(외출, 중퇴 처리)
			if(!CalculateInOutTime()) return false;

			// 고정 Time Event 삽입(Except, Range)
			InsertExceptTimeEvent();

			// Shift 근무시간 계산(중간 제외시간 동시 처리)
			if(psd->MultiRange == 0) CalculateSingleRangeShiftTime();
			else CalculateMultiRangeShiftTime(); // 다중 구간 근무계산(Shift 별로 계산함)

			// 각 근무시간 계산(ShiftTime->WorkTime)
			CalculateWorkTime();


			// 근무시간에 따른 지급금액 계산
			CalulateWorkMoney(pei);

			// 근태 결과 Database에 기록
			if(!WriteWorkResult(pei, wr, fIgnore)) return false;

			// 이벤트 다시 정리함.(전날 이벤트 삭제, 날짜당기면서 근태관련 이벤트 삭제)
			ArrangeTimeEvent();
		}
		// 다음날 이동 ==> 당일 퇴근 전날 퇴근으로 이벤트 삽입
		long prevOutTime = wr.outtime - 1440;
		if(prevOutTime < 0) prevOutTime = 0;
		InsertNextTimeEvent(lstEvent, WE_PREVOUT, prevOutTime); // 전날 퇴근 삽입
		GetDiffDate(wr.workDate, wr.workDate, 1);
		step++;	if(step >= pwd->SpinCount) step = 0;
	}	

	// Free Event
	lstEvent.RemoveAll();
	return bResult;
}

// 주어진 출퇴근 시간을 기준으로 근무시간만 재산정함(출퇴근 시간 수정시 근무시간 재처리함)
bool CUWorkProc::ProcWorkTimeForModify(stEmployeInfo* pEI, LPCSTR strDate, long inTime, long outTime)
{
	bool bResult = true;
	pei = pEI;

	lstEvent.RemoveAll();

	// 해당 사원의 근태 정보 얻기
	stCodeName*	pCN = FindCodeNameWithCode(psc->listWork, pei->cWork);
	if(pCN == NULL) // 해당 근태 없으면 미지정자로 처리
	{
		strcpy(pei->cWork, NONE_DEFINED);
		strcpy(pei->nWork, ""); // 일단 이름 없이 처리 ==> 출력시 "미지정" 표시
	}

	if(!strcmp(pei->cWork, NONE_DEFINED)) // 근태 미지정자 처리
	{
		bResult = ProcessUndefinedWork(pEI, true);
		return bResult;
	}
	
	// 실제 근태 처리	
	pwd = (stWorkData*)pCN->pInfo;

	// 기준일 날짜계산==>날짜 순환하며 근태 처리 시행
	long	step = GetDiffDays(pwd->BasicDay, strDate);
	step = step % pwd->SpinCount;
	if(step < 0) step += pwd->SpinCount;
	
	strcpy(wr.workDate, strDate); 	// 지정된 날짜만 처리함

	// 결과값 초기화
	ResetWorkResult();

	// Shift Data 얻기
	SetTodayShiftCode(pei->uid, pwd, step);
	pCN = FindCodeNameWithCode(psc->listShift, wr.cShift);
	
	if(pCN != NULL)	
	{
		strcpy(wr.nShift, pCN->name);
		psd = (stShiftData*)pCN->pInfo;

		// 출퇴근 시각 셋팅
		if(!SetInOutTimeForModify(inTime, outTime)) return false;

		// 고정 Time Event 삽입(Except, Range)
		InsertExceptTimeEvent();

		// Shift 근무시간 계산(중간 제외시간 동시 처리)
		if(psd->MultiRange == 0) CalculateSingleRangeShiftTime();
		else CalculateMultiRangeShiftTime(); // 다중 구간 근무계산(Shift 별로 계산함)

		// 각 근무시간 계산(ShiftTime->WorkTime)
		CalculateWorkTime();


		// 근무시간에 따른 지급금액 계산
		CalulateWorkMoney(pei);

		wr.fmodify = 1; // 무조건 수정한것으로 기록

		// 근태 결과 Database에 기록
		if(!WriteWorkResult(pei, wr, true)) return false;
	}	

	// Free Event
	lstEvent.RemoveAll();
	return bResult;
}

void CUWorkProc::RemoveMultiRangeTimeEvent()
{	
	// 다중 출퇴근 구간과 관련된 삭제
	long	eVal;
	WORD	eType, eTime;

	POSITION	pos, oldpos = 0;
	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		eVal = (long)lstEvent.GetAt(pos);
		eType = HIWORD(eVal);
		eTime = LOWORD(eVal);

		// 출입기록은 하루씩 땡김(1440), 그외 이벤트 모두 삭제
		if( eType == WE_RANGE_IN || eType == WE_RANGE_OUT ||  // 구간 출퇴근
			eType == WE_RANGE_TM1 || eType == WE_RANGE_TM2 || // 구간 범위
			eType == WE_SHIFT_TM1 || eType == WE_SHIFT_TM2) // Shift 구간
		{
			lstEvent.RemoveAt(pos);
			pos = oldpos;
		}

		oldpos = pos;
		if(pos == 0) pos=lstEvent.GetHeadPosition();
		else lstEvent.GetNext(pos);
	}
}

void CUWorkProc::ArrangeTimeEvent()
{
	// 전날 퇴근 이벤트 삭제
	lstEvent.RemoveHead();

	long	eVal;
	WORD	eType, eTime;

	POSITION	pos, oldpos = 0;
	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		eVal = (long)lstEvent.GetAt(pos);
		eType = HIWORD(eVal);
		eTime = LOWORD(eVal);

		if(eTime < 1440) // 이전날짜 것 삭제
		{

			lstEvent.RemoveAt(pos);
			pos = oldpos;

		}
		else
		{
			// 출입기록은 하루씩 땡김(1440), 그외 이벤트 모두 삭제
			if(eType == WE_ENTER1 || eType == WE_ENTER2 || eType == WE_ENTER3 || eType == WE_ENTER4 || eType == WE_ENTER5)
			{
				eTime -= 1440;
				lstEvent.SetAt(pos, (void*)MAKELONG(eTime, eType));
			}
			else // 출입 기록외는 모두 삭제
			{
				lstEvent.RemoveAt(pos);
				pos = oldpos;
			}
		}
		oldpos = pos;
		if(pos == 0) pos=lstEvent.GetHeadPosition();
		else lstEvent.GetNext(pos);
	}
}

void CUWorkProc::SetTodayShiftCode(long uid, stWorkData* pwd, long step)
{
	memset(wr.cShift, 0x00, sizeof wr.cShift);
	// 특별 근무 코드 체크
	stSpecialShift* pSS = FindSpecialShift(lstSpecShift, uid, wr.workDate);
	if(pSS != NULL)
	{
		strcpy(wr.cShift, pSS->shiftcode);
		return;
	}

	// 공휴일 체크
	if(pwd->HoliCode != NONE_DEFINED)
	{
		stCodeName*	pCN = FindCodeNameWithCode(psc->listHoliday, pwd->HoliCode);
		if(pCN != NULL)
		{
			stHolidayInfo* pHI = (stHolidayInfo*)pCN->pInfo;
			for(int i=0; i<pHI->holiCount; i++)
			{
				if(!memcmp(&pHI->holiday[4*i], &wr.workDate[4], 4))
				{
					strcpy(wr.cShift, pwd->HoliShift);
					return;
				}
			}
		}
	}
	
	// 근태 근무 체크
	if(pwd != NULL)
	{
		strncpy(wr.cShift, &pwd->ShiftCode[2*step], 2);
		return;
	}

	// 미지정 설정
	strcpy(wr.cShift, NONE_DEFINED2);
	return;
}

stSpecialShift* CUWorkProc::FindSpecialShift(CPtrList& lst, long uid, LPCSTR wdate)
{
	stSpecialShift* pSS = NULL;
	POSITION	pos;
	for(pos=lst.GetHeadPosition(); pos != NULL; )
	{
		pSS = (stSpecialShift*)lst.GetAt(pos);
		if(uid == pSS->uid && !strcmp(wdate, pSS->workdate)) return pSS;
		lst.GetNext(pos);
	}
	return NULL;
}


// 출퇴근 시각 계산
bool CUWorkProc::CalculateInOutTime()
{
	bool bResult = true;
	// 출퇴근 범위 이벤트에 입력

	InsertPrevTimeEvent(lstEvent, WE_RANGETIME1, psd->RangeTime1);
	InsertNextTimeEvent(lstEvent, WE_RANGETIME2, psd->RangeTime2);

	long	eVal;
	WORD	eType, eTime;


	bool	bEnterFlag = false;
	long	prevout = 0;	// 전날 퇴근(0:전날퇴근전, 1:전날퇴근후==>이후 기록만 유효함)
	long	frange = 0;	// 처리 구간 내외(0:구간외:기록무시, 1:구간내:기록유효)
	long	exitin = -1, moutin = -1; // 외출, 중퇴 계산위한 시작시간(-1:계산중아님, 그외:계산시작시각==>제외구간 진행되고 있음)

	POSITION	pos;
	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		eVal = (long)lstEvent.GetAt(pos);
		eType = HIWORD(eVal);
		eTime = LOWORD(eVal);


		switch(eType)
		{
		case WE_PREVOUT:
			prevout = 1; // 전날 퇴근 확인 ==> 인자부터 오늘 근태 조진다.
			break;
		case WE_RANGETIME1: // 메인 출퇴근 시간대 시작
			frange = 1;
			break;
		case WE_RANGETIME2: // 메인 출퇴근 시간대 종료
			frange = 0;
			// 진행중인 외출/중퇴 종결처리
			if(exitin != -1)
			{ 
				if(!WriteExceptRecord(0, exitin, eTime)) bResult = false;
				InsertNextTimeEvent(lstEvent, WE_EXCEPT_EXIT_TM2, eTime); // 기록 제외(외출) 구간 종료 Time Event 삽입
				exitin = -1; 
			} 
			if(moutin != -1)
			{ 
				if(!WriteExceptRecord(1, moutin, eTime)) bResult = false;
				InsertNextTimeEvent(lstEvent, WE_EXCEPT_MOUT_TM2, eTime); // 기록 제외(중퇴) 구간 종료 Time Event 삽입
				moutin = -1; 
			}
			break;
		// 각 출입기록 처리(출퇴근 시간대 내에서만 처리, 아님 결근)
		case WE_ENTER1: // 출근
		case WE_ENTER2: // 퇴근
		case WE_ENTER3: // 일반
		case WE_ENTER4: // 외근
		case WE_ENTER5: // 귀사
			if(prevout == 0 || frange != 1) break; // 전날 퇴근이후 구간범위 내에서만 기록 유효함
			bEnterFlag = true; // 출퇴근 시간대에 뭔가 들어왔음
			if(psd->InOutMode == 0) // 모든 모드 호환사용
			{
				if(wr.intime == -1) wr.intime = eTime; // 처음 한번만 출근
				wr.outtime = eTime; // 퇴근은 계속 누적
			}
			else // 출퇴근 출입모드만 출퇴근 인정 (매우 타이트 하게 처리)
			{
				if(eType == WE_ENTER1) // 출근
				{
					if(wr.intime == -1) 
					{
						wr.intime = eTime; // 처음 한번만 출근						
						

					}
				}
				if(eType == WE_ENTER2) // 퇴근
				{
					wr.outtime = eTime; // 퇴근은 계속 누적
				}
			}
			// 기록 제외 구간 처리
			if(psd->ExceptExit == 1) // 외출 제외 처리 함
			{
				if(exitin != -1) // 외출중 ==> 복귀처리
				{
					if(psd->ExceptRtnMode == 0) // 모드혼용 ==> 무조건 복귀 처리
					{
						if(!WriteExceptRecord(0, exitin, eTime)) bResult = false;
						InsertNextTimeEvent(lstEvent, WE_EXCEPT_EXIT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
						exitin = -1;
					}
					else // 모드구분 ==> 복귀 모드에서만 취급
					{
						if(eType == WE_ENTER5)
						{
							if(!WriteExceptRecord(0, exitin, eTime)) bResult = false;
							InsertNextTimeEvent(lstEvent, WE_EXCEPT_EXIT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
							exitin = -1;
						}
					}
				}
				// 내부중이면서 외출기록 ==> 외출 구간 시작
				if(exitin == -1 && eType == WE_ENTER4)
				{ 
					InsertPrevTimeEvent(lstEvent, WE_EXCEPT_EXIT_TM1, eTime); // 기록 제외 구간 시작 Time Event 삽입(제외 시작은 앞쪽)
					exitin = eTime;
				}
			}
			if(psd->ExceptOut == 1) // 중간퇴근 제외 처리
			{
				if(moutin != -1) // 중간퇴근 중 ==> 재출근 처리
				{
					if(psd->ExceptInMode == 0) // 모드혼용 ==> 무조건 재출근 처리
					{
						if(!WriteExceptRecord(1, moutin, eTime)) bResult = false;
						InsertNextTimeEvent(lstEvent, WE_EXCEPT_MOUT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
						moutin = -1; 
					}
					else // 모드구분 ==> 출근 모드에서만 취급
					{
						if(eType == WE_ENTER1)
						{
							if(!WriteExceptRecord(1, moutin, eTime)) bResult = false;
							InsertNextTimeEvent(lstEvent, WE_EXCEPT_MOUT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
							moutin = -1; 
						}
					}
				}
				// 현재 내부에 있고 퇴근 기록 ==> 중간퇴근 처리
				if(moutin == -1 && eType == WE_ENTER2)
				{
					InsertPrevTimeEvent(lstEvent, WE_EXCEPT_MOUT_TM1, eTime); // 기록 제외 구간 시작 Time Event 삽입(제외 시작은 앞쪽)
					moutin = eTime; 
				}
			}
			break;
		}

		lstEvent.GetNext(pos);
	}

	// 출입흔적있으면 출퇴근 자동 처리 시행(결근시는 제외)
	if(bEnterFlag && psd->AutoInTime != -1)
	{
		if(wr.intime == -1 || wr.intime > psd->AutoInTime) wr.intime = psd->AutoInTime;
	}
	if(bEnterFlag && psd->AutoOutTime != -1)
	{
		if(wr.outtime == -1 || wr.outtime < psd->AutoOutTime) wr.outtime = psd->AutoOutTime;
	}

	// 출퇴근 시간 계산
	if(wr.intime != -1 && wr.outtime != -1) // 정상 출,퇴근
	{
		if(wr.outtime > wr.intime)
		{
			wr.complete = 1; // 완성
			wr.workState = 1; // 정상근무
		}
		else
		{
			wr.complete = 0; // 미완성
			wr.workState = 0; // 무시
		}
		// 지각 & 조퇴 처리
		if(psd->LateTime > -1 && wr.intime > psd->LateTime) // 지각 처리
		{
			wr.latetime = wr.intime - psd->LateTime;
		}
		if(psd->LackTime > -1 && wr.outtime < psd->LackTime) // 조퇴 처리
		{
			wr.lacktime = psd->LackTime - wr.outtime;
		}
	}
    else if(wr.intime == -1 && wr.outtime == -1) // 결근(출,퇴근 부재)
	{
		wr.complete = 1; // 완성
		if(psd->IgnoreAbsent == 0) wr.workState = 2; // 결근처리
		else wr.workState = 0; //결근 무시
	}
	else //하나라도 -1이면 비정상 처리
	{
		wr.complete = 0; // 미완성
		wr.workState = 0; // 무시
	}

	// 출퇴근 시각 이벤트 삽입
	if(wr.intime != -1) InsertPrevTimeEvent(lstEvent, WE_WORKIN, wr.intime); // 제일앞에 삽입
	if(wr.outtime != -1) InsertNextTimeEvent(lstEvent, WE_WORKOUT, wr.outtime); // 제일뒤에 삽입

	return true;
}

// 출퇴근 시각 설정(출퇴근 수정시만 적용)
bool CUWorkProc::SetInOutTimeForModify(long inTime, long outTime)
{
	bool bResult = true;

	wr.intime = inTime;
	wr.outtime = outTime;
	
	bool	bEnterFlag = false; // 일단 결근으로 시작
	if(wr.intime != -1 || wr.outtime != -1) bEnterFlag = true; // 출근 기록 있음

	// 출입흔적있으면 출퇴근 자동 처리 시행(결근시는 제외)
	if(bEnterFlag && psd->AutoInTime != -1)
	{
		if(wr.intime == -1 || wr.intime > psd->AutoInTime) wr.intime = psd->AutoInTime;
	}
	if(bEnterFlag && psd->AutoOutTime != -1)
	{
		if(wr.outtime == -1 || wr.outtime < psd->AutoOutTime) wr.outtime = psd->AutoOutTime;
	}

	// 출퇴근 시간 계산
	if(wr.intime != -1 && wr.outtime != -1) // 정상 출,퇴근
	{
		if(wr.outtime > wr.intime)
		{
			wr.complete = 1; // 완성
			wr.workState = 1; // 정상근무
		}
		else
		{
			wr.complete = 0; // 미완성
			wr.workState = 0; // 무시
		}
		// 지각 & 조퇴 처리
		if(psd->LateTime > -1 && wr.intime > psd->LateTime) // 지각 처리
		{
			wr.latetime = wr.intime - psd->LateTime;
		}
		if(psd->LackTime > -1 && wr.outtime < psd->LackTime) // 조퇴 처리
		{
			wr.lacktime = psd->LackTime - wr.outtime;
		}
	}
    else if(wr.intime == -1 && wr.outtime == -1) // 결근(출,퇴근 부재)
	{
		wr.complete = 1; // 완성
		if(psd->IgnoreAbsent == 0) wr.workState = 2; // 결근처리
		else wr.workState = 0; //결근 무시
	}
	else //하나라도 -1이면 비정상 처리
	{
		wr.complete = 0; // 미완성
		wr.workState = 0; // 무시
	}

	// 출퇴근 시각 이벤트 삽입
	if(wr.intime != -1) InsertPrevTimeEvent(lstEvent, WE_WORKIN, wr.intime); // 제일앞에 삽입
	if(wr.outtime != -1) InsertNextTimeEvent(lstEvent, WE_WORKOUT, wr.outtime); // 제일뒤에 삽입

	return true;
}

void CUWorkProc::InsertExceptTimeEvent()
{
	// 고정 제외 시간 이벤트 삽입(시작은 동시간앞쪽, 종료는 동시간 뒤쪽)
	if(psd->Except1tm1 != -1) InsertPrevTimeEvent(lstEvent, WE_EXCEPT1TM1, psd->Except1tm1);
	if(psd->Except1tm2 != -1) InsertNextTimeEvent(lstEvent, WE_EXCEPT1TM2, psd->Except1tm2);
	if(psd->Except2tm1 != -1) InsertPrevTimeEvent(lstEvent, WE_EXCEPT2TM1, psd->Except2tm1);
	if(psd->Except2tm2 != -1) InsertNextTimeEvent(lstEvent, WE_EXCEPT2TM2, psd->Except2tm2);
	if(psd->Except3tm1 != -1) InsertPrevTimeEvent(lstEvent, WE_EXCEPT3TM1, psd->Except3tm1);
	if(psd->Except3tm2 != -1) InsertNextTimeEvent(lstEvent, WE_EXCEPT3TM2, psd->Except3tm2);
	if(psd->Except4tm1 != -1) InsertPrevTimeEvent(lstEvent, WE_EXCEPT4TM1, psd->Except4tm1);
	if(psd->Except4tm2 != -1) InsertNextTimeEvent(lstEvent, WE_EXCEPT4TM2, psd->Except4tm2);
	if(psd->Except5tm1 != -1) InsertPrevTimeEvent(lstEvent, WE_EXCEPT5TM1, psd->Except5tm1);
	if(psd->Except5tm2 != -1) InsertNextTimeEvent(lstEvent, WE_EXCEPT5TM2, psd->Except5tm2);
}

void CUWorkProc::InsertShiftTimeEvent(stShiftDetail sf, WORD eType1, WORD eType2, long inTime, long outTime)
{
	if(sf.Work == 0 || sf.Type == 0) return; // 미지정

	if(sf.Type == 1) // 고정 구간 지정(tm1, tm2 지정)
	{
		InsertNextTimeEvent(lstEvent, eType1, sf.Time1);
		InsertNextTimeEvent(lstEvent, eType2, sf.Time2);
	}
	else if(sf.Type == 2) // 출근부터 퇴근까지(tm1, tm2 무시) ==> 출퇴근 시각으로 삽입
	{
		InsertNextTimeEvent(lstEvent, eType1, inTime);
		InsertNextTimeEvent(lstEvent, eType2, outTime);
	}
	else if(sf.Type == 3) // 출근후 tm1부터 tm2 동안 ==> tm1지정, tm1+tm2로 삽입
	{
		InsertNextTimeEvent(lstEvent, eType1, inTime + sf.Time1);
		InsertNextTimeEvent(lstEvent, eType2, inTime + sf.Time1 + sf.Time2);
	}
	return;
}

// 각 Shift별 근무시간만 산정함.
void CUWorkProc::CalculateSingleRangeShiftTime()
{
	if(wr.workState != 1 || wr.complete != 1) return; // 결근 or 비정상시 처리안함
	
	// Shift별 Time Event 삽입(미지정은 제외)
	if(psd->SF1.Work != 0) InsertShiftTimeEvent(psd->SF1, WE_SHIFT1TM1, WE_SHIFT1TM2, wr.intime, wr.outtime); // 제1 근무
	if(psd->SF2.Work != 0) InsertShiftTimeEvent(psd->SF2, WE_SHIFT2TM1, WE_SHIFT2TM2, wr.intime, wr.outtime); // 제2 근무
	if(psd->SF3.Work != 0) InsertShiftTimeEvent(psd->SF3, WE_SHIFT3TM1, WE_SHIFT3TM2, wr.intime, wr.outtime); // 제3 근무
	if(psd->SF4.Work != 0) InsertShiftTimeEvent(psd->SF4, WE_SHIFT4TM1, WE_SHIFT4TM2, wr.intime, wr.outtime); // 제4 근무
	if(psd->SF5.Work != 0) InsertShiftTimeEvent(psd->SF5, WE_SHIFT5TM1, WE_SHIFT5TM2, wr.intime, wr.outtime); // 제5 근무

	// 로컬변수 초기화
	long	finout = 0; // 출퇴근 구간 플레그(0:구간외, 1:구간내==>근무계산)
	long	fsh1 = 0, fsh2 = 0, fsh3 = 0, fsh4 = 0, fsh5 = 0; // 각 Shift 구간 적용 플레그 (0:미적용, 1:구간내)
	long	sh1in=-1, sh2in=-1, sh3in=-1, sh4in=-1, sh5in=-1;  // 구간별 계산위한 각 근무 시작시간(-1:계산중아님, 그외:계산시작시각)
	long	fex1 = 0, fex2 = 0, fex3 = 0, fex4 = 0, fex5 = 0; // 각 고정제외시간 구간 적용 플레그(0:미적용, 1:구간내)
	long	fexit = 0, fmout = 0; // 외출, 중간퇴근 구간 플레그(0:구간외, 1:구간내)

	long	eVal;
	WORD	eType, eTime;

	POSITION	pos;
	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		eVal = (long)lstEvent.GetAt(pos);
		eType = HIWORD(eVal);
		eTime = LOWORD(eVal);

		switch(eType)
		{
		case WE_WORKIN: // 출근
			finout = 1; // 출퇴근 구간 시작
			// 근무 계산 시작 조건맞으면
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
			{
				// 이미 시작된 근무 진행시작
				if(fsh1 == 1){ if(sh1in == -1) sh1in = eTime; if(sh1tm1 == -1) sh1tm1 = eTime; }
				if(fsh2 == 1){ if(sh2in == -1) sh2in = eTime; if(sh2tm1 == -1) sh2tm1 = eTime; }
				if(fsh3 == 1){ if(sh3in == -1) sh3in = eTime; if(sh3tm1 == -1) sh3tm1 = eTime; }
				if(fsh4 == 1){ if(sh4in == -1) sh4in = eTime; if(sh4tm1 == -1) sh4tm1 = eTime; }
				if(fsh5 == 1){ if(sh5in == -1) sh5in = eTime; if(sh5tm1 == -1) sh5tm1 = eTime; }
			}
			break;
		case WE_WORKOUT: // 퇴근
			finout = 0; // 출퇴근 구간 종료
			// 진행중인 근무시간 종결처리
			if(sh1in != -1) { sh1time += (eTime - sh1in); sh1in = -1; sh1tm2 = eTime; } // Shift 1
			if(sh2in != -1) { sh2time += (eTime - sh2in); sh2in = -1; sh2tm2 = eTime; } // Shift 2
			if(sh3in != -1) { sh3time += (eTime - sh3in); sh3in = -1; sh3tm2 = eTime; } // Shift 3
			if(sh4in != -1) { sh4time += (eTime - sh4in); sh4in = -1; sh4tm2 = eTime; } // Shift 4
			if(sh5in != -1) { sh5time += (eTime - sh5in); sh5in = -1; sh5tm2 = eTime; } // Shift 5
			break;
		case WE_SHIFT1TM1: // Shift 1 시작
			fsh1 = 1; 
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
			{ if(sh1in == -1) sh1in = eTime; if(sh1tm1 == -1) sh1tm1 = eTime; }			
			break;
		case WE_SHIFT2TM1: // Shift 2 시작
			fsh2 = 1; 
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
			{ if(sh2in == -1) sh2in = eTime; if(sh2tm1 == -1) sh2tm1 = eTime; }
			break;
		case WE_SHIFT3TM1: // Shift 3 시작
			fsh3 = 1; 
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
			{ if(sh3in == -1) sh3in = eTime; if(sh3tm1 == -1) sh3tm1 = eTime; }
			break;
		case WE_SHIFT4TM1: // Shift 4 시작
			fsh4 = 1; 
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
			{ if(sh4in == -1) sh4in = eTime; if(sh4tm1 == -1) sh4tm1 = eTime; }
			break;
		case WE_SHIFT5TM1: // Shift 5 시작
			fsh5 = 1; 
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
			{ if(sh5in == -1) sh5in = eTime; if(sh5tm1 == -1) sh5tm1 = eTime; }
			break;
		case WE_SHIFT1TM2: // Shift 1 종료
			fsh1 = 0; 
			if(sh1in != -1) { sh1time += (eTime - sh1in); sh1in = -1; sh1tm2 = eTime; }
			break;
		case WE_SHIFT2TM2: // Shift 2 종료
			fsh2 = 0; 
			if(sh2in != -1) { sh2time += (eTime - sh2in); sh2in = -1; sh2tm2 = eTime; }
			break;
		case WE_SHIFT3TM2: // Shift 3 종료
			fsh3 = 0; 
			if(sh3in != -1) { sh3time += (eTime - sh3in); sh3in = -1; sh3tm2 = eTime; }
			break;
		case WE_SHIFT4TM2: // Shift 4 종료
			fsh4 = 0; 
			if(sh4in != -1) { sh4time += (eTime - sh4in); sh4in = -1; sh4tm2 = eTime; }
			break;
		case WE_SHIFT5TM2: // Shift 5 종료
			fsh5 = 0; 
			if(sh5in != -1) { sh5time += (eTime - sh5in); sh5in = -1; sh5tm2 = eTime; }
			break;
		case WE_EXCEPT_EXIT_TM1: // 기록제외(외출) 시작
		case WE_EXCEPT_MOUT_TM1: // 기록제외(중퇴) 시작
		case WE_EXCEPT1TM1: // 제외 1 시작
		case WE_EXCEPT2TM1: // 제외 2 시작
		case WE_EXCEPT3TM1: // 제외 3 시작
		case WE_EXCEPT4TM1: // 제외 4 시작
		case WE_EXCEPT5TM1: // 제외 5 시작
			if(eType == WE_EXCEPT_EXIT_TM1) fexit = 1;
			if(eType == WE_EXCEPT_MOUT_TM1) fmout = 1;
			if(eType == WE_EXCEPT1TM1) fex1 = 1;
			if(eType == WE_EXCEPT2TM1) fex2 = 1;
			if(eType == WE_EXCEPT3TM1) fex3 = 1;
			if(eType == WE_EXCEPT4TM1) fex4 = 1;
			if(eType == WE_EXCEPT5TM1) fex5 = 1;
			// 진행중인 근무계산 무조건 중단
			if(sh1in != -1) { sh1time += (eTime - sh1in); sh1in = -1; sh1tm2 = eTime; }
			if(sh2in != -1) { sh2time += (eTime - sh2in); sh2in = -1; sh2tm2 = eTime; }
			if(sh3in != -1) { sh3time += (eTime - sh3in); sh3in = -1; sh3tm2 = eTime; }
			if(sh4in != -1) { sh4time += (eTime - sh4in); sh4in = -1; sh4tm2 = eTime; }
			if(sh5in != -1) { sh5time += (eTime - sh5in); sh5in = -1; sh5tm2 = eTime; }
			break;
		case WE_EXCEPT_EXIT_TM2: // 기록제외(외출) 종료
		case WE_EXCEPT_MOUT_TM2: // 기록제외(중퇴) 종료
		case WE_EXCEPT1TM2: // 제외 1 종료
		case WE_EXCEPT2TM2: // 제외 2 종료
		case WE_EXCEPT3TM2: // 제외 3 종료
		case WE_EXCEPT4TM2: // 제외 4 종료
		case WE_EXCEPT5TM2: // 제외 5 종료
			if(eType == WE_EXCEPT_EXIT_TM2) fexit = 0;
			if(eType == WE_EXCEPT_MOUT_TM2) fmout = 0;
			if(eType == WE_EXCEPT1TM2) fex1 = 0;
			if(eType == WE_EXCEPT2TM2) fex2 = 0;
			if(eType == WE_EXCEPT3TM2) fex3 = 0;
			if(eType == WE_EXCEPT4TM2) fex4 = 0;
			if(eType == WE_EXCEPT5TM2) fex5 = 0;
			// 중단된 근무 계산 다시 시작함
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
			{
				if(fsh1 == 1){ if(sh1in == -1) sh1in = eTime; if(sh1tm1 == -1) sh1tm1 = eTime; }
				if(fsh2 == 1){ if(sh2in == -1) sh2in = eTime; if(sh2tm1 == -1) sh2tm1 = eTime; }
				if(fsh3 == 1){ if(sh3in == -1) sh3in = eTime; if(sh3tm1 == -1) sh3tm1 = eTime; }
				if(fsh4 == 1){ if(sh4in == -1) sh4in = eTime; if(sh4tm1 == -1) sh4tm1 = eTime; }
				if(fsh5 == 1){ if(sh5in == -1) sh5in = eTime; if(sh5tm1 == -1) sh5tm1 = eTime; }
			}
			break;
		}
		lstEvent.GetNext(pos);
	}
}

// 먼저 해당 Shift 구간에 대한 출퇴근 기록 생성하고 나서 근무시간 계산함.
void CUWorkProc::CalculateMultiRangeShiftTime()
{
	// 처리순서 : 각 Shift 별 출퇴근 계산 ==> 각 Shift 별 근무시간 계산 ==> 구간 처리 관련 이벤트 삭제
	if(psd->SF1.Work != 0 && psd->SF1.Type != 0)
	{
		CalculateShiftRangeInOutTime(psd->SF1, sh1tm1, sh1tm2);
		sh1time = CalculateShiftRangeShiftTime(psd->SF1, sh1tm1, sh1tm2);
		RemoveMultiRangeTimeEvent(); 
	}
	if(psd->SF2.Work != 0 && psd->SF2.Type != 0)
	{
		CalculateShiftRangeInOutTime(psd->SF2, sh2tm1, sh2tm2);
		sh2time = CalculateShiftRangeShiftTime(psd->SF2, sh2tm1, sh2tm2);
		RemoveMultiRangeTimeEvent(); 
	}
	if(psd->SF3.Work != 0 && psd->SF3.Type != 0)
	{
		CalculateShiftRangeInOutTime(psd->SF3, sh3tm1, sh3tm2);
		sh3time = CalculateShiftRangeShiftTime(psd->SF3, sh3tm1, sh3tm2);
		RemoveMultiRangeTimeEvent(); 
	}
	if(psd->SF4.Work != 0 && psd->SF4.Type != 0)
	{
		CalculateShiftRangeInOutTime(psd->SF4, sh4tm1, sh4tm2);
		sh4time = CalculateShiftRangeShiftTime(psd->SF4, sh4tm1, sh4tm2);
		RemoveMultiRangeTimeEvent(); 
	}
	if(psd->SF5.Work != 0 && psd->SF5.Type != 0)
	{
		CalculateShiftRangeInOutTime(psd->SF5, sh5tm1, sh5tm2);
		sh5time = CalculateShiftRangeShiftTime(psd->SF5, sh5tm1, sh5tm2);
		RemoveMultiRangeTimeEvent(); 
	}
}

// 각 Shift별 구간에 다른 출퇴근 시간 산정함
void CUWorkProc::CalculateShiftRangeInOutTime(stShiftDetail sf, long& inTime, long& outTime)
{
	inTime = outTime = -1; // 구간 출퇴근 시간 초기화

	// 구간 Time Event 삽입
	long	rangetime1, rangetime2;
	if(sf.Range == 0){ rangetime1 = psd->RangeTime1; rangetime2 = psd->RangeTime2; }
	else if(sf.Range == 1){ rangetime1 = psd->Range1tm1; rangetime2 = psd->Range1tm2; }
	else if(sf.Range == 2){ rangetime1 = psd->Range2tm1; rangetime2 = psd->Range2tm2; }
	else if(sf.Range == 3){ rangetime1 = psd->Range3tm1; rangetime2 = psd->Range3tm2; }
	else if(sf.Range == 4){ rangetime1 = psd->Range4tm1; rangetime2 = psd->Range4tm2; }
	InsertPrevTimeEvent(lstEvent, WE_RANGE_TM1, rangetime1);
	InsertNextTimeEvent(lstEvent, WE_RANGE_TM2, rangetime2);

	// 로컬변수 초기화
	long	prevout = 0;	// 전날 퇴근(0:전날퇴근전, 1:전날퇴근후==>기록 유효함)
	long	frange = 0;		// 처리 구간 내외(0:구간외:기록무시, 1:구간내:기록유효)
	long	eVal;
	WORD	eType, eTime;

	POSITION	pos;
	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		eVal = (long)lstEvent.GetAt(pos);
		eType = HIWORD(eVal);
		eTime = LOWORD(eVal);

		switch(eType)
		{
		case WE_PREVOUT:
			prevout = 1; // 전날 퇴근 확인 ==> 이후 기록만 유효함.
			break;
		case WE_RANGE_TM1:
			frange = 1;
			break;
		case WE_RANGE_TM2:
			frange = 0;
			break;
		case WE_WORKIN:	// 구간내의 메인 출근 ==> 출근 기록 있는것으로 취급
			if(prevout == 0 || frange != 1) break;
			if(inTime == -1) inTime = eTime; // 최초 한번만 출근 처리
			break;
		case WE_WORKOUT:// 구간내의 메인 퇴근 ==> 퇴근 기록 있는것으로 취급
			if(prevout == 0 || frange != 1) break;
			outTime = eTime;
			break;
		case WE_ENTER1: // 출근
		case WE_ENTER2: // 퇴근
		case WE_ENTER3: // 일반
		case WE_ENTER4: // 외출
		case WE_ENTER5: // 복귀
			if(prevout == 0 || frange != 1) break; // 전날 퇴근이후 구간범위 내에서만 기록 유효함
			if(psd->InOutMode == 0) // 모든 모드 호환사용
			{
				if(inTime == -1) inTime = eTime; // 최초 한번만 출근 처리
				outTime = eTime; // 퇴근은 누적처리
			}
			else // 출퇴근 출입모드만 출퇴근 인정 (매우 타이트 하게 처리)
			{
				if(eType == WE_ENTER1) // 출근
				{
					if(inTime == -1) inTime = eTime; // 최초 한번만 출근 처리
				}
				if(eType == WE_ENTER2) // 퇴근
				{
					outTime = eTime; // 퇴근은 누적처리
				}
			}
			break;
		}
		lstEvent.GetNext(pos);
	}
	
	if(sf.AutoOut && inTime != -1 && outTime == -1) // 출근만 있고 퇴근없음 ==> 자동 퇴근처리
	{
		if(sf.Type == 1) // 고정 구간 ==> 구간 종료를 자동퇴근 처리
			outTime = sf.Time2;
		else if(sf.Type == 2)  // 출퇴근 구간동안 ==> 구간 종료를 자동퇴근 처리
			outTime = rangetime2;
		else if(sf.Type == 3) // 출근후 tm1부터 tm2 동안 ==> 출근후 tm1 + tm2를 자동퇴근 처리
			outTime = inTime + sf.Time1 + sf.Time2;
	}

	// 구간 출퇴근 기록 이벤트 삽입
	if(inTime != -1) InsertPrevTimeEvent(lstEvent, WE_RANGE_IN, inTime);
	if(outTime != -1) InsertPrevTimeEvent(lstEvent, WE_RANGE_OUT, outTime);
	
	if(inTime == -1 && outTime == -1) // 결근
	{
		if(psd->IgnoreAbsent == 0) wr.workState = 2; //결근 처리
	}
	else if(inTime != -1 && outTime != -1) // 출근
	{
		if(outTime > inTime) // 정상 출근 ==> 지각/조퇴체크
		{
			if(sf.Type == 1) //고정구간만 지각/조퇴 정산
			{
				if(inTime > sf.Time1) wr.latetime += (inTime - sf.Time1);
				if(outTime < sf.Time2) wr.lacktime += (sf.Time2 - outTime);
			}
			else if(sf.Type == 3) // 출근후 tm1부터 tm2 동안 ==> 퇴근만 조퇴처리
			{
				if(outTime < (inTime + sf.Time2)) wr.lacktime += ((inTime + sf.Time2) - outTime);
			}
		}
		else
		{
			wr.complete = 0; // 미완성
		}
	}
	else // 미완성
	{
		wr.complete = 0; // 미완성
	}
}

// 먼저 해당 Shift 구간에 대한 출퇴근 기록 생성하고 나서 근무시간 계산함.
long CUWorkProc::CalculateShiftRangeShiftTime(stShiftDetail sf, long inTime, long outTime)
{
	if(inTime == -1 || outTime == -1 || (outTime - inTime) <= 0) return 0; // 출퇴근 미완성시 처리없음

	long	workTime = 0;
	// 해당 Shift Time Event 삽입
	if(sf.Work != 0) InsertShiftTimeEvent(sf, WE_SHIFT_TM1, WE_SHIFT_TM2, inTime, outTime);

	// 로컬변수 초기화
	long	prevout = 0;	// 전날 퇴근(0:전날퇴근전, 1:전날퇴근후==>기록 유효함)
	long	finout = 0;		// 출퇴근 구간 플레그(0:구간외, 1:구간내==>근무계산)
	long	fshift = 0;		// Shift 구간 적용 플레그 (0:미적용, 1:구간내)
	long	fexit = 0, fmout = 0; // 외출, 중간퇴근 구간 플레그(0:구간외, 1:구간내)
	long	fex1 = 0, fex2 = 0, fex3 = 0, fex4 = 0, fex5 = 0; // 각 고정제외시간 구간 적용 플레그(0:미적용, 1:구간내)
	long	shiftin = -1;	// Shift 근무 계산위한 시작시간(-1:계산중아님, 그외:계산시작시각)

	long	eVal;
	WORD	eType, eTime;

	POSITION	pos;
	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		eVal = (long)lstEvent.GetAt(pos);
		eType = HIWORD(eVal);
		eTime = LOWORD(eVal);

		switch(eType)
		{
		case WE_PREVOUT:
			prevout = 1; // 전날 퇴근 확인 ==> 이후 기록만 유효함.
			break;
		case WE_RANGE_IN: // 구간내 근무 시작
			finout = 1; // 출퇴근 구간 시작
			// 근무 계산 시작 조건맞으면
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
			{
				if(fshift == 1) // 이미 시작된 근무 진행시작
				{
					if(shiftin == -1) shiftin = eTime;
				}
			}
			break;
		case WE_RANGE_OUT: // 구간내 근무 종료
			finout = 0; // 출퇴근 구간 종료
			// 구간 종료 근무 계산 종료 처리
			if(shiftin != -1)
			{
				workTime += (eTime - shiftin);
				shiftin = -1;
			}
			break;
		case WE_SHIFT_TM1: // Shift 시작
			fshift = 1;
			// 조건 맞으면 근무시간 계산진행
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
			{
				if(fshift == 1) // 이미 시작된 근무 진행시작
				{
					if(shiftin == -1) shiftin = eTime;
				}
			}						
			break;
		case WE_SHIFT_TM2: // Shift 종료
			fshift = 0;
			// 근무 계산 종료 처리
			if(shiftin != -1) { workTime += (eTime - shiftin); shiftin = -1; }
			break;
		case WE_EXCEPT_EXIT_TM1: // 기록제외(외출) 시작
		case WE_EXCEPT_MOUT_TM1: // 기록제외(중퇴) 시작
		case WE_EXCEPT1TM1: // 제외 1 시작
		case WE_EXCEPT2TM1: // 제외 2 시작
		case WE_EXCEPT3TM1: // 제외 3 시작
		case WE_EXCEPT4TM1: // 제외 4 시작
		case WE_EXCEPT5TM1: // 제외 5 시작
			if(eType == WE_EXCEPT_EXIT_TM1) fexit = 1;
			if(eType == WE_EXCEPT_MOUT_TM1) fmout = 1;
			if(eType == WE_EXCEPT1TM1) fex1 = 1;
			if(eType == WE_EXCEPT2TM1) fex2 = 1;
			if(eType == WE_EXCEPT3TM1) fex3 = 1;
			if(eType == WE_EXCEPT4TM1) fex4 = 1;
			if(eType == WE_EXCEPT5TM1) fex5 = 1;
			// 진행중인 근무계산 무조건 중단(임시 중단)
			if(shiftin != -1) { workTime += (eTime - shiftin); shiftin = -1; }
			break;
		case WE_EXCEPT_EXIT_TM2: // 기록제외(외출) 종료
		case WE_EXCEPT_MOUT_TM2: // 기록제외(중퇴) 종료
		case WE_EXCEPT1TM2: // 제외 1 종료
		case WE_EXCEPT2TM2: // 제외 2 종료
		case WE_EXCEPT3TM2: // 제외 3 종료
		case WE_EXCEPT4TM2: // 제외 4 종료
		case WE_EXCEPT5TM2: // 제외 5 종료
			if(eType == WE_EXCEPT_EXIT_TM2) fexit = 0;
			if(eType == WE_EXCEPT_MOUT_TM2) fmout = 0;
			if(eType == WE_EXCEPT1TM2) fex1 = 0;
			if(eType == WE_EXCEPT2TM2) fex2 = 0;
			if(eType == WE_EXCEPT3TM2) fex3 = 0;
			if(eType == WE_EXCEPT4TM2) fex4 = 0;
			if(eType == WE_EXCEPT5TM2) fex5 = 0;
			// 조건 맞으면 계산중인 근무 다시 진행 처리
			if(finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
			{
				if(fshift == 1) // 이미 시작된 근무 진행시작
				{
					if(shiftin == -1) shiftin = eTime;
				}
			}						
			break;
		}
		lstEvent.GetNext(pos);
	}
	return workTime;
}

void CUWorkProc::CalculateWorkTime()
{
	// 각 Shift 조건 처리
	sh1time = CompleteShiftTime(psd->SF1, sh1time);
	sh2time = CompleteShiftTime(psd->SF2, sh2time);
	sh3time = CompleteShiftTime(psd->SF3, sh3time);
	sh4time = CompleteShiftTime(psd->SF4, sh4time);
	sh5time = CompleteShiftTime(psd->SF5, sh5time);

	// 각 Shift 근무시간 WorkTime으로 전환
	ShiftTimeToWorkTime(psd->SF1, sh1tm1, sh1tm2, sh1time);
	ShiftTimeToWorkTime(psd->SF2, sh2tm1, sh2tm2, sh2time);
	ShiftTimeToWorkTime(psd->SF3, sh3tm1, sh3tm2, sh3time);
	ShiftTimeToWorkTime(psd->SF4, sh4tm1, sh4tm2, sh4time);
	ShiftTimeToWorkTime(psd->SF5, sh5tm1, sh5tm2, sh5time);

	
	// 각 근무시간 조건처리(할증 등) 후 근태시간완성
	wr.wt1time = CompleteWorkTime(pwd->WT1, wr.wt1time);
	wr.wt2time = CompleteWorkTime(pwd->WT2, wr.wt2time);
	wr.wt3time = CompleteWorkTime(pwd->WT3, wr.wt3time);
	wr.wt4time = CompleteWorkTime(pwd->WT4, wr.wt4time);
	wr.wt5time = CompleteWorkTime(pwd->WT5, wr.wt5time);
	wr.wt6time = CompleteWorkTime(pwd->WT6, wr.wt6time);
	
}

long CUWorkProc::CompleteShiftTime(stShiftDetail sf, long shTime)
{
	long	tm;
	// 시간 단위 처리
	if(sf.Unit == 1) {tm = (shTime / 10) * 10;}// 10분 버림
	else if(sf.Unit == 2) {tm = shTime + 5; tm = (tm / 10) * 10;}// 10분 반올림
	else if(sf.Unit == 3) {tm = (shTime / 30) * 30;}// 30분 버림
	else if(sf.Unit == 4) {tm = shTime + 15;tm = (tm / 30) * 30;}// 30분 반올림
	else if(sf.Unit == 5) {tm = (shTime / 60) * 60;}// 60분 버림
	else if(sf.Unit == 6) {tm = shTime + 30;tm = (tm / 60) * 60;}// 60분 반올림
	else if(sf.Unit == 7) {tm = (shTime / 15) * 15;}// 15분 버림
	else if(sf.Unit == 8) {tm = shTime + 7;tm = (tm / 15) * 15;}// 15분 반올림
	else {tm = shTime;}// 분처리

	// 최소. 최대 처리
	if(tm < sf.Min) tm = 0; // 최소값 처리
	if(tm > sf.Max) tm = sf.Max; // 최대값 처리
	tm = tm * ((double)sf.Rate / 100.0); // 할증 처리
	return tm;
}

void CUWorkProc::ShiftTimeToWorkTime(stShiftDetail sf, long shIn, long shOut, long shTime)
{
	long lateTime, lackTime;
	switch(sf.Work)
	{
	case 0: // 미지정
		break;
	case 1: // WorkTime1
		if(wr.wt1in == -1) wr.wt1in = shIn;		// 없으면 무조건 넣고
		else wr.wt1in = min(wr.wt1in, shIn);	// 있으면 먼저값 적용
		if(wr.wt1out == -1) wr.wt1out = shOut;	// 없으면 무조건 넣고
		else wr.wt1out = max(wr.wt1out, shOut);	// 있으면 나중값 적용 
		wr.wt1time += shTime;
		if(sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
		{
			if(shIn != -1) // 출근처리
			{
				lateTime = shIn - sf.Time1;
				if(lateTime > 0) wr.wt1late += lateTime;
			}
			if(shOut != -1) // 퇴근처리
			{
				lackTime = sf.Time2 - shOut;
				if(lackTime > 0) wr.wt1lack += lackTime;
			}
		}
		break;
	case 2: // WorkTime2
		if(wr.wt2in == -1) wr.wt2in = shIn;		// 없으면 무조건 넣고
		else wr.wt2in = min(wr.wt2in, shIn);	// 있으면 먼저값 적용
		if(wr.wt2out == -1) wr.wt2out = shOut;	// 없으면 무조건 넣고
		else wr.wt2out = max(wr.wt2out, shOut);	// 있으면 나중값 적용 
		wr.wt2time += shTime;
		if(sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
		{
			if(shIn != -1) // 출근처리
			{
				lateTime = shIn - sf.Time1;
				if(lateTime > 0) wr.wt2late += lateTime;
			}
			if(shOut != -1) // 퇴근처리
			{
				lackTime = sf.Time2 - shOut;
				if(lackTime > 0) wr.wt2lack += lackTime;
			}
		}
		break;
	case 3: // WorkTime3
		if(wr.wt3in == -1) wr.wt3in = shIn;		// 없으면 무조건 넣고
		else wr.wt3in = min(wr.wt3in, shIn);	// 있으면 먼저값 적용
		if(wr.wt3out == -1) wr.wt3out = shOut;	// 없으면 무조건 넣고
		else wr.wt3out = max(wr.wt3out, shOut);	// 있으면 나중값 적용 
		wr.wt3time += shTime;
		if(sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
		{
			if(shIn != -1) // 출근처리
			{
				lateTime = shIn - sf.Time1;
				if(lateTime > 0) wr.wt3late += lateTime;
			}
			if(shOut != -1) // 퇴근처리
			{
				lackTime = sf.Time2 - shOut;
				if(lackTime > 0) wr.wt3lack += lackTime;
			}
		}
		break;
	case 4: // WorkTime4
		if(wr.wt4in == -1) wr.wt4in = shIn;		// 없으면 무조건 넣고
		else wr.wt4in = min(wr.wt4in, shIn);	// 있으면 먼저값 적용
		if(wr.wt4out == -1) wr.wt4out = shOut;	// 없으면 무조건 넣고
		else wr.wt4out = max(wr.wt4out, shOut);	// 있으면 나중값 적용 
		wr.wt4time += shTime;
		if(sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
		{
			if(shIn != -1) // 출근처리
			{
				lateTime = shIn - sf.Time1;
				if(lateTime > 0) wr.wt4late += lateTime;
			}
			if(shOut != -1) // 퇴근처리
			{
				lackTime = sf.Time2 - shOut;
				if(lackTime > 0) wr.wt4lack += lackTime;
			}
		}
		break;
	case 5: // WorkTime5
		if(wr.wt5in == -1) wr.wt5in = shIn;		// 없으면 무조건 넣고
		else wr.wt5in = min(wr.wt5in, shIn);	// 있으면 먼저값 적용
		if(wr.wt5out == -1) wr.wt5out = shOut;	// 없으면 무조건 넣고
		else wr.wt5out = max(wr.wt5out, shOut);	// 있으면 나중값 적용 
		wr.wt5time += shTime;
		if(sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
		{
			if(shIn != -1) // 출근처리
			{
				lateTime = shIn - sf.Time1;
				if(lateTime > 0) wr.wt5late += lateTime;
			}
			if(shOut != -1) // 퇴근처리
			{
				lackTime = sf.Time2 - shOut;
				if(lackTime > 0) wr.wt5lack += lackTime;
			}
		}
		break;
	case 6: // WorkTime6
		if(wr.wt6in == -1) wr.wt6in = shIn;		// 없으면 무조건 넣고
		else wr.wt6in = min(wr.wt6in, shIn);	// 있으면 먼저값 적용
		if(wr.wt6out == -1) wr.wt6out = shOut;	// 없으면 무조건 넣고
		else wr.wt6out = max(wr.wt6out, shOut);	// 있으면 나중값 적용 
		wr.wt6time += shTime;
		if(sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
		{
			if(shIn != -1) // 출근처리
			{
				lateTime = shIn - sf.Time1;
				if(lateTime > 0) wr.wt6late += lateTime;
			}
			if(shOut != -1) // 퇴근처리
			{
				lackTime = sf.Time2 - shOut;
				if(lackTime > 0) wr.wt6lack += lackTime;
			}
		}
		break;
	}
	return;
}

long CUWorkProc::CompleteWorkTime(stWorkTimeDetail wd, long wTime)
{
	long	tm;
	// 시간 단위 처리
	if(wd.Unit == 1) {tm = (wTime / 10) * 10;}// 10분 버림
	else if(wd.Unit == 2) {tm = wTime + 5; tm = (tm / 10) * 10;}// 10분 반올림
	else if(wd.Unit == 3) {tm = (wTime / 30) * 30;}// 30분 버림
	else if(wd.Unit == 4) {tm = wTime + 15;tm = (tm / 30) * 30;}// 30분 반올림
	else if(wd.Unit == 5) {tm = (wTime / 60) * 60;}// 60분 버림
	else if(wd.Unit == 6) {tm = wTime + 30;tm = (tm / 60) * 60;}// 60분 반올림
	else if(wd.Unit == 7) {tm = (wTime / 15) * 15;}// 15분 버림
	else if(wd.Unit == 8) {tm = wTime + 7;tm = (tm / 15) * 15;}// 15분 반올림
	else {tm = wTime;}// 분처리
	
	// 추가, 공제처리
	if(tm >= wd.AddCondi) tm += wd.AddTime;
	if(tm >= wd.DelCondi)
	{
		tm -= wd.DelTime;		
	}
	if(tm < 0) tm = 0;

	// 최소. 최대 처리
	if(tm < wd.Min) tm = 0; // 최소 처리
	if(tm > wd.Max) tm = wd.Max; // 최대 처리
	tm = tm * ((double)wd.Rate / 100.0); // 할증 처리
	return tm;
}

bool CUWorkProc::WriteExceptRecord(long exType, long extm1, long extm2)
{
	bool bResult = true;

	long	exTime = extm2 - extm1;
	if(exTime == 0) return true; // 외출 기록으로 근무 종료시

	long	longLen = 4;
	BYTE retVal = pudb->dbRecordWrite("wExceptRecord", 16,
					"L_UID", COL_LONG, &pei->uid, longLen,
					"C_Name", COL_VCHAR, pei->name, strlen(pei->name),
					"C_Unique", COL_VCHAR, pei->unique, strlen(pei->unique),
					"C_OfficeCode", COL_CHAR, pei->cOffice, strlen(pei->cOffice),
					"C_OfficeName", COL_VCHAR, pei->nOffice, strlen(pei->nOffice),
					"C_PostCode", COL_CHAR, pei->cPost, strlen(pei->cPost),
					"C_PostName", COL_VCHAR, pei->nPost, strlen(pei->nPost),
					"C_StaffCode", COL_CHAR, pei->cStaff, strlen(pei->cStaff),
					"C_StaffName", COL_VCHAR, pei->nStaff, strlen(pei->nStaff),
					"C_WorkDate", COL_CHAR, wr.workDate, strlen(wr.workDate),
					"C_ShiftCode", COL_CHAR, wr.cShift, strlen(wr.cShift),
					"C_ShiftName", COL_VCHAR, wr.nShift, strlen(wr.nShift),
					"L_ExceptType", COL_LONG, &exType, longLen,
					"L_ExceptTM1", COL_LONG, &extm1, longLen,
					"L_ExceptTM2", COL_LONG, &extm2, longLen,
					"L_ExceptTime", COL_LONG, &exTime, longLen);
	if(retVal != RSP_OK)
	{
		strLastError = pudb->ErrorString("[W:wExceptRecord] Fail to write Except_Record.!!!");
		bResult = false;
	}
	return bResult;
}

bool CUWorkProc::DeleteNotHiredResult(long uid, LPCSTR wdate)
{
	bool bResult = true;
	CString strQ;
	strQ.Format("where L_UID = %d and C_WorkDate = '%s'", uid, wdate);
	BYTE retVal = pudb->dbRecordDelete("wWorkResult", strQ);
	if(retVal != RSP_OK)
	{
		strLastError = pudb->ErrorString("[D:wWorkResult] Fail to Delete Not_Hired_Record.!!!");
		bResult = false;
	}
	return bResult;	
}

bool CUWorkProc::DeleteExceptRecord(stEmployeInfo* pei, LPCSTR sPeriod1, LPCSTR sPeriod2)
{
	bool bResult = true;
	CString	strQ;
	strQ.Format("where L_UID = %d and C_WorkDate >= '%s' and C_WorkDate <= '%s'", pei->uid, sPeriod1, sPeriod2);
	BYTE retVal = pudb->dbRecordDelete("wExceptRecord", strQ);
	if(retVal != RSP_OK)
	{
		strLastError = pudb->ErrorString("[D:wExceptRecord] Fail to Delete Except_Record.!!!");
		bResult = false;
	}
	return bResult;	
}

bool CUWorkProc::SetEventLastOutTime(stEmployeInfo* pei, LPCSTR sPeriod1)
{
	bool bResult = true;
	// 전날 퇴근시간 얻기 ==> 당일 기준으로 변경
	CString	sDate = GetDiffDate(sPeriod1, -1);
	CString	strQ;
	strQ.Format("where L_UID = %d and C_WorkDate = '%s'", pei->uid, sDate);
	long prevOutTime = 0;
	long len;
	BYTE retVal = pudb->dbRecordRead("wWorkResult", 1, strQ,
					"L_OutTime", COL_LONG, &prevOutTime, sizeof prevOutTime, &len);
	if(retVal == RSP_ERROR)
	{
		strLastError = pudb->ErrorString("[R:wWorkResult] Fail to Get Prev_Out_Time.!!!");
		bResult = false;
	}

	if(bResult)
	{
		if(prevOutTime > 1440) prevOutTime -= 1440; // 전날 기준을 오늘기준으로
		else prevOutTime = 0; // 전전날 퇴근 ==> 전날 00:00에 퇴근 추정삽입
		// 이벤트 리스트 헤드에 삽입
		lstEvent.AddTail((void*)MAKELONG(prevOutTime, WE_PREVOUT));
	}
	return bResult;	
}

bool CUWorkProc::SetEventEnterRecord(stEmployeInfo* pei, LPCSTR sPeriod1, LPCSTR sPeriod2)
{
	bool	bResult = true;
	CString	str;
	char	prevDate[10];
	char	d_date[10];	long l_date;
	char	d_time[10];	long l_time;
	long	d_mode;		long l_mode;

	long	tm;
	
	WORD	etype;

	CString strQ;
	// 해당사원의 최종 퇴근후부터 마지막 다음날까지의 기록 삽입(단, 인증성공 및 근태용 단말기의 기록만)
	GetDiffDate(prevDate, sPeriod1, -1);
	tm = LOWORD(lstEvent.GetHead());
	ConvDHHMMfromMinute(d_time, tm);
	if(d_time[0] == '-') // 전날
	{
		strcpy(d_date, prevDate);
	}
	else // 당일
	{
		strcpy(d_date, sPeriod1);
	}
	strQ.Format("where a.L_UID = %d and a.L_Result = 0 and ((a.C_Date = '%s' and a.C_Time > '%.2s%.2s59') or (a.C_Date > '%s')) and a.C_Date <= '%s' \
 and a.L_TID = b.L_Id and b.L_FnWork = 1 ORDER BY C_Date, C_Time", 
	pei->uid, d_date, &d_time[1], &d_time[4], d_date, GetDiffDate(sPeriod2, 1));
	

	BYTE retVal = pudb->dbFetchRead("tEnter a, tTerminal b", 3, strQ,
		"a.C_Date", COL_CHAR, d_date, sizeof(d_date), &l_date,
		"a.C_Time", COL_CHAR, d_time, sizeof(d_time), &l_time,
		"a.L_Mode", COL_LONG, &d_mode, sizeof(d_mode), &l_mode);

	while(retVal == RSP_OK)
	{
		retVal = pudb->dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(d_mode == 1)
			{
				 etype = WE_ENTER1; // 출근
				 

			}
			else if(d_mode == 2) etype = WE_ENTER2; // 퇴근
			else if(d_mode == 4) etype = WE_ENTER4; // 외근
			else if(d_mode == 5) etype = WE_ENTER5; // 귀사
			else etype = WE_ENTER3; // 일반

			// 시간계산
			long diffdays = GetDiffDays(prevDate, d_date);
			str = d_time;
			tm = (atol(str.Left(2)) * 60) + atol(str.Mid(2, 2)) + (diffdays * 1440);		
			lstEvent.AddTail((void*)MAKELONG((WORD)tm, etype));
		}
	}
	if(retVal == RSP_ERROR)
	{
		strLastError = pudb->ErrorString("[FR:tEnter] Fail to get Enter Record.!!!");
		bResult = false;
	}
	pudb->dbFetchEnd();
	
#if 1	//hwang: 20151207 : 근태수정후 재 근태처리시 수정값 반영되도록 수정함.

	char d_tmpDate[8 + 1];		long l_tmpDate;
	strQ.Format("where C_WorkDate between '%s' and '%s' and L_UID = %d", sPeriod1, sPeriod2, pei->uid);
	retVal = pudb->dbFetchRead("wTempWorkResult", 3, strQ,
			"C_WorkDate", COL_VCHAR, d_tmpDate, sizeof(d_tmpDate), &l_tmpDate,
			"L_AccessTime", COL_LONG, &tm, sizeof(tm), &l_time,
			"L_Mode", COL_LONG, &d_mode, sizeof(d_mode), &l_mode);

	while(retVal == RSP_OK)
	{
		retVal = pudb->dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(d_mode == 1)
			{
				etype = WE_ENTER1;	//출근
			}
			else if(d_mode == 2)
			{
				etype = WE_ENTER2;	//퇴근
			}

			// 시간계산
			long diffdays = GetDiffDays(prevDate, d_tmpDate);
			tm += ((diffdays - 1) * 1440);
			lstEvent.AddTail((void*)MAKELONG((WORD)tm, etype));
		}
	}
	pudb->dbFetchEnd();
#endif


	return bResult;
}

void CUWorkProc::ResetWorkResult()
{
	// 근무일, Shift는 제외하고 결과값만 초기화
	wr.complete = 1; // 기본으로는 완성으로 시작
	wr.workState = 0; // 일단 무시
	wr.intime = wr.outtime = -1;
	wr.latetime = wr.lacktime = 0;
	wr.wt1in = wr.wt1out = wr.wt2in = wr.wt2out = wr.wt3in = wr.wt3out = wr.wt4in = wr.wt4out = wr.wt5in = wr.wt5out = wr.wt6in = wr.wt6out = -1;
	wr.wt1late = wr.wt1lack = wr.wt2late = wr.wt2lack = wr.wt3late = wr.wt3lack = wr.wt4late = wr.wt4lack = wr.wt5late = wr.wt5lack = wr.wt6late = wr.wt6lack = 0;
	wr.wt1time = wr.wt2time = wr.wt3time = wr.wt4time = wr.wt5time = wr.wt6time = 0;
#if	0	//Neis
	wr.wt1Deducttime = wr.wt2Deducttime = wr.wt3Deducttime = wr.wt4Deducttime = wr.wt5Deducttime = wr.wt6Deducttime = 0;
#endif
	wr.paymoney = 0;
	wr.fmodify = 0; // 미수정
	strcpy(wr.remark, "");
	// 공용 변수 초기화
	sh1tm1 = sh1tm2 = sh2tm1 = sh2tm2 = sh3tm1 = sh3tm2 = sh4tm1 = sh4tm2 = sh5tm1 = sh5tm2 = -1; // 초기화
	sh1time = sh2time = sh3time = sh4time = sh5time = 0; // Shift별 근무시간 초기화

}

void CUWorkProc::ResetWorkSummary()
{
	strcpy(ws.sumDate, "00000000");
	strcpy(ws.period1, "00000000");
	strcpy(ws.period2, "00000000");
	ws.latetime = 0;
	ws.lacktime = 0;
	ws.st1late = ws.st1lack = ws.st1time = 0;
	ws.st2late = ws.st2lack = ws.st2time = 0;
	ws.st3late = ws.st3lack = ws.st3time = 0;
	ws.st4late = ws.st4lack = ws.st4time = 0;
	ws.st5late = ws.st5lack = ws.st5time = 0;
	ws.st6late = ws.st6lack = ws.st6time = 0;
	ws.paymoney = 0;
	ws.fmodify = 0;
	strcpy(ws.remark, "");
}

void CUWorkProc::CalulateWorkMoney(stEmployeInfo* pei)
{
	stCodeName *pCN = FindCodeNameWithCode(psc->listMoney, pei->cMoney);
	if(pCN == NULL || !strcmp(pei->cMoney, NONE_DEFINED)) return;
	
	long nMinUnit;
	stMoneyInfo* pmi = (stMoneyInfo*)pCN->pInfo;
	if(pmi->payunit == 1) nMinUnit = 30; // 30분급
	else if(pmi->payunit == 2) nMinUnit = 15; // 15분급
	else if(pmi->payunit == 3) nMinUnit = 10; // 10분급
	else if(pmi->payunit == 4) nMinUnit = 1; // 1분급

	else  nMinUnit = 60; // 60분급(시간급)

	wr.paymoney = 0;
	wr.paymoney += (wr.wt1time / nMinUnit) * pmi->wt1;
	wr.paymoney += (wr.wt2time / nMinUnit) * pmi->wt2;
	wr.paymoney += (wr.wt3time / nMinUnit) * pmi->wt3;
	wr.paymoney += (wr.wt4time / nMinUnit) * pmi->wt4;
	wr.paymoney += (wr.wt5time / nMinUnit) * pmi->wt5;
	wr.paymoney += (wr.wt6time / nMinUnit) * pmi->wt6;
}

bool CUWorkProc::WriteWorkResult(stEmployeInfo* pei, stWorkResult wr, BOOL fIgnore)
{
	bool bResult = true;

	long	d_modify=0, d_intime=-1, d_outtime=-1;
	long	l_modify, l_intime, l_outtime;
	long	longLen = 4;
	CString	strQ;
	strQ.Format("where L_UID = %d and C_WorkDate = '%s'", pei->uid, wr.workDate);
	BYTE retVal = pudb->dbRecordRead("wWorkResult", 3, strQ,
					"L_Modify", COL_LONG, &d_modify, longLen, &l_modify,
					"L_InTime", COL_LONG, &d_intime, longLen, &l_intime,
					"L_OutTime", COL_LONG, &d_outtime, longLen, &l_outtime);

	if(retVal == RSP_ERROR) // Error 처리
	{
		strLastError = pudb->ErrorString("[R:wWorkResult] Fail to read Modify_Flag.!!!");
		bResult = false;
	}
	else if(retVal == RSP_NODATA) // 기존 결과 없음 ==> 무조건 삽입
	{

		retVal = pudb->dbRecordWrite("wWorkResult", 52,	
						"L_UID", COL_LONG, &pei->uid, longLen,
						"C_Name", COL_VCHAR, pei->name, strlen(pei->name),
						"C_Unique", COL_VCHAR, pei->unique, strlen(pei->unique),
						"C_OfficeCode", COL_CHAR, pei->cOffice, strlen(pei->cOffice),
						"C_OfficeName", COL_VCHAR, pei->nOffice, strlen(pei->nOffice),
						"C_PostCode", COL_CHAR, pei->cPost, strlen(pei->cPost),
						"C_PostName", COL_VCHAR, pei->nPost, strlen(pei->nPost),
						"C_StaffCode", COL_CHAR, pei->cStaff, strlen(pei->cStaff),
						"C_StaffName", COL_VCHAR, pei->nStaff, strlen(pei->nStaff),
						"C_WorkDate", COL_CHAR, wr.workDate, strlen(wr.workDate),
						"C_ShiftCode", COL_CHAR, wr.cShift, strlen(wr.cShift),
						"C_ShiftName", COL_VCHAR, wr.nShift, strlen(wr.nShift),
						"L_MultiRange", COL_LONG, &wr.multiRange, longLen,
						"L_Complete", COL_LONG, &wr.complete, longLen,
						"L_WorkState", COL_LONG, &wr.workState, longLen,
						"L_InTime", COL_LONG, &wr.intime, longLen,
						"L_OutTime", COL_LONG, &wr.outtime, longLen,
						"L_LateTime", COL_LONG, &wr.latetime, longLen,
						"L_LackTime", COL_LONG, &wr.lacktime, longLen,
						"L_WT1In", COL_LONG, &wr.wt1in, longLen,
						"L_WT1Out", COL_LONG, &wr.wt1out, longLen,
						"L_WT1Late", COL_LONG, &wr.wt1late, longLen,
						"L_WT1Lack", COL_LONG, &wr.wt1lack, longLen,
						"L_WT1Time", COL_LONG, &wr.wt1time, longLen,						
						"L_WT2In", COL_LONG, &wr.wt2in, longLen,
						"L_WT2Out", COL_LONG, &wr.wt2out, longLen,
						"L_WT2Late", COL_LONG, &wr.wt2late, longLen,
						"L_WT2Lack", COL_LONG, &wr.wt2lack, longLen,
						"L_WT2Time", COL_LONG, &wr.wt2time, longLen,
						"L_WT3In", COL_LONG, &wr.wt3in, longLen,
						"L_WT3Out", COL_LONG, &wr.wt3out, longLen,
						"L_WT3Late", COL_LONG, &wr.wt3late, longLen,
						"L_WT3Lack", COL_LONG, &wr.wt3lack, longLen,
						"L_WT3Time", COL_LONG, &wr.wt3time, longLen,
						"L_WT4In", COL_LONG, &wr.wt4in, longLen,
						"L_WT4Out", COL_LONG, &wr.wt4out, longLen,
						"L_WT4Late", COL_LONG, &wr.wt4late, longLen,
						"L_WT4Lack", COL_LONG, &wr.wt4lack, longLen,
						"L_WT4Time", COL_LONG, &wr.wt4time, longLen,
						"L_WT5In", COL_LONG, &wr.wt5in, longLen,
						"L_WT5Out", COL_LONG, &wr.wt5out, longLen,
						"L_WT5Late", COL_LONG, &wr.wt5late, longLen,
						"L_WT5Lack", COL_LONG, &wr.wt5lack, longLen,
						"L_WT5Time", COL_LONG, &wr.wt5time, longLen,
						"L_WT6In", COL_LONG, &wr.wt6in, longLen,
						"L_WT6Out", COL_LONG, &wr.wt6out, longLen,
						"L_WT6Late", COL_LONG, &wr.wt6late, longLen,
						"L_WT6Lack", COL_LONG, &wr.wt6lack, longLen,
						"L_WT6Time", COL_LONG, &wr.wt6time, longLen,
						"D_PayMoney", COL_DOUBLE, &wr.paymoney, sizeof(double),
						"L_Modify", COL_LONG, &wr.fmodify, longLen,
						"C_Remark", COL_VCHAR, wr.remark, strlen(wr.remark)
						);
		if(retVal != RSP_OK)
		{
			strLastError = pudb->ErrorString("[W:wWorkResult] Fail to write Work Result.!!!");
			bResult = false;
		}
	}
	else // 데이타 있음 fIgore에 따라 처리
	{
		if(fIgnore || d_modify == 0)// 근태결과 업데이트
		{
			retVal = pudb->dbRecordUpdate("wWorkResult", 50, strQ,	
							"C_Name", COL_VCHAR, pei->name, strlen(pei->name),
							"C_Unique", COL_VCHAR, pei->unique, strlen(pei->unique),
							"C_OfficeCode", COL_CHAR, pei->cOffice, strlen(pei->cOffice),
							"C_OfficeName", COL_VCHAR, pei->nOffice, strlen(pei->nOffice),
							"C_PostCode", COL_CHAR, pei->cPost, strlen(pei->cPost),
							"C_PostName", COL_VCHAR, pei->nPost, strlen(pei->nPost),
							"C_StaffCode", COL_CHAR, pei->cStaff, strlen(pei->cStaff),
							"C_StaffName", COL_VCHAR, pei->nStaff, strlen(pei->nStaff),
							"C_ShiftCode", COL_CHAR, wr.cShift, strlen(wr.cShift),
							"C_ShiftName", COL_VCHAR, wr.nShift, strlen(wr.nShift),
							"L_MultiRange", COL_LONG, &wr.multiRange, longLen,
							"L_Complete", COL_LONG, &wr.complete, longLen,
							"L_WorkState", COL_LONG, &wr.workState, longLen,
							"L_InTime", COL_LONG, &wr.intime, longLen,
							"L_OutTime", COL_LONG, &wr.outtime, longLen,
							"L_LateTime", COL_LONG, &wr.latetime, longLen,
							"L_LackTime", COL_LONG, &wr.lacktime, longLen,
							"L_WT1In", COL_LONG, &wr.wt1in, longLen,
							"L_WT1Out", COL_LONG, &wr.wt1out, longLen,
							"L_WT1Late", COL_LONG, &wr.wt1late, longLen,
							"L_WT1Lack", COL_LONG, &wr.wt1lack, longLen,
							"L_WT1Time", COL_LONG, &wr.wt1time, longLen,
							"L_WT2In", COL_LONG, &wr.wt2in, longLen,
							"L_WT2Out", COL_LONG, &wr.wt2out, longLen,
							"L_WT2Late", COL_LONG, &wr.wt2late, longLen,
							"L_WT2Lack", COL_LONG, &wr.wt2lack, longLen,
							"L_WT2Time", COL_LONG, &wr.wt2time, longLen,
							"L_WT3In", COL_LONG, &wr.wt3in, longLen,
							"L_WT3Out", COL_LONG, &wr.wt3out, longLen,
							"L_WT3Late", COL_LONG, &wr.wt3late, longLen,
							"L_WT3Lack", COL_LONG, &wr.wt3lack, longLen,
							"L_WT3Time", COL_LONG, &wr.wt3time, longLen,
							"L_WT4In", COL_LONG, &wr.wt4in, longLen,
							"L_WT4Out", COL_LONG, &wr.wt4out, longLen,
							"L_WT4Late", COL_LONG, &wr.wt4late, longLen,
							"L_WT4Lack", COL_LONG, &wr.wt4lack, longLen,
							"L_WT4Time", COL_LONG, &wr.wt4time, longLen,
							"L_WT5In", COL_LONG, &wr.wt5in, longLen,
							"L_WT5Out", COL_LONG, &wr.wt5out, longLen,
							"L_WT5Late", COL_LONG, &wr.wt5late, longLen,
							"L_WT5Lack", COL_LONG, &wr.wt5lack, longLen,
							"L_WT5Time", COL_LONG, &wr.wt5time, longLen,
							"L_WT6In", COL_LONG, &wr.wt6in, longLen,
							"L_WT6Out", COL_LONG, &wr.wt6out, longLen,
							"L_WT6Late", COL_LONG, &wr.wt6late, longLen,
							"L_WT6Lack", COL_LONG, &wr.wt6lack, longLen,
							"L_WT6Time", COL_LONG, &wr.wt6time, longLen,
							"D_PayMoney", COL_DOUBLE, &wr.paymoney, sizeof(double),
							"L_Modify", COL_LONG, &wr.fmodify, longLen,
							"C_Remark", COL_VCHAR, wr.remark, strlen(wr.remark)
							);
							
			if(retVal != RSP_OK)
			{
				strLastError = pudb->ErrorString("[U:wWorkResult] Fail to update Work_Result.!!!");
				bResult = false;
			}
		}
		else // 기존자료 유지 ==> 읽어들인 출퇴근 시간으로 수정
		{
			wr.intime = d_intime;
			wr.outtime = d_outtime;
		}
	}
	return bResult;
}

// 동일한 시간들중엔 맨앞에 넣음.
void CUWorkProc::InsertPrevTimeEvent(CPtrList& lstEvent, BYTE eType, WORD eTime)
{
	WORD	tm;
	POSITION	pos;


	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		tm = LOWORD((DWORD)lstEvent.GetAt(pos));


		if(eTime <= tm)
		{

			lstEvent.InsertBefore(pos, (void*)MAKELONG(eTime, eType));
			return;
		}
		lstEvent.GetNext(pos);
	}
	lstEvent.AddTail((void*)MAKELONG(eTime, eType));
}

// 동일한 시간들중엔 맨뒤에 넣음.
void CUWorkProc::InsertNextTimeEvent(CPtrList& lstEvent, BYTE eType, WORD eTime)
{
	WORD	tm;
	POSITION	pos;


	for(pos=lstEvent.GetHeadPosition(); pos != NULL; )
	{
		tm = LOWORD((DWORD)lstEvent.GetAt(pos));

		if(eTime < tm)
		{

			lstEvent.InsertBefore(pos, (void*)MAKELONG(eTime, eType));
			return;
		}
		lstEvent.GetNext(pos);
	}
	lstEvent.AddTail((void*)MAKELONG(eTime, eType));
}

bool CUWorkProc::SetProcSummaryEnv(CUDBClient* pUDB, System_Config* pSC, LPCSTR period1, LPCSTR period2)
{
	bool bResult = true;
	pudb = pUDB;
	psc = pSC;
	sPeriod1 = period1;
	sPeriod2 = period2;
	return true;
}

bool CUWorkProc::ProcSummaryOneEmploye(stEmployeInfo* pEI, LPCSTR sumDate, BOOL fIgnore)
{
	bool bResult = true;
	pei = pEI;

	// 해당 사원의 근태 정보 얻기
	stCodeName*	pCN = FindCodeNameWithCode(psc->listWork, pei->cWork);
	pwd = (stWorkData*)pCN->pInfo;

	// 집계 변수 초기화
	ResetWorkSummary();

	// 기간별 근무시간 집계
	if(!CalculateWorkSummary(sPeriod1, sPeriod2)) return false;	

	// 기간별 집계결과 저장
	if(!WriteWorkSummary(pei, sumDate, fIgnore)) return false;	

	return true;
}

bool CUWorkProc::CalculateWorkSummary(LPCSTR sPeriod1, LPCSTR sPeriod2)
{
	bool bResult = true;

	// 집계 변수 초기화
	memset(&ws, 0x00, sizeof stWorkSummary);
	strcpy(ws.period1, sPeriod1);
	strcpy(ws.period2, sPeriod2);

	// 날짜의 근태결과 읽어서 모조리 합해간당(집계 해당 자료만)
	long cntWorkDay = 0;
	long longLen = sizeof(long);
	long doubleLen = sizeof(double);
	CString	strQ;
	strQ.Format("where L_UID = %d and C_WorkDate >= '%s' and C_WorkDate <= '%s'", 
		pei->uid, sPeriod1, sPeriod2);
	
	BYTE retVal = pudb->dbFetchRead("wWorkResult", 22, strQ,
						"L_WorkState", COL_LONG, &wr.workState, sizeof(long), &longLen,
						"L_LateTime", COL_LONG, &wr.latetime, sizeof(long), &longLen,
						"L_LackTime", COL_LONG, &wr.lacktime, sizeof(long), &longLen,
						"L_WT1Late", COL_LONG, &wr.wt1late, sizeof(long), &longLen,
						"L_WT1Lack", COL_LONG, &wr.wt1lack, sizeof(long), &longLen,
						"L_WT1Time", COL_LONG, &wr.wt1time, sizeof(long), &longLen,
						"L_WT2Late", COL_LONG, &wr.wt2late, sizeof(long), &longLen,
						"L_WT2Lack", COL_LONG, &wr.wt2lack, sizeof(long), &longLen,
						"L_WT2Time", COL_LONG, &wr.wt2time, sizeof(long), &longLen,
						"L_WT3Late", COL_LONG, &wr.wt3late, sizeof(long), &longLen,
						"L_WT3Lack", COL_LONG, &wr.wt3lack, sizeof(long), &longLen,
						"L_WT3Time", COL_LONG, &wr.wt3time, sizeof(long), &longLen,
						"L_WT4Late", COL_LONG, &wr.wt4late, sizeof(long), &longLen,
						"L_WT4Lack", COL_LONG, &wr.wt4lack, sizeof(long), &longLen,
						"L_WT4Time", COL_LONG, &wr.wt4time, sizeof(long), &longLen,
						"L_WT5Late", COL_LONG, &wr.wt5late, sizeof(long), &longLen,
						"L_WT5Lack", COL_LONG, &wr.wt5lack, sizeof(long), &longLen,
						"L_WT5Time", COL_LONG, &wr.wt5time, sizeof(long), &longLen,
						"L_WT6Late", COL_LONG, &wr.wt6late, sizeof(long), &longLen,
						"L_WT6Lack", COL_LONG, &wr.wt6lack, sizeof(long), &longLen,
						"L_WT6Time", COL_LONG, &wr.wt6time, sizeof(long), &longLen,
						"D_PayMoney", COL_DOUBLE, &wr.paymoney, sizeof(double), &doubleLen);
	while(retVal == RSP_OK)
	{
		memset(&wr, 0x00, sizeof stWorkResult);
		retVal = pudb->dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 근태 결과 집계 처리
			if(wr.workState == 1) cntWorkDay++; // 기간동안 출근한 일수 카운트
			ws.latetime += wr.latetime;
			ws.lacktime += wr.lacktime;
			ws.st1late += wr.wt1late;
			ws.st1lack += wr.wt1lack;
			ws.st1time += wr.wt1time;
			ws.st2late += wr.wt2late;
			ws.st2lack += wr.wt2lack;
			ws.st2time += wr.wt2time;
			ws.st3late += wr.wt3late;
			ws.st3lack += wr.wt3lack;
			ws.st3time += wr.wt3time;
			ws.st4late += wr.wt4late;
			ws.st4lack += wr.wt4lack;
			ws.st4time += wr.wt4time;
			ws.st5late += wr.wt5late;
			ws.st5lack += wr.wt5lack;
			ws.st5time += wr.wt5time;
			ws.st6late += wr.wt6late;
			ws.st6lack += wr.wt6lack;
			ws.st6time += wr.wt6time;
			ws.paymoney += wr.paymoney;
		}
	}
	if(retVal == RSP_ERROR)
	{
		strLastError = pudb->ErrorString("[FR:wWorkResult] Fail to get Work_Result.!!!");
		bResult = false;
	}
	pudb->dbFetchEnd();
	
	// 기타 집계 조건 처리(추가, 공제 처리 ==> 최대최소 처리 ==> 합산 처리 ==> 최대최소 재처리)
	ws.st1time = CompleteSummaryTime(pwd->ST1, ws.st1time, cntWorkDay);
	ws.st2time = CompleteSummaryTime(pwd->ST2, ws.st2time, cntWorkDay);
	ws.st3time = CompleteSummaryTime(pwd->ST3, ws.st3time, cntWorkDay);
	ws.st4time = CompleteSummaryTime(pwd->ST4, ws.st4time, cntWorkDay);
	ws.st5time = CompleteSummaryTime(pwd->ST5, ws.st5time, cntWorkDay);
	ws.st6time = CompleteSummaryTime(pwd->ST6, ws.st6time, cntWorkDay);

	// 합산 처리
	TransSummaryTime(pwd->ST1.Trans, ws.st1time);
	TransSummaryTime(pwd->ST2.Trans, ws.st2time);
	TransSummaryTime(pwd->ST3.Trans, ws.st3time);
	TransSummaryTime(pwd->ST4.Trans, ws.st4time);
	TransSummaryTime(pwd->ST5.Trans, ws.st5time);
	TransSummaryTime(pwd->ST6.Trans, ws.st6time);
	
	// 최소, 최대 처리
	ws.st1time = CalcMinMaxSummaryTime(pwd->ST1, ws.st1time);
	ws.st2time = CalcMinMaxSummaryTime(pwd->ST2, ws.st2time);
	ws.st3time = CalcMinMaxSummaryTime(pwd->ST3, ws.st3time);
	ws.st4time = CalcMinMaxSummaryTime(pwd->ST4, ws.st4time);
	ws.st5time = CalcMinMaxSummaryTime(pwd->ST5, ws.st5time);
	ws.st6time = CalcMinMaxSummaryTime(pwd->ST6, ws.st6time);

	return bResult;
}

long CUWorkProc::CalcMinMaxSummaryTime(stSumTimeDetail st, long sumtime)
{
	if(sumtime < st.Min) sumtime = 0; // 최소 처리
	if(sumtime > st.Max) sumtime = st.Max; // 최대 처리
	return sumtime;
}

void CUWorkProc::TransSummaryTime(long trans, long sumTime)
{
	switch(trans)
	{
	case 0: // 미지정
		break;
	case 1: // st1time
		ws.st1time += sumTime;
		break;
	case 2: // st2time
		ws.st2time += sumTime;
		break;
	case 3: // st3time
		ws.st3time += sumTime;
		break;
	case 4: // st4time
		ws.st4time += sumTime;
		break;
	case 5: // st5time
		ws.st5time += sumTime;
		break;
	case 6: // st6time
		ws.st6time += sumTime;
		break;
	}
	return;
}

long CUWorkProc::CompleteSummaryTime(stSumTimeDetail st, long sumtime, long cntDay)
{
	// 추가, 공제 처리
	if(cntDay >= st.AddCondi) sumtime += st.AddTime;
	if(cntDay >= st.DelCondi) sumtime -= st.DelTime;
	if(sumtime < 0) sumtime = 0;
	// 최소. 최대 처리
	if(sumtime < st.Min) sumtime = 0; // 최소 처리
	if(sumtime > st.Max) sumtime = st.Max; // 최대 처리
	return sumtime;
}

bool CUWorkProc::WriteWorkSummary(stEmployeInfo* pei, LPCSTR sumDate, BOOL fIgnore)
{
	strcpy(ws.sumDate, sumDate);

	bool bResult = true;
	long	d_modify=0;
	long	l_modify;
	long	longLen = 4;
	CString	strQ;
	strQ.Format("where L_UID = %d and C_SumDate = '%s'", pei->uid, sumDate);
	BYTE retVal = pudb->dbRecordRead("wWorkSummary", 1, strQ,
					"L_Modify", COL_LONG, &d_modify, longLen, &l_modify);

	if(retVal == RSP_ERROR) // Error 처리
	{
		strLastError = pudb->ErrorString("[R:wWorkSummary] Fail to read Modify_Flag.!!!");
		bResult = false;
	}
	else if(retVal == RSP_NODATA) // 기존 결과 없음 ==> 무조건 삽입
	{
		BYTE retVal = pudb->dbRecordWrite("wWorkSummary", 37,
						"L_UID", COL_LONG, &pei->uid, longLen,
						"C_Name", COL_VCHAR, pei->name, strlen(pei->name),
						"C_Unique", COL_VCHAR, pei->unique, strlen(pei->unique),
						"C_OfficeCode", COL_CHAR, pei->cOffice, strlen(pei->cOffice),
						"C_OfficeName", COL_VCHAR, pei->nOffice, strlen(pei->nOffice),
						"C_PostCode", COL_CHAR, pei->cPost, strlen(pei->cPost),
						"C_PostName", COL_VCHAR, pei->nPost, strlen(pei->nPost),
						"C_StaffCode", COL_CHAR, pei->cStaff, strlen(pei->cStaff),
						"C_StaffName", COL_VCHAR, pei->nStaff, strlen(pei->nStaff),
						"C_WorkCode", COL_CHAR, pei->cWork, strlen(pei->cWork),
						"C_WorkName", COL_VCHAR, pei->nWork, strlen(pei->nWork),
						"C_SumDate", COL_CHAR, ws.sumDate, strlen(ws.sumDate),
						"C_Period1", COL_CHAR, ws.period1, strlen(ws.period1),
						"C_Period2", COL_CHAR, ws.period2, strlen(ws.period2),
						"L_LateTime", COL_LONG, &ws.latetime, longLen,
						"L_LackTime", COL_LONG, &ws.lacktime, longLen,
						"L_ST1late", COL_LONG, &ws.st1late, longLen,
						"L_ST1lack", COL_LONG, &ws.st1lack, longLen,
						"L_ST1time", COL_LONG, &ws.st1time, longLen,
						"L_ST2late", COL_LONG, &ws.st2late, longLen,
						"L_ST2lack", COL_LONG, &ws.st2lack, longLen,
						"L_ST2time", COL_LONG, &ws.st2time, longLen,
						"L_ST3late", COL_LONG, &ws.st3late, longLen,
						"L_ST3lack", COL_LONG, &ws.st3lack, longLen,
						"L_ST3time", COL_LONG, &ws.st3time, longLen,
						"L_ST4late", COL_LONG, &ws.st4late, longLen,
						"L_ST4lack", COL_LONG, &ws.st4lack, longLen,
						"L_ST4time", COL_LONG, &ws.st4time, longLen,
						"L_ST5late", COL_LONG, &ws.st5late, longLen,
						"L_ST5lack", COL_LONG, &ws.st5lack, longLen,
						"L_ST5time", COL_LONG, &ws.st5time, longLen,
						"L_ST6late", COL_LONG, &ws.st6late, longLen,
						"L_ST6lack", COL_LONG, &ws.st6lack, longLen,
						"L_ST6time", COL_LONG, &ws.st6time, longLen,
						"D_PayMoney", COL_DOUBLE, &ws.paymoney, sizeof(double),
						"L_Modify", COL_LONG, &ws.fmodify, longLen,
						"C_Remark", COL_VCHAR, ws.remark, strlen(ws.remark));
		if(retVal != RSP_OK)
		{
			strLastError = pudb->ErrorString("[W:wWorkSummary] Fail to write Work_Summary.!!!");
			bResult = false;
		}
	}
	else // 데이타 있음 fIgore에 따라 처리
	{
		if(fIgnore || d_modify == 0)// 근태결과 업데이트
		{
			BYTE retVal = pudb->dbRecordUpdate("wWorkSummary", 35, strQ,
								"C_Name", COL_VCHAR, pei->name, strlen(pei->name),
								"C_Unique", COL_VCHAR, pei->unique, strlen(pei->unique),
								"C_OfficeCode", COL_CHAR, pei->cOffice, strlen(pei->cOffice),
								"C_OfficeName", COL_VCHAR, pei->nOffice, strlen(pei->nOffice),
								"C_PostCode", COL_CHAR, pei->cPost, strlen(pei->cPost),
								"C_PostName", COL_VCHAR, pei->nPost, strlen(pei->nPost),
								"C_StaffCode", COL_CHAR, pei->cStaff, strlen(pei->cStaff),
								"C_StaffName", COL_VCHAR, pei->nStaff, strlen(pei->nStaff),
								"C_WorkCode", COL_CHAR, pei->cWork, strlen(pei->cWork),
								"C_WorkName", COL_VCHAR, pei->nWork, strlen(pei->nWork),
								"C_Period1", COL_CHAR, ws.period1, strlen(ws.period1),
								"C_Period2", COL_CHAR, ws.period2, strlen(ws.period2),
								"L_LateTime", COL_LONG, &ws.latetime, longLen,
								"L_LackTime", COL_LONG, &ws.lacktime, longLen,
								"L_ST1late", COL_LONG, &ws.st1late, longLen,
								"L_ST1lack", COL_LONG, &ws.st1lack, longLen,
								"L_ST1time", COL_LONG, &ws.st1time, longLen,
								"L_ST2late", COL_LONG, &ws.st2late, longLen,
								"L_ST2lack", COL_LONG, &ws.st2lack, longLen,
								"L_ST2time", COL_LONG, &ws.st2time, longLen,
								"L_ST3late", COL_LONG, &ws.st3late, longLen,
								"L_ST3lack", COL_LONG, &ws.st3lack, longLen,
								"L_ST3time", COL_LONG, &ws.st3time, longLen,
								"L_ST4late", COL_LONG, &ws.st4late, longLen,
								"L_ST4lack", COL_LONG, &ws.st4lack, longLen,
								"L_ST4time", COL_LONG, &ws.st4time, longLen,
								"L_ST5late", COL_LONG, &ws.st5late, longLen,
								"L_ST5lack", COL_LONG, &ws.st5lack, longLen,
								"L_ST5time", COL_LONG, &ws.st5time, longLen,
								"L_ST6late", COL_LONG, &ws.st6late, longLen,
								"L_ST6lack", COL_LONG, &ws.st6lack, longLen,
								"L_ST6time", COL_LONG, &ws.st6time, longLen,
								"D_PayMoney", COL_DOUBLE, &ws.paymoney, sizeof(double),
								"L_Modify", COL_LONG, &ws.fmodify, longLen,
								"C_Remark", COL_VCHAR, ws.remark, strlen(ws.remark));
			if(retVal != RSP_OK)
			{
				strLastError = pudb->ErrorString("[U:wWorkSummary] Fail to update Work_Summary.!!!");
				bResult = false;
			}
		}
	}
	return bResult;
}


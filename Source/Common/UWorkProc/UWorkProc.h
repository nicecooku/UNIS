#if !defined(AFX_UWORKPROC_H__F938A989_8311_45D3_9DF8_F2A2817CCF4B__INCLUDED_)
#define AFX_UWORKPROC_H__F938A989_8311_45D3_9DF8_F2A2817CCF4B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "UWorkDefine.h"
#include "../UDBClient/UDBClient.h"

#ifdef _RNativeLib
	#include "../../RNativeLib/GlobalFunc.h"
#else 
	#include "../../AceAccess/GlobalFunc.h"
#endif

/////////////////////////////////////////////////////////////////////////////
// CUWorkProc command target

class CUWorkProc : public CObject
{
// Attributes
public:
	System_Config*	psc;
	CUDBClient*		pudb;
	stEmployeInfo*	pei;
	stShiftData*	psd;
	stWorkData*		pwd;
	stWorkResult	wr; // 근태 결과값
	stWorkSummary	ws; // 집계 결과값

	CPtrList		lstSpecShift;
	CPtrList		lstEvent; // HIWORD:Type, LOWORD:time
	CString			sPeriod1, sPeriod2;
	CString			strLastError;
	CString			strHoliCode;

	// 단일 구간 적용 Shift 전역변수
	long	sh1tm1, sh1tm2; // 제1Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
	long	sh2tm1, sh2tm2; // 제2Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
	long	sh3tm1, sh3tm2; // 제3Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
	long	sh4tm1, sh4tm2; // 제4Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
	long	sh5tm1, sh5tm2; // 제5Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
	long	sh1time, sh2time, sh3time, sh4time, sh5time; // Shift별 실제 근무시간
#ifdef _DYNIX
	long	shortTime, targetTime, totalTime;
#endif

// Operations
public:
	CUWorkProc();
	virtual ~CUWorkProc();

	// 근태 처리 펑션
	bool SetProcResultEnv(CUDBClient* pUDB, System_Config* pSC, LPCSTR period1, LPCSTR period2);
	bool CreateSpecialShiftList();
	void RemoveSpecialShiftList();
	bool CreateHolidayInfo();
	bool MakeHolidayInfo(stHolidayInfo* pHI, LPCSTR code);
	bool ProcessUndefinedWork(stEmployeInfo* pEI, BOOL fIgnore);
	bool ProcResultOneEmploye(stEmployeInfo* pEI, BOOL fIgnore);
	bool ProcWorkTimeForModify(stEmployeInfo* pEI, LPCSTR strDate, long inTime, long outTime);
	void ResetWorkResult();
	bool SetEventLastOutTime(stEmployeInfo* pei, LPCSTR sPeriod1);
	bool SetEventEnterRecord(stEmployeInfo* pei, LPCSTR sPeriod1, LPCSTR sPeriod2);
	bool DeleteNotHiredResult(long uid, LPCSTR wdate);
	bool DeleteExceptRecord(stEmployeInfo* pei, LPCSTR sPeriod1, LPCSTR sPeriod2);
	void CalulateWorkMoney(stEmployeInfo* pei);
	bool WriteWorkResult(stEmployeInfo* pei, stWorkResult wr, BOOL fIgnore);

	CString GetLastErrorString()	{ return(strLastError); }

	void SetTodayShiftCode(long uid, stWorkData* pwd, long step);
	stSpecialShift* FindSpecialShift(CPtrList& lst, long uid, LPCSTR wdate);
	bool CalculateInOutTime();
	bool SetInOutTimeForModify(long inTime, long outTime);
	void InsertExceptTimeEvent();
	void InsertShiftTimeEvent(stShiftDetail sf, WORD eType1, WORD eType2, long inTime, long outTime);
	void CalculateSingleRangeShiftTime();
	void CalculateMultiRangeShiftTime();
	void CalculateShiftRangeInOutTime(stShiftDetail sf, long& inTime, long& outTime);
	long CalculateShiftRangeShiftTime(stShiftDetail sf, long inTime, long outTime);
	void CalculateWorkTime(); 
	void ArrangeTimeEvent();
	void RemoveMultiRangeTimeEvent();


	void InsertPrevTimeEvent(CPtrList& lstEvent, BYTE eType, WORD eTime);
	void InsertNextTimeEvent(CPtrList& lstEvent, BYTE eType, WORD eTime);
	bool WriteExceptRecord(long exType, long extm1, long extm2);
	long CompleteShiftTime(stShiftDetail sf, long shTime);
	long CompleteWorkTime(stWorkTimeDetail wd, long wTime);
	void ShiftTimeToWorkTime(stShiftDetail sf, long shIn, long shOut, long shTime);

	// 집계 처리 펑션
	bool SetProcSummaryEnv(CUDBClient* pUDB, System_Config* pSC, LPCSTR period1, LPCSTR period2);
	bool ProcSummaryOneEmploye(stEmployeInfo* pEI, LPCSTR sumDate, BOOL fIgnore);
	void ResetWorkSummary();
	bool CalculateWorkSummary(LPCSTR sPeriod1, LPCSTR sPeriod2);
	long CalcMinMaxSummaryTime(stSumTimeDetail st, long sumtime);
	void TransSummaryTime(long trans, long sumTime);
	long CompleteSummaryTime(stSumTimeDetail st, long sumtime, long cntDay);
	bool WriteWorkSummary(stEmployeInfo* pei, LPCSTR sumDate, BOOL fIgnore);

protected:
	// Internal Function
// Overrides
public:

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUWorkProc)
	//}}AFX_VIRTUAL

	// Generated message map functions
	//{{AFX_MSG(CUWorkProc)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

// Implementation
protected:
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UWORKPROC_H__F938A989_8311_45D3_9DF8_F2A2817CCF4B__INCLUDED_)

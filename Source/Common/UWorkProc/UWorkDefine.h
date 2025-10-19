#if !defined(_UWORK_DEFINE_H_INCLUDE_)
#define _UWORK_DEFINE_H_INCLUDE_

#ifdef _RNativeLib
	#include "../../RNativeLib/PreDef.h"
#else
	//#include "../../RManagerDlg/PreDef.h"
	#include "../../AceAccess/PreDef.h"	//hwang: 참조가 잘못되어 있어서 server_config 구조체가 달라지는 문제 수정
#endif


#define WPERR_NONE			0
#define WPERR_MEMORY		1
#define WPERR_DATABASE		2

#define TDS_ERR_MEMORY				"System Memory Error.!!!"

// 근태 Time Event Define
#define	WE_ENTER1			11	// 출근
#define	WE_ENTER2			12	// 퇴근
#define	WE_ENTER3			13	// 일반
#define	WE_ENTER4			14	// 외출
#define	WE_ENTER5			15	// 귀사
#define WE_PREVOUT			20	// 전날 퇴근시간
#define WE_WORKIN			21	// 메인구간 출근시각
#define	WE_WORKOUT			22	// 메인구간 퇴근시각
#define	WE_RANGETIME1		31	// 전체 출퇴근 구간 시작
#define	WE_RANGETIME2		32	// 전체 출퇴근 구간 종료
#define WE_EXCEPT_EXIT_TM1	51	// 기록 제외구간(외출) 시작
#define WE_EXCEPT_EXIT_TM2	52	// 기록 제외구간(외출) 종료
#define WE_EXCEPT_MOUT_TM1	53	// 기록 제외구간(중퇴) 시작
#define WE_EXCEPT_MOUT_TM2	54	// 기록 제외구간(중퇴) 종료
#define	WE_EXCEPT1TM1		60	// 제 1 고정 제외시간 시작
#define	WE_EXCEPT1TM2		61	// 제 1 고정 제외시간 종료
#define	WE_EXCEPT2TM1		62	// 제 2 고정 제외시간 시작
#define	WE_EXCEPT2TM2		63	// 제 2 고정 제외시간 종료
#define	WE_EXCEPT3TM1		64	// 제 3 고정 제외시간 시작
#define	WE_EXCEPT3TM2		65	// 제 3 고정 제외시간 종료
#define	WE_EXCEPT4TM1		66	// 제 4 고정 제외시간 시작
#define	WE_EXCEPT4TM2		67	// 제 4 고정 제외시간 종료
#define	WE_EXCEPT5TM1		68	// 제 5 고정 제외시간 시작
#define	WE_EXCEPT5TM2		69	// 제 5 고정 제외시간 종료
#define	WE_SHIFT1TM1		71	// 1 Shift 시작
#define	WE_SHIFT1TM2		72	// 1 Shift 종료
#define	WE_SHIFT2TM1		73	// 2 Shift 시작
#define	WE_SHIFT2TM2		74	// 2 Shift 종료
#define	WE_SHIFT3TM1		75	// 3 Shift 시작
#define	WE_SHIFT3TM2		76	// 3 Shift 종료
#define	WE_SHIFT4TM1		77	// 4 Shift 시작
#define	WE_SHIFT4TM2		78	// 4 Shift 종료
#define	WE_SHIFT5TM1		79	// 5 Shift 시작
#define	WE_SHIFT5TM2		80	// 5 Shift 종료

#define WE_RANGE_IN			23	// 구간내 출근시각
#define	WE_RANGE_OUT		24	// 구간내 퇴근시각
#define WE_RANGE_TM1		81	// 구간 시작
#define WE_RANGE_TM2		82	// 구간 종료
#define WE_SHIFT_TM1		91	// Shift 시작
#define WE_SHIFT_TM2		92	// Shift 종료

#endif // !defined(_UWORK_DEFINE_H_INCLUDE_)

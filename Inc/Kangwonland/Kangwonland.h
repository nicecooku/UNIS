
#ifndef __KANGWONLAND_DEFINE_
#define __KANGWONLAND_DEFINE_

#ifdef _KANGWONLAND


	#define  JOB_CLASS_KANGWONLAND		500


	#define JOB_PROC_SUITABLECOUNT		500
	#define JOB_PROC_STAFFCOUNT			501
	#define JOB_PROC_CORRECTRATE		502
	#define JOB_PROC_CONTROLRATE		503
	#define JOB_PROC_RECORD_NEW			504
	#define JOB_PROC_RECORD_MODIFY		505
	#define JOB_PROC_RECORD_DELETE		506
	#define JOB_PROC_RECORD_CANCEL		507
	#define JOB_PROC_SALESTOP_FLAG		508

	// 강원랜드 커스터마이징
	typedef struct kangwonland_data
	{
		long nSuitableCount;		// 적정 인원
		long nStaffCount;			// 근무 직원 수
		long nBeforeCount;			// 조정전 인원
		long nAfterCount;			// 조정후 인원
		long nCorrectRate;			// 시스템오류율
		long nControlRate;			// 사전통제율
		long IsSaleStoped;			// 판매중지여부
	}KANGWONLAND_DATA;

	//KANGWONLAND_DATA g_KangwonlandData;

#endif

#endif
#ifndef _UCBioAPI_FASTSEARCHTYPE_EX_H
#define _UCBioAPI_FASTSEARCHTYPE_EX_H

#include "UCBioAPI_FastSearchType.h"

#define UCBioAPI_MAX_ID_LEN   50 // If IsWideChar = TRUE, Maximum string length is 25.


/* UCBioAPI_FASTSEARCH_FP_INFO_EX */
typedef struct ucbioapi_fastsearch_fp_info_ex {
   UCBioAPI_UINT8		UserID[UCBioAPI_MAX_ID_LEN];	
   UCBioAPI_UINT32		UserIDLen;  // if IsWideChar = TRUE, UserIDLen must be set to (length of UserID) * 2
   UCBioAPI_BOOL		IsWideChar;

   UCBioAPI_UINT8		FingerID;  /* UCBioAPI_FINGER_ID */
   UCBioAPI_UINT8		SampleNumber;
   UCBioAPI_UINT32		SampleSize;// Reserved1;
   UCBioAPI_UINT32		Reserved2;
} UCBioAPI_FASTSEARCH_FP_INFO_EX, *UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR;

/* UCBioAPI_FASTSEARCH_SAMPLE_INFO_EX */
typedef struct ucbioapi_fastsearch_sample_info_ex {
   UCBioAPI_UINT8		UserID[UCBioAPI_MAX_ID_LEN];	
   UCBioAPI_UINT32		UserIDLen;  // if IsWideChar = TRUE, UserIDLen must be set to (length of UserID) * 2
   UCBioAPI_BOOL		IsWideChar;

   UCBioAPI_UINT8	   SampleCount[11];  /* Unknown = 0, Right Thumb = 1, ... , Left Little = 10 */
} UCBioAPI_FASTSEARCH_SAMPLE_INFO_EX, *UCBioAPI_FASTSEARCH_SAMPLE_INFO_EX_PTR;


/* NSearch 관련 구조체 정의 */
typedef struct ucbioapi_nsearch_fp_info_1 {
	UINT32	ID;		// digit ID	
	UINT8	FingerID;  	// 1 ~ 9
	UINT8	SampleNumber;   // Sample Index = 0, 1, ...
	UINT32  SampleSize;   // One template size : 256, 320, 400(default), 500, 600, 800, 1200
	UINT8   Reserved[10];
} UCBioAPI_NSEARCH_FP_INFO_1, *UCBioAPI_NSEARCH_FP_INFO_1_PTR;

typedef struct ucbioapi_nsearch_fp_info_2 {
	UINT8	ID[24];
	UINT8	FingerID;  	// 1 ~ 9
	UINT8	SampleNumber;   // Sample Index = 0, 1, ...
	UINT32  SampleSize;   // One template size : 256, 320, 400(default), 500, 600, 800, 1200
	UINT8   Reserved[10];
} UCBioAPI_NSEARCH_FP_INFO_2, *UCBioAPI_NSEARCH_FP_INFO_2_PTR;


typedef struct ucbioapi_nsearch_info_1 {
	UCBioAPI_NSEARCH_FP_INFO_1       FpInfo1;
	UINT8	        SampleBuf[UCBioAPI_INTERNAL_TEMPLATE_SIZE];
	UINT8			Reserved[32];
} UCBioAPI_NSEARCH_INFO_1, *UCBioAPI_NSEARCH_INFO_1_PTR;

typedef struct ucbioapi_nsearch_info_2 {
	UCBioAPI_NSEARCH_FP_INFO_2       FpInfo2;
	UINT8	        SampleBuf[UCBioAPI_INTERNAL_TEMPLATE_SIZE];
	UINT8			Reserved[32];
} UCBioAPI_NSEARCH_INFO_2, *UCBioAPI_NSEARCH_INFO_2_PTR;


#endif/*_UCBioAPI_FASTSEARCHTYPE_EX_H */

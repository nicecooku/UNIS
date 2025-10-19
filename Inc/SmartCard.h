
#ifndef _SMARTCARD_H

#define MAX_TEMPLATE		4
#define UCCAPI_FORMAT		2

typedef long UCCAPI_FORMAT;


/////////////////////////////////////
// Format(4) | SMARTCARD_LAYOUT()  //
/////////////////////////////////////

typedef short	ACCESSGROUP_CODE;

typedef struct uccapi_layout
{
	short   Format;			// FORMAT 위치
	short	DataHeader;		// 헤더의 위치(보통 FORMAT+4이다)
	BYTE	SiteKeyA[6];	// 사이트 키 A
	BYTE	SiteKeyB[6];	// 사이트 키 B 
	short	UserData;		// 사용자 정의 데이터의 시작 블럭 위치
	short	Template[MAX_TEMPLATE]; // 인증 데이터의 시작 블럭 위치
} UCCAPI_LAYOUT; 

typedef struct uccapi_wiegand
{
} UCCAPI_WIEGAND; 

typedef struct uccapi_header
{
	BYTE	HeaderLength;		// 전체 Header의 길이
	BYTE	AuthType;			// 인증 타입
	short	SizeOfUserData;		// 사용자 정의 데이터의 크기
	short	NumberOfTemplate;	// 인증 데이터의 개수
	short	SizeOfTemplate;		// 인증 데이터의 크기
	ACCESSGROUP_CODE Group;		// 출입권한에 대한 그룹
	BYTE	Reserved[2];		// 예비 영역
} UCCAPI_HEADER;

#endif // _SMARTCARD_H


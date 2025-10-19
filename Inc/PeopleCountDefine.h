#ifndef _PEOPLE_COUNT_H
#define  _PEOPLE_COUNT_H

// 공통
typedef struct working_time
{
	BYTE Open[2];
	BYTE Close[2];
} WORKING_TIME;

typedef struct pk_people_count_parameter
{
	WORKING_TIME	WorkingTime[7];
	BYTE			Reserved1[4];
	BYTE			ZoneID[MAX_ZONE_PER_TERMINAL]; // AC6000은 Zone 2개까지 지원함.
	BYTE			Reserved2[3];
	BYTE			NoCountTime; // 피플카운트 센서 이상 시간 체크 시간(단위, 분)
} PK_PEOPLE_COUNT_PARAMETER;

// Remote Manger
typedef struct worktime_info
{
	struct TIME_PERIOD
	{
		char Period[9];
	};
	
	TIME_PERIOD WorkTime[7];

} DB_WORKING_TIME;

typedef struct branch_people_count_info
{
	long nTerminalNum;
	TERMINAL_PEOPLE_COUNT_INFO Terminal[MAX_TERMINAL_PER_BRANCH];
	void* pSeriesData;
	DB_WORKING_TIME WorkTime;
} CHART_BRANCH_INFO;

typedef struct branch_info
{
	char	Code[SIZE_OFFICE_CODE+1];
	char	Name[SIZE_NAME+1];
	long	ZoneCount;
	long	ZoneID[MAX_ZONE_NUMBER]; // For Web
	long    TerminalID[MAX_ZONE_NUMBER];
	//CTime	LastRcvTm[MAX_ZONE_NUMBER];
	DB_WORKING_TIME WorkTimeInfo;
} DB_BRANCH_INFO;


typedef struct pk_server_info
{
	char			DomainName[128];			
	BYTE			IpAddr[4];
	short			Port;
	short			ConnectTime;	// 0=연결유지, 0값이 아닌경우 접속 주기에 대한 시간을 설정한다.
	BYTE			Reserved[8];
} PK_SERVER_INFO;


typedef struct pk_ibox_info
{
	BYTE	MacAddr[6];			// I-Box의 Mac 주소
	BYTE	Version[6];			// I-Box S/W 버전
	BYTE	IpAddr[4];			// I-Box의 IP 주소
	short   RecordingTime;		// 레코드 생성 단위 (단위:초)
	BYTE	ServerType[1];		// 0=UNIS, 1=FTP (피플카운트 로그를 전송할 서버)
	BYTE	Reserved1[1];
	PK_SERVER_INFO UNIS;		// UNIS 서버 정보.
	PK_SERVER_INFO FTP;			// FTP 서버 정보.
	PK_PEOPLE_COUNT_PARAMETER	BranchInfo;	// 근무시간 및 센서 정보
	BYTE	Reserved2[256];
} PK_IBOX_INFO;

#endif
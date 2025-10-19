
#ifndef _SOCKET_CLIENT_TYPE_
#define _SOCKET_CLIENT_TYPE_

//소켓 버퍼 사이즈
//#define SOCKET_BUFFSIZE		20480

#ifdef _CRYPTO
#define START_MARK			'#'
#else
#define START_MARK			'!'
#endif

#define UM_SOCKET_RECEIVE	WM_USER+5000
#define UM_SOCKET_CLOSE		WM_USER+5001

//Terminal Commands
#define CMD_NOTIFY_LOGON				0x01
#define CMD_NOTIFY_LOGOFF				0x02
#define CMD_SEND_CONFIG 				0x03	// N/A (Protocol v2.x)
#define CMD_SEND_TERMINAL_CONFIG_CHANGE	0x04	// N/A
#define CMD_SEND_CONFIG_EX				0x05
#define CMD_REGISTER_CARDNUMBER			0x06
#define CMD_REQUEST_CARDNUMBER			0x07
#define CMD_SEND_TIMESET				0x08
#define CMD_SEND_TIMEREQUIRE			0x09	// S <-- T
#define CMD_NOTIFY_STATUS				0x0A
#define CMD_TERMINAL_LOCK_CONTROL		0x0B
#define CMD_SEND_OPENDOOR				0x0C
#define CMD_REQUEST_TERMINAL_INFO		0x0D	// Using UDP
#define CMD_MOBILE_LOGON_TO_TERMINAL	0x0E
#define CMD_REQUEST_CERTIFYTYPE			0x10
#define CMD_NOTIFY_RESULT				0x11
#define CMD_NOTIFY_CERTIFIED_RESULT_1	0x12	// N/A (Protocol v2.x)
#define CMD_NOTIFY_CERTIFIED_RESULT_2	0x13
#define CMD_NOTIFY_PEOPLE_COUNT			0x14
#define CMD_NOTIFY_ACCESSLOG1			0x15	// N/A (Protocol v2.x)
#define CMD_NOTIFY_ACCESSLOG2			0x16
#define CMD_NOTIFY_AUDITLOG				0x17
#define CMD_REQUEST_PASSBACK_STATUS		0x1A
#define CMD_REQUEST_AUTH_METHOD			0x1B
#define CMD_REQUEST_SERVER_AUTH			0x1C
#define CMD_SEND_FW						0x20
#define CMD_REQUEST_FWVERSION			0x21
#define CMD_RECEIVE_FP_IMAGE1			0x22
#define CMD_RECEIVE_FP_IMAGE2			0x23
#define CMD_VOIP_CONFIGURATION			0x24
#define CMD_SEND_USER					0x25
#define CMD_SEND_USER3					0x27
#define CMD_MOBILE_APP_USER				0x28
#define CMD_USER_AUTO_UPLOAD			0x2a
#define CMD_USER_AUTO_UPLOAD2			0x2b	// 제록스 커스터마이징
#define CMD_SEND_USER3_FACE				0x2c	// 사용자의 얼굴 데이터를 보낸다.
#define CMD_SEND_FACE_REG				0x2d	// 사용자 얼굴 등록

#define CMD_REQUEST_USERDOWN			0x31
#define CMD_SEND_MEALCONFIG 			0x33
#define CMD_REQUEST_MEAL_DATA 			0x34
#define CMD_REQUEST_MEAL_USER			0x35	// 신세계 식수 전용
#define CMD_SEND_CARDLAYOUT 			0x40
#define CMD_WIEGAND_FORMAT				0x41
#define CMD_SEND_ACCESSINFO 			0x42
#define CMD_SEND_ACCESS_SCHEDULE		0x43
#define CMD_SEND_GROUPSHIFT 			0x44	// N/A (0x43으로 대체됨)
#define CMD_GET_TEMPLATE_FROM_TERMINAL  0x45	// smart-i와 iUNIS간 특징점 획득 (UNIS에서는 사용안함)
#define CMD_SEND_WIFI_CONFIG			0x46	// Using APP
#define CMD_DDNS_CONFIG					0x47
#define CMD_SEND_SIREN  				0x52
#define CMD_SEND_PRIVATE_NOTICE			0x53
#define CMD_SEND_ALL_NOTICE				0x54
#define CMD_USER_FILE_DOWNLOAD			0x55
#define CMD_NOTIFY_SENSING_DEVICE		0x60
#define CMD_NOTIFY_EMERGENCY			0x61
#define CMD_SET_EMERGENCY				0x62
#define CMD_BYPASS_TO_IBOX 				0x69
#define CMD_SET_IBOX_INFO				0x71
#define CMD_SET_MCP040					0x75
#define CMD_SEND_MOBILE_SERVERKEY		0x80	//서버키를 단말기에 전송(모바일키 전용)
#define CMD_REQUEST_IMKEY_SERIAL		0x81	//단말기의 시리얼 값을 요청 및 전달
#define CMD_WORKING_TIME				0xB0
#define CMD_WIFI						0xB6
#define CMD_RECEIVE_DEBUG_LOG			0xF5



// Client Command
#define CMD_REQUEST_CLIENTLOGON			0xC1
#define CMD_NOTIFY_CLIENTLOGOFF			0xC2
#define CMD_REQUEST_TERMINALLIST		0xC3	// N/A (CMD_REQUEST_TERMINALLIST_2로 대체죔)
#define CMD_REQUEST_CLIENTLIST			0XC4
#define CMD_BROADCAST_CLIENT_ONOFF		0XC5
#define CMD_REQUEST_TERMINALLIST_2		0xC6
#define CMD_REQUEST_CLIENTLIST_2		0XC7
#define CMD_REQUEST_BLANKID				0XC8
#define CMD_WORK_LOG_UPLOAD				0xC9
#define CMD_NOTIFY_TERMINAL_STATE		0xCA
#define CMD_NOTIFY_ACU_STATE			0xCB
#define CMD_NOTIFY_ACU_ALARM			0xCC
#define CMD_NOTIFY_TO_CLIENT			0xCD
#define CMD_DATABASE_CONFIG				0xCE    // 데이터베이스 정보 변경
#define CMD_SERVICE_CONTROL				0xCF    // 서버 서비스 제어

#define CMD_BROADCAST_SYNCH_DATA		0xD0
#define CMD_REQUEST_PICTURE				0xD5
#define CMD_SEND_USBACCESSLOG			0xD6
#define CMD_SEND_ACCESSLOG				0xD7
#define CMD_REQUEST_DEVICE_DISCOVERY	0xD8
#define CMD_CUSTOMIZE_CMD_1				0xE1
#define CMD_CUSTOMIZE_CMD_2				0xE2
#define CMD_CUSTOMIZE_CMD_3				0xE3
#define CMD_TEST_COMMAND				0xFF

//Mobile Key
#define CMD_SET_MOBILEKEY				0xB1	//모바일키 관리자 설정
#define CMD_MOBILEKEY_STATUS			0xB2	//모바일키 서버 연결 상태
#define CMD_MOBILEKEY_DISCARD			0xB3	//모바일키 폐기
#define CMD_MOBILEKEY_AUTORENEW_SEARCH	0xB4	//모바일키 갱신 대상 목록 조회
#define CMD_MOBILEKEY_AUTORENEW_LIST	0xB5	//모바일키 갱신 대상 전송(1명씩) 서버->클라
#define CMD_MOBILEKEY_AUTORENEW_SET		0xB6	//모바일키 자동 갱신 설정
#define CMD_MOBILEKEY_MANUAL_RENEWAL	0xB7	//모바일키 수동 갱신 설정
#define CMD_MOBILEKEY_NOWISSUE			0xB8	//모바일키 발급
#define CMD_MOBILEKEY_ISSUE_LOG			0xB9	//모바일키 발급이력 조회
#define CMD_MOBILEKEY_MANUAL_SYNC		0xBA	//모바일키 수동 동기화(KeyNo, Period)
#define CMD_MOBILEKEY_VALIDATION		0xBB	//모바일키 유효성 검사
#define CMD_MOBILEKEY_ADMIN_LOGIN_INFO	0xBC	//모바일키 관리자 로그온 정보

//Face Server
#define CMD_REQUEST_AUTH_FACE			0x1D	//얼굴템플릿 매칭 요청
#define CMD_REQUEST_DUPLICATE_FACE		0x1E	//유사 얼굴 템플릿 요청 (단말기, 클라이언트 둘다 사용)


#define BLOCKHEADSIZE	32

#define LEN_HEADER	    32
#define LEN_START       1
#define LEN_COMMAND     1
#define LEN_CID         2
#define LEN_TID		    4
#define LEN_PARAM1      4
#define LEN_PARAM2      4
#define LEN_PARAM3      8
#define LEN_ERRORCODE   4
#define LEN_EXTRADATA   4

#define LEN_TIMEINFO    8

#define POS_START       0     
#define POS_COMMAND     1
#define POS_CID         2
#define POS_TID         4
#define POS_PARAM1      8
#define POS_PARAM2      12
#define POS_PARAM3      16
#define POS_ERRORCODE   24
#define POS_EXTRADATA   28

#define  MAX_SOCKET_BUFFSIZE		EXTRA_DATASIZE + LEN_HEADER	
#endif //_SOCKET_CLIENT_TYPE_
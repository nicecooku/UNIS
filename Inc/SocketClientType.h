
#ifndef _SOCKET_CLIENT_TYPE_
#define _SOCKET_CLIENT_TYPE_

//소켓 버퍼 사이즈
#define SOCKET_BUFFSIZE		20480

#define START_MARK			'!'

#define UM_RCV_PROCESS		WM_USER+1

// Define Command & Response
#define TERMINAL_LOGONOFF			0x01
#define TERMINAL_CONFIG 			0x03
#define TERMINAL_CONFIG_EX 			0x04
#define TERMINAL_TIMESET			0x08
#define TERMINAL_TIMEREQUIRE		0x09
#define TERMINAL_STATUS				0x0a
#define SEND_LOCKSTATUS				0x0b
#define OPEN_DOOR					0x0c
#define REQUIRE_CERTIFYTYPE			0x10
#define CERTIFY_RESULT				0x11
#define CERTIFIED_RESULT			0x12
#define GET_ENTERLOG				0x15
#define DOWNLOAD_PRGM				0x20
#define TERMINAL_VERSION			0x21
#define TERMINAL_USER				0x25
#define CLIENT_LOGON				0xC1
#define CLIENT_LOGOFF				0xc2
#define RECV_TERMINALINFO			0xc3
#define BROADCAST_CLIENTVIEW		0xd0
#define BROADCAST_CONFIGMODIFY		0xe0
#define REGISTER_CARD				0x07
#define TERMINAL_MEALCONFIG 		0x33

/*********************************** 전문형식 ********************************************/
/*																				         */
/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 3Byte     4Byte	    4Byte    */
/*  -------------------------------------------------------------------------------------*/
/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
/*																			             */
/*****************************************************************************************/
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

#define LEN_USERID	    4
#define LEN_AREAID	    2
#define LEN_GATEID	    4 
#define LEN_USERNAME   30 
#define LEN_AREANAME   30 
#define LEN_GATENAME   30 
#define LEN_PWD			8
#define LEN_IDNO	   30
#define LEN_TIMEGATE   804
#define LEN_CANTGATE   404
#define LEN_FINGERDATA 4004
#define LEN_GATEIDFORGROUP 4004
#define LEN_DATELIMIT  17  // "TYYYYMMDDYYYYMMDD" T('Y') : 사용 , T('N') : 사용안함
#define LEN_TIMELIMIT  8  
#define LEN_VOICEDATA  7000
#define LEN_CARDNUM    20

// Define Protocol Data
typedef struct packet_header
{
	BYTE	start;
	BYTE	cmd;
	short	cid;
	long	tid;
	long	pr1;
	long	pr2;
	BYTE	pr3[8];
	BYTE	errCode[4];
	long	extLen;
} PACKET_HEADER;




#endif
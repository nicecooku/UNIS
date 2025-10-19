
#ifndef __PACKETTYPE_H__
#define __PACKETTYPE_H__

/*
- Command to be Required master verification
		CMD_FP_REGISTER_START
		CMD_FP_DELETE
		CMD_SET_OPTION

*/
#define LEN_PACKET_HEADER  12
#define LEN_PACKET_HEADER2 20

// Type define
#ifndef UINT32
#define UINT32 unsigned int
#endif

#ifndef UINT16
#define UINT16 unsigned short
#endif

#ifndef UINT8
#define UINT8 unsigned char
#endif



typedef struct tagCmdPacket
{
   UINT8  Channel;   // 0, 1
   UINT8  Command;
   UINT16 Param1;
   UINT16 Param2;
   UINT16 lwExtraData;   
   UINT16 hwExtraData;      
   UINT8  ErrorCode;
   UINT8  Checksum;
} TCmdPacket;

typedef struct tagCmdPacket2
{
   UINT8  Channel;   // 0, 1
   UINT8  Command;
   UINT16 wParam;
   UINT32 Param1;
   UINT32 Param2;
   UINT32 ExtraData;   
   UINT16 ErrorCode;
   UINT8  Checksum;
   UINT8  ExChecksum;
} TCmdPacket2;


// time structure
typedef struct tagTimeInfo
{
   UINT16 Year;    // 1999~
   UINT16 Month;   // 1 ~ 12
   UINT16 Day;     // 1 ~ 31
   UINT16 Hour;    // 00 - 23
   UINT16 Min;     // 0 - 59
   UINT16 Sec;     // 0 - 59
} TimeInfo;

typedef struct tagTimeInfo2
{
   UINT16 Year;    // 1999~
   UINT8 Month;    // 1 ~ 12
   UINT8 Day;      // 1 ~ 31
   UINT8 Hour;     // 00 - 23
   UINT8 Min;      // 0 - 59
   UINT8 Sec;      // 0 - 59
} TimeInfo2;

// User Record
typedef struct  tagTUserRecord
{
   UINT16 UserId;
   UINT16 MasterFlag;
   UINT8  Minutiae1[400];
   UINT8  Minutiae2[400];
   TimeInfo Time;
} TUserRecord;


// Log Record
typedef struct tagLogRecord
{
   TimeInfo Time;
   UINT16   UserId;
   UINT16   EventNum;
} TLogRecord;

typedef struct tagLogRecord2
{
	UINT32   	UserId;
	TimeInfo2 	Time;
	UINT8		Mode;	// 출근/퇴근/외출등의 상태
	UINT8		Type;	// 지문/패스워드 등의 인증방법
	UINT8 		Result;	// 결과
	UINT8 		Reserved;	

} TLogRecord2;


// OneStop Command
//-------------------------------------------------------------
#define  CMD_PORT_CONNECT		0x50  
#define  CMD_READ_START		    0x51
#define  CMD_READ_END		    0x52
#define  CMD_READ_ONETIME		0x53

//-----------Error code ---------------------------
#define M2ERROR_NONE                        0x00
#define M2ERROR_FLASH_OPEN                  0x01
#define M2ERROR_SENSOR_OPEN                 0x02
#define M2ERROR_REGISTER_FAILED             0x03
#define M2ERROR_VERIFY_FAILED               0x04
#define M2ERROR_ALREADY_REGISTERED_USER     0x05
#define M2ERROR_USER_NOT_FOUND              0x06
#define M2ERROR_INVALID_PASSWORD            0x07
#define M2ERROR_TIMEOUT                     0x08
#define M2ERROR_DB_FULL                     0x09
#define M2ERROR_DB_WRONG_USERID             0x0A
#define M2ERROR_DB_NO_DATA                  0x0B
#define M2ERROR_EXTRACT_FAIL                0x0C
#define M2ERROR_MEMALLOC_FAILED             0x0D
#define M2ERROR_SERIAL_OPEN                 0x0E
#define M2ERROR_NOT_IMPLEMENTED             0x0F
#define M2ERROR_FUNCTION_FAIL               0x10
#define M2ERROR_INSUFFICIENT_DATA           0x11
#define M2ERROR_FLASH_WRITE_ERROR           0x12
#define M2ERROR_FLASH_READ_ERROR            0x13
#define M2ERROR_INVALID_PARAM               0x14
#define M2ERROR_MASTERFP_NOT_FOUND          0x15
#define M2ERROR_MASTERCOUNT_EXCEED          0x16
#define M2ERROR_AUTHENTICATION_FAIL         0x17
#define M2ERROR_ROOT_CANNOT_BE_DELETED      0x18
#define M2ERROR_ROOT_ALREADY_REGISTERED     0x19
#define M2ERROR_FPCHANGE_FAILED             0x1A
#define M2ERROR_IDENTIFY_FAILED             0x1B
#define M2ERROR_FLASH_ERASE_ERROR           0x1C
#define M2ERROR_VERIFY_FAKE                 0x1D
#define M2ERROR_TIME_ERROR                  0x1E
#define M2ERROR_SEARCHING_FOR_IDENTIFY      0x1F
#define M2ERROR_INVALID_USERDATA_SIZE       0x20
#define M2ERROR_INVALID_USERDATA_ADDRESS    0x21
#define M2ERROR_MUST_BE_SET_DATA_LENGTH     0x22


#define M2ERROR_UNKNOWN_COMMAND             0xFF


// --------- Serial port Channel-------------------
#define SERIAL_CHANNEL_0                    0x00  // default channel
#define SERIAL_CHANNEL_1                    0x01


// --------- Serial port Speed -------------------
#define SPEED_115200                     0x001
#define SPEED_57600                      0x003
#define SPEED_38400                      0x005
#define SPEED_19200                      0x00B
#define SPEED_14400                      0x00F
#define SPEED_9600                       0x017
#define SPEED_2400                       0x05F
#define SPEED_1200                       0x0BF


#endif
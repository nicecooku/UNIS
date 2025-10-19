#ifndef _MCP040_DEF_H
#define _MCP040_DEF_H
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/*
typedef enum {
    cpmaster,
	vsr20DSC,
	vsr20DRF,
	acf100,
	ac1000,
	ac2100,
	ac4000,
	ac5000,
	ac6000,
	sr100,
	wiegand,
	unknown,	
	ENDTYPE  		
}_readerTypes_;
*/

typedef enum {
    cpmaster,
		vsr20DSC,
		vsr20DRF,
		acf100,
		ac1000,
		ac2100,
		ac4000,
		ac5000,
		ac6000,
		sr100,
		wiegand,
		unknown,
		oem,
		ac7000,
		ac2200,
		HID,
		FMD,
		MAX_TYPE = 25,
		ENDTYPE = 0xff
}_readerTypes_;

typedef enum 
{
	accessMode,
	armdisMode
} readerMode; 

/* Zone types typedef */
typedef enum 
{
    UNUSED_type = 0,
	EXIT1_type,
	EXIT2_type,
	INSTANT_type,  
	INTERIOR_type,
	EMERGENCY24_type,
	SILENTPANIC_type,
	WATER_type,
	GASZ_type,
	FIREZ_type,
	ENTRYEXIT_type,
	EASALARM_type,
	EASACLOSS_type,
	EASFIRE_type,
	ATM_type,
	FIREZtbl_type,
	ARMDIS_type,
	EndNoType
} Zone_TypeDef;

/* MCP-040 structure v1.0
typedef struct {	
	//_readerTypes_  type;			          //Smart-RD, ACF100, other..
	BYTE  type;					// read only field
	BYTE  doorNum;		        //Door Num(0~3)
	BYTE  partition;	        // 0-3
	BYTE  level;
	BYTE  openTime;             // door open period 0 = always locked, FF=always open ( 1~254 seconds)
	//readerMode  mode;                       // 0=access, 1=arm/disarm, 2=all
	BYTE  mode;
	BYTE  resv[2];
}__consoleOptions__;
*/

typedef struct mcp040_partlock
{
	BYTE	lock1		:1;
	BYTE	lock2		:1;
	BYTE	lock3		:1;	
	BYTE	lock4		:1;

	BYTE	part1		:1; 
	BYTE	part2		:1;
	BYTE	part3		:1;
	BYTE	part4		:1;
} MCP040_PARTLOCK;

typedef struct {	
	BYTE  type;				// Smart-RD, ACF100, other..
	BYTE  partlock[1];		    // partition bits upper/lock bits lower
	BYTE  openTime;         // door open period 0 = always locked, FF=always open ( 1~254 seconds)
	BYTE  mode;             // 0=access, 1=arm/disarm, 2=all
	
	struct {
		char entry[4];//int entry;          // antipass-back entry code ascii
		char exit[4];//int exit;           // antipass-back exit code ascii
		BYTE  type;         // antipass-back type = 0 disabled, 1 hard, 2 soft, 3 timed
		struct {
		  BYTE hour;		// 0-23
		  BYTE min;			// 0-59
		  BYTE sec;		    // 0-59
		} t;
	} pb;
	BYTE logmode;			// 2016.03.04 이재우 추가
	BYTE resv[15];          // reserved

}__readerOptions__;			// 32 bytes

typedef enum 
{
	chime = 0x01,
	unlockondisarm = 0x02
} partOptions; 

typedef struct {	
	BYTE  	Enable;				//0 : Disable, 1 : Enable
	BYTE	resv[3];
	BYTE    name[16];			// partition name
	BYTE  	Account[4];			// not used
	BYTE    Part_EntryDelay1;	//0 ~ 255 Sec		
	BYTE 	Part_EntryDelay2;	//0 ~ 255 Sec		
	BYTE 	Part_ExitDelay1;	//0 ~ 255 Sec		
	BYTE 	Part_ExitDelay2;	//0 ~ 255 Sec		
	short 	sirenTime;          // 0-no action, 1~65535 seconds
	BYTE 	alarmCount;			// 0~255     
	BYTE    options;			// see 'partOptions' bit define
} __partition__;

typedef enum 
{
  pgm_unused,
  pgm_auth,           // matching success
  pgm_noauth,         // matching failed
  pgm_sched,          // scheduled output
  pgm_alarm,          // alarm output  
  pgm_tbl,            // tbl (ac loss, battery, bell, comm)
  pgm_armStat,        // arm/disarm status
  pgm_fire,           // fire alarm
  pgm_silent,         // silent alarm
  pgm_otl,            // open too long ( door#1-4)
  pgm_forced,         // door forced (door#1-4)
} PGM_TypeDef; 

typedef enum 
{
	pgmin_unused,
	pgmin_egressNC, 
	pgmin_egressNO,   
	pgmin_fireNC, 
	pgmin_fireNO,   
	pgmin_securityNC, 
	pgmin_securityNO, 
	pgmin_end,   
} PGM_TypeInDef;


typedef struct {	
	//PGM_TypeDef type; 
	BYTE		time;                  	// activation time - 255 = toggle, 0-254 seconds
	BYTE		param1;                 // door#, partition#, schedule# 0-255
	BYTE		param2; 
	BYTE        type;					// PGM_TypeDef
	BYTE		resv[4];
} __pgmOptions__;						// 8 bytes

typedef struct {	
	BYTE       zone;					// assign zone number 0-7, 0xff = N/A
	BYTE       option;					// 0x01 - door forced enabled/disabled
	BYTE	   otlwarn;					// delay before open too long warning 0-255
	BYTE       resv[5];
} __doorOptions__;						// 8 bytes

typedef struct {	
	BYTE       type;					// see PGM_TypeInDef
	BYTE       time;
	BYTE       option;
	BYTE       resv[5];      
} __inputOptions__;						// 8 bytes

typedef struct {
    BYTE ForceArm;
	BYTE card_format[2];		// (0=Default, 1=Hexa, 2=Decimal, 3=3:5Decimal
    BYTE LineTestTime;
    int term_id;
    BYTE time_sync; 
	BYTE zoneEOL;				// 1 = zone require resistors, 0= no resistors
	BYTE insoplog;
	BYTE connectmode;			//new v2.0 firmware
	BYTE passbackmode;			//new v2.0 firmware
	BYTE resv[19];
} __systemOptions__;

typedef struct {
    BYTE num;
    BYTE name[10];    
	BYTE resp;         	// fast = 1, 0 = slow
    BYTE dble;			// 1= enable 0=disable (zone double)
    BYTE partition;		// 0-3
	BYTE type;
	BYTE resv[17];
} __zoneconfig__;


/*******************************************************************************
**
**     structure: appconfig
**               
**     Description: Main setting structure
**
*******************************************************************************/
/* MCP-040 structure v1.0
#define MAX_CP040_READER		10
#define MAX_CP040_PARTITION		4
#define MAX_CP040_ZONE			8
#define MAX_CP040_PGM			4
#define MAX_CP040_DOOR			4
#define MAX_CP040_INPUT			4

struct appconfig {
    // struct flashinfo sectinfo;
	struct netInfo netSettings;
    __consoleOptions__     		 reader[MAX_CP040_READER];     // max reader + 2(wiegand)
    __partition__                part[MAX_CP040_PARTITION];
    __zoneconfig__               zone[MAX_CP040_ZONE];
    __pgmOptions__               pgm[MAX_CP040_PGM];
    __doorOptions__              door[MAX_CP040_DOOR];
    __inputOptions__             inputs[MAX_CP040_INPUT];
    __systemOptions__            sysOpt;
	udp_setconfig				 udpset;
	BYTE						 resv[347];
	
};


typedef struct mcp040_option_flag
{
	DWORD	Console		:1; 
	DWORD	Partition   :1;
	DWORD	Zone		:1;
	DWORD	PgmOutput	:1;
	DWORD	PgmInput	:1;
	DWORD	Door		:1;
	DWORD	System		:1;	
	DWORD	Network		:1;
} MCP040_OPTION_FLAG;
*/
#define MAX_CP040_READER		12
#define MAX_CP040_PARTITION		4
#define MAX_CP040_ZONE			8
#define MAX_CP040_PGM			8
#define MAX_CP040_DOOR			4
#define MAX_CP040_INPUT			4

struct appconfig {
    // struct flashinfo sectinfo;
	struct netInfo				 netSettings;
    __readerOptions__     		 reader[MAX_CP040_READER];     // max reader + 2(wiegand)
    __partition__                part[MAX_CP040_PARTITION];
    __zoneconfig__               zone[MAX_CP040_ZONE];
    __pgmOptions__               pgm[MAX_CP040_PGM];
    __doorOptions__              door[MAX_CP040_DOOR];
    __inputOptions__             inputs[MAX_CP040_INPUT];
    __systemOptions__            sysOpt;
	udp_setconfig				 udpset;
	BYTE						 resv[116]; // MCP-040에서는 11bytes 할당됨. 2015.02.23 이재우 확인
	
};

typedef struct mcp040_option_flag
{
	DWORD	Console		:1; 
	DWORD	Partition   :1;
	DWORD	Zone		:1;
	DWORD	PgmOutput	:1;
	DWORD	PgmInput	:1;
	DWORD	Door		:1;
	DWORD	System		:1;	
	DWORD	Network		:1;
} MCP040_OPTION_FLAG;

#endif
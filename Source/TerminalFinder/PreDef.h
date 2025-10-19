///////////////////////////////////////////////////////////////////////////////
// PreDef.h

#ifndef _PREDEF_H_
#define _PREDEF_H_

// Define System Color
const COLORREF BACKCOLOR = RGB(255,255,255); //RGB(235,243,247); //RGB(243,251,221); 
const COLORREF BACKBTCOLOR = RGB(243,251,221); 
const COLORREF BUTTONCOLOR = RGB(231,247,187);
const COLORREF BORDER1 = RGB(150,198,23);
const COLORREF BORDER2 = RGB(185,233,61);
//const COLORREF BORDER21 = RGB(51,153,204);		// blue tone
//const COLORREF BORDER22 = RGB(148,200,248); 
const COLORREF BLACK = RGB(1, 1, 1);
const COLORREF DKGRAY = RGB(128, 128, 128);
const COLORREF FRAMETEXT = RGB(0,102,204); //RGB(0, 66, 132);
//const COLORREF FRAMETEXT2 = RGB(16,140,231);
const COLORREF FRAMEBORDER = RGB(51,153,204);
const COLORREF WHITE =   RGB(255,255,255);
const COLORREF LISTLINE = RGB(246,249,255);

typedef struct terminal_network_info
{
	BYTE	NetworkType;
	BYTE	IP[4];
	BYTE	Subnet[4];
	BYTE	Gateway[4];
	BYTE	Reserved[3];
} TERMINAL_NETWORK_INFO, *TERMINAL_NETWORK_INFO_PTR;

typedef struct server_info
{
	BYTE	IP[4];
	short	Port;
	BYTE	Reserved[2];
} SERVER_INFO, *SERVER_INFO_PTR;

typedef struct terminal_basic_info
{
	unsigned long	TerminalID;
	BYTE			Reserved1[4];
	TERMINAL_NETWORK_INFO	Terminal;
	SERVER_INFO				Server;
	BYTE					Version[64];
	BYTE					MacAddr[6];
	BYTE					LockingFlag;
	BYTE					Reserved2;
	BYTE					SiteKey[24];
	BYTE					Password[16];
	BYTE					NewPassword[16];
	BYTE					Reserve3[80];
	
} TERMINAL_BASIC_INFO, *TERMINAL_BASIC_INFO_PTR;

typedef struct packet_header
{
	BYTE	Start;
	BYTE	Command;
	short	ClientID;
	long	TerminalID;
	long	Param1;
	long	Param2;
	BYTE	Param3[8];
	BYTE	ErrorCode[4];
	short	ExtraDataLen;
	BYTE	HeaderCheckSum; // 30 Bytes 에대한 체크섬
	BYTE	ExtraCheckSum;	// ExtraData에대한 체크섬

} PACKET_HEADER;

#endif

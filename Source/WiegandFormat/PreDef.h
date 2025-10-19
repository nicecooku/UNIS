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

struct	stWiegandParity
{
	BYTE	type; // 0:Unused, 1:Odd Parity, 2:Even Parity
	BYTE	position;
	BYTE	reserved[2];
	BYTE	bitMask[16];
};

struct	stWiegandCardInfo
{
	BYTE	type; // 0:Unused, 1:Binary, 2:Decimal String, 3:Hexa String
	BYTE	digit;
	BYTE	endian; // 0:MSB, 1:LSB
	BYTE	reserved0;
	BYTE	bitMask[16];
};

struct	stWiegandIn
{
	BYTE	bitLen;
	BYTE	portState;
	BYTE	parityBitCnt;
	BYTE	reserved0;
	DWORD	tpi;
	DWORD	tpw;
	stWiegandCardInfo	ci[5];
	stWiegandParity		pi[10];
};

struct	stWiegandOut
{
	BYTE	bitLen;
	BYTE	portState;
	BYTE	parityBitCnt;
	BYTE	sendFail;
	BYTE	byPass;
	BYTE	reserved0;
	BYTE	reserved1;
	BYTE	reserved2;
	DWORD	tpi;
	DWORD	tpw;
	DWORD	siteCode;
	DWORD	failID;
	BYTE	maskValue0[16];
	BYTE	maskValue1[16];
	BYTE	maskSiteCode[16];
	BYTE	maskUserID[16];
	stWiegandParity		pi[10];
};

#endif

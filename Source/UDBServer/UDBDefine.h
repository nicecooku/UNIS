#if !defined(_UDBDEFINE_H__INCLUDE_)
#define _UDBDEFINE_H__INCLUDE_

// 프로토콜 Command 정의
#define CMD_SVRCONNECT			0x01
#define CMD_ODBCGETSOURCE		0x11
#define CMD_ODBCSETENTRY		0x12
#define CMD_DBCONNECT			0x21
#define CMD_DISCONNECT			0x22
#define CMD_SETTRANSACTMODE		0x23
#define CMD_RECORDREAD			0x31
#define CMD_RECORDWRITE			0x32
#define CMD_RECORDUPDATE		0x33
#define CMD_RECORDDELETE		0x34
#define CMD_FETCHREAD			0x35
#define CMD_FETCHGET			0x36
#define CMD_FETCHWRITE			0x37
#define CMD_FETCHPUT			0x38
#define CMD_FETCHEND			0x39
#define CMD_GETRECORDCOUNT		0x50
#define CMD_GETFIELDLENGTH		0x51
#define CMD_EXECUTEQUERY		0x90
#define CMD_EXECUTETRANSACT		0x91




#define RSP_OK			0x00
#define RSP_NODATA		0x01
#define RSP_ERROR		0x99

// Define Parameter Type
#define PMT_NORMAL		0x00	// Not Use(None Error Setting)
#define PMT_STRING		0x11
#define PMT_VALUE1		0x12
#define PMT_VALUE2		0x13
#define PMT_VALUE4		0x14
#define PMT_COLTYPE		0x20
#define PMT_COLDATA		0x21
#define PMT_COLITEM		0x22
#define PMT_ERRORSYS	0x91
#define PMT_ERRORSOCK	0x92
#define PMT_ERRORDB		0x93
#define PMT_ERRORETC	0x94
#define PMT_ERRORCMD	0x95


// Define Error Code(PMT_ERRORETC)
#define ERR_MUTEX		"MUTEX"
#define ERR_REGKEY		"REGKY"
#define ERR_THREAD		"THRED"
#define ERR_TIMEOUT		"TMOUT"
#define ERR_FORMAT		"ERFMT"
#define ERR_SETENTRY	"ESENT"
#define ERR_MEMORY		"OFMEM"
#define ERR_RECONNECT	"RECON"
#define ERR_SOCKFAIL	"SFAIL"
#define ERR_SOCKCLOSED	"SCLSD"
#define ERR_ALLOCHENV	"AHENV"
#define ERR_ALLOCHDBC	"AHDBC"
#define ERR_ALLOCSTMT	"ASTMT"
#define ERR_DBLHDBC		"DHDBC"
#define ERR_DBLSTMT		"DSTMT"
#define ERR_NONEHDBC	"NHDBC"
#define ERR_NONESTMT	"NSTMT"
#define ERR_COMMAND		"ERCMD"
#define ERR_DBSOURCE	"ERSRC"
#define ERR_UNKNOWNDB	"UNKDB"


// Define Column Type
#define COL_CHAR		0x01
#define COL_VCHAR		0x02
#define COL_LVCHAR		0x03
#define COL_BINARY		0x04
#define COL_VBINARY		0x05
#define COL_LVBINARY	0x06
#define COL_BYTE		0x07
#define COL_SHORT		0x08
#define COL_LONG		0x09


struct ColumnInfo
{
	BYTE	type;
	long	size;
	void	*pBuf;
	long	*pLen;
};

struct ParamData
{
	BYTE	type;	// Param Item Type
	long	len;	// Param Item Length
	BYTE	*data;	// Param Item Data
};

struct PacketItem
{
	BYTE		type;		// Packet Type
	CPtrList	paramList;	// Params List 
};

#endif // !defined(_UDBDEFINE_H__INCLUDE_)


#ifndef _DDNS_H_
#define _DDNS_H_

// Error define
#define DDNSERR_NONE			"0000"
#define DDNSERR_UNKNOWN			"1000"
#define DDNSERR_DUP_DOMAIN		"1001"
#define DDNSERR_DIFF_MAC		"1002"
#define DDNSERR_DB_UPDATE		"1003"
#define DDNSERR_DB_INSERT		"1004"
#define DDNSERR_DB_READ			"1005"
#define DDNSERR_RESOLVE_IP		"1006"


typedef struct ddns_packet_header
{
	BYTE		Start;
	BYTE		Command;
	BYTE		ProtocolVer[2];
	BYTE		Param[8];
	BYTE		ErrorCode[4];
	USHORT		ExtraLen;
	BYTE		HeaderCheckSum;
	BYTE		ExtraCheckSum;
} DDNS_PACKET_HEADER;

typedef struct ddns_dynamic_update_req
{
	BYTE	ContractNo[12];
	BYTE	HostName[32];
	BYTE	MacAddr[6]; 
	BYTE	HostType;
	BYTE	AdFamily;
	BYTE	LocalIP[16];
	USHORT  Port[4];
	BYTE	Reserved[4];
} DDNS_DYNAMIC_UPDATE_REQ;

typedef struct ddns_dynamic_update_res
{
	BYTE	ContractNo[12];
	BYTE	HostName[32];
	BYTE	MacAddr[6]; 
	BYTE	HostType;
	BYTE	AdFamily;
	BYTE	ExternalIP[16];
	USHORT  Port[4];
	BYTE	Reserved[4];
} DDNS_DYNAMIC_UPDATE_RES;

typedef struct ddns_get_host_req
{
	BYTE	ContractNo[12];
	BYTE	HostName[32];
	BYTE	MacAddr[6]; 
	BYTE	HostType;
	BYTE	AdFamily;
	BYTE	LocalIP[16];
	BYTE	Reserved[12];
} DDNS_GET_HOST_REQ;

typedef struct ddns_get_host_res
{
	BYTE	ContractNo[12];
	BYTE	HostName[32];
	BYTE	MacAddr[6]; 
	BYTE	HostType;
	BYTE	AdFamily;
	BYTE	HostIP[16];
	USHORT  Port[4];
	BYTE	Reserved[4];
} DDNS_GET_HOST_RES;

typedef struct ddns_a_record
{
	char	ContractNo[13];
	char	HostName[33];
	char	MacAddr[13];
	int		ServerType;
	int		LocalAdFamily;
	char	LocalIP[40];
	int		ExtAdFamily;
	char	ExternalIP[40];
	int		Port[4];
	char	UpdateDate[15];
} DDNS_A_RECORD;

#endif
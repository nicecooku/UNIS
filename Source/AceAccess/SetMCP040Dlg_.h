#if !defined(AFX_SETMCP040DLG_H__A6CF8714_9A62_40BE_B58C_4E54ADF8754B__INCLUDED_)
#define AFX_SETMCP040DLG_H__A6CF8714_9A62_40BE_B58C_4E54ADF8754B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040Dlg.h : header file
//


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
	readerEnd,
	ENDTYPE  
		
}_readerTypes_;
*/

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

typedef struct {	
	//_readerTypes_  type;			          //Smart-RD, ACF100, other..
	BYTE  type;
	BYTE  doorNum;		         //Door Num(0~3)
	BYTE  partition;		         // 0-3
	BYTE  level;
	BYTE  openTime;                       // door open period 0 = always locked, FF=always open ( 1~254 seconds)
	//readerMode  mode;                       // 0=access, 1=arm/disarm, 2=all
	BYTE  mode;
	BYTE  resv[2];
}__consoleOptions__;

typedef enum 
{
	chime = 0x01,
	unlockondisarm = 0x02
} partOptions; 

typedef struct {	
	BYTE  	Enable;				//0 : Disable, 1 : Enable
	BYTE	resv[3];
	BYTE    name[16];                    			 // partition name
	BYTE  	Account[4];				// not used
	BYTE    Part_EntryDelay1;			//0 ~ 255 Sec		
	BYTE 	Part_EntryDelay2;			//0 ~ 255 Sec		
	BYTE 	Part_ExitDelay1;			//0 ~ 255 Sec		
	BYTE 	Part_ExitDelay2;			//0 ~ 255 Sec		
	short 	sirenTime;                    // 0-no action, 1~65535 seconds
	BYTE 	alarmCount;			 // 0~255     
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
	pgm_wiebuz,         // wiegand buzzer
	pgm_wieled,         // wiegand led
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
	BYTE		time;                      	 // activation time - 255 = toggle, 0-254 seconds
	BYTE		param1;                     // door#, partition#, schedule# 0-255
	BYTE		param2; 
	BYTE        type; //PGM_TypeDef
	BYTE		resv[4];
} __pgmOptions__;

typedef struct {	
	BYTE       zone;                       // assign zone number 0-7
	BYTE       option;
	BYTE	   otlwarn;
	BYTE       resv[5];
} __doorOptions__;

typedef struct {	
	BYTE       type;
	BYTE       time;
	BYTE       option;
	BYTE       resv[5];      
} __inputOptions__;

typedef struct {
    BYTE ForceArm;
	BYTE card_format[2];
    BYTE LineTestTime;
    int term_id;
    BYTE time_sync; 
	BYTE zoneEOL;
	BYTE resv[22];
} __systemOptions__;

typedef struct {
    BYTE num;
    BYTE name[10];    
	BYTE resp;         	// fast = 1, 0 = slow
    BYTE dble;  	// 1= enable 0=disable (zone double)
    BYTE partition;	// 0-3
	BYTE type;
	BYTE resv[17];
} __zoneconfig__;

typedef union _tag_IP_ADRESS {
	int			ul;
	BYTE			uc[4];
} IP_ADDRESS;

struct netInfo {
	int nettype;
	IP_ADDRESS addr_cip;
	IP_ADDRESS addr_gw;
	IP_ADDRESS addr_subnet;
	IP_ADDRESS addr_sip;
	IP_ADDRESS dhcp_addr_cip;
	IP_ADDRESS dhcp_addr_gw;
	IP_ADDRESS dhcp_addr_subnet;
	int sport;
};
// uc[0] = 192, uc[1]=168,uc[2]=0,uc[3]=1

struct udp_setconfig {
	BYTE  lock_flag;	// 0=UDP¢¬| AI¢¯eCI¢¯¨Ï ©ø¡¿¨¡¢ç¢¯oA¨Ï ¨ù©øA¢´ ¨¬?¡Æ©¡¡Æ¢®¢¥E, 1=UDP¡ÆE¡ío¢¬¢¬ ¡Æ¢®¢¥E(¨¬?¡Æ©¡¨¬O¡Æ¢®)
	BYTE  reserved[3];
	BYTE  sitekey[24];
	BYTE  password[16];
}; 
/*******************************************************************************
**
**     structure: appconfig
**               
**     Description: Main setting structure
**
*******************************************************************************/

struct appconfig {
    // struct flashinfo sectinfo;
	struct netInfo netSettings;
    __consoleOptions__     		 reader[10];     // max reader + 2(wiegand)
    __partition__                part[4];
    __zoneconfig__               zone[8];
    __pgmOptions__               pgm[4];
    __doorOptions__              door[4];
    __inputOptions__             inputs[4];
    __systemOptions__            sysOpt;
	udp_setconfig				 udpset;
	BYTE						 resv[347];
	
};



/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg_ dialog

class CSetMCP040Dlg_ : public CDialog
{
	// Construction
public:
	CSetMCP040Dlg_(CWnd* pParent = NULL);   // standard constructor
	
	void RefreshControls();
	void SetConfig(appconfig config);
	appconfig GetConfig();
	void ChangeControlStatus(BOOL status);
	
	
	appconfig m_appConfig;
	
	int m_consoleIndex;
	int m_partitionIndex;
	int m_zoneIndex;
	int m_pgmIndex;
	int m_doorIndex;
	int m_inputIndex;
	int m_systemIndex;

	long m_TerminalID;
	long m_ClientID;
	BYTE cmdPara;
	CString m_msg;
	
	
	// Dialog Data
	//{{AFX_DATA(CSetMCP040Dlg_)
	enum { IDD = IDD_SET_MCP040_ };
	CComboBox	m_cbPgmInputType;
	CEdit	m_ctlmsg;
	CIPAddressCtrl	m_ipAddrSubnet;
	CIPAddressCtrl	m_ipAddrSip;
	CIPAddressCtrl	m_ipAddrGw;
	CIPAddressCtrl	m_ipAddrDhcpSubnet;
	CIPAddressCtrl	m_ipAddrDhcpGw;
	CIPAddressCtrl	m_ipAddrDhcpCip;
	CIPAddressCtrl	m_ipAddrCip;
	CComboBox	m_cbDoorZone;
	CComboBox	m_cbPgmType;
	CComboBox	m_cbZoneDble;
	CComboBox	m_cbZoneResp;
	CComboBox	m_cbZoneType;
	CComboBox	m_cbReaderType;
	CComboBox	m_cbReaderMode;
	int		m_csReaderMode;
	int		m_csReaderType;
	int		m_csLevel;
	BOOL	m_ptEnable;
	CString	m_ptAccount;
	CString	m_ptName;
	CString	m_ptOption;
	CString	m_znName;
	int		m_znNum;
	int		m_znType;
	int		m_pgmType;
	CString	m_pgmParam2;
	int		m_drZone;
	int		m_ptEntryDelay1;
	int		m_ptEntryDelay2;
	int		m_ptExitDelay1;
	int		m_ptExitDelay2;
	int		m_ptSirenTime;
	int		m_ptAlarmCount;
	BOOL	m_ptChime;
	int		m_pgmParam1;
	int		m_pgmTime;
	BOOL	m_pgmInverted;
	int		m_piTime;
//	int		m_piType;

//	BOOL	m_sysForceArm;
	BOOL	m_sysTimeSync;
	int		m_sysLineTestTime;
	int		m_netSport;
	int		m_csDoorNum;
	int		m_csOpenTime;
	BOOL	m_znDble;
	BOOL	m_znResp;
	int		m_staticip;
	int		m_nPgmInputParam;
	//}}AFX_DATA
	
	
	// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040Dlg_)
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL
	
	// Implementation
protected:
	
	// Generated message map functions
	//{{AFX_MSG(CSetMCP040Dlg_)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbConsoleSequence();
	afx_msg void OnSelchangeCbPartitionSequence();
	afx_msg void OnSelchangeCbZoneSequence();
	afx_msg void OnSelchangeCbPgmSequence();
	afx_msg void OnSelchangeCbDoorSequence();
	afx_msg void OnSelchangeCbInputSequence();
	afx_msg void OnBtOk();
	afx_msg void OnBtCSApply();
	afx_msg void OnBtPTApply();
	afx_msg void OnBtZNApply();
	afx_msg void OnBtPGMApply();
	afx_msg void OnBtDRApply();
	afx_msg void OnBtInputApply();
	afx_msg void OnNetworkMode();
	afx_msg void OnBtCancel();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnBtRefresh();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040DLG_H__A6CF8714_9A62_40BE_B58C_4E54ADF8754B__INCLUDED_)

#if !	defined(AFX_SETMCP040DLG_H__9B208812_E57F_4350_9655_0A55E3182D89__INCLUDED_)
#define AFX_SETMCP040DLG_H__9B208812_E57F_4350_9655_0A55E3182D89__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040Dlg.h : header file
//
#include "SetMCP040SirenTab.h"
#include "SetMCP040TabCtrl.h"


// typedef enum {
//     cpmaster,
// 	vsr20DSC,
// 	vsr20DRF,
// 	acf100,
// 	ac1000,
// 	ac2100,
// 	ac4000,
// 	ac5000,
// 	ac6000,
// 	sr100,
// 	readerEnd,
// 	ENDTYPE  
// 		
// }_readerTypes_;
// 
// typedef enum 
// {
// 	accessMode,
// 	armdisMode
// } readerMode; 
// 
// /* Zone types typedef */
// typedef enum 
// {
//     UNUSED_type = 0,
// 	EXIT1_type,
// 	EXIT2_type,
// 	INSTANT_type,  
// 	INTERIOR_type,
// 	EMERGENCY24_type,
// 	SILENTPANIC_type,
// 	WATER_type,
// 	GASZ_type,
// 	FIREZ_type,
// 	ENTRYEXIT_type,
// 	EASALARM_type,
// 	EASACLOSS_type,
// 	EASFIRE_type,
// 	ATM_type,
// 	FIREZtbl_type,
// 	ARMDIS_type,
// 	EndNoType
// } Zone_TypeDef;
// 
// typedef struct {	
// 	//_readerTypes_  type;			          //Smart-RD, ACF100, other..
// 	BYTE  type;
// 	BYTE  doorNum;		         //Door Num(0~3)
// 	BYTE  partition;		         // 0-3
// 	BYTE  level;
// 	BYTE  openTime;                       // door open period 0 = always locked, FF=always open ( 1~254 seconds)
// 	//readerMode  mode;                       // 0=access, 1=arm/disarm, 2=all
// 	BYTE  mode;
// 	BYTE  resv[2];
// }__consoleOptions__;
// 
// typedef enum 
// {
// 	chime = 0x01,
// 	unlockondisarm = 0x02
// } partOptions; 
// 
// typedef struct {	
// 	BYTE  	Enable;				//0 : Disable, 1 : Enable
// 	BYTE	resv[3];
// 	BYTE    name[16];                    			 // partition name
// 	BYTE  	Account[4];				// not used
// 	BYTE    Part_EntryDelay1;			//0 ~ 255 Sec		
// 	BYTE 	Part_EntryDelay2;			//0 ~ 255 Sec		
// 	BYTE 	Part_ExitDelay1;			//0 ~ 255 Sec		
// 	BYTE 	Part_ExitDelay2;			//0 ~ 255 Sec		
// 	short 	sirenTime;                    // 0-no action, 1~65535 seconds
// 	BYTE 	alarmCount;			 // 0~255     
// 	BYTE    options;			// see 'partOptions' bit define
// } __partition__;
// 
// typedef enum 
// {
// 	pgm_unused,
// 	pgm_auth,           // matching success
// 	pgm_noauth,         // matching failed
// 	pgm_sched,          // scheduled output
// 	pgm_alarm,          // alarm output  
// 	pgm_tbl,            // tbl (ac loss, battery, bell, comm)
// 	pgm_armStat,        // arm/disarm status
// 	pgm_fire,           // fire alarm
// 	pgm_wiebuz,         // wiegand buzzer
// 	pgm_wieled,         // wiegand led
// } PGM_TypeDef; 
// 
// typedef enum 
// {
// 	pgmin_unused,
// 	pgmin_egressNC, 
// 	pgmin_egressNO,   
// 	pgmin_fireNC, 
// 	pgmin_fireNO,   
// 	pgmin_securityNC, 
// 	pgmin_securityNO, 
// 	pgmin_end,   
// } PGM_TypeInDef;
// 
// 
// typedef struct {	
// 	//PGM_TypeDef type; 
// 	BYTE		time;                      	 // activation time - 255 = toggle, 0-254 seconds
// 	BYTE		param1;                     // door#, partition#, schedule# 0-255
// 	BYTE		param2; 
// 	BYTE        type; //PGM_TypeDef
// 	BYTE		resv[4];
// } __pgmOptions__;
// 
// typedef struct {	
// 	BYTE       zone;                       // assign zone number 0-7
// 	BYTE       option;
// 	BYTE	   otlwarn;
// 	BYTE       resv[5];
// } __doorOptions__;
// 
// typedef struct {	
// 	BYTE       type;
// 	BYTE       time;
// 	BYTE       option;
// 	BYTE       resv[5];      
// } __inputOptions__;
// 
// typedef struct {
//     BYTE ForceArm;
// 	BYTE card_format[2];
//     BYTE LineTestTime;
//     int term_id;
//     BYTE time_sync; 
// 	BYTE zoneEOL;
// 	BYTE resv[22];
// } __systemOptions__;
// 
// typedef struct {
//     BYTE num;
//     BYTE name[10];    
// 	BYTE resp;         	// fast = 1, 0 = slow
//     BYTE dble;  	// 1= enable 0=disable (zone double)
//     BYTE partition;	// 0-3
// 	BYTE type;
// 	BYTE resv[17];
// } __zoneconfig__;
// 
// typedef union _tag_IP_ADRESS {
// 	int			ul;
// 	BYTE			uc[4];
// } IP_ADDRESS;
// 
// struct netInfo {
// 	int nettype;
// 	IP_ADDRESS addr_cip;
// 	IP_ADDRESS addr_gw;
// 	IP_ADDRESS addr_subnet;
// 	IP_ADDRESS addr_sip;
// 	IP_ADDRESS dhcp_addr_cip;
// 	IP_ADDRESS dhcp_addr_gw;
// 	IP_ADDRESS dhcp_addr_subnet;
// 	int sport;
// };
// // uc[0] = 192, uc[1]=168,uc[2]=0,uc[3]=1
// 
// struct udp_setconfig {
// 	BYTE  lock_flag;	// 0=UDP¢¬| AI¢¯eCI¢¯¨Ï ©ø¡¿¨¡¢ç¢¯oA¨Ï ¨ù©øA¢´ ¨¬?¡Æ©¡¡Æ¢®¢¥E, 1=UDP¡ÆE¡ío¢¬¢¬ ¡Æ¢®¢¥E(¨¬?¡Æ©¡¨¬O¡Æ¢®)
// 	BYTE  reserved[3];
// 	BYTE  sitekey[24];
// 	BYTE  password[16];
// }; 
// /*******************************************************************************
// **
// **     structure: appconfig
// **               
// **     Description: Main setting structure
// **
// *******************************************************************************/
// 
// struct appconfig {
//     // struct flashinfo sectinfo;
// 	struct netInfo netSettings;
//     __consoleOptions__     		 reader[10];     // max reader + 2(wiegand)
//     __partition__                part[4];
//     __zoneconfig__               zone[8];
//     __pgmOptions__               pgm[4];
//     __doorOptions__              door[4];
//     __inputOptions__             inputs[4];
//     __systemOptions__            sysOpt;
// 	udp_setconfig				 udpset;
// 	BYTE						 resv[347];
// 	
// };

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040Dlg dialog

class CSetMCP040Dlg : public CDialog
{
// Construction
public:
	CSetMCP040Dlg(CWnd* pParent = NULL);   // standard constructor


	appconfig m_appConfig;
	mcp040_option_flag m_optionFlag;
	int m_configType;  // 1:config, 2: config_ex(lock), 3:config_ex(holiday), 4:siren

	long m_TerminalID;
	long m_ClientID;
	HWND hChildList[30];
	int  hChildNum;
	void RefreshControls();
	void SetColorButton();
	void SetConfig(appconfig config);
	void ChangeChildControlStatus(BOOL bStatus);
	void ChangeControlStatus(BOOL status);
    void SetSirenOption(CPtrList* pList, BYTE* pData);
	void GetSirenOption(CPtrList* pList, BYTE* pData, int nCount);
	void GetExpandOption(int scheduleIndex, Schedule_Config_Ex *sx);
	void SetExpandOption(Terminal_Config_Ex1 *tx1, Schedule_Config_Ex *sx);
	void GetAllLockConfig();

	BYTE m_cmdPara;
	BYTE m_cmdType;

// Dialog Data
	//{{AFX_DATA(CSetMCP040Dlg)
	enum { IDD = IDD_SET_MCP040 };
	CEdit	m_ctlmsg;
	CComboBox	m_cbTerminal;
	CString	m_strTerminal;
	//}}AFX_DATA
	
	CSetMCP040TabCtrl		m_tabCtrl;


	CString			m_msg;

	CColorButton	m_btnGet;
	CColorButton	m_btnSet;
// 	CColorButton	m_btnOtherSet;
	CColorButton	m_btnClose;

	Terminal_Config_Flag m_tcFlag;
	Terminal_Config_Flag_Ex1 m_tcFlagEx; 


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040Dlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040Dlg)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnBtClose();
	afx_msg void OnBtGet();
	afx_msg void OnBtSet();
	afx_msg void OnClickTab(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnSelchangeCbTerminal();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040DLG_H__9B208812_E57F_4350_9655_0A55E3182D89__INCLUDED_)

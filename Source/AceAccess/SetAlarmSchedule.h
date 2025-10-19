#if !defined(AFX_SETALARMSCHEDULE_H__6AAF44BD_C45C_4F80_B2EC_A9D5142C78EA__INCLUDED_)
#define AFX_SETALARMSCHEDULE_H__6AAF44BD_C45C_4F80_B2EC_A9D5142C78EA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetAlarmSchedule.h : header file
//
#include "ListTerminalAlarm.h"
#include "ListAlarmSchedule.h"


typedef struct pk_ini_keyinfo
{
	char AppName[64];
	char KeyName[64];
	char KeyValue[64];
	BYTE Reserved[64];
} PK_INI_KEYINFO;

typedef struct pk_sds_ibox_config
{
	long KeyInfoNum;
	BYTE Reserved[4];
	PK_INI_KEYINFO KeyInfo[32];
	
} PK_SDS_IBOX_CONFIG;


typedef struct sds_monitering_data
{
	BYTE IsChanged;
	BYTE udbState;
	BYTE extState;
	BYTE svrState;
	BYTE pcState;
	BYTE Reserved[23];
} SDS_MONITORING_DATA;

#define CMD_SDS_IBOX_INFO				0xDE
#define CMD_SDS_MONITORING				0xDD

/////////////////////////////////////////////////////////////////////////////
// CSetAlarmSchedule dialog

class CSetAlarmSchedule : public CDialog
{
// Construction
public:
	CSetAlarmSchedule(CWnd* pParent = NULL);   // standard constructor
	BOOL LoadAlarmSchedule();
	BOOL SaveAlarmSchedule();
	BOOL LoadTerminalList();
	BOOL SendAlarmSchedule();
	void SendIBoxConfigToIBox(PK_SDS_IBOX_CONFIG* pKeyInfo,long nTerminalID);

	PK_SDS_IBOX_CONFIG	m_iBoxConfig;
	short				m_ClientID;

// Dialog Data
	//{{AFX_DATA(CSetAlarmSchedule)
	enum { IDD = IDD_SET_IBOX_ALARM };
	CStatic	m_ctlMsg;
	CListlAlarmSchedule	m_lcSchedule;
	CListTerminalAlarm	m_lcIBox;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetAlarmSchedule)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetAlarmSchedule)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnBtApply();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETALARMSCHEDULE_H__6AAF44BD_C45C_4F80_B2EC_A9D5142C78EA__INCLUDED_)

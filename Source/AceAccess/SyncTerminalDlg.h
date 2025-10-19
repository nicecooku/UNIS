#if !defined(AFX_SYNCTERMINALDLG_H__2AA0A549_57CC_40E1_BB0C_E0E35FC16AC8__INCLUDED_)
#define AFX_SYNCTERMINALDLG_H__2AA0A549_57CC_40E1_BB0C_E0E35FC16AC8__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SyncTerminalDlg.h : header file
//
#include "ListCtrlView.h"
#include "ListCtrlEx.h"
#include "PreDef.h"

#include "../../Inc/UCBioAPI.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../../Inc/PeopleCountDefine.h"
/////////////////////////////////////////////////////////////////////////////
// CSyncTerminalDlg dialog

class CSyncTerminalDlg : public CDialog
{
// Construction
public:

	CImageList		m_ImageList;	// for terminal list
	int				m_nPingTestTid;
	
	enum
	{
		IDX_CHECK,		
		IDX_ID,
//		IDX_PING,
		IDX_NAME,
		IDX_STATUS,
		IDX_VERSION 
	};

	bool		fOccurErrorForFingerID;   // Finger ID Error 발생유무
	bool		fDisplayErrorForFingerID; // Finger ID Error 한번만 표시함
	CString				m_strFind;
	CString				m_strTitle;
	CListCtrlView*		m_pListView;	// Parameter IN
	int					m_SendType;		// 작업 종류(Command)
	int					m_procType;		// 작업 추가 정보(동일 Command에서 구분자)
	int					m_ClientID;		// Parameter IN
	int					m_TerminalID;	// Parameter IN
	BYTE				*m_pSynchData;	// 외부에서 생성 및 해제
	long				m_nSynchLen;

	int					m_ProcessCount;	// Parameter IN
	int					m_ProcessingCount;
	int					m_SkipCount;
	int					m_TerminalCheckedIndex;

	CColorButton		m_btnSend;
	CColorButton		m_btnClose;

	//사용자 동기화
	int					m_UserCheckedIndex;			//사용자 동기화

	//펌웨어 다운로드
	char				m_szFilePath[MAX_PATH+1]; // Parameter IN
	int					m_FileSize;
	int					m_ResizePacket;
	int					m_curBlockCnt;
	
	// UserFile Download
	FILE				*m_fp;
	long				m_nFileType;					// Parameter IN
	char				m_szFileName[SIZE_FILENAME+1];	// Parameter IN
	//Wiegand 설정

	//SmartCard Layout
	int					m_CardType;		// Parameter IN
	int					m_ReadType;		// Parameter IN
	int					m_SerialType;
	BYTE*				m_pCardData;
	long				m_CardDataLen;
	// AccessControl
	BYTE*				m_pTimezone;
	BYTE*				m_pHoliday;
	BYTE*				m_pAccessTime;
	BYTE*				m_pAccessGroup;

	// Working Time for People Count
	PK_PEOPLE_COUNT_PARAMETER m_PeopleCount;
	// GetLog
	long	m_LogCount;
	long	m_LogBase;
	long	m_LogType; // 0:미전송로그, 2:전체로그, 3:기간별로그
	Access_Date	m_accDate; // 기간 지정(StartDay-EndDay) * 기간별로그인 경우 유효

	// Option Setting
	PACKET_HEADER*		m_pHeader;
	BYTE*				m_pExtraData;

	TERMINAL_AUTHTYPE   m_AuthType; // 단말기가 지원하는 인증타입

	//Database
	char    d_Name[SIZE_NAME+1];		long	l_Name;
	char    d_Unique[SIZE_UNIQUEID+1];	long	l_Unique;
	//char	d_Office[SIZE_NAME+1];		long	l_Office;
	char	d_Post[SIZE_NAME+1];		long	l_Post;
	long	d_OptDateLimit;
	char	d_DateLimit[17];
	long	d_AuthValue;
	char	d_Password[9];
	long	d_Identify;
	long	d_VerifyLevel;
	char	d_AccessGroup[5];
	char	d_Notice[SIZE_NOTICE+1];
	long	d_IsWideChar;
	BYTE	d_Finger[SIZE_FINGER+1]; // 2011-02-14일 Buffer Size 변경(10000->15000) : 10지문시 10000바이트 넘음. 이재우
	BYTE    d_Face[SIZE_FACE];			long    l_Face;
	long	d_UserType;					long	l_UserType;
	char    d_Card[SIZE_CARDNUM+1];		long	l_Card;
	char	d_Code[SIZE_CODE4+1];		
	long	d_blacklist;
	long	d_exceptpassback;
	long	d_Partition;

	// CardLayout
	long	d_CardType;
	long	d_ReadType;
	long	d_SerialType;
	long	d_Sector;
	long	d_Block;
	long	d_Start;
	long	d_Length;
	long	d_KeyType;
	char	d_KeyValue[13];
	char	d_AIDCode[17];
	// Timezone
	char	d_Timezone[9];
	char	d_Holiday[SIZE_CODE4+1];
	char	d_Day[8][SIZE_CODE4+1];

	// Access Log
	char	d_Date[9];		long	l_Date;
	char	d_Time[7];		long	l_Time;
	long	d_UserID;		long	l_UserID;
	long	d_TerminalID;	long	l_TerminalID;
	long	d_MatchingType;	long	l_MatchingType;
	long	d_Mode;			long	l_Mode;
	long	d_Result;		long	l_Result;
	
	// Picture Data(Binary)
	BYTE	d_picture[SIZE_PICTURE_BUFF];		long l_picture;
	
	// People Count
	long	d_index;						long l_index;
	long	d_zone;							long l_zone;

	// Face
	long d_Face1toN;	long l_Face1toN;	
	// Duress Finger
	BYTE	d_DuressFinger[MAX_FINGER];		long l_DuressFinger;

	// Shift group
	long	m_nShiftCount;


public:
	void SendOrganizationData();
	void SendAccessShiftSchedule();
	void SendWorkingTime();
	CSyncTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	~CSyncTerminalDlg();
	void RefreshControls();
	void SetColorButton();
	void SendUserData();
	void SendFirmwareData();
	void SendUserFileData();
	void SendCardLayoutData();
	BYTE SendTimezoneData();
	BYTE SendHolidaysData();
	BYTE SendAccessTimeData();
	BYTE SendAccessGroupData();
	void SendWiegandFormat();
	void SendSetEmergency();
	void SendTerminalLockControl();
	void EndProcessUserDownload(); // 사용자 다운로드 종료(정상이든 비정상이든 무조건 처리함)

//	void ConvertDateLimit(BYTE* pszDate, BYTE* pTarget);
//	void ConvertTimeInfo(char* pszTime, BYTE* pTarget);
	void ConvertHoliday(char* pszDate, BYTE* pTarget);

	BOOL IsAdmin(long TerminalID, long UserID);
	int  MakeUserInfo(long UserID, long TerminalID, PK_USER_INFO* pUserInfo);
	int  MakeUserData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData);
	int  MakeFaceData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData);
	BYTE MakeCardLayoutData();
	BYTE GetTerminalAccessLogCount();
	BYTE GetTerminalAuditLogCount();
	BYTE GetTerminalAccessLogData();
	BYTE GetTerminalAuditLogData();
	BYTE SaveTerminalLogData(BYTE* pRcvBuf, long RcvLen);
	BYTE SendOptionData();
	BYTE SendSirenData();
	bool FindListItem(long baseIndex, bool fDirection);

// Dialog Data
	//{{AFX_DATA(CSyncTerminalDlg)
	enum { IDD = IDD_SYNC_TERMINAL };
	CButton	m_chkPeriod;
	CButton	m_chkLogType;
	CListCtrlView	m_lstTerminal;
	COleDateTime	m_period1;
	COleDateTime	m_period2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSyncTerminalDlg)
	public:
	virtual BOOL DestroyWindow();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSyncTerminalDlg)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSend();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtFind();
	afx_msg void OnSetfocusEditFind();
	afx_msg void OnChkLogtype();
	afx_msg void OnChkPeriod();
	afx_msg void OnBtRetry();
	virtual void OnOK();
	//}}AFX_MSG

	afx_msg LRESULT OnPingResult_SDS(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
private:
	BOOL MakeWorkingTime(long TerminalID);
	BOOL CheckValidUser(UINT UserID, TCHAR* pAccessGroup, UINT TerminalID);
	int	GetListItemWithID(long id, int col, CString &str);
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SYNCTERMINALDLG_H__2AA0A549_57CC_40E1_BB0C_E0E35FC16AC8__INCLUDED_)

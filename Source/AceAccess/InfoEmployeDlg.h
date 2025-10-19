#if !defined(AFX_INFOEMPLOYEDLG_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_INFOEMPLOYEDLG_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// InfoEmployeDlg.h : header file
//
#include "ListCtrlEx.h"
#include "ExternalControl_Paxton.h"

#include "DlgTabCtrl.h"
extern stPasswordConfig pc;

/////////////////////////////////////////////////////////////////////////////
// CInfoEmployeDlg dialog


class CInfoEmployeDlg : public CDialog
{
// Construction
public:

	enum
	{
		TABIDX_FP = 0,
		TABIDX_PW,
		TABIDX_CARD,
		TABIDX_FACE,
		TABIDX_MOBILEKEY,
		TABIDX_IRIS
	};

	CDialog *pTabDlg[8];

	char m_szOriginRemotePwd[129+1];
	bool m_bInitRemotePwd;
	bool CheckRemotePassword();
	CInfoEmployeDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshContent();
	void InitializeData();
	void RefreshData(long id);
	bool CheckValidInput(BYTE type);
	bool CheckAdminPassword();
	bool CheckAccessMeasure();
	void EnableAccessMeasure();
	void GetDataFromView();
	void SetDataToView();
	void EnableFP(BOOL bFlag);
	void EnablePW(BOOL bFlag);
	void EnableCard(BOOL bFlag);
	void EnableFace(BOOL bFlag);
#if 1	//인증수단 확장
	void EnableMobileKey(BOOL bFlag);
	BOOL CheckPWORCount();
#endif
	void DisplayPicture();
	BOOL CreateCardData();	
	bool RequestBlankID();
	long GetBlankID();
	long GetLastID(long* userTotalCount);
	bool OnBtRegist();
	bool OnBtModify();
	void EnableAdminRestrict();
	bool CheckNecessaryField();
	bool IsInputNecessityField(long index);
	
#ifdef  _EXT_CONTROLLER
	// 외부 컨트롤 연동
	bool InitExternalControl();
	bool ProcessUserRecordToExternalControl(long uid, long detpID);
#endif

// Dialog Data
	BYTE	procType;
	CPtrList	lstUseAG;
	CString	strOldAccessGroup;
	//{{AFX_DATA(CInfoEmployeDlg)
	enum { IDD = IDD_INFO_EMPLOYE };
	CDlgTabCtrl	m_tabCtrl;
	CDateTimeCtrl	m_ctlDate1;
	CStatic	m_ctlPicture;
	CString	m_id;
	CString	m_name;
	CString	m_phone;
	CString	m_remark;
	CString	m_authority;
	CString	m_meal;
	CString	m_money;
	CString	m_office;
	CString	m_post;
	CString	m_staff;
	CString	m_work;
	CString	m_unique;
	COleDateTime	m_date1;
	COleDateTime	m_date2;
	CString	m_pwd2;
	CString	m_pwd3;
	CString	m_address;
	CString	m_email;
	int		m_optdatelimit;
	CString	m_accessgroup;
	COleDateTime	m_regdate;
	CString		m_passbackstatus;
	CString	m_strNotice;
	BOOL	m_IsNotice;
	CString	m_strUserMsg;
	CString	m_strIndexNo;
	BOOL	m_IsLogonLocked;
	BOOL	m_exceptPassback;
	BOOL	m_chkPartition1;
	BOOL	m_chkPartition2;
	BOOL	m_chkPartition3;
	BOOL	m_chkPartition4;
	int		m_andor;
	BOOL	m_IsIris;
	BOOL	m_IsFpCard;
	BOOL	m_IsFace;
	BOOL	m_IsFp;
	BOOL	m_IsPw;
	BOOL	m_IsMobileKey;
	BOOL	m_IsCard;
	//}}AFX_DATA

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	long	d_type;							long l_type;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	long	d_optdatelimit;					long l_optdatelimit;
	char    d_datelimit[SIZE_PERIOD+1];		long l_datelimit;
	char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char    d_post[SIZE_POST_CODE+1];		long l_post;
	char    d_staff[SIZE_STAFF_CODE+1];		long l_staff;
	char	d_accessgroup[SIZE_CODE4+1];	long l_accessgroup;
	char    d_authority[SIZE_CODE4+1];		long l_authority;
	char    d_work[SIZE_CODE4+1];			long l_work;
	char    d_meal[SIZE_CODE4+1];			long l_meal;
	char    d_money[SIZE_CODE4+1];			long l_money;
	char    d_phone[SIZE_PHONE+1];			long l_phone;
	char    d_email[SIZE_EMAIL+1];			long l_email;
	char    d_address[SIZE_ADDRESS+1];		long l_address;	
	char	d_password[SIZE_PASSWORD+1];	long l_password;
//	char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
	long	d_identify;						long l_identify;
	long	d_verifylevel;					long l_verifylevel;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
	char	d_notice[SIZE_MESSAGE+1];		long l_notice;
	long	d_isnotice;						long l_isnotice;
	char	d_usermsg[SIZE_MESSAGE+1];		long l_usermsg;
	char	d_indexno[11];					long l_indexno;
	long	d_blacklist;					long l_blacklist;
#ifdef _CRYPTO
	char	d_remotepwd[129+1];				long l_remotepwd;
#else
	//char	d_remotepwd[SIZE_REMOTEPWD+1];	long l_remotepwd;
	char	d_remotepwd[64+1];				long l_remotepwd; // 암호화 적용을 위한
#endif

	long	d_logonlocked;					long l_logonlocked;
	long	d_exceptpassback;				long l_exceptpassback;
	long    d_Partition;					long l_Partition;

// 	// Finger Data(textFIR의 BIN Data)
// 	long	d_iswidechar;					long l_iswidechar;
// 	char	d_textfir[SIZE_FINGER+1];		long l_textfir;
 	BYTE	d_duressfinger[10];				long l_duressfinger;	//협박지문 설정 인덱스
	// Picture Data(Binary)
	BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture;
	
	//VoipData
	long	d_voipused;						long l_voipused;
	long	d_dooropen;						long l_dooropen;
	long	d_autoanswer;					long l_autoanswer;
	long	d_enablemeta1;					long l_enablemeta1;
	long	d_enablemeta2;					long l_enablemeta2;
	long	d_ringcount1;					long l_ringcount1;
	long	d_ringcount2;					long l_ringcount2;
	char	d_loginid1[20];					long l_loginid1;
	char	d_loginid2[20];					long l_loginid2;
	char	d_sipaddr1[36];					long l_sipaddr1;
	char	d_sipaddr2[36];					long l_sipaddr2;


	// Card Layout Data
	long d_cardsize;		long l_cardsize;
	long d_cardtype;		long l_cardtype;
	long d_readtype;		long l_readtype;
	long d_templatesize;	long l_templatesize;
	long d_templatecount;	long l_templatecount;
	long d_index;			long l_index;
	long d_sector;			long l_sector;
	long d_block;			long l_block;
	long d_start;			long l_start;
	long d_length;			long l_length;
	long d_keytype;			long l_keytype;
	BYTE d_keyvalue[20];	long l_keyvalue;

// 	// Face
 	long d_Face1toN;	long l_Face1toN;
// 	BYTE d_faceA[SIZE_FACE];				long l_faceA;
// 	FACE_DATA m_fd;


	char			*m_pRegPictureData;
	int				m_nRegPictureLen;
//	UCBioAPI_FIR_TEXTENCODE	m_curFIR; // 지문 데이타(String형)

	//Mobile Key
	long d_nowissue;									long l_nowissue;
	char d_mobilephone[SIZE_MOBILEPHONE + 1];			long l_mobilephone;
	char d_countrycode[SIZE_COUNTRYCODE + 1];			long l_countrycode;
	long d_mobile_keytype;								long l_mobile_keytype;
	char d_imkeyperiod[12*2 + 1];			long l_imkeyperiod;
	char d_tempimkeyperiod[12*2 + 1];		long l_tempimkeyperiod;
	byte d_uuid[SIZE_UUID];								long l_uuid;
	char d_keyno[18 + 1];								long l_keyno;

#if 1	//인증수단확장
	long d_AuthValue;				long l_AuthValue;
	long m_nAuthTypeSelectCount;
#endif


#ifdef _EXT_CONTROLLER
	// 외부 컨트롤
	CExternalControl_Paxton paxton;  // PAXTON사 컨트롤
	long m_paxtonUserCount;
#endif

//	CXPGroupBox		m_frFp;
//	CXPGroupBox		m_frEmploye;
//	CXPGroupBox		m_frMethod;
//	CXPGroupBox		m_frPw;
//	CXPGroupBox		m_frPicture;
//	CXPGroupBox		m_frCard;
	FCObjImage		m_img ;

	CColorButton m_btnClose;
	CColorButton m_btnProcess;
	CColorButton m_btnFpinput;
	CColorButton m_btnFpDel;
	CColorButton m_btnAdmin;
	CColorButton m_btnRec;
	CColorButton m_btnPlay;
	CColorButton m_btnRegPicture;
	CColorButton m_btnDelPicture;
	CColorButton m_btnCardRead;
	CColorButton m_btnCardInsert;
	CColorButton m_btnCardDelete;
	CColorButton m_btnGetRetired;
   CColorButton m_btnCapture;
	
//	BOOL m_ChangedFinger;
//	BOOL m_ChangedRFID;
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CInfoEmployeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CInfoEmployeDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();	
	afx_msg void OnPaint();	
	afx_msg void OnBtRegPicture();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDelPicture();
	afx_msg void OnSelchangeCbAuthority();
	afx_msg void OnSelchangeCbOptDateLimit();	
	afx_msg void OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnChangeEdId();
	afx_msg void OnDestroy();
	afx_msg void OnBtProcess();
	afx_msg void OnBtModifystatus();
	afx_msg void OnSelchangeCbRegistlevel();
	afx_msg void OnBtCapture();
	afx_msg void OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtBlacklist();
	afx_msg void OnBtInitRmpw();
	afx_msg void OnDeltaposSpinRingcount1(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDeltaposSpinRingcount2(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtnVoip();	
	afx_msg void OnBtFaceInput();
	afx_msg void OnBtFaceAdd();
	afx_msg void OnBtFaceDelete();
	afx_msg void OnBtnDuress();
	afx_msg void OnBtAdminRestrict();
	afx_msg void OnRdOnce();
	afx_msg void OnRdPeriod();
	afx_msg void OnChPw();
	afx_msg void OnChFp();
	afx_msg void OnChFace();
	afx_msg void OnChCard();
	afx_msg void OnChFpcard();
	afx_msg void OnChIris();
	afx_msg void OnChMobilekey();
	//}}AFX_MSG
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_INFOEMPLOYEDLG_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)

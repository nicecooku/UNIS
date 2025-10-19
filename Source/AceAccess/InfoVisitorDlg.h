#if !defined(AFX_INFOVISITORDLG_H__428DF6A7_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_INFOVISITORDLG_H__428DF6A7_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// InfoVisitorDlg.h : header file
//
#include "ListCtrlEx.h"


/////////////////////////////////////////////////////////////////////////////
// CInfoVisitorDlg dialog
class CInfoVisitorDlg : public CDialog
{
// Construction
public:
	BOOL CheckPWORCount();
	bool CheckAdminPassword();
	CInfoVisitorDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshContent();
	void InitializeData();
	void RefreshData(long id);
	void SetDataToView();
	void GetDataFromView();
	bool CheckValidInput(BYTE type);
	bool CheckAccessMeasure();
	void EnableAccessMeasure();
	void EnableFP(BOOL bFlag);
	void EnablePW(BOOL bFlag);
	void EnableCard(BOOL bFlag);
	void EnableMobileKey(BOOL bFlag);
	void DisplayPicture();
	BOOL CreateCardData();
	bool CheckDuplicateCardNumber();
	bool RequestBlankID();
	long GetBlankID();
	bool OnBtRegist();
	bool OnBtModify();

	bool CheckNecessaryField();
	bool IsInputNecessityField(long index);

// Dialog Data
	BYTE	procType;
	CString	strOldAccessGroup;
	//{{AFX_DATA(CInfoVisitorDlg)
	enum { IDD = IDD_INFO_VISITOR };
	CDateTimeCtrl	m_dtcEnd;
	CDateTimeCtrl	m_dtcStart;
	CDateTimeCtrl	m_ctlDate1;
	CListCtrlEx	m_lcCardNum;
	CStatic	m_ctlPicture;
	CString	m_id;
	CString	m_name;
	CString	m_phone;
	CString	m_remark;
	CString	m_address;
	int		m_fpname;
	CString	m_CardNum;
	CString	m_unique;
	CString	m_pwd0;
	CString	m_pwd1;
	COleDateTime	m_date1;
	COleDateTime	m_date2;
	CString	m_company;
	CString	m_email;
	CString	m_info;
	BOOL	m_identify;
	CString	m_registLevel;
	CString	m_verifyLevel;
	CString	m_office;
	CString	m_post;
	CString	m_goal;
	CString	m_target;
	COleDateTime	m_regdate;
	CString	m_accessgroup;
	CString	m_passbackstatus;
	BOOL	m_Face1toN;	
	int		m_andor;
	BOOL	m_IsCard;
	BOOL	m_IsFp;
	BOOL	m_IsPw;
	BOOL	m_IsFpCard;
// 	CTime	m_dtStart;
// 	CTime	m_dtEnd;
// 	CString	m_countrycode;
// 	CString	m_mobilephone;
	BOOL	m_IsMobileKey;
	//}}AFX_DATA

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_type;							long l_type;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	char    d_lastdate[SIZE_DATEONLY+1];	long l_lastdate;
	long	d_optdatelimit;					long l_optdatelimit;
	char    d_datelimit[SIZE_PERIOD+1];		long l_datelimit;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	char	d_company[SIZE_COMPANY+1];		long l_company;
	char	d_info[SIZE_INFO+1];			long l_info;
	char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char    d_post[SIZE_POST_CODE+1];		long l_post;
	char    d_target[SIZE_TARGET+1];		long l_target;
	char	d_goal[SIZE_GOAL+1];			long l_goal;
	char    d_phone[SIZE_PHONE+1];			long l_phone;
	char    d_email[SIZE_EMAIL+1];			long l_email;
	char    d_address[SIZE_ADDRESS+1];		long l_address;
	char	d_accessgroup[SIZE_CODE4+1];	long l_accessgroup;
	long    d_authvalue;					long l_authvalue;
	char	d_password[SIZE_PASSWORD+1];	long l_password;
	char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
	long	d_identify;						long l_identify;
	long	d_verifylevel;					long l_verifylevel;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
	long	d_blacklist;					long l_blacklist;
	long	d_exceptpassback;				long l_exceptpassback;

// 	//Mobile Key
// 	char d_mobilephone[SIZE_MOBILEPHONE + 1];			long l_mobilephone;
// 	char d_countrycode[SIZE_COUNTRYCODE + 1];			long l_countrycode;
// 	long d_mobile_keytype;				long l_mobile_keytype;
// 	char d_startdate[SIZE_DATEONLY + 1];			long l_startdate;
// 	char d_enddate[SIZE_DATEONLY + 1];				long l_enddate;

	// Finger Data
	long	d_iswidechar;					long l_iswidechar;
	BYTE	d_textfir[SIZE_FINGER+1];		long l_textfir;
	// Picture Binary Data
	BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture;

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

	// Face
	long d_Face1toN;	long l_Face1toN;

	char *			m_pRegPictureData;
	int				m_nRegPictureLen;
	UCBioAPI_FIR_TEXTENCODE	m_curFIR; // 현재 지문 데이타(String형)

	long m_nAuthTypeSelectCount;

//	CXPGroupBox		m_frFp;
//	CXPGroupBox		m_frVisitor;
//	CXPGroupBox		m_frMethod;
//	CXPGroupBox		m_frPw;
//	CXPGroupBox		m_frCard;
//	CXPGroupBox		m_frPicture;
	FCObjImage		m_img ;

	CColorButton m_btnFinish;
	CColorButton m_btnClose;
	CColorButton m_btnProcess;
	CColorButton m_btnFpinput;
	CColorButton m_btnFpDel;
	CColorButton m_btnVisit;
	CColorButton m_btnRec;
	CColorButton m_btnPlay;
	CColorButton m_btnRegPicture;
	CColorButton m_btnDelPicture;
	CColorButton m_btnCardRead;
	CColorButton m_btnCardInsert;
	CColorButton m_btnCardDelete;

	BOOL m_ChangedFinger;
	BOOL m_ChangedRFID;
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CInfoVisitorDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CInfoVisitorDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtFpinput();
	afx_msg void OnBtCardRead();
	afx_msg void OnPaint();
	afx_msg void OnBtGetvisited();
	afx_msg void OnSelchangeCbAccessType();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtRegPicture();
	afx_msg void OnBtDelPicture();
	afx_msg void OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtCardInsert();
	afx_msg void OnBtCardDelete();
	afx_msg void OnBtFinish();
	afx_msg void OnDestroy();
	afx_msg void OnBtProcess();
	afx_msg void OnBtModifystatus();
	afx_msg void OnSelchangeCbRegistlevel();
	afx_msg void OnChIdentify();
	afx_msg void OnBtCapture();
	afx_msg void OnDatetimechangeDtDate2(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtBlacklist();
	afx_msg void OnBtFpDelete();
	afx_msg void OnChCard();
	afx_msg void OnChFp();
	afx_msg void OnChFpcard();
	afx_msg void OnChPw();
	afx_msg void OnChMobilekey();
	//}}AFX_MSG
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_INFOVISITORDLG_H__428DF6A7_C972_11D3_B970_00105A6CDAC0__INCLUDED_)

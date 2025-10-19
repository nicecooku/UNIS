#if !defined(AFX_INFOEMPLOYEDLG_SHOPRITE_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_INFOEMPLOYEDLG_SHOPRITE_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// InfoEmployeDlg_Shoprite.h : header file
//
#include "ListCtrlEx.h"

extern stPasswordConfig pc;

typedef struct FpImage_Info
{
	long	imgLen;		// 이미지 길이(0:없음, 통상 209152, 1개 이미지=104576(304*344)
	long	imgW, imgH; // Image Lenth = imgW * imgH
	BYTE	*pImage;
}FPIMAGE_INFO;

/////////////////////////////////////////////////////////////////////////////
// CInfoEmployeDlg_Shoprite dialog
class CInfoEmployeDlg_Shoprite : public CDialog
{
// Construction
public:
	char m_szOriginRemotePwd[SIZE_REMOTEPWD+1];
	bool m_bInitRemotePwd;
	bool CheckRemotePassword();
	CInfoEmployeDlg_Shoprite(CWnd* pParent = NULL);   // standard constructor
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
	void DisplayPicture();
	BOOL CreateCardData();
	bool CheckDuplicateCardNumber();
	long GetBlankID();
	bool OnBtRegist();
	bool OnBtModify();
// Dialog Data
	BYTE	procType;
	//{{AFX_DATA(CInfoEmployeDlg_Shoprite)
	enum { IDD = IDD_INFO_EMPLOYE_SHOPRITE };
	CListCtrlEx	m_lcCardNum;
	CStatic	m_ctlPicture;
	CString	m_id;
	CString	m_name;
	CString	m_phone;
	CString	m_remark;
	BOOL	m_identify;
	CString	m_CardNum;
	CString	m_authority;
	CString	m_meal;
	CString	m_money;
	CString	m_office;
	CString	m_post;
	CString	m_staff;
	CString	m_work;
	CString	m_unique;
	CString m_verifyLevel;
	CString m_registLevel;
	COleDateTime	m_date1;
	COleDateTime	m_date2;
	CString	m_pwd0;
	CString	m_pwd1;
	CString	m_pwd2;
	CString	m_pwd3;
	int		m_accesstype;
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
	BOOL	m_userHost;
	BOOL	m_userOverride;
	BOOL	m_userAccess;
	CString	m_userStatus;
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
	long    d_accesstype;					long l_accesstype;
	char	d_password[SIZE_PASSWORD+1];	long l_password;
	char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
	long	d_identify;						long l_identify;
	long	d_verifylevel;					long l_verifylevel;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
	char	d_notice[SIZE_MESSAGE+1];		long l_notice;
	long	d_isnotice;						long l_isnotice;
	char	d_usermsg[SIZE_MESSAGE+1];		long l_usermsg;
	char	d_indexno[11];					long l_indexno;
	long	d_blacklist;					long l_blacklist;
	//char	d_remotepwd[SIZE_REMOTEPWD+1];	long l_remotepwd;
	char	d_remotepwd[64+1];	long l_remotepwd; // 암호화 적용
	long	d_logonlocked;					long l_logonlocked;
	
	long	d_userStatus;					long l_userStatus;
	long	d_userAccess;					long l_userAccess;
	long	d_userHost;						long l_userHost;
	long	d_userOverride;					long l_userOverride;


	// Finger Data(textFIR의 BIN Data)
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER+1];		long l_textfir;
	// Picture Data(Binary)
	BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture;

	// 지문 이미지 데이타
	long	nImgCount;	// 입력 지문 이미지 갯수
	FPIMAGE_INFO	fpImage[10]; // 10지(우엄지:0, 좌약지:9)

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

	char			*m_pRegPictureData;
	int				m_nRegPictureLen;
	UCBioAPI_FIR_TEXTENCODE	m_curFIR; // 지문 데이타(String형)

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
	
	BOOL m_ChangedFinger;
	BOOL m_ChangedRFID;
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CInfoEmployeDlg_Shoprite)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CInfoEmployeDlg_Shoprite)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtFpinput();
	afx_msg void OnBtFpDelete();
	afx_msg void OnPaint();
	afx_msg void OnSelchangeCbAccessType();
	afx_msg void OnBtRegPicture();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDelPicture();
	afx_msg void OnSelchangeCbAuthority();
	afx_msg void OnSelchangeCbOptDateLimit();
	afx_msg void OnBtCardRead();
	afx_msg void OnBtCardInsert();
	afx_msg void OnBtCardDelete();
	afx_msg void OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnChangeEdId();
	afx_msg void OnDestroy();
	afx_msg void OnBtProcess();
	afx_msg void OnBtModifystatus();
	afx_msg void OnSelchangeCbRegistlevel();
	afx_msg void OnChIdentify();
	afx_msg void OnBtCapture();
	afx_msg void OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtBlacklist();
	afx_msg void OnBtInitRmpw();
   //}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.
#endif // !defined(AFX_INFOEMPLOYEDLG_SHOPRITE_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)


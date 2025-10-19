#if !defined(AFX_INFOBLACKLISTDLG_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_INFOBLACKLISTDLG_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// InfoBlacklistDlg.h : header file
//
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CInfoBlacklistDlg dialog
class CInfoBlacklistDlg : public CDialog
{
// Construction
public:
	CInfoBlacklistDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshContent();
	void InitializeData();
	void RefreshData(long id);
	void GetDataFromView();
	void SetDataToView();
	long GetBlankID();
// Dialog Data
	BYTE	procType;
	CString	strOldAccessGroup;
	//{{AFX_DATA(CInfoBlacklistDlg)
	enum { IDD = IDD_INFO_BLACKLIST };
	CColorButton	m_btRelease;
	CColorButton	m_btClose;
	CString	m_id;
	CString	m_name;
	CString	m_unique;
	COleDateTime	m_regdate;
	CString	m_strIndexNo;
	CString	m_class;
	CString m_accessgroup;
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

	// Finger Data(textFIR의 BIN Data)
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			long l_textfir;
	// Picture Data(Binary)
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
	//{{AFX_VIRTUAL(CInfoBlacklistDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CInfoBlacklistDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtFpinput();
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
	afx_msg void OnDestroy();
	afx_msg void OnBtProcess();
	afx_msg void OnBtModifystatus();
	afx_msg void OnSelchangeCbRegistlevel();
	afx_msg void OnChIdentify();
	afx_msg void OnBtCapture();
	afx_msg void OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtChangeBlacklist();
	afx_msg void OnBtRelease();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_INFOBLACKLISTDLG_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)

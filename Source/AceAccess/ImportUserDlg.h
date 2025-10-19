#if !defined(AFX_IMPORTUSERDLG_H__369C738D_0482_4840_B29F_2F332CFE290A__INCLUDED_)
#define AFX_IMPORTUSERDLG_H__369C738D_0482_4840_B29F_2F332CFE290A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ImportUserDlg.h : header file
//
#include "ListCtrlView.h"
#include <map>
/////////////////////////////////////////////////////////////////////////////
// CImportUserDlg dialog

class CImportUserDlg : public CDialog
{
// Construction
public:
	BOOL bThreadRun;
	void AddUserData();
	void LoadUserData();
	void InitData(void);
	CImportUserDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714
	
	std::map<int, char*> m_mapFieldName;
	CString m_strPath;

//	CXPGroupBox		m_frm1;
//	CXPGroupBox		m_frm2;
	
	CColorButton m_btn1;
	CColorButton m_btn2;
	CColorButton m_btn3;

	enum {
		TNU_CHECK = 0,
		TNU_USERID,
		TNU_NAME,
		TNU_UNIQUEID,
		TNU_BRANCH,
		TNU_DEPARTMENT,
		TNU_TITLE,
		TNU_AUTHORITY,
		TNU_ACCESSGROUP,
		TNU_CODE_TA,
		TNU_CODE_MEAL,
		TNU_CODE_PAYROLL,
		TNU_AUTH_TYPE,
		TNU_EXCEPTPASSBACK,
		TNU_IDENTIFY,
		TNU_AUTH_PWD,
		TNU_CARD,
		TNU_FP,
		TNU_LOGON_PWD,
		TNU_FACEIDENTIFY,
		TNU_AUTH_FACE,
	};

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
	long	d_faceidentify;					long l_faceidentify;
	long	d_authvalue;					long l_authvalue;
	char	d_password[SIZE_PASSWORD+1];	long l_password;
	long	d_identify;						long l_identify;
	long	d_verifylevel;					long l_verifylevel;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
	char	d_notice[SIZE_MESSAGE+1];		long l_notice;
	long	d_isnotice;						long l_isnotice;
#if _CRYPTO
	char	d_logonPwd[129+1];	long l_logonPwd;
#else	
	//char	d_logonPwd[SIZE_REMOTEPWD+1];	long l_logonPwd;
	char	d_logonPwd[64+1];	long l_logonPwd; // 암호활ㄹ 위한
#endif
	long    d_exceptpassback;					long l_exceptpassback;
	// Finger Data(textFIR의 BIN Data)
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER+1];		long l_textfir;
	// Picture Data(Binary)
	BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture;
	
	CString	strCardNum[MAX_REG_CARD];

// Dialog Data
	//{{AFX_DATA(CImportUserDlg)
	enum { IDD = IDD_IMPORT_USER };
	CListCtrlView	m_list;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CImportUserDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CImportUserDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtGet();
	afx_msg void OnCancel();
	afx_msg void OnBtSaveUser();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSetFormat();
	afx_msg void OnClose();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
private:
	void ResetColumn(void);
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_IMPORTUSERDLG_H__369C738D_0482_4840_B29F_2F332CFE290A__INCLUDED_)

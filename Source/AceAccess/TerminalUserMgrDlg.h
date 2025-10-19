#if !defined(AFX_TERMINALUSERMGRDLG_H__A32D1D5E_FDCA_49AA_842E_08D426EE758D__INCLUDED_)
#define AFX_TERMINALUSERMGRDLG_H__A32D1D5E_FDCA_49AA_842E_08D426EE758D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// TerminalUserMgrDlg.h : header file
//
#include "ListCtrlView.h"
#include "ListCtrlEx.h"
#include "../../Inc/UCBioAPI.h"
#include "PreDef.h"

/////////////////////////////////////////////////////////////////////////////
// CTerminalUserMgrDlg dialog

class CTerminalUserMgrDlg : public CDialog
{
// Construction
public:
	void SetVoipInfo(long uid);
	int GetCheckItemCount();
	void RefreshControls();	//by_sohn_20080714
	void EnableButton(BOOL bVal);
	CTerminalUserMgrDlg(CWnd* pParent = NULL);   // standard constructor
	int	 MakeDownloadExtraData(BYTE *data, int gId, int uId, BYTE adminFlag);
	void CheckDifferentUser();
	void InitRecordData();
	bool SetItemFromAbleCombo();
	void SetColorButton();
	void GetNextUserData();
	void GetNextDeleteUserData();
	BYTE AddUserInfo();
	BYTE AddEmployeInfo();
	BYTE AddCardInfo();
	BYTE AddFingerInfo();
	BYTE AddFaceInfo();
	BOOL ProcessExtraData(BYTE* pExtraData, int ExtraDataLen);
	BOOL ProcessFaceData(BYTE* FaceData, int FaceLen);
	int GetAuthType(USER_PROPERTY UserProperty);
	void GetAuthTypeString(int AuthType, char * pszAuthType);
// Dialog Data
	//{{AFX_DATA(CTerminalUserMgrDlg)
	enum { IDD = IDD_TERMINAL_USER_MGR };
	CListCtrlView	m_lstUser;
	CEdit	m_ctlMsg;
	CComboBox	m_cbTerminal;
	CString		m_strTerminal;
	CString	m_strCount;
	//}}AFX_DATA
	int					m_ClientID;		// Parameter IN
	long	m_TerminalID;
	long	m_UserID;
	char	m_UserName[17];
	BYTE	m_AdminFlag;
	int		m_SelectItem;
	int		m_upcount, m_upbase;
	BYTE	m_CmdFlag;
	BOOL	m_autosend;
	int     m_autocnt;
	CString m_msg;
	int		m_UserCheckedIndex;
	PK_USER_INFO	m_UserInfo;
	BOOL	m_IsUpdate;

	char	m_szCardNumber[12][SIZE_CARDNUM+1];
	int		m_nCardCount;
	int		m_nFPCount;
	int		m_UserCount;
	int		m_nFaceCount;

	long	d_id;							long l_id;
	char	d_name[128+1];			long l_name;
	char    d_unique[128+1];		long l_unique;
	long	d_type;							long l_type;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	long	d_optdatelimit;					long l_optdatelimit;
	char    d_datelimit[SIZE_PERIOD+1];		long l_datelimit;
	char    d_office[SIZE_OFFICE_CODE+1];			long l_office;
	char    d_post[SIZE_POST_CODE+1];			long l_post;
	char    d_staff[SIZE_STAFF_CODE+1];			long l_staff;
	char	d_accessgroup[SIZE_CODE4+1];	long l_accessgroup;
	char    d_authority[SIZE_CODE4+1];		long l_authority;
	char    d_work[SIZE_CODE4+1];			long l_work;
	char    d_meal[SIZE_CODE4+1];			long l_meal;
	char    d_money[SIZE_CODE4+1];			long l_money;
	char    d_phone[SIZE_PHONE+1];			long l_phone;
	char    d_email[SIZE_EMAIL+1];			long l_email;
	char    d_address[SIZE_ADDRESS+1];		long l_address;
	long	d_authvalue;					long l_authvalue;
	char	d_password[SIZE_PASSWORD+1];	long l_password;
	char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
	long	d_identify;						long l_identify;
	long	d_verifylevel;					long l_verifylevel;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
	char	d_notice[SIZE_MESSAGE+1];		long l_notice;
	long	d_isnotice;						long l_isnotice;

	// Finger Data(textFIR의 BIN Data)
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			long l_textfir;
	// Picture Data(Binary)
	BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture;

	long	d_voipused;						long l_voipused;
	long	d_dooropen;						long l_dooropen;
	long	d_autoanswer;					long l_autoanswer;
	long	d_enablemeta[2];				long l_enablemeta[2];	
	long	d_ringcount[2];					long l_ringcount[2];	
	char	d_loginid[2][20];				long l_loginid[2];	
	char	d_sipaddr[2][36];				long l_sipaddr[2];	
	char	d_postname[SIZE_NAME];			long l_postname;
	BYTE    d_face[80000];	long l_face; // 현재 4026 bytes * 10 (1개당 4026 bytes 이며 최대 10개)
	long    d_Partition;					long l_Partition; // ACU 파티션 접근 정보
	// Face
	long d_Face1toN;	long l_Face1toN;

	BYTE	d_DuressFinger[MAX_FINGER];		long l_DuressFinger;

 	//Mobile Key	
	char	d_countrycode[SIZE_COUNTRYCODE + 1];			long l_countrycode;	
	char	d_mobilephone[SIZE_MOBILEPHONE + 1];			long l_mobilephone;
	long    d_issuecount;									long l_issuecount;
 	byte	d_uuid[SIZE_UUID];								long l_uuid;
	long	d_keytype;										long l_keytype;
	//~MobileKey

	
//	CXPGroupBox		m_frmUser;

	CColorButton	m_btnClose;
	CColorButton	m_btnSelDel;
	CColorButton	m_btnView;
	CColorButton	m_btnUpload;
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CTerminalUserMgrDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CTerminalUserMgrDlg)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnBtDeleteUser();
	afx_msg void OnBtTerminalUserUpload();
	afx_msg void OnDestroy();
	afx_msg void OnBtClose();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnBtReadFromTerminal();
	afx_msg void OnBtAutosend();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbGate();
	afx_msg void OnBtDeleteAll();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_TERMINALUSERMGRDLG_H__A32D1D5E_FDCA_49AA_842E_08D426EE758D__INCLUDED_)

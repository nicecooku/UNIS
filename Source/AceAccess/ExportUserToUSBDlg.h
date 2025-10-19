#if !defined(AFX_EXPORTUSERTOUSBDLG_H__D54EEB13_30AD_4CAB_97E9_D9B71B05AD49__INCLUDED_)
#define AFX_EXPORTUSERTOUSBDLG_H__D54EEB13_30AD_4CAB_97E9_D9B71B05AD49__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ExportUserToUSBDlg.h : header file
//
#include "ListCtrlEx.h"
#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CExportUserToUSBDlg dialog

class CExportUserToUSBDlg : public CDialog
{
// Construction
public:
	CExportUserToUSBDlg(CWnd* pParent = NULL);   // standard constructor
	int MakeUserInfo(long UserID, long TerminalID, PK_USER_INFO* pUserInfo);
	int MakeUserData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData);
	int MakeFaceData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData);
	BOOL SaveUserData(char* szPath, BYTE* pBuffer, int len);

	CListCtrlView*	m_pList;
	int				m_nSelRecord;

	enum
	{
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
			TNU_IDENTIFY,
			TNU_AUTH_PWD,
			TNU_AUTH_CARD,
			TNU_AUTH_FPDATA,
			TNU_LOGON_PWD,			
	};
	
	enum
	{
			TNV_CHECK = 0,
			TNV_USERID,
			TNV_NAME,
			TNV_SOCIALID,
			TNV_ACCESSGROUP,
			TNV_VISITOR_COMPANY,
			TNV_VISITOR_INFO,
			TNV_VISIT_BRANCH,
			TNV_VISIT_DEPARTMENT,
			TNV_VISIT_PERSON,
			TNV_VISIT_PURPOSE,
			TNV_AUTH_TYPE,
			TNV_IDENTIFY,
			TNV_AUTH_PWD,
			TNV_AUTH_CARD,
			TNV_AUTH_FPDATA,
			TNV_LOGON_PWD,			
	};

	char    d_Name[SIZE_NAME+1];		long	l_Name;
	char    d_Unique[SIZE_UNIQUEID+1];	long	l_Unique;
	//char	d_Office[SIZE_NAME+1];		long	l_Office;
	char	d_Post[SIZE_NAME+1];		long	l_Post;
	long	d_OptDateLimit;
	char	d_DateLimit[17];
	long	d_AccessType;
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
	// Face
	long d_Face1toN;	long l_Face1toN;	
	// Duress Finger
	BYTE	d_DuressFinger[MAX_FINGER];		long l_DuressFinger;
	// Picture Data(Binary)
	BYTE	d_picture[SIZE_PICTURE_BUFF];		long l_picture;

// Dialog Data
	//{{AFX_DATA(CExportUserToUSBDlg)
	enum { IDD = IDD_EXPORT_USER_TOUSB };
	CListCtrlView	m_lcAdmin;
	CProgressCtrl	m_ProgressBar;
	CComboBox	m_cbDrive;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CExportUserToUSBDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CExportUserToUSBDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSave();
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EXPORTUSERTOUSBDLG_H__D54EEB13_30AD_4CAB_97E9_D9B71B05AD49__INCLUDED_)

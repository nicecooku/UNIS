#if !defined(AFX_DATAQUERYDLG_H__786C4D33_8559_4701_B589_4847CC48C10C__INCLUDED_)
#define AFX_DATAQUERYDLG_H__786C4D33_8559_4701_B589_4847CC48C10C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DataQueryDlg.h : header file
//
#include "ListCtrlEx.h"
#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CDataQueryDlg dialog

class CDataQueryDlg : public CDialog
{
// Construction
public:	
	void UserLoadData();
	BOOL bThreadRun;
	void ControlEnable(BOOL bEnable);
	void InitializeCbCode();
	void InitializeCbDetail(void);
	void MakeSearchCondition_User(CString& strQuery);
	void MakeSearchCondition_Visitor(CString& strQuery);

	CDataQueryDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ResetColumn();
	void PrintExcelFile(CString strFilePath);
	void PrintCSVFile(CString strFilePath);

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
		TNU_EXCEPTPASSBACK,
		TNU_IDENTIFY,
		TNU_AUTH_PWD,
		TNU_AUTH_CARD,
		TNU_AUTH_FPDATA,
		TNU_LOGON_PWD,	
		TNU_FACE_IDENTIFY,
		TNU_AUTH_FACE,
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
	
	HWND				m_hWait;
	CStringArray		m_strColArray;
	CStringArray		m_strAuthArray;
	
	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	long	d_optdatelimit;					long l_optdatelimit;
	char    d_datelimit[SIZE_PERIOD+1];		long l_datelimit;
	char    d_access[SIZE_CODE4+1];			long l_access;
	char    d_office[SIZE_OFFICE_CODE+1];			long l_office;
	char    d_post[SIZE_POST_CODE+1];			long l_post;
	char    d_staff[SIZE_STAFF_CODE+1];			long l_staff;
	char	d_authority[SIZE_CODE4+1];		long l_authority;
	char    d_work[SIZE_CODE4+1];			long l_work;
	char    d_meal[SIZE_CODE4+1];			long l_meal;
	char    d_money[SIZE_CODE4+1];			long l_money;	

	long	d_authvalue;					long l_authvalue;
	long    d_faceidentify;					long l_faceidentify;
	long	d_identify;						long l_identify;
	long	d_exceptpassback;				long l_exceptpassback;
	// Visitor
	char	d_company[SIZE_COMPANY+1];		long l_company;
	char	d_info[SIZE_INFO+1];			long l_info;
	char    d_target[SIZE_TARGET+1];		long l_target;
	char	d_goal[SIZE_GOAL+1];			long l_goal;
// Dialog Data
	//{{AFX_DATA(CDataQueryDlg)
	enum { IDD = IDD_DATA_QUERY };
	CStatic	m_ctrlStatus;
	CComboBox	m_cbCode;
	CComboBox	m_cbDetail;
	CListCtrlView	m_lcList;
	CComboBox	m_cbTarget;
	CString	m_status;
	BOOL	m_IsAllType;
	BOOL	m_IsCard;
	BOOL	m_IsFace;
	BOOL	m_IsFp;
	BOOL	m_IsFpCard;
	BOOL	m_IsMobileKey;
	BOOL	m_IsPw;
	int		m_andor;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDataQueryDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDataQueryDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnSelchangeCbTarget();
	afx_msg void OnSelchangeCbDetail();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtFilesave();
	afx_msg void OnBtClose();
	afx_msg void OnBtSend();
	afx_msg void OnBtDelete();
	afx_msg void OnDestroy();
	afx_msg void OnBtExportToUSB();
	afx_msg void OnChAlltype();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DATAQUERYDLG_H__786C4D33_8559_4701_B589_4847CC48C10C__INCLUDED_)

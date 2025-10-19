#if !defined(AFX_EXTERNALCONTROLTAB_USERSYNC_H__E6A82D98_4E5B_4FF5_BEA7_15048523AAB0__INCLUDED_)
#define AFX_EXTERNALCONTROLTAB_USERSYNC_H__E6A82D98_4E5B_4FF5_BEA7_15048523AAB0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ExternalControlTab_UserSync.h : header file
//

#include "ExternalControl_Paxton.h"
//#include "ListCtrlEx.h"
#include "ListCtrlView.h"

// struct SyncUserInfo 
// {
//     long UserId;
//     CString AccessLevelName;
//     long AccessLevelId;
//     CString ActivationDate;
//     long Active;
//     long AlarmUser;
//     long AntiPassbackUser;
//     CString DepartmentName;
//     long DepartmentId;
//     CString DisplayName;
//     CString expiryDate;
//     CString Extension;
//     CString Fax;
//     CString FirstName;
//     long Global;
//     CString LastAccessTime;
//     CString LastArea;
//     long LastAreaId;
//     CString LastUpdated;
//     CString MiddleName;
//     CString Picture;
//     CString PIN;
//     CString Surname;
//     CString Telephone;
//     CString CardNo;
//     long Batch;
// };

struct SyncUserInfo
{
    long UserId;
    char AccessLevelName[SIZE_NAME+1];
    long AccessLevelId;
    char ActivationDate[19+1];
    long Active;
    long AlarmUser;
    long AntiPassbackUser;
    char DepartmentName[SIZE_POST_CODE+1];
    long DepartmentId;
    char DisplayName[SIZE_NAME+1];
    char expiryDate;
    char Extension[SIZE_NOTICE];
    char Fax[SIZE_PHONE+1];
    char FirstName[SIZE_NAME+1];
    long Global;
    char LastAccessTime[19+1];
    char LastArea[MAX_CODE_SIZE+1];
    long LastAreaId;
    char LastUpdated[19+1];
    char MiddleName[SIZE_NAME+1];
    char Picture[SIZE_PICTURE+1];
    char PIN[MAX_CODE_SIZE+1];
    char Surname[SIZE_NAME+1];
    char Telephone[SIZE_PHONE+1];
    char CardNo[SIZE_CARDNUM+1];
    long Batch;
};

enum {
	NONE = 0,
	PAXTON
};

/////////////////////////////////////////////////////////////////////////////
// CExternalControlTab_SyncUser dialog

class CExternalControlTab_SyncUser : public CDialog
{
// Construction
public:
	CExternalControlTab_SyncUser(CWnd* pParent = NULL);   // standard constructor
	~CExternalControlTab_SyncUser();

	CUDBClient	m_udb2;
	CExternalControl_Paxton paxton;
	HWND				m_hWait;

	CString m_remoteHost;
	long	m_remotePort;
	CString m_userName;
	CString m_userPassword;
		
	SyncUserInfo* m_users_unis;
	SyncUserInfo* m_users_ex;

	int m_count_ex;
	int m_count_unis;

	// BSTR 메모리 관리
// 	BSTR m_bstrName;	
// 	BSTR m_bstrDept;
// 	BSTR m_bstrPhone;
// 	BSTR m_bstrAccess;
// 	BSTR m_bstrActivateDate;


	CString GetCardNums(int uid);
	void ResetControl();
	void InitializeSyncList();
	void Refresh_ExternalControl();
	void Refresh_Unis();
	void CheckSynUserList();
	bool CheckUserExist_Ex(long id);
    bool CheckUserExist_Ex(CString id, CString name, CString cards);
	bool CheckUserExist_Unis(CString id, CString name, CString cards);
	CString GetCardsFromEx(long id);
	void UpdateEmployee_Unis(long uid, LPCSTR post, LPCSTR phone);
	void UpdateDepartment_Unis(CString dept); 
	void InsertUserCards_Unis(CString cards, long uid);
	void InsertUserCards_Ex(CString cards, long uid);
	void UpdateUserCards_Unis(CString cards, long id);
	void UpdateAccessGroup_Unis(CString access);
	SyncUserInfo GetUserFromEx(long uid, CString name, CString cards);
	SyncUserInfo GetUserFromUnis(long uid, CString name, CString cards); 
	CString GetPostName(LPCSTR code);
	CString GetAccessName(LPCSTR code);
	bool FindListItem_Ex(long baseIndex, bool fDirection);
	bool FindListItem_Unis(long baseIndex, bool fDirection);

	void SendToUnis();	
	void SendToExternal();

// Dialog Data
	//{{AFX_DATA(CExternalControlTab_SyncUser)
	enum { IDD = IDD_EXTERNALCONTROL_TAB_USERSYNC };
	CListCtrlView	m_lcUnis;
	CListCtrlView	m_lcExternal;
	CString m_setEx;
	CString m_setUnis;

	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CExternalControlTab_SyncUser)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CExternalControlTab_SyncUser)
	virtual BOOL OnInitDialog();
	afx_msg void OnRdBoth();
	afx_msg void OnRdOneside();
	afx_msg void OnBtRefresh();
	afx_msg void OnBtSyncboth();
	afx_msg void OnBtSendToUnis();
	afx_msg void OnBtSendToExternal();
	afx_msg void OnBtSelectFromUnis();
	afx_msg void OnBtSelectFromEx();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg BOOL OnSetCursor(CWnd* pWnd, UINT nHitTest, UINT message);

	afx_msg void OnSetfocusEditFind1();
	afx_msg void OnChangeEditFind1();
	afx_msg void OnSetfocusEditFind2();
	afx_msg void OnChangeEditFind2();

	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EXTERNALCONTROLTAB_USERSYNC_H__E6A82D98_4E5B_4FF5_BEA7_15048523AAB0__INCLUDED_)

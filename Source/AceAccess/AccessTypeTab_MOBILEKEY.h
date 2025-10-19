#if !defined(AFX_ACCESSTYPETAB_MOBILEKEY_H__0F990B81_1947_4194_8239_EF4DB1FE81DB__INCLUDED_)
#define AFX_ACCESSTYPETAB_MOBILEKEY_H__0F990B81_1947_4194_8239_EF4DB1FE81DB__INCLUDED_

#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView
#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTypeTab_MOBILEKEY.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_MOBILEKEY dialog

class CAccessTypeTab_MOBILEKEY : public CDialog
{
// Construction
public:
	BYTE RemoveMobileKeyInfo(long uid);
	void Initialize();
	CWnd	*pDlg;		//Parent Dlg

	void GetDataFromView();
	void SetDataToView();
	void RefreshControls();
	CAccessTypeTab_MOBILEKEY(CWnd* pParent = NULL);   // standard constructor



// Dialog Data
	//{{AFX_DATA(CAccessTypeTab_MOBILEKEY)
	enum { IDD = IDD_ACCESSTYPE_TAB_MOBILEKEY };
	CDateTimeCtrl	m_dtcEnd;
	CDateTimeCtrl	m_dtcStart;
	CString	m_countrycode;
	CString	m_mobilephone;
	COleDateTime	m_dtStart;
	COleDateTime	m_dtEnd;
	BOOL	m_IsNowIssue;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTypeTab_MOBILEKEY)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTypeTab_MOBILEKEY)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnRdOnce();
	afx_msg void OnRdPeriod();
	afx_msg void OnBtnDiscard();
	afx_msg void OnDestroy();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTYPETAB_MOBILEKEY_H__0F990B81_1947_4194_8239_EF4DB1FE81DB__INCLUDED_)

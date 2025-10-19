#if !defined(AFX_INFOTERMINALDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_INFOTERMINALDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// InfoTerminalDlg.h : header file
//

#include "ListCtrlEx.h"
#include "../Common/TimeZoneInformation/TimeZoneInformation.h"
/////////////////////////////////////////////////////////////////////////////
// CInfoTerminalDlg dialog

class CInfoTerminalDlg : public CDialog
{
// Construction
public:
	void GetDVRInfo();
	void SetDVRInfo(int nType, int nTid);
	CInfoTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshContent();
	void InitializeData();
	void RefreshData(long id);
	void SetAbleAdminList();
	bool CheckValidInput(BYTE type);
	void GetDataFromView();
	void SetDataToView();
	void MoveSelectedAdminList();
	long GetBlankID();
	bool RequestBlankID();
	bool OnBtRegist();
	bool OnBtModify();
	bool RefreshTerminalAdmin();
	bool CheckNecessaryField();
	bool IsInputNecessityField(long index);

// Dialog Data
	BYTE	procType;
	//{{AFX_DATA(CInfoTerminalDlg)
	enum { IDD = IDD_INFO_TERMINAL };
	CComboBox	m_cbCH2;
	CComboBox	m_cbCH1;
	CComboBox	m_cbDVRID;
	CComboBox	m_cbTerminalType;
	CButton	m_chkSoftPassback;
	CButton	m_chkTimeZone;
	CComboBox	m_cbTimeZone;
	CListCtrlEx	m_select;
	CListCtrlEx	m_able;
	CString	m_id;
	CString	m_name;
	CString	m_remark;
	CString	m_office;
	CString	m_areain;
	CString m_areaout;
	int		m_passback;
	COleDateTime	m_regdate;
	BOOL	m_fnmeal;
	BOOL	m_fnwork;
	BOOL	m_fnschool;
	CString	m_place;
	int		m_remote;
	CString	m_strLocalTime;
	int		m_installType;
	CString	m_dvrIP;
	//}}AFX_DATA

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_fnwork;						long l_fnwork;
	long	d_fnmeal;						long l_fnmeal;
	long	d_fnschool;						long l_fnschool;
	char    d_version[SIZE_VERSION+1];		long l_version;
	char	d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char	d_place[SIZE_PLACE+1];			long l_place;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	long	d_passback;						long l_passback;
	char	d_areain[SIZE_CODE4+1];			long l_areain;
	char	d_areaout[SIZE_CODE4+1];		long l_areaout;
	long	d_remote;						long l_remote;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	long    d_tzUseFlag;					long l_tzUseFlag;
	long    d_tzBias;						long l_tzBias;
	long    d_tzIndex;						long l_tzIndex;
	char	d_tzKeyName[128];				long l_tzKeyName;
	long    d_installType;					long l_installType;
	long	d_softPassback;					long l_softPassback;
	long	d_TerminalType;					long l_TerminalType;

	//DVR
	long    d_dvrID;						long l_dvrID;	
	long	d_chnl1;						long l_chnl1;
	long	d_chnl2;						long l_chnl2;
	//~DVR

//	CXPGroupBox		m_frAdmin;

	CColorButton m_btnProcess;
	CColorButton m_btnClose;
	CColorButton m_btnAdd1;
	CColorButton m_btnDel1;
	CColorButton m_btnAdd2;
	CColorButton m_btnDel2;

	CTimeZoneInformation m_objTzi;
	TIME_ZONE_INFORMATION m_tziNative;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CInfoTerminalDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CInfoTerminalDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnDblclkLcAble(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDblclkLcSelect(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtListAdd1();
	afx_msg void OnBtListAdd2();
	afx_msg void OnBtListDel1();
	afx_msg void OnBtListDel2();
	afx_msg void OnBtProcess();
	afx_msg void OnSelchangeCbOffice();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnSelchangeCbTimeZone();
	afx_msg void OnSelchangeCbTerminalType();
	afx_msg void OnSelchangeCbDvrid();
	//}}AFX_MSG
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_INFOTERMINALDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)

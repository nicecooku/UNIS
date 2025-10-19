#if !defined(AFX_CCTVCONFIGDLG_H__FC257B61_BDB4_4834_8317_67A10D80B1E5__INCLUDED_)
#define AFX_CCTVCONFIGDLG_H__FC257B61_BDB4_4834_8317_67A10D80B1E5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVConfigDlg.h : header file
//

#ifdef _NVR

#include "../Common/NVR/UnionDefs.h"
#include "../Common/NVR/UnionNvtApi.h"
#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CCCTVConfigDlg dialog
	
enum
{
	IDX_NAME = 0,			//¿Ã∏ß
	IDX_IP,
	IDX_COMPANY = 0,
	IDX_MODEL,
	IDX_FIRMWARE,
	IDX_ID,
	IDX_PWD,
	IDX_QUALITY = 0,
	IDX_CODEC,
	IDX_SCREEN
};

typedef struct viewdata
{
	long		ChannelID;
	UNIONCONFIG NvrConfig;
	DEVICEINFO	NvrDevice;
	PK_NVR_CODEC pkNvrCodec;
} VIEWDATA;

class CCCTVConfigDlg : public CDialog
{

// Construction
	UNIONCONFIG			m_NvrConfig;
	
	DEVICEINFO			m_NvrDevice[MAX_NVR_CHANNEL];

	OnvifParamProfile	m_NvrCodec[MAX_NVR_CHANNEL];

	PK_NVR_CODEC		m_curCodecList[128];

	VIEWDATA			m_ViewData;

	BOOL				m_bChangedFlag;
public:
	void SetInputData(LPCTSTR pName, LPCTSTR pIpAddr, int Port, LPCTSTR pID, LPCTSTR pPW);
	void GetCameraProfile(LPCTSTR pName,LPCTSTR pIPAddr, int Port, LPCTSTR pConnectID, LPCTSTR pConnectPwd);
	DEVICEINFO			m_NewCamera;
	
	CString				m_strDetectID;
	CString				m_strDetectPwd;
	CString				m_strDetectPort;
	CString				m_strDetectIP;

	int m_nSelectChannel;
	int m_nSelectDevice;
	int	m_DetectMode;
	BOOL m_bAddFlag;

	void CheckRec(BOOL bFullMode);
	void LoadINI();
	int  LoadFromUDB();
	void MakeFormData();
	void CheckSelect(BOOL bAutoCheck);
	void RefreshControls();
	void RefreshContent();
	void SetDataToView(long ChannelID);
	BOOL GetDataFromView();

	
	int m_nDeviceCount;
	CCCTVConfigDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CCCTVConfigDlg)
	enum { IDD = IDD_CCTV_CONFIG };
	CIPAddressCtrl	m_ctrlIpAddr;
	CListCtrlEx	m_lstDetect;
	CComboBox	m_cbRecType;
	CComboBox	m_cbChannel;
	CListCtrlEx	m_lstCodec;
	CListCtrlEx	m_lstDevice;
	CComboBox	m_cbPreRecord;
	CComboBox	m_cbPostRecord;
	CListCtrlEx	m_lstTerminal;
	CListCtrlEx	m_lstCamera;
	CString	m_strPort;
	CString	m_strConnectPwd;
	CString	m_strConnectID;
	CString	m_strCameraName;
	CString	m_strLivePort;
	CString	m_strSearchPort;
	CString	m_strMediaAddr;
	CString m_strUri;
	CString m_strMediaUri;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVConfigDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCCTVConfigDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnDetect();
	afx_msg void OnRdAutodetect();
	afx_msg void OnRdManualdetect();
	afx_msg void OnRdRecFull();
	afx_msg void OnRdRecEvent();
	afx_msg void OnBtnAdd();
	afx_msg void OnBtnCancel();
	afx_msg void OnClickListCamera(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtnDelete();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbRectype();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnClickListDetect(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnClickListCodec(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtnDetect2();
	afx_msg void OnBtnApply();
	afx_msg void OnBtnModify();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.


#endif	 // _NVR

#endif // !defined(AFX_CCTVCONFIGDLG_H__FC257B61_BDB4_4834_8317_67A10D80B1E5__INCLUDED_)

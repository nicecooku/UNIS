#if !defined(AFX_CCTVIMAGEDB_H__64F4B7B9_734F_4673_8BF7_C045BE1812DE__INCLUDED_)
#define AFX_CCTVIMAGEDB_H__64F4B7B9_734F_4673_8BF7_C045BE1812DE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVImageDB.h : header file
//

#ifdef _NVR
//#include "../Common/Nvr/UnionDbApi.h"
#define TIMER_NVR_LIVE		1
/////////////////////////////////////////////////////////////////////////////
// CCCTVImageDB dialog

class CCCTVImageDB : public CDialog
{
// Construction
//	CUnionDbApi	m_DBApi;
public:
	map<char, DISK_INFO *>	m_mapDiskSize;
	//map<char, long>	m_mapDiskSize;

	int m_nSelectList;
	void RequestServerDiskInfo();
//	void InsertDiskInfo(char *sDiskName, __int64 nTotalSize, __int64 nFreeSize, __int64 nStorageSize);
	void InsertDiskInfo(DISK_INFO *pDiskInfo);
	__int64 ByteToMega(__int64 num);
	__int64 ByteToGiga(__int64 num);
	void RefreshControls();
	CCCTVImageDB(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CCCTVImageDB)
	enum { IDD = IDD_CCTV_IMAGEDB };
	CSliderCtrl	m_ctl_Slider;
	CListCtrl	m_ctl_HDDList;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVImageDB)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCCTVImageDB)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnCreatedb();
	afx_msg void OnClickListHdd(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	afx_msg void OnBtnCancel();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDestroy();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif	//NVR

#endif // !defined(AFX_CCTVIMAGEDB_H__64F4B7B9_734F_4673_8BF7_C045BE1812DE__INCLUDED_)

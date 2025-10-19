// LogAccessDlg.h : interface of the CLogAccessDlg class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_LOGACCESSDLG_H__B9D94C87_2844_11D4_96B8_0010B541B2EB__INCLUDED_)
#define AFX_LOGACCESSDLG_H__B9D94C87_2844_11D4_96B8_0010B541B2EB__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

// CLogAccessDlg.h : header file
//
#include "ListCtrlEx.h"
#include "./Controls/ComboBoxEx.h"

	enum {
		ACL_RECFILE = 0,
		ACL_TIME,
		ACL_TERMINAL,
		ACL_USERID,
		ACL_USERNAME,
		ACL_UNIQUEID,
		ACL_CLASS,
		ACL_MODE,
		ACL_TYPE,
		ACL_RESULT,
		ACL_PROPERTY,
		ACL_EXTDEVICE,
		ACL_OVERCOUNT,
//		ACL_MOBILEPHONE,	//모바일키
		ACL_COORDINATE
	};


/////////////////////////////////////////////////////////////////////////////
// CLogAccessDlg dialog
class CLogAccessDlg : public CDialog
{
// Construction
public:
	SYSTEMTIME	m_NVRStartTime;
	SYSTEMTIME	m_NVREndTime;
	void CheckRecFilePeriod();
	BOOL CheckValidDate(CString strDate);

	CLogAccessDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();
	void MakeSearchCondition(CString& strQuery, CString& strExtTable);
	void DeleteRecord(int nitem);
	void SaveTextFile(CString sPath);
	void OnPrintProcess();

	void Duzon_FileSave();
	void Duzon_SaveTextFile(CString sPath);
 
	//DVR
	void ExcuteDVRPlayer(int tid, int year, int month, int day, int hour, int minute, int second);
	//~DVR
	
	int  DBSearchAccessLogToListCtrl(CListCtrl& m_lclist, int maxSearchNum, LPCSTR strQuery, LPCSTR strTable);
// Dialog Data
	CSingleDocTemplate	*m_pTemplate;
	bool				m_bPrintPreview;
	int					m_index;
	UINT				m_nMaxPage;	//인쇄할 페이지 수
	HWND				m_hWait;
	CImageList			m_ImageList;

	char				m_szFileName[MAX_PATH+1];
	char				m_szFilePath[MAX_PATH+1];
	//{{AFX_DATA(CLogAccessDlg)
	enum { IDD = IDD_LOG_ACCESS };
	CStatic	m_ctrlStatus;
	CComboBox	m_cbMode;
	CColorButton	m_btnPaper;
	CColorButton	m_btnPrint;
	CColorButton	m_btnResetColumn;
	CColorButton	m_btnSearch;
	CColorButton	m_btnFileSave;
	CColorButton	m_btnDelete;
	CColorButton	m_btnClose;
	CComboBox		m_cbresult;
	CMyComboBoxEx	m_cbkey;
	CComboBox		m_cbtarget;
	CListCtrlEx		m_lclist;
	CDateTimeCtrl	m_dttime2;
	CDateTimeCtrl	m_dttime1;
	CTime	m_time1;
	CTime	m_time2;
	CString	m_target;
	CString	m_key;
	CString	m_result;
	CString	m_status;
	CString	m_scCdKey;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogAccessDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL


// Implementation
protected:
	
	// Generated message map functions
	//{{AFX_MSG(CLogAccessDlg)
	afx_msg void OnBtClose();
	afx_msg void OnBtDelete();
	afx_msg void OnBtSearch();
	afx_msg void OnSelchangeCbTarget();
	afx_msg void OnBtFileSave();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtResetColumn();
	afx_msg void OnBtPrint();
	afx_msg void OnFilePrint();
	afx_msg void OnDestroy();
	afx_msg void OnBtPaper();
	afx_msg void OnBtUploadLog();
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnClickLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDatetimechangeDtTime2(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnChangeEdSccdkey();
	//}}AFX_MSG
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGACCESSDLG_H__B9D94C87_2844_11D4_96B8_0010B541B2EB__INCLUDED_)

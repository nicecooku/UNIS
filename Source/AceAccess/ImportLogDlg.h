#if !defined(AFX_IMPORTLOGDLG_H__E3A9F33A_1C7C_4F91_A47D_BF7E8A178DEE__INCLUDED_)
#define AFX_IMPORTLOGDLG_H__E3A9F33A_1C7C_4F91_A47D_BF7E8A178DEE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ImportLog.h : header file
//
#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CImportLogDlg dialog

class CImportLogDlg : public CDialog
{
// Construction
public:
	BOOL FindPictureFromLocalDisk(CString strPicName);
	BOOL WritePictureFile(CString strPicName, BYTE* pPicData);
	int SaveTerminalAccessLog(long TerminalID, PK_LOG_DATA_30* pLogData,  BYTE* pPictureData);
	BOOL IsExistLog(PK_LOG_DATA_30* pLogData, long TerminalID);
	BYTE* FindPictureFromLocalDisk(CString strFilePath, CString strLog);
	int ProcessLogData(CString strFilePath, CString strTerminalID);
	BOOL GetLogPath(void);
	CImportLogDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void OnBtResetColumn();
	void SendLogData();

	CImageList			m_ImageList;
	CString				m_strInitDir;
	CString				m_strLogPath;
	HWND				m_hWait;
	long				m_LogTotalCount;
	long				m_ProcessingIndex;
	long				m_TerminalID;

// Dialog Data
	//{{AFX_DATA(CImportLogDlg)
	enum { IDD = IDD_IMPORT_LOG };
	CListCtrlEx	m_lclist;
	CString	m_strStatus;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CImportLogDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CImportLogDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtGet();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnCancel();
	afx_msg void OnBtSave();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
private:
	long m_nSaveCount;
	long m_nSkipCount;
	long m_nTotalCount;
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_IMPORTLOGDLG_H__E3A9F33A_1C7C_4F91_A47D_BF7E8A178DEE__INCLUDED_)

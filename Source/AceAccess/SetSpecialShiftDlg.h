#if !defined(AFX_SETSPECIALSHIFTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_SETSPECIALSHIFTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetSpecialShiftDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetSpecialShiftDlg dialog
#include "GridCtrl/GridCtrl.h"

class CSetSpecialShiftDlg : public CDialog
{
// Construction
public:
	CSetSpecialShiftDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void DisplaySpecialShift(COleDateTime tStartDate, long nDays);
	void DisplayDateColumn(COleDateTime tStartDate, int nStartColumn, int nPeriod);
	void SetColumnProperty( COleDateTime tStartDate, long nColStart, long nDays);


// Dialog Data
	int m_nColEdit;
	COLORREF	m_crTxtNormal, m_crTxtHoliday;
	COLORREF	m_crBkDefault, m_crBkSpecial;
	COleDateTime	m_tStartDate;

	// 프린터 관련 변수
	CSingleDocTemplate	*m_pTemplate;
	bool				m_bPrintPreview;
	UINT				m_nMaxPage;	//인쇄할 페이지 수

	//{{AFX_DATA(CSetSpecialShiftDlg)
	enum { IDD = IDD_SET_SPECIAL_SHIFT };
	CGridCtrl		m_Grid;
	COleDateTime	m_tDate;
	CString	m_sOffice;
	CString	m_sPost;
	UINT	m_period;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetSpecialShiftDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetSpecialShiftDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtSave();
	afx_msg void OnBtSearch();
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtPrint();
	afx_msg void OnBtPaper();
	afx_msg void OnFilePrint();
	afx_msg void OnBtFilesave();
	//}}AFX_MSG
    afx_msg void OnGridEndEdit(NMHDR *pNotifyStruct, LRESULT* pResult);
    afx_msg void OnGridRClick(NMHDR *pNotifyStruct, LRESULT* pResult);
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETSPECIALSHIFTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

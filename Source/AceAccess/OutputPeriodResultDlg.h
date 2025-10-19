#if !defined(AFX_OUTPUTPERIODRESULTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_OUTPUTPERIODRESULTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputPeriodResultDlg.h : header file
//

enum 
{
	OUPUT_PERIOD_RESULT_ID = 0,
	OUPUT_PERIOD_RESULT_NAME,
	OUPUT_PERIOD_RESULT_UNIQUE,
	OUPUT_PERIOD_RESULT_OFFICE,
	OUPUT_PERIOD_RESULT_POST,
	OUPUT_PERIOD_RESULT_STAFF,
	OUPUT_PERIOD_RESULT_WORKDATE,
	OUPUT_PERIOD_RESULT_WEEKOFDAY,
	OUPUT_PERIOD_RESULT_SHIFT,
	OUPUT_PERIOD_RESULT_IN,
	OUPUT_PERIOD_RESULT_OUT,
	OUPUT_PERIOD_RESULT_LATE,
	OUPUT_PERIOD_RESULT_LACK,
	OUPUT_PERIOD_RESULT_WT1IN,
	OUPUT_PERIOD_RESULT_WT1OUT,
	OUPUT_PERIOD_RESULT_WT1LATE,
	OUPUT_PERIOD_RESULT_WT1LACK,
	OUPUT_PERIOD_RESULT_WT1TIME,
	OUPUT_PERIOD_RESULT_WT2IN,
	OUPUT_PERIOD_RESULT_WT2OUT,
	OUPUT_PERIOD_RESULT_WT2LATE,
	OUPUT_PERIOD_RESULT_WT2LACK,
	OUPUT_PERIOD_RESULT_WT2TIME,
	OUPUT_PERIOD_RESULT_WT3IN,
	OUPUT_PERIOD_RESULT_WT3OUT,
	OUPUT_PERIOD_RESULT_WT3LATE,
	OUPUT_PERIOD_RESULT_WT3LACK,
	OUPUT_PERIOD_RESULT_WT3TIME,
	OUPUT_PERIOD_RESULT_WT4IN,
	OUPUT_PERIOD_RESULT_WT4OUT,
	OUPUT_PERIOD_RESULT_WT4LATE,
	OUPUT_PERIOD_RESULT_WT4LACK,
	OUPUT_PERIOD_RESULT_WT4TIME,
	OUPUT_PERIOD_RESULT_WT5IN,
	OUPUT_PERIOD_RESULT_WT5OUT,
	OUPUT_PERIOD_RESULT_WT5LATE,
	OUPUT_PERIOD_RESULT_WT5LACK,
	OUPUT_PERIOD_RESULT_WT5TIME,
	OUPUT_PERIOD_RESULT_WT6IN,
	OUPUT_PERIOD_RESULT_WT6OUT,
	OUPUT_PERIOD_RESULT_WT6LATE,
	OUPUT_PERIOD_RESULT_WT6LACK,
	OUPUT_PERIOD_RESULT_WT6TIME,
	OUPUT_PERIOD_RESULT_MONEY,
	OUPUT_PERIOD_RESULT_MODIFY,
	OUPUT_PERIOD_RESULT_REMARK
};

/////////////////////////////////////////////////////////////////////////////
// COutputPeriodResultDlg dialog
#include "GridCtrl/GridCtrl.h"

class COutputPeriodResultDlg : public CDialog
{
// Construction
public:
	COutputPeriodResultDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void CreateDefaultOutputConfig();
	void LoadUseOutputConfig();
	void SaveUseOutputConfig();
	void RefreshListLayout();
	CString GetContentString(BYTE idx, stWorkResult wr);
	long SetGridColumnProperty(BYTE defIndex);


// Dialog Data
	COLORREF	m_crTxtNormal, m_crTxtHoliday;
	COLORREF	m_crBkDefault, m_crBkSpecial;
	COleDateTime	m_tStartDate;
	SIZE	frMin;
	// 출력옵션 관련 변수
	long	cntContent; // Content최대 100 개
	stDefContent	defContent[100];
	stUseContent	useContent[100];
	BYTE	nPageContent; // 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
	BYTE	fSameMerge;  // 동일내용 Merge (0:안함, 1:함)

	// 프린터 관련 변수
	CSingleDocTemplate	*m_pTemplate;
	bool				m_bPrintPreview;
	UINT				m_nMaxPage;	//인쇄할 페이지 수

	//{{AFX_DATA(COutputPeriodResultDlg)
	enum { IDD = IDD_OUTPUT_PERIOD_RESULT };
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sOffice;
	CString	m_sPost;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	int		m_type;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputPeriodResultDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(COutputPeriodResultDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtFileSave();
	afx_msg void OnBtPaper();
	afx_msg void OnBtPrint();
	afx_msg void OnFilePrint();
	afx_msg void OnBtOutputConfig();
	//}}AFX_MSG
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_OUTPUTPERIODRESULTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

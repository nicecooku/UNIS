#if !defined(AFX_OUTPUTPERIODSUMMARYDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_OUTPUTPERIODSUMMARYDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputPeriodSummaryDlg.h : header file
//

enum 
{
	OUPUT_PERIOD_SUMMARY_ID = 0,
	OUPUT_PERIOD_SUMMARY_NAME,
	OUPUT_PERIOD_SUMMARY_UNIQUE,
	OUPUT_PERIOD_SUMMARY_OFFICE,
	OUPUT_PERIOD_SUMMARY_POST,
	OUPUT_PERIOD_SUMMARY_STAFF,
	OUPUT_PERIOD_SUMMARY_WORKTYPE,
	OUPUT_PERIOD_SUMMARY_PERIOD,
	OUPUT_PERIOD_SUMMARY_LATE,
	OUPUT_PERIOD_SUMMARY_LACK,
	OUPUT_PERIOD_SUMMARY_ST1LATE,
	OUPUT_PERIOD_SUMMARY_ST1LACK,
	OUPUT_PERIOD_SUMMARY_ST1TIME,
	OUPUT_PERIOD_SUMMARY_ST2LATE,
	OUPUT_PERIOD_SUMMARY_ST2LACK,
	OUPUT_PERIOD_SUMMARY_ST2TIME,
	OUPUT_PERIOD_SUMMARY_ST3LATE,
	OUPUT_PERIOD_SUMMARY_ST3LACK,
	OUPUT_PERIOD_SUMMARY_ST3TIME,
	OUPUT_PERIOD_SUMMARY_ST4LATE,
	OUPUT_PERIOD_SUMMARY_ST4LACK,
	OUPUT_PERIOD_SUMMARY_ST4TIME,
	OUPUT_PERIOD_SUMMARY_ST5LATE,
	OUPUT_PERIOD_SUMMARY_ST5LACK,
	OUPUT_PERIOD_SUMMARY_ST5TIME,
	OUPUT_PERIOD_SUMMARY_ST6LATE,
	OUPUT_PERIOD_SUMMARY_ST6LACK,
	OUPUT_PERIOD_SUMMARY_ST6TIME,
	OUPUT_PERIOD_SUMMARY_MONEY,
	OUPUT_PERIOD_SUMMARY_MODIFY,
	OUPUT_PERIOD_SUMMARY_REMARK
};

/////////////////////////////////////////////////////////////////////////////
// COutputPeriodSummaryDlg dialog
#include "GridCtrl/GridCtrl.h"

class COutputPeriodSummaryDlg : public CDialog
{
// Construction
public:
	COutputPeriodSummaryDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void OnPrintProcess();
	void CreateDefaultOutputConfig();
	void LoadUseOutputConfig();
	void SaveUseOutputConfig();
	void RefreshListLayout();
	CString GetContentString(BYTE idx, stWorkSummary ws);
	long SetGridColumnProperty(BYTE defIndex);


// Dialog Data
	COLORREF	m_crTxtNormal, m_crTxtHoliday;
	COLORREF	m_crBkDefault, m_crBkSpecial;
	COleDateTime	tSearchDate;
	long			nSearchWeek;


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

	//{{AFX_DATA(COutputPeriodSummaryDlg)
	enum { IDD = IDD_OUTPUT_PERIOD_SUMMARY };
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sOffice;
	CString	m_sPost;
	COleDateTime	m_tDate;
	int		m_nWeek;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputPeriodSummaryDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(COutputPeriodSummaryDlg)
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

#endif // !defined(AFX_OUTPUTPERIODSUMMARYDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

#if !defined(AFX_OUTPUTMEALRESULT_H__F251B4C1_0C6F_45EA_B47A_15D410F32F3A__INCLUDED_)
#define AFX_OUTPUTMEALRESULT_H__F251B4C1_0C6F_45EA_B47A_15D410F32F3A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputMealResult.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// COutputMealResult dialog
#include "GridCtrl/GridCtrl.h"

struct OUTPUT_MEALRESULT {
	char sOffice[31];
	char sPost[31];
	char sDate[9];
	long nBreakfastCnt;
	long nBreakfastAmt;
	long nLunchCnt;
	long nLunchAmt;
	long nDinnerCnt;
	long nDinnerAmt;
	long nLatesnackCnt;
	long nLatesnackAmt;
	long nSnackCnt;
	long nSnackAmt;
	long nTotalCnt;
	long nTotalAmt;
};

enum
{
	OUTPUT_MEALRESULT_OFFICE = 0,
	OUTPUT_MEALRESULT_POST,
	OUTPUT_MEALRESULT_DATE,
	OUTPUT_MEALRESULT_BREAKFAST_CNT,
	OUTPUT_MEALRESULT_BREAKFAST_AMT,
	OUTPUT_MEALRESULT_LUNCH_CNT,
	OUTPUT_MEALRESULT_LUNCH_AMT,
	OUTPUT_MEALRESULT_DINNER_CNT,
	OUTPUT_MEALRESULT_DINNER_AMT,
	OUTPUT_MEALRESULT_LATESNACK_CNT,
	OUTPUT_MEALRESULT_LATESNACK_AMT,
	OUTPUT_MEALRESULT_SNACK_CNT,
	OUTPUT_MEALRESULT_SNACK_AMT,
	OUTPUT_MEALRESULT_TOTAL_CNT,
	OUTPUT_MEALRESULT_TOTAL_AMT
};

class COutputMealResult : public CDialog
{
// Construction
public:
	void AddResult(OUTPUT_MEALRESULT* pDest, OUTPUT_MEALRESULT* pSrc);
	CString GetContentString(BYTE idx, OUTPUT_MEALRESULT* pMealResult);
	bool RefreshData(LPCSTR code = "");
	long SetGridColumnProperty(BYTE defIndex);
	void RefreshControls();
	void RefreshListLayout();
	void SaveUseOutputConfig();
	void LoadUseOutputConfig();
	void CreateDefaultOutputConfig();
	COutputMealResult(CWnd* pParent = NULL);   // standard constructor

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

	//{{AFX_DATA(COutputMealResult)
	enum { IDD = IDD_OUTPUT_MEAL_RESULT };
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sOffice;
	CString	m_sPost;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputMealResult)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	void SetMealInfo(OUTPUT_MEALRESULT* pMealResult, long nMealType, long nMealCount, long  nMealAmount);
	void GetDepartmentName(char* pPostCode, char* pPostName);
	void GetOfficeName(char* pOfficeCode, char* pOfficeName);

	// Generated message map functions
	//{{AFX_MSG(COutputMealResult)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtResetColumn();
	afx_msg void OnDestroy();
	afx_msg void OnBtPrint();
	afx_msg void OnBtFileSave();
	afx_msg void OnBtPaper();
	afx_msg void OnBtOutputConfig();
	afx_msg void OnFilePrint();
	afx_msg void OnBtSearch();
	//}}AFX_MSG
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_OUTPUTMEALRESULT_H__F251B4C1_0C6F_45EA_B47A_15D410F32F3A__INCLUDED_)

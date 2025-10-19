#if !defined(AFX_OUTPUTMEALPERSONDLG_H__4BDC6F47_A596_4B34_AECD_613292A9EE39__INCLUDED_)
#define AFX_OUTPUTMEALPERSONDLG_H__4BDC6F47_A596_4B34_AECD_613292A9EE39__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputMealPersonDlg.h : header file
//

struct OUTPUT_MEALPERSON {
	char sOffice[SIZE_NAME+1];
	char sPost[SIZE_NAME+1];
	long nUid;
	char sName[SIZE_NAME+1];
	char sUnique[SIZE_UNIQUEID+1];
	char sDate[SIZE_DATETIME+1];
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
	OUTPUT_MEALPERSON_OFFICE = 0,
	OUTPUT_MEALPERSON_POST,
	OUTPUT_MEALPERSON_UID,
	OUTPUT_MEALPERSON_NAME,
	OUTPUT_MEALPERSON_UNIQUE,
	OUTPUT_MEALPERSON_DATE,
	OUTPUT_MEALPERSON_BREAKFAST_CNT,
	OUTPUT_MEALPERSON_BREAKFAST_AMT,
	OUTPUT_MEALPERSON_LUNCH_CNT,
	OUTPUT_MEALPERSON_LUNCH_AMT,
	OUTPUT_MEALPERSON_DINNER_CNT,
	OUTPUT_MEALPERSON_DINNER_AMT,
	OUTPUT_MEALPERSON_LATESNACK_CNT,
	OUTPUT_MEALPERSON_LATESNACK_AMT,
	OUTPUT_MEALPERSON_SNACK_CNT,
	OUTPUT_MEALPERSON_SNACK_AMT,
	OUTPUT_MEALPERSON_TOTAL_CNT,
	OUTPUT_MEALPERSON_TOTAL_AMT
};

/////////////////////////////////////////////////////////////////////////////
// COutputMealPersonDlg dialog
#include "GridCtrl/GridCtrl.h"

class COutputMealPersonDlg : public CDialog
{
// Construction
public:
	COutputMealPersonDlg(CWnd* pParent = NULL);   // standard constructor
	void AddResult(OUTPUT_MEALPERSON* pDest, OUTPUT_MEALPERSON* pSrc);
	CString GetContentString(BYTE idx, OUTPUT_MEALPERSON* pMealPerson);
	bool RefreshData(LPCSTR code = "");
	long SetGridColumnProperty(BYTE defIndex);
	void RefreshControls();
	void RefreshListLayout();
	void SaveUseOutputConfig();
	void LoadUseOutputConfig();
	void CreateDefaultOutputConfig();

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

	//{{AFX_DATA(COutputMealPersonDlg)
	enum { IDD = IDD_OUTPUT_MEAL_PERSON };
	CComboBox	m_cbUser;
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sUser;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	CString	m_scCdKey;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputMealPersonDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	void SetMealInfo(OUTPUT_MEALPERSON* pMealPerson, long nMealType, long nMealCount, long  nMealAmount);
	void GetDepartmentName(char* pPostCode, char* pPostName);
	void GetOfficeName(char* pOfficeCode, char* pOfficeName);

	// Generated message map functions
	//{{AFX_MSG(COutputMealPersonDlg)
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
	afx_msg void OnChangeEdSearch();
	//}}AFX_MSG
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_OUTPUTMEALPERSONDLG_H__4BDC6F47_A596_4B34_AECD_613292A9EE39__INCLUDED_)

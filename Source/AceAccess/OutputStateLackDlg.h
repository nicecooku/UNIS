#if !defined(AFX_OUTPUTSTATELACKDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_OUTPUTSTATELACKDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputStateLackDlg.h : header file
//

enum 
{
	STATE_LACK_ID = 0,
	STATE_LACK_NAME,
	STATE_LACK_UNIQUE,
	STATE_LACK_OFFICE,
	STATE_LACK_POST,
	STATE_LACK_STAFF,
	STATE_LACK_WORKDATE,
	STATE_LACK_WEEKOFDAY,
	STATE_LACK_SHIFT,
	STATE_LACK_INTIME,
	STATE_LACK_OUTTIME,
	STATE_LACK_LACKTIME,
	STATE_LACK_WT1IN,
	STATE_LACK_WT1LACK,
	STATE_LACK_WT2IN,
	STATE_LACK_WT2LACK,
	STATE_LACK_WT3IN,
	STATE_LACK_WT3LACK,
	STATE_LACK_WT4IN,
	STATE_LACK_WT4LACK,
	STATE_LACK_WT5IN,
	STATE_LACK_WT5LACK,
	STATE_LACK_WT6IN,
	STATE_LACK_WT6LACK
};

/////////////////////////////////////////////////////////////////////////////
// COutputStateLackDlg dialog
#include "GridCtrl/GridCtrl.h"

class COutputStateLackDlg : public CDialog
{
// Construction
public:
	COutputStateLackDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void CreateDefaultOutputConfig();
	void LoadUseOutputConfig();
	void SaveUseOutputConfig();
	void RefreshListLayout();
	CString GetContentString(BYTE idx, stWorkResult wr);


// Dialog Data
	CWnd	*pDlg; // Parent Dlg
	COLORREF	m_crTxtNormal, m_crTxtHoliday;
	COLORREF	m_crBkDefault, m_crBkSpecial;
	COleDateTime	m_tStartDate;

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

	//{{AFX_DATA(COutputStateLackDlg)
	enum { IDD = IDD_OUTPUT_STATE_LACK };
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sOffice;
	CString	m_sPost;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputStateLackDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(COutputStateLackDlg)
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

#endif // !defined(AFX_OUTPUTSTATELACKDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

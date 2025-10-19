#if !defined(AFX_OUTPUTEXCEPTRECORDDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_OUTPUTEXCEPTRECORDDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputExceptRecordDlg.h : header file
//

enum 
{
	OUPUT_EXCEPTRECORD_ID = 0,
	OUPUT_EXCEPTRECORD_NAME,
	OUPUT_EXCEPTRECORD_UNIQUE,
	OUPUT_EXCEPTRECORD_OFFICE,
	OUPUT_EXCEPTRECORD_POST,
	OUPUT_EXCEPTRECORD_STAFF,
	OUPUT_EXCEPTRECORD_WORKDATE,
	OUPUT_EXCEPTRECORD_WEEKOFDAY,
	OUPUT_EXCEPTRECORD_SHIFT,
	OUPUT_EXCEPTRECORD_EXCEPTTYPE,
	OUPUT_EXCEPTRECORD_EXCEPTTM1,
	OUPUT_EXCEPTRECORD_EXCEPTTM2,
	OUPUT_EXCEPTRECORD_EXCEPTTIME
};

/////////////////////////////////////////////////////////////////////////////
// COutputExceptRecordDlg dialog
#include "GridCtrl/GridCtrl.h"

class COutputExceptRecordDlg : public CDialog
{
// Construction
public:
	COutputExceptRecordDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void CreateDefaultOutputConfig();
	void LoadUseOutputConfig();
	void SaveUseOutputConfig();
	void RefreshListLayout();
	CString GetContentString(BYTE idx, stExceptRecord er);


// Dialog Data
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

	//{{AFX_DATA(COutputExceptRecordDlg)
	enum { IDD = IDD_OUTPUT_EXCEPT_RECORD };
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sOffice;
	CString	m_sPost;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputExceptRecordDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(COutputExceptRecordDlg)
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

#endif // !defined(AFX_OUTPUTEXCEPTRECORDDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

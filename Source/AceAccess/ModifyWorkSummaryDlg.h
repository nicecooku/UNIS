#if !defined(AFX_MODIFYWORKSUMMARYDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_MODIFYWORKSUMMARYDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ModifyWorkSummaryDlg.h : header file
//

enum 
{
	MODIFY_WORKSUMMARY_ID = 0,
	MODIFY_WORKSUMMARY_NAME,
	MODIFY_WORKSUMMARY_UNIQUE,
	MODIFY_WORKSUMMARY_OFFICE,
	MODIFY_WORKSUMMARY_POST,
	MODIFY_WORKSUMMARY_STAFF,
	MODIFY_WORKSUMMARY_WORKTYPE,
	MODIFY_WORKSUMMARY_PERIOD,
	MODIFY_WORKSUMMARY_LATE,
	MODIFY_WORKSUMMARY_LACK,
	MODIFY_WORKSUMMARY_ST1LATE,
	MODIFY_WORKSUMMARY_ST1LACK,
	MODIFY_WORKSUMMARY_ST1TIME,
	MODIFY_WORKSUMMARY_ST2LATE,
	MODIFY_WORKSUMMARY_ST2LACK,
	MODIFY_WORKSUMMARY_ST2TIME,
	MODIFY_WORKSUMMARY_ST3LATE,
	MODIFY_WORKSUMMARY_ST3LACK,
	MODIFY_WORKSUMMARY_ST3TIME,
	MODIFY_WORKSUMMARY_ST4LATE,
	MODIFY_WORKSUMMARY_ST4LACK,
	MODIFY_WORKSUMMARY_ST4TIME,
	MODIFY_WORKSUMMARY_ST5LATE,
	MODIFY_WORKSUMMARY_ST5LACK,
	MODIFY_WORKSUMMARY_ST5TIME,
	MODIFY_WORKSUMMARY_ST6LATE,
	MODIFY_WORKSUMMARY_ST6LACK,
	MODIFY_WORKSUMMARY_ST6TIME,
	MODIFY_WORKSUMMARY_MONEY,
	MODIFY_WORKSUMMARY_MODIFY,
	MODIFY_WORKSUMMARY_REMARK
};

/////////////////////////////////////////////////////////////////////////////
// CModifyWorkSummaryDlg dialog
#include "GridCtrl/GridCtrl.h"

class CModifyWorkSummaryDlg : public CDialog
{
// Construction
public:
	CModifyWorkSummaryDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void OnPrintProcess();
	void CreateDefaultOutputConfig();
	void LoadUseOutputConfig();
	void SaveUseOutputConfig();
	void RefreshListLayout();
	CString GetContentString(BYTE idx, stWorkSummary ws);
	long SetGridColumnProperty(BYTE defIndex);
	bool AddQueryForModifyContent(int nRow, int nCol, CString& strQuery);


// Dialog Data
	int	colUserID, colModify;
	CString		sLastSearchDate;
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

	//{{AFX_DATA(CModifyWorkSummaryDlg)
	enum { IDD = IDD_MODIFY_WORK_SUMMARY };
	CGridCtrl		m_grList;
	CXPGroupBox	m_frPeriod;
	CString	m_sOffice;
	CString	m_sPost;
	COleDateTime	m_tDate;
	int		m_nWeek;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CModifyWorkSummaryDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CModifyWorkSummaryDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtOutputConfig();
	afx_msg void OnBtSave();
	//}}AFX_MSG
    afx_msg void OnGridEndEdit(NMHDR *pNotifyStruct, LRESULT* pResult);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MODIFYWORKSUMMARYDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

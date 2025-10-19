#if !defined(AFX_MODIFYWORKRESULTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)
#define AFX_MODIFYWORKRESULTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ModifyWorkResultDlg.h : header file
//

enum // 순서 의미 있음 ==> 함부로 바꾸면 안됨
{
	MODIFY_WORKRESULT_ID = 0,
	MODIFY_WORKRESULT_NAME,
	MODIFY_WORKRESULT_UNIQUE,
	MODIFY_WORKRESULT_OFFICE,
	MODIFY_WORKRESULT_POST,
	MODIFY_WORKRESULT_STAFF,
	MODIFY_WORKRESULT_WORKDATE,
	MODIFY_WORKRESULT_WEEKOFDAY,
	MODIFY_WORKRESULT_SHIFT,
	MODIFY_WORKRESULT_IN,
	MODIFY_WORKRESULT_OUT,
	MODIFY_WORKRESULT_LATE,
	MODIFY_WORKRESULT_LACK,
	MODIFY_WORKRESULT_WT1IN,
	MODIFY_WORKRESULT_WT1OUT,
	MODIFY_WORKRESULT_WT1LATE,
	MODIFY_WORKRESULT_WT1LACK,
	MODIFY_WORKRESULT_WT1TIME,
	MODIFY_WORKRESULT_WT2IN,
	MODIFY_WORKRESULT_WT2OUT,
	MODIFY_WORKRESULT_WT2LATE,
	MODIFY_WORKRESULT_WT2LACK,
	MODIFY_WORKRESULT_WT2TIME,
	MODIFY_WORKRESULT_WT3IN,
	MODIFY_WORKRESULT_WT3OUT,
	MODIFY_WORKRESULT_WT3LATE,
	MODIFY_WORKRESULT_WT3LACK,
	MODIFY_WORKRESULT_WT3TIME,
	MODIFY_WORKRESULT_WT4IN,
	MODIFY_WORKRESULT_WT4OUT,
	MODIFY_WORKRESULT_WT4LATE,
	MODIFY_WORKRESULT_WT4LACK,
	MODIFY_WORKRESULT_WT4TIME,
	MODIFY_WORKRESULT_WT5IN,
	MODIFY_WORKRESULT_WT5OUT,
	MODIFY_WORKRESULT_WT5LATE,
	MODIFY_WORKRESULT_WT5LACK,
	MODIFY_WORKRESULT_WT5TIME,
	MODIFY_WORKRESULT_WT6IN,
	MODIFY_WORKRESULT_WT6OUT,
	MODIFY_WORKRESULT_WT6LATE,
	MODIFY_WORKRESULT_WT6LACK,
	MODIFY_WORKRESULT_WT6TIME,
	MODIFY_WORKRESULT_MONEY,
	MODIFY_WORKRESULT_MODIFY,
	MODIFY_WORKRESULT_REMARK
};

/////////////////////////////////////////////////////////////////////////////
// CModifyWorkResultDlg dialog
#include "GridCtrl/GridCtrl.h"

class CModifyWorkResultDlg : public CDialog
{
// Construction
public:
	CModifyWorkResultDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void CreateDefaultOutputConfig();
	void LoadUseOutputConfig();
	void SaveUseOutputConfig();
	void RefreshListLayout();
	CString GetContentString(BYTE idx, stWorkResult wr);
	long SetGridColumnProperty(BYTE defIndex);
	bool AddQueryForModifyContent(int nRow, int nCol, CString& strQuery);
	bool ReloadGridItem(int nRow, long uid, LPCSTR strDate);


// Dialog Data
	int	colUserID, colWorkDate, colModify;
	int colWorkIn, colWorkOut;

	int m_nColEdit;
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

	//{{AFX_DATA(CModifyWorkResultDlg)
	enum { IDD = IDD_MODIFY_WORK_RESULT };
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
	//{{AFX_VIRTUAL(CModifyWorkResultDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CModifyWorkResultDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtOutputConfig();
	afx_msg void OnBtSave();
	afx_msg void OnBtProcess();
	//}}AFX_MSG
    afx_msg void OnGridEndEdit(NMHDR *pNotifyStruct, LRESULT* pResult);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MODIFYWORKRESULTDLG_H__3984D200_DAB9_4F49_A9F7_AA9E7BAB9241__INCLUDED_)

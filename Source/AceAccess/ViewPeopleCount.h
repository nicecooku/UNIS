#if !defined(AFX_VIEWPEOPLECOUNT_H__92EBCCD5_FBCE_4B88_B780_445BB3C3B873__INCLUDED_)
#define AFX_VIEWPEOPLECOUNT_H__92EBCCD5_FBCE_4B88_B780_445BB3C3B873__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewPeopleCount.h : header file
//

#ifdef _PEOPLE_COUNT

#include "resource.h"
//#include "ListCtrlEx.h"
#include "ListCtrlView.h"
#include "PeopleCountTabCtrl.h"
#include "StaticViewTitle.h"
#include "Graph.h"
#include "GraphSeries.h"
/////////////////////////////////////////////////////////////////////////////
// CViewPeopleCount form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

enum {
	TAB_REALTIME_CHART = 0,
	TAB_VISITOR_TREND,
	TAB_ANNUAL_TREND,
	TAB_ANNUAL_COMPARISON,
	TAB_BRANCH_COMPARISON,
	TAB_SUMMARY_CHART,
	TAB_PERIOD_SUMMARY_CHART,
	TAB_RAW_DATA,
	TAB_ROI,

};

class CViewPeopleCount : public CFormView
{
public:
	CViewPeopleCount();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewPeopleCount)
		
	CPeopleCountTabCtrl	m_tabCtrl;
	//CGraph*			m_pGraphData;
	//BOOL			m_GraphComplete;
	CStatusBar*		m_ctlmsg;
	CTime			m_BaseDate;
	long			m_nColumnNum;

	
	int		after_initial;
	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_fnwork;						long l_fnwork;
	long	d_fnmeal;						long l_fnmeal;
	long	d_fnschool;						long l_fnschool;
	char    d_version[SIZE_VERSION+1];		long l_version;
	char	d_office[SIZE_OFFICE_CODE+1];			long l_office;
	char	d_place[SIZE_PLACE+1];			long l_place;
	char	d_ipaddr[SIZE_IPADDR+1];		long l_ipaddr;
	long	d_passback;						long l_passback;
	char	d_areain[SIZE_CODE4+1];			long l_areain;
	char	d_areaout[SIZE_CODE4+1];		long l_areaout;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	long	d_index;						long l_index;
	long	d_zone;							long l_zone;
	char	d_zonename[SIZE_NAME+1];		long l_zonename;	
//	int		m_nRoiReceiveedCount;

// Form Data
public:
	//{{AFX_DATA(CViewPeopleCount)
	enum { IDD = IDD_VIEW_PEOPLE_COUNT };
	CMonthCalCtrl	m_ctlCalendar;
	CButton	m_btnDate;
	CListCtrlView		m_lcterminal;
	CButton			m_btnApply;
	CStaticViewTitle	m_stViewTitle;
	//}}AFX_DATA

// Attributes
public:

// Operations
public:
	void ResetColumn_Zone();
	void InitializeListData(void);
	
	void RefreshTabData(int Index);
	void RefreshControls();
	void InitializeData();
	void ResetColumn_Terminal();
	bool IsAbleBranch(CString branchCode);

	// 단말기가 매장일때
	/*
	bool InsertViewItemWithID(long id);
	bool ModifyViewItemWithID(long id);
	bool DeleteViewItemWithID(long id);
	*/
	bool TerminalInfoChanged(TERMINAL_PEOPLE_COUNT_INFO* pTerminalInfo, long ChangedType);

	bool InsertViewItemWithID(CString strCode, CString strName);
	bool ModifyViewItemWithID(CString strCode, CString strName);
	bool DeleteViewItemWithID(CString strCode, CString strName);
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewPeopleCount)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	virtual void OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnEndPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual BOOL OnPreparePrinting(CPrintInfo* pInfo);
	virtual void OnPrint(CDC* pDC, CPrintInfo* pInfo);
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewPeopleCount();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewPeopleCount)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnDestroy();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnFilePrint();
	afx_msg void OnBtApply();
	afx_msg void OnClickLcBranch(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtChangeDate();
	afx_msg void OnSelchangeCalendar(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnSelectCalendar(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
private:
	void RefreshBranchInfo(CString strCode);
};

#endif //_PEOPLE_COUNT

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWPEOPLECOUNT_H__92EBCCD5_FBCE_4B88_B780_445BB3C3B873__INCLUDED_)

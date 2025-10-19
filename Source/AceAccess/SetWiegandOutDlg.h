#if !defined(AFX_SETWIEGANDOUTDLG_H__A93BA06D_79FC_4C84_9FAC_B58F35CD6F5F__INCLUDED_)
#define AFX_SETWIEGANDOUTDLG_H__A93BA06D_79FC_4C84_9FAC_B58F35CD6F5F__INCLUDED_

#define	NONE_SELECT		-1
#define	TITLE_NONE		""
#define	TITLE_SITE		"S"
#define	TITLE_DATA		"D"
#define	TITLE_FIX0		"0"
#define	TITLE_FIX1		"1"
#define	TITLE_ODD		"O"
#define	TITLE_EVEN		"E"
#define	TITLE_CHECK		"V"

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetWiegandOutDlg.h : header file
//
#include "SubBtnMask.h"
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CSetWiegandOutDlg dialog
class CSetWiegandOutDlg : public CDialog
{
// Construction
public:
	CSetWiegandOutDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool InitializeData();
	bool RefreshData(LPCSTR = "");
	void MakeMaskItem();
	long CreateMaskItemWnd(CSubBtnMask** pItem, long idx, UINT stControl, long side, SIZE sz, DWORD dwStyle, CFont *pFont);
	void EnableMaskItem(long enableCount);
	void EnableParityControl(BOOL bFlag);
	void SetFieldItemFormat(long idxItem);
	void GetFieldItemFormat(long idxItem);
	void GetBitMask(BYTE *pBitMask);
	void SetBitMask(BYTE *pBitMask);
	bool GetWiegandFormatData();
	void SetWiegandFormatData();

// Dialog Data
	bool	bWaitResponse;
	long	m_ClientID;
	long	m_TerminalID;

	stWiegandOut		wo;
	COLORREF	clrUndefined;
	long	m_nCountItem;
	long	m_nSelectMenu;
	long	m_nSelectField;
	long	m_nSelectParity;

	CSubBtnMask	*pItemMenu[6];
	CSubBtnMask *pItemField[128];
	CSubBtnMask *pItemParity[128];
	stWiegandParity		parityData[128];

	//{{AFX_DATA(CSetWiegandOutDlg)
	enum { IDD = IDD_SET_WIEGAND_OUT };
	CStatic	m_stMsg;
	CListCtrlEx	m_lcList;
	CXPGroupBox	m_frSetParity;
	CXPGroupBox	m_frSetField;
	CXPGroupBox	m_frFieldType;
	CXPGroupBox	m_frBasic;
	CXPGroupBox	m_frInputInfo;
	CSubBtnMask	m_btnFix1;
	CSubBtnMask	m_btnFix0;
	CSubBtnMask	m_btnData;
	CSubBtnMask	m_btnSite;
	CSubBtnMask	m_btnEven;
	CSubBtnMask	m_btnOdd;
	CSubBtnMask	m_btnUnused;
	CString	m_sCustom;
	int		m_nPortState;
	int		m_nBitLength;
	CString	m_sCode;
	CString	m_sName;
	DWORD	m_nIntervalTime;
	DWORD	m_nWidthTime;
	CString	m_sTerminal;
	UINT	m_nSiteCode;
	UINT	m_nFailData;
	int		m_nSendFail;
	int		m_nBypass;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetWiegandOutDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetWiegandOutDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnSelchangeCbCustom();
	afx_msg void OnSelchangeCbBitLength();
	afx_msg void OnClickDownMaskControl(WPARAM wParam, LPARAM lParam);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtRegist();
	afx_msg void OnBtModify();
	afx_msg void OnBtDelete();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtReadFromTerminal();
	afx_msg void OnBtSendToTerminal();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnSelchangeCbSendFail();
	//}}AFX_MSG
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETWIEGANDOUTDLG_H__A93BA06D_79FC_4C84_9FAC_B58F35CD6F5F__INCLUDED_)

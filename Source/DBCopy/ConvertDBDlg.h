// ConvertDBDlg.h : header file
//

#if !defined(AFX_CONVERTDBDLG_H__70E6E997_3C9E_4902_9FB3_5BA9D6E58647__INCLUDED_)
#define AFX_CONVERTDBDLG_H__70E6E997_3C9E_4902_9FB3_5BA9D6E58647__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "../../Inc/UCBioAPI.h"
#include "../../Inc/UCBioAPI_Export.h"

// Binary Data Size
#define SIZE_FINGER			20000	// 지문 정보 최대 크기
#define SIZE_PICTURE		   30000	// 사진 정보 최대 크기



/////////////////////////////////////////////////////////////////////////////
// CConvertDBDlg dialog

void CopyToEmployee(HWND hWnd);
void CopyToVisitor(HWND hWnd);
void CopyToTerminal(HWND hWnd);
void CopyToEnter(HWND hWnd);
void CopyToOffice(HWND hWnd);
void CopyToPost(HWND hWnd);
void CopyToStaff(HWND hWnd);
void CopyToConfig(HWND hWnd);

class CConvertDBDlg : public CDialog
{
// Construction
public:
	void ConvertTTerminal(); 
	void ConvertTEnter();
   int GetFingerID(int index, int* pFpname);

	CConvertDBDlg(CWnd* pParent = NULL);	// standard constructor

   UCBioAPI_HANDLE	m_hUCBioAPI;
   BOOL              m_bStartFlag;
   BOOL              m_bSkipFlag;

// Dialog Data
	//{{AFX_DATA(CConvertDBDlg)
	enum { IDD = IDD_CONVERTDB_DIALOG };
	CListBox	m_ctlLog;
	BOOL	m_bEnter;
	BOOL	m_bTerminal;
	BOOL	m_bVisitor;
	BOOL	m_bUser;
	BOOL	m_bOffice;
	BOOL	m_bPost;
	BOOL	m_bStaff;
	BOOL	m_bConfig;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CConvertDBDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

public:
	CWinThread * m_pThd;

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CConvertDBDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnBtnEnd();
	afx_msg UINT OnNcHitTest(CPoint point);
	afx_msg void OnBtnStart();
	afx_msg LRESULT OnThreadMessage(WPARAM wp, LPARAM lp);
	afx_msg void OnDestroy();
	afx_msg void OnBtSelectall();
	afx_msg void OnBtCancelall();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CONVERTDBDLG_H__70E6E997_3C9E_4902_9FB3_5BA9D6E58647__INCLUDED_)

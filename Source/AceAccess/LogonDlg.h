#if !defined(AFX_LOGONDLG_H__E04ACF85_BCA0_4FBB_A556_C4744DC03C81__INCLUDED_)
#define AFX_LOGONDLG_H__E04ACF85_BCA0_4FBB_A556_C4744DC03C81__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogonDlg.h : header file
//


	#include "memdc.h"
	#include <gdiplus.h>
	using namespace Gdiplus;
	#pragma comment(lib, "gdiplus.lib")

#include "xSkinButton.h"
/////////////////////////////////////////////////////////////////////////////
// CLogonDlg dialog


class CLogonDlg : public CDialog
{
// Construction
public:
	void SetLoadImage();
	int GetThemeType();
	//COLORREF	m_clrBk1, m_clrBk2;
	CBrush m_nullBrush;
	GdiplusStartupInput  gdiplusStartupInput;
	ULONG_PTR			gdiplusToken;

	CRect m_rtTop;
	CRect m_rtLeft;
	CRect m_rtRight;
	CRect m_rtBottom;

	BOOL m_bLoad;
	CBitmap m_frmLeftOfTitle, m_frmCenterOfTitle, m_frmRightOfTitle;	//타이틀에 쓰일 비트맵 이미지
	BITMAP	m_bmLeftOfTitle, m_bmCenterOfTitle, m_bmRightOfTitle;		//타이틀에 쓰일 비트맵 이미지 정보

	int m_x, m_y;
	BOOL m_IsUseXPTheme;

	long RestChangePasswdDay(char* lastUDate);
	char m_szMustChangePwd[2];
	long m_nWrongCount;
	long m_nLogonLocked;
	BOOL SaveLogonHistory(BOOL IsPasswordOK);
	CLogonDlg(CWnd* pParent = NULL);   // standard constructor
	CDatabase*	m_pdb;
	BYTE		m_fpdata[400];
	CByteArray  m_fpimage;
	void RefreshControls();	//by_sohn_20080710

	long	startID;	// 시작ID(-1:최초, 그외:활성화)
	long	logonType;	// 1:접속, 4:활성화;
	char	d_badmin[2];
	char	d_pwd[SIZE_PASSWORD+1];
	long	l_pwd, l_badmin;
	long    d_padmin, l_padmin;
	short   d_group; long l_group;
    char    d_userID[SIZE_UNIQUEID];  // 피플카운트 ID 텍스트 가능하게 변경

// Dialog Data
	//{{AFX_DATA(CLogonDlg)
	enum { IDD = IDD_LOGON };
//	CStatic	m_ctmsg;
	CxSkinButton	m_ch_Master;
	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;
	CString	m_id;
	CString	m_pwd;
	BOOL	m_master;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogonDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogonDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnChMaster();
	afx_msg void OnBtOk();
	afx_msg void OnBtCancel();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual void OnOK();
	virtual void OnCancel();
	afx_msg void OnPaint();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGONDLG_H__E04ACF85_BCA0_4FBB_A556_C4744DC03C81__INCLUDED_)

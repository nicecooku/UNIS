#if !defined(AFX_DURESSINFODLG_H__C47BF893_BBAC_4D03_88AF_05D24B0E8310__INCLUDED_)
#define AFX_DURESSINFODLG_H__C47BF893_BBAC_4D03_88AF_05D24B0E8310__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DuressInfoDlg.h : header file
//

#include "xSkinButton.h"
/////////////////////////////////////////////////////////////////////////////
// CDuressInfoDlg dialog

class CDuressInfoDlg : public CDialog
{
public:
	BYTE*	m_pDuressfinger;	// 부모 윈도우의 데이터값. 
	UCBioAPI_FIR_TEXTENCODE*   m_pCurFIR;			// 부모 윈도우의 데이터값.

	BYTE	m_duressfinger[10];				long l_duressfinger;	//협박지문 설정 인덱스
	long	m_nUid;													//사용자 ID
	long	d_iswidechar;					long l_iswidechar;	
	BYTE	d_textfir[SIZE_FINGER+1];		long l_textfir;
	

// Construction
public:
	void RefreshControls();
	void GetFingerInfo();
	CDuressInfoDlg(long nUID, CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CDuressInfoDlg)
	enum { IDD = IDD_DURESS_INFO };
	CxSkinButton	m_imgFp[10];
	CStatic			m_imgBackground;
	// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDuressInfoDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDuressInfoDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DURESSINFODLG_H__C47BF893_BBAC_4D03_88AF_05D24B0E8310__INCLUDED_)

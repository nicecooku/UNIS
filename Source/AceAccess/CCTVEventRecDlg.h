#if !defined(AFX_CCTVRECVIEWERDLG_H__DE3741EC_9F3E_4E83_A50D_7576F3F0C2A4__INCLUDED_)
#define AFX_CCTVRECVIEWERDLG_H__DE3741EC_9F3E_4E83_A50D_7576F3F0C2A4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVEventRecDlg.h : header file
//

#ifdef _NVR

/////////////////////////////////////////////////////////////////////////////
// CCCTVEventRecDlg dialog

#define PLAYSTART	1
#define PLAYRUNNING	2

#include "ImageButton.h"
#include "./CCTVRes/BitmapSlider.h"
#include "../Common/Nvr/UnionNvcApi.h"

class CMainFrame;
class CCCTVEventRecDlg : public CDialog
{
	friend class CMainFrame;

	COleDateTime m_sDate;
	BOOL m_bInit;
	
	CWnd*			m_pParent;
	int	m_nYear;
	int m_nMonth;
	int m_nDay;
	int m_nHour;
	int m_nMinute;
	int m_nSecond;
	int m_nPre1;
	int m_nPre2;
	int m_nPre3;
	int m_nPre4;
	int m_nMaxPre;
	int m_nMaxPost;
	BOOL m_bPlay;

	BOOL m_bPause;

	CBrush m_TextBrush;
	CBrush m_backBrush;
	CBrush m_screenBrush;
// Construction
public:
	
	void BtnStatus(int nState);

	BOOL m_bPlayback;
	CWnd *m_pView1;
	CWnd *m_pView2;
	CWnd *m_pView3;
	CWnd *m_pView4;

//	void StopRecPlay();
	int m_nExpandChannel;
	BOOL m_bSliderClick;
	void PlayTimeText(int nPlayValue);
	void TestSize();

	int m_nOldPlayValue;
	int m_nPlayValue;

	void StartPlay();
	//afx_msg void OnBtnRecstop(BOOL bInit = TRUE);
	BOOL m_bStopFlag;

	void DisplayWindow();
	void InitData(int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond, int nPre1, int nPre2, int nPre3, int nPre4, int nMaxPre = 15, int nMaxPost = 15);
	CCCTVEventRecDlg(CWnd* pParent = NULL);   // standard constructor
	static void CALLBACK EndofPlaybackWrap();
	void Run();
// Dialog Data
	//{{AFX_DATA(CCCTVEventRecDlg)
	enum { IDD = IDD_CCTV_RECVIEWER };
	CStatic	m_ctl_Picture4;
	CStatic	m_ctl_Picture3;
	CStatic	m_ctl_Picture2;
	CImageButton	m_ctl_BtnFull;
	CImageButton	m_ctl_BtnExit;
	CImageButton	m_ctl_BtnPause;
	CImageButton	m_ctl_BtnStop;
	CImageButton	m_ctl_BtnPlay;
	CBitmapSlider	m_ctl_Slider;	
	CStatic	m_ctl_Picture1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVEventRecDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCCTVEventRecDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnBtnExit();
	afx_msg void OnBtnFull();
	afx_msg void OnDestroy();
	afx_msg void OnPicture();
	afx_msg void OnPaint();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnBtnRecplay();
//	afx_msg void OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
	afx_msg void OnBtnPause();
	afx_msg void OnBtnRecstop();
	//}}AFX_MSG
	afx_msg LRESULT OnBitmapSliderMoved(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnBitmapSliderMoving(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif	// _NVR

#endif // !defined(AFX_CCTVRECVIEWERDLG_H__DE3741EC_9F3E_4E83_A50D_7576F3F0C2A4__INCLUDED_)

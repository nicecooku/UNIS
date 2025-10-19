#if !defined(AFX_CCTVFULLSCREENDLG_H__50D9E628_1BC6_4DE0_8BD6_4353C88EC75C__INCLUDED_)
#define AFX_CCTVFULLSCREENDLG_H__50D9E628_1BC6_4DE0_8BD6_4353C88EC75C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVFullScreenDlg.h : header file
//

#ifdef _NVR
/////////////////////////////////////////////////////////////////////////////
// CCCTVFullScreenDlg dialog

#include "../Common/Nvr/UnionNvcApi.h"

class CCCTVFullScreenDlg : public CDialog
{
// Construction
public:
	int m_cxScreen;
	int m_cyScreen;

	CWnd *m_pParent;
	int m_nYear;
	int m_nMonth;
	int m_nDay;
	int m_nHour;
	int m_nMinute;
	int m_nSecond;
	int m_nPre;
	int m_nPost;

	int m_nMode;	// 0: Live, 1: RecViewer, 2: FullRecViewer
	void ExitFullMode();

	CCCTVFullScreenDlg(int nMode, int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond, int nPre = 15, int nPost = 15, CWnd* pParent = NULL);   // standard constructor
	static void CALLBACK EndofPlaybackWrap();
	BOOL StartLive(BOOL bRestart = TRUE);
// Dialog Data
	//{{AFX_DATA(CCCTVFullScreenDlg)
	enum { IDD = IDD_CCTV_FULLSCREEN };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVFullScreenDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	CBrush m_backBrush;
	
	// Generated message map functions
	//{{AFX_MSG(CCCTVFullScreenDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif	 // _NVR

#endif // !defined(AFX_CCTVFULLSCREENDLG_H__50D9E628_1BC6_4DE0_8BD6_4353C88EC75C__INCLUDED_)

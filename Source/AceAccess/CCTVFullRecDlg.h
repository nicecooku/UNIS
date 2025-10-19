#if !defined(AFX_CCTVFULLRECDLG_H__EB31095F_A011_462F_94E2_AB4578898896__INCLUDED_)
#define AFX_CCTVFULLRECDLG_H__EB31095F_A011_462F_94E2_AB4578898896__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVFullRecDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CCCTVFullRecDlg dialog

#include "ImageButton.h"
#include "RulerSliderEx.h"
#include "./Controls/RectBar.h"
#include "./Controls/MyCalendar.h"

//#define CALENDAR_BACKCOLOR	RGB(255, 255, 210)
#define CALENDAR_BACKCOLOR	RGB(45, 45, 45)


class CCCTVFullRecDlg : public CDialog
{
// Construction
	CMyCalendar	m_Calendar;
	RECORD_FILEINFO m_recordFileInfo;
	
	BYTE			m_HourZone[60];
	BYTE			m_MinuteZone[90];
	int				m_MaxHourSlider;
	int				m_MaxMinuteSlider;
	int			m_nSecond;
	CBrush	m_backBrush;
	CBrush  m_TextBrush;
	CBrush	m_TimerBrush;
	SYSTEMTIME m_NVRBeginTime;
	SYSTEMTIME m_NVREndTime;
	SYSTEMTIME m_SelectDate;
public:
	void SetMinuteTimeLine(BYTE (*pMin)[60]);
	void SetHourTimeLine(BYTE (*pHour)[24]);
	void GetTime(int Pos, BYTE *Time);

	CWnd *m_pView1;
	CWnd *m_pView2;
	CWnd *m_pView3;
	CWnd *m_pView4;

	void SetSliderPosition(int nValue, BOOL bApply);
	void RefreshControls();
	int m_nExpandChannel;
	void ControlSize();
	int m_nMaxRange;
	int m_nPlayValue;
	void BtnStatus(int nStatus);
	BOOL m_bPause;
	BOOL m_bPlayback;
	void StartPlay();
	BOOL CheckValidDate();
	void GetRecFilePeriod(int nMode);
	CCCTVFullRecDlg(CWnd* pParent = NULL);   // standard constructor
	static void CALLBACK EndofPlaybackWrap();

// Dialog Data
	//{{AFX_DATA(CCCTVFullRecDlg)
	enum { IDD = IDD_CCTV_FULLREC };
	CRectBar	m_Slider_Min;
	CRectBar	m_Slider_Hour;
//	CMonthCalCtrl	m_ctl_Calendar;
	CImageButton	m_ctl_BtnStop;
	CImageButton	m_ctl_BtnPlay;
	CImageButton	m_ctl_BtnPause;
	CImageButton	m_ctl_BtnFull;
	CImageButton	m_ctl_BtnClose;
	CStatic	m_ctl_Picture4;
	CStatic	m_ctl_Picture3;
	CStatic	m_ctl_Picture2;
	CStatic	m_ctl_Picture1;
	CTime	m_SelectTime;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVFullRecDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCCTVFullRecDlg)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnDestroy();
	afx_msg void OnSelectCtlCalendar(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtnPlay();
	afx_msg void OnBtnPause();
	afx_msg void OnBtnStop();
	afx_msg void OnBtnFull();
	afx_msg void OnBtnClose();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCtlCalendar(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnChangeSlider(WPARAM isMoving, LPARAM isTickdown);
	afx_msg void OnSelectSlider(WPARAM wParam, LPARAM nIndex);
	afx_msg void OnOutofmemoryProgress1(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnLButtonClickTick(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMonthCommand(WPARAM wParam, LPARAM lParam);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CCTVFULLRECDLG_H__EB31095F_A011_462F_94E2_AB4578898896__INCLUDED_)

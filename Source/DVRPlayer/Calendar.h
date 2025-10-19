#if !defined(AFX_CALENDAR_H__43A7E557_E9D8_4402_A37A_C9D5DBBD8010__INCLUDED_)
#define AFX_CALENDAR_H__43A7E557_E9D8_4402_A37A_C9D5DBBD8010__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// Calendar.h : header file
//
#include "dra_api.h"

#define COLOR_WHITE						RGB( 255, 255, 255 )
#define COLOR_IVORY						RGB( 240, 240, 232 )
#define COLOR_IVORYLINE					RGB( 200, 193, 164 )
#define COLOR_LBULEFRAME				RGB( 90, 168, 240 )
#define COLOR_DKBULE					RGB( 10, 88, 160 )
#define COLOR_LGRAY						RGB( 234, 234, 234 )
#define COLOR_MGRAY						RGB( 217, 217, 217 )
#define COLOR_DGRAY						RGB( 118, 118, 118 )
#define COLOR_DARK						RGB( 50, 50, 50 )
#define COLOR_SCH						RGB( 100, 200, 100 )
#define COLOR_EVT						RGB( 200, 100, 100 )
#define COLOR_SCHALL					RGB( 100, 100, 200 )

#define WM_DB_DOWNLOAD_ITEM				(WM_USER+0x402)

/////////////////////////////////////////////////////////////////////////////
// CCalendar window
#define MONTHDAY_CNT	( 7 * 6 )
enum
{
	CALCLK_MONTH = 40000,
	CALCLK_DAY
};

class CCalendar : public CStatic
{
private:
	BOOL	m_bLeft;
	BOOL	m_bRight;
// Construction
public:
	CCalendar();
	dra_search_t *search;

// Attributes
public:
	BOOL		m_IsVisible;
	HWND		m_hParent;

	SYSTEMTIME	m_selday;
	int			m_MonthDayCnt[13];
	BYTE		m_Day[MONTHDAY_CNT];
	BYTE		m_specialday[MONTHDAY_CNT];
	CString		m_strday[7];
	BOOL		m_bViolet;
// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCalendar)
	//}}AFX_VIRTUAL

// Implementation
public:
	SYSTEMTIME* Get_DateTime();
	void Init_Calendar();
	void DelSpecialday(int day);
	void SetSpecialday(int day);
	int DayofWeek(unsigned int year, unsigned int month);
	void SetMonthofDays(unsigned int year, unsigned int month);
	void Set_Show(BOOL bshow);
	void Set_Resize(int sx, int sy, int cx, int cy);
	BOOL IsVisible();
	BOOL Create(RECT rect, CWnd *parent, int id);
	virtual ~CCalendar();

	// Generated message map functions
protected:
	//{{AFX_MSG(CCalendar)
	afx_msg void OnPaint();
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CALENDAR_H__43A7E557_E9D8_4402_A37A_C9D5DBBD8010__INCLUDED_)

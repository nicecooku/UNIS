// Calendar.cpp : implementation file
//

#include "stdafx.h"
#include "resource.h"
#include "Calendar.h"
//#include "MsgDlg.h"
//#include "DayDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define TEST_SDK


/////////////////////////////////////////////////////////////////////////////
// CCalendar

CCalendar::CCalendar()
{
	int		nData[13] = {0,31,28,31,30,31,30,31,31,30,31,30,31};
	memcpy( m_MonthDayCnt, nData, 13 * sizeof(int) );
	m_strday[0]	= "Sun";
	m_strday[1]	= "Mon";
	m_strday[2]	= "Tue";
	m_strday[3]	= "Wen";
	m_strday[4]	= "Thu";
	m_strday[5]	= "Fri";
	m_strday[6]	= "Sat";
	GetLocalTime( &m_selday );
	m_bViolet = FALSE;
	search = NULL;
}

CCalendar::~CCalendar()
{
}


BEGIN_MESSAGE_MAP(CCalendar, CStatic)
	//{{AFX_MSG_MAP(CCalendar)
	ON_WM_PAINT()
	ON_WM_LBUTTONUP()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCalendar message handlers

BOOL CCalendar::Create(RECT rect, CWnd *parent, int id)
{
	DWORD	dwstyle = WS_CHILD | WS_VISIBLE | SS_NOTIFY;

	if( !CStatic::Create( NULL, dwstyle, rect, parent, id ) )
		return FALSE;

	m_hParent	= parent->m_hWnd;
	m_IsVisible	= TRUE;
	SetMonthofDays( m_selday.wYear, m_selday.wMonth );

	return TRUE;
}

BOOL CCalendar::IsVisible()
{
	return m_IsVisible;
}

void CCalendar::Set_Resize(int sx, int sy, int cx, int cy)
{
	MoveWindow( sx, sy, cx, cy );
}

void CCalendar::Set_Show(BOOL bshow)
{
	ShowWindow(bshow);
	m_IsVisible	= bshow;
}

void CCalendar::SetMonthofDays(unsigned int year, unsigned int month)
{
	memset(m_Day,0,sizeof(m_Day));
	memset(m_specialday,0,sizeof(m_specialday));

	m_selday.wDayOfWeek = DayofWeek(year,month);
	if(m_selday.wDayOfWeek == 7)
		m_selday.wDayOfWeek = 0;

	for(int i=0; i<m_MonthDayCnt[month]; i++)
	{
		m_Day[m_selday.wDayOfWeek+i] = i+1;
	}

	m_bLeft = FALSE;
	m_bRight = FALSE;


	if (search)
	{
		long nMonth = dra_search_num_month(search);
		int m;
		for (m=0; m<nMonth; m++)
		{
			int year, month, date_cnt[32];
			memset(date_cnt, 0, 32*sizeof(long));
			if (dra_search_get_month(search, m, &year, &month, date_cnt) == 0)
			{
				if (year < m_selday.wYear || (year==m_selday.wYear && month<m_selday.wMonth))
				{
					m_bLeft = TRUE;
				}
				if (year > m_selday.wYear || (year==m_selday.wYear && month>m_selday.wMonth))
				{
					m_bRight = TRUE;
				}

				if (year==m_selday.wYear && month==m_selday.wMonth)
				{
					int d;
					for (d=0; d<32; d++)
					{
						int c;
						for (c=0; c<date_cnt[d]; c++)
						{
							SetSpecialday(d);
						}
					}
				}
			}
		}
		
	}

}

int CCalendar::DayofWeek(unsigned int year, unsigned int month)
{
	// ********************************************************** //
	//	입력한 년도의 입력한 달(month)을 찾아 그 달의 시작요일을 
	//	반환해주는 함수(function)  
	// ********************************************************** //
	unsigned int nIndex= 0, nTotalday= 0, nTotalmonth= 0, nTotal= 0;
	nIndex= 1;
	while( nIndex < year )
	{
		// nIndex를 0이 아닌 1부터 시작한 이유는???
		// 해가 0년부터 시작되지 않고 1부터 시작되었기 때문입니다.
		if( (nIndex%4)==0 && (nIndex%100)!=0 || (nIndex%400)==0 )
		{
			nTotalday += 366;	
			// 윤달
		}
		else
		{
			nTotalday += 365;
		}

		nIndex++;
	}

	if( (year%4)==0 && (year%100)!=0 || (year%400)==0 )
	{
		m_MonthDayCnt[2]= 29;
		// 윤달
	}
	else
		m_MonthDayCnt[2] = 28;


	nIndex= 0;
	while( nIndex < month )
	{
		nTotalmonth += m_MonthDayCnt[nIndex];
		nIndex++;
	}

	nTotal= ((nTotalday + nTotalmonth) % 7)+1;
	// 날짜는 0부터 시작하지 않기때문에... 끝에 +1을 해줌
	if(nTotal > 7)
		nTotal= 0;	

	return nTotal;
}

void CCalendar::SetSpecialday(int day)
{
	for(int i=0; i<MONTHDAY_CNT; i++)
	{
		if(m_Day[i] == day)
		{
//			m_specialday[i] = day;
			m_specialday[i]++;
			break;
		}			
	}

	InvalidateRect(NULL, FALSE);
}

void CCalendar::DelSpecialday(int day)
{
	for(int i=0; i<MONTHDAY_CNT; i++)
	{
		if(m_Day[i] == day)
		{
			m_specialday[i] = 0;
			break;
		}			
		if (day < 0)
		{
			m_specialday[i] = 0;
		}
	}

	InvalidateRect(NULL, FALSE);
}

void CCalendar::Init_Calendar()
{
	memset( m_specialday, 0, sizeof(m_specialday) );

	SetMonthofDays(m_selday.wYear,m_selday.wMonth);

	InvalidateRect(NULL);
}

void CCalendar::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	int		h_cy, b_cy, sx, sy, cx, cy;
	LOGFONT	lf;
	COLORREF	ret, sel;
	RECT	rect_tmp;
	CDC		memDC;
	CBitmap	bm_back, *bm_old;
	CRect	rect, d_rect;
	CBrush	br_white, br_dk, br_shadow, br_sel;
	CFont	h_font, t_font, b_font, *old_font;
	
	
	lf.lfHeight=50;
	lf.lfWidth=0;
	lf.lfEscapement=0;
	lf.lfOrientation=0;
	lf.lfWeight=0;
	lf.lfItalic=0;
	lf.lfUnderline=0;
	lf.lfStrikeOut=0;
	lf.lfCharSet=ANSI_CHARSET;
	lf.lfOutPrecision=0;
	lf.lfClipPrecision=0;
	lf.lfQuality=0;
	lf.lfPitchAndFamily=0;
	strcpy(lf.lfFaceName,"Micro soft sansharif");
	
	GetClientRect(&rect);
	h_cy	= rect.Height() / 6;
	b_cy	= ( rect.Height() - h_cy ) / 7;
	lf.lfHeight	= (LONG)( h_cy - (h_cy*0.2) );
	lf.lfWeight	= 700;
	h_font.CreateFontIndirect(&lf);

	lf.lfHeight	= (LONG)( b_cy - (b_cy*0.2) );
	lf.lfWeight	= 700;
	t_font.CreateFontIndirect(&lf);

	lf.lfHeight	= (LONG)( b_cy - (b_cy*0.2) );
	lf.lfWeight	= 400;
	b_font.CreateFontIndirect(&lf);
	
	memDC.CreateCompatibleDC(&dc);
	bm_back.CreateCompatibleBitmap( &dc, rect.Width(), rect.Height() );
	bm_old	= (CBitmap*)memDC.SelectObject(&bm_back);
	br_white.CreateSolidBrush(COLOR_WHITE);
	br_dk.CreateSolidBrush(COLOR_DGRAY);
	br_shadow.CreateSolidBrush(COLOR_DARK);
	br_sel.CreateSolidBrush(COLOR_LBULEFRAME);

	memDC.FillRect( &rect, &br_white );

	// header
	SetRect( &rect_tmp, 2, 2, h_cy, h_cy - 3 );
	SetRect( &rect_tmp, rect.Width() - h_cy, 2, rect.Width(), h_cy - 3 );
	
	SetRect( &rect_tmp, 2, 2, rect.Width() - 3, h_cy - 3 );
	memDC.FillRect( &rect_tmp, &br_dk );
	old_font = (CFont*)memDC.SelectObject(&h_font);
	memDC.SetBkMode(TRANSPARENT);
	
	ret	= memDC.SetTextColor(COLOR_WHITE);
	CString	str;
	if (m_bLeft)
	{
		SetRect( &rect_tmp, 2, 2, h_cy, h_cy - 3 );
		str.Format("<");
		memDC.DrawText( str, &rect_tmp, DT_SINGLELINE| DT_CENTER | DT_VCENTER);
	}
	if (m_bRight)
	{
		SetRect( &rect_tmp, rect.Width() - h_cy, 2, rect.Width(), h_cy - 3 );
		str.Format(">");
		memDC.DrawText( str, &rect_tmp, DT_SINGLELINE| DT_CENTER | DT_VCENTER);
	}

	SetRect( &rect_tmp, 2, 2, rect.Width() - 3, h_cy - 3 );
	str.Format("%d  /  %d", m_selday.wYear, m_selday.wMonth );	
	memDC.DrawText( str, &rect_tmp, DT_SINGLELINE| DT_CENTER | DT_VCENTER);
	memDC.SetTextColor( ret );
	memDC.SelectObject(old_font);


	cx	= ( rect.Width() - ( 6 ) ) / 7;
	sx	= 6/2;

	cy	= b_cy;
	sy	= h_cy;
	old_font = (CFont*)memDC.SelectObject(&t_font);	
	for( int h = 0; h < 7; h++ )
	{
		d_rect.SetRect( sx + ( cx * h ), sy, 
			sx + ( cx * ( h + 1 ) ), sy + cy );
		ret	= memDC.SetTextColor(COLOR_DARK);
		memDC.DrawText( m_strday[h], &d_rect, DT_SINGLELINE| DT_CENTER | DT_VCENTER );
		memDC.SetTextColor( ret );
	}
	memDC.SelectObject(old_font);
	
#if 0	// 용도 모름
	CTime dtCur;
	DB_GetDayTime(dtCur);
#endif

	sy	= h_cy + b_cy;
	old_font = (CFont*)memDC.SelectObject(&b_font);	
	for( int v = 0; v < 6; v++ )
	{
		for( int h = 0; h < 7; h++ )
		{
			if( m_Day[(v*7)+h] != 0 )
			{
				d_rect.SetRect( sx + ( cx * h ), sy + ( cy * v ), 
								sx + ( cx * ( h + 1 ) ), sy + ( cy * ( v + 1 ) ) );
				
#if 0	// 용도 모름
				if (DB_Started())
				{
					if (m_selday.wDay==0 && dtCur.GetDay()==m_Day[(v*7)+h] && dtCur.GetYear()==m_selday.wYear && dtCur.GetMonth()==m_selday.wMonth )
					{
						dtCur.GetAsSystemTime(m_selday);
					}
				}
#endif

				if( m_selday.wDay == m_Day[(v*7)+h] )
					memDC.FillRect( &d_rect, &br_sel );
				str.Format( "%d", m_Day[(v*7)+h] );


				if( m_specialday[( v * 7) + h] == 0 )	sel = COLOR_DARK;
				else if (m_specialday[(v*7)+h] == 1) sel = RGB(255, 0, 0);
				else sel = RGB(0, 255, 0);
				ret	= memDC.SetTextColor(sel);
				memDC.DrawText( str, &d_rect, DT_SINGLELINE| DT_CENTER | DT_VCENTER );
				memDC.SetTextColor( ret );
			}
		}
	}	
	memDC.SelectObject(old_font);

	dc.BitBlt( 0, 0, rect.Width(), rect.Height(), &memDC, 0, 0, SRCCOPY );

	memDC.SelectObject(old_font);
	memDC.SelectObject(bm_old);
	bm_back.DeleteObject();
	memDC.DeleteDC();
	br_white.DeleteObject();
	br_dk.DeleteObject();
	br_sel.DeleteObject();
	h_font.DeleteObject();
	// Do not call CStatic::OnPaint() for painting messages
}

void CCalendar::OnLButtonUp(UINT nFlags, CPoint point) 
{
	CRect	rect, rect_left, rect_right, rect_b;
	int		h_cy, b_cy, sx, sy, cx, cy;
	
	GetClientRect( &rect );
	h_cy	= rect.Height() / 6;
	rect_left.SetRect( 2, 2, h_cy, h_cy - 3 );
	rect_right.SetRect( rect.Width() - h_cy, 2, rect.Width(), h_cy - 3 );

	if( m_bLeft==TRUE && PtInRect( &rect_left, point ) )
	{
		int nDays = m_selday.wYear*100 + m_selday.wMonth;
		int nDaysMin = 0;

		if (search)
		{
			int nMonth = dra_search_num_month(search);
			int m;
			for (m=0; m<nMonth; m++)
			{
				int year, month, date_cnt[32];
				if (dra_search_get_month(search, m, &year, &month, date_cnt) == 0)
				{
					int nCurDays = year*100 + month;
					if (nCurDays < nDays)
					{
						if (nDaysMin == 0)
							nDaysMin = nCurDays;
						nDaysMin = max(nDaysMin, nCurDays);
					}
				}
			}
		}
		InvalidateRect(NULL);
//		::SendMessage( m_hParent, WM_COMMAND, (WPARAM)ID_WND_CTRL_CALENDAR, (LPARAM)CALCLK_MONTH );
	}
	else if( m_bRight==TRUE && PtInRect( &rect_right, point ) )
	{
		int nDays = m_selday.wYear*100 + m_selday.wMonth;
		int nDaysMin = 0;
		if (search)
		{
			int nMonth = dra_search_num_month(search);
			int m;
			for (m=0; m<nMonth; m++)
			{
				int year, month, date_cnt[32];
				if (dra_search_get_month(search, m, &year, &month, date_cnt) == 0)
				{
					int nCurDays = year*100 + month;
					if (nCurDays > nDays)
					{
						if (nDaysMin == 0)
							nDaysMin = nCurDays;
						nDaysMin = min(nDaysMin, nCurDays);
					}
				}
			}
		}
		InvalidateRect(NULL);
//		::SendMessage( m_hParent, WM_COMMAND, (WPARAM)ID_WND_CTRL_CALENDAR, (LPARAM)CALCLK_MONTH );
	}

	b_cy	= ( rect.Height() - h_cy ) / 7;
	cx	= ( rect.Width() - ( h_cy ) ) / 7;
	cy	= b_cy;
	sx	= h_cy/2;
	sy	= h_cy + b_cy;
	for( int v = 0; v < 6; v++ )
	{
		for( int h = 0; h < 7; h++ )
		{
			//if( m_Day[(v*7)+h] != 0 )
			if( ( m_Day[(v*7)+h] != 0 ) && ( m_specialday[(v*7)+h] != 0 ) )
			{
				rect_b.SetRect( sx + ( cx * h ), sy + ( cy * v ), 
								sx + ( cx * ( h + 1 ) ), sy + ( cy * ( v + 1 ) ) );
				if( PtInRect( &rect_b, point ) )
				{

					if ((m_selday.wDay != m_Day[(v*7)+h] || m_specialday[(v*7)+h]>1))
					{
						if (search)
						{
							int date_cnt[32];
							int nth = dra_search_month_index(search, m_selday.wYear, m_selday.wMonth);
							int year, month;
							if (nth>=0 && dra_search_get_month(search, nth, NULL, NULL, date_cnt) == 0)
							{
								long mday = m_Day[(v*7)+h];
								long nCnt = date_cnt[mday];
								if (nCnt < 1)
								{
									MessageBox("No Data!!");
								}
								else if (nCnt == 1)
								{
//									CMsgDlg	m_wndMsg;
//									m_wndMsg.Create(IDD_DLG_MSG, AfxGetMainWnd());
//									m_wndMsg.ShowWindow(SW_SHOW);
//									m_wndMsg.SetMsg("Wait!!");
//									m_wndMsg.ShowWindow(SW_HIDE);
									dra_search_load_rei(search, m_selday.wYear, m_selday.wMonth, mday, 0);
								}
								else
								{
									char szTitle[100];
									sprintf(szTitle, "%d/%d/%d (%d)", 
										m_selday.wYear, m_selday.wMonth, mday, nCnt);
									CDayDlg	dlg(AfxGetMainWnd());
									int nIdx = dlg.DoModal(szTitle, nCnt);
//									CMsgDlg	m_wndMsg;
//									m_wndMsg.Create(IDD_DLG_MSG, AfxGetMainWnd());
//									m_wndMsg.ShowWindow(SW_SHOW);
//									m_wndMsg.SetMsg("Wait!!");
//									m_wndMsg.ShowWindow(SW_HIDE);
									dra_search_load_rei(search, m_selday.wYear, m_selday.wMonth, mday, nIdx);
								}
							}
						}
					}
					m_selday.wDay	= m_Day[(v*7)+h];
					InvalidateRect(NULL);

					
//					::SendMessage( m_hParent, WM_COMMAND, (WPARAM)ID_WND_CTRL_CALENDAR, (LPARAM)CALCLK_DAY );
				}
			}
		}
	}
	CStatic::OnLButtonUp(nFlags, point);
}

SYSTEMTIME* CCalendar::Get_DateTime()
{
	return &m_selday;
}

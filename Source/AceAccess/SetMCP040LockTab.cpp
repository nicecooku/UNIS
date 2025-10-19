// SetMCP040LockTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040LockTab.h"
#include "RulerSliderEx.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040LockTab dialog


CSetMCP040LockTab::CSetMCP040LockTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040LockTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040LockTab)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_type = 0;
	m_MaxSlider = 3;
	m_readerIndex=0;
	//ZeroMemory(m_scheduletmp, sizeof(m_scheduletmp));
	//ZeroMemory(m_scheduletype, sizeof(m_scheduletype));
	ZeroMemory(m_schedule, sizeof(mcp040_schedule)*4);
}


void CSetMCP040LockTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040LockTab)
	DDX_Control(pDX, IDC_DAY_PROG1, m_rDay[0]);
	DDX_Control(pDX, IDC_DAY_PROG2, m_rDay[1]);
	DDX_Control(pDX, IDC_DAY_PROG3, m_rDay[2]);
	DDX_Control(pDX, IDC_DAY_PROG4, m_rDay[3]);
	DDX_Control(pDX, IDC_DAY_PROG5, m_rDay[4]);
	DDX_Control(pDX, IDC_DAY_PROG6, m_rDay[5]);
	DDX_Control(pDX, IDC_DAY_PROG7, m_rDay[6]);
	DDX_Control(pDX, IDC_DAY_PROG8, m_rDay[7]);
	DDX_Control(pDX, IDC_DAY_PROG9, m_rDay[8]);
	DDX_Control(pDX, IDC_DAY_PROG10, m_rDay[9]);
	DDX_Control(pDX, IDC_CB_TYPE,	m_cbCopy);
	DDX_Control(pDX, IDC_PROGRESS1, m_LockSlider);
	DDX_Control(pDX, IDC_PROGRESS2, m_OpenSlider);	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040LockTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040LockTab)
	ON_WM_CTLCOLOR()
	ON_MESSAGE(WM_CHANGE_SLIDER, OnChangeSlider)
	ON_MESSAGE(WM_SELECT_SLIDER, OnSelectSlider)
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_CBN_SELCHANGE(IDC_CB_READER, OnSelchangeCbReader)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040LockTab message handlers

HBRUSH CSetMCP040LockTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CSetMCP040LockTab::RefreshControls()	//by_sohn_20080714
{	
	GetDlgItem(IDC_ST_READER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_DOORNUMBER));
	GetDlgItem(IDC_ST_SETLOCK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SETLOCK));
	GetDlgItem(IDC_ST_SETOPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SETOPEN));
	GetDlgItem(IDC_ST_STATEMENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_STATEMENT));

	GetDlgItem(IDC_ST_SUN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SUN));
	GetDlgItem(IDC_ST_MON)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_MON));
	GetDlgItem(IDC_ST_TUE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TUE));
	GetDlgItem(IDC_ST_WED)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_WED));
	GetDlgItem(IDC_ST_THU)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_THU));
	GetDlgItem(IDC_ST_FRI)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_FRI));
	GetDlgItem(IDC_ST_SAT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SAT));
	GetDlgItem(IDC_ST_HOLIDAY1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_HOLIDAY1));
	GetDlgItem(IDC_ST_HOLIDAY2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_HOLIDAY2));
	GetDlgItem(IDC_ST_HOLIDAY3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_HOLIDAY3));

	GetDlgItem(IDC_BT_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));

	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDS_ALL));
	CString str;
	str.Format("%s~%s",theApp.multiLang->GetTextItem(TDC_ST_MON), theApp.multiLang->GetTextItem(TDC_ST_FRI));
	m_cbCopy.AddString(str);
	str.Format("%s~%s",theApp.multiLang->GetTextItem(TDC_ST_SAT), theApp.multiLang->GetTextItem(TDC_ST_SUN));
	m_cbCopy.AddString(str);
	str.Format("%s 1,2,3",theApp.multiLang->GetTextItem(TDS_HOLIDAY));
	m_cbCopy.AddString(str);
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_SUN));
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_MON));
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_TUE));
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_WED));
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_THU));
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_FRI));
	m_cbCopy.AddString(theApp.multiLang->GetTextItem(TDC_ST_SAT));
	str.Format("%s 1",theApp.multiLang->GetTextItem(TDS_HOLIDAY));
	m_cbCopy.AddString(str);
	str.Format("%s 2",theApp.multiLang->GetTextItem(TDS_HOLIDAY));
	m_cbCopy.AddString(str);
	str.Format("%s 3",theApp.multiLang->GetTextItem(TDS_HOLIDAY));
	m_cbCopy.AddString(str);
	m_cbCopy.SetCurSel(0);

}


BOOL CSetMCP040LockTab::OnInitDialog()
{
	CDialog::OnInitDialog();
	
	int i;
	CString strTemp;
	for (i=0; i < 4 ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_READER))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_READER))->SetCurSel(0);

	RefreshControls();
	
	//dynamic creation of ruler1
//	CRect rc1 = CRect(50,50,340, 70);		//Rect 는 288
//	m_LockSlider.Create(WS_CHILD|WS_VISIBLE|PBS_SMOOTH| WS_TABSTOP , rc1, this, 1);
//	m_LockSlider.m_solidColor = RGB(255,30,30);
	
	m_LockSlider.SetTick(TRUE, RGB(255,0,128));
	m_OpenSlider.SetTick(FALSE, RGB(0,128,255));
	m_cbCopy.SetCurSel(0);
	m_LockSlider.SetPos(&m_schedule[m_readerIndex].m_scheduletype[0]);
	m_OpenSlider.SetPos(&m_schedule[m_readerIndex].m_scheduletype[15]);
	// 다른 Slider 위치정보를 알기위해 추가
	m_LockSlider.m_count = 0;
	m_OpenSlider.m_count = 0;
	m_LockSlider.m_otherinfo.pCount = &m_OpenSlider.m_count;
	m_OpenSlider.m_otherinfo.pCount = &m_LockSlider.m_count;
	m_LockSlider.m_MaxSlider = m_MaxSlider;
	m_OpenSlider.m_MaxSlider = m_MaxSlider;
	
	for(i=0; i<m_MaxSlider; i++)
	{
		m_LockSlider.m_otherinfo.pSlider[i] = &m_OpenSlider.m_slider[i];
		m_OpenSlider.m_otherinfo.pSlider[i] = &m_LockSlider.m_slider[i];
	}

	for(int j=0; j<10; j++)
	{
		m_rDay[j].m_pSchedule = &m_schedule[m_readerIndex].m_scheduletmp[j*30];
		m_rDay[j].m_nIndex = j;
		m_rDay[j].m_ProcType = 1;
	}

	/*
	m_frame.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/

	SetColorButton();

	return 0;  // return TRUE  unless you set the focus to a control
}

void CSetMCP040LockTab::OnSelectSlider(WPARAM wParam, LPARAM nIndex)
{
	m_LockSlider.Init();	//초기화
	m_OpenSlider.Init();

	memcpy(&m_schedule[m_readerIndex].m_scheduletype[0], &m_schedule[m_readerIndex].m_scheduletmp[nIndex*30], 30);
	
	m_LockSlider.SetPos(&m_schedule[m_readerIndex].m_scheduletype[0]);
	m_OpenSlider.SetPos(&m_schedule[m_readerIndex].m_scheduletype[15]);

	m_LockSlider.Invalidate(TRUE);
	m_OpenSlider.Invalidate(TRUE);
}

void CSetMCP040LockTab::OnChangeSlider(WPARAM isMoving, LPARAM isTickdown)
{
	BYTE sttime[3], edtime[3];
	CString sztime;
	int i=0;
	
	if(isMoving == 1)
	{
		if(isTickdown == 1)
		{
			GetTime(m_LockSlider.m_slider[m_LockSlider.m_select].ptLeftPos.x, sttime);
			GetTime(m_LockSlider.m_slider[m_LockSlider.m_select].ptRightPos.x, edtime);
			sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1],edtime[0],edtime[1]);
			GetDlgItem(IDC_STATIC1+m_LockSlider.m_select)->SetWindowText(sztime);
		}
		else
		{
			GetTime(m_OpenSlider.m_slider[m_OpenSlider.m_select].ptLeftPos.x, sttime);
			GetTime(m_OpenSlider.m_slider[m_OpenSlider.m_select].ptRightPos.x, edtime);
			sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1],edtime[0],edtime[1]);
			GetDlgItem(IDC_STATIC4+m_OpenSlider.m_select)->SetWindowText(sztime);
		}
		
		return;
	}
	
	for(i=0; i<m_MaxSlider; i++)
	{
		if(isTickdown == 1)
		{
			if(i < m_LockSlider.m_count)
			{
				GetTime(m_LockSlider.m_slider[i].ptLeftPos.x, sttime);
				GetTime(m_LockSlider.m_slider[i].ptRightPos.x, edtime);
				sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1],edtime[0],edtime[1]);
				GetDlgItem(IDC_STATIC1+i)->SetWindowText(sztime);

				// Lock 스케줄 테이블 
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+0] = 0x01;
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+1] = sttime[0];
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+2] = sttime[1];
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+3] = edtime[0];
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+4] = edtime[1];
			}
			else
			{
				sztime = "00:00 ~ 00:00";
				GetDlgItem(IDC_STATIC1+i)->SetWindowText(sztime);
				ZeroMemory(&m_schedule[m_readerIndex].m_scheduletype[(i*5)], 5);
			}
		}
		else
		{
			if(i < m_OpenSlider.m_count)
			{
				GetTime(m_OpenSlider.m_slider[i].ptLeftPos.x, sttime);
				GetTime(m_OpenSlider.m_slider[i].ptRightPos.x, edtime);
				sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1],edtime[0],edtime[1]);
				GetDlgItem(IDC_STATIC4+i)->SetWindowText(sztime);

				// Open 스케줄 테이블 
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+15] = 0x01;
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+16] = sttime[0];
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+17] = sttime[1];
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+18] = edtime[0];
				m_schedule[m_readerIndex].m_scheduletype[(i*5)+19] = edtime[1];
			}
			else
			{
				sztime = "00:00 ~ 00:00";
				GetDlgItem(IDC_STATIC4+i)->SetWindowText(sztime);
				ZeroMemory(&m_schedule[m_readerIndex].m_scheduletype[(i*5)+15], 5);
			}
		}
	}
	
}

void CSetMCP040LockTab::GetTime(int Pos, BYTE *Time)
{
	/*
	int time, minute;
	time = Pos / 12;
	minute = (Pos % 12) * 5;
	bttime[0] = (BYTE)time;
	bttime[1] = (BYTE)minute;
	*/
	int TotalMinute = 0;
	int Unit = 5; // 5분단위 반올림

	CRect	rc;
	m_LockSlider.GetClientRect(&rc);
	int SliderWidth = rc.Width();

	if(Pos < 0) Pos = 0;
	TotalMinute = min((Pos*1440) / SliderWidth, 1440);
	if(TotalMinute >= 1437) TotalMinute = 1440;
	
	Time[0] = (BYTE)(TotalMinute/60); // Hour
	int Minute = (BYTE)(TotalMinute-(Time[0]*60));
	float fMinute = ((float)Minute) / Unit;
	Minute = (int)(fMinute+0.5) * Unit;
	if(Minute == 60) 
	{
		if(Time[0] != 23) Time[0]++;
		Minute = 0;
	}
	Time[1] = (BYTE)Minute; // 분
}

void CSetMCP040LockTab::UpdateTab()
{
	UpdateData(FALSE);
	Invalidate(TRUE);
}

void CSetMCP040LockTab::OnBtApply() 
{
	// TODO: Add your control notification handler code here
	int nSelect = m_cbCopy.GetCurSel();
	int i;

	switch(nSelect) 
	{
	case 0:
			for(i=0; i<10; i++)
			{
				memcpy(&m_schedule[m_readerIndex].m_scheduletmp[i*30], &m_schedule[m_readerIndex].m_scheduletype[0], 30);
			}
		break;
	case 1:
			for(i=1; i<6; i++)
			{
				memcpy(&m_schedule[m_readerIndex].m_scheduletmp[i*30], &m_schedule[m_readerIndex].m_scheduletype[0], 30);
			}
					
		break;
	case 2:
			memcpy(&m_schedule[m_readerIndex].m_scheduletmp[0], &m_schedule[m_readerIndex].m_scheduletype[0], 30);
			memcpy(&m_schedule[m_readerIndex].m_scheduletmp[6*30], &m_schedule[m_readerIndex].m_scheduletype[0], 30);
		break;
	case 3:
			for(i=7; i<10; i++)
			{
				memcpy(&m_schedule[m_readerIndex].m_scheduletmp[i*30], &m_schedule[m_readerIndex].m_scheduletype[0], 30);
			}
		break;
	default:
		memcpy(&m_schedule[m_readerIndex].m_scheduletmp[(nSelect-4)*30], &m_schedule[m_readerIndex].m_scheduletype[0], 30);
		break;
	}

	Invalidate(TRUE);
}

void CSetMCP040LockTab::SetColorButton()
{
	VERIFY(m_btnApply.Attach(IDC_BT_APPLY, this, BUTTONCOLOR, BLACK, DKGRAY));
}


void CSetMCP040LockTab::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// 삭제함
}

void CSetMCP040LockTab::OnSelchangeCbReader() 
{
	m_readerIndex = ((CComboBox*)GetDlgItem(IDC_CB_READER))->GetCurSel();
	
	UpdateTab();
	// 새로 고침을 호출 어떻게 하지?

		for(int j=0; j<10; j++)
	{
		m_rDay[j].m_pSchedule = &m_schedule[m_readerIndex].m_scheduletmp[j*30];
		m_rDay[j].m_nIndex = j;
		m_rDay[j].m_ProcType = 1;
	}

}

BOOL CSetMCP040LockTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}	
	return CDialog::PreTranslateMessage(pMsg);
}

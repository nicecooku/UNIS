// SetTab4.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetTab4.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetTab4 dialog


CSetTab4::CSetTab4(CWnd* pParent /*=NULL*/)
	: CDialog(CSetTab4::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetTab4)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	ZeroMemory(m_holidaytmp, 300);
}


void CSetTab4::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetTab4)
	DDX_Control(pDX, IDC_MC_CALENDAR, m_mcCalendar);
	DDX_Control(pDX, IDC_CB_HOLIDAY, m_cbHoliday);
	DDX_Control(pDX, IDC_LC_HOLIDAY, m_lcHoliday);
//	DDX_Control(pDX, IDC_FRAME1, m_frame1);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetTab4, CDialog)
	//{{AFX_MSG_MAP(CSetTab4)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_HSAVE, OnBtHolidaysave)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_HOLIDAY, OnItemchangedLcHoliday)
	ON_BN_CLICKED(IDC_BT_HDELETE, OnBtHolidaydelete)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetTab4 message handlers

HBRUSH CSetTab4::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetTab4::SetColorButton()
{
	VERIFY(m_btnSave.Attach(IDC_BT_HSAVE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDelete.Attach(IDC_BT_HDELETE, this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CSetTab4::RefreshControls()	//by_sohn_20080714
{
	GetDlgItem(IDC_ST_HOLIDAYTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_BT_HSAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_HDELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
}

BOOL CSetTab4::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();
	
	SetColorButton();

	/*
	m_frame1.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/

	m_lcHoliday.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcHoliday.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_NUMBER), LVCFMT_LEFT, 80);
	m_lcHoliday.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_LEFT, 100);
	m_lcHoliday.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_LEFT, 70);

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lcHoliday.SetImageList(&m_image,LVSIL_SMALL); 
	
	// HOLIDAY SET
	SetHoliday();

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetTab4::SetHoliday()
{
	int i;
	m_lcHoliday.DeleteAllItems();
		
	for(i = 0; i < 100; i++)
	{
		char szTemp[4];
		wsprintf(szTemp, "%d", i+1);
		m_lcHoliday.InsertItem(i, szTemp); 
	}

	m_cbHoliday.SetCurSel(0);

	for(i = 0; i < 100; i ++)
	{
		int m, d, n;
		m = m_holidaytmp[i*3];
		d = m_holidaytmp[i*3+1];
		n = m_holidaytmp[i*3+2];

		char szHoliday[20], szType[2];

		if((m > 0 && m <= 12) && (d > 0 && d <= 31))
		{
			wsprintf(szHoliday, "%02d/%02d", m, d);
			wsprintf(szType, "%d", n);
			m_lcHoliday.SetItemText(i, 1, szHoliday);
			m_lcHoliday.SetItemText(i, 2, szType);
		}
		else
		{
			m_holidaytmp[i*3] = 0x00;
			m_holidaytmp[i*3+1] = 0x00;
			m_holidaytmp[i*3+2] = 0x00;
		}
	}
}

void CSetTab4::OnItemchangedLcHoliday(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	// TODO: Add your control notification handler code here

	UpdateData(TRUE);

	int nitem = m_lcHoliday.GetNextItem(-1, LVNI_SELECTED);

	char szDate[6], szType[2];
	ZeroMemory(szDate, sizeof szDate);
	ZeroMemory(szType, sizeof szType);
	m_lcHoliday.GetItemText(nitem, 1, szDate, sizeof szDate);
	m_lcHoliday.GetItemText(nitem, 2, szType, sizeof szType);

	if(szDate[0] != 0x00 && szType[0] != 0x00)
	{
		char szMon[3], szDay[3];
		ZeroMemory(szMon, sizeof szMon);
		ZeroMemory(szDay, sizeof szDay);
		memcpy(szMon, szDate, 2);
		memcpy(szDay, &szDate[3], 2);

		CTime date = CTime::GetCurrentTime();
		CTime today = CTime(date.GetYear(), atoi(szMon), atoi(szDay), 0, 0, 0);
		m_mcCalendar.SetCurSel(today);
	}

	UpdateData(FALSE);
	*pResult = 0;
}

void CSetTab4::OnBtHolidaysave() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	int nitem = m_lcHoliday.GetNextItem(-1, LVNI_SELECTED);

	if(nitem == -1) {AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT)); return;}

	SYSTEMTIME st;
	m_mcCalendar.GetCurSel(&st);

	char szDate[11], szType[2];
	wsprintf(szDate, "%02d/%02d", st.wMonth, st.wDay);
	wsprintf(szType, "%d", m_cbHoliday.GetCurSel()+1);

	m_lcHoliday.SetItemText(nitem, 1, szDate);
	m_lcHoliday.SetItemText(nitem, 2, szType);

	m_holidaytmp[nitem*3] = (BYTE)st.wMonth;
	m_holidaytmp[nitem*3+1] = (BYTE)st.wDay;
	m_holidaytmp[nitem*3+2] = m_cbHoliday.GetCurSel()+1;

	UpdateData(FALSE);

}

void CSetTab4::OnBtHolidaydelete() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	int nitem = m_lcHoliday.GetNextItem(-1, LVNI_SELECTED);
	if(nitem == -1) {AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT)); return;}

	m_lcHoliday.SetItemText(nitem, 1, _T(""));
	m_lcHoliday.SetItemText(nitem, 2, _T(""));

	m_holidaytmp[nitem*3] = 0;
	m_holidaytmp[nitem*3+1] = 0;
	m_holidaytmp[nitem*3+2] = 0;

	UpdateData(TRUE);
}

void CSetTab4::UpdateTab()
{
	UpdateData(FALSE);
	SetHoliday();
}


void CSetTab4::ChangeControlStatus(BOOL status)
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
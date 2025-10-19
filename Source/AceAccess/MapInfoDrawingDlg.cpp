// MapInfoDrawingDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapInfoDrawingDlg.h"
#include "MainFrm.h"
#include "GlobalFunc.h"
#include "Util.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMapInfoDrawingDlg

void CMapInfoDrawingDlg::RefreshControls()
{
	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));

	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	
	SetWindowText(theApp.multiLang->GetTextItem(TDS_DRAWING_INFO));

	GetDlgItem(IDC_FR_BASICTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_INFO));

	// Button 변경
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));

	// Frame 변경
	/*
	m_frTerminal.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPassback.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frAdmin.SetCatptionTextColor(FRAMETEXT2).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frFunction.SetCatptionTextColor(FRAMETEXT2).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/
	
}

CMapInfoDrawingDlg::CMapInfoDrawingDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMapInfoDrawingDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMapInfoDrawingDlg)
	m_name = _T("");
	m_code = _T("");
	//}}AFX_DATA_INIT
}

void CMapInfoDrawingDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMapInfoDrawingDlg)
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMapInfoDrawingDlg, CDialog)
	//{{AFX_MSG_MAP(CMapInfoDrawingDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMapInfoDrawingDlg message handlers
BOOL CMapInfoDrawingDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	m_code = itemCode;

	char d_name[SIZE_NAME+1]; long l_name;
	CString strQ;
	strQ.Format("where C_Code = '%s'", m_code);
	BYTE retVal = theApp.udb.dbRecordRead("tMapImage", 1, strQ,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
	if(retVal == RSP_OK) // Record Get OK
	{
		m_name = d_name;
	}
	else if(retVal == RSP_NODATA) // Record None
	{
		theApp.udb.ErrorMessage("[R:tMapImage] No Registed Drawing Info");
		return FALSE;
	}
	else //Error
	{
		theApp.udb.ErrorMessage("[R:tMapImage] Fail to Get Drawing Info");
		return FALSE;
	}
	UpdateData(FALSE);
	m_closeTimer = SetTimer(1, 3000, NULL);
	return TRUE;
}

void CMapInfoDrawingDlg::OnBtClose() 
{
	if(m_closeTimer) KillTimer(1);
	EndDialog(0);
}

HBRUSH CMapInfoDrawingDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMapInfoDrawingDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == 1)
	{
		KillTimer(nIDEvent);
		m_closeTimer = 0;
		OnBtClose();
	}
	CDialog::OnTimer(nIDEvent);
}

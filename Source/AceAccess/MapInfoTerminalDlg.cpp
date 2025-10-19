// MapInfoTerminalDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapInfoTerminalDlg.h"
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
// CMapInfoTerminalDlg

void CMapInfoTerminalDlg::RefreshControls()
{
	// Text 변경
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ID));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_PLACE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCATION));
	GetDlgItem(IDC_ST_REMARK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OTHER));
	GetDlgItem(IDC_ST_REGDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGDATE));
	GetDlgItem(IDC_ST_AREAIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_ENTER));
	GetDlgItem(IDC_ST_AREAOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_EXIT));
	GetDlgItem(IDC_CH_FNWORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE));
	GetDlgItem(IDC_CH_FNMEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL));
	GetDlgItem(IDC_CH_FNSCHOOL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SCHOOL));

	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL_INFO));

	GetDlgItem(IDC_FR_BASICTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_INFO));
	GetDlgItem(IDC_FR_PASSBACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK));
	GetDlgItem(IDC_FR_FUNCTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FUNCTION));//TDS_TERMINAL_FUNCTION));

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

CMapInfoTerminalDlg::CMapInfoTerminalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMapInfoTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMapInfoTerminalDlg)
	m_id = _T("");
	m_name = _T("");
	m_remark = _T("");
	m_office = _T("");
	m_areain = _T("");
	m_areaout = _T("");
	m_regdate = COleDateTime::GetCurrentTime();
	m_fnmeal = FALSE;
	m_fnwork = FALSE;
	m_fnschool = FALSE;
	m_place = _T("");
	//}}AFX_DATA_INIT
}

void CMapInfoTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMapInfoTerminalDlg)
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_REMARK, m_remark);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_office);
	DDX_CBString(pDX, IDC_CB_AREAIN, m_areain);
	DDX_CBString(pDX, IDC_CB_AREAOUT, m_areaout);
	DDX_DateTimeCtrl(pDX, IDC_DT_REGDATE, m_regdate);
	DDX_Check(pDX, IDC_CH_FNMEAL, m_fnmeal);
	DDX_Check(pDX, IDC_CH_FNWORK, m_fnwork);
	DDX_Check(pDX, IDC_CH_FNSCHOOL, m_fnschool);
	DDX_Text(pDX, IDC_ED_PLACE, m_place);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMapInfoTerminalDlg, CDialog)
	//{{AFX_MSG_MAP(CMapInfoTerminalDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMapInfoTerminalDlg message handlers
BOOL CMapInfoTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_REGDATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYMDHMS0));

	RefreshContent();
	RefreshData(m_tid);

	GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);

	m_closeTimer = SetTimer(1, 3000, NULL);
	return TRUE;
}

void CMapInfoTerminalDlg::RefreshContent()
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAIN), theApp.udb, "cPassback", "order by c_code");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAOUT), theApp.udb, "cPassback", "order by c_code");
	
	GetDlgItem(IDC_ED_ID)->EnableWindow(FALSE);
	GetDlgItem(IDC_ED_NAME)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	GetDlgItem(IDC_DT_REGDATE)->EnableWindow(FALSE);
	GetDlgItem(IDC_ED_PLACE)->EnableWindow(FALSE);
	GetDlgItem(IDC_ED_REMARK)->EnableWindow(FALSE);
	GetDlgItem(IDC_CH_FNWORK)->EnableWindow(FALSE);
	GetDlgItem(IDC_CH_FNMEAL)->EnableWindow(FALSE);
	GetDlgItem(IDC_CH_FNSCHOOL)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_AREAIN)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_AREAOUT)->EnableWindow(FALSE);

	UpdateData(FALSE);
}

void CMapInfoTerminalDlg::RefreshData(long id)
{
	CString	str;

	if(id > 0) // 기존 단말기 셋팅
	{
		d_id = id;
		CString	str;
		str.Format("where L_ID = %d", d_id);
		BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 11, str,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
						"L_Fnmeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
						"L_Fnschool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
						"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
						"L_Passback", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
						"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
						"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout,
						"C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
						"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
						"C_Remark", COL_VCHAR, d_remark, sizeof d_remark, &l_remark);
		if(retVal == RSP_OK) // Record Get OK
		{
			SetDataToView();	// View에 단말기 Data Setting
		}
		else if(retVal == RSP_NODATA) // Record None
		{
			theApp.udb.ErrorMessage("[R:tTerminal] No Registed Terminal Info");
			return;
		}
		else //Error
		{
			theApp.udb.ErrorMessage("[R:tTerminal] Fail to Get Terminal Info");
			return;
		}
	}
	UpdateData(FALSE);
}

void CMapInfoTerminalDlg::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.tidCipher);
	m_name = d_name;
	m_fnwork = d_fnwork;
	m_fnmeal = d_fnmeal;
	m_fnschool = d_fnschool;
	str = d_regdate;
	if(str.GetLength() > 0)
		m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
	else
		m_regdate= COleDateTime::GetCurrentTime();
	m_office = d_office;
	m_areain = d_areain;
	m_areaout = d_areaout;
	m_place = d_place;
	m_remark = d_remark;
	UpdateData(FALSE);

}

void CMapInfoTerminalDlg::OnBtClose() 
{
	if(m_closeTimer) KillTimer(1);
	EndDialog(0);
}

HBRUSH CMapInfoTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMapInfoTerminalDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == 1)
	{
		KillTimer(nIDEvent);
		m_closeTimer = 0;
		OnBtClose();
	}
	CDialog::OnTimer(nIDEvent);
}

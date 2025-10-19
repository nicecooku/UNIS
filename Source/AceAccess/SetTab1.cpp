// SetTab1.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetTab1.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetTab1 dialog


CSetTab1::CSetTab1(CWnd* pParent /*=NULL*/)
	: CDialog(CSetTab1::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetTab1)
	m_ilevel = -1;
	m_vlevel = -1;
	m_autoenter = FALSE;
	m_passback = -1;
	m_idgubun = -1;
	m_iLimitedLevel = -1;
	m_volume = -1;
	m_nIDSize = 0;
	//}}AFX_DATA_INIT
}


void CSetTab1::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetTab1)
	DDX_CBIndex(pDX, IDC_CB_IDENTIFYLEVEL, m_ilevel);
	DDX_CBIndex(pDX, IDC_CB_VERIFYLEVEL, m_vlevel);
	DDX_Check(pDX, IDC_CHK_AUTOENTER, m_autoenter);
	DDX_CBIndex(pDX, IDC_CB_PASSBACKLEVEL, m_passback);
	DDX_CBIndex(pDX, IDC_CB_IDGUBUN, m_idgubun);
	DDX_CBIndex(pDX, IDC_CB_LIMITEDLEVEL, m_iLimitedLevel);
	DDX_CBIndex(pDX, IDC_CB_VOLUME, m_volume);
	DDX_Text(pDX, IDC_ED_GATEIDEDITSIZE, m_nIDSize);
	DDV_MinMaxUInt(pDX, m_nIDSize, 1, 9);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetTab1, CDialog)
	//{{AFX_MSG_MAP(CSetTab1)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetTab1 message handlers

void CSetTab1::RefreshControls()	//by_sohn_20080714
{
	GetDlgItem(IDC_FRAME_FPLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_FPLEVEL));
	GetDlgItem(IDC_FRAME_SECULEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_ACCESSLEVEL));
	GetDlgItem(IDC_FRAME_ETC)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OTHER));
	GetDlgItem(IDC_ST_ANTIPASSBACKLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK));
	GetDlgItem(IDC_ST_LIMITEDLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LIMITEDACCESS));

	GetDlgItem(IDC_ST_SOUND_VOLUME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHK_USEVOICE));
	GetDlgItem(IDC_CHK_AUTOENTER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHK_AUTOENTER));
	GetDlgItem(IDC_ST_IDLENGTH)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_IDLENGTH));
	GetDlgItem(IDC_ST_USERKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_USERKEY));
}

BOOL CSetTab1::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	// Verify Level 1-9
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL1);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL2);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL3);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL4);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL5);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL6);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL7);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL8);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL9);
	// Identify Level 6-9
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL3);
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL4);
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL5);
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL6);
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL7);
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL8);
	((CComboBox*)GetDlgItem(IDC_CB_IDENTIFYLEVEL))->AddString(DEF_MARK_LEVEL9);

	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString(theApp.multiLang->GetTextItem(TDS_NOTUSE));
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString(theApp.multiLang->GetTextItem(TDS_PASSBACK1));
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString(theApp.multiLang->GetTextItem(TDS_PASSBACK2));
	
	((CComboBox*)GetDlgItem(IDC_CB_LIMITEDLEVEL))->AddString(theApp.multiLang->GetTextItem(TDS_NOTUSE));
	((CComboBox*)GetDlgItem(IDC_CB_LIMITEDLEVEL))->AddString(theApp.multiLang->GetTextItem(TDS_LIMITEDLEVEL1));


	((CComboBox*)GetDlgItem(IDC_CB_IDGUBUN))->AddString(theApp.multiLang->GetTextItem(TDS_USERID));
	((CComboBox*)GetDlgItem(IDC_CB_IDGUBUN))->AddString(theApp.multiLang->GetTextItem(TDS_UNIQUEID));

	((CEdit *)GetDlgItem(IDC_ED_GATEIDEDITSIZE))->SetLimitText(1);

	// Initial Value
	UpdateData(FALSE);

	/*
	m_frmLevel.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	
	m_frmPassback.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);

	m_frmEtc.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSetTab1::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetTab1::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// ªË¡¶«‘
}

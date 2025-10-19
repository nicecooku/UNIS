// SetMCP040PGMTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040PGMTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040PGMTab dialog


CSetMCP040PGMTab::CSetMCP040PGMTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040PGMTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040PGMTab)
	m_pgmOutputsType = -1;
	m_pgmOutputsTime = 0;
	m_pgmOutputsParam1 = 0;
	m_pgmOutputsInverted = FALSE;
	m_pgmInputsTime = 0;
	m_pgmInputsType = -1;
	m_pgmInputsParameter = 0;
	//}}AFX_DATA_INIT
	m_outputIndex=0;	
	m_inputIndex=0;
	memset(m_pgmOutputs,0, sizeof(__pgmOptions__)*4);
	memset(m_pgmInputs,0, sizeof(__inputOptions__)*4);
}


void CSetMCP040PGMTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040PGMTab)
	DDX_CBIndex(pDX, IDC_CB_PGM_OUTPUT_TYPE, m_pgmOutputsType);
	DDX_Text(pDX, IDC_ED_PGM_TIME, m_pgmOutputsTime);
	DDV_MinMaxInt(pDX, m_pgmOutputsTime, 0, 255);
	DDX_Text(pDX, IDC_ED_PGM_PARM1, m_pgmOutputsParam1);
	DDV_MinMaxInt(pDX, m_pgmOutputsParam1, 0, 255);
	DDX_Check(pDX, IDC_CH_PGM_INVERTED, m_pgmOutputsInverted);
	DDX_Text(pDX, IDC_ED_INPUT_TIME, m_pgmInputsTime);
	DDV_MinMaxInt(pDX, m_pgmInputsTime, 0, 255);
	DDX_CBIndex(pDX, IDC_CB_PGM_INPUT_TYPE, m_pgmInputsType);
	DDX_Text(pDX, IDC_ED_PGM_INPUT_PARAM, m_pgmInputsParameter);
	DDV_MinMaxInt(pDX, m_pgmInputsParameter, 0, 255);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040PGMTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040PGMTab)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_PGMAPPLY, OnBtPgmApply)
	ON_CBN_SELCHANGE(IDC_CB_PGM_INDEX, OnSelchangeCbPgmIndex)
	ON_CBN_SELCHANGE(IDC_CB_INPUT_INDEX, OnSelchangeCbInputIndex)
	ON_BN_CLICKED(IDC_BT_INPUTAPPLY, OnBtInputApply)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040PGMTab message handlers

BOOL CSetMCP040PGMTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	/*
	int i;
	CString strTemp;

	for (i=1; i<MAX_ACU_PARTITION*2+1 ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_PGM_INDEX))->AddString(strTemp);
	}

	for (i=1; i<MAX_ACU_PARTITION+1 ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_INPUT_INDEX))->AddString(strTemp);
	}
	*/

	((CComboBox*)GetDlgItem(IDC_CB_PGM_INDEX))->SetCurSel(0);
	((CComboBox*)GetDlgItem(IDC_CB_INPUT_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("UNUSED");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("AUTHORIZED");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("UNAUTHORIZED");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("SCHEDULE");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("ALARM");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("TROUBLE");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("ARM STATUS");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("FIRE");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->AddString("SILENT");	
	((CComboBox*)GetDlgItem(IDC_CB_PGM_OUTPUT_TYPE))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("NOT USED");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("EXIT BUTTON NC");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("EXIT BUTTON NO");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("FIRE NC");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("FIRE NO");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("SECURITY NC");
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->AddString("SECURITY NO");	
	((CComboBox*)GetDlgItem(IDC_CB_PGM_INPUT_TYPE))->SetCurSel(0);
	
	((CEdit*)GetDlgItem(IDC_ED_PGM_TIME))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PGM_PARM1))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_INPUT_TIME))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PGM_INPUT_PARAM))->SetLimitText(3);


	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040PGMTab::RefreshControls()
{	
	// Programable Output
	GetDlgItem(IDC_BT_PGMAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_FR_OUTPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PGM_OUTPUT));
	GetDlgItem(IDC_ST_OUTPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PGM_OUTPUT));
	GetDlgItem(IDC_ST_PGM_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_ST_PGM_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME));
	GetDlgItem(IDC_ST_PGM_PARAMETER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARAMETER));
	GetDlgItem(IDC_CH_PGM_INVERTED)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INVERTED));

	// Programable Inputs
	GetDlgItem(IDC_BT_INPUTAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_ST_INPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PGM_INPUT));
	GetDlgItem(IDC_FR_INPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PGM_INPUT));
	GetDlgItem(IDC_ST_INPUT_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_ST_INPUT_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME));
	GetDlgItem(IDC_ST_PGM_INPUT_PARAM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARAMETER));	
 }

HBRUSH CSetMCP040PGMTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040PGMTab::OnSelchangeCbPgmIndex() 
{
	m_outputIndex = ((CComboBox*)GetDlgItem(IDC_CB_PGM_INDEX))->GetCurSel();
	m_pgmOutputsType=m_pgmOutputs[m_outputIndex].type;
	m_pgmOutputsTime=m_pgmOutputs[m_outputIndex].time;
	m_pgmOutputsParam1=m_pgmOutputs[m_outputIndex].param1;
	m_pgmOutputsInverted=m_pgmOutputs[m_outputIndex].param2;
	
	UpdateData(FALSE);	
}

void CSetMCP040PGMTab::OnBtPgmApply() 
{
	UpdateData(TRUE); 
	m_pgmOutputs[m_outputIndex].type = (PGM_TypeDef)m_pgmOutputsType;
	m_pgmOutputs[m_outputIndex].time = m_pgmOutputsTime;
	m_pgmOutputs[m_outputIndex].param1 = m_pgmOutputsParam1;
	m_pgmOutputs[m_outputIndex].param2 = m_pgmOutputsInverted;

}

void CSetMCP040PGMTab::OnSelchangeCbInputIndex() 
{
	m_inputIndex = ((CComboBox*)GetDlgItem(IDC_CB_INPUT_INDEX))->GetCurSel();	
	m_pgmInputsType=m_pgmInputs[m_inputIndex].type;
	m_pgmInputsTime=m_pgmInputs[m_inputIndex].time;
	m_pgmInputsParameter=m_pgmInputs[m_inputIndex].option;
	UpdateData(FALSE);	
	
}

void CSetMCP040PGMTab::OnBtInputApply() 
{
	UpdateData(TRUE);
	m_pgmInputs[m_inputIndex].type = m_pgmInputsType;
	m_pgmInputs[m_inputIndex].time = m_pgmInputsTime;
	m_pgmInputs[m_inputIndex].option = m_pgmInputsParameter;
	
}

void CSetMCP040PGMTab::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// »èÁ¦ÇÔ
}

void CSetMCP040PGMTab::UpdateTab()
{
	OnSelchangeCbInputIndex();
	OnSelchangeCbPgmIndex();
	UpdateData(FALSE);
}

BOOL CSetMCP040PGMTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}		
	return CDialog::PreTranslateMessage(pMsg);
}

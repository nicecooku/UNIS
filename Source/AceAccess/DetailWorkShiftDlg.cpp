// DetailWorkShiftDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DetailWorkShiftDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDetailWorkShiftDlg dialog


CDetailWorkShiftDlg::CDetailWorkShiftDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDetailWorkShiftDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDetailWorkShiftDlg)
	m_nShift1Work = -1;
	m_nShift2Work = -1;
	m_nShift3Work = -1;
	m_nShift4Work = -1;
	m_nShift5Work = -1;
	m_sTime1Unit = _T("");
	m_sTime2Unit = _T("");
	m_sTime3Unit = _T("");
	m_sTime4Unit = _T("");
	m_sTime5Unit = _T("");
	m_sTime1Max = _T("");
	m_sTime1Min = _T("");
	m_sTime2Max = _T("");
	m_sTime2Min = _T("");
	m_sTime3Max = _T("");
	m_sTime3Min = _T("");
	m_sTime4Max = _T("");
	m_sTime4Min = _T("");
	m_sTime5Max = _T("");
	m_sTime5Min = _T("");
	m_nTime1Rate = 0;
	m_nTime2Rate = 0;
	m_nTime3Rate = 0;
	m_nTime4Rate = 0;
	m_nTime5Rate = 0;
	m_bAutoOut1 = FALSE;
	m_bAutoOut2 = FALSE;
	m_bAutoOut3 = FALSE;
	m_bAutoOut4 = FALSE;
	m_bAutoOut5 = FALSE;
	m_nShift1Range = -1;
	m_nShift2Range = -1;
	m_nShift3Range = -1;
	m_nShift4Range = -1;
	m_nShift5Range = -1;
	//}}AFX_DATA_INIT
}


void CDetailWorkShiftDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDetailWorkShiftDlg)
	DDX_Control(pDX, IDC_BT_SET, m_btSet);
	DDX_Control(pDX, IDC_BT_CANCEL, m_btCancel);
	DDX_Control(pDX, IDC_FR_SHIFT5, m_frShift5);
	DDX_Control(pDX, IDC_FR_SHIFT4, m_frShift4);
	DDX_Control(pDX, IDC_FR_SHIFT3, m_frShift3);
	DDX_Control(pDX, IDC_FR_SHIFT2, m_frShift2);
	DDX_Control(pDX, IDC_FR_SHIFT1, m_frShift1);
	DDX_CBIndex(pDX, IDC_CB_SHIFT1_WORK, m_nShift1Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT2_WORK, m_nShift2Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT3_WORK, m_nShift3Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT4_WORK, m_nShift4Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT5_WORK, m_nShift5Work);
	DDX_CBString(pDX, IDC_CB_TIME1_UNIT, m_sTime1Unit);
	DDX_CBString(pDX, IDC_CB_TIME2_UNIT, m_sTime2Unit);
	DDX_CBString(pDX, IDC_CB_TIME3_UNIT, m_sTime3Unit);
	DDX_CBString(pDX, IDC_CB_TIME4_UNIT, m_sTime4Unit);
	DDX_CBString(pDX, IDC_CB_TIME5_UNIT, m_sTime5Unit);
	DDX_Text(pDX, IDC_ED_TIME1_MAX, m_sTime1Max);
	DDV_MaxChars(pDX, m_sTime1Max, 10);
	DDX_Text(pDX, IDC_ED_TIME1_MIN, m_sTime1Min);
	DDV_MaxChars(pDX, m_sTime1Min, 10);
	DDX_Text(pDX, IDC_ED_TIME2_MAX, m_sTime2Max);
	DDV_MaxChars(pDX, m_sTime2Max, 10);
	DDX_Text(pDX, IDC_ED_TIME2_MIN, m_sTime2Min);
	DDV_MaxChars(pDX, m_sTime2Min, 10);
	DDX_Text(pDX, IDC_ED_TIME3_MAX, m_sTime3Max);
	DDV_MaxChars(pDX, m_sTime3Max, 10);
	DDX_Text(pDX, IDC_ED_TIME3_MIN, m_sTime3Min);
	DDV_MaxChars(pDX, m_sTime3Min, 10);
	DDX_Text(pDX, IDC_ED_TIME4_MAX, m_sTime4Max);
	DDV_MaxChars(pDX, m_sTime4Max, 10);
	DDX_Text(pDX, IDC_ED_TIME4_MIN, m_sTime4Min);
	DDV_MaxChars(pDX, m_sTime4Min, 10);
	DDX_Text(pDX, IDC_ED_TIME5_MAX, m_sTime5Max);
	DDV_MaxChars(pDX, m_sTime5Max, 10);
	DDX_Text(pDX, IDC_ED_TIME5_MIN, m_sTime5Min);
	DDV_MaxChars(pDX, m_sTime5Min, 10);
	DDX_Text(pDX, IDC_ED_TIME1_RATE, m_nTime1Rate);
	DDV_MinMaxLong(pDX, m_nTime1Rate, 0, 9999);
	DDX_Text(pDX, IDC_ED_TIME2_RATE, m_nTime2Rate);
	DDV_MinMaxLong(pDX, m_nTime2Rate, 0, 9999);
	DDX_Text(pDX, IDC_ED_TIME3_RATE, m_nTime3Rate);
	DDV_MinMaxLong(pDX, m_nTime3Rate, 0, 9999);
	DDX_Text(pDX, IDC_ED_TIME4_RATE, m_nTime4Rate);
	DDV_MinMaxLong(pDX, m_nTime4Rate, 0, 9999);
	DDX_Text(pDX, IDC_ED_TIME5_RATE, m_nTime5Rate);
	DDV_MinMaxLong(pDX, m_nTime5Rate, 0, 9999);
	DDX_Check(pDX, IDC_CH_SHIFT1_AUTOOUT, m_bAutoOut1);
	DDX_Check(pDX, IDC_CH_SHIFT2_AUTOOUT, m_bAutoOut2);
	DDX_Check(pDX, IDC_CH_SHIFT3_AUTOOUT, m_bAutoOut3);
	DDX_Check(pDX, IDC_CH_SHIFT4_AUTOOUT, m_bAutoOut4);
	DDX_Check(pDX, IDC_CH_SHIFT5_AUTOOUT, m_bAutoOut5);
	DDX_CBIndex(pDX, IDC_CB_SHIFT1_RANGE, m_nShift1Range);
	DDX_CBIndex(pDX, IDC_CB_SHIFT2_RANGE, m_nShift2Range);
	DDX_CBIndex(pDX, IDC_CB_SHIFT3_RANGE, m_nShift3Range);
	DDX_CBIndex(pDX, IDC_CB_SHIFT4_RANGE, m_nShift4Range);
	DDX_CBIndex(pDX, IDC_CB_SHIFT5_RANGE, m_nShift5Range);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CDetailWorkShiftDlg, CDialog)
	//{{AFX_MSG_MAP(CDetailWorkShiftDlg)
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_SHIFT1_RANGE, OnSelchangeCbShift1Range)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT2_RANGE, OnSelchangeCbShift2Range)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT3_RANGE, OnSelchangeCbShift3Range)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT4_RANGE, OnSelchangeCbShift4Range)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT5_RANGE, OnSelchangeCbShift5Range)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDetailWorkShiftDlg message handlers

BOOL CDetailWorkShiftDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT6TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT6TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT6TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT6TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_WORK))->AddString(theApp.multiLang->GetTextItem(TDC_WT6TIME));

	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT1));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT2));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT7));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT8));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT3));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT4));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT5));
	((CComboBox*)GetDlgItem(IDC_CB_TIME1_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT6));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT1));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT2));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT7));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT8));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT3));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT4));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT5));
	((CComboBox*)GetDlgItem(IDC_CB_TIME2_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT6));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT1));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT2));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT7));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT8));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT3));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT4));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT5));
	((CComboBox*)GetDlgItem(IDC_CB_TIME3_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT6));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT1));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT2));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT7));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT8));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT3));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT4));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT5));
	((CComboBox*)GetDlgItem(IDC_CB_TIME4_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT6));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT1));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT2));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT7));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT8));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT3));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT4));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT5));
	((CComboBox*)GetDlgItem(IDC_CB_TIME5_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT6));

	GetDlgItem(IDC_CB_SHIFT1_WORK)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_SHIFT2_WORK)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_SHIFT3_WORK)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_SHIFT4_WORK)->EnableWindow(FALSE);
	GetDlgItem(IDC_CB_SHIFT5_WORK)->EnableWindow(FALSE);

	// 구간 삽입
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE0)); // 전체구간 삽입
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE0));
	if(sd.Range1tm1 != -1 && sd.Range1tm2 != 0)
	{
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE1));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE1));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE1));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE1));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE1));
	}
	if(sd.Range2tm1 != -1 && sd.Range2tm2 != 0)
	{
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE2));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE2));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE2));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE2));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE2));
	}
	if(sd.Range3tm1 != -1 && sd.Range3tm2 != 0)
	{
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE3));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE3));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE3));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE3));
		((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_RANGE))->AddString(theApp.multiLang->GetTextItem(TDC_RANGE3));
	}
	
	RefreshControls();
	RefreshData();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CDetailWorkShiftDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_DETAIL_WORK_SHIFT));

	// Text 변경
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CANCEL));
	GetDlgItem(IDC_ST_SHIFT1_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_WORK));
	GetDlgItem(IDC_ST_SHIFT2_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_WORK));
	GetDlgItem(IDC_ST_SHIFT3_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_WORK));
	GetDlgItem(IDC_ST_SHIFT4_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_WORK));
	GetDlgItem(IDC_ST_SHIFT5_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_WORK));
	GetDlgItem(IDC_ST_TIME1_UNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_UNIT));
	GetDlgItem(IDC_ST_TIME2_UNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_UNIT));
	GetDlgItem(IDC_ST_TIME3_UNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_UNIT));
	GetDlgItem(IDC_ST_TIME4_UNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_UNIT));
	GetDlgItem(IDC_ST_TIME5_UNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_UNIT));
	GetDlgItem(IDC_ST_TIME1_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MIN));
	GetDlgItem(IDC_ST_TIME2_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MIN));
	GetDlgItem(IDC_ST_TIME3_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MIN));
	GetDlgItem(IDC_ST_TIME4_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MIN));
	GetDlgItem(IDC_ST_TIME5_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MIN));
	GetDlgItem(IDC_ST_TIME1_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MAX));
	GetDlgItem(IDC_ST_TIME2_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MAX));
	GetDlgItem(IDC_ST_TIME3_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MAX));
	GetDlgItem(IDC_ST_TIME4_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MAX));
	GetDlgItem(IDC_ST_TIME5_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MAX));
	GetDlgItem(IDC_ST_TIME1_RATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_RATE));
	GetDlgItem(IDC_ST_TIME2_RATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_RATE));
	GetDlgItem(IDC_ST_TIME3_RATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_RATE));
	GetDlgItem(IDC_ST_TIME4_RATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_RATE));
	GetDlgItem(IDC_ST_TIME5_RATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_RATE));
	GetDlgItem(IDC_ST_PERCENT1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERCENT));
	GetDlgItem(IDC_ST_PERCENT2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERCENT));
	GetDlgItem(IDC_ST_PERCENT3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERCENT));
	GetDlgItem(IDC_ST_PERCENT4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERCENT));
	GetDlgItem(IDC_ST_PERCENT5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERCENT));
	GetDlgItem(IDC_ST_SELECT_RANGE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_RANGE));
	GetDlgItem(IDC_ST_SELECT_RANGE2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_RANGE));
	GetDlgItem(IDC_ST_SELECT_RANGE3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_RANGE));
	GetDlgItem(IDC_ST_SELECT_RANGE4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_RANGE));
	GetDlgItem(IDC_ST_SELECT_RANGE5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_RANGE));
	GetDlgItem(IDC_CH_SHIFT1_AUTOOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_AUTOOUT));
	GetDlgItem(IDC_CH_SHIFT2_AUTOOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_AUTOOUT));
	GetDlgItem(IDC_CH_SHIFT3_AUTOOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_AUTOOUT));
	GetDlgItem(IDC_CH_SHIFT4_AUTOOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_AUTOOUT));
	GetDlgItem(IDC_CH_SHIFT5_AUTOOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_AUTOOUT));
	
	// 버턴 변경
	m_btSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Frame 변경
	GetDlgItem(IDC_FR_SHIFT1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET1));
	m_frShift1.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SHIFT2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET2));
	m_frShift2.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SHIFT3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET3));
	m_frShift3.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SHIFT4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET4));
	m_frShift4.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SHIFT5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET5));
	m_frShift5.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

void CDetailWorkShiftDlg::RefreshData()
{
	m_nShift1Work = sd.SF1.Work;
	m_sTime1Unit = GetTimeUnitStringFromValue(sd.SF1.Unit);
	m_sTime1Min = ConvHHMMfromMinute(sd.SF1.Min);
	m_sTime1Max = ConvHHMMfromMinute(sd.SF1.Max);
	m_nTime1Rate = sd.SF1.Rate;
	m_nShift1Range = sd.SF1.Range;
	m_bAutoOut1 = sd.SF1.AutoOut;
	if(m_nShift1Work == 0)
	{
		GetDlgItem(IDC_CB_TIME1_UNIT)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME1_MIN)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME1_MAX)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME1_RATE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT1_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT1_AUTOOUT)->EnableWindow(FALSE);
	}

	m_nShift2Work = sd.SF2.Work;
	m_sTime2Unit = GetTimeUnitStringFromValue(sd.SF2.Unit);
	m_sTime2Min = ConvHHMMfromMinute(sd.SF2.Min);
	m_sTime2Max = ConvHHMMfromMinute(sd.SF2.Max);
	m_nTime2Rate = sd.SF2.Rate;
	m_nShift2Range = sd.SF2.Range;
	m_bAutoOut2 = sd.SF2.AutoOut;
	if(m_nShift2Work == 0)
	{
		GetDlgItem(IDC_CB_TIME2_UNIT)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME2_MIN)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME2_MAX)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME2_RATE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT2_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT2_AUTOOUT)->EnableWindow(FALSE);
	}
	m_nShift3Work = sd.SF3.Work;
	m_sTime3Unit = GetTimeUnitStringFromValue(sd.SF3.Unit);
	m_sTime3Min = ConvHHMMfromMinute(sd.SF3.Min);
	m_sTime3Max = ConvHHMMfromMinute(sd.SF3.Max);
	m_nTime3Rate = sd.SF3.Rate;
	m_nShift3Range = sd.SF3.Range;
	m_bAutoOut3 = sd.SF3.AutoOut;
	if(m_nShift3Work == 0)
	{
		GetDlgItem(IDC_CB_TIME3_UNIT)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME3_MIN)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME3_MAX)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME3_RATE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT3_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT3_AUTOOUT)->EnableWindow(FALSE);
	}

	m_nShift4Work = sd.SF4.Work;
	m_sTime4Unit = GetTimeUnitStringFromValue(sd.SF4.Unit);
	m_sTime4Min = ConvHHMMfromMinute(sd.SF4.Min);
	m_sTime4Max = ConvHHMMfromMinute(sd.SF4.Max);
	m_nTime4Rate = sd.SF4.Rate;
	m_nShift4Range = sd.SF4.Range;
	m_bAutoOut4 = sd.SF4.AutoOut;
	if(m_nShift4Work == 0)
	{
		GetDlgItem(IDC_CB_TIME4_UNIT)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME4_MIN)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME4_MAX)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME4_RATE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT4_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT4_AUTOOUT)->EnableWindow(FALSE);
	}

	m_nShift5Work = sd.SF5.Work;
	m_sTime5Unit = GetTimeUnitStringFromValue(sd.SF5.Unit);
	m_sTime5Min = ConvHHMMfromMinute(sd.SF5.Min);
	m_sTime5Max = ConvHHMMfromMinute(sd.SF5.Max);
	m_nTime5Rate = sd.SF5.Rate;
	m_nShift5Range = sd.SF5.Range;
	m_bAutoOut5 = sd.SF5.AutoOut;
	if(m_nShift5Work == 0)
	{
		GetDlgItem(IDC_CB_TIME5_UNIT)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME5_MIN)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME5_MAX)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_TIME5_RATE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT5_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT5_AUTOOUT)->EnableWindow(FALSE);
	}
	// 다중 출퇴근 구간 지정
	if(sd.MultiRange == 0) // 단일 출퇴근 구간
	{
		GetDlgItem(IDC_CB_SHIFT1_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT2_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT3_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT4_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SHIFT5_RANGE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT1_AUTOOUT)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT2_AUTOOUT)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT3_AUTOOUT)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT4_AUTOOUT)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_SHIFT5_AUTOOUT)->EnableWindow(FALSE);
	}
	UpdateData(FALSE);

	OnSelchangeCbShift1Range();
	OnSelchangeCbShift2Range();
	OnSelchangeCbShift3Range();
	OnSelchangeCbShift4Range();
	OnSelchangeCbShift5Range();
}

void CDetailWorkShiftDlg::OnBtSet() 
{
	UpdateData(TRUE);

	CString str;

	sd.SF1.Work = m_nShift1Work;
	sd.SF1.Unit = GetTimeUnitValueFromString(m_sTime1Unit);
	if((sd.SF1.Min = ConvHHMMtoMinute(m_sTime1Min)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME1_MIN));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET1), theApp.multiLang->GetTextItem(TDC_TIME_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((sd.SF1.Max = ConvHHMMtoMinute(m_sTime1Max)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME1_MAX));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET1), theApp.multiLang->GetTextItem(TDC_TIME_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	sd.SF1.Rate = m_nTime1Rate;
	sd.SF1.Range = m_nShift1Range;
	sd.SF1.AutoOut = m_bAutoOut1;

	sd.SF2.Work = m_nShift2Work;
	sd.SF2.Unit = GetTimeUnitValueFromString(m_sTime2Unit);
	if((sd.SF2.Min = ConvHHMMtoMinute(m_sTime2Min)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME2_MIN));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET2), theApp.multiLang->GetTextItem(TDC_TIME_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((sd.SF2.Max = ConvHHMMtoMinute(m_sTime2Max)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME2_MAX));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET2), theApp.multiLang->GetTextItem(TDC_TIME_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	sd.SF2.Rate = m_nTime2Rate;
	sd.SF2.Range = m_nShift2Range;
	sd.SF2.AutoOut = m_bAutoOut2;

	sd.SF3.Work = m_nShift3Work;
	sd.SF3.Unit = GetTimeUnitValueFromString(m_sTime3Unit);
	if((sd.SF3.Min = ConvHHMMtoMinute(m_sTime3Min)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME3_MIN));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET3), theApp.multiLang->GetTextItem(TDC_TIME_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((sd.SF3.Max = ConvHHMMtoMinute(m_sTime3Max)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME3_MAX));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET3), theApp.multiLang->GetTextItem(TDC_TIME_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	sd.SF3.Rate = m_nTime3Rate;
	sd.SF3.Range = m_nShift3Range;
	sd.SF3.AutoOut = m_bAutoOut3;

	sd.SF4.Work = m_nShift4Work;
	sd.SF4.Unit = GetTimeUnitValueFromString(m_sTime4Unit);
	if((sd.SF4.Min = ConvHHMMtoMinute(m_sTime4Min)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME4_MIN));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET4), theApp.multiLang->GetTextItem(TDC_TIME_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((sd.SF4.Max = ConvHHMMtoMinute(m_sTime4Max)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME4_MAX));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET4), theApp.multiLang->GetTextItem(TDC_TIME_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	sd.SF4.Rate = m_nTime4Rate;
	sd.SF4.Range = m_nShift4Range;
	sd.SF4.AutoOut = m_bAutoOut4;

	sd.SF5.Work = m_nShift5Work;
	sd.SF5.Unit = GetTimeUnitValueFromString(m_sTime5Unit);
	if((sd.SF5.Min = ConvHHMMtoMinute(m_sTime5Min)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME5_MIN));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET5), theApp.multiLang->GetTextItem(TDC_TIME_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((sd.SF5.Max = ConvHHMMtoMinute(m_sTime5Max)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME5_MAX));
		str.Format("%s([%s] : %s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SHIFT_SET5), theApp.multiLang->GetTextItem(TDC_TIME_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	sd.SF5.Rate = m_nTime5Rate;
	sd.SF5.Range = m_nShift5Range;
	sd.SF5.AutoOut = m_bAutoOut5;

	CDialog::OnOK();		
}

void CDetailWorkShiftDlg::OnBtCancel() 
{
	CDialog::OnCancel();
}

HBRUSH CDetailWorkShiftDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CDetailWorkShiftDlg::OnSelchangeCbShift1Range()
{
	UpdateData(TRUE);
	if(m_nShift1Range == 0)
	{
		m_bAutoOut1 = false;
		GetDlgItem(IDC_CH_SHIFT1_AUTOOUT)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CH_SHIFT1_AUTOOUT)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CDetailWorkShiftDlg::OnSelchangeCbShift2Range()
{
	UpdateData(TRUE);
	if(m_nShift2Range == 0)
	{
		m_bAutoOut2 = false;
		GetDlgItem(IDC_CH_SHIFT2_AUTOOUT)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CH_SHIFT2_AUTOOUT)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CDetailWorkShiftDlg::OnSelchangeCbShift3Range()
{
	UpdateData(TRUE);
	if(m_nShift3Range == 0)
	{
		m_bAutoOut3 = false;
		GetDlgItem(IDC_CH_SHIFT3_AUTOOUT)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CH_SHIFT3_AUTOOUT)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CDetailWorkShiftDlg::OnSelchangeCbShift4Range()
{
	UpdateData(TRUE);
	if(m_nShift4Range == 0)
	{
		m_bAutoOut4 = false;
		GetDlgItem(IDC_CH_SHIFT4_AUTOOUT)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CH_SHIFT4_AUTOOUT)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CDetailWorkShiftDlg::OnSelchangeCbShift5Range()
{
	UpdateData(TRUE);
	if(m_nShift5Range == 0)
	{
		m_bAutoOut5 = false;
		GetDlgItem(IDC_CH_SHIFT5_AUTOOUT)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CH_SHIFT5_AUTOOUT)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}


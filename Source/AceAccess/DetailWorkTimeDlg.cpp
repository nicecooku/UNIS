// DetailWorkTimeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DetailWorkTimeDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDetailWorkTimeDlg dialog


CDetailWorkTimeDlg::CDetailWorkTimeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDetailWorkTimeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDetailWorkTimeDlg)
	m_nSumTrans = -1;
	m_sTimeUnit = _T("");
	m_sAddSum = _T("");
	m_sAddTime = _T("");
	m_sAddTimeCondi = _T("");
	m_sDelSum = _T("");
	m_sDelTime = _T("");
	m_sDelTimeCondi = _T("");
	m_sSumMax = _T("");
	m_sSumMin = _T("");
	m_sTimeMax = _T("");
	m_sTimeMin = _T("");
	m_nTimeRate = 0;
	m_nAddSumCondi = 0;
	m_nDelSumCondi = 0;
	//}}AFX_DATA_INIT
}


void CDetailWorkTimeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDetailWorkTimeDlg)
	DDX_Control(pDX, IDC_BT_SET, m_btSet);
	DDX_Control(pDX, IDC_BT_CANCEL, m_btCancel);
	DDX_Control(pDX, IDC_FR_SET_WORKTIME, m_frSetWorkTime);
	DDX_Control(pDX, IDC_FR_SET_SUMMARY, m_frSetSummary);
	DDX_CBIndex(pDX, IDC_CB_SUM_TRANS, m_nSumTrans);
	DDX_CBString(pDX, IDC_CB_TIME_UNIT, m_sTimeUnit);
	DDX_Text(pDX, IDC_ED_ADD_SUM, m_sAddSum);
	DDV_MaxChars(pDX, m_sAddSum, 6);
	DDX_Text(pDX, IDC_ED_ADD_TIME, m_sAddTime);
	DDV_MaxChars(pDX, m_sAddTime, 5);
	DDX_Text(pDX, IDC_ED_ADDTIME_CONDI, m_sAddTimeCondi);
	DDV_MaxChars(pDX, m_sAddTimeCondi, 5);
	DDX_Text(pDX, IDC_ED_DEL_SUM, m_sDelSum);
	DDV_MaxChars(pDX, m_sDelSum, 6);
	DDX_Text(pDX, IDC_ED_DEL_TIME, m_sDelTime);
	DDV_MaxChars(pDX, m_sDelTime, 5);
	DDX_Text(pDX, IDC_ED_DELTIME_CONDI, m_sDelTimeCondi);
	DDV_MaxChars(pDX, m_sDelTimeCondi, 5);
	DDX_Text(pDX, IDC_ED_SUM_MAX, m_sSumMax);
	DDV_MaxChars(pDX, m_sSumMax, 6);
	DDX_Text(pDX, IDC_ED_SUM_MIN, m_sSumMin);
	DDV_MaxChars(pDX, m_sSumMin, 6);
	DDX_Text(pDX, IDC_ED_TIME_MAX, m_sTimeMax);
	DDV_MaxChars(pDX, m_sTimeMax, 5);
	DDX_Text(pDX, IDC_ED_TIME_MIN, m_sTimeMin);
	DDV_MaxChars(pDX, m_sTimeMin, 5);
	DDX_Text(pDX, IDC_ED_TIME_RATE, m_nTimeRate);
	DDV_MinMaxLong(pDX, m_nTimeRate, 0, 9999);
	DDX_Text(pDX, IDC_ED_ADDSUM_CONDI, m_nAddSumCondi);
	DDV_MinMaxLong(pDX, m_nAddSumCondi, 0, 99);
	DDX_Text(pDX, IDC_ED_DELSUM_CONDI, m_nDelSumCondi);
	DDV_MinMaxLong(pDX, m_nDelSumCondi, 0, 99);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CDetailWorkTimeDlg, CDialog)
	//{{AFX_MSG_MAP(CDetailWorkTimeDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDetailWorkTimeDlg message handlers

BOOL CDetailWorkTimeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT1));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT2));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT7));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT8));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT3));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT4));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT5));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_UNIT))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_UNIT6));

	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	((CComboBox*)GetDlgItem(IDC_CB_SUM_TRANS))->AddString(theApp.multiLang->GetTextItem(TDC_WT6TIME));

	RefreshControls();
	RefreshData();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CDetailWorkTimeDlg::RefreshControls()
{
	// Title 변경
	SetWindowText((strTitle));

	// Text 변경
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CANCEL));
	GetDlgItem(IDC_ST_ADD_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ADD_TIME));
	GetDlgItem(IDC_ST_ADDTIME_CONDI)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ADDTIME_CONDI));
	GetDlgItem(IDC_ST_DEL_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DEL_TIME));
	GetDlgItem(IDC_ST_DELTIME_CONDI)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DELTIME_CONDI));
	GetDlgItem(IDC_ST_TIME_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MIN));
	GetDlgItem(IDC_ST_TIME_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_MAX));
	GetDlgItem(IDC_ST_TIME_UNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_UNIT));
	GetDlgItem(IDC_ST_TIME_RATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_RATE));
	GetDlgItem(IDC_ST_PERCENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERCENT));
	GetDlgItem(IDC_ST_ADD_SUM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ADD_SUM));
	GetDlgItem(IDC_ST_ADDSUM_CONDI)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ADDSUM_CONDI));
	GetDlgItem(IDC_ST_DEL_SUM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DEL_SUM));
	GetDlgItem(IDC_ST_DELSUM_CONDI)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DELSUM_CONDI));
	GetDlgItem(IDC_ST_SUM_MIN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUM_MIN));
	GetDlgItem(IDC_ST_SUM_MAX)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUM_MAX));
	GetDlgItem(IDC_ST_SUM_TRANS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUM_TRANS));

	// 버턴 변경
	m_btSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Frame 변경
	GetDlgItem(IDC_FR_SET_WORKTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_WORKTIME));
	m_frSetWorkTime.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SET_SUMMARY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_SUMMARY));
	m_frSetSummary.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

void CDetailWorkTimeDlg::RefreshData()
{
	// 근태처리 자료
	m_sTimeUnit = GetTimeUnitStringFromValue(wt.Unit);
	m_sAddTime = ConvHHMMfromMinute(wt.AddTime);
	m_sAddTimeCondi = ConvHHMMfromMinute(wt.AddCondi);
	m_sDelTime = ConvHHMMfromMinute(wt.DelTime);
	m_sDelTimeCondi = ConvHHMMfromMinute(wt.DelCondi);
	m_sTimeMin = ConvHHMMfromMinute(wt.Min);
	m_sTimeMax = ConvHHMMfromMinute(wt.Max);
	m_nTimeRate = wt.Rate;
	
	// 집계처리 자료
	m_sAddSum = ConvHHMMfromMinute(st.AddTime);
	m_nAddSumCondi = st.AddCondi;
	m_sDelSum = ConvHHMMfromMinute(st.DelTime);
	m_nDelSumCondi = st.DelCondi;
	m_sSumMin = ConvHHMMfromMinute(st.Min);
	m_sSumMax = ConvHHMMfromMinute(st.Max);
	m_nSumTrans = st.Trans;

	UpdateData(FALSE);
}

void CDetailWorkTimeDlg::OnBtSet() 
{
	UpdateData(TRUE);

	CString	str;

	// 근태처리
	wt.Unit = GetTimeUnitValueFromString(m_sTimeUnit);
	if((wt.AddTime = ConvHHMMtoMinute(m_sAddTime)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_ADD_TIME));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_ADD_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((wt.AddCondi = ConvHHMMtoMinute(m_sAddTimeCondi)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_ADDTIME_CONDI));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_ADDTIME_CONDI), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((wt.DelTime = ConvHHMMtoMinute(m_sDelTime)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_DEL_TIME));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_DEL_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((wt.DelCondi = ConvHHMMtoMinute(m_sDelTimeCondi)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_DELTIME_CONDI));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_DELTIME_CONDI), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((wt.Min = ConvHHMMtoMinute(m_sTimeMin)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME_MIN));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_TIME_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((wt.Max = ConvHHMMtoMinute(m_sTimeMax)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_TIME_MAX));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_TIME_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	wt.Rate = m_nTimeRate;

	// 집계 처리
	if((st.AddTime = ConvHHMMtoMinute(m_sAddSum)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_ADD_SUM));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_ADD_SUM), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	st.AddCondi = m_nAddSumCondi;
	if((st.DelTime = ConvHHMMtoMinute(m_sDelSum)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_DEL_SUM));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_DEL_SUM), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	st.DelCondi = m_nDelSumCondi;
	if((st.Min = ConvHHMMtoMinute(m_sSumMin)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_SUM_MIN));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SUM_MIN), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	if((st.Max = ConvHHMMtoMinute(m_sSumMax)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_SUM_MAX));
		str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), theApp.multiLang->GetTextItem(TDC_SUM_MAX), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
		AfxMessageBox(str); return;
	}
	st.Trans = m_nSumTrans;

	CDialog::OnOK();		
}

void CDetailWorkTimeDlg::OnBtCancel() 
{
	CDialog::OnCancel();
}

HBRUSH CDetailWorkTimeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


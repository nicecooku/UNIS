// DetailInoutDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DetailInoutDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDetailInoutDlg dialog


CDetailInoutDlg::CDetailInoutDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDetailInoutDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDetailInoutDlg)
	m_bAutoIn = FALSE;
	m_bAutoOut = FALSE;
	m_bExceptExit = FALSE;
	m_bExceptOut = FALSE;
	m_bRange1 = FALSE;
	m_bRange2 = FALSE;
	m_bRange3 = FALSE;
	m_sAutoInTime = _T("");
	m_sAutoOutTime = _T("");
	m_sExcept1TM1 = _T("");
	m_sRange1TM1 = _T("");
	m_sRange1TM2 = _T("");
	m_sRange2TM1 = _T("");
	m_sRange2TM2 = _T("");
	m_sRange3TM1 = _T("");
	m_sRange3TM2 = _T("");
	m_sExcept1TM2 = _T("");
	m_sExcept2TM2 = _T("");
	m_sExcept3TM2 = _T("");
	m_sExcept2TM1 = _T("");
	m_sExcept3TM1 = _T("");
	m_nExceptInMode = -1;
	m_nExceptRtnMode = -1;
	m_bRange4 = FALSE;
	m_sRange4TM1 = _T("");
	m_sRange4TM2 = _T("");
	m_bExcept1 = FALSE;
	m_bExcept2 = FALSE;
	m_bExcept3 = FALSE;
	m_bExcept4 = FALSE;
	m_bExcept5 = FALSE;
	m_sExcept4TM1 = _T("");
	m_sExcept4TM2 = _T("");
	m_sExcept5TM1 = _T("");
	m_sExcept5TM2 = _T("");
	m_sRangeTime1 = _T("");
	m_sRangeTime2 = _T("");
	//}}AFX_DATA_INIT
}


void CDetailInoutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDetailInoutDlg)
	DDX_Control(pDX, IDC_FR_MULTI_RANGE, m_frMultiRange);
	DDX_Control(pDX, IDC_FR_EXCEPT_TIME, m_frExceptTime);
	DDX_Control(pDX, IDC_FR_EXCEPT_RECORD, m_frExceptRecord);
	DDX_Control(pDX, IDC_FR_AUTO_RECORD, m_frAutoRecord);
	DDX_Control(pDX, IDC_BT_SET, m_btSet);
	DDX_Control(pDX, IDC_BT_CANCEL, m_btCancel);
	DDX_Check(pDX, IDC_CH_AUTO_IN, m_bAutoIn);
	DDX_Check(pDX, IDC_CH_AUTO_OUT, m_bAutoOut);
	DDX_Check(pDX, IDC_CH_EXCEPT_EXIT, m_bExceptExit);
	DDX_Check(pDX, IDC_CH_EXCEPT_OUT, m_bExceptOut);
	DDX_Check(pDX, IDC_CH_RANGE1, m_bRange1);
	DDX_Check(pDX, IDC_CH_RANGE2, m_bRange2);
	DDX_Check(pDX, IDC_CH_RANGE3, m_bRange3);
	DDX_Text(pDX, IDC_ED_AUTO_INTIME, m_sAutoInTime);
	DDV_MaxChars(pDX, m_sAutoInTime, 10);
	DDX_Text(pDX, IDC_ED_AUTO_OUTTIME, m_sAutoOutTime);
	DDV_MaxChars(pDX, m_sAutoOutTime, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT1_TM1, m_sExcept1TM1);
	DDV_MaxChars(pDX, m_sExcept1TM1, 10);
	DDX_Text(pDX, IDC_ED_RANGE1_TM1, m_sRange1TM1);
	DDV_MaxChars(pDX, m_sRange1TM1, 10);
	DDX_Text(pDX, IDC_ED_RANGE1_TM2, m_sRange1TM2);
	DDV_MaxChars(pDX, m_sRange1TM2, 10);
	DDX_Text(pDX, IDC_ED_RANGE2_TM1, m_sRange2TM1);
	DDV_MaxChars(pDX, m_sRange2TM1, 10);
	DDX_Text(pDX, IDC_ED_RANGE2_TM2, m_sRange2TM2);
	DDV_MaxChars(pDX, m_sRange2TM2, 10);
	DDX_Text(pDX, IDC_ED_RANGE3_TM1, m_sRange3TM1);
	DDV_MaxChars(pDX, m_sRange3TM1, 10);
	DDX_Text(pDX, IDC_ED_RANGE3_TM2, m_sRange3TM2);
	DDV_MaxChars(pDX, m_sRange3TM2, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT1_TM2, m_sExcept1TM2);
	DDV_MaxChars(pDX, m_sExcept1TM2, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT2_TM2, m_sExcept2TM2);
	DDV_MaxChars(pDX, m_sExcept2TM2, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT3_TM2, m_sExcept3TM2);
	DDV_MaxChars(pDX, m_sExcept3TM2, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT2_TM1, m_sExcept2TM1);
	DDV_MaxChars(pDX, m_sExcept2TM1, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT3_TM1, m_sExcept3TM1);
	DDV_MaxChars(pDX, m_sExcept3TM1, 10);
	DDX_CBIndex(pDX, IDC_CB_EXCEPT_IN_MODE, m_nExceptInMode);
	DDX_CBIndex(pDX, IDC_CB_EXCEPT_RTN_MODE, m_nExceptRtnMode);
	DDX_Check(pDX, IDC_CH_RANGE4, m_bRange4);
	DDX_Text(pDX, IDC_ED_RANGE4_TM1, m_sRange4TM1);
	DDV_MaxChars(pDX, m_sRange4TM1, 10);
	DDX_Text(pDX, IDC_ED_RANGE4_TM2, m_sRange4TM2);
	DDV_MaxChars(pDX, m_sRange4TM2, 10);
	DDX_Check(pDX, IDC_CH_EXCEPT1, m_bExcept1);
	DDX_Check(pDX, IDC_CH_EXCEPT2, m_bExcept2);
	DDX_Check(pDX, IDC_CH_EXCEPT3, m_bExcept3);
	DDX_Check(pDX, IDC_CH_EXCEPT4, m_bExcept4);
	DDX_Check(pDX, IDC_CH_EXCEPT5, m_bExcept5);
	DDX_Text(pDX, IDC_ED_EXCEPT4_TM1, m_sExcept4TM1);
	DDV_MaxChars(pDX, m_sExcept4TM1, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT4_TM2, m_sExcept4TM2);
	DDV_MaxChars(pDX, m_sExcept4TM2, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT5_TM1, m_sExcept5TM1);
	DDV_MaxChars(pDX, m_sExcept5TM1, 10);
	DDX_Text(pDX, IDC_ED_EXCEPT5_TM2, m_sExcept5TM2);
	DDV_MaxChars(pDX, m_sExcept5TM2, 10);
	DDX_Text(pDX, IDC_ED_RANGE_TM1, m_sRangeTime1);
	DDV_MaxChars(pDX, m_sRangeTime1, 10);
	DDX_Text(pDX, IDC_ED_RANGE_TM2, m_sRangeTime2);
	DDV_MaxChars(pDX, m_sRangeTime2, 10);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CDetailInoutDlg, CDialog)
	//{{AFX_MSG_MAP(CDetailInoutDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_BN_CLICKED(IDC_CH_AUTO_IN, OnChAutoIn)
	ON_BN_CLICKED(IDC_CH_AUTO_OUT, OnChAutoOut)
	ON_BN_CLICKED(IDC_CH_EXCEPT_EXIT, OnChExceptExit)
	ON_BN_CLICKED(IDC_CH_EXCEPT_OUT, OnChExceptOut)
	ON_BN_CLICKED(IDC_CH_RANGE1, OnChRange1)
	ON_BN_CLICKED(IDC_CH_RANGE2, OnChRange2)
	ON_BN_CLICKED(IDC_CH_RANGE3, OnChRange3)
	ON_BN_CLICKED(IDC_CH_EXCEPT1, OnChExcept1)
	ON_BN_CLICKED(IDC_CH_EXCEPT2, OnChExcept2)
	ON_BN_CLICKED(IDC_CH_EXCEPT3, OnChExcept3)
	ON_BN_CLICKED(IDC_CH_EXCEPT4, OnChExcept4)
	ON_BN_CLICKED(IDC_CH_EXCEPT5, OnChExcept5)
	ON_BN_CLICKED(IDC_CH_RANGE4, OnChRange4)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDetailInoutDlg message handlers

BOOL CDetailInoutDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	((CComboBox*)GetDlgItem(IDC_CB_EXCEPT_RTN_MODE))->AddString(theApp.multiLang->GetTextItem(TDC_SET_MODE0));
	((CComboBox*)GetDlgItem(IDC_CB_EXCEPT_RTN_MODE))->AddString(theApp.multiLang->GetTextItem(TDC_SET_MODE2));
	((CComboBox*)GetDlgItem(IDC_CB_EXCEPT_IN_MODE))->AddString(theApp.multiLang->GetTextItem(TDC_SET_MODE0));
	((CComboBox*)GetDlgItem(IDC_CB_EXCEPT_IN_MODE))->AddString(theApp.multiLang->GetTextItem(TDC_SET_MODE3));

	RefreshControls();
	RefreshData();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CDetailInoutDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_DETAIL_INOUT));

	// Text 변경
	GetDlgItem(IDC_ST_RANGE_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RANGE_TIME));
	GetDlgItem(IDC_CH_AUTO_IN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTO_IN));
	GetDlgItem(IDC_CH_AUTO_OUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTO_OUT));
	GetDlgItem(IDC_CH_RANGE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RANGE1));
	GetDlgItem(IDC_CH_RANGE2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RANGE2));
	GetDlgItem(IDC_CH_RANGE3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RANGE3));
	GetDlgItem(IDC_CH_RANGE4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RANGE4));
	GetDlgItem(IDC_CH_EXCEPT1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT1_TIME));
	GetDlgItem(IDC_CH_EXCEPT2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT2_TIME));
	GetDlgItem(IDC_CH_EXCEPT3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT3_TIME));
	GetDlgItem(IDC_CH_EXCEPT4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT4_TIME));
	GetDlgItem(IDC_CH_EXCEPT5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT5_TIME));
	GetDlgItem(IDC_CH_EXCEPT_EXIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_EXIT));
	GetDlgItem(IDC_ST_EXCEPT_RTN_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_RTN_MODE));
	GetDlgItem(IDC_CH_EXCEPT_OUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_OUT));
	GetDlgItem(IDC_ST_EXCEPT_IN_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_IN_MODE));
	GetDlgItem(IDC_ST_FROMTO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO6)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO7)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO8)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO9)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CANCEL));

	// 버턴 변경
	m_btSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Frame 변경
	GetDlgItem(IDC_FR_AUTO_RECORD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTO_RECORD));
	m_frAutoRecord.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_EXCEPT_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_TIME));
	m_frExceptTime.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_EXCEPT_RECORD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_EXCEPT_RECORD));
	m_frExceptRecord.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_MULTI_RANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_MULTI_RANGE));
	m_frMultiRange.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

void CDetailInoutDlg::RefreshData()
{
	m_sRangeTime1 = ConvDHHMMfromMinute(sd.RangeTime1);
	m_sRangeTime2 = ConvDHHMMfromMinute(sd.RangeTime2);

	if(sd.MultiRange == 0) // 단일구간 적용
	{
		GetDlgItem(IDC_CH_RANGE1)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_RANGE2)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_RANGE3)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_RANGE4)->EnableWindow(FALSE);
		m_bRange1 = m_bRange2 = m_bRange3 = m_bRange4 = FALSE;
		m_sRange1TM1 = m_sRange1TM2 = " 00:00";
		m_sRange2TM1 = m_sRange2TM2 = " 00:00";
		m_sRange3TM1 = m_sRange3TM2 = " 00:00";
		m_sRange4TM1 = m_sRange4TM2 = " 00:00";
		// 자동 기록 생성
		if(sd.AutoInTime == -1)
		{
			m_bAutoIn = false;
			m_sAutoInTime = " 00:00";
		}
		else
		{
			m_bAutoIn = true;
			m_sAutoInTime = ConvDHHMMfromMinute(sd.AutoInTime);
		}
		if(sd.AutoOutTime == -1)
		{
			m_bAutoOut = false;
			m_sAutoOutTime = " 00:00";
		}
		else
		{
			m_bAutoOut = true;
			m_sAutoOutTime = ConvDHHMMfromMinute(sd.AutoOutTime);
		}
	}
	else // 다중 구간 적용
	{
		if(sd.Range1tm1 == -1 || sd.Range1tm2 == -1)
		{
			m_bRange1 = FALSE;
			m_sRange1TM1 = m_sRange1TM2 = " 00:00";
		}
		else
		{
			m_bRange1 = TRUE;
			m_sRange1TM1 = ConvDHHMMfromMinute(sd.Range1tm1);
			m_sRange1TM2 = ConvDHHMMfromMinute(sd.Range1tm2);
		}
		if(sd.Range2tm1 == -1 || sd.Range2tm2 == -1)
		{
			m_bRange2 = FALSE;
			m_sRange2TM1 = m_sRange2TM2 = " 00:00";
		}
		else
		{
			m_bRange2 = TRUE;
			m_sRange2TM1 = ConvDHHMMfromMinute(sd.Range2tm1);
			m_sRange2TM2 = ConvDHHMMfromMinute(sd.Range2tm2);
		}
		if(sd.Range3tm1 == -1 || sd.Range3tm2 == -1)
		{
			m_bRange3 = FALSE;
			m_sRange3TM1 = m_sRange3TM2 = " 00:00";
		}
		else
		{
			m_bRange3 = TRUE;
			m_sRange3TM1 = ConvDHHMMfromMinute(sd.Range3tm1);
			m_sRange3TM2 = ConvDHHMMfromMinute(sd.Range3tm2);
		}
		if(sd.Range4tm1 == -1 || sd.Range4tm2 == -1)
		{
			m_bRange4 = FALSE;
			m_sRange4TM1 = m_sRange4TM2 = " 00:00";
		}
		else
		{
			m_bRange4 = TRUE;
			m_sRange4TM1 = ConvDHHMMfromMinute(sd.Range4tm1);
			m_sRange4TM2 = ConvDHHMMfromMinute(sd.Range4tm2);
		}
		// 자동 기록 생성 ==> 미사용
		GetDlgItem(IDC_CH_AUTO_IN)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_AUTO_OUT)->EnableWindow(FALSE);
		m_bAutoIn = false;
		m_bAutoOut = false;
	}

	// 고정 제외시간 셋팅
	if(sd.Except1tm1 == -1 || sd.Except1tm2 == -1)
	{
		m_bExcept1 = FALSE;
		m_sExcept1TM1 = m_sExcept1TM2 = " 00:00";
	}
	else
	{
		m_bExcept1 = TRUE;
		m_sExcept1TM1 = ConvDHHMMfromMinute(sd.Except1tm1);
		m_sExcept1TM2 = ConvDHHMMfromMinute(sd.Except1tm2);
	}
	if(sd.Except2tm1 == -1 || sd.Except2tm2 == -1)
	{
		m_bExcept2 = FALSE;
		m_sExcept2TM1 = m_sExcept2TM2 = " 00:00";
	}
	else
	{
		m_bExcept2 = TRUE;
		m_sExcept2TM1 = ConvDHHMMfromMinute(sd.Except2tm1);
		m_sExcept2TM2 = ConvDHHMMfromMinute(sd.Except2tm2);
	}
	if(sd.Except3tm1 == -1 || sd.Except3tm2 == -1)
	{
		m_bExcept3 = FALSE;
		m_sExcept3TM1 = m_sExcept3TM2 = " 00:00";
	}
	else
	{
		m_bExcept3 = TRUE;
		m_sExcept3TM1 = ConvDHHMMfromMinute(sd.Except3tm1);
		m_sExcept3TM2 = ConvDHHMMfromMinute(sd.Except3tm2);
	}
	if(sd.Except4tm1 == -1 || sd.Except4tm2 == -1)
	{
		m_bExcept4 = FALSE;
		m_sExcept4TM1 = m_sExcept4TM2 = " 00:00";
	}
	else
	{
		m_bExcept4 = TRUE;
		m_sExcept4TM1 = ConvDHHMMfromMinute(sd.Except4tm1);
		m_sExcept4TM2 = ConvDHHMMfromMinute(sd.Except4tm2);
	}
	if(sd.Except5tm1 == -1 || sd.Except5tm2 == -1)
	{
		m_bExcept5 = FALSE;
		m_sExcept5TM1 = m_sExcept5TM2 = " 00:00";
	}
	else
	{
		m_bExcept5 = TRUE;
		m_sExcept5TM1 = ConvDHHMMfromMinute(sd.Except5tm1);
		m_sExcept5TM2 = ConvDHHMMfromMinute(sd.Except5tm2);
	}

	// 기록 제외시간 셋팅
	if(sd.ExceptExit == 0) m_bExceptExit = false;
	else m_bExceptExit = true;
	m_nExceptRtnMode = sd.ExceptRtnMode;
	if(sd.ExceptOut == 0) m_bExceptOut = false;
	else m_bExceptOut = true;
	m_nExceptInMode = sd.ExceptInMode;

	UpdateData(FALSE);

	OnChAutoIn();
	OnChAutoOut();
	OnChRange1();
	OnChRange2();
	OnChRange3();
	OnChRange4();
	OnChExcept1();
	OnChExcept2();
	OnChExcept3();
	OnChExcept4();
	OnChExcept5();
	OnChExceptExit();
	OnChExceptOut();
}

void CDetailInoutDlg::OnBtSet() 
{
	UpdateData(TRUE);

	CString	str;
	// 전체 가능 구간 check
	if((sd.RangeTime1 = ConvDHHMMtoMinute(m_sRangeTime1)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM1));
		str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
		AfxMessageBox(str); return;
	}
	if((sd.RangeTime2 = ConvDHHMMtoMinute(m_sRangeTime2)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM2));
		str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
		AfxMessageBox(str); return;
	}
	if(sd.RangeTime1 >= sd.RangeTime2)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM1));
		str.Format("[%s] : %s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_RANGE));
		AfxMessageBox(str); return;
	}
	// 세부 시간항목 체크
	// 자동 출퇴근 처리
	if(!GetClockTime(m_bAutoIn, sd.AutoInTime, GetDlgItem(IDC_ED_AUTO_INTIME), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_AUTO_IN))) return;
	if(!GetClockTime(m_bAutoOut, sd.AutoOutTime, GetDlgItem(IDC_ED_AUTO_OUTTIME), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_AUTO_OUT))) return;

	// 기록 제외 시간 처리
	if(m_bExceptExit) sd.ExceptExit = 1;
	else sd.ExceptExit = 0;
	sd.ExceptRtnMode = m_nExceptRtnMode;
	if(m_bExceptOut) sd.ExceptOut = 1;
	else sd.ExceptOut = 0;
	sd.ExceptInMode = m_nExceptInMode;

	// 고정 제외 시간 처리
	if(!GetAreaTimes(m_bExcept1, sd.Except1tm1, sd.Except1tm2, GetDlgItem(IDC_ED_EXCEPT1_TM1), GetDlgItem(IDC_ED_EXCEPT1_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_EXCEPT1_TIME))) return;
	if(!GetAreaTimes(m_bExcept2, sd.Except2tm1, sd.Except2tm2, GetDlgItem(IDC_ED_EXCEPT2_TM1), GetDlgItem(IDC_ED_EXCEPT2_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_EXCEPT2_TIME))) return;
	if(!GetAreaTimes(m_bExcept3, sd.Except3tm1, sd.Except3tm2, GetDlgItem(IDC_ED_EXCEPT3_TM1), GetDlgItem(IDC_ED_EXCEPT3_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_EXCEPT3_TIME))) return;
	if(!GetAreaTimes(m_bExcept4, sd.Except4tm1, sd.Except4tm2, GetDlgItem(IDC_ED_EXCEPT4_TM1), GetDlgItem(IDC_ED_EXCEPT4_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_EXCEPT4_TIME))) return;
	if(!GetAreaTimes(m_bExcept5, sd.Except5tm1, sd.Except5tm2, GetDlgItem(IDC_ED_EXCEPT5_TM1), GetDlgItem(IDC_ED_EXCEPT5_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_EXCEPT5_TIME))) return;

	// 다중 구간 시간범위 체크
	if(!GetAreaTimes(m_bRange1, sd.Range1tm1, sd.Range1tm2, GetDlgItem(IDC_ED_RANGE1_TM1), GetDlgItem(IDC_ED_RANGE1_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_RANGE1))) return;
	if(!GetAreaTimes(m_bRange2, sd.Range2tm1, sd.Range2tm2, GetDlgItem(IDC_ED_RANGE2_TM1), GetDlgItem(IDC_ED_RANGE2_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_RANGE2))) return;
	if(!GetAreaTimes(m_bRange3, sd.Range3tm1, sd.Range3tm2, GetDlgItem(IDC_ED_RANGE3_TM1), GetDlgItem(IDC_ED_RANGE3_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_RANGE3))) return;
	if(!GetAreaTimes(m_bRange4, sd.Range4tm1, sd.Range4tm2, GetDlgItem(IDC_ED_RANGE4_TM1), GetDlgItem(IDC_ED_RANGE4_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_RANGE4))) return;

	CDialog::OnOK();		
}

void CDetailInoutDlg::OnBtCancel() 
{
	CDialog::OnCancel();
}

HBRUSH CDetailInoutDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CDetailInoutDlg::OnChAutoIn() 
{
	UpdateData(TRUE);
	if(m_bAutoIn)
	{
		GetDlgItem(IDC_ED_AUTO_INTIME)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_AUTO_INTIME)->EnableWindow(FALSE);
		m_sAutoInTime = " 00:00";
		UpdateData(FALSE);
	}
}

void CDetailInoutDlg::OnChAutoOut() 
{
	UpdateData(TRUE);
	if(m_bAutoOut)
	{
		GetDlgItem(IDC_ED_AUTO_OUTTIME)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_AUTO_OUTTIME)->EnableWindow(FALSE);
		m_sAutoOutTime = " 00:00";
		UpdateData(FALSE);
	}
}

void CDetailInoutDlg::OnChExceptExit() 
{
	UpdateData(TRUE);
	if(m_bExceptExit)
	{
		GetDlgItem(IDC_CB_EXCEPT_RTN_MODE)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CB_EXCEPT_RTN_MODE)->EnableWindow(FALSE);
		m_nExceptRtnMode = 0;
		UpdateData(FALSE);
	}
}

void CDetailInoutDlg::OnChExceptOut() 
{
	UpdateData(TRUE);
	if(m_bExceptOut)
	{
		GetDlgItem(IDC_CB_EXCEPT_IN_MODE)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CB_EXCEPT_IN_MODE)->EnableWindow(FALSE);
		m_nExceptInMode = 0;
		UpdateData(FALSE);
	}
}

void CDetailInoutDlg::OnChExcept1() 
{
	UpdateData(TRUE);
	if(m_bExcept1)
	{
		GetDlgItem(IDC_ED_EXCEPT1_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_EXCEPT1_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_EXCEPT1_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_EXCEPT1_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChExcept2() 
{
	UpdateData(TRUE);
	if(m_bExcept2)
	{
		GetDlgItem(IDC_ED_EXCEPT2_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_EXCEPT2_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_EXCEPT2_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_EXCEPT2_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChExcept3() 
{
	UpdateData(TRUE);
	if(m_bExcept3)
	{
		GetDlgItem(IDC_ED_EXCEPT3_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_EXCEPT3_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_EXCEPT3_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_EXCEPT3_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChExcept4() 
{
	UpdateData(TRUE);
	if(m_bExcept4)
	{
		GetDlgItem(IDC_ED_EXCEPT4_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_EXCEPT4_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_EXCEPT4_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_EXCEPT4_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChExcept5() 
{
	UpdateData(TRUE);
	if(m_bExcept5)
	{
		GetDlgItem(IDC_ED_EXCEPT5_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_EXCEPT5_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_EXCEPT5_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_EXCEPT5_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChRange1() 
{
	UpdateData(TRUE);
	if(m_bRange1)
	{
		GetDlgItem(IDC_ED_RANGE1_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RANGE1_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_RANGE1_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RANGE1_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChRange2() 
{
	UpdateData(TRUE);
	if(m_bRange2)
	{
		GetDlgItem(IDC_ED_RANGE2_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RANGE2_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_RANGE2_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RANGE2_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChRange3() 
{
	UpdateData(TRUE);
	if(m_bRange3)
	{
		GetDlgItem(IDC_ED_RANGE3_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RANGE3_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_RANGE3_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RANGE3_TM2)->EnableWindow(FALSE);
	}
}

void CDetailInoutDlg::OnChRange4() 
{
	UpdateData(TRUE);
	if(m_bRange4)
	{
		GetDlgItem(IDC_ED_RANGE4_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RANGE4_TM2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_RANGE4_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RANGE4_TM2)->EnableWindow(FALSE);
	}
}

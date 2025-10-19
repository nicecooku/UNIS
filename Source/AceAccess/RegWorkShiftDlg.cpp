// RegWorkShiftDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MainFrm.h"
#include "RegWorkShiftDlg.h"
#include "DetailInoutDlg.h"
#include "DetailWorkShiftDlg.h"
#include "ViewWork.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegWorkShiftDlg dialog


CRegWorkShiftDlg::CRegWorkShiftDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegWorkShiftDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegWorkShiftDlg)
	m_bLackTime = FALSE;
	m_bLateTime = FALSE;
	m_sCode = _T("");
	m_sName = _T("");
	m_nShift1Type = -1;
	m_nShift2Type = -1;
	m_nShift3Type = -1;
	m_nShift4Type = -1;
	m_nShift5Type = -1;
	m_nShift1Work = -1;
	m_nShift2Work = -1;
	m_nShift3Work = -1;
	m_nShift4Work = -1;
	m_nShift5Work = -1;
	m_sLackTime = _T("");
	m_sLateTime = _T("");
	m_sShift1Time1 = _T("");
	m_sShift1Time2 = _T("");
	m_sShift2Time1 = _T("");
	m_sShift2Time2 = _T("");
	m_sShift3Time1 = _T("");
	m_sShift3Time2 = _T("");
	m_sShift4Time1 = _T("");
	m_sShift4Time2 = _T("");
	m_sShift5Time1 = _T("");
	m_sShift5Time2 = _T("");
	m_nInOutMode = -1;
	m_sRangeTime1 = _T("");
	m_sRangeTime2 = _T("");
	m_bMultiRange = FALSE;
	m_bIgnoreAbsent = FALSE;
	//}}AFX_DATA_INIT
	strCode = "";
}


void CRegWorkShiftDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegWorkShiftDlg)
	DDX_Control(pDX, IDC_BT_DETAIL_INOUT, m_btDetailInout);
	DDX_Control(pDX, IDC_FR_SET_WORKTIME, m_frSetWorkTime);
	DDX_Control(pDX, IDC_FR_SET_INOUT, m_frSetInout);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_FR_INPUTINFO, m_frInputInfo);
	DDX_Control(pDX, IDC_BT_REGIST, m_btRegist);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btModify);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_SHIFT, m_btDetailWorkShift);
	DDX_Control(pDX, IDC_BT_DELETE, m_btDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Check(pDX, IDC_CH_LACK_TIME, m_bLackTime);
	DDX_Check(pDX, IDC_CH_LATE_TIME, m_bLateTime);
	DDX_Text(pDX, IDC_ED_CODE, m_sCode);
	DDV_MaxChars(pDX, m_sCode, 2);
	DDX_Text(pDX, IDC_ED_NAME, m_sName);
	DDV_MaxChars(pDX, m_sName, 30);
	DDX_CBIndex(pDX, IDC_CB_SHIFT1_TYPE, m_nShift1Type);
	DDX_CBIndex(pDX, IDC_CB_SHIFT2_TYPE, m_nShift2Type);
	DDX_CBIndex(pDX, IDC_CB_SHIFT3_TYPE, m_nShift3Type);
	DDX_CBIndex(pDX, IDC_CB_SHIFT4_TYPE, m_nShift4Type);
	DDX_CBIndex(pDX, IDC_CB_SHIFT5_TYPE, m_nShift5Type);
	DDX_CBIndex(pDX, IDC_CB_SHIFT1_WORK, m_nShift1Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT2_WORK, m_nShift2Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT3_WORK, m_nShift3Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT4_WORK, m_nShift4Work);
	DDX_CBIndex(pDX, IDC_CB_SHIFT5_WORK, m_nShift5Work);
	DDX_Text(pDX, IDC_ED_LACK_TIME, m_sLackTime);
	DDX_Text(pDX, IDC_ED_LATE_TIME, m_sLateTime);
	DDX_Text(pDX, IDC_ED_SHIFT1_TM1, m_sShift1Time1);
	DDX_Text(pDX, IDC_ED_SHIFT1_TM2, m_sShift1Time2);
	DDX_Text(pDX, IDC_ED_SHIFT2_TM1, m_sShift2Time1);
	DDX_Text(pDX, IDC_ED_SHIFT2_TM2, m_sShift2Time2);
	DDX_Text(pDX, IDC_ED_SHIFT3_TM1, m_sShift3Time1);
	DDX_Text(pDX, IDC_ED_SHIFT3_TM2, m_sShift3Time2);
	DDX_Text(pDX, IDC_ED_SHIFT4_TM1, m_sShift4Time1);
	DDX_Text(pDX, IDC_ED_SHIFT4_TM2, m_sShift4Time2);
	DDX_Text(pDX, IDC_ED_SHIFT5_TM1, m_sShift5Time1);
	DDX_Text(pDX, IDC_ED_SHIFT5_TM2, m_sShift5Time2);
	DDX_CBIndex(pDX, IDC_CB_INOUT_MODE, m_nInOutMode);
	DDX_Text(pDX, IDC_ED_RANGE_TM1, m_sRangeTime1);
	DDV_MaxChars(pDX, m_sRangeTime1, 10);
	DDX_Text(pDX, IDC_ED_RANGE_TM2, m_sRangeTime2);
	DDV_MaxChars(pDX, m_sRangeTime2, 10);
	DDX_Check(pDX, IDC_CH_MULTI_RANGE, m_bMultiRange);
	DDX_Check(pDX, IDC_CH_IGNORE_ABSENT, m_bIgnoreAbsent);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegWorkShiftDlg, CDialog)
	//{{AFX_MSG_MAP(CRegWorkShiftDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_SHIFT, OnBtDetailWorkShift)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT1_WORK, OnSelchangeCbShift1Work)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT2_WORK, OnSelchangeCbShift2Work)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT3_WORK, OnSelchangeCbShift3Work)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT4_WORK, OnSelchangeCbShift4Work)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT5_WORK, OnSelchangeCbShift5Work)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT1_TYPE, OnSelchangeCbShift1Type)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT2_TYPE, OnSelchangeCbShift2Type)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT3_TYPE, OnSelchangeCbShift3Type)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT4_TYPE, OnSelchangeCbShift4Type)
	ON_CBN_SELCHANGE(IDC_CB_SHIFT5_TYPE, OnSelchangeCbShift5Type)
	ON_BN_CLICKED(IDC_CH_LACK_TIME, OnChLackTime)
	ON_BN_CLICKED(IDC_CH_LATE_TIME, OnChLateTime)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_BN_CLICKED(IDC_BT_DETAIL_INOUT, OnBtDetailInout)
	ON_BN_CLICKED(IDC_CH_MULTI_RANGE, OnChMultiRange)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegWorkShiftDlg message handlers
BOOL CRegWorkShiftDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 60);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 125);
	m_lcList.SetRowHeight(16);

	((CComboBox*)GetDlgItem(IDC_CB_INOUT_MODE))->AddString(theApp.multiLang->GetTextItem(TDC_SET_MODE0));
	((CComboBox*)GetDlgItem(IDC_CB_INOUT_MODE))->AddString(theApp.multiLang->GetTextItem(TDC_SET_MODE1));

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

	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE2));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT1_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE3));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE2));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT2_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE3));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE2));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT3_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE3));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE2));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT4_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE3));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE0));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE2));
	((CComboBox*)GetDlgItem(IDC_CB_SHIFT5_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SHIFTTYPE3));

	RefreshControls();

	// 등록된 코드 리스트
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listShift);
	m_lcList.DeleteItem(0); 	// 기본코드 삭제

	RefreshData(strCode);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegWorkShiftDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_WORK_SHIFT));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));	
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));	
	GetDlgItem(IDC_BT_DETAIL_INOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DETAIL_INOUT));
	GetDlgItem(IDC_BT_DETAIL_WORK_SHIFT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DETAIL_WORK_SHIFT));
	GetDlgItem(IDC_ST_TIME_SAMPLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE));
	GetDlgItem(IDC_ST_INOUT_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_INOUT_MODE));
	GetDlgItem(IDC_ST_RANGE_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RANGE_TIME));
	GetDlgItem(IDC_CH_IGNORE_ABSENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_IGNORE_ABSENT));
	GetDlgItem(IDC_CH_LATE_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_LATE_TIME));
	GetDlgItem(IDC_CH_LACK_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_LACK_TIME));
	GetDlgItem(IDC_CH_MULTI_RANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MULTI_RANGE));
	GetDlgItem(IDC_ST_SHIFT_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_WORK));
	GetDlgItem(IDC_ST_SHIFT_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_TYPE));
	GetDlgItem(IDC_ST_FROMTO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_FROMTO5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_TIME1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME1));
	GetDlgItem(IDC_ST_TIME2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME2));

	GetDlgItem(IDC_ST_SET1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET1));
	GetDlgItem(IDC_ST_SET2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET2));
	GetDlgItem(IDC_ST_SET3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET3));
	GetDlgItem(IDC_ST_SET4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET4));
	GetDlgItem(IDC_ST_SET5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SHIFT_SET5));

	// 버턴 변경
	m_btRegist.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailInout.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkShift.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	
	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SET_INOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_INOUT));
	m_frSetInout.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	GetDlgItem(IDC_FR_SET_WORKTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_WORKTIME));
	m_frSetWorkTime.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);

}

bool CRegWorkShiftDlg::RefreshData(LPCSTR code)
{
	char	sCode[5], sName[31];

	if(strlen(code) == 0) // 각 항목 초기화
	{
		sprintf(sCode, "");
		sprintf(sName, "");
		sd.InOutMode = 0;	//모드 구분없음
		sd.RangeTime1 = 1440; // " 00:00"
		sd.RangeTime2 = 1440; // " 00:00"
		sd.IgnoreAbsent = 0;	// 결근시 일단 결근으로 처리(무시안함)
		sd.MultiRange = 0;		// 다중 출퇴근 구간 미적용
		sd.LateTime = -1;
		sd.LackTime = -1; 
		sd.AutoInTime = -1;
		sd.AutoOutTime = -1;
		sd.Range1tm1 = -1;
		sd.Range1tm2 = -1;
		sd.Range2tm1 = -1;
		sd.Range2tm2 = -1;
		sd.Range3tm1 = -1;
		sd.Range3tm2 = -1;
		sd.Range4tm1 = -1;
		sd.Range4tm2 = -1;
		sd.ExceptExit = 0; // 외근시간 제외없음
		sd.ExceptRtnMode = 0; // 모든 모드 적용
		sd.ExceptOut = 0; // 퇴근시간 제외없음
		sd.ExceptInMode = 0; // 모든 모드 적용
		sd.Except1tm1 = -1;
		sd.Except1tm2 = -1;
		sd.Except2tm1 = -1;
		sd.Except2tm2 = -1;
		sd.Except3tm1 = -1;
		sd.Except3tm2 = -1;
		sd.Except4tm1 = -1;
		sd.Except4tm2 = -1;
		sd.Except5tm1 = -1;
		sd.Except5tm2 = -1;
		sd.SF1.Work = 0;
		sd.SF1.Type = 0;
		sd.SF1.Time1 = 1440; // " 00:00"
		sd.SF1.Time2 = 1440; // " 00:00"
		sd.SF1.Range = 0;
		sd.SF1.AutoOut = 0;
		sd.SF1.Unit = 0;
		sd.SF1.Min = 0;
		sd.SF1.Max = 5940; // 99:00
		sd.SF1.Rate = 100;
		sd.SF2.Work = 0;
		sd.SF2.Type = 0;
		sd.SF2.Time1 = 1440; // " 00:00"
		sd.SF2.Time2 = 1440; // " 00:00"
		sd.SF2.Range = 0;
		sd.SF2.AutoOut = 0;
		sd.SF2.Unit = 0;
		sd.SF2.Min = 0;
		sd.SF2.Max = 5940; // 99:00
		sd.SF2.Rate = 100;
		sd.SF3.Work = 0;
		sd.SF3.Type = 0;
		sd.SF3.Time1 = 1440; // " 00:00"
		sd.SF3.Time2 = 1440; // " 00:00"
		sd.SF3.Range = 0;
		sd.SF3.AutoOut = 0;
		sd.SF3.Unit = 0;
		sd.SF3.Min = 0;
		sd.SF3.Max = 5940; // 99:00
		sd.SF3.Rate = 100;
		sd.SF4.Work = 0;
		sd.SF4.Type = 0;
		sd.SF4.Time1 = 1440; // " 00:00"
		sd.SF4.Time2 = 1440; // " 00:00"
		sd.SF4.Range = 0;
		sd.SF4.AutoOut = 0;
		sd.SF4.Unit = 0;
		sd.SF4.Min = 0;
		sd.SF4.Max = 5940; // 99:00
		sd.SF4.Rate = 100;
		sd.SF5.Work = 0;
		sd.SF5.Type = 0;
		sd.SF5.Time1 = 1440; // " 00:00"
		sd.SF5.Time2 = 1440; // " 00:00"
		sd.SF5.Range = 0;
		sd.SF5.AutoOut = 0;
		sd.SF5.Unit = 0;
		sd.SF5.Min = 0;
		sd.SF5.Max = 5940; // 99:00
		sd.SF5.Rate = 100;
	}
	else
	{
		memset(&sd, 0, sizeof(stShiftData));
		strcpy(sCode, code);
		// 해당 코드의 데이타 DB에서 얻어오자
		long	l_size = 4;
		long	len;

		CString	strQ;
		strQ.Format("where C_Code = '%s'", sCode);
		BYTE retVal = theApp.udb.dbRecordRead("wWorkShift", 82, strQ,
				"C_Name", COL_VCHAR, sName, sizeof sName, &len,
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size, &len,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size, &len,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size, &len,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size, &len,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size, &len,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size, &len,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size, &len,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size, &len,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size, &len,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size, &len,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size, &len,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size, &len,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size, &len,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size, &len,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size, &len,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size, &len,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size, &len,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size, &len,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size, &len,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size, &len,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size, &len,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size, &len,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size, &len,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size, &len,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size, &len,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size, &len,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size, &len,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size, &len,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size, &len,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size, &len,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size, &len,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size, &len,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size, &len,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size, &len,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size, &len,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size, &len,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size, &len,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size, &len,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size, &len,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size, &len,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size, &len,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size, &len,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size, &len,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size, &len,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size, &len,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size, &len,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size, &len,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size, &len,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size, &len,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size, &len,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size, &len,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size, &len,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size, &len,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size, &len,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size, &len,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size, &len,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size, &len,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size, &len,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size, &len,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size, &len,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size, &len,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size, &len,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size, &len,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size, &len,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size, &len,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size, &len,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size, &len,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size, &len,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size, &len,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size, &len,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size, &len,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size, &len,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size, &len,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size, &len,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size, &len,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size, &len,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size, &len,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size, &len,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size, &len,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size, &len,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size, &len);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[R:wWorkShift] Fail to Read Shift Data.!!!");
			return false;
		}
	}

	// 자료 화면 출력
	m_sCode = sCode;
	m_sName = sName;
	m_nInOutMode = sd.InOutMode;
	m_sRangeTime1 = ConvDHHMMfromMinute(sd.RangeTime1);
	m_sRangeTime2 = ConvDHHMMfromMinute(sd.RangeTime2);
	if(sd.LateTime == -1)
	{
		m_bLateTime = false;
		m_sLateTime = " 00:00";
	}
	else
	{
		m_bLateTime = true;
		m_sLateTime = ConvDHHMMfromMinute(sd.LateTime);
	}
	if(sd.LackTime == -1)
	{
		m_bLackTime = false;
		m_sLackTime = " 00:00";
	}
	else
	{
		m_bLackTime = true;
		m_sLackTime = ConvDHHMMfromMinute(sd.LackTime);
	}
	m_bIgnoreAbsent = sd.IgnoreAbsent;
	m_bMultiRange = sd.MultiRange;
	// 제1설정
	m_nShift1Work = sd.SF1.Work;
	m_nShift1Type = sd.SF1.Type;
	if(sd.SF1.Type == 1) // DHHMM 형태 입력
	{
		m_sShift1Time1 = ConvDHHMMfromMinute(sd.SF1.Time1);
		m_sShift1Time2 = ConvDHHMMfromMinute(sd.SF1.Time2);
	}
	else // HHMM 형태 입력
	{
		m_sShift1Time1 = ConvHHMMfromMinute(sd.SF1.Time1);
		m_sShift1Time2 = ConvHHMMfromMinute(sd.SF1.Time2);
	}
	// 제2설정
	m_nShift2Work = sd.SF2.Work;
	m_nShift2Type = sd.SF2.Type;
	if(sd.SF2.Type == 1) // DHHMM 형태 입력
	{
		m_sShift2Time1 = ConvDHHMMfromMinute(sd.SF2.Time1);
		m_sShift2Time2 = ConvDHHMMfromMinute(sd.SF2.Time2);
	}
	else // HHMM 형태 입력
	{
		m_sShift2Time1 = ConvHHMMfromMinute(sd.SF2.Time1);
		m_sShift2Time2 = ConvHHMMfromMinute(sd.SF2.Time2);
	}
	// 제3설정
	m_nShift3Work = sd.SF3.Work;
	m_nShift3Type = sd.SF3.Type;
	if(sd.SF3.Type == 1) // DHHMM 형태 입력
	{
		m_sShift3Time1 = ConvDHHMMfromMinute(sd.SF3.Time1);
		m_sShift3Time2 = ConvDHHMMfromMinute(sd.SF3.Time2);
	}
	else // HHMM 형태 입력
	{
		m_sShift3Time1 = ConvHHMMfromMinute(sd.SF3.Time1);
		m_sShift3Time2 = ConvHHMMfromMinute(sd.SF3.Time2);
	}
	// 제4설정
	m_nShift4Work = sd.SF4.Work;
	m_nShift4Type = sd.SF4.Type;
	if(sd.SF4.Type == 1) // DHHMM 형태 입력
	{
		m_sShift4Time1 = ConvDHHMMfromMinute(sd.SF4.Time1);
		m_sShift4Time2 = ConvDHHMMfromMinute(sd.SF4.Time2);
	}
	else // HHMM 형태 입력
	{
		m_sShift4Time1 = ConvHHMMfromMinute(sd.SF4.Time1);
		m_sShift4Time2 = ConvHHMMfromMinute(sd.SF4.Time2);
	}
	// 제5설정
	m_nShift5Work = sd.SF5.Work;
	m_nShift5Type = sd.SF5.Type;
	if(sd.SF5.Type == 1) // DHHMM 형태 입력
	{
		m_sShift5Time1 = ConvDHHMMfromMinute(sd.SF5.Time1);
		m_sShift5Time2 = ConvDHHMMfromMinute(sd.SF5.Time2);
	}
	else // HHMM 형태 입력
	{
		m_sShift5Time1 = ConvHHMMfromMinute(sd.SF5.Time1);
		m_sShift5Time2 = ConvHHMMfromMinute(sd.SF5.Time2);
	}
	UpdateData(FALSE);

	OnChMultiRange();

	OnSelchangeCbShift1Work();
	OnSelchangeCbShift2Work();
	OnSelchangeCbShift3Work();
	OnSelchangeCbShift4Work();
	OnSelchangeCbShift5Work();
	return true;
}

void CRegWorkShiftDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE2, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

	// 기존 코드 체크
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_sCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}
	
	if(!GetShiftData()) return;

	long l_size = 4;
	BYTE retVal = theApp.udb.dbRecordWrite("wWorkShift", 83,
				"C_Code", COL_VCHAR, m_sCode, m_sCode.GetLength(),
				"C_Name", COL_VCHAR, m_sName, m_sName.GetLength(),
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size);


	
	if(retVal == RSP_OK)
	{
		m_lcList.InsertItem(0, m_sCode);
		m_lcList.SetItemText(0, 1, m_sName);

		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_SHIFT, JOB_PROC_INSERT, m_sCode);
		// View List 처리하고 ==> 서버로 변경내용 전파요청
		((CViewWork*)theApp.pChildView[VIEW_WORK])->InsertViewItemWithShiftCode(m_sCode);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_SHIFT, JOB_PROC_INSERT, m_sCode);
		BroadcastClientModify(JOB_CLASS_SHIFT, JOB_PROC_INSERT, m_sCode, 0, 0);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
	}
	else
	{
		theApp.udb.ErrorMessage("[W:wWorkShift] Fail to Regist Shift");
		return;
	}

	m_lcList.SortTextItems(0, TRUE);
}

void CRegWorkShiftDlg::OnBtModify() 
{
	UpdateData(TRUE);
	
	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE2, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

	// 기존 코드 체크
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_sCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem < 0) // No Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}
	
	if(!GetShiftData()) return;
	long l_size = 4;
	char	strQ[1024];
	sprintf(strQ, "where c_code = '%s'", m_sCode);
	BYTE retVal = theApp.udb.dbRecordUpdate("wWorkShift", 82, strQ,
				"C_Name", COL_VCHAR, m_sName, m_sName.GetLength(),
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size);
	if(retVal == RSP_OK)
	{
		m_lcList.SetItemText(nItem, 1, m_sName);
		
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_SHIFT, JOB_PROC_MODIFY, m_sCode);
		// View List 처리하고 ==> 서버로 통보
		((CViewWork*)theApp.pChildView[VIEW_WORK])->ModifyViewItemWithShiftCode(m_sCode);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_SHIFT, JOB_PROC_MODIFY, m_sCode);
		BroadcastClientModify(JOB_CLASS_SHIFT, JOB_PROC_MODIFY, m_sCode, 0, 0);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
	}
	else
	{
		theApp.udb.ErrorMessage("[U:wWorkShift] Fail to Modify Shift Data.!!!");
		return;
	}
}

void CRegWorkShiftDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(m_sCode == NONE_DEFINED2)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}
	if(!IsRightCode(m_sCode, 2)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_sCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;

	// 근태 코드의 해당 근무 미지정으로 변경(근무코드 읽어 해당 코드 '**'처리후 저장)
	// 나중에 메모리DB 쓸때 맹글자
	bool bResult = true;
	BYTE retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	char	defcode[5];
	long	codeLen = sprintf(defcode, NONE_DEFINED2);
	CString strQ;
	strQ.Format("where C_ShiftCode = '%s'", m_sCode);

	
	// 공휴일 근무 코드 변경
	strQ.Format("where C_HoliCode = '%s'", m_sCode);
	retVal = theApp.udb.dbRecordUpdate("tWorkType", 1, strQ,
					"C_HoliShift", COL_CHAR, defcode, codeLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tWorkType] Fail to Delete Shift Code");
		bResult = false;
	}
	
	// DayShift 코드 삭제
	strQ.Format("where C_Code = '%s'", m_sCode);
	retVal = theApp.udb.dbRecordDelete("wWorkShift", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:wWorkShift] Fail to Delete Shift Code");
		bResult = false;
	}

	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		m_lcList.DeleteItem(nItem);

		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_SHIFT, JOB_PROC_DELETE, m_sCode);
		// View List 처리하고 ==> 서버로 통보
		((CViewWork*)theApp.pChildView[VIEW_WORK])->DeleteViewItemWithShiftCode(m_sCode);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_SHIFT, JOB_PROC_DELETE, m_sCode);
		BroadcastClientModify(JOB_CLASS_SHIFT, JOB_PROC_DELETE, m_sCode, 0, 0);
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
	}
	retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
}

void CRegWorkShiftDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

void CRegWorkShiftDlg::OnBtDetailInout() 
{
	//Detail에 영향줄 Data는 최종으로 접수하고(전부다하든가)
	UpdateData(TRUE);
	
	CString	str;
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
	if(sd.RangeTime2 <= sd.RangeTime1)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM1));
		str.Format("[%s] : %s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_TIME));
		AfxMessageBox(str); return;
	}
	// 결근 무시 옵션
	sd.IgnoreAbsent = m_bIgnoreAbsent;
	// 다중 출퇴근 사용옵션
	sd.MultiRange = m_bMultiRange;

	CDetailInoutDlg	dlg;
	memcpy(&dlg.sd, &sd, sizeof stShiftData);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&sd, &dlg.sd, sizeof stShiftData);
		m_sRangeTime1 = ConvDHHMMfromMinute(sd.RangeTime1);
		m_sRangeTime2 = ConvDHHMMfromMinute(sd.RangeTime2);
		UpdateData(FALSE);
	}
}

void CRegWorkShiftDlg::OnBtDetailWorkShift()
{
	// 입력값 가지고 들어가자
	UpdateData(TRUE);

	sd.IgnoreAbsent = m_bIgnoreAbsent;
	sd.MultiRange = m_bMultiRange;
	sd.SF1.Work = m_nShift1Work;
	sd.SF1.Type = m_nShift1Type;
	sd.SF2.Work = m_nShift2Work;
	sd.SF2.Type = m_nShift2Type;
	sd.SF3.Work = m_nShift3Work;
	sd.SF3.Type = m_nShift3Type;
	sd.SF4.Work = m_nShift4Work;
	sd.SF4.Type = m_nShift4Type;
	sd.SF5.Work = m_nShift5Work;
	sd.SF5.Type = m_nShift5Type;

	CDetailWorkShiftDlg	dlg;
	memcpy(&dlg.sd, &sd, sizeof stShiftData);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&sd, &dlg.sd, sizeof stShiftData);
	}
}

bool CRegWorkShiftDlg::GetShiftData()
{
	CString	str;
	// 출퇴근 구간 확인
	if((sd.RangeTime1 = ConvDHHMMtoMinute(m_sRangeTime1)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM1));
		str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
		AfxMessageBox(str); return false;
	}
	if((sd.RangeTime2 = ConvDHHMMtoMinute(m_sRangeTime2)) < 0)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM2));
		str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
		AfxMessageBox(str); return false;
	}
	if(sd.RangeTime2 <= sd.RangeTime1)
	{
		SetFocusEdit(GetDlgItem(IDC_ED_RANGE_TM1));
		str.Format("[%s] : %s", theApp.multiLang->GetTextItem(TDC_RANGE_TIME), theApp.multiLang->GetTextItem(TDS_ERROR_TIME));
		AfxMessageBox(str); return false;
	}
	sd.IgnoreAbsent= m_bIgnoreAbsent;
	// 다중 출퇴근 구간 사용
	sd.MultiRange = m_bMultiRange;
	// 출퇴근 인증모드
	sd.InOutMode = m_nInOutMode;

	// 지각 시간 체크
	if(!GetClockTime(m_bLateTime, sd.LateTime, GetDlgItem(IDC_ED_LATE_TIME), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_LATE_TIME))) return false;
	// 조퇴 시간 체크
	if(!GetClockTime(m_bLackTime, sd.LackTime, GetDlgItem(IDC_ED_LACK_TIME), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_LACK_TIME))) return false;
	
	// 제1설정 확인
	sd.SF1.Work = m_nShift1Work;
	sd.SF1.Type = m_nShift1Type;
	if(sd.SF1.Type == 1) // DHHMM 형태 입력
	{
		if(!GetAreaTimes(TRUE, sd.SF1.Time1, sd.SF1.Time2, GetDlgItem(IDC_ED_SHIFT1_TM1), GetDlgItem(IDC_ED_SHIFT1_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_SHIFT_SET1))) return false;
	}
	else // HHMM 형태 입력
	{
		if((sd.SF1.Time1 = ConvHHMMtoMinute(m_sShift1Time1)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT1_TM1));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET1), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
		if((sd.SF1.Time2 = ConvHHMMtoMinute(m_sShift1Time2)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT1_TM2));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET1), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
	}
	// 제2설정 확인
	sd.SF2.Work = m_nShift2Work;
	sd.SF2.Type = m_nShift2Type;
	if(sd.SF2.Type == 1) // DHHMM 형태 입력
	{
		if(!GetAreaTimes(TRUE, sd.SF2.Time1, sd.SF2.Time2, GetDlgItem(IDC_ED_SHIFT2_TM1), GetDlgItem(IDC_ED_SHIFT2_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_SHIFT_SET2))) return false;
	}
	else // HHMM 형태 입력
	{
		if((sd.SF2.Time1 = ConvHHMMtoMinute(m_sShift2Time1)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT2_TM1));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET2), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
		if((sd.SF2.Time2 = ConvHHMMtoMinute(m_sShift2Time2)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT2_TM2));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET2), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
	}
	// 제3설정 확인
	sd.SF3.Work = m_nShift3Work;
	sd.SF3.Type = m_nShift3Type;
	if(sd.SF3.Type == 1) // DHHMM 형태 입력
	{
		if(!GetAreaTimes(TRUE, sd.SF3.Time1, sd.SF3.Time2, GetDlgItem(IDC_ED_SHIFT3_TM1), GetDlgItem(IDC_ED_SHIFT3_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_SHIFT_SET3))) return false;
	}
	else // HHMM 형태 입력
	{
		if((sd.SF3.Time1 = ConvHHMMtoMinute(m_sShift3Time1)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT3_TM1));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET3), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
		if((sd.SF3.Time2 = ConvHHMMtoMinute(m_sShift3Time2)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT3_TM2));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET3), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
	}
	// 제4설정 확인
	sd.SF4.Work = m_nShift4Work;
	sd.SF4.Type = m_nShift4Type;
	if(sd.SF4.Type == 1) // DHHMM 형태 입력
	{
		if(!GetAreaTimes(TRUE, sd.SF4.Time1, sd.SF4.Time2, GetDlgItem(IDC_ED_SHIFT4_TM1), GetDlgItem(IDC_ED_SHIFT4_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_SHIFT_SET4))) return false;
	}
	else // HHMM 형태 입력
	{
		if((sd.SF4.Time1 = ConvHHMMtoMinute(m_sShift4Time1)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT4_TM1));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET4), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
		if((sd.SF4.Time2 = ConvHHMMtoMinute(m_sShift4Time2)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT4_TM2));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET4), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
	}
	// 제5설정 확인
	sd.SF5.Work = m_nShift5Work;
	sd.SF5.Type = m_nShift5Type;
	if(sd.SF5.Type == 1) // DHHMM 형태 입력
	{
		if(!GetAreaTimes(TRUE, sd.SF5.Time1, sd.SF5.Time2, GetDlgItem(IDC_ED_SHIFT5_TM1), GetDlgItem(IDC_ED_SHIFT5_TM2), sd.RangeTime1, sd.RangeTime2, theApp.multiLang->GetTextItem(TDC_SHIFT_SET5))) return false;
	}
	else // HHMM 형태 입력
	{
		if((sd.SF5.Time1 = ConvHHMMtoMinute(m_sShift5Time1)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT5_TM1));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET5), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
		if((sd.SF5.Time2 = ConvHHMMtoMinute(m_sShift5Time2)) < 0)
		{
			SetFocusEdit(GetDlgItem(IDC_ED_SHIFT5_TM2));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_SHIFT_SET5), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE2));
			AfxMessageBox(str); return false;
		}
	}
	return true;
}

HBRUSH CRegWorkShiftDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CRegWorkShiftDlg::OnSelchangeCbShift1Work() 
{
	UpdateData(TRUE);
	if(m_nShift1Work == 0)
	{
		GetDlgItem(IDC_CB_SHIFT1_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT1_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT1_TM2)->EnableWindow(FALSE);
		m_nShift1Type = 0;
		m_sShift1Time1 = " 00:00";
		m_sShift1Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CB_SHIFT1_TYPE)->EnableWindow(TRUE);
		OnSelchangeCbShift1Type();
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift2Work() 
{
	UpdateData(TRUE);
	if(m_nShift2Work == 0)
	{
		GetDlgItem(IDC_CB_SHIFT2_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT2_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT2_TM2)->EnableWindow(FALSE);
		m_nShift2Type = 0;
		m_sShift2Time1 = " 00:00";
		m_sShift2Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CB_SHIFT2_TYPE)->EnableWindow(TRUE);
		OnSelchangeCbShift2Type();
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift3Work() 
{
	UpdateData(TRUE);
	if(m_nShift3Work == 0)
	{
		GetDlgItem(IDC_CB_SHIFT3_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT3_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT3_TM2)->EnableWindow(FALSE);
		m_nShift3Type = 0;
		m_sShift3Time1 = " 00:00";
		m_sShift3Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CB_SHIFT3_TYPE)->EnableWindow(TRUE);
		OnSelchangeCbShift3Type();
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift4Work() 
{
	UpdateData(TRUE);
	if(m_nShift4Work == 0)
	{
		GetDlgItem(IDC_CB_SHIFT4_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT4_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT4_TM2)->EnableWindow(FALSE);
		m_nShift4Type = 0;
		m_sShift4Time1 = " 00:00";
		m_sShift4Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CB_SHIFT4_TYPE)->EnableWindow(TRUE);
		OnSelchangeCbShift4Type();
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift5Work() 
{
	UpdateData(TRUE);
	if(m_nShift5Work == 0)
	{
		GetDlgItem(IDC_CB_SHIFT5_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT5_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT5_TM2)->EnableWindow(FALSE);
		m_nShift5Type = 0;
		m_sShift5Time1 = " 00:00";
		m_sShift5Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_CB_SHIFT5_TYPE)->EnableWindow(TRUE);
		OnSelchangeCbShift5Type();
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift1Type() 
{
	UpdateData(TRUE);
	if(m_nShift1Type == 0 || m_nShift1Type == 2)
	{
		GetDlgItem(IDC_ED_SHIFT1_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT1_TM2)->EnableWindow(FALSE);
		m_sShift1Time1 = " 00:00";
		m_sShift1Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_SHIFT1_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SHIFT1_TM2)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift2Type() 
{
	UpdateData(TRUE);
	if(m_nShift2Type == 0 || m_nShift2Type == 2)
	{
		GetDlgItem(IDC_ED_SHIFT2_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT2_TM2)->EnableWindow(FALSE);
		m_sShift2Time1 = " 00:00";
		m_sShift2Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_SHIFT2_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SHIFT2_TM2)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift3Type() 
{
	UpdateData(TRUE);
	if(m_nShift3Type == 0 || m_nShift3Type == 2)
	{
		GetDlgItem(IDC_ED_SHIFT3_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT3_TM2)->EnableWindow(FALSE);
		m_sShift3Time1 = " 00:00";
		m_sShift3Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_SHIFT3_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SHIFT3_TM2)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift4Type() 
{
	UpdateData(TRUE);
	if(m_nShift4Type == 0 || m_nShift4Type == 2)
	{
		GetDlgItem(IDC_ED_SHIFT4_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT4_TM2)->EnableWindow(FALSE);
		m_sShift4Time1 = " 00:00";
		m_sShift4Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_SHIFT4_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SHIFT4_TM2)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnSelchangeCbShift5Type() 
{
	UpdateData(TRUE);
	if(m_nShift5Type == 0 || m_nShift5Type == 2)
	{
		GetDlgItem(IDC_ED_SHIFT5_TM1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SHIFT5_TM2)->EnableWindow(FALSE);
		m_sShift5Time1 = " 00:00";
		m_sShift5Time2 = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_SHIFT5_TM1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SHIFT5_TM2)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnChLateTime() 
{
	UpdateData(TRUE);
	if(m_bLateTime == false)
	{
		GetDlgItem(IDC_ED_LATE_TIME)->EnableWindow(FALSE);
		m_sLateTime = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_LATE_TIME)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnChLackTime() 
{
	UpdateData(TRUE);
	if(m_bLackTime == false)
	{
		GetDlgItem(IDC_ED_LACK_TIME)->EnableWindow(FALSE);
		m_sLackTime = " 00:00";
		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_LACK_TIME)->EnableWindow(TRUE);
	}
}

void CRegWorkShiftDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	nItem = pNMListView->iItem;
		
		if(!RefreshData(m_lcList.GetItemText(nItem, 0)))
		{
			m_lcList.DeleteItem(nItem);
			RefreshData();
		}
	}
	*pResult = 0;
}


void CRegWorkShiftDlg::OnChMultiRange() 
{
	UpdateData(TRUE);

	if(m_bMultiRange)
	{
		GetDlgItem(IDC_CH_LATE_TIME)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_LACK_TIME)->EnableWindow(FALSE);
		m_bLateTime = FALSE;
		m_bLackTime = FALSE;
	}
	else
	{
		GetDlgItem(IDC_CH_LATE_TIME)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_LACK_TIME)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);

	OnChLateTime();
	OnChLackTime();
}

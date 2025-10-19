// RegWorkTypeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MainFrm.h"
#include "RegWorkTypeDlg.h"
#include "DetailWorkTimeDlg.h"
#include "ViewWork.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegWorkTypeDlg dialog


CRegWorkTypeDlg::CRegWorkTypeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegWorkTypeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegWorkTypeDlg)
	m_sCode = _T("");
	m_sName = _T("");
	m_tBasicDay = COleDateTime::GetCurrentTime();
	m_sHoliCode = _T("");
	m_sHoliShift = _T("");
	m_nSpinCount = -1;
	//}}AFX_DATA_INIT
	strCode = "";
}


void CRegWorkTypeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegWorkTypeDlg)
	DDX_Control(pDX, IDC_LC_SCHEDULE, m_lcSchedule);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_FR_SET_SCHEDULE, m_frSetSchedule);
	DDX_Control(pDX, IDC_FR_SET_HOLIDAY, m_frSetHoliday);
	DDX_Control(pDX, IDC_FR_DETAIL_WORKTIME, m_frDetailWorkTime);
	DDX_Control(pDX, IDC_FR_INPUTINFO, m_frInputInfo);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_BT_DELETE, m_btDelete);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btModify);
	DDX_Control(pDX, IDC_BT_REGIST, m_btRegist);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_TIME6, m_btDetailWorkTime6);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_TIME5, m_btDetailWorkTime5);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_TIME4, m_btDetailWorkTime4);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_TIME3, m_btDetailWorkTime3);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_TIME2, m_btDetailWorkTime2);
	DDX_Control(pDX, IDC_BT_DETAIL_WORK_TIME1, m_btDetailWorkTime1);
	DDX_Text(pDX, IDC_ED_CODE, m_sCode);
	DDV_MaxChars(pDX, m_sCode, 4);
	DDX_Text(pDX, IDC_ED_NAME, m_sName);
	DDV_MaxChars(pDX, m_sName, 30);
	DDX_DateTimeCtrl(pDX, IDC_DT_BASIC_DAY, m_tBasicDay);
	DDX_CBString(pDX, IDC_CB_HOLI_CODE, m_sHoliCode);
	DDX_CBString(pDX, IDC_CB_HOLI_SHIFT, m_sHoliShift);
	DDX_CBIndex(pDX, IDC_CB_SPIN_COUNT, m_nSpinCount);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegWorkTypeDlg, CDialog)
	//{{AFX_MSG_MAP(CRegWorkTypeDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_TIME1, OnBtDetailWorkTime1)
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_TIME2, OnBtDetailWorkTime2)
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_TIME3, OnBtDetailWorkTime3)
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_TIME4, OnBtDetailWorkTime4)
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_TIME5, OnBtDetailWorkTime5)
	ON_BN_CLICKED(IDC_BT_DETAIL_WORK_TIME6, OnBtDetailWorkTime6)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_SPIN_COUNT, OnSelchangeCbSpinCount)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_BASIC_DAY, OnDatetimechangeDtBasicDay)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegWorkTypeDlg message handlers

BOOL CRegWorkTypeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 70);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 125);
	m_lcList.SetRowHeight(16);

	m_lcSchedule.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcSchedule.InsertColumn(0, theApp.multiLang->GetTextItem(TDC_WORKDATE), LVCFMT_LEFT, 75);
	m_lcSchedule.InsertColumn(1, theApp.multiLang->GetTextItem(TDC_DAYOFWEEK), LVCFMT_CENTER, 40);
	m_lcSchedule.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_SET_SHIFT), LVCFMT_LEFT, 160);
	m_lcSchedule.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_DIRECT_INPUT), LVCFMT_LEFT, 45);
	m_lcSchedule.SetRowHeight(16);
	m_lcSchedule.p_cbContents = &sc.listShift;
	m_lcSchedule.nEditLimitText = 2;
	m_lcSchedule.strDefault.Format("%s : %s", NONE_DEFINED2, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));

	for(int i=1; i<=30; i++)
	{
		CString str;
		str.Format("%d %s", i, theApp.multiLang->GetTextItem(TDC_DATE));
		((CComboBox*)GetDlgItem(IDC_CB_SPIN_COUNT))->AddString(str);
	}
	RefreshControls();

	// 등록된 코드 리스트
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listWork);
	m_lcList.DeleteItem(0); 	// 기본코드 삭제
	
	RefreshData(strCode);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegWorkTypeDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_WORK_TYPE));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));	
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));	
	GetDlgItem(IDC_ST_HOLI_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_HOLI_CODE));
	GetDlgItem(IDC_ST_HOLI_SHIFT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_HOLI_SHIFT));
	GetDlgItem(IDC_ST_BASIC_DAY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BASIC_DAY));
	GetDlgItem(IDC_ST_SPIN_COUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SPIN_COUNT));

	CString str;
	str.Format("%s %s", theApp.multiLang->GetTextItem(TDC_WT1TIME), theApp.multiLang->GetTextItem(TDC_DETAIL));
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME1)->SetWindowText(str);
	str.Format("%s %s", theApp.multiLang->GetTextItem(TDC_WT2TIME), theApp.multiLang->GetTextItem(TDC_DETAIL));
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME2)->SetWindowText(str);
	str.Format("%s %s", theApp.multiLang->GetTextItem(TDC_WT3TIME), theApp.multiLang->GetTextItem(TDC_DETAIL));
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME3)->SetWindowText(str);
	str.Format("%s %s", theApp.multiLang->GetTextItem(TDC_WT4TIME), theApp.multiLang->GetTextItem(TDC_DETAIL));
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME4)->SetWindowText(str);
	str.Format("%s %s", theApp.multiLang->GetTextItem(TDC_WT5TIME), theApp.multiLang->GetTextItem(TDC_DETAIL));
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME5)->SetWindowText(str);
	str.Format("%s %s", theApp.multiLang->GetTextItem(TDC_WT6TIME), theApp.multiLang->GetTextItem(TDC_DETAIL));
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME6)->SetWindowText(str);

	// 버턴 변경
	m_btRegist.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkTime1.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkTime2.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkTime3.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkTime4.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkTime5.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDetailWorkTime6.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	
	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);

	GetDlgItem(IDC_FR_SET_HOLIDAY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_HOLIDAYINFO));
	m_frSetHoliday.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);

	GetDlgItem(IDC_FR_SET_SCHEDULE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_SCHEDULE));
	m_frSetSchedule.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);

	GetDlgItem(IDC_FR_DETAIL_WORKTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETAIL_WORKTIME));
	m_frDetailWorkTime.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

bool CRegWorkTypeDlg::RefreshData(LPCSTR code)
{
	GetCodeNameToCombo(GetDlgItem(IDC_CB_HOLI_CODE), theApp.udb, "cHoliday");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_HOLI_SHIFT), theApp.udb, "wWorkShift");

	char	sCode[5], sName[31];

	if(strlen(code) == 0) // 각 항목 초기화
	{
		sprintf(sCode, "");
		sprintf(sName, "");
		sprintf(wd.BasicDay, "20070101");
		wd.SpinCount = 7;
		sprintf(wd.HoliCode, NONE_DEFINED);
		sprintf(wd.HoliShift, NONE_DEFINED2);
		wd.WT1.Unit = 0;
		wd.WT1.AddTime = 0;
		wd.WT1.AddCondi = 0;
		wd.WT1.DelTime = 0;
		wd.WT1.DelCondi = 0;
		wd.WT1.Min = 0;
		wd.WT1.Max = 5940; // 99:00
		wd.WT1.Rate = 100;
		wd.ST1.AddTime = 0;
		wd.ST1.AddCondi = 0;
		wd.ST1.DelTime = 0;
		wd.ST1.DelCondi = 0;
		wd.ST1.Min = 0;
		wd.ST1.Max = 59940; // 999:00
		wd.ST1.Trans = 0; // 미지정
		wd.WT2.Unit = 0;
		wd.WT2.AddTime = 0;
		wd.WT2.AddCondi = 0;
		wd.WT2.DelTime = 0;
		wd.WT2.DelCondi = 0;
		wd.WT2.Min = 0;
		wd.WT2.Max = 5940; // 99:00
		wd.WT2.Rate = 100;
		wd.ST2.AddTime = 0;
		wd.ST2.AddCondi = 0;
		wd.ST2.DelTime = 0;
		wd.ST2.DelCondi = 0;
		wd.ST2.Min = 0;
		wd.ST2.Max = 59940; // 999:00
		wd.ST2.Trans = 0; // 미지정
		wd.WT3.Unit = 0;
		wd.WT3.AddTime = 0;
		wd.WT3.AddCondi = 0;
		wd.WT3.DelTime = 0;
		wd.WT3.DelCondi = 0;
		wd.WT3.Min = 0;
		wd.WT3.Max = 5940; // 99:00
		wd.WT3.Rate = 100;
		wd.ST3.AddTime = 0;
		wd.ST3.AddCondi = 0;
		wd.ST3.DelTime = 0;
		wd.ST3.DelCondi = 0;
		wd.ST3.Min = 0;
		wd.ST3.Max = 59940; // 999:00
		wd.ST3.Trans = 0; // 미지정
		wd.WT4.Unit = 0;
		wd.WT4.AddTime = 0;
		wd.WT4.AddCondi = 0;
		wd.WT4.DelTime = 0;
		wd.WT4.DelCondi = 0;
		wd.WT4.Min = 0;
		wd.WT4.Max = 5940; // 99:00
		wd.WT4.Rate = 100;
		wd.ST4.AddTime = 0;
		wd.ST4.AddCondi = 0;
		wd.ST4.DelTime = 0;
		wd.ST4.DelCondi = 0;
		wd.ST4.Min = 0;
		wd.ST4.Max = 59940; // 999:00
		wd.ST4.Trans = 0; // 미지정
		wd.WT5.Unit = 0;
		wd.WT5.AddTime = 0;
		wd.WT5.AddCondi = 0;
		wd.WT5.DelTime = 0;
		wd.WT5.DelCondi = 0;
		wd.WT5.Min = 0;
		wd.WT5.Max = 5940; // 99:00
		wd.WT5.Rate = 100;
		wd.ST5.AddTime = 0;
		wd.ST5.AddCondi = 0;
		wd.ST5.DelTime = 0;
		wd.ST5.DelCondi = 0;
		wd.ST5.Min = 0;
		wd.ST5.Max = 59940; // 999:00
		wd.ST5.Trans = 0; // 미지정
		wd.WT6.Unit = 0;
		wd.WT6.AddTime = 0;
		wd.WT6.AddCondi = 0;
		wd.WT6.DelTime = 0;
		wd.WT6.DelCondi = 0;
		wd.WT6.Min = 0;
		wd.WT6.Max = 5940; // 99:00
		wd.WT6.Rate = 100;
		wd.ST6.AddTime = 0;
		wd.ST6.AddCondi = 0;
		wd.ST6.DelTime = 0;
		wd.ST6.DelCondi = 0;
		wd.ST6.Min = 0;
		wd.ST6.Max = 59940; // 999:00
		wd.ST6.Trans = 0; // 미지정
	}
	else // 
	{
		strcpy(sCode, code);
		// 해당 코드의 데이타 DB에서 얻어오자
		long	l_size = 4;
		long	len;

		CString	strQ;
		strQ.Format("where C_Code = '%s'", sCode);
		BYTE retVal = theApp.udb.dbRecordRead("tWorkType", 96, strQ,
			"C_Name", COL_VCHAR, sName, sizeof sName, &len,
			"C_BasicDay", COL_CHAR, wd.BasicDay, sizeof wd.BasicDay, &len,
			"L_SpinCount", COL_LONG, &wd.SpinCount, l_size, &len,
			"C_ShiftCode", COL_VCHAR, wd.ShiftCode, sizeof wd.ShiftCode, &len,
			"C_HoliCode", COL_CHAR, wd.HoliCode, sizeof wd.HoliCode, &len,
			"C_HoliShift", COL_CHAR, wd.HoliShift, sizeof wd.HoliShift, &len,
			"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size, &len,
			"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size, &len,
			"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size, &len,
			"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size, &len,
			"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size, &len,
			"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size, &len,
			"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size, &len,
			"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size, &len,
			"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size, &len,
			"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size, &len,
			"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size, &len,
			"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size, &len,
			"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size, &len,
			"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size, &len,
			"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size, &len,
			"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size, &len,
			"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size, &len,
			"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size, &len,
			"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size, &len,
			"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size, &len,
			"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size, &len,
			"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size, &len,
			"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size, &len,
			"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size, &len,
			"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size, &len,
			"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size, &len,
			"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size, &len,
			"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size, &len,
			"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size, &len,
			"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size, &len,
			"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size, &len,
			"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size, &len,
			"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size, &len,
			"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size, &len,
			"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size, &len,
			"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size, &len,
			"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size, &len,
			"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size, &len,
			"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size, &len,
			"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size, &len,
			"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size, &len,
			"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size, &len,
			"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size, &len,
			"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size, &len,
			"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size, &len,
			"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size, &len,
			"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size, &len,
			"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size, &len,
			"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size, &len,
			"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size, &len,
			"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size, &len,
			"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size, &len,
			"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size, &len,
			"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size, &len,
			"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size, &len,
			"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size, &len,
			"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size, &len,
			"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size, &len,
			"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size, &len,
			"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size, &len,
			"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size, &len,
			"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size, &len,
			"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size, &len,
			"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size, &len,
			"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size, &len,
			"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size, &len,
			"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size, &len,
			"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size, &len,
			"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size, &len,
			"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size, &len,
			"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size, &len,
			"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size, &len,
			"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size, &len,
			"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size, &len,
			"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size, &len,
			"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size, &len,
			"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size, &len,
			"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size, &len,
			"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size, &len,
			"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size, &len,
			"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size, &len,
			"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size, &len,
			"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size, &len,
			"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size, &len,
			"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size, &len,
			"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size, &len,
			"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size, &len,
			"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size, &len,
			"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size, &len,
			"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size, &len);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[R:tWorkType] Fail to Read Work Type Data.!!!");
			return false;
		}
	}

	m_sCode = sCode;
	m_sName = sName;
	m_sHoliCode = wd.HoliCode;
	m_sHoliShift = wd.HoliShift;
	m_tBasicDay.SetDate(StrToVal((BYTE*)&wd.BasicDay[0], 4, 10), StrToVal((BYTE*)&wd.BasicDay[4], 2, 10), StrToVal((BYTE*)&wd.BasicDay[6], 2, 10));
	m_nSpinCount = wd.SpinCount - 1;

	UpdateData(FALSE);
	OnSelchangeCbSpinCount();
	return true;
}

void CRegWorkTypeDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	if(!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME))
	{
		return ;
	}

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
	
	if(!GetWorkTypeValue()) return;

	long l_shift = strlen(wd.ShiftCode);
	long l_holicode = 4; long l_holishift = 2;
	long l_date = 8; // YYYYMMDD
	long l_size = 4;

	BYTE retVal = theApp.udb.dbRecordWrite("tWorkType", 97,
			"C_Code", COL_VCHAR, m_sCode, m_sCode.GetLength(),
			"C_Name", COL_VCHAR, m_sName, m_sName.GetLength(),
			"C_BasicDay", COL_CHAR, wd.BasicDay, l_date,
			"L_SpinCount", COL_LONG, &wd.SpinCount, l_size,
			"C_ShiftCode", COL_VCHAR, wd.ShiftCode, l_shift,
			"C_HoliCode", COL_CHAR, wd.HoliCode, l_holicode,
			"C_HoliShift", COL_CHAR, wd.HoliShift, l_holishift,
			"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size,
			"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size,
			"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size,
			"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size,
			"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size,
			"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size,
			"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size,
			"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size,
			"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size,
			"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size,
			"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size,
			"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size,
			"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size,
			"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size,
			"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size,
			"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size,
			"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size,
			"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size,
			"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size,
			"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size,
			"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size,
			"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size,
			"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size,
			"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size,
			"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size,
			"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size,
			"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size,
			"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size,
			"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size,
			"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size,
			"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size,
			"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size,
			"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size,
			"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size,
			"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size,
			"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size,
			"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size,
			"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size,
			"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size,
			"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size,
			"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size,
			"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size,
			"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size,
			"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size,
			"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size,
			"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size,
			"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size,
			"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size,
			"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size,
			"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size,
			"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size,
			"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size,
			"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size,
			"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size,
			"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size,
			"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size,
			"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size,
			"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size,
			"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size,
			"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size,
			"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size,
			"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size,
			"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size,
			"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size,
			"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size,
			"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size,
			"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size,
			"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size,
			"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size,
			"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size,
			"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size,
			"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size,
			"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size,
			"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size,
			"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size,
			"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size,
			"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size,
			"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size,
			"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size,
			"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size,
			"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size,
			"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size,
			"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size,
			"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size,
			"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size,
			"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size,
			"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size,
			"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size,
			"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size,
			"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size);
	if(retVal == RSP_OK)
	{
		m_lcList.InsertItem(0, m_sCode);
		m_lcList.SetItemText(0, 1, m_sName);

		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_WORK, JOB_PROC_INSERT, m_sCode);
		// View List 처리하고 ==> 서버로 변경내용 전파요청
		((CViewWork*)theApp.pChildView[VIEW_WORK])->InsertViewItemWithWorkCode(m_sCode);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_WORK, JOB_PROC_INSERT, m_sCode);
		BroadcastClientModify(JOB_CLASS_WORK, JOB_PROC_INSERT, m_sCode, 0, 0);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
	}
	else
	{
		theApp.udb.ErrorMessage("[W:wWorkShift] Fail to Regist Shift");
		return;
	}

	m_lcList.SortTextItems(0, TRUE);
}

void CRegWorkTypeDlg::OnBtModify() 
{
	UpdateData(TRUE);
	
	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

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
	
	if(!GetWorkTypeValue()) return;

	long	l_shift = strlen(wd.ShiftCode);
	long	l_holicode = 4; long l_holishift = 2;
	long	l_date = 8; // YYYYMMDD
	long	l_size = 4;
	char	strQ[1024];
	sprintf(strQ, "where c_code = '%s'", m_sCode);
	BYTE retVal = theApp.udb.dbRecordUpdate("tWorkType", 96, strQ,
				"C_Name", COL_VCHAR, m_sName, m_sName.GetLength(),
				"C_BasicDay", COL_CHAR, wd.BasicDay, l_date,
				"L_SpinCount", COL_LONG, &wd.SpinCount, l_size,
				"C_ShiftCode", COL_VCHAR, wd.ShiftCode, l_shift,
				"C_HoliCode", COL_CHAR, wd.HoliCode, l_holicode,
				"C_HoliShift", COL_CHAR, wd.HoliShift, l_holishift,
				"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size,
				"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size,
				"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size,
				"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size,
				"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size,
				"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size,
				"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size,
				"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size,
				"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size,
				"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size,
				"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size,
				"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size,
				"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size,
				"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size,
				"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size,
				"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size,
				"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size,
				"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size,
				"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size,
				"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size,
				"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size,
				"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size,
				"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size,
				"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size,
				"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size,
				"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size,
				"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size,
				"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size,
				"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size,
				"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size,
				"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size,
				"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size,
				"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size,
				"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size,
				"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size,
				"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size,
				"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size,
				"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size,
				"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size,
				"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size,
				"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size,
				"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size,
				"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size,
				"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size,
				"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size,
				"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size,
				"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size,
				"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size,
				"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size,
				"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size,
				"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size,
				"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size,
				"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size,
				"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size,
				"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size,
				"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size,
				"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size,
				"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size,
				"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size,
				"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size,
				"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size,
				"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size,
				"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size,
				"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size,
				"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size,
				"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size,
				"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size,
				"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size,
				"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size,
				"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size,
				"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size,
				"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size,
				"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size,
				"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size,
				"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size,
				"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size,
				"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size,
				"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size,
				"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size,
				"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size,
				"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size,
				"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size,
				"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size,
				"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size,
				"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size,
				"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size,
				"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size,
				"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size,
				"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size,
				"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size);

	if(retVal == RSP_OK)
	{
		m_lcList.SetItemText(nItem, 1, m_sName);
		
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_WORK, JOB_PROC_MODIFY, m_sCode);
		// View List 처리하고 ==> 서버로 변경내용 전파요청
		((CViewWork*)theApp.pChildView[VIEW_WORK])->ModifyViewItemWithWorkCode(m_sCode);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_WORK, JOB_PROC_MODIFY, m_sCode);
		BroadcastClientModify(JOB_CLASS_WORK, JOB_PROC_MODIFY, m_sCode, 0, 0);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
	}
	else
	{
		theApp.udb.ErrorMessage("[U:tWorkType] Fail to Modify Work Type Data.!!!");
		return;
	}
}

void CRegWorkTypeDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(m_sCode == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}

#if 1	//hwang
#else
	if(!IsRightCode(m_sCode, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		SetFocusEdit(GetDlgItem(IDC_ED_CODE));
		return;
	}
#endif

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

	// 사원 정보 중 해당 근태 코드 미지정으로 변경
	// 나중에 메모리DB 쓸때도 수정필요
	bool bResult = true;
	BYTE retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	char	defcode[5];
	long	codeLen = sprintf(defcode, NONE_DEFINED);
	CString strQ;
	strQ.Format("where C_Work = '%s'", m_sCode);

	
	// 사원정보에서 근태코드 변경
	strQ.Format("where C_Work = '%s'", m_sCode);
	retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, strQ,
					"C_Work", COL_CHAR, defcode, codeLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tEmploye] Fail to Delete Work Type Code");
		bResult = false;
	}
	
	// Work Type 코드 삭제
	strQ.Format("where C_Code = '%s'", m_sCode);
	retVal = theApp.udb.dbRecordDelete("tWorkType", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tWorkType] Fail to Delete Work Type Code");
		bResult = false;
	}

	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		m_lcList.DeleteItem(nItem);

		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_WORK, JOB_PROC_DELETE, m_sCode);
		// View List 처리하고 ==> 서버로 변경내용 전파요청
		((CViewWork*)theApp.pChildView[VIEW_WORK])->DeleteViewItemWithWorkCode(m_sCode);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_WORK, JOB_PROC_DELETE, m_sCode);
		BroadcastClientModify(JOB_CLASS_WORK, JOB_PROC_DELETE, m_sCode, 0, 0);
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
	}
	retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
}

void CRegWorkTypeDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

bool CRegWorkTypeDlg::GetWorkTypeValue()
{
	CString	str;

	// 공휴일 정보
	sprintf(wd.HoliCode, m_sHoliCode.Left(4));
	sprintf(wd.HoliShift, m_sHoliShift.Left(2));
	// 기준일자 관련
	sprintf(wd.BasicDay, "%04d%02d%02d", m_tBasicDay.GetYear(), m_tBasicDay.GetMonth(), m_tBasicDay.GetDay());
	wd.SpinCount = m_nSpinCount + 1;
	// 근무 Shift 얻기 (먼저 직접 입력 항목 체크함)
	strcpy(wd.ShiftCode, "");
	CString	dayShiftCode;

	// 직접 입력부 체크
	int nItem;
	int nCount = m_lcSchedule.GetItemCount();
	for(nItem=0; nItem < nCount; nItem++) 
	{
		str = m_lcSchedule.GetItemText(nItem, 3);
		if(!str.IsEmpty()) // 직접 입력 있음
		{
			if(!IsRightCode(str, 2)) // 근무코드 체크
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SHIFT));
				m_lcSchedule.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
				GetDlgItem(IDC_LC_SCHEDULE)->SetFocus();
				return false;
			}
			// 직접입력 리스트에 적용
			dayShiftCode = GetCodeNameString(sc.listShift, str);
			if(dayShiftCode == "")
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SHIFT));
				m_lcSchedule.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
				GetDlgItem(IDC_LC_SCHEDULE)->SetFocus();
				return false;
			}
			m_lcSchedule.SetItemText(nItem, 2, dayShiftCode);
			m_lcSchedule.SetItemText(nItem, 3, "");
		}
	}

	// 리스트의 근무 코드 생성
	for(nItem=0; nItem < nCount; nItem++) 
	{
		str = m_lcSchedule.GetItemText(nItem, 2);
		if(str.GetLength() < 2 || str.Left(2) == "**")
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SHIFT));
			m_lcSchedule.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
			GetDlgItem(IDC_LC_SCHEDULE)->SetFocus();
			return false;
		}
		strcat(wd.ShiftCode, str.Left(2));
	}
	return true;
}

HBRUSH CRegWorkTypeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CRegWorkTypeDlg::OnBtDetailWorkTime1() 
{
	CDetailWorkTimeDlg	dlg;
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME1)->GetWindowText(dlg.strTitle);
	memcpy(&dlg.wt, &wd.WT1, sizeof stWorkTimeDetail);
	memcpy(&dlg.st, &wd.ST1, sizeof stSumTimeDetail);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&wd.WT1, &dlg.wt, sizeof stWorkTimeDetail);
		memcpy(&wd.ST1, &dlg.st, sizeof stSumTimeDetail);
	}
}

void CRegWorkTypeDlg::OnBtDetailWorkTime2() 
{
	CDetailWorkTimeDlg	dlg;
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME2)->GetWindowText(dlg.strTitle);
	memcpy(&dlg.wt, &wd.WT2, sizeof stWorkTimeDetail);
	memcpy(&dlg.st, &wd.ST2, sizeof stSumTimeDetail);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&wd.WT2, &dlg.wt, sizeof stWorkTimeDetail);
		memcpy(&wd.ST2, &dlg.st, sizeof stSumTimeDetail);
	}
}

void CRegWorkTypeDlg::OnBtDetailWorkTime3() 
{
	CDetailWorkTimeDlg	dlg;
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME3)->GetWindowText(dlg.strTitle);
	memcpy(&dlg.wt, &wd.WT3, sizeof stWorkTimeDetail);
	memcpy(&dlg.st, &wd.ST3, sizeof stSumTimeDetail);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&wd.WT3, &dlg.wt, sizeof stWorkTimeDetail);
		memcpy(&wd.ST3, &dlg.st, sizeof stSumTimeDetail);
	}
}
void CRegWorkTypeDlg::OnBtDetailWorkTime4() 
{
	CDetailWorkTimeDlg	dlg;
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME4)->GetWindowText(dlg.strTitle);
	memcpy(&dlg.wt, &wd.WT4, sizeof stWorkTimeDetail);
	memcpy(&dlg.st, &wd.ST4, sizeof stSumTimeDetail);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&wd.WT4, &dlg.wt, sizeof stWorkTimeDetail);
		memcpy(&wd.ST4, &dlg.st, sizeof stSumTimeDetail);
	}
}
void CRegWorkTypeDlg::OnBtDetailWorkTime5() 
{
	CDetailWorkTimeDlg	dlg;
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME5)->GetWindowText(dlg.strTitle);
	memcpy(&dlg.wt, &wd.WT5, sizeof stWorkTimeDetail);
	memcpy(&dlg.st, &wd.ST5, sizeof stSumTimeDetail);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&wd.WT5, &dlg.wt, sizeof stWorkTimeDetail);
		memcpy(&wd.ST5, &dlg.st, sizeof stSumTimeDetail);
	}
}
void CRegWorkTypeDlg::OnBtDetailWorkTime6() 
{
	CDetailWorkTimeDlg	dlg;
	GetDlgItem(IDC_BT_DETAIL_WORK_TIME6)->GetWindowText(dlg.strTitle);
	memcpy(&dlg.wt, &wd.WT6, sizeof stWorkTimeDetail);
	memcpy(&dlg.st, &wd.ST6, sizeof stSumTimeDetail);
	if(dlg.DoModal() == IDOK)
	{
		memcpy(&wd.WT6, &dlg.wt, sizeof stWorkTimeDetail);
		memcpy(&wd.ST6, &dlg.st, sizeof stSumTimeDetail);
	}
}

void CRegWorkTypeDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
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

void CRegWorkTypeDlg::OnSelchangeCbSpinCount()
{
	UpdateData(TRUE);
	// 모두 삭제하고 갯수 만큼 셋팅
	m_lcSchedule.DeleteAllItems();

	COleDateTime	tDay = m_tBasicDay;
	COleDateTimeSpan tSpan(1, 0, 0, 0);  // 하루 증가
	
	char shiftCode[5] = {0x00,};
	long shiftLen = strlen(wd.ShiftCode);
	CString str;

	for(int i=0; i<m_nSpinCount+1; i++)
	{
		str.Format("%04d-%02d-%02d", tDay.GetYear(), tDay.GetMonth(), tDay.GetDay());
		m_lcSchedule.InsertItem(i, str);
		str = sc.yoil[tDay.GetDayOfWeek()-1];
		m_lcSchedule.SetItemText(i, 1, str);
		
		// 기존 근무코드 있으면 넣어주고 없으면 미지정으로
		if((i*2) < shiftLen)
		{
			strncpy(shiftCode, &wd.ShiftCode[i*2], 2);
			str = GetCodeNameString(sc.listShift, shiftCode);
			if(str == "") str.Format("%s : %s", NONE_DEFINED2, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));
		}
		else
		{
			str.Format("%s : %s", NONE_DEFINED2, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));
		}
		m_lcSchedule.SetItemText(i, 2, str);
		
		tDay += tSpan;
	}
	UpdateData(FALSE);
}

void CRegWorkTypeDlg::OnDatetimechangeDtBasicDay(NMHDR* pNMHDR, LRESULT* pResult) 
{
	COleDateTime	tDay = m_tBasicDay;
	UpdateData(TRUE);
	if(tDay != m_tBasicDay)
	{
		// 날짜만 다시 셋팅
		CString	str;
		COleDateTimeSpan tSpan(1, 0, 0, 0);  // 하루 증가
		tDay = m_tBasicDay;
		int nCount = m_lcSchedule.GetItemCount();
		for(int i=0; i<nCount; i++)
		{
			str.Format("%04d/%02d/%02d", tDay.GetYear(), tDay.GetMonth(), tDay.GetDay());
			m_lcSchedule.SetItemText(i, 0, str);
			str = sc.yoil[tDay.GetDayOfWeek()-1];
			m_lcSchedule.SetItemText(i, 1, str);
			
			tDay += tSpan;
		}
	}
	*pResult = 0;
}


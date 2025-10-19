// SetWorkConfigDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetWorkConfigDlg.h"
#include "SetOptionDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetWorkConfigDlg dialog


CSetWorkConfigDlg::CSetWorkConfigDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetWorkConfigDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetWorkConfigDlg)
	m_bAutoExec = FALSE;
	m_sAutoExecTime = _T("");
	m_nMoneyDigit = 0;
	m_nTimeShape = -1;
	m_nMinuteDigit = 0;
	m_nSumPeriodType = -1;
	m_nSumStartDay = -1;
	m_sSumStartDay = _T("");
	m_tLastAttDate = COleDateTime::GetCurrentTime();
	m_tLastSumDate = COleDateTime::GetCurrentTime();
	//}}AFX_DATA_INIT
}

void CSetWorkConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetWorkConfigDlg)
	DDX_Check(pDX, IDC_CH_AUTOEXEC, m_bAutoExec);
	DDX_Text(pDX, IDC_ED_AUTOEXECTIME, m_sAutoExecTime);
	DDV_MaxChars(pDX, m_sAutoExecTime, 6);
	DDX_Text(pDX, IDC_ED_MONEY_DIGIT, m_nMoneyDigit);
	DDV_MinMaxLong(pDX, m_nMoneyDigit, 0, 4);
	DDX_CBIndex(pDX, IDC_CB_TIME_SHAPE, m_nTimeShape);
	DDX_Text(pDX, IDC_ED_MINUTE_DIGIT, m_nMinuteDigit);
	DDV_MinMaxLong(pDX, m_nMinuteDigit, 0, 4);
	DDX_CBIndex(pDX, IDC_CB_SUMPERIOD_TYPE, m_nSumPeriodType);
	DDX_CBIndex(pDX, IDC_CB_SUMSTART_DAY, m_nSumStartDay);
	DDX_Text(pDX, IDC_ED_SUMSTART_DAY, m_sSumStartDay);
	DDX_DateTimeCtrl(pDX, IDC_DT_LAST_ATTDATE, m_tLastAttDate);
	DDX_DateTimeCtrl(pDX, IDC_DT_LAST_SUMDATE, m_tLastSumDate);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetWorkConfigDlg, CDialog)
	//{{AFX_MSG_MAP(CSetWorkConfigDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_CH_AUTOEXEC, OnChAutoexec)
	ON_CBN_SELCHANGE(IDC_CB_TIME_SHAPE, OnSelchangeCbTimeShape)
	ON_CBN_SELCHANGE(IDC_CB_SUMPERIOD_TYPE, OnSelchangeCbSumperiodType)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetWorkConfigDlg message handlers

HBRUSH CSetWorkConfigDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	
	// TODO: Change any attributes of the DC here
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	}

	// TODO: Return a different brush if the default is not desired
	return hbr;
}

BOOL CSetWorkConfigDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_LAST_ATTDATE))->SetFormat("yyyy-MM-dd");
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_LAST_SUMDATE))->SetFormat("yyyy-MM-dd");
	
	((CComboBox*)GetDlgItem(IDC_CB_TIME_SHAPE))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_SHAPE0));
	((CComboBox*)GetDlgItem(IDC_CB_TIME_SHAPE))->AddString(theApp.multiLang->GetTextItem(TDC_TIME_SHAPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SUMPERIOD_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SUMPERIOD_TYPE0));
	((CComboBox*)GetDlgItem(IDC_CB_SUMPERIOD_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SUMPERIOD_TYPE1));
	((CComboBox*)GetDlgItem(IDC_CB_SUMPERIOD_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SUMPERIOD_TYPE2));
	
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_SUN));
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_MON));
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_TUE));
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_WED));
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_THU));
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_FRI));
	((CComboBox*)GetDlgItem(IDC_CB_SUMSTART_DAY))->AddString(theApp.multiLang->GetTextItem(TDC_ST_SAT));

	GetWorkConfig();

	if (sc.autoExecTime < 0) // 사용하지 않음
	{
		m_bAutoExec = FALSE;
		m_sAutoExecTime = " 00:00";
	}
	else
	{
		m_bAutoExec = TRUE;
		m_sAutoExecTime = ConvDHHMMfromMinute(sc.autoExecTime);
	}
	m_nMoneyDigit = sc.moneyDigit;
	m_nTimeShape = sc.timeShape;
	m_nMinuteDigit = sc.minuteDigit;
	m_nSumPeriodType = sc.sumPeriodType;
	if ((sc.sumStartDay > 1 && sc.sumStartDay < 29) || (sc.sumStartDay < -1 && sc.sumStartDay > -29))
		m_sSumStartDay.Format("%d", sc.sumStartDay);
	else
		m_sSumStartDay.Format("%d", 1);
	if (sc.sumStartDay >= 1 && sc.sumStartDay <= 7)
		m_nSumStartDay = sc.sumStartDay-1;
	else
		m_nSumStartDay = 0;
	m_tLastAttDate.SetDate(StrToVal((BYTE*)&sc.wLastResultDate[0], 4, 10), StrToVal((BYTE*)&sc.wLastResultDate[4], 2, 10), StrToVal((BYTE*)&sc.wLastResultDate[6], 2, 10));
	m_tLastSumDate.SetDate(StrToVal((BYTE*)&sc.wLastSumDate[0], 4, 10), StrToVal((BYTE*)&sc.wLastSumDate[4], 2, 10), StrToVal((BYTE*)&sc.wLastSumDate[6], 2, 10));

	UpdateData(FALSE);

	OnChAutoexec();
	OnSelchangeCbTimeShape();
	OnSelchangeCbSumperiodType();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetWorkConfigDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_WORK_CONFIG)); // Title
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));

	GetDlgItem(IDC_FR_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WORK_CONFIG));
	GetDlgItem(IDC_CH_AUTOEXEC)->SetWindowText(theApp.multiLang->GetTextItem(TDC_AUTOEXEC_WORK));
	GetDlgItem(IDC_ST_MONEY_DIGIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MONEY_DIGIT));
	GetDlgItem(IDC_ST_TIME_SHAPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TIME_SHAPE));
	GetDlgItem(IDC_ST_MINUTE_DIGIT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MINUTE_DIGIT));
	GetDlgItem(IDC_ST_SUMPERIOD_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUMPERIOD_TYPE));
	GetDlgItem(IDC_ST_SUMSTART_DAY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUMSTART_DAY));
	GetDlgItem(IDC_ST_LASTDATE_WORKPROC)->SetWindowText(theApp.multiLang->GetTextItem(TDC_LASTDATE_WORKPROC));
	GetDlgItem(IDC_ST_LASTDATE_WORKSUM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_LASTDATE_WORKSUM));
	GetDlgItem(IDC_ST_DATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DATE));
}

bool GetWorkConfig()
{
	bool bResult = true;
	BYTE retVal = RSP_ERROR;

	long len = 0;

	/** Query: 8 **/
	retVal = theApp.udb.dbRecordRead("wWorkConfig", 9, ""
			, "L_MoneyDigit"		, COL_LONG	, &sc.moneyDigit		, sizeof sc.moneyDigit			, &len
			, "L_TimeShape"			, COL_LONG	, &sc.timeShape			, sizeof sc.timeShape			, &len
			, "L_MinuteDigit"		, COL_LONG	, &sc.minuteDigit		, sizeof sc.minuteDigit			, &len
			, "L_SumPeriodType"		, COL_LONG	, &sc.sumPeriodType		, sizeof sc.sumPeriodType		, &len
			, "L_SumStartDay"		, COL_LONG	, &sc.sumStartDay		, sizeof sc.sumStartDay			, &len
			, "L_AutoExecTime"		, COL_LONG	, &sc.autoExecTime		, sizeof sc.autoExecTime		, &len
			, "C_LastResultDate"	, COL_CHAR	, sc.wLastResultDate	, sizeof sc.wLastResultDate		, &len
			, "C_LastSumDate"		, COL_CHAR	, sc.wLastSumDate		, sizeof sc.wLastSumDate		, &len
			, "L_LastSumWeek"		, COL_LONG	, &sc.wLastSumWeek		, sizeof sc.wLastSumWeek		, &len
		);
	if (retVal == RSP_OK)
	{
		if (sc.autoExecTime >= 4320) sc.autoExecTime = 2880; // 담날 00:00(+00:00)
		if (strlen(sc.wLastResultDate) != 8) strcpy(sc.wLastResultDate, "20010101");
		if (strlen(sc.wLastSumDate) != 8) strcpy(sc.wLastSumDate, "20010101");
	}
	else
	{
		theApp.udb.ErrorMessage("[R:wWorkConfig] Fail to get Server Config about Work.!!!");
		bResult = false;
	}

	return bResult;
}

bool SetWorkConfig()
{
	bool bResult = true;
	BYTE retVal = RSP_ERROR;

	long nLen = 4;
	
	// 근태 관련 설정값 저장
	/** Query: 597 **/
	retVal = theApp.udb.dbRecordUpdate("wWorkConfig", 9, ""
			, "L_MoneyDigit"		, COL_LONG	, &sc.moneyDigit		, nLen
			, "L_TimeShape"			, COL_LONG	, &sc.timeShape			, nLen
			, "L_MinuteDigit"		, COL_LONG	, &sc.minuteDigit		, nLen
			, "L_SumPeriodType"		, COL_LONG	, &sc.sumPeriodType		, nLen
			, "L_SumStartDay"		, COL_LONG	, &sc.sumStartDay		, nLen
			, "L_AutoExecTime"		, COL_LONG	, &sc.autoExecTime		, nLen
			, "C_LastResultDate"	, COL_CHAR	, sc.wLastResultDate	, strlen(sc.wLastResultDate)
			, "C_LastSumDate"		, COL_CHAR	, sc.wLastSumDate		, strlen(sc.wLastSumDate)
			, "L_LastSumWeek"		, COL_LONG	, &sc.wLastSumWeek		, nLen
		);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:wWorkConfig] Fail to set Server Config about Work.!!!");
		bResult = false;
	}

	return bResult;
}

void CSetWorkConfigDlg::OnBtModify() 
{
	// TODO: Add your control notification handler code here
	if(!UpdateData(TRUE)) return;

	// 근태 관련 항목 체크
	long	nAutoExecTime;
	if(m_bAutoExec)
	{
		if((nAutoExecTime = ConvDHHMMtoMinute(m_sAutoExecTime)) < 0)
		{
			CString	str;
			SetFocusEdit(GetDlgItem(IDC_ED_AUTOEXECTIME));
			str.Format("[%s] : %s \n%s", theApp.multiLang->GetTextItem(TDC_AUTOEXEC_WORK), theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
			AfxMessageBox(str);
			return;
		}
	}
	else
	{
		nAutoExecTime = -1;
	}
	
	// 근태 관련 처리
	sc.autoExecTime = nAutoExecTime;
	sc.moneyDigit = m_nMoneyDigit;
	sc.timeShape = m_nTimeShape;
	sc.minuteDigit = m_nMinuteDigit;
	sc.sumPeriodType = m_nSumPeriodType;	if(m_nSumPeriodType == 0) //월단위
	{
		sc.sumStartDay = atol(m_sSumStartDay);
	}
	else // 주단위
	{
		sc.sumStartDay = m_nSumStartDay + 1;
	}
	
	CString str;
	str.Format("%04d%02d%02d", m_tLastAttDate.GetYear(), m_tLastAttDate.GetMonth(), m_tLastAttDate.GetDay());
	theApp.WriteProfileString("Work_Result", "Last_Proc_Date", str);
	if(sc.logon.auth.mgrScope == 2) strcpy(sc.wLastResultDate, str);
	str.Format("%04d%02d%02d", m_tLastSumDate.GetYear(), m_tLastSumDate.GetMonth(), m_tLastSumDate.GetDay());
	theApp.WriteProfileString("Work_Summary", "Last_Proc_Date", str);
	if(sc.logon.auth.mgrScope == 2) strcpy(sc.wLastSumDate, str);
	theApp.WriteProfileString("Work_Summary", "Last_Proc_Week", "1"); // 날짜 변경시 주는 무조건 1주차로
	if(sc.logon.auth.mgrScope == 2) sc.wLastSumWeek = 1;

	SetWorkConfig();

	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDS_SET_WORK_CONFIG));

//	BroadcastClientModify(JOB_CLASS_CONFIG, JOB_PROC_MODIFY, sc.logon.uid, 0, 0);
	
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_SETTING));
}

void CSetWorkConfigDlg::OnChAutoexec() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_bAutoExec)
	{
		GetDlgItem(IDC_ED_AUTOEXECTIME)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_AUTOEXECTIME)->EnableWindow(FALSE);
	}
	UpdateData(FALSE);
}

void CSetWorkConfigDlg::OnSelchangeCbTimeShape() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_nTimeShape == 0) // 시분형태
	{
		GetDlgItem(IDC_ED_MINUTE_DIGIT)->EnableWindow(FALSE);
		m_nMinuteDigit = 0;
	}
	else // 숫자형태
	{
		GetDlgItem(IDC_ED_MINUTE_DIGIT)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CSetWorkConfigDlg::OnSelchangeCbSumperiodType() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_nSumPeriodType == 0) // 월단위
	{
		GetDlgItem(IDC_ED_SUMSTART_DAY)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ST_DATE)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_CB_SUMSTART_DAY)->ShowWindow(SW_HIDE);
	}
	else // 주단위
	{
		GetDlgItem(IDC_ED_SUMSTART_DAY)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_ST_DATE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_CB_SUMSTART_DAY)->ShowWindow(SW_NORMAL);
	}
	UpdateData(FALSE);
}

// SetElseConfigDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetElseConfigDlg.h"
#include "SetOptionDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

bool DBGetWorkConfig()
{
	long	len;

	// 근태 관련 설정값 읽기
	BYTE retVal = theApp.udb.dbRecordRead("wWorkConfig", 11, "",	//Neis 9=>11
			//Neis
			"C_NeisSavePath", COL_VCHAR, sc.NeisSavePath, sizeof sc.NeisSavePath, &len,
			"L_NeisUsed", COL_LONG, &sc.nNeisUsed, sizeof sc.nNeisUsed, &len,

			"L_MoneyDigit", COL_LONG, &sc.moneyDigit, sizeof sc.moneyDigit, &len,
			"L_TimeShape", COL_LONG, &sc.timeShape, sizeof sc.timeShape, &len,
			"L_MinuteDigit", COL_LONG, &sc.minuteDigit, sizeof sc.minuteDigit, &len,
			"L_SumPeriodType", COL_LONG, &sc.sumPeriodType, sizeof sc.sumPeriodType, &len,
			"L_SumStartDay", COL_LONG, &sc.sumStartDay, sizeof sc.sumStartDay, &len,
			"L_AutoExecTime", COL_LONG, &sc.autoExecTime, sizeof sc.autoExecTime, &len,
			"C_LastResultDate", COL_CHAR, sc.wLastResultDate, sizeof sc.wLastResultDate, &len,
			"C_LastSumDate", COL_CHAR, sc.wLastSumDate, sizeof sc.wLastSumDate, &len,
			"L_LastSumWeek", COL_LONG, &sc.wLastSumWeek, sizeof sc.wLastSumWeek, &len);
	if(retVal == RSP_OK)
	{
		if(sc.autoExecTime >= 4320) sc.autoExecTime = 2880; // 담날 00:00(+00:00)
		if(strlen(sc.wLastResultDate) != 8) strcpy(sc.wLastResultDate, "20010101");
		if(strlen(sc.wLastSumDate) != 8) strcpy(sc.wLastSumDate, "20010101");
	}
	else
	{
		theApp.udb.ErrorMessage("[R:wWorkConfig] Fail to get Server Config about Work.!!!");
		return false;
	}
	return true;
}

bool DBSetWorkConfig()
{
	long longLen = 4;

	// 근태 관련 설정값 저장
	BYTE retVal = theApp.udb.dbRecordUpdate("wWorkConfig", 11, "",	//Neis 9 => 11
			//Neis
			"C_NeisSavePath", COL_VCHAR, sc.NeisSavePath, strlen(sc.NeisSavePath),
			"L_NeisUsed", COL_LONG, &sc.nNeisUsed, longLen,

			"L_MoneyDigit", COL_LONG, &sc.moneyDigit, longLen,
			"L_TimeShape", COL_LONG, &sc.timeShape, longLen,
			"L_MinuteDigit", COL_LONG, &sc.minuteDigit, longLen,
			"L_SumPeriodType", COL_LONG, &sc.sumPeriodType, longLen,
			"L_SumStartDay", COL_LONG, &sc.sumStartDay, longLen,
			"L_AutoExecTime", COL_LONG, &sc.autoExecTime, longLen,
			"C_LastResultDate", COL_CHAR, sc.wLastResultDate, strlen(sc.wLastResultDate),
			"C_LastSumDate", COL_CHAR, sc.wLastSumDate, strlen(sc.wLastSumDate),
			"L_LastSumWeek", COL_LONG, &sc.wLastSumWeek, longLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:wWorkConfig] Fail to set Server Config about Work.!!!");
		return false;
	}
	return true;
}

/////////////////////////////////////////////////////////////////////////////
// CSetElseConfigDlg dialog

CSetElseConfigDlg::CSetElseConfigDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetElseConfigDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetElseConfigDlg)
	m_bAutoExec = FALSE;
	m_tLastAttDate = COleDateTime::GetCurrentTime();
	m_tLastSumDate = COleDateTime::GetCurrentTime();
	m_nMoneyDigit = 0;
	m_nTimeShape = -1;
	m_nSumPeriodType = -1;
	m_nSumStartDay = -1;
	m_sSumStartDay = _T("");
	m_sAutoExecTime = _T("");
	m_nMinuteDigit = 0;
	m_bMobAccess = FALSE;
	m_bMobDoor = FALSE;
	m_bWebAccess = FALSE;
	m_bWebDoor = FALSE;
	m_strNeisSavePath = _T("");
	m_bUseNeis = FALSE;
	//}}AFX_DATA_INIT
}

void CSetElseConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetElseConfigDlg)
	DDX_Check(pDX, IDC_CH_AUTOEXEC, m_bAutoExec);
	DDX_DateTimeCtrl(pDX, IDC_DT_LAST_ATTDATE, m_tLastAttDate);
	DDX_DateTimeCtrl(pDX, IDC_DT_LAST_SUMDATE, m_tLastSumDate);
	DDX_Text(pDX, IDC_ED_MONEY_DIGIT, m_nMoneyDigit);
	DDV_MinMaxLong(pDX, m_nMoneyDigit, 0, 4);
	DDX_CBIndex(pDX, IDC_CB_TIME_SHAPE, m_nTimeShape);
	DDX_CBIndex(pDX, IDC_CB_SUMPERIOD_TYPE, m_nSumPeriodType);
	DDX_CBIndex(pDX, IDC_CB_SUMSTART_DAY, m_nSumStartDay);
	DDX_Text(pDX, IDC_ED_SUMSTART_DAY, m_sSumStartDay);
	DDX_Text(pDX, IDC_ED_AUTOEXECTIME, m_sAutoExecTime);
	DDV_MaxChars(pDX, m_sAutoExecTime, 6);
	DDX_Text(pDX, IDC_ED_MINUTE_DIGIT, m_nMinuteDigit);
	DDV_MinMaxLong(pDX, m_nMinuteDigit, 0, 4);
	DDX_Check(pDX, IDC_CH_MOB_ACCESS, m_bMobAccess);
	DDX_Check(pDX, IDC_CH_MOB_DOOR, m_bMobDoor);
	DDX_Check(pDX, IDC_CH_WEB_ACCESS, m_bWebAccess);
	DDX_Check(pDX, IDC_CH_WEB_DOOR, m_bWebDoor);
	DDX_Text(pDX, IDC_ED_NEIS_SAVEPATH, m_strNeisSavePath);
	DDX_Check(pDX, IDC_CH_USE_NEIS, m_bUseNeis);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetElseConfigDlg, CDialog)
	//{{AFX_MSG_MAP(CSetElseConfigDlg)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_SUMPERIOD_TYPE, OnSelchangeCbSumPeriodType)
	ON_BN_CLICKED(IDC_CH_AUTOEXEC, OnChAutoExec)
	ON_CBN_SELCHANGE(IDC_CB_TIME_SHAPE, OnSelchangeCbTimeShape)
	ON_BN_CLICKED(IDC_CH_MOB_ACCESS, OnChMobAccess)
	ON_BN_CLICKED(IDC_CH_WEB_ACCESS, OnChWebAccess)
	ON_BN_CLICKED(IDC_BTN_NEIS_SAVEPATH, OnBtnNeisSavePath)
	ON_BN_CLICKED(IDC_CH_USE_NEIS, OnChUseNeis)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetElseConfigDlg message handlers

void CSetElseConfigDlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ELSE_OPTION_SETTING)); // Title
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	// 근태 관련 컨트롤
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

	GetDlgItem(IDC_ST_WEB_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_WEB_CONTROL));
	GetDlgItem(IDC_CH_WEB_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALLOW_ACCESS));
	GetDlgItem(IDC_CH_WEB_DOOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOOR_CONTROL));
	GetDlgItem(IDC_ST_MOB_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MOBILE_CONTROL));
	GetDlgItem(IDC_CH_MOB_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALLOW_ACCESS));
	GetDlgItem(IDC_CH_MOB_DOOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOOR_CONTROL));

	//Neis
	GetDlgItem(IDC_GB_USE_NEIS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_NEIS));
	GetDlgItem(IDC_CH_USE_NEIS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_USED_NEIS));
}

BOOL CSetElseConfigDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	((CSetOptionDlg*)pDlg)->pTabDlg[4] = this;
	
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

	/*
	m_frmServerOption.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);

	m_frmTerminal.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/

	DBGetWorkConfig();

/*
	// 자동 처리 프로세서 일단 미사용
	sc.autoExecTime = -1;
	GetDlgItem(IDC_CH_AUTOEXEC)->EnableWindow(FALSE);
	GetDlgItem(IDC_ED_AUTOEXECTIME)->EnableWindow(FALSE);
*/
	// 근태 관련
	if(sc.autoExecTime < 0) // 사용않음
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
	if((sc.sumStartDay > 1 && sc.sumStartDay < 29) || (sc.sumStartDay < -1 && sc.sumStartDay > -29))
		m_sSumStartDay.Format("%d", sc.sumStartDay);
	else
		m_sSumStartDay.Format("%d", 1);
	if(sc.sumStartDay >= 1 && sc.sumStartDay <= 7)
		m_nSumStartDay = sc.sumStartDay-1;
	else
		m_nSumStartDay = 0;
	m_tLastAttDate.SetDate(StrToVal((BYTE*)&sc.wLastResultDate[0], 4, 10), StrToVal((BYTE*)&sc.wLastResultDate[4], 2, 10), StrToVal((BYTE*)&sc.wLastResultDate[6], 2, 10));
	m_tLastSumDate.SetDate(StrToVal((BYTE*)&sc.wLastSumDate[0], 4, 10), StrToVal((BYTE*)&sc.wLastSumDate[4], 2, 10), StrToVal((BYTE*)&sc.wLastSumDate[6], 2, 10));

	//Neis
	m_strNeisSavePath = sc.NeisSavePath;
	m_bUseNeis = sc.nNeisUsed;

	GetRemoteAccessConfig();
	
	UpdateData(FALSE);
	OnChAutoExec();
	OnSelchangeCbSumPeriodType();
	OnSelchangeCbTimeShape();

	OnChUseNeis();
	return TRUE;  // return TRUE unless you set the focus to a control
}

void CSetElseConfigDlg::OnBtCancel() 
{
	OnCancel();
}

void CSetElseConfigDlg::OnBtModify() 
{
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

	//Neis
	strcpy(sc.NeisSavePath, m_strNeisSavePath);
	sc.nNeisUsed = m_bUseNeis;

	DBSetWorkConfig();
	SetRemoteAccessConfig();
	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDC_ALT_SERVER));
	
	BroadcastClientModify(JOB_CLASS_CONFIG, JOB_PROC_MODIFY, sc.logon.uid, 0, 0);

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));

	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);
	
	//CDialog::OnOK();
}


HBRUSH CSetElseConfigDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetElseConfigDlg::OnSelchangeCbSumPeriodType() 
{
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

void CSetElseConfigDlg::OnChAutoExec() 
{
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

void CSetElseConfigDlg::OnSelchangeCbTimeShape() 
{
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

BOOL CSetElseConfigDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

void CSetElseConfigDlg::GetRemoteAccessConfig()
{
	BYTE retVal = RSP_ERROR;
	char szWebOpen[31] = {0,};
	char szMobileOpen[31] = {0,};
	long len = 0;

	retVal = theApp.udb.dbRecordRead("tConfig", 2, "",
		"C_WebOpen", COL_VCHAR, szWebOpen, sizeof szWebOpen, &len,
		"C_MobileOpen", COL_VCHAR, szMobileOpen, sizeof szMobileOpen, &len);

	if (retVal == RSP_OK)
	{
		if (szWebOpen[0] == '0')
		{
			m_bWebAccess = FALSE;
			GetDlgItem(IDC_CH_WEB_DOOR)->EnableWindow(FALSE);
		}
		else
		{
			m_bWebAccess = TRUE;
			GetDlgItem(IDC_CH_WEB_DOOR)->EnableWindow(TRUE);
		}
		
		if (szWebOpen[1] == '0')
			m_bWebDoor = FALSE;
		else
			m_bWebDoor = TRUE;

		if (szMobileOpen[0] == '0')
		{
			m_bMobAccess = FALSE;
			GetDlgItem(IDC_CH_MOB_DOOR)->EnableWindow(FALSE);
		}
		else
		{
			m_bMobAccess = TRUE;
			GetDlgItem(IDC_CH_MOB_DOOR)->EnableWindow(TRUE);
		}

		if (szMobileOpen[1] == '0')
			m_bMobDoor = FALSE;
		else
			m_bMobDoor = TRUE;
	}


}

void CSetElseConfigDlg::SetRemoteAccessConfig()
{
	char szWebOpen[31] = {0,};
	char szMobileOpen[31] = {0,};

	szWebOpen[0] = (m_bWebAccess ? '1' : '0');
	szWebOpen[1] = (m_bWebDoor ? '1' : '0' );

	szMobileOpen[0] = (m_bMobAccess ? '1' : '0');
	szMobileOpen[1] = (m_bMobDoor ? '1' : '0');



	theApp.udb.dbRecordUpdate("tConfig", 2, "",
		"C_WebOpen", COL_VCHAR, szWebOpen, strlen(szWebOpen),
		"C_MobileOpen", COL_VCHAR, szMobileOpen, strlen(szMobileOpen));
}

void CSetElseConfigDlg::OnChMobAccess() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bMobAccess)
	{
		GetDlgItem(IDC_CH_MOB_DOOR)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CH_MOB_DOOR)->EnableWindow(FALSE);
	}

	UpdateData(FALSE);
}

void CSetElseConfigDlg::OnChWebAccess() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bWebAccess)
	{
		GetDlgItem(IDC_CH_WEB_DOOR)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CH_WEB_DOOR)->EnableWindow(FALSE);
	}

	UpdateData(FALSE);
	
}

//Neis
void CSetElseConfigDlg::OnBtnNeisSavePath()
{
	UpdateData(TRUE);
	
	LPMALLOC pMalloc;
	
	if(SHGetMalloc (&pMalloc)!= NOERROR) return;
	
	BROWSEINFO		bInfo;
	LPITEMIDLIST	pidl;
	
	ZeroMemory((PVOID) &bInfo,sizeof (BROWSEINFO));
	
	if(!m_strInitDir.IsEmpty())
	{
		OLECHAR       olePath[MAX_PATH];
		ULONG         chEaten;
		ULONG         dwAttributes;
		HRESULT       hr;
		LPSHELLFOLDER pDesktopFolder;
		
		if(SUCCEEDED(SHGetDesktopFolder(&pDesktopFolder)))
		{
			MultiByteToWideChar(CP_ACP, MB_PRECOMPOSED, m_strInitDir.GetBuffer(MAX_PATH), -1, olePath, MAX_PATH);
			
			m_strInitDir.ReleaseBuffer(-1);
			hr = pDesktopFolder->ParseDisplayName(NULL,
				NULL,
				olePath,
				&chEaten,
				&pidl,
				&dwAttributes);
			if(FAILED(hr))
			{
				pMalloc ->Free (pidl);
				pMalloc ->Release ();
				return;
			}
			
			bInfo.pidlRoot = pidl;
		}
	}
	
	char szPath[MAX_PATH+1]={0,};
	bInfo.hwndOwner = NULL;
	bInfo.pszDisplayName = szPath;//m_strPicPath.GetBuffer(MAX_PATH);
	bInfo.lpszTitle = "";
	bInfo.ulFlags = BIF_RETURNFSANCESTORS|BIF_RETURNONLYFSDIRS;
	bInfo.lpfn = NULL;				// address of callback function
	bInfo.lParam = (LPARAM)this;    // pass address of object to callback function
	
	if((pidl = ::SHBrowseForFolder(&bInfo)) != NULL)
	{
		//if(::SHGetPathFromIDList(pidl, m_strPicPath.GetBuffer(MAX_PATH)) == FALSE)
		if(::SHGetPathFromIDList(pidl, szPath) == TRUE)
		{
			m_strNeisSavePath = szPath;
		}
		else
		{
			m_strNeisSavePath = "";
		}
	}
	
	pMalloc ->Free(pidl);
	pMalloc ->Release();
	UpdateData(FALSE);	
}

void CSetElseConfigDlg::OnChUseNeis()
{
	if( ((CButton *)GetDlgItem(IDC_CH_USE_NEIS))->GetCheck() )
	{
		GetDlgItem(IDC_BTN_NEIS_SAVEPATH)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_BTN_NEIS_SAVEPATH)->EnableWindow(FALSE);
	}
}
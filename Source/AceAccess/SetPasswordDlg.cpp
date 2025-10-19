// SetPasswordDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetOptionDlg.h"
#include "SetPasswordDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

bool DBGetPasswordConfig()
{
	bool	bResult = true;
	CString	str;
	long	len;

	// 초기값 지정
	sc.doorevent = 0;

	BYTE retVal = theApp.udb.dbRecordRead("tPWConfig", 16, "",
			"L_LengthMin", COL_LONG, &pc.nLengthMin, sizeof pc.nLengthMin, &len,
			"L_LengthMax", COL_LONG, &pc.nLengthMax, sizeof pc.nLengthMax, &len,
			"L_DayLimit", COL_LONG, &pc.nDayLimit, sizeof pc.nDayLimit, &len,
			"C_NotAllowOldPW", COL_CHAR, pc.szNotAllowOldPW, sizeof pc.szNotAllowOldPW, &len,
			"L_WrongLimit", COL_LONG, &pc.nWrongLimit, sizeof pc.nWrongLimit, &len,
			"C_NotAllowDupChar", COL_CHAR, pc.szNotAllowDupChar, sizeof pc.szNotAllowDupChar, &len,
			"C_FirstChgPW", COL_CHAR, pc.szFirstChgPW, sizeof pc.szFirstChgPW, &len,
			"C_UpperLowerSame", COL_CHAR, pc.szUpperLowerSame, sizeof pc.szUpperLowerSame, &len,
			"C_NotAllowSameID", COL_CHAR, pc.szNotAllowSameID, sizeof pc.szNotAllowSameID, &len,
			"C_CreateOpt", COL_CHAR, pc.szCreateOpt, sizeof pc.szCreateOpt, &len,
			"C_OptUpper", COL_CHAR, pc.szOptUpper, sizeof pc.szOptUpper, &len,
			"C_OptLower", COL_CHAR, pc.szOptLower, sizeof pc.szOptLower, &len,
			"C_OptNumeric", COL_CHAR, pc.szOptNumber, sizeof pc.szOptNumber, &len,
			"C_OptSymbol", COL_CHAR, pc.szOptSymbol, sizeof pc.szOptSymbol, &len,
			"L_InitValue", COL_LONG, &pc.nInitValue, sizeof pc.nInitValue, &len,
			"C_InitPwd", COL_CHAR, pc.szInitPwd, sizeof pc.szInitPwd, &len);

	if(retVal == RSP_OK)
	{
		bResult = true;
	}
	else if(retVal == RSP_NODATA)
	{
		// Modify Failure Value
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tPWConfig] Fail to get Password Config");
		bResult = false;
	}


	return bResult;
}

bool DBSetPasswordConfig()
{
	long longLen = 4;

	BYTE retVal = theApp.udb.dbRecordUpdate("tPWConfig", 16, "",
			"L_LengthMin", COL_LONG, &pc.nLengthMin, longLen,
			"L_LengthMax", COL_LONG, &pc.nLengthMax, longLen,
			"L_DayLimit", COL_LONG, &pc.nDayLimit, longLen,
			"C_NotAllowOldPW", COL_CHAR, pc.szNotAllowOldPW, strlen(pc.szNotAllowOldPW),
			"L_WrongLimit", COL_LONG, &pc.nWrongLimit, longLen,
			"C_NotAllowDupChar", COL_CHAR, pc.szNotAllowDupChar, strlen(pc.szNotAllowDupChar),
			"C_FirstChgPW", COL_CHAR, pc.szFirstChgPW, strlen(pc.szFirstChgPW),
			"C_UpperLowerSame", COL_CHAR, pc.szUpperLowerSame, strlen(pc.szUpperLowerSame),
			"C_NotAllowSameID", COL_CHAR, pc.szNotAllowSameID, strlen(pc.szNotAllowSameID),
			"C_CreateOpt", COL_CHAR, pc.szCreateOpt, strlen(pc.szCreateOpt),
			"C_OptUpper", COL_CHAR, pc.szOptUpper, strlen(pc.szOptUpper),
			"C_OptLower", COL_CHAR, pc.szOptLower, strlen(pc.szOptLower),
			"C_OptNumeric", COL_CHAR, pc.szOptNumber, strlen(pc.szOptNumber),
			"C_OptSymbol", COL_CHAR, pc.szOptSymbol, strlen(pc.szOptSymbol),
			"L_InitValue", COL_LONG, &pc.nInitValue, longLen,
			"C_InitPwd", COL_CHAR, pc.szInitPwd, strlen(pc.szInitPwd) );


	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tPWConfig] Fail to set Password Config");
		return false;
	}
	return true;
}
/////////////////////////////////////////////////////////////////////////////
// CSetPasswordDlg dialog


CSetPasswordDlg::CSetPasswordDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetPasswordDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetPasswordDlg)
	m_bCharLimitOption = FALSE;
	m_bFirstChange = FALSE;
	m_bNotAllowDupChar = FALSE;
	m_bNotAllowOldPwd = FALSE;
	m_bNotAllowSameID = FALSE;
	m_bOptionLower = FALSE;
	m_bOptionNumeric = FALSE;
	m_bOptionSymbol = FALSE;
	m_bOptionUpper = FALSE;
	m_bUpperLowerSame = FALSE;
	m_nDayLimit = 0;
	m_sInitPassword = _T("");
	m_nLengthMax = 0;
	m_nLengthMin = 0;
	m_nWrongLimit = 0;
	//}}AFX_DATA_INIT
}


void CSetPasswordDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetPasswordDlg)
	DDX_Control(pDX, IDC_CB_INIT_METHOD, m_cbInitMethod);
	DDX_Check(pDX, IDC_CH_CHAR_OPTION, m_bCharLimitOption);
	DDX_Check(pDX, IDC_CH_FIRST_CHANGE, m_bFirstChange);
	DDX_Check(pDX, IDC_CH_NOTALLOW_DUPCHAR, m_bNotAllowDupChar);
	DDX_Check(pDX, IDC_CH_NOTALLOW_OLDPWD, m_bNotAllowOldPwd);
	DDX_Check(pDX, IDC_CH_NOTALLOW_SAMEID, m_bNotAllowSameID);
	DDX_Check(pDX, IDC_CH_OPTION_LOWER, m_bOptionLower);
	DDX_Check(pDX, IDC_CH_OPTION_NUMERIC, m_bOptionNumeric);
	DDX_Check(pDX, IDC_CH_OPTION_SYMBOL, m_bOptionSymbol);
	DDX_Check(pDX, IDC_CH_OPTION_UPPER, m_bOptionUpper);
	DDX_Check(pDX, IDC_CH_UPPERLOWER_SAME, m_bUpperLowerSame);
	DDX_Text(pDX, IDC_ED_DAY_LIMIT, m_nDayLimit);
	DDV_MinMaxLong(pDX, m_nDayLimit, 0, 1000000000);
	DDX_Text(pDX, IDC_ED_INIT_PWD, m_sInitPassword);
	DDV_MaxChars(pDX, m_sInitPassword, 30);
	DDX_Text(pDX, IDC_ED_LENGTH_MAX, m_nLengthMax);
	DDV_MinMaxLong(pDX, m_nLengthMax, 1, 30);
	DDX_Text(pDX, IDC_ED_LENGTH_MIN, m_nLengthMin);
	DDV_MinMaxLong(pDX, m_nLengthMin, 0, 30);
	DDX_Text(pDX, IDC_ED_WRONG_LIMIT, m_nWrongLimit);
	DDV_MinMaxLong(pDX, m_nWrongLimit, 0, 1000000000);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetPasswordDlg, CDialog)
	//{{AFX_MSG_MAP(CSetPasswordDlg)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_INIT_METHOD, OnSelchangeCbInitMethod)
	ON_BN_CLICKED(IDC_CH_CHAR_OPTION, OnChCharOption)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetPasswordDlg message handlers

BOOL CSetPasswordDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	// TODO: Add extra initialization here
	RefreshControls();
	RefreshData();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSetPasswordDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetPasswordDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_PWD_SECURITY)); // Title

	GetDlgItem(IDC_FR_USE_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_USE_OPTION));
	GetDlgItem(IDC_ST_DAY_LIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_DAY_LIMIT));
	GetDlgItem(IDC_ST_WRONG_LIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_WRONG_LIMIT));
	GetDlgItem(IDC_CH_FIRST_CHANGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_FIRST_CHANGE));
	
	GetDlgItem(IDC_FR_INIT_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_INIT_PWD));
	GetDlgItem(IDC_ST_INIT_METHOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_INIT_METHOD));
	GetDlgItem(IDC_ST_INIT_PWD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_INIT_PWD));

	GetDlgItem(IDC_FR_CREATE_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_CREATE_OPTION));
	GetDlgItem(IDC_CH_NOTALLOW_OLDPWD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_NA_OLD_PWD));
	GetDlgItem(IDC_CH_NOTALLOW_DUPCHAR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_NA_DUP_CHAR));
	GetDlgItem(IDC_CH_UPPERLOWER_SAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_STRICMP));
	GetDlgItem(IDC_CH_NOTALLOW_SAMEID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_NA_SAME_ID));
	GetDlgItem(IDC_ST_LENGTH_LIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_LENGTH_LIMIT));

	GetDlgItem(IDC_CH_CHAR_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_USE_CHAR_LIMIT));
	GetDlgItem(IDC_FR_CHAR_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_CHAR_LIMIT));
	GetDlgItem(IDC_CH_OPTION_UPPER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_OPT_UPPER));
	GetDlgItem(IDC_CH_OPTION_UPPER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_OPT_UPPER));
	GetDlgItem(IDC_CH_OPTION_LOWER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_OPT_LOWER));
	GetDlgItem(IDC_CH_OPTION_NUMERIC)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_OPT_NUMERIC));
	GetDlgItem(IDC_CH_OPTION_SYMBOL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PWD_OPT_SYMBOL));

	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));

	m_cbInitMethod.Clear();
	m_cbInitMethod.AddString(theApp.multiLang->GetTextItem(TDS_PWD_SPECIFIC_VALUE));

	m_cbInitMethod.AddString(theApp.multiLang->GetTextItem(TDS_UNIQUEID));

	UpdateData(FALSE);

}

BOOL CSetPasswordDlg::RefreshData()
{

	m_bCharLimitOption = (!stricmp(pc.szCreateOpt, "Y") ? TRUE : FALSE);
	if (!stricmp(pc.szCreateOpt, "Y"))
	{
		GetDlgItem(IDC_CH_OPTION_UPPER)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_OPTION_UPPER)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_OPTION_LOWER)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_OPTION_NUMERIC)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_OPTION_SYMBOL)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CH_OPTION_UPPER)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_OPTION_UPPER)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_OPTION_LOWER)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_OPTION_NUMERIC)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_OPTION_SYMBOL)->EnableWindow(FALSE);
	}
	m_bFirstChange = (!stricmp(pc.szFirstChgPW, "Y") ? TRUE : FALSE);
	m_bNotAllowDupChar = (!stricmp(pc.szNotAllowDupChar, "Y") ? TRUE : FALSE);
	m_bNotAllowOldPwd = (!stricmp(pc.szNotAllowOldPW, "Y") ? TRUE : FALSE);
	m_bNotAllowSameID = (!stricmp(pc.szNotAllowSameID, "Y") ? TRUE : FALSE);
	m_bOptionLower = (!stricmp(pc.szOptLower, "Y") ? TRUE : FALSE);
	m_bOptionNumeric = (!stricmp(pc.szOptNumber, "Y") ? TRUE : FALSE);
	m_bOptionSymbol = (!stricmp(pc.szOptSymbol, "Y") ? TRUE : FALSE);
	m_bOptionUpper = (!stricmp(pc.szOptUpper, "Y") ? TRUE : FALSE);
	m_bUpperLowerSame = (!stricmp(pc.szUpperLowerSame, "Y") ? TRUE : FALSE);
	m_cbInitMethod.SetCurSel(pc.nInitValue);
	if (pc.nInitValue == 0 )
	{
		GetDlgItem(IDC_ED_INIT_PWD)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_INIT_PWD)->EnableWindow(FALSE);
	}

	m_nDayLimit = pc.nDayLimit;

	m_nLengthMax = pc.nLengthMax;
	m_nLengthMin = pc.nLengthMin;
	m_nWrongLimit = pc.nWrongLimit;
	m_sInitPassword.Format("%s", pc.szInitPwd);

	UpdateData(FALSE);

	return TRUE;
}

void CSetPasswordDlg::OnSelchangeCbInitMethod() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_cbInitMethod.GetCurSel() == 0)
	{
		GetDlgItem(IDC_ED_INIT_PWD)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_INIT_PWD)->EnableWindow(FALSE);
	}
	
	UpdateData(FALSE);
	
}

void CSetPasswordDlg::OnChCharOption() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	GetDlgItem(IDC_CH_OPTION_UPPER)->EnableWindow(m_bCharLimitOption);
	GetDlgItem(IDC_CH_OPTION_UPPER)->EnableWindow(m_bCharLimitOption);
	GetDlgItem(IDC_CH_OPTION_LOWER)->EnableWindow(m_bCharLimitOption);
	GetDlgItem(IDC_CH_OPTION_NUMERIC)->EnableWindow(m_bCharLimitOption);
	GetDlgItem(IDC_CH_OPTION_SYMBOL)->EnableWindow(m_bCharLimitOption);

	UpdateData(FALSE);
	
}

void CSetPasswordDlg::OnBtModify() 
{
	// TODO: Add your control notification handler code here

	if(!UpdateData(TRUE)) return;
	
	if(m_nLengthMax < m_nLengthMin)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWD_LENGTH));
		((CEdit*)GetDlgItem(IDC_ED_LENGTH_MIN))->SetFocus();
		((CEdit*)GetDlgItem(IDC_ED_LENGTH_MIN))->SetSel(0, -1);
		return;
	}

	pc.nDayLimit = m_nDayLimit;
	pc.nInitValue = m_cbInitMethod.GetCurSel();
	pc.nLengthMax = m_nLengthMax;
	pc.nLengthMin = m_nLengthMin;
	pc.nWrongLimit = m_nWrongLimit;
	m_bCharLimitOption ? strcpy(pc.szCreateOpt, "Y") : strcpy(pc.szCreateOpt, "N");
	m_bFirstChange ? strcpy(pc.szFirstChgPW, "Y") : strcpy(pc.szFirstChgPW, "N");
	m_bNotAllowDupChar ? strcpy(pc.szNotAllowDupChar, "Y") : strcpy(pc.szNotAllowDupChar, "N");
	m_bNotAllowOldPwd ? strcpy(pc.szNotAllowOldPW, "Y") : strcpy(pc.szNotAllowOldPW, "N");
	m_bNotAllowSameID ? strcpy(pc.szNotAllowSameID, "Y") : strcpy(pc.szNotAllowSameID, "N");
	m_bOptionLower ? strcpy(pc.szOptLower, "Y") : strcpy(pc.szOptLower, "N");
	m_bOptionUpper ? strcpy(pc.szOptUpper, "Y") : strcpy(pc.szOptUpper, "N");
	m_bOptionNumeric ? strcpy(pc.szOptNumber, "Y") : strcpy(pc.szOptNumber, "N");
	m_bOptionSymbol ? strcpy(pc.szOptSymbol, "Y") : strcpy(pc.szOptSymbol, "N");
	m_bUpperLowerSame ? strcpy(pc.szUpperLowerSame, "Y") : strcpy(pc.szUpperLowerSame, "N");
	m_bOptionLower ? strcpy(pc.szOptLower, "Y") : strcpy(pc.szOptLower, "N");
	strcpy(pc.szInitPwd, m_sInitPassword.GetBuffer(0));
	
	DBSetPasswordConfig();
	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDS_SET_PWD_SECURITY));

	BroadcastClientModify(JOB_CLASS_CONFIG, JOB_PROC_MODIFY, sc.logon.uid, 0, 0);

	CWnd	*pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);
		
}

BOOL CSetPasswordDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	return CDialog::PreTranslateMessage(pMsg);
}

// SetAccessTimeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ACAccessTimeDlg.h"
#include "RulerSliderEx.h"
#include "ViewAccess.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif
/*
#define SIZE_CODE4		4
#define SIZE_NAME		30
#define LEN_TIMEZONE	8
#define LEN_REMARK		255
*/
/////////////////////////////////////////////////////////////////////////////
// CACAccessTimeDlg dialog

CACAccessTimeDlg::CACAccessTimeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CACAccessTimeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CACAccessTimeDlg)
	m_strCode = _T("");
	m_strCodeName = _T("");
	//}}AFX_DATA_INIT
	memset(m_Timezone, 0x00, sizeof(m_Timezone));
}

void CACAccessTimeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CACAccessTimeDlg)
	DDX_Control(pDX, IDC_DAY_PROG1, m_rDay[0]);
	DDX_Control(pDX, IDC_DAY_PROG2, m_rDay[1]);
	DDX_Control(pDX, IDC_DAY_PROG3, m_rDay[2]);
	DDX_Control(pDX, IDC_DAY_PROG4, m_rDay[3]);
	DDX_Control(pDX, IDC_DAY_PROG5, m_rDay[4]);
	DDX_Control(pDX, IDC_DAY_PROG6, m_rDay[5]);
	DDX_Control(pDX, IDC_DAY_PROG7, m_rDay[6]);
	DDX_Control(pDX, IDC_DAY_PROG8, m_rDay[7]);
	DDX_Control(pDX, IDC_CB_CODE, m_cbCode);
	DDX_CBString(pDX, IDC_CB_CODE, m_strCode);
	DDX_Text(pDX, IDC_ED_NAME, m_strCodeName);
//	DDX_Control(pDX, IDC_FRAME_SCHEDULE, m_frmSchedule);
//	DDX_Control(pDX, IDC_FRAME_HOLIDAY, m_frmHoliday);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CACAccessTimeDlg, CDialog)
	//{{AFX_MSG_MAP(CACAccessTimeDlg)
	ON_CBN_SELCHANGE(IDC_CB_CODE, OnSelchangeCbCode)
	ON_CONTROL_RANGE(CBN_SELCHANGE, IDC_CB_TIMEZONE1, IDC_CB_TIMEZONE8, OnSelchangeCbTimezone)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CACAccessTimeDlg message handlers
void CACAccessTimeDlg::RefreshControls()	//by_sohn_20080710
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSTIME));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_FRAME_SETDAY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETDAY));
	GetDlgItem(IDC_FRAME_SETHOLIDAY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETHOLIDAY));

	GetDlgItem(IDC_ST_SUN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SUN));
	GetDlgItem(IDC_ST_MON)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_MON));
	GetDlgItem(IDC_ST_TUE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TUE));
	GetDlgItem(IDC_ST_WED)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_WED));
	GetDlgItem(IDC_ST_THU)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_THU));
	GetDlgItem(IDC_ST_FRI)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_FRI));
	GetDlgItem(IDC_ST_SAT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SAT));
	GetDlgItem(IDC_ST_HOLIDAYS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_HOLIDAYS));
	GetDlgItem(IDC_ST_HOLIDAY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_HOLIDAY));

}

BOOL CACAccessTimeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	// TODO: Add extra initialization here
	m_cbCode.LimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	
	for(int i=0; i<8; i++)
	{
		m_rDay[i].m_pSchedule = &m_Timezone[i*60];
		m_rDay[i].m_nIndex = i;
	}
	
	DWORD	dwLen;
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};

	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));

	BYTE retVal = theApp.udb.dbFetchRead("cAccessTime", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == retVal)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
				m_cbCode.AddString(d_Code);
		}
	}
	theApp.udb.dbFetchEnd();

	for(i = 0; i < 8; i ++)
	{
		GetCodeNameToCombo(GetDlgItem(IDC_CB_TIMEZONE1+i), theApp.udb, "cTimezone");
		((CComboBox*)GetDlgItem(IDC_CB_TIMEZONE1+i))->SetCurSel(0);
	}
	
	GetCodeNameToCombo(GetDlgItem(IDC_CB_HOLIDAYS), theApp.udb, "cHoliday");
	((CComboBox*)GetDlgItem(IDC_CB_HOLIDAYS))->SetCurSel(0);
	

	/*
	m_frmSchedule.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(SS_CENTER);

	m_frmHoliday.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(SS_CENTER);
	*/

	SetColorButton();		// insert by kkk

	UpdateData(FALSE);
	OnSelchangeCbCode();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CACAccessTimeDlg::OnSelchangeCbCode() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	DWORD dwLen, dwError;
	char d_Name[SIZE_NAME+1]={0,};
	char d_Holiday[SIZE_CODE4+1]={0,};
	char d_TimezoneCode[8][SIZE_CODE4+1]={0,};
	char d_Remark[SIZE_REMARK+1]={0,};

	char d_Timezone[SIZE_TIMEZONE+1]={0,};
	char szCode[SIZE_CODE4+1] = {0,};


	char szQuery[1025];
	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);
	sprintf(szQuery, "where C_Code = '%s'", szCode);
	dwError = theApp.udb.dbRecordRead("cAccessTime", 11, szQuery,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen,
		"C_Sun", COL_CHAR, d_TimezoneCode[0], sizeof d_TimezoneCode[0], &dwLen,
		"C_Mon", COL_CHAR, d_TimezoneCode[1], sizeof d_TimezoneCode[1], &dwLen,
		"C_The", COL_CHAR, d_TimezoneCode[2], sizeof d_TimezoneCode[2], &dwLen,
		"C_Wed", COL_CHAR, d_TimezoneCode[3], sizeof d_TimezoneCode[3], &dwLen,
		"C_Thu", COL_CHAR, d_TimezoneCode[4], sizeof d_TimezoneCode[4], &dwLen,
		"C_Fri", COL_CHAR, d_TimezoneCode[5], sizeof d_TimezoneCode[5], &dwLen,
		"C_Sat", COL_CHAR, d_TimezoneCode[6], sizeof d_TimezoneCode[6], &dwLen,
		"C_Hol", COL_CHAR, d_TimezoneCode[7], sizeof d_TimezoneCode[7], &dwLen,
		"C_Remark", COL_VCHAR, d_Remark, sizeof d_Remark, &dwLen);

	if(RSP_OK == dwError)
	{
		m_strCodeName = d_Name;
		m_strCode = szCode;
		UpdateData(FALSE);
		for(int i = 0; i < 8; i ++)
		{
			int idx = ((CComboBox*)GetDlgItem(IDC_CB_TIMEZONE1+i))->FindString(-1, d_TimezoneCode[i]);
			((CComboBox*)GetDlgItem(IDC_CB_TIMEZONE1+i))->SetCurSel(idx);
			OnSelchangeCbTimezone(IDC_CB_TIMEZONE1+i);
		}
		int idx = ((CComboBox*)GetDlgItem(IDC_CB_HOLIDAYS))->FindString(-1, d_Holiday);
		((CComboBox*)GetDlgItem(IDC_CB_HOLIDAYS))->SetCurSel(idx);
	
	}
}

void CACAccessTimeDlg::OnSelchangeCbTimezone(WPARAM wParam) 
{
	UpdateData(TRUE);

	CString strCode;
	GetDlgItem(wParam)->GetWindowText(strCode);
	
	UpdateData(TRUE);
	DWORD dwLen, dwError;
	char d_Name[SIZE_NAME+1]={0,};
	char d_Timezone[SIZE_TIMEZONE+1]={0,};
	char szCode[SIZE_CODE4+1] = {0,};

	char szQuery[1025];
	sprintf(szQuery, "where C_Code = '%s'", strCode.Left(4));
	/*
	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);
	sprintf(szQuery, "where C_Code = '%s'", strCode.GetBuffer(0));
	dwError = theApp.udb.dbRecordRead("cTimezone", 1, szQuery,
		"C_Name", COL_CHAR, d_Name, sizeof d_Name, &dwLen);

	if(RSP_OK == dwError)
	{
		m_strCodeName = d_Name;
		m_strCode = szCode;
		UpdateData(FALSE);
	}
	*/

	dwError = theApp.udb.dbFetchRead("iTimezone", 1, szQuery,
		"C_Timezone", COL_CHAR, d_Timezone, sizeof d_Timezone, &dwLen);

	if(RSP_OK == dwError)
	{
		int i = 0;
		char szTemp[3]={0,};
		BYTE Timezone[60]={0,};
		//memset(m_Timezone, 0, sizeof m_Timezone);

		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			memset(szTemp, 0, sizeof szTemp);
			Timezone[i*5] = 1;
			memcpy(szTemp, d_Timezone, 2);
			Timezone[i*5+1] = atoi(szTemp);
			memcpy(szTemp, &d_Timezone[2], 2);
			Timezone[i*5+2] = atoi(szTemp);
			memcpy(szTemp, &d_Timezone[4], 2);
			Timezone[i*5+3] = atoi(szTemp);
			memcpy(szTemp, &d_Timezone[6], 2);
			Timezone[i*5+4] = atoi(szTemp);
			i++;
		}

		memcpy(&m_Timezone[(wParam-IDC_CB_TIMEZONE1)*60], Timezone, 60);
		Invalidate(TRUE);
	}
	theApp.udb.dbFetchEnd();
}

void CACAccessTimeDlg::OnOK() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	DWORD dwLen;
	char d_Code[SIZE_CODE4+1]={0,};
	char d_Name[SIZE_NAME+1]={0,};
	char d_Holiday[SIZE_CODE4+1]={0,};
	char d_TimezoneCode[8][SIZE_CODE4+1]={0,};
	char d_Remark[SIZE_REMARK+1]={0,};
	long d_Flag = 1;

	if (!CheckCodeAndName(GetDlgItem(IDC_CB_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;
	
	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));
	CString strCode;
	for(int i = 0; i < 8; i ++)
	{
		((CComboBox*)GetDlgItem(IDC_CB_TIMEZONE1+i))->GetWindowText(strCode);
		sprintf(d_TimezoneCode[i], "%s", strCode.Left(4));
	}
	((CComboBox*)GetDlgItem(IDC_CB_HOLIDAYS))->GetWindowText(strCode);
	sprintf(d_Holiday, "%s", strCode.Left(4));

	char szQuery[1024];
	sprintf(szQuery, "where C_Code = '%s'", m_strCode.GetBuffer(0));
	BYTE retVal = theApp.udb.dbRecordRead("cAccessTime", 1, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == retVal)
	{
		// Update
		retVal = theApp.udb.dbRecordUpdate("cAccessTime", 12, szQuery,
						"C_Name", COL_CHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"C_Holiday", COL_CHAR, d_Holiday, strlen(d_Holiday),
						"C_Sun", COL_CHAR, d_TimezoneCode[0], strlen(d_TimezoneCode[0]),
						"C_Mon", COL_CHAR, d_TimezoneCode[1], strlen(d_TimezoneCode[1]),
						"C_The", COL_CHAR, d_TimezoneCode[2], strlen(d_TimezoneCode[2]),
						"C_Wed", COL_CHAR, d_TimezoneCode[3], strlen(d_TimezoneCode[3]),
						"C_Thu", COL_CHAR, d_TimezoneCode[4], strlen(d_TimezoneCode[4]),
						"C_Fri", COL_CHAR, d_TimezoneCode[5], strlen(d_TimezoneCode[5]),
						"C_Sat", COL_CHAR, d_TimezoneCode[6], strlen(d_TimezoneCode[6]),
						"C_Hol", COL_CHAR, d_TimezoneCode[7], strlen(d_TimezoneCode[7]),
						"C_Remark", COL_CHAR, d_Remark, strlen(d_Remark));

	}
	else
	{
		// Insert
		retVal = theApp.udb.dbRecordWrite("cAccessTime", 13,
						"C_Code", COL_CHAR, d_Code, strlen(d_Code),
						"C_Name", COL_VCHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"C_Holiday", COL_CHAR, d_Holiday, strlen(d_Holiday),
						"C_Sun", COL_CHAR, d_TimezoneCode[0], strlen(d_TimezoneCode[0]),
						"C_Mon", COL_CHAR, d_TimezoneCode[1], strlen(d_TimezoneCode[1]),
						"C_The", COL_CHAR, d_TimezoneCode[2], strlen(d_TimezoneCode[2]),
						"C_Wed", COL_CHAR, d_TimezoneCode[3], strlen(d_TimezoneCode[3]),
						"C_Thu", COL_CHAR, d_TimezoneCode[4], strlen(d_TimezoneCode[4]),
						"C_Fri", COL_CHAR, d_TimezoneCode[5], strlen(d_TimezoneCode[5]),
						"C_Sat", COL_CHAR, d_TimezoneCode[6], strlen(d_TimezoneCode[6]),
						"C_Hol", COL_CHAR, d_TimezoneCode[7], strlen(d_TimezoneCode[7]),
						"C_Remark", COL_VCHAR, d_Remark, strlen(d_Remark));
	}

	if(retVal == RSP_OK)
	{
		CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);
		pView->m_tabCtrl.m_tab2->InitializeData();
		pView->m_tabCtrl.m_tab3->InitializeData();
		BroadcastClientModify(JOB_CLASS_ACCESS, JOB_PROC_MODIFY, d_Code, 0, 0);
	}
	
	CDialog::OnOK();
}


void CACAccessTimeDlg::SetColorButton()
{
	VERIFY(m_btnOk.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCancel.Attach(IDCANCEL, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CACAccessTimeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}
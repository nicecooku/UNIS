// SetTimezoneDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ACTimezoneDlg.h"
#include "RulerSliderEx.h"
#include "RulerDayEx.h"
#include "ViewAccess.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CACTimezoneDlg dialog
CACTimezoneDlg::CACTimezoneDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CACTimezoneDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CACTimezoneDlg)
	m_strCodeName = _T("");
	m_strCode = _T("");
	m_andor = -1;
	m_IsCard = FALSE;
	m_IsFace = FALSE;
	m_IsFpCard = FALSE;
	m_IsFp = FALSE;
	m_IsIris = FALSE;
	m_IsMobileKey = FALSE;
	m_IsPw = FALSE;
	//}}AFX_DATA_INIT
	memset(m_Timezone, 0x00, sizeof(m_Timezone));
	m_MaxSlider = MAX_SLIDER;

	m_nAuthTypeSelectCount = 0;
}

void CACTimezoneDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CACTimezoneDlg)
//	DDX_Control(pDX, IDC_CB_ACCESSTYPE, m_cbAuthType);
	DDX_Control(pDX, IDC_PROGRESS1, m_SliderCtrl);
	DDX_Control(pDX, IDC_CB_TIMEZONE, m_cbCode);
	DDX_Text(pDX, IDC_ED_NAME, m_strCodeName);
	DDX_CBString(pDX, IDC_CB_TIMEZONE, m_strCode);
	DDX_CBIndex(pDX, IDC_CB_ANDOR, m_andor);
	DDX_Check(pDX, IDC_CH_CARD, m_IsCard);
	DDX_Check(pDX, IDC_CH_FACE, m_IsFace);
	DDX_Check(pDX, IDC_CH_FPCARD, m_IsFpCard);
	DDX_Check(pDX, IDC_CH_FP, m_IsFp);
	DDX_Check(pDX, IDC_CH_IRIS, m_IsIris);
	DDX_Check(pDX, IDC_CH_MOBILEKEY, m_IsMobileKey);
	DDX_Check(pDX, IDC_CH_PW, m_IsPw);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CACTimezoneDlg, CDialog)
	//{{AFX_MSG_MAP(CACTimezoneDlg)
	ON_MESSAGE(WM_CHANGE_SLIDER, OnChangeSlider)
	ON_MESSAGE(WM_SELECT_SLIDER, OnSelectSlider)
	ON_CBN_SELCHANGE(IDC_CB_TIMEZONE, OnSelchangeCbTimezone)
	ON_CBN_EDITCHANGE(IDC_CB_TIMEZONE, OnEditchangeCbTimezone)
	ON_EN_CHANGE(IDC_ED_NAME, OnChangeEdName)
	ON_BN_CLICKED(IDC_BT_INITIALIZE, OnBtInitialize)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_CH_FP, OnChFp)
	ON_BN_CLICKED(IDC_CH_FPCARD, OnChFpcard)
	ON_BN_CLICKED(IDC_CH_PW, OnChPw)
	ON_BN_CLICKED(IDC_CH_CARD, OnChCard)
	ON_BN_CLICKED(IDC_CH_FACE, OnChFace)
	ON_BN_CLICKED(IDC_CH_MOBILEKEY, OnChMobilekey)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CACTimezoneDlg message handlers
void CACTimezoneDlg::RefreshControls()	//by_sohn_20080710
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_AC_TIMEZONE));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	GetDlgItem(IDC_BT_INITIALIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INITIALIZATION));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_AUTHTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));
	GetDlgItem(IDC_FRAME_SETTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTIME));
	
	GetDlgItem(IDC_CK_ZONE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE1));
	GetDlgItem(IDC_CK_ZONE2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE2));
	GetDlgItem(IDC_CK_ZONE3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE3));
	GetDlgItem(IDC_CK_ZONE4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE4));
	GetDlgItem(IDC_CK_ZONE5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE5));
	GetDlgItem(IDC_CK_ZONE6)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE6));
	GetDlgItem(IDC_CK_ZONE7)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE7));
	GetDlgItem(IDC_CK_ZONE8)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE8));
	GetDlgItem(IDC_CK_ZONE9)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE9));
	GetDlgItem(IDC_CK_ZONE10)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE10));
	GetDlgItem(IDC_CK_ZONE11)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE11));
	GetDlgItem(IDC_CK_ZONE12)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TIMEZONE12));

	//인증방식 확장
	GetDlgItem(IDC_ST_AUTH_COMBINATION)->SetWindowText(theApp.multiLang->GetTextItem(TDC_COMBINATION));
	GetDlgItem(IDC_CH_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FINGERPRINT));
	GetDlgItem(IDC_CH_FPCARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2));
	GetDlgItem(IDC_CH_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_CH_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3));
	GetDlgItem(IDC_CH_FACE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FACE));
	GetDlgItem(IDC_CH_MOBILEKEY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOBILEKEY));

	GetDlgItem(IDC_CH_IRIS)->SetWindowText(_T("Iris"));
	GetDlgItem(IDC_CH_IRIS)->ShowWindow(SW_HIDE);

	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString("OR");
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->AddString("AND");
	((CComboBox *)GetDlgItem(IDC_CB_ANDOR))->SetCurSel(0);
}

BOOL CACTimezoneDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	// TODO: Add extra initialization here
	
	
	m_SliderCtrl.SetTick(TRUE, RGB(0,128,255)); // Red
	//m_SliderCtrl.SetTick(TRUE, RGB(255,0,128)); // Red
	m_SliderCtrl.SetPos(&m_Timezone[0]);
	m_SliderCtrl.m_otherinfo.pCount = NULL;
	m_SliderCtrl.m_MaxSlider = m_MaxSlider;
	
	m_cbCode.LimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	
	DWORD	dwLen, dwError;
	char	d_Code[SIZE_CODE4+1]={0,};

	dwError = theApp.udb.dbFetchRead("cTimezone", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
				m_cbCode.AddString(d_Code);
		}
	}
	theApp.udb.dbFetchEnd();

	/*
	m_frmTimezone.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(SS_CENTER);
	*/

	SetColorButton();		// insert by kkk

	UpdateData(FALSE);
	OnSelchangeCbTimezone();
//	OnSelchangeCbAccesstype();	//Insert by Hwang
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CACTimezoneDlg::OnSelectSlider(WPARAM wParam, LPARAM nIndex)
{
	m_SliderCtrl.Init();	//초기화
	memset(m_Timezone, 0, sizeof m_Timezone);
	m_SliderCtrl.SetPos(&m_Timezone[0]);
	m_SliderCtrl.Invalidate(TRUE);
}

void CACTimezoneDlg::OnChangeSlider(WPARAM isMoving, LPARAM isTickdown)
{
	UpdateData(TRUE);
	
	BYTE sttime[3], edtime[3];
	CString sztime;
	int i=0;
	
	if(isMoving == 1)
	{
		if(isTickdown == 1)
		{
			GetTime(m_SliderCtrl.m_slider[m_SliderCtrl.m_select].ptLeftPos.x, sttime);
			GetTime(m_SliderCtrl.m_slider[m_SliderCtrl.m_select].ptRightPos.x, edtime);
			sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1], edtime[0], edtime[1]);
			GetDlgItem(IDC_ST_TZONE1+m_SliderCtrl.m_select)->SetWindowText(sztime);
			//GetDlgItem(IDC_STATIC1+m_SliderCtrl.m_select)->SetWindowText(sztime);
		}
		else
		{
			/*
			GetTime(m_slider2.m_slider[m_slider2.m_select].ptLeftPos.x, sttime);
			GetTime(m_slider2.m_slider[m_slider2.m_select].ptRightPos.x, edtime);
			sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1],edtime[0],edtime[1]);
			GetDlgItem(IDC_STATIC4+m_slider2.m_select)->SetWindowText(sztime);
			*/
		}
		//ResetTime();
		return;
	}
	
	for(i=0; i<m_MaxSlider; i++)
	{
		if(isTickdown == 1)
		{
			if(i < m_SliderCtrl.m_count)
			{
				GetTime(m_SliderCtrl.m_slider[i].ptLeftPos.x, sttime);
				GetTime(m_SliderCtrl.m_slider[i].ptRightPos.x, edtime);
				//sztime.Format("%02d:%02d ~ %02d:%02d",sttime[0],sttime[1],edtime[0],edtime[1]);
				//GetDlgItem(IDC_STATIC1+i)->SetWindowText(sztime);

				// Lock 스케줄 테이블 
				m_Timezone[(i*5)+0] = 0x01;
				m_Timezone[(i*5)+1] = sttime[0];
				m_Timezone[(i*5)+2] = sttime[1];
				m_Timezone[(i*5)+3] = edtime[0];
				m_Timezone[(i*5)+4] = edtime[1];
			}
			else
			{
				//sztime = "00:00 ~ 00:00";
				//GetDlgItem(IDC_STATIC1+i)->SetWindowText(sztime);
				memset(&m_Timezone[(i*5)], 0, 5);
			}
		}
		else
		{

		}
	}

	ResetTime();
}

void CACTimezoneDlg::GetTime(int Pos, BYTE *Time)
{
	int TotalMinute = 0;
	int Unit = 5; // 5분단위

	CRect	rc;
	m_SliderCtrl.GetClientRect(&rc);
	int SliderWidth = rc.Width();

	if(Pos < 0) Pos = 0;
	TotalMinute = min((Pos*1440) / SliderWidth, 1440);
	if(TotalMinute >= 1437) TotalMinute = 1440;

	Time[0] = (BYTE)(TotalMinute/60); // Hour
	int Minute = (BYTE)(TotalMinute-(Time[0]*60));
	float fMinute = ((float)Minute) / Unit;
	Minute = (int)(fMinute+0.5) * Unit;
	if(Minute == 60) 
	{
		if(Time[0] != 23) Time[0]++;
		Minute = 0;
	}
	Time[1] = (BYTE)Minute; // 분
}

void CACTimezoneDlg::ResetTime(void)
{
	int stime, sminute, etime, eminute;
	CString szTime;
	for(int i = 0; i < m_MaxSlider; i ++)
	{
		stime = m_Timezone[(i*5)+1];
		sminute = m_Timezone[(i*5)+2];
		etime = m_Timezone[(i*5)+3];
		eminute = m_Timezone[(i*5)+4];
		szTime.Format("%02d:%02d ~ %02d:%02d",stime,sminute,etime,eminute);
		GetDlgItem(IDC_ST_TZONE1+i)->SetWindowText(szTime);
	}

	UpdateData(FALSE);
}

void CACTimezoneDlg::OnOK() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	int stime, sminute, etime, eminute;
	DWORD dwLen;
	char d_Timezone[SIZE_DATEONLY+1]={0,};
	char d_Code[SIZE_CODE4+1]={0,};
	char d_Name[SIZE_NAME+1]={0,};
	long d_Flag = 1;


	if(!CheckAuthTypeCount())
	{
		return ;
	}
	
	long d_AuthValue = -1;
	BYTE byData;

	char d_Remark[SIZE_REMARK+1]={0,};
	
	if (!CheckCodeAndName(GetDlgItem(IDC_CB_TIMEZONE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;
	
	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));

	char szQuery[1024];
	sprintf(szQuery, "where C_Code = '%s'", m_strCode.GetBuffer(0));
	BYTE retVal = theApp.udb.dbRecordRead("cTimezone", 1, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);


	AUTH_PROPERTY auth_property;
	memset(&auth_property, 0x00, sizeof(auth_property));
	auth_property.card = m_IsCard;
	auth_property.face = m_IsFace;
	auth_property.finger = m_IsFp;
	auth_property.fpcard = m_IsFpCard;
	auth_property.mobilekey = m_IsMobileKey;
	auth_property.operation = m_andor;
	auth_property.password = m_IsPw;

	memcpy(&byData, &auth_property, sizeof(AUTH_PROPERTY));
	d_AuthValue = byData;

	for(int i = 0; i < 12; i ++)
	{
		if(((CButton*)GetDlgItem(IDC_CK_ZONE1+i))->GetCheck() == TRUE)
		{

			sprintf(&d_Remark[i*3], "%03d", d_AuthValue);
		}
		else
		{

			sprintf(&d_Remark[i*3], "000");
		}
	}

	if(RSP_OK == retVal)
	{
		// Update
		retVal = theApp.udb.dbRecordUpdate("cTimezone", 4, szQuery,
						"C_Name", COL_CHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"L_AuthValue", COL_LONG, &d_AuthValue, sizeof(LONG),
						"C_Remark", COL_CHAR, d_Remark, strlen(d_Remark));

	}
	else
	{
		// Insert
		retVal = theApp.udb.dbRecordWrite("cTimezone", 5,
						"C_Code", COL_CHAR, d_Code, strlen(d_Code),
						"C_Name", COL_VCHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"L_AuthValue", COL_LONG, &d_AuthValue, sizeof(LONG),
						"C_Remark", COL_VCHAR, d_Remark, strlen(d_Remark));
	}

	if(retVal == RSP_OK)
	{
		CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);
		pView->m_tabCtrl.m_tab1->InitializeData();

		retVal = theApp.udb.dbRecordDelete("iTimezone", szQuery);

		for(int i = 0; i < m_MaxSlider; i ++)
		{
			stime = m_Timezone[(i*5)+1];
			sminute = m_Timezone[(i*5)+2];
			etime = m_Timezone[(i*5)+3];
			eminute = m_Timezone[(i*5)+4];

			if(m_Timezone[i*5] == 0x01)
			{
				sprintf(d_Timezone, "%02d%02d%02d%02d",stime,sminute,etime,eminute);

				BYTE retVal = theApp.udb.dbRecordWrite("iTimezone", 2,
								"C_Code", COL_CHAR, d_Code, strlen(d_Code),
								"C_TimeZone", COL_CHAR, d_Timezone, strlen(d_Timezone));

				if(retVal == RSP_OK)
				{

				}
			}
		}
		BroadcastClientModify(JOB_CLASS_ACCESS, JOB_PROC_MODIFY, d_Code, 0, 0);
	}
	
	CDialog::OnOK();
}

void CACTimezoneDlg::OnSelchangeCbTimezone() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	DWORD dwLen, dwError;
	char d_Name[SIZE_NAME+1]={0,};
	long d_AuthValue = -1;
	char d_Remark[SIZE_REMARK+1]={0,};
	char d_Timezone[SIZE_DATEONLY+1]={0,};
	char szCode[SIZE_CODE4+1] = {0,};

	char szQuery[1025];
	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);
	sprintf(szQuery, "where C_Code = '%s'", szCode);
	dwError = theApp.udb.dbRecordRead("cTimezone", 3, szQuery,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"L_AuthValue", COL_LONG, &d_AuthValue, sizeof(LONG), &dwLen,
		"C_Remark", COL_VCHAR, d_Remark, sizeof d_Remark, &dwLen);

	if(RSP_OK == dwError)
	{
		m_strCodeName = d_Name;
		m_strCode = szCode;

		AUTH_PROPERTY auth_property;
		memset(&auth_property, 0x00, sizeof(AUTH_PROPERTY));
		
	//	GetPropertyFromTimeZoneAuthValue(d_AuthValue, &auth_property);
		memcpy(&auth_property, &d_AuthValue, sizeof(AUTH_PROPERTY));
		DisplayAuthProperty(auth_property);		
		for(int i = 0; i < 12; i ++)
		{
			CString strCheckArrary, strCheck;
			strCheckArrary = d_Remark;
			if(strCheckArrary.GetLength() > 0)
			{
				strCheck = strCheckArrary.Mid(i*3, 3);
				long AuthType = atoi(strCheck);
				if(AuthType > 0) ((CButton*)(GetDlgItem(IDC_CK_ZONE1+i)))->SetCheck(TRUE);
			}
		}
		UpdateData(FALSE);
	}

	dwError = theApp.udb.dbFetchRead("iTimezone", 1, szQuery,
		"C_Timezone", COL_CHAR, d_Timezone, sizeof d_Timezone, &dwLen);

	if(RSP_OK == dwError)
	{
		int i = 0;
		char szTemp[3]={0,};
		memset(m_Timezone, 0, sizeof m_Timezone);

		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			memset(szTemp, 0, sizeof szTemp);
			m_Timezone[i*5] = 1;
			memcpy(szTemp, d_Timezone, 2);
			m_Timezone[i*5+1] = atoi(szTemp);
			memcpy(szTemp, &d_Timezone[2], 2);
			m_Timezone[i*5+2] = atoi(szTemp);
			memcpy(szTemp, &d_Timezone[4], 2);
			m_Timezone[i*5+3] = atoi(szTemp);
			memcpy(szTemp, &d_Timezone[6], 2);
			m_Timezone[i*5+4] = atoi(szTemp);
			i++;
		}
	}
	theApp.udb.dbFetchEnd();

	m_SliderCtrl.SetPos(&m_Timezone[0]);
	m_SliderCtrl.Invalidate(TRUE);

}

void CACTimezoneDlg::OnEditchangeCbTimezone() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_strCode.GetLength() == SIZE_CODE4)
	{
		if(m_cbCode.FindString(-1, m_strCode.GetBuffer(0)) >= 0)
		{
			m_strCode = _T("");
			UpdateData(FALSE);
		}
	}
}

void CACTimezoneDlg::OnChangeEdName() 
{
	// TODO: If this is a RICHEDIT control, the control will not
	// send this notification unless you override the CDialog::OnInitDialog()
	// function and call CRichEditCtrl().SetEventMask()
	// with the ENM_CHANGE flag ORed into the mask.
	
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
}

void CACTimezoneDlg::OnBtInitialize() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	ResetTime();	
	memset(m_Timezone, 0, sizeof m_Timezone);
	m_SliderCtrl.SetPos(&m_Timezone[0]);
	m_SliderCtrl.Invalidate(TRUE);
	for(int i = 0; i < 12; i ++)
	{
		((CButton*)GetDlgItem(IDC_CK_ZONE1+i))->SetCheck(FALSE);
	}


	m_IsFp = 0;
	m_IsFpCard = 0;
	m_IsPw = 0;
	m_IsCard = 0;
	m_IsFace = 0;
	m_IsIris = 0;
	m_IsMobileKey = 0;
	m_andor = 0;
	UpdateData(FALSE);
}


void CACTimezoneDlg::SetColorButton()
{
	VERIFY(m_btnInit.Attach(IDC_BT_INITIALIZE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnOk.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCancel.Attach(IDCANCEL, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CACTimezoneDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// void CACTimezoneDlg::OnSelchangeCbAccesstype() 
// {
// 	// TODO: Add your control notification handler code here
// 	UpdateData(TRUE);
// 
// 	int nAuthType = m_cbAuthType.GetCurSel();
// 	if(nAuthType == 0)
// 	{
// 		for(int i = 0; i < 12; i ++)
// 		{
// 			GetDlgItem(IDC_CK_ZONE1+i)->EnableWindow(FALSE);
// 		}
// 	}
// 	else
// 	{
// 		for(int i = 0; i < 12; i ++)
// 		{
// 			GetDlgItem(IDC_CK_ZONE1+i)->EnableWindow(TRUE);
// 		}
// 	}
// }

void CACTimezoneDlg::DisplayAuthProperty(AUTH_PROPERTY auth_property)
{
	m_nAuthTypeSelectCount = 0;
	m_IsFp = auth_property.finger;				if(m_IsFp) m_nAuthTypeSelectCount++;
	m_IsFpCard = auth_property.fpcard;			if(m_IsFpCard) m_nAuthTypeSelectCount++;
	m_IsPw = auth_property.password;			if(m_IsPw) m_nAuthTypeSelectCount++;
	m_IsCard = auth_property.card;				if(m_IsCard) m_nAuthTypeSelectCount++;
	m_andor = auth_property.operation;			
	m_IsFace = auth_property.face;				if(m_IsFace) m_nAuthTypeSelectCount++;
	m_IsMobileKey = auth_property.mobilekey;	if(m_IsMobileKey) m_nAuthTypeSelectCount++;

	if(m_nAuthTypeSelectCount == 1 && m_IsFpCard == 1)
	{
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);
	}
}

void CACTimezoneDlg::OnChFp() 
{
	// TODO: Add your control notification handler code here	
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FP))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		CheckAuthTypeCount();
	}
	else
	{
		m_nAuthTypeSelectCount--;
	}
	UpdateData(FALSE);
}

void CACTimezoneDlg::OnChFpcard() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FPCARD))->GetCheck() )
	{
		
		m_IsFp = FALSE;
		m_IsCard = FALSE;
		m_IsPw = FALSE;
		m_IsFace =  FALSE;
		m_IsMobileKey = FALSE;
		m_IsFpCard = TRUE;
				
		m_andor = 0;
		m_nAuthTypeSelectCount = 1;
		
		GetDlgItem(IDC_CH_FP)->EnableWindow(FALSE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(FALSE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(FALSE);		
	}
	else
	{
		m_nAuthTypeSelectCount--;
		GetDlgItem(IDC_CH_FP)->EnableWindow(TRUE);		
		GetDlgItem(IDC_CH_PW)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_CARD)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_FACE)->EnableWindow(TRUE);
		GetDlgItem(IDC_CH_MOBILEKEY)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_ANDOR)->EnableWindow(TRUE);	
	}
	UpdateData(FALSE);
}

void CACTimezoneDlg::OnChPw() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_PW))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		CheckAuthTypeCount();
	}
	else
	{
		m_nAuthTypeSelectCount--;
	}
	UpdateData(FALSE);
}

void CACTimezoneDlg::OnChCard() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_CARD))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		CheckAuthTypeCount();
	}
	else
	{
		m_nAuthTypeSelectCount--;
	}
	UpdateData(FALSE);
}

void CACTimezoneDlg::OnChFace() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_FACE))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		CheckAuthTypeCount();
	}
	else
	{
		m_nAuthTypeSelectCount--;
	}
	UpdateData(FALSE);
}

void CACTimezoneDlg::OnChMobilekey() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if( ((CButton *)GetDlgItem(IDC_CH_MOBILEKEY))->GetCheck() )
	{
		m_nAuthTypeSelectCount++;
		CheckAuthTypeCount();
	}
	else
	{
		m_nAuthTypeSelectCount--;
	}
	UpdateData(FALSE);
}

BOOL CACTimezoneDlg::CheckAuthTypeCount()
{
	if(m_nAuthTypeSelectCount >= 3 && m_IsPw == 1 && m_andor == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_AUTHTYPE_OR_PASSWORD));
		return FALSE;
	}
	else if(m_nAuthTypeSelectCount >= 4)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_AUTHTYPE_SELECT_THREE));
		return FALSE;
	}
	return TRUE;
}

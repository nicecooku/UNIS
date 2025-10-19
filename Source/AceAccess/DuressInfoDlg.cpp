// DuressInfoDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DuressInfoDlg.h"

#include "InfoEmployeDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDuressInfoDlg dialog


CDuressInfoDlg::CDuressInfoDlg(long nUID, CWnd* pParent /*=NULL*/)
	: CDialog(CDuressInfoDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDuressInfoDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT

	m_nUid = nUID;
	m_pDuressfinger = NULL;
	m_pCurFIR = NULL;
	memset(&m_duressfinger, 0x00, sizeof(m_duressfinger));
}


void CDuressInfoDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDuressInfoDlg)
	DDX_Control(pDX, IDC_CH_FP10, m_imgFp[9]);
	DDX_Control(pDX, IDC_CH_FP9, m_imgFp[8]);
	DDX_Control(pDX, IDC_CH_FP8, m_imgFp[7]);
	DDX_Control(pDX, IDC_CH_FP7, m_imgFp[6]);
	DDX_Control(pDX, IDC_CH_FP6, m_imgFp[5]);
	DDX_Control(pDX, IDC_CH_FP5, m_imgFp[4]);
	DDX_Control(pDX, IDC_CH_FP4, m_imgFp[3]);
	DDX_Control(pDX, IDC_CH_FP3, m_imgFp[2]);
	DDX_Control(pDX, IDC_CH_FP2, m_imgFp[1]);
	DDX_Control(pDX, IDC_CH_FP1, m_imgFp[0]);

	DDX_Control(pDX, IDC_IMG_BACKGROUND, m_imgBackground);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CDuressInfoDlg, CDialog)
	//{{AFX_MSG_MAP(CDuressInfoDlg)
	ON_WM_LBUTTONDOWN()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDuressInfoDlg message handlers

BOOL CDuressInfoDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));

	if(m_pDuressfinger)	memcpy(m_duressfinger, m_pDuressfinger, sizeof(m_duressfinger));

	//다이얼로그 사이즈 고정
	CRect dlgRect;
	GetWindowRect(&dlgRect);
	ScreenToClient(&dlgRect);
	MoveWindow(dlgRect.left, dlgRect.top, 332, 265);

	//이미지 사이즈 고정
	CRect screenRect;
	GetDlgItem(IDC_IMG_BACKGROUND)->MoveWindow(5, 15, 311, 202);
	CInfoEmployeDlg *pParent = (CInfoEmployeDlg *)GetParent();
	if(pParent != NULL)
	{
		this->CenterWindow(pParent);
	}

	RefreshControls();
	GetFingerInfo();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALS%E
}

void CDuressInfoDlg::GetFingerInfo()
{
	if(m_pCurFIR->TextFIR)
	{
		// 지문 카운트 가져오기	
		UCBioAPI_RETURN ret = 0;
		UCBioAPI_INPUT_FIR inFIR;
		inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
		inFIR.InputFIR.TextFIR = m_pCurFIR;

		//UCBioAPI_EXPORT_DATA_PTR	m_pExportData;
		//m_pExportData = new UCBioAPI_EXPORT_DATA;
		UCBioAPI_EXPORT_DATA ExportData; memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
		//UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, m_pExportData, sc.TemplateFormat);

		if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
			ret = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
		else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
			ret = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
		else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
			ret = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
		else // 기본 UNION Type
			ret = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400); 

	
		for(int i = 0; i < ExportData.FingerNum; i++)
		{
			if(ExportData.FingerInfo[i].FingerID > 0)
			{
				m_imgFp[ExportData.FingerInfo[i].FingerID - 1].ShowWindow(SW_SHOW);				
				
				if(m_duressfinger[ExportData.FingerInfo[i].FingerID -1 ] == 1)					
				{
					m_imgFp[ExportData.FingerInfo[i].FingerID - 1].SetCheck(TRUE);
				}
			}
		}		
		UCBioAPI_FreeExportData(&ExportData);
	}
}
/*
void CDuressInfoDlg::GetFingerInfo()
{
	CString strQ;	

	strQ.Format(" where L_UID = %d", m_nUid);
	BYTE retVal = theApp.udb.dbRecordRead("iUserFinger", 2, strQ,
		"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof(d_iswidechar), &l_iswidechar,
		"B_TextFIR", COL_LVBINARY, d_textfir, sizeof(d_textfir), &l_textfir);
	
	if(retVal == RSP_OK)
	{

		BYTE d_duressFinger[10];
		long l_duressFinger;
		strQ.Format(" where L_ID = %d", m_nUid);
		retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
			"B_DuressFinger", COL_LVBINARY, d_duressFinger, sizeof(d_duressFinger), &l_duressFinger);

		if(retVal != RSP_OK)
		{
			AfxMessageBox("[R:tUser] Fail to get DuressFinger Info!");
			return ;
		}

		// 지문 카운트 가져오기	
		UCBioAPI_FIR_TEXTENCODE	tFIR;
		tFIR.IsWideChar = d_iswidechar;
		tFIR.TextFIR = (char*)d_textfir;
		UCBioAPI_INPUT_FIR inFIR;
		inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
		inFIR.InputFIR.TextFIR = &tFIR;
		UCBioAPI_EXPORT_DATA_PTR	m_pExportData;
		m_pExportData = new UCBioAPI_EXPORT_DATA;
		memset(m_pExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
		UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, m_pExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
	
		for(int i = 0; i < m_pExportData->FingerNum; i++)
		{
			if(m_pExportData->FingerInfo[i].FingerID > 0)
			{
				m_imgFp[m_pExportData->FingerInfo[i].FingerID - 1].ShowWindow(SW_SHOW);				
				
				if( d_duressFinger[ m_pExportData->FingerInfo[i].FingerID -1 ] == 1)					
				{
					m_imgFp[m_pExportData->FingerInfo[i].FingerID - 1].SetCheck(TRUE);
				}
			}
		}		

		delete m_pExportData;		
	}
	else
	{
		AfxMessageBox("[R:iUserFinger] Fail to get iUserFinger Info!"); 
	}
}
*/
void CDuressInfoDlg::RefreshControls()
{
	CRect rectScreen;
	m_imgBackground.GetWindowRect(&rectScreen);
	ScreenToClient(&rectScreen);
	
	
	int nIcon_X = 19;
	int nIcon_Y = 19;
	int imgCenter_X = rectScreen.Width() / 2 - 3;	//- 값은 정중앙이 정확이 맞지 않아서
	int imgCenter_Y = rectScreen.Height() / 2;
	int nFP1_6_Width = 20;		int nFP1_6_Height = 20;
	int nFP2_7_Width = 50;		int nFP2_7_Height = 60;
	int nFP3_8_Width = 80;		int nFP3_8_Height = 75;
	int nFP4_9_Width = 110;		int nFP4_9_Height = 65;
	int nFP5_10_Width = 133;	int nFP5_10_Height = 50;
	m_imgFp[0].SetSkin(IDB_DURESS_01_UNCHECK, IDB_DURESS_01_CHECK, IDB_DURESS_01_UNCHECK, IDB_DURESS_01_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[0].MoveWindow(imgCenter_X + nFP1_6_Width, imgCenter_Y - nFP1_6_Height, nIcon_X, nIcon_Y);
	m_imgFp[0].ShowWindow(SW_HIDE);
	m_imgFp[1].SetSkin(IDB_DURESS_02_UNCHECK, IDB_DURESS_02_CHECK, IDB_DURESS_02_UNCHECK, IDB_DURESS_02_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[1].MoveWindow(imgCenter_X + nFP2_7_Width, imgCenter_Y - nFP2_7_Height, nIcon_X, nIcon_Y);
	m_imgFp[1].ShowWindow(SW_HIDE);
	m_imgFp[2].SetSkin(IDB_DURESS_03_UNCHECK, IDB_DURESS_03_CHECK, IDB_DURESS_03_UNCHECK, IDB_DURESS_03_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[2].MoveWindow(imgCenter_X + nFP3_8_Width, imgCenter_Y - nFP3_8_Height, nIcon_X, nIcon_Y);
	m_imgFp[2].ShowWindow(SW_HIDE);
	m_imgFp[3].SetSkin(IDB_DURESS_04_UNCHECK, IDB_DURESS_04_CHECK, IDB_DURESS_04_UNCHECK, IDB_DURESS_04_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[3].MoveWindow(imgCenter_X + nFP4_9_Width, imgCenter_Y - nFP4_9_Height, nIcon_X, nIcon_Y);
	m_imgFp[3].ShowWindow(SW_HIDE);
	m_imgFp[4].SetSkin(IDB_DURESS_05_UNCHECK, IDB_DURESS_05_CHECK, IDB_DURESS_05_UNCHECK, IDB_DURESS_05_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[4].MoveWindow(imgCenter_X + nFP5_10_Width, imgCenter_Y - nFP5_10_Height, nIcon_X, nIcon_Y);
	m_imgFp[4].ShowWindow(SW_HIDE);
	m_imgFp[5].SetSkin(IDB_DURESS_06_UNCHECK, IDB_DURESS_06_CHECK, IDB_DURESS_06_UNCHECK, IDB_DURESS_06_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[5].MoveWindow(imgCenter_X - nFP1_6_Height, imgCenter_Y - nFP1_6_Height, nIcon_X, nIcon_Y);
	m_imgFp[5].ShowWindow(SW_HIDE);
	m_imgFp[6].SetSkin(IDB_DURESS_07_UNCHECK, IDB_DURESS_07_CHECK, IDB_DURESS_07_UNCHECK, IDB_DURESS_07_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[6].MoveWindow(imgCenter_X - nFP2_7_Width, imgCenter_Y - nFP2_7_Height, nIcon_X, nIcon_Y);
	m_imgFp[6].ShowWindow(SW_HIDE);
	m_imgFp[7].SetSkin(IDB_DURESS_08_UNCHECK, IDB_DURESS_08_CHECK, IDB_DURESS_08_UNCHECK, IDB_DURESS_08_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[7].MoveWindow(imgCenter_X - nFP3_8_Width, imgCenter_Y - nFP3_8_Height, nIcon_X, nIcon_Y);
	m_imgFp[7].ShowWindow(SW_HIDE);
	m_imgFp[8].SetSkin(IDB_DURESS_09_UNCHECK, IDB_DURESS_09_CHECK, IDB_DURESS_09_UNCHECK, IDB_DURESS_09_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[8].MoveWindow(imgCenter_X - nFP4_9_Width, imgCenter_Y - nFP4_9_Height, nIcon_X, nIcon_Y);
	m_imgFp[8].ShowWindow(SW_HIDE);
	m_imgFp[9].SetSkin(IDB_DURESS_10_UNCHECK, IDB_DURESS_10_CHECK, IDB_DURESS_10_UNCHECK, IDB_DURESS_10_UNCHECK, NULL, NULL, 0, 0, 0);
	m_imgFp[9].MoveWindow(imgCenter_X - nFP5_10_Width, imgCenter_Y - nFP5_10_Height, nIcon_X, nIcon_Y);
	m_imgFp[9].ShowWindow(SW_HIDE);


	CRect btnRect;
	GetDlgItem(IDOK)->GetWindowRect(&btnRect);
	GetDlgItem(IDCANCEL)->MoveWindow(rectScreen.right - btnRect.Width(), rectScreen.bottom + 10, btnRect.Width(), 22);
	GetDlgItem(IDOK)->MoveWindow(rectScreen.right - btnRect.Width()*2 - 5 , rectScreen.bottom + 10, btnRect.Width(), 22);


//	GetDlgItem(IDC_BTN_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
//	GetDlgItem(IDC_BTN_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE)) ;
}

BOOL CDuressInfoDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}

void CDuressInfoDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default

	PostMessage(WM_NCLBUTTONDOWN, HTCAPTION, MAKELPARAM(point.x,point.y));

	CDialog::OnLButtonDown(nFlags, point);
}

/*
void CDuressInfoDlg::OnBtnClose() 
{
	// TODO: Add your control notification handler code here
	
	CDialog::OnOK();
}
*/

void CDuressInfoDlg::OnOK()
{
	for(int i = 0; i < 10; i++)
	{
		if(m_imgFp[i].IsWindowVisible())
		{
			if(m_imgFp[i].GetCheck())
			{
				m_duressfinger[i] = 1;	
			}
			else
			{
				m_duressfinger[i] = 0;
			}
		}
		else
		{
			m_duressfinger[i] = 0;
		}
	}

	l_duressfinger = 10;	//hwang: 20150625
	if(m_pDuressfinger) memcpy(m_pDuressfinger, m_duressfinger, sizeof(m_duressfinger));

	/*
	CString strQ;
	strQ.Format("where L_ID = %d", m_nUid);

	l_duressfinger = sizeof(m_duressfinger);
	BYTE retVal = theApp.udb.dbRecordUpdate("tUser", 1, strQ,
			"B_DuressFinger", COL_LVBINARY, m_duressfinger, l_duressfinger);

	if(retVal != RSP_OK)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_SETTING));
	}	
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_SETTING));
	}
	*/
	CDialog::OnOK();
}


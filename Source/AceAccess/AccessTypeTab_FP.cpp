// AccessTypeTab_FP.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "AccessTypeTab_FP.h"

#include "InfoEmployeDlg.h"
#include "DuressInfoDlg.h"
#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_FP dialog

extern UCBioAPI_INIT_INFO_0	g_InitInfo0;

CAccessTypeTab_FP::CAccessTypeTab_FP(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTypeTab_FP::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTypeTab_FP)
	m_registLevel = _T("");
	m_identify = FALSE;
	m_nVerifyLevel = -1;
	//}}AFX_DATA_INIT

	m_ChangedFinger = FALSE;
}


void CAccessTypeTab_FP::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTypeTab_FP)
	DDX_CBString(pDX, IDC_CB_REGISTLEVEL, m_registLevel);
	DDX_Check(pDX, IDC_CH_IDENTIFY, m_identify);
	DDX_CBIndex(pDX, IDC_CB_VERIFYLEVEL, m_nVerifyLevel);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTypeTab_FP, CDialog)
	//{{AFX_MSG_MAP(CAccessTypeTab_FP)
	ON_CBN_SELCHANGE(IDC_CB_REGISTLEVEL, OnSelchangeCbRegistlevel)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_FPINPUT, OnBtFpinput)
	ON_BN_CLICKED(IDC_BT_FPDELETE, OnBtFpdelete)
	ON_BN_CLICKED(IDC_BTN_DURESS, OnBtnDuress)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_CH_IDENTIFY, OnChIdentify)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_FP message handlers

BOOL CAccessTypeTab_FP::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	pDlg = (CInfoEmployeDlg *)GetParent()->GetParent();
	((CInfoEmployeDlg *)pDlg)->pTabDlg[0] = this;

	// 입력 지문 처리 변수
	m_curFIR.TextFIR = NULL;
	m_curFIR.IsWideChar = 0;


	RefreshControls();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTypeTab_FP::RefreshControls()
{
	GetDlgItem(IDC_CH_IDENTIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0));
	GetDlgItem(IDC_BT_FPINPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ENROLL));
	GetDlgItem(IDC_BT_FPDELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DELETE));
	GetDlgItem(IDC_BTN_DURESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));
	GetDlgItem(IDC_ST_REGISTLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGISTLEVEL));
	GetDlgItem(IDC_ST_VERIFYLEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHLEVEL));

	// Verify Level 1-9
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL0);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL1);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL2);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL3);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL4);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL5);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL6);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL7);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL8);
	((CComboBox*)GetDlgItem(IDC_CB_VERIFYLEVEL))->AddString(DEF_MARK_LEVEL9);
	
	// Register Level 1-9
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL1);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL2);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL3);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL4);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL5);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL6);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL7);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL8);
	((CComboBox*)GetDlgItem(IDC_CB_REGISTLEVEL))->AddString(DEF_MARK_LEVEL9);


	m_registLevel.Format("%d", g_InitInfo0.SecurityLevelForEnroll);
	m_nVerifyLevel = 5;
	
	m_identify = TRUE;

	UpdateData(FALSE);
}

void CAccessTypeTab_FP::OnSelchangeCbRegistlevel() 
{
	// TODO: Add your control notification handler code here
	
	UpdateData(TRUE);

	g_InitInfo0.SecurityLevelForEnroll = atoi(m_registLevel);
	UCBioAPI_RETURN err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
	if(err != UCBioAPIERROR_NONE)
	{
		BSPErrorMsg(_T("Failed to set init information!"), err);
	}
}

void CAccessTypeTab_FP::OnDestroy() 
{
	CDialog::OnDestroy();

	// TODO: Add your message handler code here
	//지문 정보 삭제
	SAFE_DELETE(m_curFIR.TextFIR);
}

void CAccessTypeTab_FP::OnBtFpinput() 
{
	// TODO: Add your control notification handler code here
	
	UpdateData(TRUE);

	sc.EnrollUserID = atol(m_id);

	UCBioAPI_FIR_HANDLE hNewFIR;

	UCBioAPI_INPUT_FIR *pInFIR = NULL, inFIR;
	if(m_curFIR.TextFIR != NULL)
	{
		inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
		inFIR.InputFIR.TextFIR = &m_curFIR;
		pInFIR = &inFIR;
	}

	UCBioAPI_RETURN err;
	
	if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
	{
		if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
		{
			sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
		}
		else
		{
			BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
			//return; // 등록기 없어도 지문 등록 상태 확인하도록 SDK 수정됨. 2011.08.10 이재우
		}
	}
	
	err = UCBioAPI_Enroll(sc.hUCBioAPI, pInFIR, &hNewFIR, NULL, UCBioAPI_USE_DEFAULT_TIMEOUT, NULL, NULL);
	
	if (err == UCBioAPIERROR_NONE) // Normal Fp Input
	{
		UCBioAPI_FIR_TEXTENCODE	tempFIR;
		UCBioAPI_GetTextFIRFromHandle(hNewFIR, &tempFIR, UCBioAPI_FALSE);
		
		// 데이타 카피해둠(NULL포함)
		m_curFIR.IsWideChar = tempFIR.IsWideChar;
		UINT nStringLength = strlen(tempFIR.TextFIR) + 1; // NULL포함
		SAFE_DELETE(m_curFIR.TextFIR);
		m_curFIR.TextFIR = (UCBioAPI_CHAR_PTR)new BYTE[nStringLength];
		memcpy(m_curFIR.TextFIR, tempFIR.TextFIR, nStringLength);
		
		// 관련 자료 삭제
		UCBioAPI_FreeTextFIR(&tempFIR);
		UCBioAPI_FreeFIRHandle(hNewFIR);
		
		m_ChangedFinger = TRUE;
		
	}
	else if(err == UCBioAPIERROR_USER_CANCEL) // 사용자 Cancel
	{
		// 기냥 통과
	}
	else // Error
	{
		BSPErrorMsg(_T("Failed to get enroll data!"), err);
	}
	
	return;
}

void CAccessTypeTab_FP::OnBtFpdelete() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	m_ChangedFinger = TRUE;
	SAFE_DELETE(m_curFIR.TextFIR);	
}

void CAccessTypeTab_FP::OnBtnDuress() 
{
	// TODO: Add your control notification handler code here
	
 	CDuressInfoDlg dlg(atol(m_id));
 	dlg.m_pDuressfinger = ((CInfoEmployeDlg *)pDlg)->d_duressfinger;
	dlg.l_duressfinger = ((CInfoEmployeDlg *)pDlg)->l_duressfinger;
 	dlg.m_pCurFIR = &m_curFIR;
 	dlg.DoModal();	
}

void CAccessTypeTab_FP::RefreshData(long id)
{
	m_id.Format("%d", id);
	
	// [iUserFinger] 에서 지문 정보 얻기
	CString str;
	str.Format("where L_UId = %d", id);
	BYTE retVal = theApp.udb.dbRecordRead("iUserFinger", 2, str,
		"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
		"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
	if(retVal == RSP_NODATA)
	{
		l_textfir = 0;
	}
	else if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:iUserFinger] Fail to Refresh Employe");	
	}	
}

void CAccessTypeTab_FP::SetDataToView()
{
	UpdateData(TRUE);
	// 지문 데이타 처리
	m_curFIR.IsWideChar = d_iswidechar;
	SAFE_DELETE(m_curFIR.TextFIR);
	
	if(l_textfir > 0)
	{
		m_curFIR.TextFIR = (UCBioAPI_CHAR_PTR)new BYTE[l_textfir+1]; // NULL Terminat
		memcpy(m_curFIR.TextFIR, d_textfir, l_textfir);
		m_curFIR.TextFIR[l_textfir] = 0x00; //Null Terminate
	}
	UpdateData(FALSE);
}

void CAccessTypeTab_FP::GetDataFromView()
{
	UpdateData(TRUE);
	// 지문 데이타 얻기
	d_iswidechar = m_curFIR.IsWideChar; l_iswidechar = 4;
	if(m_curFIR.TextFIR != NULL) // 지문 정보 있음
	{
		l_textfir = strlen(m_curFIR.TextFIR);
		if(l_textfir > SIZE_FINGER)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVER_FPDATASIZE));
			memset(d_textfir, 0, sizeof(d_textfir));
			l_textfir = 0;
		}
		else
		{
			memcpy(d_textfir, m_curFIR.TextFIR, l_textfir);
		}
	}
	else
	{
		l_textfir = 0;
	}

	((CInfoEmployeDlg *)pDlg)->d_verifylevel = m_nVerifyLevel;
	((CInfoEmployeDlg *)pDlg)->l_verifylevel = 4;
}

HBRUSH CAccessTypeTab_FP::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CAccessTypeTab_FP::CheckFillFingerPrint()
{
	// 지문 등록 갯수 안채움 ==> 통과
	if(sc.fillFingerEmploye == 0) return true;

	// 인증 수단 지문 관련없음 ==> 통과
	if( ((CInfoEmployeDlg *)pDlg)->m_IsFp == 0 )
	{
		return true;
	}

	bool bResult = true;
	if(m_curFIR.TextFIR == NULL) // 지문 입력 없음 ==> 무조건 FALSE
	{
		bResult = false;
	}
	else // 지문 입력 있음 ==> 갯수 체크
	{
		// 지문 입력 갯수 체크함
		UCBioAPI_INPUT_FIR InputFIR;
		UCBioAPI_EXPORT_DATA ExportData;
		
		InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
		InputFIR.InputFIR.TextFIR = &m_curFIR;
		
		long templateType;
		if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) templateType = UCBioAPI_TEMPLATE_TYPE_SIZE400;
		else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) templateType = UCBioAPI_TEMPLATE_TYPE_SIZE500;
		else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) templateType = UCBioAPI_TEMPLATE_TYPE_SIZE600;
		else templateType = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)
		
		DWORD dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, templateType);
		
		if(ExportData.FingerNum < sc.regFpNum)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INSUFFICENT_FINGERPRINT));
			bResult = false;
		}
		else // 동일 손가락 등록유무 체크
		{
			if(IsSameFingerInFIR(ExportData, templateType)) bResult = false;
		}
		UCBioAPI_FreeExportData(&ExportData);
	}
	
	return bResult;
}

BOOL CAccessTypeTab_FP::IsSameFingerInFIR(UCBioAPI_EXPORT_DATA ExportData, long templateType)
{
	// 한손가락씩 모두 매칭하여 체크함(0,1,2인경우 0:1, 0:2, 1:2)
	bool bSameFP = false;
	BYTE	templateBuff[SIZE_FINGER+1];
	long	templateSize;
	
	UCBioAPI_INPUT_FIR	sourFIR;
	UCBioAPI_FIR_HANDLE	hTemplateSour = NULL;
	UCBioAPI_INPUT_FIR	destFIR;
	UCBioAPI_FIR_HANDLE	hTemplateDest = NULL;
	
	int i = 0;
	while(bSameFP == false && i < (ExportData.FingerNum-1)) // 중복 입력 손가락 찾을때 까지만
	{
		templateSize = 0;
		memcpy(&templateBuff[templateSize], ExportData.FingerInfo[i].TemplateInfo[0].Data, templateType); templateSize += templateType;
		memcpy(&templateBuff[templateSize], ExportData.FingerInfo[i].TemplateInfo[1].Data, templateType); templateSize += templateType;
		
		UCBioAPI_RETURN err =UCBioAPI_TemplateToFIREx(
			sc.hUCBioAPI,
			templateBuff,
			templateSize, // 2 개씩 있음(2*templateType)
			templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
			templateType, // UCBioAPI_TEMPLATE_TYPE_SIZE400,
			UCBioAPI_FIR_PURPOSE_VERIFY,
			&hTemplateSour);
		
		sourFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
		sourFIR.InputFIR.FIRinBSP = &hTemplateSour;
		
		int j = i+1;
		while(bSameFP == false && j < ExportData.FingerNum) // 중복 입력 손가락 찾을때 까지만
		{
			templateSize = 0;
			memcpy(&templateBuff[templateSize], ExportData.FingerInfo[j].TemplateInfo[0].Data, templateType); templateSize += templateType;
			memcpy(&templateBuff[templateSize], ExportData.FingerInfo[j].TemplateInfo[1].Data, templateType); templateSize += templateType;
			UCBioAPI_RETURN err =UCBioAPI_TemplateToFIREx(
				sc.hUCBioAPI,
				templateBuff,
				templateSize, // 2 개씩 있음(2*templateType)
				templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
				templateType, // UCBioAPI_TEMPLATE_TYPE_SIZE400,
				UCBioAPI_FIR_PURPOSE_VERIFY,
				&hTemplateDest);
			destFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
			destFIR.InputFIR.FIRinBSP = &hTemplateDest;
			
			BOOL bRET;
			err = UCBioAPI_VerifyMatch(sc.hUCBioAPI, &sourFIR, &destFIR, &bRET, NULL);
			if(bRET)
			{
				// 인증 성공 ==> 동일 손가락 입력되어 있음
				bSameFP = true;
				CString str;
				str = theApp.multiLang->GetTextItem(TDS_DUPLICATE_ENROLL_FINGER);
				str += "\r\n";
				str += "[";
				str += GetFingerName(ExportData.FingerInfo[i].FingerID);
				str += " , ";
				str += GetFingerName(ExportData.FingerInfo[j].FingerID);
				str += "]";
				AfxMessageBox(str);
			}
			else
			{
				// 인증 실패 ==> 모두 다른 손가락들 입력되었음
			}
			UCBioAPI_FreeFIRHandle(hTemplateDest);
			j++;
		}
		UCBioAPI_FreeFIRHandle(hTemplateSour);
		i++;
	}
	return bSameFP;
}

BOOL CAccessTypeTab_FP::ModifyFpInfo(long id)
{
	BOOL bResult = true;
	CString str;
	str.Format("where L_UID = %d", id);
	
	long UserID;				long UserIDLen;

	BYTE retVal = theApp.udb.dbRecordRead("iUserFinger", 1, str,
		"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen);
	if(retVal == RSP_OK)
	{			
		if(l_textfir > 0) // 지문이 이미 등록되어 있는경우 Update
		{				
			retVal = theApp.udb.dbRecordUpdate("iUserFinger", 2, str, 
				"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
				"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
			
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[U:iUserFinger] Fail to Modify Employe");
				bResult = false;				
			}
		}
		else // 등록된 지문 삭제
		{
			retVal = theApp.udb.dbRecordDelete("iUserFinger", str);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iUserFinger] Fail to Modify Employe");
				bResult = false;
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		// 지문이 등록되어 있지 않은 경우 Insert
		if(l_textfir)
		{
			retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
				"L_UID", COL_LONG, &id, sizeof(LONG),
				"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
				"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserFinger] Fail to Regist Employe");
				bResult = false;
			}
		}
	}

	return bResult;
}

void CAccessTypeTab_FP::OnChIdentify() 
{
	// TODO: Add your control notification handler code here
	if( ((CButton *)GetDlgItem(IDC_CH_IDENTIFY))->GetCheck() )
	{
		m_identify = TRUE;
	}
	else
	{
		m_identify = FALSE;
	}
}

void CAccessTypeTab_FP::Initialize()
{
	SAFE_DELETE(m_curFIR.TextFIR);
}

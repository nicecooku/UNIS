// IssueCardDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "IssueCardDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CIssueCardDlg dialog


CIssueCardDlg::CIssueCardDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CIssueCardDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CIssueCardDlg)
	m_strMessage = _T("");
	//}}AFX_DATA_INIT
}


void CIssueCardDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CIssueCardDlg)
	DDX_Control(pDX, IDC_BT_START, m_btnStart);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_PROGRESS, m_ProgCtrl);
	DDX_Text(pDX, IDC_TXT_MESSAGE, m_strMessage);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CIssueCardDlg, CDialog)
	//{{AFX_MSG_MAP(CIssueCardDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_START, OnBtStart)
	ON_WM_RBUTTONUP()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CIssueCardDlg message handlers

void CIssueCardDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_ISSUEFPCARD));
	GetDlgItem(IDC_BT_START)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ISSUE_CARD));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	
	// 버턴 변경
	m_btnStart.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

BOOL CIssueCardDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	CardSerial = ""; // 시리얼번호 초기화(발급성공시 시리얼번호 획득)

	bool bResult = true;
	// 카드 발급 Data 획득(예 400-->256)
	UCBioAPI_RETURN err;

	UCBioAPI_INPUT_FIR	inFIR;
	inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
	inFIR.InputFIR.TextFIR = pFIR;
	
	UCBioAPI_EXPORT_DATA	ExportData;

	err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, pUD->TemplateSize);
	if(err == UCBioAPIERROR_NONE)
	{
	}
	else
	{
		BSPErrorMsg(_T("Failed to ready Card Reader.!"), err);
		bResult = false;
	}

	// 카드 발급 Data 생성
	if(bResult)
	{
		DataLen = 0;
		memcpy(&WriteData[DataLen], pUD, sizeof FpCard_Header); DataLen += sizeof FpCard_Header;
		for(int i = 0; i < pUD->TemplateCount; i++) // 지문 갯수만큼
		{
			memcpy(&WriteData[DataLen], ExportData.FingerInfo[i].TemplateInfo->Data, pUD->TemplateSize);
			DataLen += pUD->TemplateSize;
#ifdef _DEBUG
			FILE* fp = fopen("d:\\Card.min", "wb");
			if(fp) fwrite(ExportData.FingerInfo[i].TemplateInfo->Data, 1, pUD->TemplateSize,fp); fclose(fp);
#endif
		}
	}
	err = UCBioAPI_FreeExportData(&ExportData);

	// 결과 진행
	if(bResult)
	{
		GetDlgItem(IDC_BT_START)->EnableWindow(TRUE);
		m_nSector = DataLen / 48; // 필요한 섹터 수
		if(m_nTotLen % 48 != 0) m_nSector += 1;
		m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD1);
	}
	else
	{
		GetDlgItem(IDC_BT_START)->EnableWindow(FALSE);
		m_strMessage = theApp.multiLang->GetTextItem(TDS_FAIL_CREATEFPDATA);
	}
	UpdateData(FALSE);
	return TRUE;
}

/*
	BYTE pTemplateData[4089];
	long nTemplateSize;
	long	nOneTemplateSize;
	BYTE	**ppConvertedData;
	long	**ppConvertedLen;


	err = UCBioAPI_ConvertTemplateData(
			sc.hUCBioAPI, 
			pTemplateData, 
			nTemplateSize,
			nOneTemplateSize,
			UCBioAPI_TEMPLATE_TYPE_SIZE400,
			UCBioAPI_TEMPLATE_TYPE_SIZE256,
			ppConvertedData,
			ppConvertedLen);
*/

void CIssueCardDlg::OnBtStart() 
{
	// 먼저 카드 시리얼 번호 읽어 두자(나중에 최종시리얼과 체크함)
	bool bResult = true;

	//m_ProgCtrl.SetRange(0, m_nSector+1);  //시작시, 종료시 시리얼 읽어서 확인단계 2더함
	m_ProgCtrl.SetRange(0, m_nSector);  //시작시, 종료시 시리얼 읽어서 확인단계 2더함
	m_ProgCtrl.SetStep(1);
	m_ProgCtrl.SetPos(1);
	m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD2);
	UpdateData(FALSE);
	
	tempSerial = ReadSerial();
	if(tempSerial.IsEmpty())
	{
		m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD5);
		UpdateData(FALSE);
		return;
	}

	// 카드리더기 전원넣고
	UCBioAPI_RETURN err = UCBioAPI_SC_RFPowerOn(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
	if(err != UCBioAPIERROR_NONE)
	{
		BSPErrorMsg(_T("Failed to ready Card Reader.!"), err);
		m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD5);
		UpdateData(FALSE);
		return;
	}

	m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD3);
	UpdateData(FALSE);

	BYTE	keyvalue[6];
	WriteIndex = 0;
	// Card Layout 에 따라 Sector순으로 카드 Write하자
	BYTE retVal = theApp.udb.dbFetchRead("iCardLayout", 3, "order by L_Sector",
			"L_Sector", COL_LONG, &d_sector, sizeof LONG, &l_sector,
			"L_KeyType", COL_LONG, &d_keytype, sizeof LONG, &l_keytype,
			"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
//	memset(WriteData, 0 , sizeof(WriteData));
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			StrToHex(d_keyvalue, keyvalue, 12); // site키값 생성
			err = UCBioAPI_SC_WriteSector(sc.hUCBioAPI, d_keytype, d_sector, keyvalue, &WriteData[WriteIndex], UCBioAPI_SC_LED_TOGGLE);
			if (err == UCBioAPIERROR_NONE)
			{
				WriteIndex += 48; // 1Sector당 48씩 Write함(16*3)
				m_ProgCtrl.StepIt();
				if(WriteIndex >= DataLen) break; //발급완료
			}
			else
			{
				// 기타 에러 상황
				BSPErrorMsg(_T("Failed to get Card Data!"), err);
				bResult = false;
				break;
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:iCardLayout] Fail to Issue Card");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();
	err = UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);

	if(!bResult)
	{
		// 발급 실패
		m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD5);
		UpdateData(FALSE);
		return;
	}

	// 최종 시리얼번호 확인
	if(ReadSerial() == tempSerial)
	{
		CardSerial = tempSerial;
		m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD4);
		UpdateData(FALSE);
		// 카드 발급완료 ==> Close
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_FPCARD4));
		OnBtClose();
	}
	else
	{
		// 시리얼번호 미스매치(중간에 카드바뀜)
		MessageBox(theApp.multiLang->GetTextItem(TDS_DONT_CHANGECARD));
		m_strMessage = theApp.multiLang->GetTextItem(TDS_MSG_FPCARD5);
		UpdateData(FALSE);
	}
}


void CIssueCardDlg::OnBtClose() 
{
	if(CardSerial.IsEmpty()) EndDialog(FALSE);
	else EndDialog(TRUE);
}

CString CIssueCardDlg::ReadSerial()
{
	CString strSerialNumber;
	char	cSerialNumber[128]={0,};
	BYTE	buff[SIZE_CARDNUM] = {0,};
	WORD	len;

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
			strSerialNumber = "";
			return strSerialNumber;
		}
	}			
	err = UCBioAPI_SC_ReadSerial(sc.hUCBioAPI, buff, &len, SIZE_CARDNUM);
	if (err == UCBioAPIERROR_NONE)
	{
		BYTE	temp[SIZE_CARDNUM] = {0,};
		// 정상 처리
		if(sc.TotalSerialBytes > 0)
		{
			for(int i = 0; i < sc.TotalSerialBytes; i++)
			{
				temp[i] = buff[sc.SerialByteIndex[i]];
			}
			HexToStr((BYTE*)cSerialNumber, (BYTE*)temp, sc.TotalSerialBytes);
		}
		else
		{
			HexToStr((BYTE*)cSerialNumber, (BYTE*)buff, len);
		}
		
		strSerialNumber = cSerialNumber;
	}
	else if(err == UCBioAPIERROR_SC_NOT_SUPPORTED_DEVICE || err == UCBioAPIERROR_SC_NOT_SUPPORTED_FIRMWARE)
	{
		// 장비 점검
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_CARDREADER));
		strSerialNumber = "";
	}
	else if(err == UCBioAPIERROR_SC_FUNCTION_FAILED)
	{
		// 시간 초과
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_TIMEOVER_CARDREAD));
		strSerialNumber = "";
	}
	else
	{
		// 기타 에러 상황
		BSPErrorMsg(_T("Failed to get Card Serial Number!"), err);
		strSerialNumber = "";
	}
	return strSerialNumber;
}

HBRUSH CIssueCardDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// 임시로 테스트==>삭제예정
void CIssueCardDlg::OnRButtonUp(UINT nFlags, CPoint point) 
{
	return;  // 태스트때만 사용하자

	bool bResult = true;
	m_ProgCtrl.SetPos(1);
	// 카드리더기 전원넣고
	UCBioAPI_RETURN err = UCBioAPI_SC_RFPowerOn(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
	if(err != UCBioAPIERROR_NONE)
	{
		BSPErrorMsg(_T("Failed to ready Card Reader.!"), err);
		return;
	}

	BYTE	keyvalue[6];
	WORD	idx;
	// Card Layout 에 따라 Sector순으로 카드 Read 하자
	BYTE retVal = theApp.udb.dbFetchRead("iCardLayout", 3, "order by L_Sector",
			"L_Sector", COL_LONG, &d_sector, sizeof LONG, &l_sector,
			"L_KeyType", COL_LONG, &d_keytype, sizeof LONG, &l_keytype,
			"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			StrToHex(d_keyvalue, keyvalue, 12); // site키값 생성

			err = UCBioAPI_SC_ReadSector(sc.hUCBioAPI, d_keytype, d_sector, keyvalue, &WriteData[DataLen], &idx, UCBioAPI_SC_LED_TOGGLE);
			if (err == UCBioAPIERROR_NONE)
			{
				DataLen += idx; // 1Sector당 48씩 Write함(16*3)
				m_ProgCtrl.StepIt();
			}
			else
			{
				// 기타 에러 상황
				BSPErrorMsg(_T("Failed to get Card Data!"), err);
				bResult = false;
				break;
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:iCardLayout] Fail to Issue Card");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();
	err = UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);

	m_ProgCtrl.StepIt();
	if(!bResult) return;
	
	// 지문 입력받음
	UCBioAPI_FIR_HANDLE hCapturedFIR;
	err = UCBioAPI_Capture(sc.hUCBioAPI,UCBioAPI_FIR_PURPOSE_VERIFY,&hCapturedFIR, 5000, NULL, NULL);
	if(err != UCBioAPIERROR_NONE)
	{
		BSPErrorMsg(_T("지문입력 실패.!"), err);
		return;
	}
	UCBioAPI_INPUT_FIR	capFIR;
	capFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
	capFIR.InputFIR.FIRinBSP = &hCapturedFIR;


	WriteIndex = sizeof FpCard_Header;
	BYTE tData[4000];
	memcpy(tData, &WriteData[WriteIndex], pUD->TemplateCount * pUD->TemplateSize);

	for(int i =0 ; i < pUD->TemplateCount; i++)
	{
		// InputFIR 생성
		UCBioAPI_FIR_HANDLE hTemplateFIR;
		err = UCBioAPI_TemplateToFIR(sc.hUCBioAPI, &tData[i*pUD->TemplateSize], pUD->TemplateSize,pUD->TemplateSize,UCBioAPI_FIR_PURPOSE_VERIFY,&hTemplateFIR);

		UCBioAPI_INPUT_FIR	inFIR;
		inFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
		inFIR.InputFIR.FIRinBSP = &hTemplateFIR;
		
		// 매칭시도
		BOOL	bRET;
		err = UCBioAPI_VerifyMatch(sc.hUCBioAPI, &capFIR, &inFIR, &bRET, NULL);
		if(err == UCBioAPIERROR_NONE)
		{
			CString	str;
			if(bRET) str.Format(" %d : 매칭 실패", i);
			else str.Format(" %d : 매칭 성공", i);
			AfxMessageBox(str);
		}
		else
		{
			BSPErrorMsg(_T("Failed to Match Card FP .!"), err);
		}
		UCBioAPI_FreeFIRHandle(hTemplateFIR);
	}
	UCBioAPI_FreeFIRHandle(hCapturedFIR);
}

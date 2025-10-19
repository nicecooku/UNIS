// OutputExceptRecordDlg.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "OutputExceptRecordDlg.h"
#include "ViewEmploye.h"
#include "GridFunc.h"
#include "PrePrintView.h"
#include "OutputConfigDlg.h"

#include "../Common/UWorkProc/UWorkDefine.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// COutputExceptRecordDlg dialog

COutputExceptRecordDlg::COutputExceptRecordDlg(CWnd* pParent /*=NULL*/)
	: CDialog(COutputExceptRecordDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputExceptRecordDlg)
	m_sOffice = _T("");
	m_sPost = _T("");
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void COutputExceptRecordDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputExceptRecordDlg)
	DDX_Control(pDX, IDC_GR_LIST, m_grList);             // associate the grid window with a C++ object
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputExceptRecordDlg, CDialog)
	//{{AFX_MSG_MAP(COutputExceptRecordDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputExceptRecordDlg message handlers

BOOL COutputExceptRecordDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	CreateDefaultOutputConfig();
	LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

	// Color 지정
	m_crTxtNormal = RGB(0, 0, 0);  // 평일 문자색
	m_crTxtHoliday = RGB(255, 0, 0); // 휴일 문자색
	m_crBkDefault = RGB(255, 255, 255); // 기본 Cell
	m_crBkSpecial = RGB(0, 255, 0);  // 수정 Cell

	RefreshListLayout();

	RefreshControls();
	RefreshData();

	CString	str = theApp.GetProfileString("Work_Result", "Last_Proc_Date", "20010101");
	if(str < sc.wLastResultDate) str = sc.wLastResultDate;
	m_tPeriod1 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);
	m_tPeriod2 = m_tPeriod1;

	if(!LoadGridColumnWidth(m_grList, "COutputExceptRecordDlg")) OnBtResetColumn();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputExceptRecordDlg::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "COutputExceptRecordDlg");
	CDialog::OnDestroy();
}

void COutputExceptRecordDlg::RefreshListLayout()
{
	// 모든 자료 삭제
	m_grList.DeleteAllItems();
	
	m_grList.SetRowCount(1);
	m_grList.SetFixedRowCount(1);
	// 전체 출력 Column 지정
	int nCol = 0;
	for(int idx=0; idx < cntContent; idx++)
	{
		if(useContent[idx].fOutput != 0)
		{
			m_grList.SetColumnCount(nCol+1);
			m_grList.SetItemText(0, nCol, defContent[useContent[idx].nDefIndex].strTitle);
			m_grList.SetColumnWidth(nCol, defContent[useContent[idx].nDefIndex].nColSize);
			nCol++;
		}
	}
	m_grList.SetFixedColumnCount(0);
}

void COutputExceptRecordDlg::OnBtResetColumn()
{
	int nCol = 0;
	for(int idx=0; idx < cntContent; idx++)
	{
		if(useContent[idx].fOutput != 0)
		{
			m_grList.SetColumnWidth(nCol, defContent[useContent[idx].nDefIndex].nColSize);
			nCol++;
		}
	}
	m_grList.Invalidate();
}

void COutputExceptRecordDlg::CreateDefaultOutputConfig()
{
	nPageContent = 100; // 기본 ID페이지 구분없음
	fSameMerge = 0;  // Merge 사용안함.
	cntContent = 0;

	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_ID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_NAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_TITLE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WORKDATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_SHIFTNAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_TYPE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_EXCEPT_TM1);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_EXCEPT_TM2);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_EXCEPTTIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; // Column Size
	defContent[cntContent].fOutput = 1; // 출력함
	cntContent++;
}

void COutputExceptRecordDlg::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "COutputExceptRecordDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "COutputExceptRecordDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "COutputExceptRecordDlg", "0");
		fSameMerge = atol(str);
	}
	else // 틀리면 ==> 기본 옵션으로 처리
	{
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = defContent[idx].nDefIndex;
			useContent[idx].fOutput = defContent[idx].fOutput;
		}
		nPageContent = 100; // 페이지 구분 index(100:구분없음)
		fSameMerge = 0; // Merge사용 안함.
	}
}

void COutputExceptRecordDlg::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "COutputExceptRecordDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "COutputExceptRecordDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "COutputExceptRecordDlg", str);
}

void COutputExceptRecordDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_EXCEPT_RECORD));

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_OUTPUT_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTINGS));

	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));

	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));


	m_frPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
		.SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_PERIOD));
}

bool COutputExceptRecordDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);
	SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
	((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0);

	UpdateData(FALSE);
	return true;
}

HBRUSH COutputExceptRecordDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// 지정 기간의 제외기록 읽어서 Grid에 표시함.
void COutputExceptRecordDlg::OnBtSearch() 
{
	UpdateData(TRUE);

	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	sPeriod2.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return;
	}

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 기간 조회는 최대 한달치만
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_31));
		return;
	}

	// 이전 자료 모두 삭제
	m_grList.DeleteAllRowItem();

	CString	str;
	// 조회 Query 문 작성
	CString	strQ;
	strQ.Format(" where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);

	// 로그인 출력 범위 지정
	if(sc.logon.auth.mgrScope == 2) // 전체
	{
		str = "";
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장
	{
		str.Format(" and (C_OfficeCode = '%s' or C_OfficeCode = '%s')", NONE_DEFINED, sc.logon.cOffice);
	}
	else // 부서
	{
		str.Format(" and (C_PostCode = '%s' or C_PostCode = '%s')", NONE_DEFINED, sc.logon.cPost);
	}
	strQ += str;

	//  선택에 따른 출력범위 지정
	if(m_sOffice.Left(GetCodeSize(m_sOffice)) != NONE_DEFINED)
	{
		str.Format(" and C_OfficeCode = '%s'", m_sOffice.Left(GetCodeSize(m_sOffice)));
		strQ += str;
	}
	if(m_sPost.Left(GetCodeSize(m_sPost)) != NONE_DEFINED)
	{
		str.Format(" and C_PostCode = '%s'", m_sPost.Left(GetCodeSize(m_sPost)));
		strQ += str;
	}

	// 출력 순서 정의
	strQ += " order by L_UID, C_WorkDate";

	int nCol, nRow;
	stExceptRecord	er;
	long len, longLen = 4;
	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("wExceptRecord", 16, strQ,
					"L_UID", COL_LONG, &er.uid, sizeof(er.uid), &len,
					"C_Name", COL_VCHAR, er.name, sizeof(er.name), &len,
					"C_Unique", COL_VCHAR, er.unique, sizeof(er.unique), &len,
					"C_OfficeCode", COL_VCHAR, er.cOffice, sizeof(er.cOffice), &len,
					"C_OfficeName", COL_VCHAR, er.nOffice, sizeof(er.nOffice), &len,
					"C_PostCode", COL_VCHAR, er.cPost, sizeof(er.cPost), &len,
					"C_PostName", COL_VCHAR, er.nPost, sizeof(er.nPost), &len,
					"C_StaffCode", COL_VCHAR, er.cStaff, sizeof(er.cStaff), &len,
					"C_StaffName", COL_VCHAR, er.nStaff, sizeof(er.nStaff), &len,
					"C_WorkDate", COL_CHAR, er.workDate, sizeof(er.workDate), &len,
					"C_ShiftCode", COL_CHAR, er.cShift, sizeof(er.cShift), &len,
					"C_ShiftName", COL_VCHAR, er.nShift, sizeof(er.nShift), &len,
					"L_ExceptType", COL_LONG, &er.excepttype, longLen, &len,
					"L_ExceptTM1", COL_LONG, &er.excepttm1, longLen, &len,
					"L_ExceptTM2", COL_LONG, &er.excepttm2, longLen, &len,
					"L_ExceptTime", COL_LONG, &er.excepttime, longLen, &len);
	while(retVal == RSP_OK)
	{
		memset(&er, 0x00, sizeof(stExceptRecord));
	
		nRow = -1; // Insert Row(-1:삽입전)
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			nCol = 1;
			for(int idx=0; idx < cntContent; idx++)
			{
				if(useContent[idx].fOutput == 0) continue;
				str = GetContentString(useContent[idx].nDefIndex, er);
				if(nRow < 0) nRow = m_grList.InsertRow(str);
				else m_grList.SetItemText(nRow, nCol++, str);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wWorkResult] Fail to get Work_Result.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	m_grList.Invalidate();
}

CString COutputExceptRecordDlg::GetContentString(BYTE idx, stExceptRecord er)
{
	CString str;

	switch (idx)
	{
		case OUPUT_EXCEPTRECORD_ID:
			str = Val2Str(er.uid, sc.uidCipher);
			break;
		case OUPUT_EXCEPTRECORD_NAME:
			str = er.name;
			break;
		case OUPUT_EXCEPTRECORD_UNIQUE:
			str = er.unique;
			break;
		case OUPUT_EXCEPTRECORD_OFFICE:
			str = er.nOffice;
			break;
		case OUPUT_EXCEPTRECORD_POST:
			str = er.nPost;
			break;
		case OUPUT_EXCEPTRECORD_STAFF:
			str = er.nStaff;
			break;
		case OUPUT_EXCEPTRECORD_WORKDATE:
			str.Format("%.4s-%.2s-%.2s", &er.workDate[0], &er.workDate[4], &er.workDate[6]);
			break;
		case OUPUT_EXCEPTRECORD_WEEKOFDAY:
			str = sc.yoil[GetDayOfWeek(er.workDate) - 1];
			break;
		case OUPUT_EXCEPTRECORD_SHIFT:
			str = er.nShift;
			break;
		case OUPUT_EXCEPTRECORD_EXCEPTTYPE:
			if(er.excepttype == 0) str = theApp.multiLang->GetTextItem(TDC_EXCEPT_TYPE0);
			else str = theApp.multiLang->GetTextItem(TDC_EXCEPT_TYPE1);
			break;
		case OUPUT_EXCEPTRECORD_EXCEPTTM1:
			str = ConvDHHMMfromMinute(er.excepttm1);
			break;
		case OUPUT_EXCEPTRECORD_EXCEPTTM2:
			str = ConvDHHMMfromMinute(er.excepttm2);
			break;
		case OUPUT_EXCEPTRECORD_EXCEPTTIME:
			str = ConvHHMMfromMinute(er.excepttime, sc.minuteDigit);
			break;
		default:
			str = "error"; //Error 표시
			break;
	}
	return str;
}


void COutputExceptRecordDlg::OnBtFileSave() 
{
	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("EXCEPTRECORD_%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		if(WriteGridToFile(m_grList, sPath)) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
		else AfxMessageBox("Please, Check file.!!!");
	}
}

void COutputExceptRecordDlg::OnBtPaper() 
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, "OutputExceptRecordDlg");
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, "OutputExceptRecordDlg");
}

void COutputExceptRecordDlg::OnBtPrint() 
{
	UpdateData(TRUE);

	if(m_bPrintPreview)
	{
		AfxGetApp()->m_pMainWnd->SetFocus();
		return;
	}

	CFrameWnd* pOldFrame=(CFrameWnd*)AfxGetThread()->m_pMainWnd;

	if (!m_pTemplate)
	{
		m_pTemplate = new CSingleDocTemplate(
			IDR_MAINFRAME,
			NULL,
			RUNTIME_CLASS(CFrameWnd),
			RUNTIME_CLASS(CPrePrintView));
		AfxGetApp()->AddDocTemplate(m_pTemplate);
	}
	CFrameWnd * pFrameWnd = m_pTemplate->CreateNewFrame( NULL, NULL );
	m_bPrintPreview=true;

	m_pTemplate->InitialUpdateFrame( pFrameWnd, NULL);

	CPrePrintView* pView=(CPrePrintView*)pFrameWnd->GetActiveView();
	pView->m_pOldWnd = this;
	pView->m_pOldFrame = pOldFrame;
	AfxGetApp()->m_pMainWnd = pFrameWnd;
	pFrameWnd->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRINT_PREVIEW));
	pFrameWnd->ShowWindow(SW_SHOW);
	pView->OnFilePrintPreview();
}

void COutputExceptRecordDlg::OnFilePrint() 
{
    CPrintDialog printDlg(FALSE);
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user

	CDC dc;
    dc.Attach(printDlg.GetPrinterDC());         // attach a printer DC
    dc.m_bPrinting = TRUE;

    CString strTitle;
    strTitle.LoadString(AFX_IDS_APP_TITLE);

    DOCINFO di;                                 // Initialise print doc details
    memset(&di, 0, sizeof (DOCINFO));
    di.cbSize = sizeof (DOCINFO);
    di.lpszDocName = strTitle;

    BOOL bPrintingOK = dc.StartDoc(&di);        // Begin a new print job

	CPrintInfo Info;
    Info.m_rectDraw.SetRect(0,0, dc.GetDeviceCaps(HORZRES), dc.GetDeviceCaps(VERTRES));

    UserBeginPrint((WPARAM)&dc, (LPARAM)&Info);                // Initialise printing
    for (UINT page = Info.GetMinPage(); page <= Info.GetMaxPage() && bPrintingOK; page++)
    {
        dc.StartPage();                         // begin new page
        Info.m_nCurPage = page;
        UserPrint((WPARAM)&dc, (LPARAM)&Info);  // Print page
        bPrintingOK = (dc.EndPage() > 0);       // end page
    }
    UserEndPrint((WPARAM)&dc, (LPARAM)&Info);   // Clean up after printing

    if (bPrintingOK)
        dc.EndDoc();                            // end a print job
    else
        dc.AbortDoc();                          // abort job.

    dc.Detach();                                // detach the printer DC
}

void COutputExceptRecordDlg::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, "OutputExceptRecordDlg");
	while(!pDC->ResetDC(lpDevMode))
	{
		::GlobalUnlock(pPdlg->hDevMode);
	}

	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);
	int nPageLines;
	if(tx > ty) 
		nPageLines = 31;  // 가로 출력
	else 
		nPageLines = 50; // 세로 출력

	int totline = m_grList.GetRowCount()-1; // 헤드 제외
	if(totline % nPageLines == 0) 
		m_nMaxPage = max(1, int(totline/nPageLines));
	else
		m_nMaxPage = max(1, int(totline/nPageLines)+1);
	pInfo->SetMaxPage(m_nMaxPage);
    pInfo->m_nCurPage = 1; // start printing at page# 1
}

void COutputExceptRecordDlg::UserPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// Page의 가로/세로 Pixel을 구한다.
	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);

	int mx = int(tx/20);
	int my = int(ty/12);
	int nline=0;
	int nPageLines;
	if(tx > ty) nPageLines = 31; // 가로출력(최대 1개월치 31줄)
	else nPageLines = 50; // 세로출력 50줄
	int lgab = int((ty-2*my)/nPageLines);

	TEXTMETRIC tm;
	pDC->GetTextMetrics(&tm);
	int wi = (int)(tm.tmAveCharWidth*1);
	int hi = (int)(tm.tmHeight*1);

	CFont  lfont, sfont;
	CFont* oldfont;
	lfont.CreateFont(int(hi*1.1), int(wi*1.1), 0, 0, FW_BOLD,0,TRUE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName); //
	wi = (int)(tm.tmAveCharWidth*0.9);
	hi = (int)(tm.tmHeight*0.9);
	
	sfont.CreateFont(hi, wi, 0, 0, FW_MEDIUM,0,FALSE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName);

	CString strTitle, strTemp;
	//제목 인쇄
	oldfont = (CFont*)pDC->SelectObject(&lfont);
	CRect rect(mx, my-lgab, tx-mx, my);
	GetWindowText(strTitle);
	pDC->DrawText(strTitle, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	pDC->SelectObject(&sfont);
	
	// 검색 내용 인쇄
	rect.SetRect(mx, my, tx-mx, my+lgab);
	strTitle.Format("[%s:%s, %s:%s]", 
		theApp.multiLang->GetTextItem(TDS_BRANCH), m_sOffice.Mid(GetCodeSize(m_sOffice)+3),
		theApp.multiLang->GetTextItem(TDS_DEPARTMENT), m_sPost.Mid(GetCodeSize(m_sPost)+3));

	pDC->DrawText(strTitle, &rect, DT_LEFT | DT_SINGLELINE | DT_BOTTOM);
	
	// 검색 날짜 인쇄
	strTitle.Format("[%s: ", theApp.multiLang->GetTextItem(TDS_PERIOD));
	strTemp.Format("%04d.%02d.%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	strTitle += strTemp;
	strTitle += " - ";
	strTemp.Format("%04d.%02d.%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	strTitle += strTemp;
	strTitle += "]";
	pDC->DrawText(strTitle, &rect, DT_RIGHT | DT_SINGLELINE | DT_BOTTOM);

	//리스트내용 인쇄
	m_grList.PrintGrid(pDC->m_hDC, tx, ty, mx, m_grList.GetColumnCount(), nPageLines, nPageLines*(pInfo->m_nCurPage-1));

	//페이지번호 인쇄
	strTemp.Format("%d / %d", pInfo->m_nCurPage, m_nMaxPage);
	rect.SetRect(0, my+(nPageLines+2)*lgab,tx,my+(nPageLines+3)*lgab);
	pDC->DrawText(strTemp, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	
	pDC->SelectObject(oldfont);
	lfont.DeleteObject();
	sfont.DeleteObject();
}

void COutputExceptRecordDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}
void COutputExceptRecordDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void COutputExceptRecordDlg::OnBtOutputConfig() 
{
	COutputConfigDlg	dlg;

	dlg.cntContent = cntContent;
	dlg.pDefContent = defContent;
	memcpy(dlg.useContent, useContent, sizeof(useContent));
	dlg.nPageContent = nPageContent;
	dlg.fSameMerge = fSameMerge;

	if(dlg.DoModal() == IDCANCEL) return;

	memcpy(useContent, dlg.useContent, sizeof(useContent));
	nPageContent = dlg.nPageContent;
	fSameMerge = dlg.fSameMerge;

	// 변경된 설정 처리
	SaveUseOutputConfig(); // 사용자 정의 옵션 저장
	RefreshListLayout();
}

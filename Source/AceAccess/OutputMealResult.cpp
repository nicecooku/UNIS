// OutputMealResult.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "OutputMealResult.h"
#include "GridFunc.h"
#include "PrePrintView.h"
#include "OutputConfigDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// COutputMealResult dialog


COutputMealResult::COutputMealResult(CWnd* pParent /*=NULL*/)
	: CDialog(COutputMealResult::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputMealResult)
	m_sOffice = _T("");
	m_sPost = _T("");
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;

}


void COutputMealResult::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputMealResult)
	DDX_GridControl(pDX, IDC_GR_LIST, m_grList);             // associate the grid window with a C++ object
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputMealResult, CDialog)
	//{{AFX_MSG_MAP(COutputMealResult)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputMealResult message handlers

BOOL COutputMealResult::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	CreateDefaultOutputConfig();
	LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

	RefreshListLayout();

	RefreshControls();
	RefreshData();

	if(!LoadGridColumnWidth(m_grList, "COutputMealResultDlg")) OnBtResetColumn();

	RECT	rc;
	GetWindowRect(&rc);
	frMin.cx = rc.right - rc.left;
	frMin.cy = rc.bottom - rc.top;

	UpdateData(FALSE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputMealResult::CreateDefaultOutputConfig()
{
	nPageContent = 100; // 기본 ID페이지 구분없음
	fSameMerge = 0;  // Merge 사용안함.
	cntContent = 0;

	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 100;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 100;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_DATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 100;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST_COUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST_AMOUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH_COUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH_AMOUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_DINNER_COUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_DINNER_AMOUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK_COUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK_AMOUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_SNACK_COUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_SNACK_AMOUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_TOTAL_COUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MEAL_TOTAL_AMOUNT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // 전체 갯수 표시

}

void COutputMealResult::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "COutputMealResultDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "COutputMealResultDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "COutputMealResultDlg", "0");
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

void COutputMealResult::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "COutputMealResultDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "COutputMealResultDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "COutputMealResultDlg", str);

}

void COutputMealResult::RefreshListLayout()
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
			m_grList.SetItemData(0, nCol, SetGridColumnProperty(useContent[idx].nDefIndex));
			nCol++;
		}
	}
	m_grList.SetFixedColumnCount(0);

}

void COutputMealResult::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_MEAL_POST));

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

long COutputMealResult::SetGridColumnProperty(BYTE defIndex)
{
	GridHeadData	gh;

	// 모두 소트가능, 편집 불가능
	gh.fSort = 1; // Sort OK
	gh.nEdit = 0; // Edit NO

	return gh.value;

}

HBRUSH COutputMealResult::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void COutputMealResult::OnBtResetColumn() 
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

bool COutputMealResult::RefreshData(LPCSTR code)
{
	CString str;

	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	str.Format("0000 : %s", theApp.multiLang->GetTextItem(TDS_SEARCH_ALL2));
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->InsertString(0, str);
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);

	SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
	str.Format("0000 : %s", theApp.multiLang->GetTextItem(TDS_SEARCH_ALL2));
	((CComboBox*)GetDlgItem(IDC_CB_POST))->InsertString(0, str);
	((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0);

	
	UpdateData(FALSE);
	return true;

}

void COutputMealResult::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "COutputMealResultDlg");
	CDialog::OnDestroy();

}

void COutputMealResult::OnBtPrint() 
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

void COutputMealResult::OnBtFileSave() 
{
	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("OUPUT_WORKRESULT_%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		if(WriteGridToFile(m_grList, sPath)) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
		else AfxMessageBox("Please, Check file.!!!");
	}
}

void COutputMealResult::OnBtPaper() 
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, "OutputMealResultDlg");
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, "OutputMealResultDlg");
	
}

void COutputMealResult::OnBtOutputConfig() 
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

void COutputMealResult::OnFilePrint() 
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

void COutputMealResult::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, "OutputWorkResultDlg");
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

void COutputMealResult::UserPrint(UINT wParam, LONG lParam)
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

void COutputMealResult::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}
void COutputMealResult::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void COutputMealResult::OnBtSearch() 
{
	BYTE retVal = RSP_ERROR;
	char d_sOffice[SIZE_OFFICE_CODE+1] = {0,};
	char d_sPost[SIZE_POST_CODE+1] = {0,};
	char d_sDate[9] = {0,};
//	char d_sMealType[3] = {0,};
	long d_nMealType = -1;
	long d_nMealPay = 0;
	long d_nMealCount = 0;
	long l_sOffice=0, l_sPost=0, l_sDate=0, l_sMealType = 0, nLen=0;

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

	m_grList.DeleteAllRowItem();

	CString sWhere;
	CString sTemp;
	sWhere = " WHERE a.C_Date = b.C_Date AND a.C_Time = b.C_Time   ";
	sWhere += "  AND a.L_TID = b.L_TID AND a.L_UID = b.L_UID       ";
	sWhere += "  AND a.L_Result = 0 ";

	sTemp.Format("  AND b.C_StatsDate BETWEEN '%s' AND '%s' ", sPeriod1, sPeriod2);
	sWhere += sTemp;
	// 사업장
	if (m_sOffice.Mid(0,4).Compare("0000"))
	{
		
		sTemp.Format("  AND a.C_Office = '%s'  ", m_sOffice.Left(GetCodeSize(m_sOffice)));
		sWhere += sTemp;
	}

	// 부서 
	if (m_sPost.Mid(0,4).Compare("0000"))
	{
		sTemp.Format("  AND a.C_Post = '%s'  ", m_sPost.Left(GetCodeSize(m_sPost)));
		sWhere += sTemp;
	}

	sWhere += " GROUP BY a.C_Office, a.C_Post, b.C_StatsDate, b.L_MealType ";
	sWhere += " ORDER BY A.C_Office, a.C_Post, b.C_StatsDate, b.L_MealType ";


	retVal = theApp.udb.dbFetchRead(" tEnter a, tMealEnter b ", 6, sWhere,
		"a.C_Office",			COL_CHAR,	d_sOffice,		sizeof d_sOffice,	&l_sOffice,
		"a.C_Post",				COL_CHAR,	d_sPost,		sizeof d_sPost,		&l_sPost,
		"b.C_StatsDate",		COL_CHAR,	d_sDate,		sizeof d_sDate,		&l_sDate,
		"b.L_MealType",			COL_LONG,	&d_nMealType,	sizeof LONG,		&nLen,
		"SUM(b.L_MealPay)",		COL_LONG,	&d_nMealPay,	sizeof LONG,		&nLen,
		"SUM(b.L_MealCount)",	COL_LONG,	&d_nMealCount,	sizeof LONG,		&nLen
		);

	char sTempOffice[SIZE_OFFICE_CODE+1]; memset(sTempOffice, 0, sizeof(sTempOffice));
	char sTempPost[SIZE_POST_CODE+1]; memset(sTempPost, 0, sizeof(sTempPost));
	char sTempDate[9]; memset(sTempDate, 0, sizeof(sTempDate));
	int nRow = 0, nCol = 0;
	long nDayCount = 0, nDayAmount = 0;
	CString str;
	OUTPUT_MEALRESULT* pMealResult = NULL;
	CPtrList lstMealResult;
	OUTPUT_MEALRESULT* pTotResult;
	OUTPUT_MEALRESULT* pAllTotResult;
		

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if (retVal == RSP_OK)
		{

			if (!strcmp(sTempOffice, d_sOffice) && !strcmp(sTempPost, d_sPost) && !strcmp(sTempDate, d_sDate))
			{
				SetMealInfo(pMealResult, d_nMealType, d_nMealCount, d_nMealPay);

			}
			else
			{
				if (nRow != 0)
				{
					lstMealResult.AddTail(pMealResult);

					AddResult(pTotResult, pMealResult);
					AddResult(pAllTotResult, pMealResult);

						
					if (strcmp(sTempOffice, d_sOffice) || strcmp(sTempPost, d_sPost))
					{
						lstMealResult.AddTail(pTotResult);
						// 한줄 띄우기
						pTotResult = new OUTPUT_MEALRESULT; memset(pTotResult, 0, sizeof OUTPUT_MEALRESULT);
						lstMealResult.AddTail(pTotResult);		
						// 합계
						pTotResult = new OUTPUT_MEALRESULT; memset(pTotResult, 0, sizeof OUTPUT_MEALRESULT);
						strcpy(pTotResult->sPost, theApp.multiLang->GetTextItem(TDS_MEAL_TOTAL)); 
					}
				}
				else 
				{
					// 합계
					pTotResult = new OUTPUT_MEALRESULT; memset(pTotResult, 0, sizeof OUTPUT_MEALRESULT);
					strcpy(pTotResult->sPost, theApp.multiLang->GetTextItem(TDS_MEAL_TOTAL)); 

					// 총합계
					pAllTotResult = new OUTPUT_MEALRESULT; memset(pAllTotResult, 0, sizeof OUTPUT_MEALRESULT);
					strcpy(pAllTotResult->sPost, theApp.multiLang->GetTextItem(TDS_MEAL_ALL_TOTAL)); 
				}
				pMealResult = new OUTPUT_MEALRESULT; memset(pMealResult, 0, sizeof(OUTPUT_MEALRESULT));

				strcpy(sTempOffice, d_sOffice);
				strcpy(sTempPost, d_sPost);
				strcpy(sTempDate, d_sDate);
				
				GetOfficeName(d_sOffice, pMealResult->sOffice);
				GetDepartmentName(d_sPost, pMealResult->sPost);
				strcpy(pMealResult->sDate, d_sDate);

				SetMealInfo(pMealResult, d_nMealType, d_nMealCount, d_nMealPay);
				
				nRow++;
			}

		}

	}
	if (nRow > 0)		// 마지막 Row저장
	{
		lstMealResult.AddTail(pMealResult);

		AddResult(pTotResult, pMealResult);
		AddResult(pAllTotResult, pMealResult);

		lstMealResult.AddTail(pTotResult);
		// 한줄 띄우기
		pTotResult = new OUTPUT_MEALRESULT; memset(pTotResult, 0, sizeof OUTPUT_MEALRESULT);
		lstMealResult.AddTail(pTotResult);		
		// 총합계
		lstMealResult.AddTail(pAllTotResult);
	}

	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wMealResult] Fail to get Meal_Result.!!!");
	}
	BYTE ret = theApp.udb.dbFetchEnd();

//	TRACE1("dbFetchEnd : %d\n", ret);

	POSITION pos;

	pos = lstMealResult.GetHeadPosition();
	while(pos)
	{
		pMealResult = (OUTPUT_MEALRESULT*)lstMealResult.GetNext(pos);
		if (strlen(pMealResult->sOffice) == 0 && strlen(pMealResult->sPost) == 0)
		{
			str = "";
			nRow = m_grList.InsertRow(str);
			continue;
		}
		nRow = -1;
		nCol = 1;
		for (int idx=0; idx < cntContent; idx++)
		{
			if (useContent[idx].fOutput == 0) continue;
			str = GetContentString(useContent[idx].nDefIndex, pMealResult);
			if (nRow < 0) nRow = m_grList.InsertRow(str);
			else m_grList.SetItemText(nRow, nCol++, str);

		}
	}

	while(!lstMealResult.IsEmpty())
	{
		pMealResult = (OUTPUT_MEALRESULT*)lstMealResult.RemoveTail();
		if(pMealResult != NULL)
		{
			free(pMealResult);
		}
	}
	m_grList.Invalidate();

}

void COutputMealResult::GetOfficeName(char *pOfficeCode, char *pOfficeName)
{
	POSITION pos;
	stCodeName* pOffice;

	pos = sc.listOffice.GetHeadPosition();
	while (pos)
	{
		pOffice = (stCodeName*)sc.listOffice.GetNext(pos);
		if (!strcmp(pOffice->code, pOfficeCode))
		{
			strcpy(pOfficeName, pOffice->name);
			break;
		}

	}
}

void COutputMealResult::GetDepartmentName(char *pPostCode, char *pPostName)
{
	POSITION pos;
	stCodeName* pPost;

	pos = sc.listPost.GetHeadPosition();
	while (pos)
	{
		pPost = (stCodeName*)sc.listPost.GetNext(pos);
		if (!strcmp(pPost->code, pPostCode))
		{
			strcpy(pPostName, pPost->name);
			break;
		}

	}

}

void COutputMealResult::SetMealInfo(OUTPUT_MEALRESULT *pMealResult, long nMealType, long nMealCount, long nMealAmount)
{
	switch(nMealType)
	{
	case 0:
		pMealResult->nBreakfastCnt = nMealCount;
		pMealResult->nBreakfastAmt = nMealAmount;
		break;
	case 1:
		pMealResult->nLunchCnt = nMealCount;
		pMealResult->nLunchAmt = nMealAmount;
		break;
	case 2:
		pMealResult->nDinnerCnt = nMealCount;
		pMealResult->nDinnerAmt = nMealAmount;
		break;
	case 3:
		pMealResult->nLatesnackCnt = nMealCount;
		pMealResult->nLatesnackAmt = nMealAmount;
		break;
	case 4:
		pMealResult->nSnackCnt = nMealCount;
		pMealResult->nSnackAmt = nMealAmount;
		break;
	}
	pMealResult->nTotalCnt += nMealCount;
	pMealResult->nTotalAmt += nMealAmount;
}

CString COutputMealResult::GetContentString(BYTE idx, OUTPUT_MEALRESULT *pMealResult)
{
	CString str;
	char szYear[5]; ZeroMemory(szYear, sizeof szYear);
	char szMonth[3]; ZeroMemory(szMonth, sizeof szMonth);
	char szDay[3]; ZeroMemory(szDay, sizeof szDay);

	switch(idx)
	{
		case OUTPUT_MEALRESULT_OFFICE:
			str.Format("%s", pMealResult->sOffice);
			break;
		case OUTPUT_MEALRESULT_POST:
			str.Format("%s", pMealResult->sPost);
			break; 
		case OUTPUT_MEALRESULT_DATE:
			if (strlen(pMealResult->sDate) == 8)
			{
				strncpy(szYear, &pMealResult->sDate[0], 4);
				strncpy(szMonth, &pMealResult->sDate[4], 2);
				strncpy(szDay, &pMealResult->sDate[6], 2);
				str.Format("%s-%s-%s", szYear, szMonth, szDay);
			}
			break;
		case OUTPUT_MEALRESULT_BREAKFAST_CNT:
			str.Format("%d", pMealResult->nBreakfastCnt);
			break;
		case OUTPUT_MEALRESULT_BREAKFAST_AMT:
			str.Format("%d", pMealResult->nBreakfastAmt);
			break;
		case OUTPUT_MEALRESULT_LUNCH_CNT:
			str.Format("%d", pMealResult->nLunchCnt);
			break;
		case OUTPUT_MEALRESULT_LUNCH_AMT:
			str.Format("%d", pMealResult->nLunchAmt);
			break;
		case OUTPUT_MEALRESULT_DINNER_CNT:
			str.Format("%d", pMealResult->nDinnerCnt);
			break;
		case OUTPUT_MEALRESULT_DINNER_AMT:
			str.Format("%d", pMealResult->nDinnerAmt);
			break;
		case OUTPUT_MEALRESULT_LATESNACK_CNT:
			str.Format("%d", pMealResult->nLatesnackCnt);
			break;
		case OUTPUT_MEALRESULT_LATESNACK_AMT:
			str.Format("%d", pMealResult->nLatesnackAmt);
			break;
		case OUTPUT_MEALRESULT_SNACK_CNT:
			str.Format("%d", pMealResult->nSnackCnt);
			break;
		case OUTPUT_MEALRESULT_SNACK_AMT:
			str.Format("%d", pMealResult->nSnackAmt);
			break;
		case OUTPUT_MEALRESULT_TOTAL_CNT:
			str.Format("%d", pMealResult->nTotalCnt);
			break;
		case OUTPUT_MEALRESULT_TOTAL_AMT:
			str.Format("%d", pMealResult->nTotalAmt);
			break;
	}
	return str;
}

void COutputMealResult::AddResult(OUTPUT_MEALRESULT *pDest, OUTPUT_MEALRESULT *pSrc)
{
	
	pDest->nBreakfastCnt += pSrc->nBreakfastCnt;
	pDest->nBreakfastAmt += pSrc->nBreakfastAmt;
	pDest->nLunchCnt += pSrc->nLunchCnt;
	pDest->nLunchAmt += pSrc->nLunchAmt;
	pDest->nDinnerCnt += pSrc->nDinnerCnt;
	pDest->nDinnerAmt += pSrc->nDinnerAmt;
	pDest->nLatesnackCnt += pSrc->nLatesnackCnt;
	pDest->nLatesnackAmt += pSrc->nLatesnackAmt;
	pDest->nSnackCnt += pSrc->nSnackCnt;
	pDest->nSnackAmt += pSrc->nSnackAmt;
	pDest->nTotalCnt += pSrc->nTotalCnt;
	pDest->nTotalAmt += pSrc->nTotalAmt;

}

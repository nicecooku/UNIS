// OutputMealPersonDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "OutputMealPersonDlg.h"
#include "GridFunc.h"
#include "PrePrintView.h"
#include "OutputconfigDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config sc;

/////////////////////////////////////////////////////////////////////////////
// COutputMealPersonDlg dialog


COutputMealPersonDlg::COutputMealPersonDlg(CWnd* pParent /*=NULL*/)
	: CDialog(COutputMealPersonDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputMealPersonDlg)
	m_sUser = _T("");
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	m_scCdKey = _T("");
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void COutputMealPersonDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputMealPersonDlg)
	DDX_Control(pDX, IDC_CB_USER, m_cbUser);
	DDX_GridControl(pDX, IDC_GR_LIST, m_grList);          
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_CBString(pDX, IDC_CB_USER, m_sUser);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	DDX_Text(pDX, IDC_ED_SEARCH, m_scCdKey);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputMealPersonDlg, CDialog)
	//{{AFX_MSG_MAP(COutputMealPersonDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_EN_CHANGE(IDC_ED_SEARCH, OnChangeEdSearch)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputMealPersonDlg message handlers

BOOL COutputMealPersonDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	CreateDefaultOutputConfig();
	LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

	RefreshListLayout();

	RefreshControls();
	RefreshData();


	if(!LoadGridColumnWidth(m_grList, "COutputMealPersonDlg")) OnBtResetColumn();

	RECT	rc;
	GetWindowRect(&rc);
	frMin.cx = rc.right - rc.left;
	frMin.cy = rc.bottom - rc.top;

	UpdateData(FALSE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputMealPersonDlg::CreateDefaultOutputConfig()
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
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_ID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 100;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_NAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 100;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID);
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

void COutputMealPersonDlg::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "COutputMealPersonDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "COutputMealPersonDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "COutputMealPersonDlg", "0");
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

void COutputMealPersonDlg::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "COutputMealPersonDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "COutputMealPersonDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "COutputMealPersonDlg", str);

}

void COutputMealPersonDlg::RefreshListLayout()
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

void COutputMealPersonDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_MEAL_PERSON));

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_OUTPUT_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTINGS));

	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));

	GetDlgItem(IDC_ST_USER)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_EMPLOYE));
//	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
//	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));


	m_frPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
		.SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_PERIOD));
}

long COutputMealPersonDlg::SetGridColumnProperty(BYTE defIndex)
{
	GridHeadData	gh;

	// 모두 소트가능, 편집 불가능
	gh.fSort = 1; // Sort OK
	gh.nEdit = 0; // Edit NO

	return gh.value;

}

HBRUSH COutputMealPersonDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void COutputMealPersonDlg::OnBtResetColumn() 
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

bool COutputMealPersonDlg::RefreshData(LPCSTR code)
{
	CString strID, strName, str;

	str.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
	((CComboBox*)GetDlgItem(IDC_CB_USER))->AddString(str);

	long nCount = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemCount();
	for(int i=0; i < nCount; i++)
	{
		strID = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(i, EMP_ID);
		strName = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(i, EMP_NAME);
		str.Format("%s : %s", strID, strName);
		((CComboBox*)GetDlgItem(IDC_CB_USER))->AddString(str);
	}

	((CComboBox*)GetDlgItem(IDC_CB_USER))->SetCurSel(0);
	
	UpdateData(FALSE);
	return true;

}

void COutputMealPersonDlg::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "COutputMealPersonDlg");
	CDialog::OnDestroy();

}

void COutputMealPersonDlg::OnBtPrint() 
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

void COutputMealPersonDlg::OnBtFileSave() 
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

void COutputMealPersonDlg::OnBtPaper() 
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

void COutputMealPersonDlg::OnBtOutputConfig() 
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

void COutputMealPersonDlg::OnFilePrint() 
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

void COutputMealPersonDlg::UserBeginPrint(UINT wParam, LONG lParam)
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

void COutputMealPersonDlg::UserPrint(UINT wParam, LONG lParam)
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

//	strTitle.Format("[%s:%s, %s:%s]", 
//		theApp.multiLang->GetTextItem(TDS_BRANCH), m_sOffice.Mid(GetCodeSize(m_sOffice)+3),
//		theApp.multiLang->GetTextItem(TDS_DEPARTMENT), m_sPost.Mid(GetCodeSize(m_sPost)+3));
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

void COutputMealPersonDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}
void COutputMealPersonDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void COutputMealPersonDlg::OnBtSearch() 
{
	BYTE retVal = RSP_ERROR;
	char d_sOffice[SIZE_OFFICE_CODE+1] = {0,};
	char d_sPost[SIZE_POST_CODE+1] = {0,};
	char d_sDate[9] = {0,};
//	char d_sMealType[3] = {0,};
	char d_sName[SIZE_NAME+1] = {0,};
	char d_sUnique[SIZE_UNIQUEID+1] = {0,};
	long d_nMealType = -1;
	long d_nMealPay = 0;
	long d_nMealCount = 0;
	long d_nUid = -1;
	long l_sOffice=0, l_sPost=0, l_sDate=0, l_sMealType = 0, nLen=0;
	long l_sName = 0, l_sUnique = 0;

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
	CString sFrom;
	CString sTemp;

	sFrom = "";
	sFrom += " (SELECT                                                                   ";
	sFrom += " 		  a.C_Office                                                         ";
	sFrom += " 		, a.C_Post                                                           ";
	sFrom += " 		, a.L_UID                                                            ";
	sFrom += " 		, b.C_StatsDate                                                      ";
	sFrom += " 		, b.L_MealType                                                       ";
	sFrom += " 		, SUM(b.L_MealPay) as L_SumMealPay                                   ";
	sFrom += " 		, SUM(b.L_MealCount) as L_SumMealCount                               ";
	sFrom += " 	 FROM  tEnter a, tMealEnter b                                            ";
	sFrom += " 	 WHERE a.C_Date = b.C_Date AND a.C_Time = b.C_Time                       ";
	sFrom += " 	  AND a.L_TID = b.L_TID AND a.L_UID = b.L_UID                            ";
	sFrom += " 	  AND a.L_Result = 0                                                     ";

	sTemp.Format("  AND b.C_StatsDate BETWEEN '%s' AND '%s' ", sPeriod1, sPeriod2);
	sFrom += sTemp;
	if (m_sUser.Left(GetCodeSize(m_sUser)) != "****")
	{
		sTemp.Format("  AND a.L_UID = %s  ", m_sUser.Left(GetCodeSize(m_sUser)));
		sFrom += sTemp;
	}

	sFrom += " 	GROUP BY a.C_Office, a.C_Post, a.L_UID, b.C_StatsDate, b.L_MealType) c   ";
	sFrom += " LEFT OUTER JOIN                                                           ";
	sFrom += " 	tUser d ON c.L_UID = d.L_ID                                              ";

	// 사업장
//	if (m_sOffice.Mid(0,4).Compare("0000"))
//	{
//		
//		sTemp.Format("  AND a.C_Office = '%s'  ", m_sOffice.Left(GetCodeSize(m_sOffice)));
//		sWhere += sTemp;
//	}
//
//	// 부서 
//	if (m_sPost.Mid(0,4).Compare("0000"))
//	{
//		sTemp.Format("  AND a.C_Post = '%s'  ", m_sPost.Left(GetCodeSize(m_sPost)));
//		sWhere += sTemp;
//	}

	sWhere = " ORDER BY c.C_Office, c.C_Post, c.L_UID, c.C_StatsDate, c.L_MealType ";

	retVal = theApp.udb.dbFetchRead(sFrom, 9, sWhere
			, "c.C_Office"			, COL_CHAR	, d_sOffice		, sizeof d_sOffice	, &l_sOffice
			, "c.C_Post"			, COL_CHAR	, d_sPost		, sizeof d_sPost	, &l_sPost
			, "c.L_UID"				, COL_LONG	, &d_nUid		, sizeof LONG		, &nLen
			, "d.C_Name"			, COL_CHAR	, d_sName		, sizeof d_sName	, &l_sName
			, "d.C_Unique"			, COL_CHAR	, d_sUnique		, sizeof d_sUnique	, &l_sUnique
			, "c.C_StatsDate"		, COL_CHAR	, d_sDate		, sizeof d_sDate	, &l_sDate
			, "c.L_MealType"		, COL_LONG	, &d_nMealType	, sizeof LONG		, &nLen
			, "c.L_SumMealPay"		, COL_LONG	, &d_nMealPay	, sizeof LONG		, &nLen
			, "c.L_SumMealCount"	, COL_LONG	, &d_nMealCount	, sizeof LONG		, &nLen
		);

	char sTempOffice[SIZE_OFFICE_CODE+1]; memset(sTempOffice, 0, sizeof(sTempOffice));
	char sTempPost[SIZE_POST_CODE+1]; memset(sTempPost, 0, sizeof(sTempPost));
	long nTempUid = -1;
	char sTempDate[9]; memset(sTempDate, 0, sizeof(sTempDate));
	int nRow = 0, nCol = 0;
	long nDayCount = 0, nDayAmount = 0;
	CString str;
	OUTPUT_MEALPERSON* pMealPerson = NULL;
	CPtrList lstMealPerson;
	OUTPUT_MEALPERSON* pTotResult;
	OUTPUT_MEALPERSON* pAllTotResult;
		

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if (retVal == RSP_OK)
		{

			if (!strcmp(sTempOffice, d_sOffice) && !strcmp(sTempPost, d_sPost) && !strcmp(sTempDate, d_sDate) && nTempUid == d_nUid)
			{
				SetMealInfo(pMealPerson, d_nMealType, d_nMealCount, d_nMealPay);

			}
			else
			{
				if (nRow != 0)
				{
					lstMealPerson.AddTail(pMealPerson);

					AddResult(pTotResult, pMealPerson);
					AddResult(pAllTotResult, pMealPerson);

						
//					if (strcmp(sTempOffice, d_sOffice) || strcmp(sTempPost, d_sPost))
					if (nTempUid != d_nUid)
					{
						lstMealPerson.AddTail(pTotResult);
						// 한줄 띄우기
						pTotResult = new OUTPUT_MEALPERSON; memset(pTotResult, 0, sizeof OUTPUT_MEALPERSON);
						lstMealPerson.AddTail(pTotResult);		
						// 합계
						pTotResult = new OUTPUT_MEALPERSON; memset(pTotResult, 0, sizeof OUTPUT_MEALPERSON);
						strcpy(pTotResult->sName, theApp.multiLang->GetTextItem(TDS_MEAL_TOTAL)); 
					}
				}
				else 
				{
					// 합계
					pTotResult = new OUTPUT_MEALPERSON; memset(pTotResult, 0, sizeof OUTPUT_MEALPERSON);
					strcpy(pTotResult->sName, theApp.multiLang->GetTextItem(TDS_MEAL_TOTAL)); 

					// 총합계
					pAllTotResult = new OUTPUT_MEALPERSON; memset(pAllTotResult, 0, sizeof OUTPUT_MEALPERSON);
					strcpy(pAllTotResult->sName, theApp.multiLang->GetTextItem(TDS_MEAL_ALL_TOTAL)); 
				}
				pMealPerson = new OUTPUT_MEALPERSON; memset(pMealPerson, 0, sizeof(OUTPUT_MEALPERSON));

				strcpy(sTempOffice, d_sOffice);
				strcpy(sTempPost, d_sPost);
				strcpy(sTempDate, d_sDate);
				
				if (nTempUid != d_nUid) 
				{
					GetOfficeName(d_sOffice, pMealPerson->sOffice);
					GetDepartmentName(d_sPost, pMealPerson->sPost);
					strcpy(pMealPerson->sName, d_sName);
					strcpy(pMealPerson->sUnique, d_sUnique);
					pMealPerson->nUid = d_nUid;
				}
				strcpy(pMealPerson->sDate, d_sDate);

				nTempUid = d_nUid;

				SetMealInfo(pMealPerson, d_nMealType, d_nMealCount, d_nMealPay);
				
				nRow++;
			}

		}

	}
	if (nRow > 0)		// 마지막 Row저장
	{
		lstMealPerson.AddTail(pMealPerson);

		AddResult(pTotResult, pMealPerson);
		AddResult(pAllTotResult, pMealPerson);

		lstMealPerson.AddTail(pTotResult);
		// 한줄 띄우기
		pTotResult = new OUTPUT_MEALPERSON; memset(pTotResult, 0, sizeof OUTPUT_MEALPERSON);
		lstMealPerson.AddTail(pTotResult);		
		// 총합계
		lstMealPerson.AddTail(pAllTotResult);
	}

	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wMealResult] Fail to get Meal_Result.!!!");
	}
	BYTE ret = theApp.udb.dbFetchEnd();

//	TRACE1("dbFetchEnd : %d\n", ret);

	POSITION pos;

	pos = lstMealPerson.GetHeadPosition();
	while(pos)
	{
		pMealPerson = (OUTPUT_MEALPERSON*)lstMealPerson.GetNext(pos);
//		if (strlen(pMealPerson->sOffice) == 0 && strlen(pMealPerson->sPost) == 0 && strlen(pMealPerson->sDate) == 0)
		if (strlen(pMealPerson->sName) == 0 && strlen(pMealPerson->sDate) == 0)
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
			str = GetContentString(useContent[idx].nDefIndex, pMealPerson);
			if (nRow < 0) nRow = m_grList.InsertRow(str);
			else m_grList.SetItemText(nRow, nCol++, str);

		}
	}

	while(!lstMealPerson.IsEmpty())
	{
		pMealPerson = (OUTPUT_MEALPERSON*)lstMealPerson.RemoveTail();
		if(pMealPerson != NULL)
		{
			free(pMealPerson);
		}
	}
	m_grList.Invalidate();

}

void COutputMealPersonDlg::GetOfficeName(char *pOfficeCode, char *pOfficeName)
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

void COutputMealPersonDlg::GetDepartmentName(char *pPostCode, char *pPostName)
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

void COutputMealPersonDlg::SetMealInfo(OUTPUT_MEALPERSON *pMealPerson, long nMealType, long nMealCount, long nMealAmount)
{
	switch(nMealType)
	{
	case 0:
		pMealPerson->nBreakfastCnt = nMealCount;
		pMealPerson->nBreakfastAmt = nMealAmount;
		break;
	case 1:
		pMealPerson->nLunchCnt = nMealCount;
		pMealPerson->nLunchAmt = nMealAmount;
		break;
	case 2:
		pMealPerson->nDinnerCnt = nMealCount;
		pMealPerson->nDinnerAmt = nMealAmount;
		break;
	case 3:
		pMealPerson->nLatesnackCnt = nMealCount;
		pMealPerson->nLatesnackAmt = nMealAmount;
		break;
	case 4:
		pMealPerson->nSnackCnt = nMealCount;
		pMealPerson->nSnackAmt = nMealAmount;
		break;
	}
	pMealPerson->nTotalCnt += nMealCount;
	pMealPerson->nTotalAmt += nMealAmount;
}

CString COutputMealPersonDlg::GetContentString(BYTE idx, OUTPUT_MEALPERSON *pMealPerson)
{
	CString str;
	char szYear[5]; memset(szYear, 0, sizeof szYear);
	char szMonth[3]; memset(szMonth, 0, sizeof szMonth);
	char szDay[3]; memset(szDay, 0, sizeof szDay);

	switch(idx)
	{
		case OUTPUT_MEALPERSON_OFFICE:
			str.Format("%s", pMealPerson->sOffice);
			break;
		case OUTPUT_MEALPERSON_POST:
			str.Format("%s", pMealPerson->sPost);
			break; 
		case OUTPUT_MEALPERSON_UID:
			if (pMealPerson->nUid != 0)
			{
				str = Val2Str(pMealPerson->nUid, sc.uidCipher);
			}
			break;
		case OUTPUT_MEALPERSON_NAME:
			str.Format("%s", pMealPerson->sName);
			break;
		case OUTPUT_MEALPERSON_UNIQUE:
			str.Format("%s", pMealPerson->sUnique);
			break;
		case OUTPUT_MEALPERSON_DATE:
			if (strlen(pMealPerson->sDate) == 8)
			{
				strncpy(szYear, &pMealPerson->sDate[0], 4);
				strncpy(szMonth, &pMealPerson->sDate[4], 2);
				strncpy(szDay, &pMealPerson->sDate[6], 2);
				str.Format("%s-%s-%s", szYear, szMonth, szDay);
			}
			break;
		case OUTPUT_MEALPERSON_BREAKFAST_CNT:
			str.Format("%d", pMealPerson->nBreakfastCnt);
			break;
		case OUTPUT_MEALPERSON_BREAKFAST_AMT:
			str.Format("%d", pMealPerson->nBreakfastAmt);
			break;
		case OUTPUT_MEALPERSON_LUNCH_CNT:
			str.Format("%d", pMealPerson->nLunchCnt);
			break;
		case OUTPUT_MEALPERSON_LUNCH_AMT:
			str.Format("%d", pMealPerson->nLunchAmt);
			break;
		case OUTPUT_MEALPERSON_DINNER_CNT:
			str.Format("%d", pMealPerson->nDinnerCnt);
			break;
		case OUTPUT_MEALPERSON_DINNER_AMT:
			str.Format("%d", pMealPerson->nDinnerAmt);
			break;
		case OUTPUT_MEALPERSON_LATESNACK_CNT:
			str.Format("%d", pMealPerson->nLatesnackCnt);
			break;
		case OUTPUT_MEALPERSON_LATESNACK_AMT:
			str.Format("%d", pMealPerson->nLatesnackAmt);
			break;
		case OUTPUT_MEALPERSON_SNACK_CNT:
			str.Format("%d", pMealPerson->nSnackCnt);
			break;
		case OUTPUT_MEALPERSON_SNACK_AMT:
			str.Format("%d", pMealPerson->nSnackAmt);
			break;
		case OUTPUT_MEALPERSON_TOTAL_CNT:
			str.Format("%d", pMealPerson->nTotalCnt);
			break;
		case OUTPUT_MEALPERSON_TOTAL_AMT:
			str.Format("%d", pMealPerson->nTotalAmt);
			break;
	}
	return str;
}

void COutputMealPersonDlg::AddResult(OUTPUT_MEALPERSON *pDest, OUTPUT_MEALPERSON *pSrc)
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

void COutputMealPersonDlg::OnChangeEdSearch() 
{
	// TODO: If this is a RICHEDIT control, the control will not
	// send this notification unless you override the CDialog::OnInitDialog()
	// function and call CRichEditCtrl().SetEventMask()
	// with the ENM_CHANGE flag ORed into the mask.
	
	// TODO: Add your control notification handler code here

	
	
	UpdateData(TRUE);	
	
	int cnt = m_cbUser.GetCount();
	
	CString tmp;
	for (int i = 0; i < cnt; i ++)
	{
		m_cbUser.GetLBText(i, tmp);
		
		if (tmp.Find(m_scCdKey, 0) >=0 )
		{
			m_cbUser.SetCurSel(i);
			break;
		}
	}	
}

BOOL COutputMealPersonDlg::PreTranslateMessage(MSG* pMsg) 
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

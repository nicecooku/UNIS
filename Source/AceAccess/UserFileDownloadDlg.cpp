// UserFileDownloadDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "UserFileDownloadDlg.h"
#include "SyncTerminalDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CUserFileDownloadDlg dialog


CUserFileDownloadDlg::CUserFileDownloadDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CUserFileDownloadDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CUserFileDownloadDlg)
	m_nType = -1;
	m_strFilePath = _T("");
	//}}AFX_DATA_INIT
}


void CUserFileDownloadDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CUserFileDownloadDlg)
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_BT_FIND, m_btFind);
	DDX_Control(pDX, IDC_BT_DOWNLOAD, m_btDownload);
	DDX_CBIndex(pDX, IDC_CB_TYPE, m_nType);
	DDX_Text(pDX, IDC_ED_PATH, m_strFilePath);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CUserFileDownloadDlg, CDialog)
	//{{AFX_MSG_MAP(CUserFileDownloadDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DOWNLOAD, OnBtDownload)
	ON_BN_CLICKED(IDC_BT_FIND, OnBtFind)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUserFileDownloadDlg message handlers

BOOL CUserFileDownloadDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	((CComboBox*)GetDlgItem(IDC_CB_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_TEXT_DEFINED_FILE));
	((CComboBox*)GetDlgItem(IDC_CB_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_BACKGROUND_FILE));
	((CComboBox*)GetDlgItem(IDC_CB_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SUCCESS_VOICE_FILE));
	((CComboBox*)GetDlgItem(IDC_CB_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_FAIL_VOICE_FILE));
	((CComboBox*)GetDlgItem(IDC_CB_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_MOVIE_FILE));

	m_nType = 0;

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CUserFileDownloadDlg::OnDestroy() 
{
	CDialog::OnDestroy();
}

void CUserFileDownloadDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_USERFILE_DOWNLOAD));

	// Text 변경
	GetDlgItem(IDC_BT_DOWNLOAD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEND));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FIND));
	GetDlgItem(IDC_ST_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FILE_TYPE));
	GetDlgItem(IDC_ST_FILE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FILE_PATH));

	// 버턴 번경
	m_btDownload.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btFind.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

HBRUSH CUserFileDownloadDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX)
	{
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CUserFileDownloadDlg::OnBtClose() 
{
	EndDialog(IDCANCEL);
}

void CUserFileDownloadDlg::OnBtDownload() 
{
	UpdateData(TRUE);

	m_strFilePath.MakeLower();

	if(m_nType == 0 && m_strFilePath.Right(4) != ".csv")
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MISMATCH_FILE_TYPE));
		return;
	}
	else if(m_nType == 1 && m_strFilePath.Right(4) != ".jpg")
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MISMATCH_FILE_TYPE));
		return;
	}
	else if(m_nType == 2 && m_strFilePath.Right(4) != ".wav")
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MISMATCH_FILE_TYPE));
		return;
	}
	else if(m_nType == 3 && m_strFilePath.Right(4) != ".wav")
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MISMATCH_FILE_TYPE));
		return;
	}
	else if(m_nType == 4 && m_strFilePath.Right(4) != ".mp4")
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MISMATCH_FILE_TYPE));
		return;
	}

	// 파일 이름 끊어 내기
	CString strFileName;
	int posStart = 0, pos;
	while((pos = m_strFilePath.Find('\\', posStart)) != -1)
	{
		posStart = pos + 1;
	}
	strFileName = m_strFilePath.Mid(posStart);

	if(strFileName.GetLength() > SIZE_FILENAME)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_TOOLONG_FILE_NAME));
		return;
	}
	FILE	*fp = fopen(m_strFilePath, "rb");
	if(fp == NULL)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEOPEN));
		return;
	}

	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strTitle = theApp.multiLang->GetTextItem(TDC_USERFILE_DOWNLOAD);
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_USER_FILE_DOWNLOAD;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.m_fp = fp;
	dlg.m_nFileType = m_nType + 1;
	strcpy(dlg.m_szFileName, strFileName);
	dlg.DoModal();
	fclose(fp);
}

void CUserFileDownloadDlg::OnBtFind() 
{
	UpdateData(TRUE);

	CString strDefExt, strFiles, strFilter;
	if(m_nType == 0)
	{
		strDefExt = "CSV";
		strFiles = "*.csv";
		strFilter = "Text files (*.csv)|*.csv||";
	}
	else if(m_nType == 1)
	{
		strDefExt = "JPG";
		strFiles = "*.jpg";
		strFilter = "Image files (*.jpg)|*.jpg||";
	}
	else if(m_nType == 2)
	{
		strDefExt = "WAV";
		strFiles = "*.wav";
		strFilter = "Sound files (*.wav)|*.wav||";
	}
	else if(m_nType == 3)
	{
		strDefExt = "WAV";
		strFiles = "*.wav";
		strFilter = "Sound files (*.wav)|*.wav||";
	}
	else if(m_nType == 4)
	{
		strDefExt = "MP4";
		strFiles = "*.mp4";
		strFilter = "Movie files (*.mp4)|*.mp4||";
	}
	else return;

	CFileDialog dlg( TRUE, strDefExt, strFiles,
					 OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
					 strFilter, this ) ;

	if (dlg.DoModal() == IDOK)
	{
		m_strFilePath = dlg.GetPathName();
		UpdateData(FALSE);
	}
}


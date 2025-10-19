// LogPictureDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "LogPictureDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CLogPictureDlg dialog


CLogPictureDlg::CLogPictureDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogPictureDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogPictureDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CLogPictureDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogPictureDlg)
	DDX_Control(pDX, IDC_CB_FOLDER, m_cbFolder);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogPictureDlg, CDialog)
	//{{AFX_MSG_MAP(CLogPictureDlg)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogPictureDlg message handlers

BOOL CLogPictureDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

// SetRequiredInputDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetRequiredInputDlg.h"
#include "SetOptionDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetRequiredInputDlg dialog


CSetRequiredInputDlg::CSetRequiredInputDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetRequiredInputDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetRequiredInputDlg)
	m_name = FALSE;
	m_unique = FALSE;
	m_office = FALSE;
	m_post = FALSE;
	m_staff = FALSE;
	m_authority = FALSE;
	m_accessgroup = FALSE;
	m_work = FALSE;
	m_meal = FALSE;
	m_money = FALSE;
	m_phone = FALSE;
	m_email = FALSE;
	m_address = FALSE;
	//}}AFX_DATA_INIT
}


void CSetRequiredInputDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetRequiredInputDlg)
	DDX_Check(pDX, IDC_CH_NAME, m_name);
	DDX_Check(pDX, IDC_CH_UNIQUE, m_unique);
	DDX_Check(pDX, IDC_CH_OFFICE, m_office);
	DDX_Check(pDX, IDC_CH_POST, m_post);
	DDX_Check(pDX, IDC_CH_STAFF, m_staff);
	DDX_Check(pDX, IDC_CH_AUTHORITY, m_authority);
	DDX_Check(pDX, IDC_CH_ACCESSGROUP, m_accessgroup);
	DDX_Check(pDX, IDC_CH_WORK, m_work);
	DDX_Check(pDX, IDC_CH_MEAL, m_meal);
	DDX_Check(pDX, IDC_CH_MONEY, m_money);
	DDX_Check(pDX, IDC_CH_PHONE, m_phone);
	DDX_Check(pDX, IDC_CH_EMAIL, m_email);
	DDX_Check(pDX, IDC_CH_ADDRESS, m_address);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetRequiredInputDlg, CDialog)
	//{{AFX_MSG_MAP(CSetRequiredInputDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetRequiredInputDlg message handlers

BOOL CSetRequiredInputDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	((CSetOptionDlg*)pDlg)->pTabDlg[SET_OPTION_REQUIREDINPUT] = this;

	RefreshControls();

	GetRequiredInputConfig();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSetRequiredInputDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	
	// TODO: Change any attributes of the DC here
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX)
	{
		pDC->SetBkMode(TRANSPARENT);
		hbr = theApp.dlgBkBrush;
  	}

	// TODO: Return a different brush if the default is not desired
	return hbr;
}

BOOL CSetRequiredInputDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if (pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE;

	return CDialog::PreTranslateMessage(pMsg);
}

void CSetRequiredInputDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_REQUIRED_INPUT));

	GetDlgItem(IDC_FR_EMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_REQUIRED_INPUT));

	GetDlgItem(IDC_CH_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_CH_UNIQUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNIQUEID));
	GetDlgItem(IDC_CH_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_CH_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));
	GetDlgItem(IDC_CH_STAFF)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE));
	GetDlgItem(IDC_CH_AUTHORITY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHORITY));
	GetDlgItem(IDC_CH_ACCESSGROUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
	GetDlgItem(IDC_CH_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE_TA));
	GetDlgItem(IDC_CH_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE_MEAL));
	GetDlgItem(IDC_CH_MONEY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL));
	GetDlgItem(IDC_CH_PHONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PHONE));
	GetDlgItem(IDC_CH_EMAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EMAIL));
	GetDlgItem(IDC_CH_ADDRESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADDRESS));

	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
}

bool CSetRequiredInputDlg::GetRequiredInputConfig()
{
	bool bResult = true;

	BYTE retVal = RSP_ERROR;

	long d_column = 0;		long l_column = 0;
	long d_required = 0;	long l_required = 0;

	/** Query: 572 **/
	retVal = theApp.udb.dbFetchRead("tRequiredInput", 2, ""
			, "L_Column"	, COL_LONG	, &d_column		, sizeof LONG	, &l_column
			, "L_Required"	, COL_LONG	, &d_required	, sizeof LONG	, &l_required
		);
	while (retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if (retVal == RSP_OK)
		{
			if (d_required == 1)
			{
				switch (d_column)
				{
				case REQUIRED_INPUT_NAME:
					m_name = true;
					break;
				case REQUIRED_INPUT_UNIQUE:
					m_unique = true;
					break;
				case REQUIRED_INPUT_OFFICE:
					m_office = true;
					break;
				case REQUIRED_INPUT_POST:
					m_post = true;
					break;
				case REQUIRED_INPUT_STAFF:
					m_staff = true;
					break;
				case REQUIRED_INPUT_AUTHORITY:
					m_authority = true;
					break;
				case REQUIRED_INPUT_ACCESSGROUP:
					m_accessgroup = true;
					break;
				case REQUIRED_INPUT_WORK:
					m_work = true;
					break;
				case REQUIRED_INPUT_MEAL:
					m_meal = true;
					break;
				case REQUIRED_INPUT_MONEY:
					m_money = true;
					break;
				case REQUIRED_INPUT_PHONE:
					m_phone = true;
					break;
				case REQUIRED_INPUT_EMAIL:
					m_email = true;
					break;
				case REQUIRED_INPUT_ADDRESS:
					m_address = true;
					break;
				default:
					break;
				}
			}
		}
	}
	theApp.udb.dbFetchEnd();
	if (retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tRequiredInput] Fail to get Required Input.!!!");
		bResult = false;
	}

	UpdateData(FALSE);

	return bResult;
}

bool CSetRequiredInputDlg::SetRequiredInputConfig()
{
	bool bResult = true;

	BYTE retVal = RSP_ERROR;
	CString sMsg("");

	/** Query: 573 **/
	retVal = theApp.udb.dbRecordDelete("tRequiredInput", "");
	if (retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tRequiredInput] Fail to delete Required Input.!!!");
		bResult = false;
	}

	UpdateData(TRUE);

	if (bResult)
	{
		long d_column = 0;
		long d_required = 1;

		if (m_name)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_NAME))
			{
				bResult = false;
			}
		}

		if (m_unique)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_UNIQUE))
			{
				bResult = false;
			}
		}
		
		if (m_office)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_OFFICE))
			{
				bResult = false;
			}
		}
		
		if (m_post)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_POST))
			{
				bResult = false;
			}
		}
		
		if (m_staff)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_STAFF))
			{
				bResult = false;
			}
		}
		
		if (m_authority)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_AUTHORITY))
			{
				bResult = false;
			}
		}
		
		if (m_accessgroup)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_ACCESSGROUP))
			{
				bResult = false;
			}
		}
		
		if (m_work)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_WORK))
			{
				bResult = false;
			}
		}
		
		if (m_meal)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_MEAL))
			{
				bResult = false;
			}
		}
		
		if (m_money)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_MONEY))
			{
				bResult = false;
			}
		}
		
		if (m_phone)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_PHONE))
			{
				bResult = false;
			}
		}
		
		if (m_email)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_EMAIL))
			{
				bResult = false;
			}
		}
		
		if (m_address)
		{
			if (!WriteRequiredInput(REQUIRED_INPUT_ADDRESS))
			{
				bResult = false;
			}
		}

		if (!bResult)
		{
			theApp.udb.ErrorMessage("[W:tRequiredInput] Fail to write Required Input.!!!");
		}
	}
	
	return bResult;
}

bool CSetRequiredInputDlg::WriteRequiredInput(long nType)
{
	bool bResult = true;

	BYTE retVal = RSP_ERROR;

	long d_column = nType;
	long d_required = 1;

	/** Query: 574 **/
	retVal = theApp.udb.dbRecordWrite("tRequiredInput", 2
			, "L_Column"	, COL_LONG	, &d_column		, sizeof LONG	
			, "L_Required"	, COL_LONG	, &d_required	, sizeof LONG
		);
	if (retVal != RSP_OK)
	{
		bResult = false;
	}

	return bResult;
}

void CSetRequiredInputDlg::OnBtModify() 
{
	// TODO: Add your control notification handler code here
	SetRequiredInputConfig();

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));

	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONFIG, JOB_PROC_MODIFY, theApp.multiLang->GetTextItem(TDS_SET_REQUIRED_INPUT));
	
	pDlg = (CSetOptionDlg*)GetParent()->GetParent();
	pDlg->SendMessage(WM_COMMAND, WM_DESTROY, 0);
}

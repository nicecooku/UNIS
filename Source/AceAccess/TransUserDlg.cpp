
// TransUserDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "TransUserDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CTransUserDlg dialog


CTransUserDlg::CTransUserDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CTransUserDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CTransUserDlg)
	//}}AFX_DATA_INIT
}


void CTransUserDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CTransUserDlg)
	DDX_Control(pDX, IDC_BT_TRANS, m_btTrans);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CTransUserDlg, CDialog)
	//{{AFX_MSG_MAP(CTransUserDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_TRANS, OnBtTrans)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

#define ktx_trans_user	"Trans user to Branch"
/////////////////////////////////////////////////////////////////////////////
// CTransUserDlg message handlers

BOOL CTransUserDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 85); // Check Column
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 180); // Check Column
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 60);
	m_lcList.SetRowHeight(16);

	RefreshControls();
	RefreshData();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CTransUserDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(ktx_trans_user);

	// Text 변경
	GetDlgItem(IDC_BT_TRANS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	// 버턴 번경
	m_btTrans.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

bool CTransUserDlg::RefreshData(LPCSTR code)
{
	// Center  정보 표시
	char d_code[SIZE_VAR_CODE30+1];
	char d_name[SIZE_NAME+1];
	long nItem = 0;
	DWORD	dwLen;

	CString str, strQ;
	strQ.Format(" where c_code <> '%s' order by C_Code", NONE_DEFINED);
	BYTE retVal = theApp.udb.dbFetchRead("cOffice", 2, strQ,
		"C_Code", COL_VCHAR, d_code, sizeof d_code, &dwLen,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &dwLen);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lcList.InsertItem(nItem, ""); // 선택마크
			m_lcList.SetItemText(nItem, 1, d_code);
			m_lcList.SetItemText(nItem, 2, d_name);
			nItem++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:cOffice] Fail to get Branch Info.!!!");
	}
	theApp.udb.dbFetchEnd();

	UpdateData(FALSE);
	return true;
}

void CTransUserDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CTransUserDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CTransUserDlg::OnBtTrans() 
{
	UpdateData(TRUE);

	bool bResult = true;

	CString strBranchCode;
	int nCount = m_lcList.GetItemCount();
	int nItem;
	for(nItem=0; nItem < nCount; nItem++)
	{
		m_lcList.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);

		if(m_lcList.GetCheck(nItem)) // 선택된 브렌치로(실제 센터찾아서) 사용자 전송
		{
			strBranchCode = m_lcList.GetItemText(nItem, 1);
			if(TransSelectedUserToBranch(strBranchCode))
			{
				m_lcList.SetItemText(nItem, 3, theApp.multiLang->GetTextItem(TDS_SUCCESS));
			}
			else
			{
				bResult = false;
				m_lcList.SetItemText(nItem, 3, theApp.multiLang->GetTextItem(TDS_FAIL));
				break;
			}
		}
	}
	if(bResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS));
	}
	UpdateData(FALSE);
}

bool CTransUserDlg::TransSelectedUserToBranch(LPCSTR strBranch)
{
	bool bResult = true;
// 1. 해당 Branch 소속 센터 찾음
// 2. 모든 선택된 사용자에 대해 해당 브렌치 이용자로 등록(iUserBranch에 추가)
// 3. 소속 센터로 사용자 지정 다운로드 예약

	// 해당 Branch-Center 찾음
	CString strQ;
	BYTE	retVal;
	char	szCenter[SIZE_VAR_CODE30+1] ={0,};
	long	len;

	strQ.Format("where C_Code = '%s'", strBranch);
	retVal = theApp.udb.dbRecordRead("cOffice", 1, strQ,
					"C_CenterCode", COL_VCHAR, szCenter, sizeof(szCenter), &len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:cOffice] Fail to get Center_Code with Branch_Code.!!!");
		return false;
	}

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	long uid, nid;
	CListCtrlView *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		if(pList->GetCheck(nItem))
		{
			uid = atol(pList->GetItemText(nItem, EMP_ID));
			if(uid > 0)
			{
				// 2. 모든 선택된 사용자에 대해 해당 브렌치 사용자로 등록(iUserBranch에 추가)
				strQ.Format("where L_Uid = %d and C_BranchCode = '%s'", uid, strBranch);
				retVal = theApp.udb.dbRecordRead("iUserBranch", 1, strQ,
								"L_UID", COL_LONG, &nid, sizeof(LONG), &len);
				if(retVal == RSP_OK) // 있으면 Center로 지정만 보냄
				{
					if(!InsertDownloadInfo(theApp.udb, szCenter, strBranch, JOB_CLASS_EMPLOYE, JOB_PROC_SETTING, uid))
					{
						AfxMessageBox("Fail to insert DownloadInfo.!!!");
						bResult = false;
						break;
					}
				}
				else if(retVal == RSP_NODATA) // 없으면 추가하고 Center로 지정 보냄
				{
					retVal = theApp.udb.dbRecordWrite("iUserBranch", 2, 
								"L_UID", COL_LONG, &uid, sizeof(LONG),
								"C_BranchCode", COL_VCHAR, strBranch, strlen(strBranch));
					if(retVal == RSP_OK)
					{
						if(!InsertDownloadInfo(theApp.udb, szCenter, strBranch, JOB_CLASS_EMPLOYE, JOB_PROC_SETTING, uid))
						{
							AfxMessageBox("Fail to insert DownloadInfo.!!!");
							bResult = false;
							break;
						}
					}
					else
					{
						bResult = false;
						theApp.udb.ErrorMessage("[W:iUserBranch] Fail to write User Branch.!!!");
						break;
					}
				}
				else
				{
					bResult = false;
					theApp.udb.ErrorMessage("[R:iUserBranch] Fail to get User Branch.!!!");
					break;
				}
			}
		}
	}
	if(bResult)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

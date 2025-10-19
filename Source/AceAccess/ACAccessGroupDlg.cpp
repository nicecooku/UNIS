// SetAccessGroupDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ACAccessGroupDlg.h"
#include "ViewAccess.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/*
#define LEN_CODE		4
#define LEN_NAME		30
#define LEN_TIMEZONE	8
#define LEN_REMARK		255
*/
/////////////////////////////////////////////////////////////////////////////
// CACAccessGroupDlg dialog

CACAccessGroupDlg::CACAccessGroupDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CACAccessGroupDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CACAccessGroupDlg)
	m_strCode = _T("");
	m_strCodeName = _T("");
	//}}AFX_DATA_INIT
}


void CACAccessGroupDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CACAccessGroupDlg)
	DDX_Control(pDX, IDC_LIST_SETTIME, m_lstTime);
	DDX_Control(pDX, IDC_LIST_SETAREA, m_lstArea);
	DDX_Control(pDX, IDC_CB_CODE, m_cbCode);
	DDX_CBString(pDX, IDC_CB_CODE, m_strCode);
	DDX_Text(pDX, IDC_ED_NAME, m_strCodeName);
//	DDX_Control(pDX, IDC_FRAME_SETTIME, m_frmSetTime);
//	DDX_Control(pDX, IDC_FRAME_SETAREA, m_frmSetArea);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CACAccessGroupDlg, CDialog)
	//{{AFX_MSG_MAP(CACAccessGroupDlg)
	ON_CBN_SELCHANGE(IDC_CB_CODE, OnSelchangeCbCode)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CACAccessGroupDlg message handlers
void CACAccessGroupDlg::RefreshControls()	//by_sohn_20080710
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSGROUP));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_FRAME_SETTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSTIME));
	GetDlgItem(IDC_FRAME_SETAREA)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSAREA));
}

BOOL CACAccessGroupDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	
	// TODO: Add extra initialization here
	m_cbCode.LimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);

	m_lstTime.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstTime.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstTime.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
	m_lstTime.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 150);

	m_lstArea.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstArea.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstArea.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
	m_lstArea.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 120);
	for(int i=0; i < MAX_ACU_DOOR; i ++)
	{
		CString str;
		str.Format("%s%d %s", theApp.multiLang->GetTextItem(TDS_DOOR), i+1, theApp.multiLang->GetTextItem(TDS_ACCESSTIME));
		m_lstArea.InsertColumn(3+i, str, LVCFMT_LEFT, 130);
	}
	
	
	DWORD	dwLen, retVal;
	char	d_Code[SIZE_CODE4+1]={0,};
	long	d_Id = 0;
	char    d_Name[SIZE_NAME+1] = {0,};
	char	d_AccessTimeCode[MAX_ACU_DOOR][SIZE_CODE4+1]={0,};
	char    d_AccessTimeName[SIZE_NAME+1] = {0,};

	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));

	char szQuery[1024];
	/*
	sprintf(szQuery, "where C_Code = '%s'", m_strCode.GetBuffer(0));
	BYTE retVal = theApp.udb.dbRecordRead("cAccessGroup", 1, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);
	*/

	sprintf(szQuery, "ORDER BY C_Code");
	retVal = theApp.udb.dbFetchRead("cAccessGroup", 2, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen);

	if(RSP_OK == retVal)
	{
		int i = 0;
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
				m_cbCode.AddString(d_Code);
		}
	}
	theApp.udb.dbFetchEnd();

	sprintf(szQuery, "ORDER BY C_Code");
	retVal = theApp.udb.dbFetchRead("cAccessTime", 2, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen);

	if(RSP_OK == retVal)
	{
		int i = 0;
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) != 0)
			{
				m_lstTime.InsertItem(i, "");
				m_lstTime.SetItemText(i, 1, d_Code);
				m_lstTime.SetItemText(i++, 2, d_Name);

			}
		}
	}
	theApp.udb.dbFetchEnd();

	CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);

	retVal = theApp.udb.dbFetchRead("cAccessArea", 6, "order by C_Code",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"C_AccessTime", COL_CHAR, &d_AccessTimeCode[0], sizeof d_AccessTimeCode[0], &dwLen,
		"C_AccessTime2", COL_CHAR, &d_AccessTimeCode[1], sizeof d_AccessTimeCode[1], &dwLen,
		"C_AccessTime3", COL_CHAR, &d_AccessTimeCode[2], sizeof d_AccessTimeCode[2], &dwLen,
		"C_AccessTime4", COL_CHAR, &d_AccessTimeCode[3], sizeof d_AccessTimeCode[3], &dwLen);

	if(RSP_OK == retVal)
	{
		int i = 0;
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) != 0)
			{
				m_lstArea.InsertItem(i, "");
				m_lstArea.SetItemText(i, 1, d_Code);
				m_lstArea.SetItemText(i, 2, d_Name);
				for(int j = 0; j < MAX_ACU_DOOR; j ++)
				{
					CString strText;
					if(strlen(d_AccessTimeCode[j]) == 0 || strncmp(d_AccessTimeCode[j], NONE_DEFINED, SIZE_CODE4) == 0)
						strText.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
					else
					{
						CString strAccessTimeCode(d_AccessTimeCode[j]);
						CString strAccessTimeName;
						int nItem = pView->m_tabCtrl.m_tab2->GetListItemWithCode(d_AccessTimeCode[j], 2, strAccessTimeName);
						if(nItem >= 0)
							strText.Format("%s : %s", strAccessTimeCode, strAccessTimeName);
						else
							strText.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));

						//strText.Format("%s : %s", d_AccessTimeCode, d_AccessTimeName);
					}
					m_lstArea.SetItemText(i, 3+j, strText);
				}
				i++;
			}
		}
	}
	theApp.udb.dbFetchEnd();

	/*
	sprintf(szQuery, "where a.C_Code=b.C_Code ORDER BY a.C_Code");
	retVal = theApp.udb.dbFetchRead("cAccessArea a, cAccessTime b", 4, szQuery,
		"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"a.C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"a.C_AccessTime", COL_CHAR, d_AccessTimeCode, sizeof d_AccessTimeCode, &dwLen,
		"b.C_Name", COL_VCHAR, d_AccessTimeName, sizeof d_AccessTimeName, &dwLen);

	if(RSP_OK == retVal)
	{
		int i = 0;
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) != 0)
			{
				m_lstArea.InsertItem(i, "");
				m_lstArea.SetItemText(i, 1, d_Code);
				m_lstArea.SetItemText(i, 2, d_Name);
				CString strText;
				if(strlen(d_AccessTimeCode) == 0 || strncmp(d_AccessTimeCode, NONE_DEFINED, SIZE_CODE4) == 0)
					strText.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
				else
					strText.Format("%s : %s", d_AccessTimeCode, d_AccessTimeName);
				m_lstArea.SetItemText(i++, 3, strText);
			}
		}
		theApp.udb.dbFetchEnd();
	}
	*/

	/*
	m_frmSetTime.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(SS_CENTER);

	m_frmSetArea.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(SS_CENTER);
	*/

	SetColorButton();		// insert by kkk

	UpdateData(FALSE);
	OnSelchangeCbCode();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CACAccessGroupDlg::OnSelchangeCbCode() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	DWORD dwLen, retVal;
	long d_Type = 0;
	char d_Code[SIZE_CODE4+1]={0,};
	char d_Name[SIZE_NAME+1]={0,};
	char d_Remark[SIZE_REMARK+1]={0,};
//	char d_AccessTimeCode[SIZE_CODE4+1]={0,};
//	char d_AccessTimeName[SIZE_NAME+1] = {0,};

	char szCode[SIZE_CODE4+1] = {0,};

	for(int i = 0; i < m_lstTime.GetItemCount(); i ++)
		m_lstTime.SetCheck(i , FALSE);
	for(i = 0; i < m_lstArea.GetItemCount(); i ++)
		m_lstArea.SetCheck(i , FALSE);

	char szQuery[1025];
	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);
	sprintf(szQuery, "where C_Code = '%s'", szCode);
	retVal = theApp.udb.dbRecordRead("cAccessGroup", 1, szQuery,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen);

	if(RSP_OK == retVal)
	{
		m_strCodeName = d_Name;
		m_strCode = szCode;
		UpdateData(FALSE);

		retVal = theApp.udb.dbFetchRead("iAccessGroup", 2, szQuery,
			"L_Type", COL_LONG, &d_Type, sizeof LONG, &dwLen,
			"C_AccessCode", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

		if(RSP_OK == retVal)
		{
			int i = 0;
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				for(int i = 0; i < m_lstTime.GetItemCount(); i ++)
				{
					char szCode[SIZE_CODE4+1] = {0,};
					m_lstTime.GetItemText(i, 1, szCode, sizeof szCode);
					if(strncmp(szCode, d_Code, SIZE_CODE4) == 0 && d_Type == 0)
					{
						m_lstTime.SetCheck(i, TRUE);
					}
				}
				for(i = 0; i < m_lstArea.GetItemCount(); i ++)
				{
					char szCode[SIZE_CODE4+1] = {0,};
					m_lstArea.GetItemText(i, 1, szCode, sizeof szCode);
					if(strncmp(szCode, d_Code, SIZE_CODE4) == 0 && d_Type == 1)
					{
						m_lstArea.SetCheck(i, TRUE);
						m_lstArea.SetItemData(i, 1);
					}
					else
					{
						m_lstArea.SetItemData(i, 0);
					}
				}
			}
		}
		theApp.udb.dbFetchEnd();
	}
}

void CACAccessGroupDlg::OnOK() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	DWORD dwLen;
	char d_Code[SIZE_CODE4+1]={0,};
	char d_AccessCode[SIZE_CODE4+1]={0,};
	char d_Name[SIZE_NAME+1]={0,};
	long d_Flag = 1;
	char d_Remark[255]={0,};
	long d_Type = 0;

	if (!CheckCodeAndName(GetDlgItem(IDC_CB_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;
	
	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));

	char szQuery[1024];
	sprintf(szQuery, "where C_Code = '%s'", m_strCode.GetBuffer(0));

	BYTE retVal = theApp.udb.dbRecordRead("cAccessGroup", 1, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	bool bResult = true;
	
	if(RSP_OK == retVal)
	{
		// Update
		retVal = theApp.udb.dbRecordUpdate("cAccessGroup", 3, szQuery,
						"C_Name", COL_VCHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"C_Remark", COL_VCHAR, d_Remark, strlen(d_Remark));

	}
	else
	{
		// Insert
		retVal = theApp.udb.dbRecordWrite("cAccessGroup", 4,
						"C_Code", COL_CHAR, d_Code, strlen(d_Code),
						"C_Name", COL_VCHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"C_Remark", COL_VCHAR, d_Remark, strlen(d_Remark));
	}

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W|U:cAccessGroup] Fail to Regist Access Group");
		bResult = false;
	}

	long	tid, len;
	POSITION pos;
	CPtrList lstTerminal;
	lstTerminal.RemoveAll();

	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbRecordDelete("iAccessGroup", szQuery);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:iAccessGroup] Fail to Delete Access Group");
			bResult = false;
		}

		for(int i = 0; i < m_lstArea.GetItemCount(); i ++)
		{
			m_lstArea.GetItemText(i, 1, d_AccessCode, sizeof d_AccessCode);
			d_Type = 1; // Access Area
			if(m_lstArea.GetCheck(i))
			{
				BYTE retVal = theApp.udb.dbRecordWrite("iAccessGroup", 3,
								"C_Code", COL_CHAR, d_Code, strlen(d_Code),
								"L_Type", COL_LONG, &d_Type, sizeof LONG,
								"C_AccessCode", COL_CHAR, d_AccessCode, strlen(d_AccessCode));
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[W:iAccessGroup] Fail to Insert Access Group");
					bResult = false;
					break;
				}
				
				if(m_lstArea.GetItemData(i) == 0) // 출입구역 그룹에 추가 ==> 해당구역 소속 단말기 변경
				{
					// 해당 지역에 대한 단말기 번호 저장해둠(종합하여 변경단말기 자동 다운로드 처리함)
					CString	strQ;
					strQ.Format("where C_Code = '%s'", d_AccessCode);
					retVal = theApp.udb.dbFetchRead("iAccessArea", 1, strQ,
								"L_TID", COL_LONG, &tid, sizeof tid, &len);
					while(retVal == RSP_OK)
					{
						retVal = theApp.udb.dbFetchGet();
						if(retVal == RSP_OK)
						{
							pos = lstTerminal.GetHeadPosition();
							for(;pos != NULL;)
							{
								if(tid == (long)lstTerminal.GetAt(pos))
								{
									break;
								}
								lstTerminal.GetNext(pos);
							}
							if(pos == NULL) lstTerminal.AddTail((void*)tid);
						}
					}
					if(retVal == RSP_ERROR)
					{
						theApp.udb.ErrorMessage("[FR:iAccessArea] Fail to set Access Group.!!!");
						bResult = false;
					}
					theApp.udb.dbFetchEnd();
				}
			}
			else // NoCheck
			{
				if(m_lstArea.GetItemData(i) == 1) // 출입구역 그룹에서 제외 ==> 해당구역 소속 단말기 변경
				{
					// 해당 지역에 대한 단말기 번호 저장해둠(종합하여 변경단말기 자동 다운로드 처리함)
					CString	strQ;
					strQ.Format("where C_Code = '%s'", d_AccessCode);
					retVal = theApp.udb.dbFetchRead("iAccessArea", 1, strQ,
								"L_TID", COL_LONG, &tid, sizeof tid, &len);
					while(retVal == RSP_OK)
					{
						retVal = theApp.udb.dbFetchGet();
						if(retVal == RSP_OK)
						{
							pos = lstTerminal.GetHeadPosition();
							for(;pos != NULL;)
							{
								if(tid == (long)lstTerminal.GetAt(pos))
								{
									break;
								}
								lstTerminal.GetNext(pos);
							}
							if(pos == NULL) lstTerminal.AddTail((void*)tid);
						}
					}
					if(retVal == RSP_ERROR)
					{
						theApp.udb.ErrorMessage("[FR:iAccessArea] Fail to set Access Group.!!!");
						bResult = false;
					}
					theApp.udb.dbFetchEnd();
				}
			}
		}
	}	

	if(bResult) // All Process OK
	{
		CreateCodeNameList(sc.listAccess, "cAccessGroup");
		CreateRestrictAccessGroupList(sc.listAccess);			//hwang: 20150126 권한관리자가 출입그룹 추가시 기존 AdminRestrict가 초기화 되는 현상때문에 추가함.
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
		else Sleep(100);
		CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);
		pView->m_tabCtrl.m_tab4->InitializeData();
		BroadcastClientModify(JOB_CLASS_ACCESS, JOB_PROC_MODIFY, d_Code, 0, 0);
		pos = lstTerminal.GetHeadPosition();
		for(;pos != NULL;)
		{
			tid = (long)lstTerminal.GetAt(pos);
			// 출입 권한에 변경있는 단말기는 모두 자동 다운로드 통보
			InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, tid, NONE_DEFINED, NONE_DEFINED);
			lstTerminal.GetNext(pos);
		}
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}

	lstTerminal.RemoveAll();

	CDialog::OnOK();
}


void CACAccessGroupDlg::SetColorButton()
{
	VERIFY(m_btnOk.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCancel.Attach(IDCANCEL, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CACAccessGroupDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}
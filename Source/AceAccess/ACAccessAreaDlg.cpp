// SetAccessArea.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "GlobalFunc.h"
#include "../common/UDBClient/UDBClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "ACAccessAreaDlg.h"
#include "ViewAccess.h"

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
// CACAccessAreaDlg dialog


CACAccessAreaDlg::CACAccessAreaDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CACAccessAreaDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CACAccessAreaDlg)
	m_strCodeName = _T("");
	m_strCode = _T("");
	m_strAccessTime = _T("");
	m_strAccessTime2 = _T("");
	m_strAccessTime3 = _T("");
	m_strAccessTime4 = _T("");
	//}}AFX_DATA_INIT
}

void CACAccessAreaDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CACAccessAreaDlg)
	DDX_Control(pDX, IDC_CB_CODE, m_cbCode);
	DDX_Control(pDX, IDC_LIST_TERMINAL, m_lstTerminal);
	DDX_Text(pDX, IDC_ED_NAME, m_strCodeName);
	DDX_CBString(pDX, IDC_CB_CODE, m_strCode);
	DDX_CBString(pDX, IDC_CB_ACCESS_TIME, m_strAccessTime);
	DDX_CBString(pDX, IDC_CB_ACCESS_TIME2, m_strAccessTime2);
	DDX_CBString(pDX, IDC_CB_ACCESS_TIME3, m_strAccessTime3);
	DDX_CBString(pDX, IDC_CB_ACCESS_TIME4, m_strAccessTime4);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CACAccessAreaDlg, CDialog)
	//{{AFX_MSG_MAP(CACAccessAreaDlg)
	ON_CBN_SELCHANGE(IDC_CB_CODE, OnSelchangeCbCode)
	ON_WM_CTLCOLOR()
	ON_NOTIFY(NM_CLICK, IDC_LIST_TERMINAL, OnClickListTerminal)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LIST_TERMINAL, OnItemchangedListTerminal)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CACAccessAreaDlg message handlers
void CACAccessAreaDlg::RefreshControls()	//by_sohn_20080710
{
	
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSAREA));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_FRAME_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADD_TERMINAL));
	GetDlgItem(IDC_ST_ACCESSTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSTIME));

	char szTemp[128];
	for(int i = 0; i < 4; i ++)
	{
		// 4 Doors
		sprintf(szTemp, "%s %d", theApp.multiLang->GetTextItem(TDS_DOOR), i+1);
		GetDlgItem(IDC_ST_ACCESS_TIME+i)->SetWindowText(szTemp);
	}
}

BOOL CACAccessAreaDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	
	// TODO: Add extra initialization here
	m_cbCode.LimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);

	m_lstTerminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstTerminal.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstTerminal.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
	m_lstTerminal.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 130);
	m_lstTerminal.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_ACCESSAREA), LVCFMT_LEFT, 130);

	//m_lstTerminal.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_ACCESSTIME), LVCFMT_LEFT, 70);

	m_lstTerminal.m_szListName = "Access Area";
	
	DWORD	dwLen, retVal;
	char	d_Code[SIZE_OFFICE_CODE+1]={0,};
	long	d_Id = 0;
	char    d_Name[SIZE_NAME+1] = {0,};

	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));

	/*
	sprintf(szQuery, "where C_Code = '%s'", m_strCode.GetBuffer(0));
	BYTE retVal = theApp.udb.dbRecordRead("cAccessArea", 1, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);
	*/

	retVal = theApp.udb.dbFetchRead("cAccessArea", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == retVal)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Code, NONE_DEFINED) != 0)
				m_cbCode.AddString(d_Code);
		}
	}
	theApp.udb.dbFetchEnd();

	/*
	m_frmSet.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(SS_CENTER);
	*/

	GetCodeNameToComboWithNoneDefine(GetDlgItem(IDC_CB_ACCESS_TIME), theApp.udb, "cAccessTime");
	GetCodeNameToComboWithNoneDefine(GetDlgItem(IDC_CB_ACCESS_TIME2), theApp.udb, "cAccessTime");
	GetCodeNameToComboWithNoneDefine(GetDlgItem(IDC_CB_ACCESS_TIME3), theApp.udb, "cAccessTime");
	GetCodeNameToComboWithNoneDefine(GetDlgItem(IDC_CB_ACCESS_TIME4), theApp.udb, "cAccessTime");
	m_strAccessTime = NONE_DEFINED;	
	m_strAccessTime2 = NONE_DEFINED;	
	m_strAccessTime3 = NONE_DEFINED;	
	m_strAccessTime4 = NONE_DEFINED;	

	SetColorButton();		// insert by kkk
	
	UpdateData(FALSE);
	
	OnSelchangeCbCode();
	//m_lstTerminal.SetItemState(0, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CACAccessAreaDlg::OnSelchangeCbCode() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	DWORD dwLen, retVal;
	long d_Id = 0;
	char d_Name[SIZE_NAME+1]={0,};
	char d_Holiday[SIZE_CODE4+1]={0,};
	char d_TimezoneCode[SIZE_TIMEZONE][SIZE_CODE4+1]={0,};
	char d_Remark[SIZE_REMARK+1]={0,};
	char d_AccessTimeCode[MAX_ACU_DOOR][SIZE_CODE4+1] = {0,};
	//char d_AccessTimeName[SIZE_NAME+1] = {0,};
	CString strAccessTimeName;
	char d_Timezone[SIZE_TIMEZONE+1]={0,};
	char szCode[SIZE_CODE4+1] = {0,};
	char szQuery[1025];

	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);
	MakeTerminalList(szCode); // Terminal List 갱신

	for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
		m_lstTerminal.SetCheck(i , FALSE);

	CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);

	//sprintf(szQuery, "where a.C_Code = '%s' and a.C_AccessTime = b.C_Code", szCode);
	sprintf(szQuery, "where C_Code = '%s'", szCode);

	/*
	retVal = theApp.udb.dbRecordRead("cAccessArea a, cAccessTime b", 3, szQuery,
		"a.C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"a.C_AccessTime", COL_CHAR, d_AccessTimeCode, sizeof d_AccessTimeCode, &dwLen,
		"b.C_Name", COL_VCHAR, d_AccessTimeName, sizeof d_AccessTimeName, &dwLen);
	*/
	retVal = theApp.udb.dbRecordRead("cAccessArea", 5, szQuery,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"C_AccessTime", COL_CHAR, d_AccessTimeCode[0], sizeof d_AccessTimeCode, &dwLen,
		"C_AccessTime2", COL_CHAR, d_AccessTimeCode[1], sizeof d_AccessTimeCode, &dwLen,
		"C_AccessTime3", COL_CHAR, d_AccessTimeCode[2], sizeof d_AccessTimeCode, &dwLen,
		"C_AccessTime4", COL_CHAR, d_AccessTimeCode[3], sizeof d_AccessTimeCode, &dwLen);

	if(RSP_OK == retVal)
	{
		m_strCodeName = d_Name;
		m_strCode = szCode;
		
		for(int i = 0; i < MAX_ACU_DOOR; i ++)
		{
			int nItem = pView->m_tabCtrl.m_tab2->GetListItemWithCode(d_AccessTimeCode[i], 2, strAccessTimeName);
			/*
			if(strlen(d_AccessTimeCode) == 0 || strncmp(d_AccessTimeCode, NONE_DEFINED, SIZE_CODE4) == 0)
				m_strAccessTime.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
			else
				m_strAccessTime.Format("%s : %s", d_AccessTimeCode, d_AccessTimeName);
			*/
			switch(i) 
			{
				case 0: // for door 1
					if(nItem >= 0) m_strAccessTime.Format("%s : %s", d_AccessTimeCode[i], strAccessTimeName);
					else m_strAccessTime.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
					break;
				case 1: // for door 2
					if(nItem >= 0) m_strAccessTime2.Format("%s : %s", d_AccessTimeCode[i], strAccessTimeName);
					else m_strAccessTime2.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
					break;					
				case 2: // for door 3
					if(nItem >= 0) m_strAccessTime3.Format("%s : %s", d_AccessTimeCode[i], strAccessTimeName);
					else m_strAccessTime3.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
					break;					
				case 3: // for door 4
					if(nItem >= 0) m_strAccessTime4.Format("%s : %s", d_AccessTimeCode[i], strAccessTimeName);
					else m_strAccessTime4.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
					break;					
				default:
					break;
			}
			UpdateData(FALSE);
		}


		CString strTable;
		if(sc.logon.auth.mgrScope == 1)	//사업장
		{
			strTable = "iAccessArea a, tTerminal b ";
			sprintf(szQuery, " where a.L_Tid = b.L_ID and (b.C_Office = '%s' or b.C_Office = '%s') and a.C_Code = '%s'", NONE_DEFINED, sc.logon.cOffice, szCode);
		}
		else
		{
			strTable = "iAccessArea a";
			sprintf(szQuery, "where a.C_Code = '%s'", szCode);
		}		
		retVal = theApp.udb.dbFetchRead(strTable, 1, szQuery,
			"a.L_TID", COL_LONG, &d_Id, sizeof LONG, &dwLen);

//		sprintf(szQuery, "where C_Code = '%s'", szCode);
//		retVal = theApp.udb.dbFetchRead("iAccessArea", 1, szQuery,
//			"L_TID", COL_LONG, &d_Id, sizeof LONG, &dwLen);

		if(RSP_OK == retVal)
		{
			char szTerminalID[10]={0,};
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				char	tFormat[30];
				sprintf(tFormat, "%%0%dd", sc.tidCipher);
				sprintf(szTerminalID, tFormat, d_Id);
				int nItem = 0;
				if((nItem = m_lstTerminal.FindItemWithColumnID(1, szTerminalID)) != -1)
				{
					m_lstTerminal.SetCheck(nItem, TRUE);
					m_lstTerminal.SetItemData(nItem, 1);
				}
				else
				{
					m_lstTerminal.SetItemData(nItem, 0);
				}
				/*
				for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
				{
					char szID[10] = {0,};
					m_lstTerminal.GetItemText(i, 1, szID, sizeof szID);
					if(strcmp(szID, szTerminalID) == 0)
					{
						m_lstTerminal.SetCheck(i, TRUE);
					}
				}
				*/
			}
		}
		theApp.udb.dbFetchEnd();
	}

}

void CACAccessAreaDlg::OnOK() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	DWORD dwLen;
	long d_Id = 0;
	char d_Code[SIZE_CODE4+1]={0,};
	char d_Name[SIZE_NAME+1]={0,};
	char d_AccessTimeCode[MAX_ACU_DOOR][SIZE_CODE4+1]={0,};
	long d_Flag = 1;
	char d_Remark[255]={0,};
	
	if (!CheckCodeAndName(GetDlgItem(IDC_CB_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;

	sprintf(d_Code, "%s", m_strCode.GetBuffer(0));
	sprintf(d_Name, "%s", m_strCodeName.GetBuffer(0));
	sprintf(d_AccessTimeCode[0], "%s", m_strAccessTime.Mid(0, 4));
	sprintf(d_AccessTimeCode[1], "%s", m_strAccessTime2.Mid(0, 4));
	sprintf(d_AccessTimeCode[2], "%s", m_strAccessTime3.Mid(0, 4));
	sprintf(d_AccessTimeCode[3], "%s", m_strAccessTime4.Mid(0, 4));
	
	char szQuery[1024]={0,};
	sprintf(szQuery, "where C_Code = '%s'", m_strCode.GetBuffer(0));

	BYTE retVal = theApp.udb.dbRecordRead("cAccessArea", 1, szQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	bool bResult = true;
	
	if(RSP_OK == retVal)
	{
		// Update
		retVal = theApp.udb.dbRecordUpdate("cAccessArea", 7, szQuery,
						"C_Name", COL_VCHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"C_AccessTime", COL_CHAR, d_AccessTimeCode[0], strlen(d_AccessTimeCode[0]),
						"C_AccessTime2", COL_CHAR, d_AccessTimeCode[1], strlen(d_AccessTimeCode[1]),
						"C_AccessTime3", COL_CHAR, d_AccessTimeCode[2], strlen(d_AccessTimeCode[2]),
						"C_AccessTime4", COL_CHAR, d_AccessTimeCode[3], strlen(d_AccessTimeCode[3]),
						"C_Remark", COL_CHAR, d_Remark, strlen(d_Remark));

	}
	else
	{
		// Insert
		retVal = theApp.udb.dbRecordWrite("cAccessArea", 8,
						"C_Code", COL_CHAR, d_Code, strlen(d_Code),
						"C_Name", COL_VCHAR, d_Name, strlen(d_Name),
						"L_Flag", COL_LONG, &d_Flag, sizeof(LONG),
						"C_AccessTime", COL_CHAR, d_AccessTimeCode[0], strlen(d_AccessTimeCode[0]),
						"C_AccessTime2", COL_CHAR, d_AccessTimeCode[1], strlen(d_AccessTimeCode[1]),
						"C_AccessTime3", COL_CHAR, d_AccessTimeCode[2], strlen(d_AccessTimeCode[2]),
						"C_AccessTime4", COL_CHAR, d_AccessTimeCode[3], strlen(d_AccessTimeCode[3]),
						"C_Remark", COL_VCHAR, d_Remark, strlen(d_Remark));
	}

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W|U:cAccessArea] Fail to Regist Access Area");
		bResult = false;
	}

	if(retVal == RSP_OK)
	{
	
		retVal = theApp.udb.dbRecordDelete("iAccessArea", szQuery);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:iAccessGroup] Fail to Delete Access Area");
			bResult = false;
		}
		
		for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
		{
			if(m_lstTerminal.GetCheck(i))
			{
				char szId[10]={0};
				m_lstTerminal.GetItemText(i, 1, szId, sizeof szId);
				d_Id = atoi(szId);

				BYTE retVal = theApp.udb.dbRecordWrite("iAccessArea", 2,
								"C_Code", COL_CHAR, d_Code, strlen(d_Code),
								"L_TID", COL_LONG, &d_Id, sizeof LONG);
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[W:iAccessArea] Fail to Insert Access Area");
					bResult = false;
					break;
				}
			}
		}
	}	

	if(bResult) // All Process OK
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
		else Sleep(100);
		CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);
		pView->m_tabCtrl.m_tab3->InitializeData();
		BroadcastClientModify(JOB_CLASS_ACCESS, JOB_PROC_MODIFY, d_Code, 0, 0);
		// 단말기 사용자 동기화 처리
		if(sc.autodown)
		{
			CString	str;
			long	tid;
			for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
			{
				tid = 0;
				if(m_lstTerminal.GetCheck(i))
				{
					if(m_lstTerminal.GetItemData(i) == 0) // 구역으로 추가된 단말기
					{
						str = m_lstTerminal.GetItemText(i, 1);
						tid = atol(str);
					}
				}
				else
				{
					if(m_lstTerminal.GetItemData(i) == 1) // 구역에서 삭제된 단말기
					{
						str = m_lstTerminal.GetItemText(i, 1);
						tid = atol(str);
					}
				}
				if(tid > 0) // 변경됬음
				{
					InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, tid, "", "");
				}
			}
		}
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	CDialog::OnOK();
}

void CACAccessAreaDlg::SetColorButton()
{
	VERIFY(m_btnOk.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCancel.Attach(IDCANCEL, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CACAccessAreaDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CACAccessAreaDlg::OnItemchangedListTerminal(NMHDR* pNMHDR, LRESULT* pResult) 
{
	*pResult = 0;
}


void CACAccessAreaDlg::OnClickListTerminal(NMHDR* pNMHDR, LRESULT* pResult) 
{
	/*



	CString strArea = m_lstTerminal.GetItemText(nItem, 3);
	//if(bCheck == TRUE)
	{
		if(m_strCode != strArea.Left(SIZE_CODE4) && strArea.GetLength() != 0)
		{
			while(m_lstTerminal.GetCheck(nItem) == TRUE)
			{
				GFSleep(10);
				m_lstTerminal.SetCheck(nItem, FALSE);
				UpdateData(FALSE);
			}
		}
	}
	*/

	*pResult = 0;
}

/*
int CACAccessAreaDlg::MakeTerminalList(CString strAreaCode)
{
	m_lstTerminal.DeleteAllItems();

	DWORD	dwLen, retVal;
	char	d_AreaCode[SIZE_OFFICE_CODE+1]={0,};
	long	d_Id = 0;
	char    d_Name[SIZE_NAME+1] = {0,};
	char	szQuery[1024];


	CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);

	sprintf(szQuery, "ORDER BY L_Id");
	retVal = theApp.udb.dbFetchRead("tTerminal a left outer join iAccessArea b on a.L_ID = b.L_TID", 3, szQuery,
		"a.L_Id", COL_LONG, &d_Id, sizeof LONG, &dwLen,
		"a.C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"b.C_Code", COL_CHAR, d_AreaCode, sizeof d_AreaCode, &dwLen); // Access Area Code

	// 단말기 리스트
	if(RSP_OK == retVal)
	{
		int i = 0;
		char szTerminalID[10]={0,};
		char	tFormat[30];
		CString strAreaName;
		sprintf(tFormat, "%%0%dd", sc.tidCipher);

		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			// 해당 Area에 포함되어 있거나 다른 Area에 포함되지 않은 단말기 리스트를 만든다. 2013.4.15 이재우 수정
			// 단말기는 하나의 Access Area에만 포함 될수 있도록 수정.
			int nItem = pView->m_tabCtrl.m_tab3->GetListItemWithCode(d_AreaCode, 2, strAreaName);
			if(stricmp(d_AreaCode, strAreaCode) == 0 || nItem == -1)
			{
				sprintf(szTerminalID, tFormat, d_Id);
				m_lstTerminal.InsertItem(i, "");
				m_lstTerminal.SetItemText(i, 1, szTerminalID);
				m_lstTerminal.SetItemText(i, 2, d_Name);
				
				CString strArea;
				if(nItem == -1) 
					strArea.Format("%s:%s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
				else
					strArea.Format("%s:%s", d_AreaCode, strAreaName);

				m_lstTerminal.SetItemText(i++, 3, strArea);
			}
		}
	}
	theApp.udb.dbFetchEnd();

	return 0;
}
*/

int CACAccessAreaDlg::MakeTerminalList(CString strAreaCode)
{
	m_lstTerminal.DeleteAllItems();

	DWORD	dwLen, retVal;
	char	d_AreaCode[SIZE_OFFICE_CODE+1]={0,};
	long	d_Id = 0;
	char    d_Name[SIZE_NAME+1] = {0,};
	char	szQuery[1024];


	CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);

	sprintf(szQuery, "ORDER BY L_Id, b.C_Code");
	retVal = theApp.udb.dbFetchRead("tTerminal a left outer join iAccessArea b on a.L_ID = b.L_TID", 3, szQuery,
		"a.L_Id", COL_LONG, &d_Id, sizeof LONG, &dwLen,
		"a.C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"b.C_Code", COL_CHAR, d_AreaCode, sizeof d_AreaCode, &dwLen); // Access Area Code

	// 단말기 리스트
	if(RSP_OK == retVal)
	{
		int i = 0;
		char szTerminalID[10]={0,};
		char	tFormat[30];
		CString strAreaName;
		sprintf(tFormat, "%%0%dd", sc.tidCipher);

		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			sprintf(szTerminalID, tFormat, d_Id);
			int nItem = pView->m_tabCtrl.m_tab3->GetListItemWithCode(d_AreaCode, 2, strAreaName);
			int nFind = m_lstTerminal.FindItemWithColumnID(1, szTerminalID);

			CString strArea;
			if(nItem == -1) 
				strArea.Format("%s:%s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
			else
				strArea.Format("%s:%s", d_AreaCode, strAreaName);

			if(nFind != -1)
			{
				char szAssignedArea[1024] = {0,};
				m_lstTerminal.GetItemText(nFind, 3, szAssignedArea, sizeof(szAssignedArea));
				strcat(szAssignedArea, ",");
				strcat(szAssignedArea, strArea);
				m_lstTerminal.SetItemText(nFind, 3, szAssignedArea);
			}
			else
			{
				m_lstTerminal.InsertItem(i, "");
				m_lstTerminal.SetItemText(i, 1, szTerminalID);
				m_lstTerminal.SetItemText(i, 2, d_Name);
				m_lstTerminal.SetItemText(i++, 3, strArea);
			}
		}
	}
	theApp.udb.dbFetchEnd();

	return 0;
}

// RegPostTreeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegPostTreeDlg.h"

#include "SyncTerminalDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegPostTreeDlg dialog


CRegPostTreeDlg::CRegPostTreeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegPostTreeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegPostTreeDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT

	m_nNowNode = 0;
	pVoipdata_Department_List = NULL;
	m_treeCtrl1.m_bTarget = FALSE;
	m_treeCtrl2.m_bTarget = TRUE;
}


void CRegPostTreeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegPostTreeDlg)
	DDX_Control(pDX, IDC_LIST_PATTERN, m_ListPattern);
	//}}AFX_DATA_MAP
	DDX_Control(pDX, IDC_TREE2, m_treeCtrl2);
	DDX_Control(pDX, IDC_TREE1, m_treeCtrl1);
}


BEGIN_MESSAGE_MAP(CRegPostTreeDlg, CDialog)
	//{{AFX_MSG_MAP(CRegPostTreeDlg)
	ON_BN_CLICKED(IDC_BTN_DEL, OnBtnDel)
	ON_BN_CLICKED(IDC_BTN_ADD, OnBtnAdd)
	ON_BN_CLICKED(IDC_BTN_MODIFY, OnBtnModify)
	ON_NOTIFY(NM_CLICK, IDC_LIST_PATTERN, OnClickListPattern)
	ON_BN_CLICKED(IDC_BTN_TREEINIT, OnBtnTreeinit)
	ON_BN_CLICKED(IDC_BTN_SENDTERMINAL, OnBtnSendterminal)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegPostTreeDlg message handlers

BOOL CRegPostTreeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	m_treeCtrl1.RegisterCtrl();
	m_treeCtrl2.RegisterCtrl();

	m_cImageList.Create(16, 16, 0, 1, 0);
	CBitmap bmpImage;
	for(UINT nBitmapId = IDB_CLOSEFOLDER, nIndex = 0; nBitmapId <= IDB_OPENFOLDER; nBitmapId++, nIndex++)
	{
		bmpImage.LoadBitmap(nBitmapId);
		m_cImageList.Add(&bmpImage, (COLORREF)NULL);
		bmpImage.DeleteObject();
	}

	m_treeCtrl2.SetImageList(&m_cImageList, TVSIL_NORMAL);

	RefreshControls();
	LoadPostList();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegPostTreeDlg::LoadPostList()
{
	CString str;
	BYTE retVal;
	char code[MAX_CODE_SIZE + 1], name[SIZE_DEPTNAME + 1];
	long codeLen, nameLen;

	retVal = theApp.udb.dbFetchRead("cPost", 2, "",
		"c_code", COL_VCHAR, code, sizeof code, &codeLen,
		"c_name", COL_VCHAR, name, sizeof name, &nameLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%04s : %s", code, name);
			if(strcmp(code , "****") == 0)
			{
				continue;
			}
 			m_treeCtrl1.AddItem(TVI_ROOT, str, NULL, 0, 0, 0);			
		}
	}
	theApp.udb.dbFetchEnd();

	//HTREEITEM hTItem = m_treeCtrl1.AddItem(TVI_ROOT, "유니온 커뮤니티", NULL, 0, 0, 0);
	//HTREEITEM hTItem1 = m_treeCtrl1.AddItem(hTItem, "대표이사", TVI_LAST, 0, 0, 0);

}

void CRegPostTreeDlg::OnBtnDel() 
{
	// TODO: Add your control notification handler code here
	
	CString sID, sQuery, str;
	GetDlgItem(IDC_ED_CODE)->GetWindowText(sID);

	if(!sID.IsEmpty())
	{
		sQuery.Format(" where L_PatternID = %d", atoi(sID));
		BYTE retVal = theApp.udb.dbRecordDelete("tOrganization", sQuery);
		if(retVal == RSP_OK)
		{
			m_treeCtrl2.DeleteAllItems();
			GetDlgItem(IDC_ED_CODE)->SetWindowText(_T(""));
			GetDlgItem(IDC_ED_NAME)->SetWindowText(_T(""));

			for(int i = 0; i < m_ListPattern.GetItemCount(); i++)
			{
				str = m_ListPattern.GetItemText(i, 0);
				if(str == sID)
				{
					m_ListPattern.DeleteItem(i);
					break;
				}
			}
		}		
	}
}

int CRegPostTreeDlg::SaveTree(HTREEITEM &hItem, int indent, BOOL bSaveDB, BOOL bSaveStruct)
{
	CString strTemp, strHead;
	const int nTabSize = 1;
	int nIndent = indent;

	m_nNowNode++;

	for(int i = 0; i < nIndent; ++i)	
		strHead += "*";
	
	HTREEITEM child = m_treeCtrl2.GetChildItem(hItem);
	if(child == NULL)
	{
		strHead += "-";
	}
	else
	{
		strHead += "+";
	}
	strTemp = m_treeCtrl2.GetItemText(hItem);




	//부모 노드명 저장
	CString strParentDeptCode;
	HTREEITEM hParent = m_treeCtrl2.GetParentItem(hItem);	
	if(hParent)
	{
		CString sParentName = m_treeCtrl2.GetItemText(hParent);
		int nIdx = sParentName.Find(":");
		strParentDeptCode = sParentName.Left(nIdx - 1);		
		strcpy(m_sParentName, sParentName.Mid(nIdx + 2));
	}
	else
	{
		strParentDeptCode = "";
		strcpy(m_sParentName, "");
	}

	CString strDeptCode;
	int nFind = strTemp.Find(":");
	strDeptCode = strTemp.Left(nFind - 1);
	strcpy(m_sNodeName, strTemp.Mid(nFind + 2));
	strTemp = strHead + strTemp + "\r\n";	
	int nIdx = strTemp.ReverseFind('*');
	

	if(nIdx < 0)
	{
		m_nDepth = 0;
	}
	else
	{
		m_nDepth = nIdx + 1;

		if(m_nMaxDepth < nIdx + 1)
		{
			m_nMaxDepth = nIdx + 1;
		}
	}

	if(bSaveStruct)
	{
		//현재 노드명 저장
		memset(pVoipdata_Department_List->node[m_nNowNode].reserved1, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].reserved1));
		memset(pVoipdata_Department_List->node[m_nNowNode].reserved2, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].reserved2));
		memset(pVoipdata_Department_List->node[m_nNowNode].name, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].parent_name));
		strcpy(pVoipdata_Department_List->node[m_nNowNode].name, m_sNodeName);
		memset(pVoipdata_Department_List->node[m_nNowNode].parent_name, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].parent_name));
		strcpy(pVoipdata_Department_List->node[m_nNowNode].parent_name, m_sParentName);
		pVoipdata_Department_List->node[m_nNowNode].level = m_nDepth;
		//deptcode
		char deptcode[SIZE_DEPTNAME + 1] = {0,};			strcpy(deptcode, strDeptCode);
		char parent_deptcode[SIZE_DEPTNAME + 1] = {0,};		strcpy(parent_deptcode, strParentDeptCode);

		memcpy(&pVoipdata_Department_List->node[m_nNowNode].deptcode, &deptcode, 4);
		memcpy(&pVoipdata_Department_List->node[m_nNowNode].parent_deptcode, &parent_deptcode, 4);
	}
	
	if(bSaveDB)
	{
		CString strNodeName, strParentName;
		if( strlen(m_sParentName) > 0)
			strParentName.Format("%s : %s", strParentDeptCode, m_sParentName);

		strNodeName.Format("%s : %s", strDeptCode, m_sNodeName);

		BYTE retVal = theApp.udb.dbRecordWrite("tOrganization", 5, 			
			"L_PatternID", COL_LONG, &m_nPatternID, sizeof(LONG),
			"C_PatternName", COL_VCHAR, m_sPatternName, strlen(m_sPatternName),
			"C_ParentName", COL_VCHAR, strParentName, strlen(strParentName),
			"C_Name", COL_VCHAR, strNodeName, strlen(strNodeName),
			"L_Depth", COL_LONG, &m_nDepth, sizeof(LONG));
	}

	if(child)
	{
		SaveTree(child, nIndent+nTabSize, bSaveDB, bSaveStruct);		
	}
	HTREEITEM next = m_treeCtrl2.GetNextSiblingItem(hItem);

	if(next)
	{
		SaveTree(next, nIndent, bSaveDB, bSaveStruct);			
	}
	return 0;
}

void CRegPostTreeDlg::FreeVoipData()
{
	if(pVoipdata_Department_List != NULL)
	{
		if(pVoipdata_Department_List->node_num > 0)
		{
			delete [] pVoipdata_Department_List->node;
			pVoipdata_Department_List->node = NULL;			
		}
		delete pVoipdata_Department_List;
		pVoipdata_Department_List = NULL;
	}
}

int CRegPostTreeDlg::FindNode(CString sName)
{
	for(int i = 0; i < m_nNowNode + 1; i++)
	{
		if(pVoipdata_Department_List->node[i].name == sName)
		{
			break;			
		}
	}
	return pVoipdata_Department_List->node[i].reserved1[0];
}

BOOL CRegPostTreeDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}

		if(pMsg->wParam == VK_DELETE)
		{
			CWnd *pWnd = GetFocus();
			if(pWnd->m_hWnd == m_treeCtrl2.m_hWnd)
			{
				HTREEITEM hItem = m_treeCtrl2.GetSelectedItem();
				if(hItem)
				{
					m_treeCtrl2.DeleteItem(hItem);
					m_treeCtrl2.SelectItem(NULL);
					return TRUE;
				}
			}		
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}

void CRegPostTreeDlg::RefreshControls()
{
	GetDlgItem(IDC_ED_CODE)->SendMessage(EM_LIMITTEXT, 4, 0);
		
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_SETTING));
	GetDlgItem(IDC_ST_POSTLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POSTLIST));
	GetDlgItem(IDC_ST_ORGANIZATION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_CHART));
	GetDlgItem(IDC_ST_DEPT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_PATTERN));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_NAME));
	GetDlgItem(IDC_BTN_ADD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_BTN_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BTN_DEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BTN_TREEINIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_INITIALIZE));
	GetDlgItem(IDC_BTN_SENDTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEND_TO_TERMINAL));
	GetDlgItem(IDC_ST_DEPT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_PATTERNLIST));
	// 조직도 패턴 리스트 정의
	m_ListPattern.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_ListPattern.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ORGANIZATION_CODE), LVCFMT_LEFT, 40);
	m_ListPattern.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ORGANIZATION_NAME), LVCFMT_LEFT, 150);

	long d_patternid;			long l_patternid;
	char d_patternName[30];		long l_patternName;
	
	CString str, sQuery;
	sQuery.Format(" order by L_PatternID ASC");
	BYTE retVal = theApp.udb.dbFetchRead("tOrganization", 2, sQuery,
		"distinct L_PatternID", COL_LONG, &d_patternid, sizeof(d_patternid), &l_patternid,
		"C_PatternName", COL_VCHAR, d_patternName, sizeof d_patternName, &l_patternName);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%d", d_patternid);
			m_ListPattern.InsertItem(0, str);
			m_ListPattern.SetItemText(0, 1, d_patternName);
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tOrganization] Fail to read tOrganization");
	}
	retVal = theApp.udb.dbFetchEnd();
}

void CRegPostTreeDlg::OnBtnAdd() 
{
	// TODO: Add your control notification handler code here
	long nPatternID = 0;			long l_PatternID;
	CString sID, sName, sQuery;

	GetDlgItem(IDC_ED_CODE)->GetWindowText(sID);
	if(sID.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME));
		return ;
	}

	sQuery.Format(" where L_PatternID = %d", atoi(sID));
	BYTE retVal = theApp.udb.dbRecordRead("tOrganization", 1, sQuery,
		"L_PatternID", COL_LONG, &nPatternID, sizeof(nPatternID), &l_PatternID );

	if(nPatternID > 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_ID));
		return ;
	}

	GetDlgItem(IDC_ED_NAME)->GetWindowText(sName);
	if(sName.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME));
		return ;
	}

	FreeVoipData();
	pVoipdata_Department_List = new VOIPDATA_DEPARTMENT_LIST;
	pVoipdata_Department_List->node_num = m_treeCtrl2.GetCount();
	pVoipdata_Department_List->node = new VOIPDATA_DEPARTMENT_NODE[pVoipdata_Department_List->node_num];	//노드수만큼 할당

	m_nPatternID = atoi(sID);
	strcpy(m_sPatternName, sName);	
	m_nNowNode = -1;
	m_nMaxDepth = 0;

	HTREEITEM hItem = m_treeCtrl2.GetChildItem(TVI_ROOT);
	SaveTree(hItem, 0, TRUE, FALSE);	

	m_ListPattern.InsertItem(0, sID);
	m_ListPattern.SetItemText(0, 1, m_sPatternName);
}

void CRegPostTreeDlg::OnBtnModify() 
{
	// TODO: Add your control notification handler code here

	CString sID, sName;
	CString str, sQuery;
	GetDlgItem(IDC_ED_CODE)->GetWindowText(sID);
	if(sID.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_SELECT_PATTERNLIST));
		return ;
	}

	GetDlgItem(IDC_ED_NAME)->GetWindowText(sName);	
	
	long nCount = 0;	long l_Count;
	sQuery.Format(" where L_PatternID = %d", atoi(sID));
	BYTE retVal = theApp.udb.dbRecordRead("tOrganization", 1, sQuery,
		"COUNT(1)", COL_LONG, &nCount, sizeof nCount, &l_Count);
	if(retVal != RSP_OK || nCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFIND_CODE));
		return ;
	}
	
	retVal = theApp.udb.dbRecordDelete("tOrganization", sQuery);
	if(retVal == RSP_OK)
	{		
		FreeVoipData();
		
		m_nPatternID = atoi(sID);
		strcpy(m_sPatternName, sName);	
		m_nNowNode = -1;
		m_nMaxDepth = 0;
		
		HTREEITEM hItem = m_treeCtrl2.GetChildItem(TVI_ROOT);
		SaveTree(hItem, 0, TRUE, FALSE);	
		
		for(int i = 0; i < m_ListPattern.GetItemCount(); i++)
		{
			str = m_ListPattern.GetItemText(i, 0);
			if(str == sID)
			{
				m_ListPattern.SetItemText(i, 1, sName);
				break;
			}
		}
	}
}

void CRegPostTreeDlg::OnClickListPattern(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
		
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;

	int nRow = pNMListView->iItem;
	int nCol = pNMListView->iSubItem;

	CString str;
	str = m_ListPattern.GetItemText(nRow, 0);

	GetPostFromDB(atoi(str));

	GetDlgItem(IDC_ED_CODE)->SetWindowText(str);
	str = m_ListPattern.GetItemText(nRow, 1);	
	GetDlgItem(IDC_ED_NAME)->SetWindowText(str);

	*pResult = 0;
}

void CRegPostTreeDlg::GetPostFromDB(int nPatternID)
{
	m_treeCtrl2.DeleteAllItems();

	CString str, sQuery;

	long d_patternid;				long l_patternid;
	char d_patternName[30];			long l_patternName;
	char d_parentname[30];			long l_parentname;	
	char d_name[30];				long l_name;
	long d_depth;					long l_depth;

	sQuery.Format(" where L_PatternID = %d", nPatternID);
	BYTE retVal = theApp.udb.dbFetchRead("tOrganization", 5, sQuery,
		"L_PatternID", COL_LONG, &d_patternid, sizeof d_patternid, &l_patternid,
		"C_PatternName", COL_VCHAR, d_patternName, sizeof d_patternName, &l_patternName,
		"C_ParentName", COL_VCHAR, d_parentname, sizeof d_parentname, &l_parentname,		
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
		"L_Depth", COL_LONG, &d_depth, sizeof d_depth, &l_depth);

	while(retVal == RSP_OK)
	{
		memset(d_patternName, 0x00, sizeof(d_patternName));
		memset(d_name, 0x00, sizeof(d_name));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(d_depth == 0)
			{
				m_treeCtrl2.AddItem(TVI_ROOT, d_name, NULL, 0, 0, 0);
			}
			else
			{
				HTREEITEM hParent = m_treeCtrl2.GetRootItem();
				hParent = FindTreeItem(hParent, d_parentname);
				CString par;
				par = m_treeCtrl2.GetItemText(hParent);
				HTREEITEM hNow = m_treeCtrl2.AddItem(hParent, d_name, TVI_LAST, 0, 0, 0);
				m_treeCtrl2.Expand(hParent, TVE_EXPAND);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tOrganization] Fail to read tOrganization");
	}
	retVal = theApp.udb.dbFetchEnd();
}

HTREEITEM CRegPostTreeDlg::FindTreeItem(HTREEITEM hItem, CString text)
{
	HTREEITEM hitemFind, hItemChile, hItemSibling;
	hitemFind = hItemChile = hItemSibling = NULL;	
	
	if ( m_treeCtrl2.GetItemText(hItem) == text )
	{
		hitemFind = hItem;
	}
	else 
	{
		// 자식 노드를 찾는다.
		hItemChile = m_treeCtrl2.GetChildItem( hItem );
		if ( hItemChile )
		{
			hitemFind = FindTreeItem( hItemChile, text );
			
		}
		
		// 형제노드를 찾는다.
		hItemSibling = m_treeCtrl2.GetNextSiblingItem( hItem );
		if ( hitemFind==NULL && hItemSibling )
		{
			hitemFind = FindTreeItem( hItemSibling, text );
		}
	}
    
	return hitemFind;

	/*
	CString str;
	if(item == NULL)
		return NULL;
	HTREEITEM hParent;
	str = m_treeCtrl2.GetItemText(item);
	if(str == text)
	{
		return item;
	}

	hParent = item;
	//debug
	str = m_treeCtrl2.GetItemText(item);
	//~debug
	item = m_treeCtrl2.GetChildItem(item);

	if(item == NULL)
	{
		return hParent;
	}
	do
	{
		HTREEITEM hFind;
		if( (hFind = FindTreeItem(item, text)) != NULL )
		{
			return hFind;
		}
	}while( (item = m_treeCtrl2.GetNextSiblingItem(hParent)) != NULL );
	
	return NULL;
	*/
}

void CRegPostTreeDlg::OnBtnTreeinit() 
{
	// TODO: Add your control notification handler code here

	m_treeCtrl2.DeleteAllItems();
}

void CRegPostTreeDlg::OnBtnSendterminal() 
{
	// TODO: Add your control notification handler code here
	
	FreeVoipData();
	m_nNowNode = -1;
	m_nMaxDepth = 0;
	int nTotalNode = m_treeCtrl2.GetCount();


	if(nTotalNode > 0)
	{
		pVoipdata_Department_List = new VOIPDATA_DEPARTMENT_LIST;
		pVoipdata_Department_List->header.version[0] = 1;
		pVoipdata_Department_List->header.version[1] = 0;

		pVoipdata_Department_List->node_num = m_treeCtrl2.GetCount();
		pVoipdata_Department_List->node = new VOIPDATA_DEPARTMENT_NODE[pVoipdata_Department_List->node_num];

		HTREEITEM hItem = m_treeCtrl2.GetChildItem(TVI_ROOT);

		SaveTree(hItem, 0, FALSE, TRUE);
		pVoipdata_Department_List->dept = m_nMaxDepth;
		pVoipdata_Department_List->header.size = sizeof(VOIPDATA_DEPARTMENT_NODE) * pVoipdata_Department_List->node_num;


		//구조체를 패킷으로 전달함.
		BYTE *pOptionData = NULL;
		PACKET_HEADER	bh;
		ZeroMemory(&bh, LEN_HEADER);
		
		bh.Start = START_MARK;
		bh.Command = CMD_VOIP_CONFIGURATION;	//hwang: voip
		bh.ClientID = 0;
		bh.TerminalID = 0;
		bh.Param3[0] = 0x01;	//Set
		bh.Param3[1] = 0x01;	//Department

		int idx = 0, nTotalSize = 0;
		nTotalSize += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
		nTotalSize += sizeof(pVoipdata_Department_List->dept);
		nTotalSize += sizeof(pVoipdata_Department_List->node_num);
		nTotalSize += sizeof(pVoipdata_Department_List->reserved3);	//hwang
		nTotalSize += (pVoipdata_Department_List->node_num * sizeof(VOIPDATA_DEPARTMENT_NODE));		

		bh.ExtraDataLen = nTotalSize;
		pOptionData = (BYTE *)malloc(bh.ExtraDataLen);

		memcpy(&pOptionData[idx], &pVoipdata_Department_List->header, sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST));		idx += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
		memcpy(&pOptionData[idx], &pVoipdata_Department_List->dept, sizeof(pVoipdata_Department_List->dept));			idx += sizeof(pVoipdata_Department_List->dept);
		memcpy(&pOptionData[idx], &pVoipdata_Department_List->node_num, sizeof(pVoipdata_Department_List->node_num));	idx += sizeof(pVoipdata_Department_List->node_num);

		memset(&pVoipdata_Department_List->reserved3, 0x00, sizeof(pVoipdata_Department_List->reserved3));
		memcpy(&pOptionData[idx], &pVoipdata_Department_List->reserved3, sizeof(pVoipdata_Department_List->reserved3));		idx += sizeof(pVoipdata_Department_List->reserved3);

		for(int i = 0; i < pVoipdata_Department_List->node_num; i++)
		{
			memcpy(&pOptionData[idx], &pVoipdata_Department_List->node[i], sizeof(VOIPDATA_DEPARTMENT_NODE) );	
			idx += sizeof(VOIPDATA_DEPARTMENT_NODE);
		}
		

		CSyncTerminalDlg  dlg;
		dlg.m_pHeader = &bh;
		dlg.m_pExtraData = pOptionData;
		dlg.m_SendType = CMD_VOIP_CONFIGURATION;	//hwang: voip
		dlg.DoModal();

		free(pOptionData);
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOT_ORGANIZATION));
	}
}

void CRegPostTreeDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	FreeVoipData();
}


HBRUSH CRegPostTreeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

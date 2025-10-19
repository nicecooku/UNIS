// SetNecessityFieldDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetNecessityFieldDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

bool DBGetNecessityField()  // 필수 입력 항목 읽기
{
	// 항목 먼저 선정하고 DB에서 자료읽어 처리함
	long cnt = 0;

	// 사용자 항목 설정
	cnt = 0;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ID); // ID
	theApp.nfEmploye[cnt].fDefault = 1; // 필수 항목 
	theApp.nfEmploye[cnt].fNecessity = 1; // 필수 입력
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_NAME); // Name
	theApp.nfEmploye[cnt].fDefault = 1; // 필수 항목
	theApp.nfEmploye[cnt].fNecessity = 1; // 필수 입력
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID); // 사원번호
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_TITLE);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_AUTHORITY);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ACCESSGROUP);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_CODE_TA);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_CODE_MEAL);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_PHONE);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_EMAIL);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	theApp.nfEmploye[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ADDRESS);
	theApp.nfEmploye[cnt].fDefault = 0; 
	theApp.nfEmploye[cnt].fNecessity = 0; 
	cnt++;
	
	theApp.nfCntEmploye = cnt;

	// 방문객 항목 설정
	cnt = 0;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ID); // ID
	theApp.nfVisitor[cnt].fDefault = 1; // 필수 항목 
	theApp.nfVisitor[cnt].fNecessity = 1; // 필수 입력
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_NAME); // Name
	theApp.nfVisitor[cnt].fDefault = 1; // 필수 항목
	theApp.nfVisitor[cnt].fNecessity = 1; // 필수 입력
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_SOCIALID); // 고유번호
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISITOR_COMPANY);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISITOR_INFO);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_PHONE);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_EMAIL);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ADDRESS);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_BRANCH);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_DEPARTMENT);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_PERSON);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_VISIT_PURPOSE);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;
	theApp.nfVisitor[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ACCESSGROUP);
	theApp.nfVisitor[cnt].fDefault = 0;
	theApp.nfVisitor[cnt].fNecessity = 0;
	cnt++;

	theApp.nfCntVisitor = cnt;

	// 단말기 항목 설정
	cnt = 0;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ID); // ID
	theApp.nfTerminal[cnt].fDefault = 1; // 필수 항목 
	theApp.nfTerminal[cnt].fNecessity = 1; // 필수 입력
	cnt++;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_NAME); // Name
	theApp.nfTerminal[cnt].fDefault = 1; // 필수 항목
	theApp.nfTerminal[cnt].fNecessity = 1; // 필수 입력
	cnt++;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH); // 사업장
	theApp.nfTerminal[cnt].fDefault = 0;
	theApp.nfTerminal[cnt].fNecessity = 0;
	cnt++;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_LOCATION);
	theApp.nfTerminal[cnt].fDefault = 0;
	theApp.nfTerminal[cnt].fNecessity = 0;
	cnt++;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ZONE_ENTER);
	theApp.nfTerminal[cnt].fDefault = 0;
	theApp.nfTerminal[cnt].fNecessity = 0;
	cnt++;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ZONE_EXIT);
	theApp.nfTerminal[cnt].fDefault = 0;
	theApp.nfTerminal[cnt].fNecessity = 0;
	cnt++;
	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ASSIGNED_ADMIN);
	theApp.nfTerminal[cnt].fDefault = 0;
	theApp.nfTerminal[cnt].fNecessity = 0;
	cnt++;
	theApp.nfCntTerminal = cnt;

	// DB에 저장된거 읽어서 반영시킴
	bool	bResult = true;
	BYTE retVal;
	CString	strQ;
	long	len;
	long	nType, nIndex;

	// 사원정보 필수 입력항목 적용
	retVal = theApp.udb.dbFetchRead("iNecessityField", 2, "",
		"L_Type", COL_LONG, &nType, sizeof(LONG), &len,
		"L_Index", COL_LONG, &nIndex, sizeof(LONG), &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(nType == 0) // 사용자 정보 항목
			{
				if(nIndex < theApp.nfCntEmploye) theApp.nfEmploye[nIndex].fNecessity = 1;
			}
			else if(nType == 1) // 방문객 정보 항목
			{
				if(nIndex < theApp.nfCntVisitor) theApp.nfVisitor[nIndex].fNecessity = 1;
			}
			else if(nType == 2) // 단말기 정보 항목
			{
				if(nIndex < theApp.nfCntTerminal) theApp.nfTerminal[nIndex].fNecessity = 1;
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("Fail to get Necessitry Field.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();

	return bResult;
}


/////////////////////////////////////////////////////////////////////////////
// CSetNecessityFieldDlg dialog


CSetNecessityFieldDlg::CSetNecessityFieldDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetNecessityFieldDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetNecessityFieldDlg)
	//}}AFX_DATA_INIT
}


void CSetNecessityFieldDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetNecessityFieldDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_APPLY, m_btnApply);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetNecessityFieldDlg, CDialog)
	//{{AFX_MSG_MAP(CSetNecessityFieldDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetNecessityFieldDlg message handlers

BOOL CSetNecessityFieldDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();	

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 28); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDC_CONTENT), LVCFMT_CENTER, 190);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_REMARK), LVCFMT_CENTER, 70);

	m_lcList.SetRowHeight(16);

	RefreshContent();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetNecessityFieldDlg::RefreshControls()
{
	// Text 변경
	GetDlgItem(IDC_ST_SEARCH_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SELECT_NECESSARY_INPUT_FIELD));
	GetDlgItem(IDC_BT_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));

	// 버턴 변경
	m_btnApply.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void CSetNecessityFieldDlg::RefreshContent()
{
	m_lcList.DeleteAllItems();
	// 전체 항목 표시 및 필수항목 체크
	for(int idx=0; idx<cntContent; idx++)
	{
		m_lcList.InsertItem(idx, ""); // 체크박스
		m_lcList.SetItemText(idx, 1, pContent[idx].strTitle);
		if(pContent[idx].fNecessity == 1) m_lcList.SetCheck(idx, TRUE); // 필수항목
		else m_lcList.SetCheck(idx, FALSE); // 일반 항목

		if(pContent[idx].fDefault == 1) // 기본항목
		{
			m_lcList.SetItemText(idx, 2, theApp.multiLang->GetTextItem(TDC_OBLIGATORY));
			m_lcList.SetCheck(idx, TRUE); //기본항목은 자동 필수항목임
		}
		m_lcList.SetItemData(idx, pContent[idx].fDefault); // 기본항목 Flag 저장(필수항목 체크)
	}
}

HBRUSH CSetNecessityFieldDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetNecessityFieldDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int	nItem = pNMListView->iItem;
	if(nItem < 0) return;
	if(m_lcList.GetCheck(nItem)) m_lcList.SetCheck(nItem, FALSE);
	else m_lcList.SetCheck(nItem, TRUE);
	*pResult = 0;
}

void CSetNecessityFieldDlg::OnBtApply() 
{
	UpdateData(TRUE);

	bool bResult = true;
	for(int idx=0; idx < cntContent; idx++) // Item Count = cntContent
	{
		// 필수항목 체크
		if(m_lcList.GetItemData(idx) == 1)
		{
			if(m_lcList.GetCheck(idx) == FALSE)
			{
				m_lcList.SetItemState(idx, LVIS_SELECTED, LVIS_SELECTED);
				m_lcList.EnsureVisible(idx, FALSE);
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_OBLIGATORY));
				return;
			}
			pContent[idx].fNecessity = 1; // 필수 항목은 무조건 필수 입력
		}
		else
		{
			pContent[idx].fNecessity = m_lcList.GetCheck(idx);
		}
	}

	// 수정된 자료 DB에 저장 (전체 삭제 후 필수 입력 항목 새로 저장)
	CString strQ;
	strQ.Format("delete from iNecessityField where L_Type = %d", nfType);
	BYTE retVal = theApp.udb.dbExecuteQuery(strQ);
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("Fail to delete Necessitry Field.!!!");
		return;
	}
	// 새로 저장
	long	len = sizeof(LONG);
	long	nIndex = 0;
	retVal = theApp.udb.dbFetchWrite("iNecessityField", 2,
		"L_Type", COL_LONG, &nfType, sizeof(LONG), &len,
		"L_Index", COL_LONG, &nIndex, sizeof(LONG), &len);
	while(retVal == RSP_OK && nIndex < cntContent)
	{
		if(pContent[nIndex].fNecessity == 1)
		{
			retVal = theApp.udb.dbFetchPut();
		}
		nIndex ++;
	}
	if(retVal == RSP_ERROR)
	{
		bResult = false;
		theApp.udb.ErrorMessage("Fail to save Necessitry Field.!!!");
	}
	retVal = theApp.udb.dbFetchEnd();

	if(bResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
	return;
}


BOOL CSetNecessityFieldDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_ESCAPE || pMsg->wParam == VK_RETURN)
		{
			return TRUE;
		}
	}
	return CDialog::PreTranslateMessage(pMsg);
}

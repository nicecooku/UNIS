// SetSpecialShiftDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetSpecialShiftDlg.h"
#include "ViewEmploye.h"
#include "GridFunc.h"
#include "SelectShiftDlg.h"
#include "PrePrintView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CSetSpecialShiftDlg dialog

CSetSpecialShiftDlg::CSetSpecialShiftDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetSpecialShiftDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetSpecialShiftDlg)
	m_tDate = COleDateTime::GetCurrentTime();
	m_sOffice = _T("");
	m_sPost = _T("");
	m_period = 0;
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void CSetSpecialShiftDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetSpecialShiftDlg)
	DDX_Control(pDX, IDC_GR_SHIFT, m_Grid);             // associate the grid window with a C++ object
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE, m_tDate);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_Text(pDX, IDC_ED_PERIOD, m_period);
	DDV_MinMaxUInt(pDX, m_period, 1, 31);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetSpecialShiftDlg, CDialog)
	//{{AFX_MSG_MAP(CSetSpecialShiftDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFilesave)
	//}}AFX_MSG_MAP
	ON_NOTIFY(GVN_ENDLABELEDIT, IDC_GR_SHIFT, OnGridEndEdit)
	ON_NOTIFY(NM_RCLICK, IDC_GR_SHIFT, OnGridRClick)
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetSpecialShiftDlg message handlers

BOOL CSetSpecialShiftDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	RefreshData();

	// Grid 설정
	m_crTxtNormal = RGB(0, 0, 0);  // 평일 문자색
	m_crTxtHoliday = RGB(255, 0, 0); // 휴일 문자색
	m_crBkDefault = RGB(255, 255, 255); // 기본 Cell
	m_crBkSpecial = RGB(0, 255, 0);  // 수정 Cell

	m_Grid.SetRowCount(2);
	m_Grid.SetColumnCount(6); // 고정6개
	m_Grid.SetFixedRowCount(2);
	m_Grid.SetFixedColumnCount(0);

	m_Grid.SetItemText(0, 0, theApp.multiLang->GetTextItem(TDS_ID));
	m_Grid.SetItemText(0, 1, theApp.multiLang->GetTextItem(TDS_NAME));

	m_Grid.SetItemText(0, 2, theApp.multiLang->GetTextItem(TDS_UNIQUEID));
	m_Grid.SetItemText(0, 3, theApp.multiLang->GetTextItem(TDS_BRANCH));
	m_Grid.SetItemText(0, 4, theApp.multiLang->GetTextItem(TDS_DEPARTMENT));

	m_Grid.SetItemText(0, 5, theApp.multiLang->GetTextItem(TDS_CODE_TA));
	m_Grid.MergeCells(0, 0, 1, 0);
	m_Grid.MergeCells(0, 1, 1, 1);
	m_Grid.MergeCells(0, 2, 1, 2);
	m_Grid.MergeCells(0, 3, 1, 3);
	m_Grid.MergeCells(0, 4, 1, 4);
	m_Grid.MergeCells(0, 5, 1, 5);

	m_nColEdit = 6; // 날짜 시작 Column
	GridHeadData	gh;
	for(int i=0; i< m_nColEdit; i++) // 일반정보 설정(고정)
	{
		gh.fSort = 1; // Sort OK
		gh.nEdit = 0; // No Edit

		m_Grid.SetItemData(0, i, gh.value);
	}

	m_tStartDate = COleDateTime::GetCurrentTime();
	m_tDate = COleDateTime::GetCurrentTime();

	// 날짜 정보 설정(가변식 1..31)
	m_period = theApp.GetProfileInt("PeriodValue", "SetSpecialShiftDlg", 14); // 표시 일수 얻기(기본 2주)

	SetColumnProperty(m_tDate, m_nColEdit, m_period);

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetSpecialShiftDlg::SetColumnProperty(COleDateTime tStartDate, long nColStart, long nDays)
{
	m_Grid.SetColumnCount(nColStart + m_period); // 고정6개 + 날짜 n개

	GridHeadData	gh;
	for(int i=nColStart; i< nColStart + nDays; i++) // 날짜 Column(변경)
	{
		gh.fSort = 0; // Sort NO
		gh.nEdit = 2; // 2 Edit
		m_Grid.SetItemData(0, i, gh.value);
	}
	DisplayDateColumn(m_tDate, nColStart, nDays);

	if(!LoadGridColumnWidth(m_Grid, "CSetSpecialShiftDlg", 30)) OnBtResetColumn();
}

void CSetSpecialShiftDlg::OnDestroy() 
{
	theApp.WriteProfileInt("PeriodValue", "SetSpecialShiftDlg", m_period); // 표시 일수 얻기(기본 2주)

	SaveGridColumnWidth(m_Grid, "CSetSpecialShiftDlg");
	CDialog::OnDestroy();
}

BOOL CSetSpecialShiftDlg::PreTranslateMessage(MSG* pMsg) 
{
    if( pMsg->message == WM_KEYDOWN )
    {
        if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE )
        {
            ::TranslateMessage(pMsg);
            ::DispatchMessage(pMsg);
            return TRUE;                    // DO NOT process further
        }
    }
    return CDialog::PreTranslateMessage(pMsg);
	
}

void CSetSpecialShiftDlg::OnBtResetColumn()
{
	int nCol = 0;
	m_Grid.SetColumnWidth(nCol++, 80);
	m_Grid.SetColumnWidth(nCol++, 90);
	m_Grid.SetColumnWidth(nCol++, 110);
	m_Grid.SetColumnWidth(nCol++, 85);
	m_Grid.SetColumnWidth(nCol++, 85);
	m_Grid.SetColumnWidth(nCol++, 85);

	int nTotCol = m_Grid.GetColumnCount();
	for(int i=0; i< nTotCol - m_nColEdit; i++)
	{
		m_Grid.SetColumnWidth(nCol++, 30);
	}
	m_Grid.Invalidate();
}

void CSetSpecialShiftDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_SPECIAL_SHIFT));

	// Text 변경
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SAVE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));

	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));

	GetDlgItem(IDC_ST_STARTDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_STARTDATE));
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_PERIOD));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));



	// 버턴 번경

}

bool CSetSpecialShiftDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);
	SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
	((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0);

	UpdateData(FALSE);
	return true;
}


void CSetSpecialShiftDlg::DisplayDateColumn(COleDateTime tStartDate, int nStartColumn, int nPeriod)
{
	COleDateTime tTemp = tStartDate;
	COleDateTimeSpan tSpan(1, 0, 0, 0);  // 하루 증가

	CString str;
	int nCol, yoil;
	for(int i=0; i< nStartColumn+nPeriod; i++)
	{
		nCol = nStartColumn + i;
		yoil = tTemp.GetDayOfWeek();
		
		str.Format("%02d", tTemp.GetDay());
		m_Grid.SetItemText(0, nCol, str);
		str = sc.yoil[yoil-1];
		m_Grid.SetItemText(1, nCol, str);
		if(str == theApp.multiLang->GetTextItem(TDC_DAYOFWEEK0)) // 일요일
		{
			m_Grid.SetItemTextColor(0, nCol, m_crTxtHoliday);
			m_Grid.SetItemTextColor(1, nCol, m_crTxtHoliday);
		}
		else 
		{
			m_Grid.SetItemTextColor(0, nCol, m_crTxtNormal);
			m_Grid.SetItemTextColor(1, nCol, m_crTxtNormal);
		}
		tTemp += tSpan;
	}
}

void CSetSpecialShiftDlg::OnGridEndEdit(NMHDR *pNotifyStruct, LRESULT* pResult)
{
	NM_GRIDVIEW* pItem = (NM_GRIDVIEW*) pNotifyStruct;
	int nRow = pItem->iRow, nCol = pItem->iColumn;
	CString strCode = m_Grid.GetItemText(nRow, nCol);
	long nCellData;
	char sDefCode[5] = {0,};
	nCellData = m_Grid.GetItemData(nRow, nCol);
	memcpy(sDefCode, &nCellData, 4);
	m_Grid.SetItemData(nRow, 0, 1); // 첫 칼럼에 수정 플레그 처리
	if(strCode != sDefCode) // 근태 지정 코드 변경
	{
		m_Grid.SetItemBkColor(nRow, nCol, m_crBkSpecial);
	}
	else
	{
		m_Grid.SetItemBkColor(nRow, nCol, m_crBkDefault);
	}
	*pResult = 0;
}

void CSetSpecialShiftDlg::OnGridRClick(NMHDR *pNotifyStruct, LRESULT* /*pResult*/)
{
    NM_GRIDVIEW* pItem = (NM_GRIDVIEW*) pNotifyStruct;

	if(pItem->iRow < 2 || pItem->iColumn < 6) return; // 수정불가 항목임

	if(m_Grid.m_SelectedCellMap.GetStartPosition() == NULL) // 선택된거 없으면 현재꺼를 선택하고 진행함.(단 선택된거 있으면 그것을 처리함)
	{
		m_Grid.SetSelectCell(pItem->iRow, pItem->iColumn);
	}

	RECT	rc;
	m_Grid.GetCellRect(pItem->iRow, pItem->iColumn, &rc);

	POINT	pt;
	pt.x = rc.right;
	pt.y = rc.bottom;
	GetDlgItem(IDC_GR_SHIFT)->GetWindowRect(&rc);
	pt.x += rc.left;
	pt.y += rc.top;
	CSelectShiftDlg	dlg;
	dlg.m_posX = pt.x;
	dlg.m_posY = pt.y;
	if(dlg.DoModal() == IDCANCEL) return;
	CString	strCode = dlg.m_strCode;
	long nCellData;
	char sDefCode[5] = {0,};
	// 선택된 모든 셀에 대한 변경작업
    for (POSITION pos = m_Grid.m_SelectedCellMap.GetStartPosition(); pos != NULL; )
    {
		DWORD key;
        CCellID cell;
		m_Grid.m_SelectedCellMap.GetNextAssoc(pos, key, (CCellID&)cell);
		// 해당 셀 변경
		CString	strNewCode;
		nCellData = m_Grid.GetItemData(cell.row, cell.col);
		memcpy(sDefCode, &nCellData, 4);
		if(!strcmp(strCode, NONE_DEFINED2)) strNewCode = sDefCode;
		else strNewCode = strCode;
		// 변경처리
		CString test = m_Grid.GetItemText(cell.row, cell.col);
		if(strNewCode != m_Grid.GetItemText(cell.row, cell.col))
		{
			m_Grid.SetItemData(cell.row, 0, 1); // Row 수정 플레그 처리
			m_Grid.SetItemText(cell.row, cell.col, strNewCode);
			if(strNewCode != sDefCode) // 근태 지정 코드 변경
			{
				m_Grid.SetItemBkColor(cell.row, cell.col, m_crBkSpecial);
			}
			else
			{
				m_Grid.SetItemBkColor(cell.row, cell.col, m_crBkDefault);
			}
		}
    }
	// 선택 해제
	m_Grid.SetSelectCell(-1,-1);
}

// 본래 근태에 따른 코드 자기 셀에 저장해둠
void CSetSpecialShiftDlg::OnBtSearch() 
{
	if(!UpdateData(TRUE)) return;

	int nCol, nRow;

	// 이전 자료 모두 삭제
	m_Grid.DeleteAllRowItem();

	// 헤드부분 변경(날짜관련 정보)
	SetColumnProperty(m_tDate, m_nColEdit, m_period);
	m_tStartDate = m_tDate;

	// 사용자 리스트 작성
	stCodeName	*pCN;
	stWorkData	*pwd;
	long	nCellData = 0;
	CString	str;
	CListCtrl *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		if(m_sOffice.Left(GetCodeSize(m_sOffice)) != NONE_DEFINED)
		{
			str = pList->GetItemText(nItem, EMP_OFFICE);
			if(m_sOffice.Left(GetCodeSize(m_sOffice)) != str.Left(GetCodeSize(str))) continue;
		}
		if(m_sPost.Left(GetCodeSize(m_sPost)) != NONE_DEFINED)
		{
			str = pList->GetItemText(nItem, EMP_POST);
			if(m_sPost.Left(GetCodeSize(m_sPost)) != str.Left(GetCodeSize(str))) continue;
		}
	
		// 하나씩 읽어서 집어넣자
		str = pList->GetItemText(nItem, EMP_ID);
		nRow = m_Grid.InsertRow(str);
		m_Grid.SetItemData(nRow, 0, 0); // 수정플레그 Clear
		str = pList->GetItemText(nItem, EMP_NAME); 
		m_Grid.SetItemText(nRow, 1, str);
		str = pList->GetItemText(nItem, EMP_UNIQUE); 
		m_Grid.SetItemText(nRow, 2, str);
		str = pList->GetItemText(nItem, EMP_OFFICE); 
		m_Grid.SetItemText(nRow, 3, str);
		str = pList->GetItemText(nItem, EMP_POST); 
		m_Grid.SetItemText(nRow, 4, str);
		str = pList->GetItemText(nItem, EMP_WORK); 
		m_Grid.SetItemText(nRow, 5, str);
		// 근태 규정 근무 코드 표시(수정플레그 Clear)
		pCN = FindCodeNameWithCode(sc.listWork, str.Left(4));
		if(pCN != NULL && strcmp(pCN->code, NONE_DEFINED))
		{
			pwd = (stWorkData*)pCN->pInfo;

			COleDateTime	tBasicDay;
			tBasicDay.SetDateTime(StrToVal((BYTE*)&pwd->BasicDay[0], 4, 10), StrToVal((BYTE*)&pwd->BasicDay[4], 2, 10), StrToVal((BYTE*)&pwd->BasicDay[6], 2, 10),
				m_tDate.GetHour(), m_tDate.GetMinute(), m_tDate.GetSecond());

			COleDateTimeSpan tSpan = m_tDate - tBasicDay;
			long step = tSpan.GetDays();
			step = step % pwd->SpinCount;
			if(step < 0) step += pwd->SpinCount;
			// 주어진 기간동안 Looping
			for(int idx=0; idx < 31; idx++)
			{
				nCol = m_nColEdit + idx;
				str.Format("%.2s", &pwd->ShiftCode[2*step]);
				m_Grid.SetItemText(nRow, nCol, str);
				memcpy(&nCellData, str.GetBuffer(0), 2);
				m_Grid.SetItemData(nRow, nCol, nCellData);
				str = m_Grid.GetItemText(1, nCol);
				if(str == theApp.multiLang->GetTextItem(TDC_DAYOFWEEK0))
					m_Grid.SetItemTextColor(nRow, nCol, m_crTxtHoliday);
				else
					m_Grid.SetItemTextColor(nRow, nCol, m_crTxtNormal);
				
				step++; if(step >= pwd->SpinCount) step = 0;
			}
		}
		else // 모두 미지정으로 처리
		{
			for(int idx=0; idx < 31; idx++)
			{
				nCol = m_nColEdit + idx;
				str = NONE_DEFINED2;
				m_Grid.SetItemText(nRow, nCol, str);
				memcpy(&nCellData, str.GetBuffer(0), 2);
				m_Grid.SetItemData(nRow, nCol, nCellData);
				str = m_Grid.GetItemText(1, nCol);
				if(str == theApp.multiLang->GetTextItem(TDC_DAYOFWEEK0))
					m_Grid.SetItemTextColor(nRow, nCol, m_crTxtHoliday);
				else
					m_Grid.SetItemTextColor(nRow, nCol, m_crTxtNormal);
			}
		}
		// 특별 근무 읽어서 표시
		DisplaySpecialShift(m_tStartDate, 31);
	}
	m_Grid.Invalidate();
}

void CSetSpecialShiftDlg::DisplaySpecialShift(COleDateTime tStartDate, long nDays)
{
	int nRow, nCol;

	char sPeriod1[15], sPeriod2[15];
	COleDateTime	tDate;
	COleDateTimeSpan tSpan(nDays, 0, 0, 0);
	tDate = tStartDate;
	sprintf(sPeriod1, "%04d%02d%02d", tDate.GetYear(), tDate.GetMonth(), tDate.GetDay());
	tDate += tSpan;
	sprintf(sPeriod2, "%04d%02d%02d", tDate.GetYear(), tDate.GetMonth(), tDate.GetDay());

	long	d_uid;			long l_uid;
	char	d_date[15];		long l_date;
	char	d_code[SIZE_CODE4+1];		long l_code;
	CString strQ;
	strQ.Format("where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	BYTE retVal = theApp.udb.dbFetchRead("wSpecialShift", 3, strQ,
		"L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid,
		"C_WorkDate", COL_CHAR, d_date, sizeof d_date, &l_date,
		"C_ShiftCode", COL_CHAR, d_code, sizeof d_code, &l_code);
	while(retVal == RSP_OK)
	{
		d_uid = 0; d_date[0] = d_code[0] = 0x00; 
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			nRow = m_Grid.FindItem(0, Val2Str(d_uid, sc.uidCipher));
			nCol = GetDiffDays(sPeriod1, d_date) + m_nColEdit;
			m_Grid.SetItemText(nRow, nCol, d_code);
			m_Grid.SetItemBkColor(nRow, nCol, m_crBkSpecial);
		}
	}

	theApp.udb.dbFetchEnd();

}

void CSetSpecialShiftDlg::OnBtSave()
{
	CString	str;
	long	nCellData;
	char	sDefCode[5] = {0,};
	CString	strCode;
	int nRow, nCol;
	int nCntRow = m_Grid.GetRowCount();
	int nCntCol = m_Grid.GetColumnCount();
	
	// 수정된 코드 이상 체크
	for(nRow=2; nRow < nCntRow; nRow++)
	{
		if(m_Grid.GetItemData(nRow, 0) == 0) continue; // 수정된것 없음
		for(nCol=m_nColEdit; nCol<nCntCol; nCol++)
		{
			strCode = m_Grid.GetItemText(nRow, nCol);
			if(strCode == NONE_DEFINED2)
			{
				m_Grid.SetSelectCell(nRow, nCol);
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SHIFT));
				return;
			}

			stCodeName *pCN = FindCodeNameWithCode(sc.listShift, strCode);
			if(pCN == NULL)
			{
				m_Grid.SetSelectCell(nRow, nCol);
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SHIFT));
				return;
			}
		}
	}
	// 특별 근무로 수정된것 저장(수정사용자 자료 일단 삭제 후 변경자료 저장)
	char sPeriod1[15], sPeriod2[15];
	COleDateTime	tDate;
	COleDateTimeSpan tSpan(31, 0, 0, 0);
	tDate = m_tStartDate;
	sprintf(sPeriod1, "%04d%02d%02d", tDate.GetYear(), tDate.GetMonth(), tDate.GetDay());
	tDate += tSpan;
	sprintf(sPeriod2, "%04d%02d%02d", tDate.GetYear(), tDate.GetMonth(), tDate.GetDay());
	BYTE	retVal;
	CString strQ;
	long	nUid;
	CString strDate;
	for(nRow=2; nRow < nCntRow; nRow++)
	{
		if(m_Grid.GetItemData(nRow, 0) == 0) continue; // 수정된것 없음 패스
		// 이전 자료 삭제
		nUid = atol(m_Grid.GetItemText(nRow, 0));
		strQ.Format("where L_UID = %d and C_WorkDate >= '%s' and C_WorkDate <= '%s'", nUid, sPeriod1, sPeriod2);
		retVal = theApp.udb.dbRecordDelete("wSpecialShift", strQ);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:wSpecialShift] Fail to Set Special Shift Code");
			break;
		}

		//  변경된것 삽입
		for(nCol=m_nColEdit; nCol<nCntCol; nCol++)
		{
			strCode = m_Grid.GetItemText(nRow, nCol);
			nCellData = m_Grid.GetItemData(nRow, nCol);
			memcpy(sDefCode, &nCellData, 4);
			if(strCode == sDefCode) continue; // 기본 근태 규정 근무는 통과
			// DB 에 삽입
			tSpan.SetDateTimeSpan(nCol-m_nColEdit, 0, 0,0);
			tDate = m_tStartDate + tSpan;
			strDate.Format("%04d%02d%02d", tDate.GetYear(), tDate.GetMonth(), tDate.GetDay());

			retVal = theApp.udb.dbRecordWrite("wSpecialShift", 3,
				"L_UID", COL_LONG, &nUid, 4,
				"C_WorkDate", COL_CHAR, strDate, strDate.GetLength(),
				"C_ShiftCode", COL_CHAR, strCode, strCode.GetLength());
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:wSpecialShift] Fail to Set Special Shift Code");
				break;
			}
		}
	}

	if(nRow >= nCntRow) // 모두 처리
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
}

void CSetSpecialShiftDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CSetSpecialShiftDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetSpecialShiftDlg::OnBtPaper() 
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, "SetSpecialShiftDlg");
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, "SetSpecialShiftDlg");
}

void CSetSpecialShiftDlg::OnBtPrint() 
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

void CSetSpecialShiftDlg::OnFilePrint() 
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

void CSetSpecialShiftDlg::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, "SetSpecialShiftDlg");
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

	int totline = m_Grid.GetRowCount()-1; // 헤드 제외
	if(totline % nPageLines == 0) 
		m_nMaxPage = max(1, int(totline/nPageLines));
	else
		m_nMaxPage = max(1, int(totline/nPageLines)+1);
	pInfo->SetMaxPage(m_nMaxPage);
    pInfo->m_nCurPage = 1; // start printing at page# 1
}

void CSetSpecialShiftDlg::UserPrint(UINT wParam, LONG lParam)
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
	strTitle.Format("[ %s: ", theApp.multiLang->GetTextItem(TDC_STARTDATE));
	strTemp.Format("%04d.%02d.%02d", m_tDate.GetYear(), m_tDate.GetMonth(), m_tDate.GetDay());
	strTitle += strTemp;
	strTemp.Format("  %s:%d ]", theApp.multiLang->GetTextItem(TDS_PROCESSING_DAYS), m_period);
	strTitle += strTemp;
	pDC->DrawText(strTitle, &rect, DT_RIGHT | DT_SINGLELINE | DT_BOTTOM);

	//리스트내용 인쇄
	m_Grid.PrintGrid(pDC->m_hDC, tx, ty, mx, m_Grid.GetColumnCount(), nPageLines, nPageLines*(pInfo->m_nCurPage-1));

	//페이지번호 인쇄
	strTemp.Format("%d / %d", pInfo->m_nCurPage, m_nMaxPage);
	rect.SetRect(0, my+(nPageLines+2)*lgab,tx,my+(nPageLines+3)*lgab);
	pDC->DrawText(strTemp, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	
	pDC->SelectObject(oldfont);
	lfont.DeleteObject();
	sfont.DeleteObject();
}

void CSetSpecialShiftDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}

void CSetSpecialShiftDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void CSetSpecialShiftDlg::OnBtFilesave() 
{
	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("SetSpecialShift_%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		if(WriteGridToFile(m_Grid, sPath)) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
		else AfxMessageBox("Please, Check file.!!!");
	}
}


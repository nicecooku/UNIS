// ViewWork.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MainFrm.h"
#include "ViewWork.h"

#include "RegWorkShiftDlg.h"
#include "RegWorkTypeDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CViewWork

IMPLEMENT_DYNCREATE(CViewWork, CFormView)

void CViewWork::RefreshControls()
{
	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_WORK_INFO))
		.SetFontSize(16).SetFontBold(true);

	// Text 변경
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_ST_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_WORK_INFO));
	GetDlgItem(IDC_ST_SHIFT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_SHIFT_INFO));
}

CViewWork::CViewWork()
	: CFormView(CViewWork::IDD)
{
	//{{AFX_DATA_INIT(CViewWork)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	
	after_initial = 0;
}

CViewWork::~CViewWork()
{
}

void CViewWork::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewWork)
	DDX_Control(pDX, IDC_LC_SHIFT, m_lcShift);
	DDX_Control(pDX, IDC_LC_WORK, m_lcWork);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewWork, CFormView)
	//{{AFX_MSG_MAP(CViewWork)
	ON_WM_SIZE()
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_WORK, OnDblclkLcWork)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_SHIFT, OnDblclkLcShift)
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewWork diagnostics

#ifdef _DEBUG
void CViewWork::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewWork::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewWork message handlers
void CViewWork::ResetColumn_Shift()
{
	m_lcShift.SetColumnWidth(0, 55);
	m_lcShift.SetColumnWidth(1, 130);
	m_lcShift.SetColumnWidth(2, 250);
	m_lcShift.SetColumnWidth(3, 120);
	m_lcShift.SetColumnWidth(4, 120);
	m_lcShift.SetColumnWidth(5, 120);
	m_lcShift.SetColumnWidth(6, 120);
	m_lcShift.SetColumnWidth(7, 120);
}

void CViewWork::ResetColumn_Work()
{
	m_lcWork.SetColumnWidth(0, 85);
	m_lcWork.SetColumnWidth(1, 130);
	m_lcWork.SetColumnWidth(2, 140);
	m_lcWork.SetColumnWidth(3, 140);
	m_lcWork.SetColumnWidth(4, 140);
	m_lcWork.SetColumnWidth(5, 80);
	m_lcWork.SetColumnWidth(6, 220);

}

void CViewWork::OnBtResetColumn()
{
	ResetColumn_Shift();
	ResetColumn_Work();
}

void CViewWork::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	RefreshControls();

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	m_lcShift.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lcShift.InsertColumn(0, theApp.multiLang->GetTextItem(TDC_SHORTCODE), LVCFMT_CENTER);
	m_lcShift.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT);
	m_lcShift.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_RANGE_TIME), LVCFMT_CENTER);
	m_lcShift.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_SHIFT_SET1), LVCFMT_CENTER);
	m_lcShift.InsertColumn(4, theApp.multiLang->GetTextItem(TDC_SHIFT_SET2), LVCFMT_CENTER);
	m_lcShift.InsertColumn(5, theApp.multiLang->GetTextItem(TDC_SHIFT_SET3), LVCFMT_CENTER);
	m_lcShift.InsertColumn(6, theApp.multiLang->GetTextItem(TDC_SHIFT_SET4), LVCFMT_CENTER);
	m_lcShift.InsertColumn(7, theApp.multiLang->GetTextItem(TDC_SHIFT_SET5), LVCFMT_CENTER);
	m_lcShift.SetRowHeight(16);

	m_lcWork.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lcWork.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER);
	m_lcWork.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT);
	m_lcWork.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_HOLIDAYINFO), LVCFMT_LEFT);
	m_lcWork.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_HOLIDAYSHIFT), LVCFMT_LEFT);
	m_lcWork.InsertColumn(4, theApp.multiLang->GetTextItem(TDC_BASICDAY), LVCFMT_CENTER);
	m_lcWork.InsertColumn(5, theApp.multiLang->GetTextItem(TDC_SPIN_COUNT), LVCFMT_CENTER);
	m_lcWork.InsertColumn(6, theApp.multiLang->GetTextItem(TDC_SET_SHIFT), LVCFMT_LEFT);
	m_lcWork.SetRowHeight(16);

	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	if(!LoadListColumnWidth(m_lcShift, "CViewWork_Shift")) ResetColumn_Shift();
	if(!LoadListColumnWidth(m_lcWork, "CViewWork_Work")) ResetColumn_Work();

	InitializeData();

	after_initial = 1;

	UpdateData(FALSE);
}

void CViewWork::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);

	SaveListColumnWidth(m_lcShift, "CViewWork_Shift");
	SaveListColumnWidth(m_lcWork, "CViewWork_Work");

	CFormView::OnDestroy();
}

void CViewWork::InitializeData()
{
	CString	str;

	// 근무 정보 표시
	m_lcShift.DeleteAllItems();

	long	cnt = 0;
	stCodeName	*pCN = NULL;
	stShiftData	*psd;
	
	POSITION	pos;
	for(pos=sc.listShift.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)sc.listShift.GetAt(pos);
		if(pCN && strcmp(pCN->code, NONE_DEFINED2))
		{
			m_lcShift.InsertItem(cnt, pCN->code);
			m_lcShift.SetItemText(cnt, 1, pCN->name);
			psd = (stShiftData*)pCN->pInfo;	
			str.Format("%s %s %s", ConvDHHMMfromMinute(psd->RangeTime1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(psd->RangeTime2));
			if(psd->MultiRange == 1) // 다중 출퇴근 구간
			{
				str += "(";
				CString strRange;
				if(psd->Range1tm1 != -1 && psd->Range1tm2 != -1) 
					strRange.Format("%s %s %s", ConvDHHMMfromMinute(psd->Range1tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(psd->Range1tm2));
				str += strRange;
				str += ",";
				if(psd->Range2tm1 != -1 && psd->Range2tm2 != -1) 
					strRange.Format("%s %s %s", ConvDHHMMfromMinute(psd->Range2tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(psd->Range2tm2));
				str += strRange;
				str += ",";
				if(psd->Range3tm1 != -1 && psd->Range3tm2 != -1) 
					strRange.Format("%s %s %s", ConvDHHMMfromMinute(psd->Range3tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(psd->Range3tm2));
				str += strRange;
				str += ",";
				if(psd->Range4tm1 != -1 && psd->Range4tm2 != -1) 
					strRange.Format("%s %s %s", ConvDHHMMfromMinute(psd->Range4tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(psd->Range4tm2));
				str += strRange;
				str += ")";
			}
			m_lcShift.SetItemText(cnt, 2, str);
			m_lcShift.SetItemText(cnt, 3, GetWorkTimeName(psd->SF1.Work));
			m_lcShift.SetItemText(cnt, 4, GetWorkTimeName(psd->SF2.Work));
			m_lcShift.SetItemText(cnt, 5, GetWorkTimeName(psd->SF3.Work));
			m_lcShift.SetItemText(cnt, 6, GetWorkTimeName(psd->SF4.Work));
			m_lcShift.SetItemText(cnt, 7, GetWorkTimeName(psd->SF5.Work));
			m_lcShift.SetItemData(cnt, (int)psd);
			cnt++;
		}
		sc.listShift.GetNext(pos);
	}

	// 근태 정보 표시
	m_lcWork.DeleteAllItems();
	cnt = 0;
	COleDateTime	tTemp;
	stWorkData	*pwd;
	CString	strCode;
	int	i;
	
	for(pos=sc.listWork.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)sc.listWork.GetAt(pos);
		if(pCN && strcmp(pCN->code, NONE_DEFINED))
		{
			m_lcWork.InsertItem(cnt, pCN->code);
			m_lcWork.SetItemText(cnt, 1, pCN->name);
			pwd = (stWorkData*)pCN->pInfo;	
			str = GetCodeNameString(sc.listHoliday, pwd->HoliCode);
			m_lcWork.SetItemText(cnt, 2, str);
			str = GetCodeNameString(sc.listShift, pwd->HoliShift);
			m_lcWork.SetItemText(cnt, 3, str);
			tTemp.SetDate(StrToVal((BYTE*)&pwd->BasicDay[0], 4, 10), StrToVal((BYTE*)&pwd->BasicDay[4], 2, 10), StrToVal((BYTE*)&pwd->BasicDay[6], 2, 10));
			str.Format("%.4s/%.2s/%.2s(%s)", &pwd->BasicDay[0], &pwd->BasicDay[4], &pwd->BasicDay[6], sc.yoil[tTemp.GetDayOfWeek()-1]);
			m_lcWork.SetItemText(cnt, 4, str);
			str.Format("%d", pwd->SpinCount);
			m_lcWork.SetItemText(cnt, 5, str);
			str = "";
			for(i=0; i<pwd->SpinCount; i++)
			{
				strCode.Format("(%.2s)", &pwd->ShiftCode[i*2]);
				str += strCode;
			}
			str += theApp.multiLang->GetTextItem(TDC_REPEATDATE);
			m_lcWork.SetItemText(cnt, 6, str);
			m_lcWork.SetItemData(cnt, (int)pwd);

			cnt++;
		}
		sc.listWork.GetNext(pos);
	}

}

LRESULT CViewWork::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;
	
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	if(ph.Command == CMD_BROADCAST_SYNCH_DATA)
	{
		if(ph.ClientID == sc.cid) return 0L;	// 본인것 제외
	
		if(ph.Param1 == JOB_CLASS_SHIFT) // 근무코드(2자리)
		{
			char	sCode[SIZE_CODE2+1]={0,};
			memcpy(sCode, ph.Param3, SIZE_CODE2);
			if(ph.Param2 == JOB_PROC_INSERT)
			{
				InsertViewItemWithShiftCode(sCode); // Shift 추가
			}
			else if(ph.Param2 == JOB_PROC_MODIFY)
			{
				ModifyViewItemWithShiftCode(sCode); // Shift 수정
			}
			else if(ph.Param2 == JOB_PROC_DELETE) 
			{
				DeleteViewItemWithShiftCode(sCode); // Shift 삭제
			}
		}

		if(ph.Param1 == JOB_CLASS_WORK) // 근태코드(4자리)
		{
			char	sCode[SIZE_CODE4+1]={0,};
			memcpy(sCode, ph.Param3, SIZE_CODE4);
			if(ph.Param2 == JOB_PROC_INSERT)
			{
				InsertViewItemWithWorkCode(sCode); // Work 추가
			}
			else if(ph.Param2 == JOB_PROC_MODIFY)
			{
				ModifyViewItemWithWorkCode(sCode); // Work 수정
			}
			else if(ph.Param2 == JOB_PROC_DELETE) 
			{
				DeleteViewItemWithWorkCode(sCode); // Work 삭제
			}
		}
	}
	return 0L;
}

bool CViewWork::InsertViewItemWithWorkCode(LPCSTR sCode)
{
	// 해당 코드의 정보 읽어 리스트 추가
	stWorkData	wd;
	char	sName[SIZE_NAME+1];
	long	l_size = 4;
	long	len;

	CString	strQ;
	strQ.Format(" where C_Code = '%s'", sCode);
	BYTE retVal = theApp.udb.dbRecordRead("tWorkType", 96, strQ,
		"C_Name", COL_VCHAR, sName, sizeof sName, &len,
		"C_BasicDay", COL_CHAR, wd.BasicDay, sizeof wd.BasicDay, &len,
		"L_SpinCount", COL_LONG, &wd.SpinCount, l_size, &len,
		"C_ShiftCode", COL_VCHAR, wd.ShiftCode, sizeof wd.ShiftCode, &len,
		"C_HoliCode", COL_CHAR, wd.HoliCode, sizeof wd.HoliCode, &len,
		"C_HoliShift", COL_CHAR, wd.HoliShift, sizeof wd.HoliShift, &len,
		"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size, &len,
		"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size, &len,
		"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size, &len,
		"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size, &len,
		"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size, &len,
		"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size, &len,
		"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size, &len,
		"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size, &len,
		"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size, &len,
		"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size, &len,
		"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size, &len,
		"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size, &len,
		"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size, &len,
		"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size, &len,
		"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size, &len,
		"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size, &len,
		"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size, &len,
		"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size, &len,
		"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size, &len,
		"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size, &len,
		"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size, &len,
		"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size, &len,
		"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size, &len,
		"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size, &len,
		"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size, &len,
		"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size, &len,
		"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size, &len,
		"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size, &len,
		"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size, &len,
		"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size, &len,
		"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size, &len,
		"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size, &len,
		"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size, &len,
		"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size, &len,
		"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size, &len,
		"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size, &len,
		"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size, &len,
		"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size, &len,
		"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size, &len,
		"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size, &len,
		"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size, &len,
		"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size, &len,
		"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size, &len,
		"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size, &len,
		"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size, &len,
		"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size, &len,
		"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size, &len,
		"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size, &len,
		"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size, &len,
		"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size, &len,
		"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size, &len,
		"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size, &len,
		"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size, &len,
		"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size, &len,
		"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size, &len,
		"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size, &len,
		"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size, &len,
		"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size, &len,
		"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size, &len,
		"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size, &len,
		"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size, &len,
		"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size, &len,
		"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size, &len,
		"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size, &len,
		"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size, &len,
		"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size, &len,
		"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size, &len,
		"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size, &len,
		"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size, &len,
		"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size, &len,
		"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size, &len,
		"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size, &len,
		"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size, &len,
		"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size, &len,
		"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size, &len,
		"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size, &len,
		"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size, &len,
		"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size, &len,
		"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size, &len,
		"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size, &len,
		"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size, &len,
		"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size, &len,
		"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size, &len,
		"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size, &len,
		"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size, &len,
		"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size, &len,
		"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size, &len,
		"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size, &len,
		"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size, &len,
		"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size, &len);

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:tWorkType] Fail to Insert View Work Data.!!!");
		return false;
	}
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sCode;
	int nItem = m_lcWork.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		// 리스트에 추가함.
		stCodeName* pCN = InsertCodeNameList(sc.listWork, sCode, sName, &wd, sizeof(stWorkData));
		// View List 추가
		CString		str, strCode;
		COleDateTime	tTemp;
		m_lcWork.InsertItem(0, sCode);
		m_lcWork.SetItemText(0, 1, sName);
		str = GetCodeNameString(sc.listHoliday, wd.HoliCode);
		m_lcWork.SetItemText(0, 2, str);
		str = GetCodeNameString(sc.listShift, wd.HoliShift);
		m_lcWork.SetItemText(0, 3, str);
		tTemp.SetDate(StrToVal((BYTE*)&wd.BasicDay[0], 4, 10), StrToVal((BYTE*)&wd.BasicDay[4], 2, 10), StrToVal((BYTE*)&wd.BasicDay[6], 2, 10));
		str.Format("%.4s/%.2s/%.2s(%s)", &wd.BasicDay[0], &wd.BasicDay[4], &wd.BasicDay[6], sc.yoil[tTemp.GetDayOfWeek()-1]);
		m_lcWork.SetItemText(0, 4, str);
		str.Format("%d", wd.SpinCount);
		m_lcWork.SetItemText(0, 5, str);
		str = "";
		for(int i=0; i<wd.SpinCount; i++)
		{
			strCode.Format("(%.2s)", &wd.ShiftCode[i*2]);
			str += strCode;
		}
		str += theApp.multiLang->GetTextItem(TDC_REPEATDATE);
		m_lcWork.SetItemText(0, 6, str);
		m_lcWork.SetItemData(0, (DWORD)pCN->pInfo);
	}
	return true;
}

bool CViewWork::ModifyViewItemWithWorkCode(LPCSTR sCode)
{
	// 해당 코드의 정보 읽어 리스트 수정
	stWorkData	wd;
	char	sName[SIZE_NAME+1];
	long	l_size = 4;
	long	len;

	CString	strQ;
	strQ.Format(" where C_Code = '%s'", sCode);
	BYTE retVal = theApp.udb.dbRecordRead("tWorkType", 96, strQ,
		"C_Name", COL_VCHAR, sName, sizeof sName, &len,
		"C_BasicDay", COL_CHAR, wd.BasicDay, sizeof wd.BasicDay, &len,
		"L_SpinCount", COL_LONG, &wd.SpinCount, l_size, &len,
		"C_ShiftCode", COL_VCHAR, wd.ShiftCode, sizeof wd.ShiftCode, &len,
		"C_HoliCode", COL_CHAR, wd.HoliCode, sizeof wd.HoliCode, &len,
		"C_HoliShift", COL_CHAR, wd.HoliShift, sizeof wd.HoliShift, &len,
		"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size, &len,
		"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size, &len,
		"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size, &len,
		"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size, &len,
		"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size, &len,
		"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size, &len,
		"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size, &len,
		"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size, &len,
		"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size, &len,
		"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size, &len,
		"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size, &len,
		"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size, &len,
		"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size, &len,
		"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size, &len,
		"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size, &len,
		"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size, &len,
		"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size, &len,
		"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size, &len,
		"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size, &len,
		"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size, &len,
		"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size, &len,
		"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size, &len,
		"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size, &len,
		"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size, &len,
		"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size, &len,
		"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size, &len,
		"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size, &len,
		"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size, &len,
		"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size, &len,
		"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size, &len,
		"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size, &len,
		"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size, &len,
		"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size, &len,
		"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size, &len,
		"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size, &len,
		"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size, &len,
		"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size, &len,
		"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size, &len,
		"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size, &len,
		"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size, &len,
		"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size, &len,
		"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size, &len,
		"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size, &len,
		"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size, &len,
		"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size, &len,
		"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size, &len,
		"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size, &len,
		"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size, &len,
		"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size, &len,
		"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size, &len,
		"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size, &len,
		"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size, &len,
		"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size, &len,
		"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size, &len,
		"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size, &len,
		"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size, &len,
		"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size, &len,
		"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size, &len,
		"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size, &len,
		"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size, &len,
		"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size, &len,
		"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size, &len,
		"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size, &len,
		"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size, &len,
		"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size, &len,
		"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size, &len,
		"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size, &len,
		"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size, &len,
		"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size, &len,
		"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size, &len,
		"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size, &len,
		"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size, &len,
		"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size, &len,
		"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size, &len,
		"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size, &len,
		"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size, &len,
		"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size, &len,
		"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size, &len,
		"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size, &len,
		"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size, &len,
		"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size, &len,
		"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size, &len,
		"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size, &len,
		"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size, &len,
		"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size, &len,
		"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size, &len,
		"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size, &len,
		"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size, &len,
		"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size, &len,
		"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size, &len);

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:tWorkType] Fail to Modify View Work Data.!!!");
		return false;
	}
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sCode;
	int nItem = m_lcWork.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		// 리스트 수정함
		stCodeName* pCN = FindCodeNameWithCode(sc.listWork, sCode);
		strcpy(pCN->name, sName);
		memcpy(pCN->pInfo, &wd, sizeof stWorkData);

		// View List 수정
		CString		str, strCode;
		COleDateTime	tTemp;
		m_lcWork.SetItemText(nItem, 1, sName);
		str = GetCodeNameString(sc.listHoliday, wd.HoliCode);
		m_lcWork.SetItemText(nItem, 2, str);
		str = GetCodeNameString(sc.listShift, wd.HoliShift);
		m_lcWork.SetItemText(nItem, 3, str);
		tTemp.SetDate(StrToVal((BYTE*)&wd.BasicDay[0], 4, 10), StrToVal((BYTE*)&wd.BasicDay[4], 2, 10), StrToVal((BYTE*)&wd.BasicDay[6], 2, 10));
		str.Format("%.4s/%.2s/%.2s(%s)", &wd.BasicDay[0], &wd.BasicDay[4], &wd.BasicDay[6], sc.yoil[tTemp.GetDayOfWeek()-1]);
		m_lcWork.SetItemText(nItem, 4, str);
		str.Format("%d", wd.SpinCount);
		m_lcWork.SetItemText(nItem, 5, str);
		str = "";
		for(int i=0; i<wd.SpinCount; i++)
		{
			strCode.Format("(%.2s)", &wd.ShiftCode[i*2]);
			str += strCode;
		}
		str += theApp.multiLang->GetTextItem(TDC_REPEATDATE);
		m_lcWork.SetItemText(nItem, 6, str);
	}
	return true;
}

bool CViewWork::DeleteViewItemWithWorkCode(LPCSTR sCode)
{
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sCode;
	int nItem = m_lcWork.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		// 리스트 삭제
		DeleteCodeNameWithCode(sc.listWork, sCode);
		// View List 삭제
		m_lcWork.DeleteItem(nItem);
		m_lcWork.Invalidate();
	}
	return true;
}

bool CViewWork::InsertViewItemWithShiftCode(LPCSTR sCode)
{
	// 해당 코드의 정보 읽어 리스트 추가
	stShiftData	sd;
	char	sName[SIZE_NAME+1];
	long	l_size = 4;
	long	len;

	CString	strQ;
	strQ.Format(" where C_Code = '%s'", sCode);
	BYTE retVal = theApp.udb.dbRecordRead("wWorkShift", 82, strQ,
				"C_Name", COL_VCHAR, sName, sizeof sName, &len,
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size, &len,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size, &len,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size, &len,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size, &len,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size, &len,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size, &len,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size, &len,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size, &len,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size, &len,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size, &len,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size, &len,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size, &len,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size, &len,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size, &len,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size, &len,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size, &len,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size, &len,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size, &len,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size, &len,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size, &len,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size, &len,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size, &len,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size, &len,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size, &len,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size, &len,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size, &len,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size, &len,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size, &len,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size, &len,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size, &len,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size, &len,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size, &len,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size, &len,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size, &len,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size, &len,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size, &len,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size, &len,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size, &len,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size, &len,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size, &len,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size, &len,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size, &len,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size, &len,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size, &len,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size, &len,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size, &len,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size, &len,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size, &len,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size, &len,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size, &len,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size, &len,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size, &len,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size, &len,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size, &len,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size, &len,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size, &len,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size, &len,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size, &len,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size, &len,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size, &len,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size, &len,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size, &len,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size, &len,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size, &len,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size, &len,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size, &len,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size, &len,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size, &len,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size, &len,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size, &len,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size, &len,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size, &len,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size, &len,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size, &len,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size, &len,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size, &len,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size, &len,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size, &len,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size, &len,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size, &len,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size, &len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:wWorkShift] Fail to Insert View Work Data.!!!");
		return false;
	}
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sCode;
	int nItem = m_lcShift.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		// 리스트에 추가함.
		stCodeName* pCN = InsertCodeNameList(sc.listShift, sCode, sName, &sd, sizeof(stShiftData));
		// View List 추가(Shift List)
		CString		str;
		m_lcShift.InsertItem(0, sCode);
		m_lcShift.SetItemText(0, 1, sName);
		if(sd.MultiRange == 1) // 다중 출퇴근 구간
		{
			str += "(";
			CString strRange;
			if(sd.Range1tm1 != -1 && sd.Range1tm2 != -1) 
				strRange.Format("%s %s %s", ConvDHHMMfromMinute(sd.Range1tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(sd.Range1tm2));
			str += strRange;
			str += ",";
			if(sd.Range2tm1 != -1 && sd.Range2tm2 != -1) 
				strRange.Format("%s %s %s", ConvDHHMMfromMinute(sd.Range2tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(sd.Range2tm2));
			str += strRange;
			str += ",";
			if(sd.Range3tm1 != -1 && sd.Range3tm2 != -1) 
				strRange.Format("%s %s %s", ConvDHHMMfromMinute(sd.Range3tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(sd.Range3tm2));
			str += strRange;
			str += ",";
			if(sd.Range4tm1 != -1 && sd.Range4tm2 != -1) 
				strRange.Format("%s %s %s", ConvDHHMMfromMinute(sd.Range4tm1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(sd.Range4tm2));
			str += strRange;
			str += ")";
		}
		str.Format("%s %s %s", ConvDHHMMfromMinute(sd.RangeTime1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(sd.RangeTime2));
		m_lcShift.SetItemText(0, 2, str);
		m_lcShift.SetItemText(0, 3, GetWorkTimeName(sd.SF1.Work));
		m_lcShift.SetItemText(0, 4, GetWorkTimeName(sd.SF2.Work));
		m_lcShift.SetItemText(0, 5, GetWorkTimeName(sd.SF3.Work));
		m_lcShift.SetItemText(0, 6, GetWorkTimeName(sd.SF4.Work));
		m_lcShift.SetItemText(0, 7, GetWorkTimeName(sd.SF5.Work));
		m_lcShift.SetItemData(0, (DWORD)pCN->pInfo);

	}
	return true;
}

bool CViewWork::ModifyViewItemWithShiftCode(LPCSTR sCode)
{
	// 해당 코드의 정보 읽어 리스트 수정
	stShiftData	sd;
	char	sName[SIZE_NAME+1];
	long	l_size = 4;
	long	len;

	CString	strQ;
	strQ.Format(" where C_Code = '%s'", sCode);
	BYTE retVal = theApp.udb.dbRecordRead("wWorkShift", 82, strQ,
				"C_Name", COL_VCHAR, sName, sizeof sName, &len,
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size, &len,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size, &len,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size, &len,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size, &len,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size, &len,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size, &len,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size, &len,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size, &len,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size, &len,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size, &len,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size, &len,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size, &len,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size, &len,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size, &len,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size, &len,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size, &len,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size, &len,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size, &len,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size, &len,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size, &len,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size, &len,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size, &len,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size, &len,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size, &len,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size, &len,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size, &len,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size, &len,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size, &len,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size, &len,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size, &len,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size, &len,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size, &len,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size, &len,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size, &len,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size, &len,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size, &len,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size, &len,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size, &len,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size, &len,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size, &len,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size, &len,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size, &len,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size, &len,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size, &len,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size, &len,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size, &len,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size, &len,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size, &len,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size, &len,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size, &len,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size, &len,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size, &len,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size, &len,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size, &len,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size, &len,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size, &len,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size, &len,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size, &len,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size, &len,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size, &len,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size, &len,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size, &len,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size, &len,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size, &len,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size, &len,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size, &len,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size, &len,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size, &len,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size, &len,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size, &len,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size, &len,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size, &len,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size, &len,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size, &len,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size, &len,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size, &len,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size, &len,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size, &len,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size, &len,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size, &len,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size, &len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:wWorkShift] Fail to Modify View Work Data.!!!");
		return false;
	}
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sCode;
	int nItem = m_lcShift.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		// 리스트에 수정함.
		stCodeName *pCN = FindCodeNameWithCode(sc.listShift, sCode);
		strcpy(pCN->name, sName);
		memcpy(pCN->pInfo, &sd, sizeof stShiftData);
		// View List 추가(Shift List)
		CString		str;
		m_lcShift.SetItemText(nItem, 1, sName);
		str.Format("%s %s %s", ConvDHHMMfromMinute(sd.RangeTime1), theApp.multiLang->GetTextItem(TDC_FROMTO), ConvDHHMMfromMinute(sd.RangeTime2));
		m_lcShift.SetItemText(nItem, 2, str);
		m_lcShift.SetItemText(nItem, 3, GetWorkTimeName(sd.SF1.Work));
		m_lcShift.SetItemText(nItem, 4, GetWorkTimeName(sd.SF2.Work));
		m_lcShift.SetItemText(nItem, 5, GetWorkTimeName(sd.SF3.Work));
		m_lcShift.SetItemText(nItem, 6, GetWorkTimeName(sd.SF4.Work));
		m_lcShift.SetItemText(nItem, 7, GetWorkTimeName(sd.SF5.Work));
	}
	return true;
}

bool CViewWork::DeleteViewItemWithShiftCode(LPCSTR sCode)
{
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sCode;
	int nItem = m_lcShift.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		// 리스트 삭제
		DeleteCodeNameWithCode(sc.listShift, sCode);
		// View List 삭제
		m_lcShift.DeleteItem(nItem);
		m_lcShift.Invalidate();
	}
	return true;
}

HBRUSH CViewWork::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewWork::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;

		GetClientRect(&rcClient);
		long hDivid = rcClient.bottom * 0.5;

		// View Title Width 확대
		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left, rcControl.bottom-rcControl.top);

		// 리스트 위치
		m_lcShift.MoveWindow(10, 65, rcClient.right- 20, hDivid);
		GetDlgItem(IDC_ST_SHIFT)->MoveWindow(10, 65-15, 200, 15);

		m_lcWork.MoveWindow(10, hDivid+100, rcClient.right- 20, rcClient.bottom - hDivid - 100 - 10);
		GetDlgItem(IDC_ST_WORK)->MoveWindow(10, hDivid+100-15, 200, 15);

		// Reset Button 위치
		m_btnResetColumn.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top - 1, rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);
	}	
}

void CViewWork::OnDblclkLcShift(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->iItem < 0) return; // 선택없음
	
	CRegWorkShiftDlg	dlg;
	dlg.strCode = m_lcShift.GetItemText(pNMListView->iItem, 0);
	dlg.DoModal();

	*pResult = 0;
}

void CViewWork::OnDblclkLcWork(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->iItem < 0) return; // 선택없음

	CRegWorkTypeDlg	dlg;
	dlg.strCode = m_lcWork.GetItemText(pNMListView->iItem, 0);
	dlg.DoModal();

	*pResult = 0;
}


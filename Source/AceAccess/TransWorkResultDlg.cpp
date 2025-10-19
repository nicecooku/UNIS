// TransWorkResultDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "TransWorkResultDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CTransWorkResultDlg dialog


CTransWorkResultDlg::CTransWorkResultDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CTransWorkResultDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CTransWorkResultDlg)
	m_nTransData = -1;
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	m_strStatus = _T("");
	//}}AFX_DATA_INIT
}


void CTransWorkResultDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CTransWorkResultDlg)
	DDX_Control(pDX, IDC_ED_STATUS, m_edStatus);
	DDX_Control(pDX, IDC_BT_PROCESS, m_btProcess);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Radio(pDX, IDC_RB_TRANS_DATA0, m_nTransData);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	DDX_Text(pDX, IDC_ED_STATUS, m_strStatus);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CTransWorkResultDlg, CDialog)
	//{{AFX_MSG_MAP(CTransWorkResultDlg)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CTransWorkResultDlg message handlers

BOOL CTransWorkResultDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	GetPrivateProfileString("Trans Database", "UNIS_Work_ID", theApp.dbMainInfo.LogonID, UnisWorkID, sizeof(UnisWorkID), theApp.m_szINIPath);
	GetPrivateProfileString("Trans Database", "UNIS_Work_PW", theApp.dbMainInfo.LogonPW, UnisWorkPW, sizeof(UnisWorkPW), theApp.m_szINIPath);

	BYTE retVal;
	if(udbWork.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udbWork.ErrorMessage("[C:UDB] Fail to connect UDB_Server");
		GetDlgItem(IDC_BT_PROCESS)->EnableWindow(FALSE);
		return TRUE;
	}

	retVal = udbWork.dbGetSource(ODBC_UNIS_WORK, UnisWorkID, UnisWorkPW);
	if(retVal != RSP_OK)
	{
		udbWork.ErrorMessage("[UNIS_Work] Not registed at ODBC Management.!!!");
		GetDlgItem(IDC_BT_PROCESS)->EnableWindow(FALSE);
	}
	udbWork.svrDisconnect();

	// 마지막 전송일 다음날 ~ 최종 근태 처리일까지 표시
	CString str;
	str = theApp.GetProfileString("Work_Trans", "Last_Trans_Date", "20010101");
	str = GetDiffDate(str, 1);
	m_tPeriod1 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);
	str = theApp.GetProfileString("Work_Result", "Last_Proc_Date", "20010101");
	m_tPeriod2 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);

	m_nTransData = 0;
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CTransWorkResultDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
}

void CTransWorkResultDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TRANS_WORK_RESULT));

	// Text 변경
	GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));
	GetDlgItem(IDC_ST_FROMTO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_ST_TRANS_DATA)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS_DATA));
	GetDlgItem(IDC_RB_TRANS_DATA0)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS_DATA0));
	GetDlgItem(IDC_RB_TRANS_DATA1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS_DATA1));
	GetDlgItem(IDC_RB_TRANS_DATA2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_TRANS_DATA2));

	// 버턴 번경
	m_btProcess.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

HBRUSH CTransWorkResultDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX)
	{
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CTransWorkResultDlg::OnBtClose() 
{
	EndDialog(0);
}

void CTransWorkResultDlg::OnBtProcess() 
{
	UpdateData(TRUE);

	// UNIS_Work 연결
	if(udbWork.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udbWork.ErrorMessage("[C:UDB] Fail to connect UDB_Server");
		goto LABEL_END;
	}
	if(udbWork.dbConnect(ODBC_UNIS_WORK, UnisWorkID, UnisWorkPW) != RSP_OK)
	{
		udbWork.ErrorMessage("[UNIS_Work] Fail to connect Database.!!!");
		goto LABEL_END;
	}

	if(udbWork.fStateDB)
	{
		if(m_nTransData == 0)
		{
			TransWorkResult();
		}
		else if(m_nTransData == 1)
		{
			TransWorkSummary();
		}
		else
		{
			TransExceptRecord();
		}
	}
LABEL_END:
	udbWork.dbDisconnect();
	udbWork.svrDisconnect();
}

bool CTransWorkResultDlg::TransWorkResult() 
{
	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	sPeriod2.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return false;
	}

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 전송 기간은 최대 31일로 제한
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_31));
		return false;
	}

	BYTE	retVal;
	CString	str;
	// 대상 테이블 데이타 모두 삭제
	str.Format("delete from wWorkResult where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	retVal = udbWork.dbExecuteQuery(str);
	if(retVal != RSP_OK)
	{
		str = "[D:wWorkResult] Fail to delete period Work_Result.!!!";
		udbWork.ErrorMessage(m_strStatus);
		return false;
	}
	
	// 해당 기간 데이타 전송 갯수 얻기
	CString strQ;
	long	len;
	long	nTotalCount = -1;

	strQ.Format("where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	retVal = theApp.udb.dbRecordRead("wWorkResult", 1, strQ,
		"count(1)", COL_LONG, &nTotalCount, sizeof(nTotalCount), &len);
	if(nTotalCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_TRANS_DATA));
		return false;
	}

	// 해당 기간 데이타 전송
	bool bResult = true;
	BYTE	retVal1, retVal2;
	stWorkResult	wr;
	long nCount = 0;
	long longLen = sizeof(long);
	long doubleLen = sizeof(double);
	long longSize = sizeof(long);
	long doubleSize = sizeof(double);
	long dateLen, nameLen, uniqueLen, cOfficeLen, nOfficeLen, cPostLen, nPostLen, cStaffLen, nStaffLen, cShiftLen, nShiftLen, remarkLen;

	retVal1 = theApp.udb.dbFetchRead("wWorkResult", 52, strQ,
				"C_WorkDate", COL_CHAR, wr.workDate, sizeof(wr.workDate), &dateLen,
				"L_UID", COL_LONG, &wr.uid, longSize, &longLen,
				"C_Name", COL_VCHAR, wr.name, sizeof(wr.name), &nameLen,
				"C_Unique", COL_VCHAR, wr.unique, sizeof(wr.unique), &uniqueLen,
				"C_OfficeCode", COL_VCHAR, wr.cOffice, sizeof(wr.cOffice), &cOfficeLen,
				"C_OfficeName", COL_VCHAR, wr.nOffice, sizeof(wr.nOffice), &nOfficeLen,
				"C_PostCode", COL_VCHAR, wr.cPost, sizeof(wr.cPost), &cPostLen,
				"C_PostName", COL_VCHAR, wr.nPost, sizeof(wr.nPost), &nPostLen,
				"C_StaffCode", COL_VCHAR, wr.cStaff, sizeof(wr.cStaff), &cStaffLen,
				"C_StaffName", COL_VCHAR, wr.nStaff, sizeof(wr.nStaff), &nStaffLen,
				"C_ShiftCode", COL_CHAR, wr.cShift, sizeof(wr.cShift), &cShiftLen,
				"C_ShiftName", COL_VCHAR, wr.nShift, sizeof(wr.nShift), &nShiftLen,
				"L_WorkState", COL_LONG, &wr.workState, longSize, &longLen,
				"L_Complete", COL_LONG, &wr.complete, longSize, &longLen,
				"L_InTime", COL_LONG, &wr.intime, longSize, &longLen,
				"L_OutTime", COL_LONG, &wr.outtime, longSize, &longLen,
				"L_LateTime", COL_LONG, &wr.latetime, longSize, &longLen,
				"L_LackTime", COL_LONG, &wr.lacktime, longSize, &longLen,
				"L_MultiRange", COL_LONG, &wr.multiRange, longSize, &longLen,
				"L_WT1In", COL_LONG, &wr.wt1in, longSize, &longLen,
				"L_WT1Out", COL_LONG, &wr.wt1out, longSize, &longLen,
				"L_WT1Late", COL_LONG, &wr.wt1late, longSize, &longLen,
				"L_WT1Lack", COL_LONG, &wr.wt1lack, longSize, &longLen,
				"L_WT1Time", COL_LONG, &wr.wt1time, longSize, &longLen,
				"L_WT2In", COL_LONG, &wr.wt2in, longSize, &longLen,
				"L_WT2Out", COL_LONG, &wr.wt2out, longSize, &longLen,
				"L_WT2Late", COL_LONG, &wr.wt2late, longSize, &longLen,
				"L_WT2Lack", COL_LONG, &wr.wt2lack, longSize, &longLen,
				"L_WT2Time", COL_LONG, &wr.wt2time, longSize, &longLen,
				"L_WT3In", COL_LONG, &wr.wt3in, longSize, &longLen,
				"L_WT3Out", COL_LONG, &wr.wt3out, longSize, &longLen,
				"L_WT3Late", COL_LONG, &wr.wt3late, longSize, &longLen,
				"L_WT3Lack", COL_LONG, &wr.wt3lack, longSize, &longLen,
				"L_WT3Time", COL_LONG, &wr.wt3time, longSize, &longLen,
				"L_WT4In", COL_LONG, &wr.wt4in, longSize, &longLen,
				"L_WT4Out", COL_LONG, &wr.wt4out, longSize, &longLen,
				"L_WT4Late", COL_LONG, &wr.wt4late, longSize, &longLen,
				"L_WT4Lack", COL_LONG, &wr.wt4lack, longSize, &longLen,
				"L_WT4Time", COL_LONG, &wr.wt4time, longSize, &longLen,
				"L_WT5In", COL_LONG, &wr.wt5in, longSize, &longLen,
				"L_WT5Out", COL_LONG, &wr.wt5out, longSize, &longLen,
				"L_WT5Late", COL_LONG, &wr.wt5late, longSize, &longLen,
				"L_WT5Lack", COL_LONG, &wr.wt5lack, longSize, &longLen,
				"L_WT5Time", COL_LONG, &wr.wt5time, longSize, &longLen,
				"L_WT6In", COL_LONG, &wr.wt6in, longSize, &longLen,
				"L_WT6Out", COL_LONG, &wr.wt6out, longSize, &longLen,
				"L_WT6Late", COL_LONG, &wr.wt6late, longSize, &longLen,
				"L_WT6Lack", COL_LONG, &wr.wt6lack, longSize, &longLen,
				"L_WT6Time", COL_LONG, &wr.wt6time, longSize, &longLen,
				"D_PayMoney", COL_DOUBLE, &wr.paymoney, doubleSize, &doubleLen,
				"L_Modify", COL_LONG, &wr.fmodify, longSize, &longLen,
				"C_Remark", COL_VCHAR, wr.remark, sizeof(wr.remark), &remarkLen);
	if(retVal1 == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wWorkResult] Fail to get Work_Result.!!!");
		bResult = false;
		goto LABEL_END;
	}

	retVal2 = udbWork.dbFetchWrite("wWorkResult", 52,
				"C_WorkDate", COL_CHAR, wr.workDate, sizeof(wr.workDate), &dateLen,
				"L_UID", COL_LONG, &wr.uid, longSize, &longLen,
				"C_Name", COL_VCHAR, wr.name, sizeof(wr.name), &nameLen,
				"C_Unique", COL_VCHAR, wr.unique, sizeof(wr.unique), &uniqueLen,
				"C_OfficeCode", COL_VCHAR, wr.cOffice, sizeof(wr.cOffice), &cOfficeLen,
				"C_OfficeName", COL_VCHAR, wr.nOffice, sizeof(wr.nOffice), &nOfficeLen,
				"C_PostCode", COL_VCHAR, wr.cPost, sizeof(wr.cPost), &cPostLen,
				"C_PostName", COL_VCHAR, wr.nPost, sizeof(wr.nPost), &nPostLen,
				"C_StaffCode", COL_VCHAR, wr.cStaff, sizeof(wr.cStaff), &cStaffLen,
				"C_StaffName", COL_VCHAR, wr.nStaff, sizeof(wr.nStaff), &nStaffLen,
				"C_ShiftCode", COL_CHAR, wr.cShift, sizeof(wr.cShift), &cShiftLen,
				"C_ShiftName", COL_VCHAR, wr.nShift, sizeof(wr.nShift), &nShiftLen,
				"L_WorkState", COL_LONG, &wr.workState, longSize, &longLen,
				"L_Complete", COL_LONG, &wr.complete, longSize, &longLen,
				"L_InTime", COL_LONG, &wr.intime, longSize, &longLen,
				"L_OutTime", COL_LONG, &wr.outtime, longSize, &longLen,
				"L_LateTime", COL_LONG, &wr.latetime, longSize, &longLen,
				"L_LackTime", COL_LONG, &wr.lacktime, longSize, &longLen,
				"L_MultiRange", COL_LONG, &wr.multiRange, longSize, &longLen,
				"L_WT1In", COL_LONG, &wr.wt1in, longSize, &longLen,
				"L_WT1Out", COL_LONG, &wr.wt1out, longSize, &longLen,
				"L_WT1Late", COL_LONG, &wr.wt1late, longSize, &longLen,
				"L_WT1Lack", COL_LONG, &wr.wt1lack, longSize, &longLen,
				"L_WT1Time", COL_LONG, &wr.wt1time, longSize, &longLen,
				"L_WT2In", COL_LONG, &wr.wt2in, longSize, &longLen,
				"L_WT2Out", COL_LONG, &wr.wt2out, longSize, &longLen,
				"L_WT2Late", COL_LONG, &wr.wt2late, longSize, &longLen,
				"L_WT2Lack", COL_LONG, &wr.wt2lack, longSize, &longLen,
				"L_WT2Time", COL_LONG, &wr.wt2time, longSize, &longLen,
				"L_WT3In", COL_LONG, &wr.wt3in, longSize, &longLen,
				"L_WT3Out", COL_LONG, &wr.wt3out, longSize, &longLen,
				"L_WT3Late", COL_LONG, &wr.wt3late, longSize, &longLen,
				"L_WT3Lack", COL_LONG, &wr.wt3lack, longSize, &longLen,
				"L_WT3Time", COL_LONG, &wr.wt3time, longSize, &longLen,
				"L_WT4In", COL_LONG, &wr.wt4in, longSize, &longLen,
				"L_WT4Out", COL_LONG, &wr.wt4out, longSize, &longLen,
				"L_WT4Late", COL_LONG, &wr.wt4late, longSize, &longLen,
				"L_WT4Lack", COL_LONG, &wr.wt4lack, longSize, &longLen,
				"L_WT4Time", COL_LONG, &wr.wt4time, longSize, &longLen,
				"L_WT5In", COL_LONG, &wr.wt5in, longSize, &longLen,
				"L_WT5Out", COL_LONG, &wr.wt5out, longSize, &longLen,
				"L_WT5Late", COL_LONG, &wr.wt5late, longSize, &longLen,
				"L_WT5Lack", COL_LONG, &wr.wt5lack, longSize, &longLen,
				"L_WT5Time", COL_LONG, &wr.wt5time, longSize, &longLen,
				"L_WT6In", COL_LONG, &wr.wt6in, longSize, &longLen,
				"L_WT6Out", COL_LONG, &wr.wt6out, longSize, &longLen,
				"L_WT6Late", COL_LONG, &wr.wt6late, longSize, &longLen,
				"L_WT6Lack", COL_LONG, &wr.wt6lack, longSize, &longLen,
				"L_WT6Time", COL_LONG, &wr.wt6time, longSize, &longLen,
				"D_PayMoney", COL_DOUBLE, &wr.paymoney, doubleSize, &doubleLen,
				"L_Modify", COL_LONG, &wr.fmodify, longSize, &longLen,
				"C_Remark", COL_VCHAR, wr.remark, sizeof(wr.remark), &remarkLen);
	if(retVal2 != RSP_OK)
	{
		udbWork.ErrorMessage("[FW:wWorkResult] Fail to write Work_Result.!!!");
		bResult = false;
		goto LABEL_END;
	}

	while(bResult)
	{
		memset(&wr, 0x00, sizeof(stWorkResult));
		dateLen=nameLen=uniqueLen=cOfficeLen=nOfficeLen=cPostLen=nPostLen=cStaffLen=nStaffLen=cShiftLen=nShiftLen=remarkLen=0;
		retVal1 = theApp.udb.dbFetchGet();
		if(retVal1 == RSP_OK)
		{
			retVal2 = udbWork.dbFetchPut();
			if(retVal2 == RSP_OK)
			{
				nCount ++;
				str.Format("Progress %d(%%)", (nCount * 100) / nTotalCount);
				SetText(GetDlgItem(IDC_ED_STATUS), str);
			}
			else
			{
				udbWork.ErrorMessage("[FW:wWorkResult] Fail to put Work_Result.!!!");
				bResult = false;
				goto LABEL_END;
			}
		}
		else if(retVal1 == RSP_NODATA)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
			goto LABEL_END;
		}
		else
		{
			bResult = false;
			goto LABEL_END;
		}
	}

LABEL_END:

	theApp.udb.dbFetchEnd();
	udbWork.dbFetchEnd();

	if(bResult)
	{
		// 최종 전송일자 수정
		theApp.WriteProfileString("Work_Trans", "Last_Trans_Date", sPeriod2);
		m_strStatus = theApp.multiLang->GetTextItem(TDS_DONE_PROCESS);
	}
	else
	{
		m_strStatus = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
	}

	UpdateData(FALSE);

	return bResult;
}

bool CTransWorkResultDlg::TransWorkSummary() 
{
	// 집계 전송 기간은 월단위로만 가능(최대 1년치)
	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d00", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth());
	sPeriod2.Format("%04d%02d99", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return false;
	}
	if( (m_tPeriod2.GetYear() - m_tPeriod1.GetYear()) > 1) // 최대 1년치
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_366));
		return false;
	}

	BYTE	retVal;
	CString	str;
	// 대상 테이블 데이타 모두 삭제
	str.Format("delete from wWorkSummary where C_SumDate >= '%s' and C_SumDate <= '%s'", sPeriod1, sPeriod2);
	retVal = udbWork.dbExecuteQuery(str);
	if(retVal != RSP_OK)
	{
		str = "[D:wWorkSummary] Fail to delete period Work_Summary.!!!";
		udbWork.ErrorMessage(m_strStatus);
		return false;
	}
	
	// 해당 기간 데이타 전송 갯수 얻기
	CString strQ;
	long	len;
	long	nTotalCount = -1;

	strQ.Format("where C_SumDate >= '%s' and C_SumDate <= '%s'", sPeriod1, sPeriod2);
	retVal = theApp.udb.dbRecordRead("wWorkSummary", 1, strQ,
		"count(1)", COL_LONG, &nTotalCount, sizeof(nTotalCount), &len);
	if(nTotalCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_TRANS_DATA));
		return false;
	}

	// 해당 기간 데이타 전송
	bool bResult = true;
	BYTE	retVal1, retVal2;
	stWorkSummary ws;
	long nCount = 0;
	long longLen = sizeof(long);
	long doubleLen = sizeof(double);
	long longSize = sizeof(long);
	long doubleSize = sizeof(double);
	long dateLen, nameLen, uniqueLen, cOfficeLen, nOfficeLen, cPostLen, nPostLen, cStaffLen, nStaffLen, cWorkLen, nWorkLen, periodLen, remarkLen;

	retVal1 = theApp.udb.dbFetchRead("wWorkSummary", 37, strQ,
				"C_SumDate", COL_CHAR, ws.sumDate, sizeof(ws.sumDate), &dateLen,
				"L_UID", COL_LONG, &ws.uid, longSize, &longLen,
				"C_Name", COL_VCHAR, ws.name, sizeof(ws.name), &nameLen,
				"C_Unique", COL_VCHAR, ws.unique, sizeof(ws.unique), &uniqueLen,
				"C_OfficeCode", COL_VCHAR, ws.cOffice, sizeof(ws.cOffice), &cOfficeLen,
				"C_OfficeName", COL_VCHAR, ws.nOffice, sizeof(ws.nOffice), &nOfficeLen,
				"C_PostCode", COL_VCHAR, ws.cPost, sizeof(ws.cPost), &cPostLen,
				"C_PostName", COL_VCHAR, ws.nPost, sizeof(ws.nPost), &nPostLen,
				"C_StaffCode", COL_VCHAR, ws.cStaff, sizeof(ws.cStaff), &cStaffLen,
				"C_StaffName", COL_VCHAR, ws.nStaff, sizeof(ws.nStaff), &nStaffLen,
				"C_WorkCode", COL_CHAR, ws.cWork, sizeof(ws.cWork), &cWorkLen,
				"C_WorkName", COL_VCHAR, ws.nWork, sizeof(ws.nWork), &nWorkLen,
				"C_Period1", COL_CHAR, ws.period1, sizeof(ws.period1), &periodLen,
				"C_Period2", COL_CHAR, ws.period2, sizeof(ws.period2), &periodLen,
				"L_LateTime", COL_LONG, &ws.latetime, longSize, &longLen,
				"L_LackTime", COL_LONG, &ws.lacktime, longSize, &longLen,
				"L_ST1Late", COL_LONG, &ws.st1late, longSize, &longLen,
				"L_ST1Lack", COL_LONG, &ws.st1lack, longSize, &longLen,
				"L_ST1Time", COL_LONG, &ws.st1time, longSize, &longLen,
				"L_ST2Late", COL_LONG, &ws.st2late, longSize, &longLen,
				"L_ST2Lack", COL_LONG, &ws.st2lack, longSize, &longLen,
				"L_ST2Time", COL_LONG, &ws.st2time, longSize, &longLen,
				"L_ST3Late", COL_LONG, &ws.st3late, longSize, &longLen,
				"L_ST3Lack", COL_LONG, &ws.st3lack, longSize, &longLen,
				"L_ST3Time", COL_LONG, &ws.st3time, longSize, &longLen,
				"L_ST4Late", COL_LONG, &ws.st4late, longSize, &longLen,
				"L_ST4Lack", COL_LONG, &ws.st4lack, longSize, &longLen,
				"L_ST4Time", COL_LONG, &ws.st4time, longSize, &longLen,
				"L_ST5Late", COL_LONG, &ws.st5late, longSize, &longLen,
				"L_ST5Lack", COL_LONG, &ws.st5lack, longSize, &longLen,
				"L_ST5Time", COL_LONG, &ws.st5time, longSize, &longLen,
				"L_ST6Late", COL_LONG, &ws.st6late, longSize, &longLen,
				"L_ST6Lack", COL_LONG, &ws.st6lack, longSize, &longLen,
				"L_ST6Time", COL_LONG, &ws.st6time, longSize, &longLen,
				"D_PayMoney", COL_DOUBLE, &ws.paymoney, doubleSize, &doubleLen,
				"L_Modify", COL_LONG, &ws.fmodify, longSize, &longLen,
				"C_Remark", COL_VCHAR, ws.remark, sizeof(ws.remark), &remarkLen);
	if(retVal1 == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wWorkSummary] Fail to get Work_Summary.!!!");
		bResult = false;
		goto LABEL_END;
	}

	retVal2 = udbWork.dbFetchWrite("wWorkSummary", 37,
				"C_SumDate", COL_CHAR, ws.sumDate, sizeof(ws.sumDate), &dateLen,
				"L_UID", COL_LONG, &ws.uid, longSize, &longLen,
				"C_Name", COL_VCHAR, ws.name, sizeof(ws.name), &nameLen,
				"C_Unique", COL_VCHAR, ws.unique, sizeof(ws.unique), &uniqueLen,
				"C_OfficeCode", COL_VCHAR, ws.cOffice, sizeof(ws.cOffice), &cOfficeLen,
				"C_OfficeName", COL_VCHAR, ws.nOffice, sizeof(ws.nOffice), &nOfficeLen,
				"C_PostCode", COL_VCHAR, ws.cPost, sizeof(ws.cPost), &cPostLen,
				"C_PostName", COL_VCHAR, ws.nPost, sizeof(ws.nPost), &nPostLen,
				"C_StaffCode", COL_VCHAR, ws.cStaff, sizeof(ws.cStaff), &cStaffLen,
				"C_StaffName", COL_VCHAR, ws.nStaff, sizeof(ws.nStaff), &nStaffLen,
				"C_WorkCode", COL_CHAR, ws.cWork, sizeof(ws.cWork), &cWorkLen,
				"C_WorkName", COL_VCHAR, ws.nWork, sizeof(ws.nWork), &nWorkLen,
				"C_Period1", COL_CHAR, ws.period1, sizeof(ws.period1), &periodLen,
				"C_Period2", COL_CHAR, ws.period2, sizeof(ws.period2), &periodLen,
				"L_LateTime", COL_LONG, &ws.latetime, longSize, &longLen,
				"L_LackTime", COL_LONG, &ws.lacktime, longSize, &longLen,
				"L_ST1Late", COL_LONG, &ws.st1late, longSize, &longLen,
				"L_ST1Lack", COL_LONG, &ws.st1lack, longSize, &longLen,
				"L_ST1Time", COL_LONG, &ws.st1time, longSize, &longLen,
				"L_ST2Late", COL_LONG, &ws.st2late, longSize, &longLen,
				"L_ST2Lack", COL_LONG, &ws.st2lack, longSize, &longLen,
				"L_ST2Time", COL_LONG, &ws.st2time, longSize, &longLen,
				"L_ST3Late", COL_LONG, &ws.st3late, longSize, &longLen,
				"L_ST3Lack", COL_LONG, &ws.st3lack, longSize, &longLen,
				"L_ST3Time", COL_LONG, &ws.st3time, longSize, &longLen,
				"L_ST4Late", COL_LONG, &ws.st4late, longSize, &longLen,
				"L_ST4Lack", COL_LONG, &ws.st4lack, longSize, &longLen,
				"L_ST4Time", COL_LONG, &ws.st4time, longSize, &longLen,
				"L_ST5Late", COL_LONG, &ws.st5late, longSize, &longLen,
				"L_ST5Lack", COL_LONG, &ws.st5lack, longSize, &longLen,
				"L_ST5Time", COL_LONG, &ws.st5time, longSize, &longLen,
				"L_ST6Late", COL_LONG, &ws.st6late, longSize, &longLen,
				"L_ST6Lack", COL_LONG, &ws.st6lack, longSize, &longLen,
				"L_ST6Time", COL_LONG, &ws.st6time, longSize, &longLen,
				"D_PayMoney", COL_DOUBLE, &ws.paymoney, doubleSize, &doubleLen,
				"L_Modify", COL_LONG, &ws.fmodify, longSize, &longLen,
				"C_Remark", COL_VCHAR, ws.remark, sizeof(ws.remark), &remarkLen);
	if(retVal2 != RSP_OK)
	{
		udbWork.ErrorMessage("[FW:wWorkSummary] Fail to write Work_Summary.!!!");
		bResult = false;
		goto LABEL_END;
	}

	while(bResult)
	{
		memset(&ws, 0x00, sizeof(stWorkSummary));
		dateLen=nameLen = uniqueLen=cOfficeLen=nOfficeLen=cPostLen=nPostLen=cStaffLen=nStaffLen=cWorkLen=nWorkLen=periodLen=remarkLen=0;
		retVal1 = theApp.udb.dbFetchGet();
		if(retVal1 == RSP_OK)
		{
			retVal2 = udbWork.dbFetchPut();
			if(retVal2 == RSP_OK)
			{
				nCount ++;
				str.Format("Progress %d(%%)", (nCount * 100) / nTotalCount);
				SetText(GetDlgItem(IDC_ED_STATUS), str);
			}
			else
			{
				udbWork.ErrorMessage("[FW:wWorkSummary] Fail to put Work_Summary.!!!");
				bResult = false;
				goto LABEL_END;
			}
		}
		else if(retVal1 == RSP_NODATA)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
			goto LABEL_END;
		}
		else
		{
			bResult = false;
			goto LABEL_END;
		}
	}

LABEL_END:

	theApp.udb.dbFetchEnd();
	udbWork.dbFetchEnd();

	if(bResult)
	{
		m_strStatus = theApp.multiLang->GetTextItem(TDS_DONE_PROCESS);
	}
	else
	{
		m_strStatus = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
	}

	UpdateData(FALSE);

	return bResult;
}

bool CTransWorkResultDlg::TransExceptRecord() 
{
	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	sPeriod2.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return false;
	}

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 전송 기간은 최대 31일로 제한
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_31));
		return false;
	}

	BYTE	retVal;
	CString	str;
	// 대상 테이블 데이타 모두 삭제
	str.Format("delete from wExceptRecord where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	retVal = udbWork.dbExecuteQuery(str);
	if(retVal != RSP_OK)
	{
		str = "[D:wExceptRecord] Fail to delete period Except_Record.!!!";
		udbWork.ErrorMessage(m_strStatus);
		return false;
	}
	
	// 해당 기간 데이타 전송 갯수 얻기
	CString strQ;
	long	len;
	long	nTotalCount = -1;

	strQ.Format("where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	retVal = theApp.udb.dbRecordRead("wExceptRecord", 1, strQ,
		"count(1)", COL_LONG, &nTotalCount, sizeof(nTotalCount), &len);
	if(nTotalCount <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_TRANS_DATA));
		return false;
	}

	// 해당 기간 데이타 전송
	bool bResult = true;
	BYTE	retVal1, retVal2;
	stExceptRecord er;
	long nCount = 0;
	long longLen = sizeof(long);
	long doubleLen = sizeof(double);
	long longSize = sizeof(long);
	long doubleSize = sizeof(double);
	long nameLen, uniqueLen, cOfficeLen, nOfficeLen, cPostLen, nPostLen, cStaffLen, nStaffLen, cShiftLen, dateLen, nShiftLen;

	retVal1 = theApp.udb.dbFetchRead("wExceptRecord", 16, strQ,
				"L_UID", COL_LONG, &er.uid, longSize, &longLen,
				"C_Name", COL_VCHAR, er.name, sizeof(er.name), &nameLen,
				"C_Unique", COL_VCHAR, er.unique, sizeof(er.unique), &uniqueLen,
				"C_OfficeCode", COL_VCHAR, er.cOffice, sizeof(er.cOffice), &cOfficeLen,
				"C_OfficeName", COL_VCHAR, er.nOffice, sizeof(er.nOffice), &nOfficeLen,
				"C_PostCode", COL_VCHAR, er.cPost, sizeof(er.cPost), &cPostLen,
				"C_PostName", COL_VCHAR, er.nPost, sizeof(er.nPost), &nPostLen,
				"C_StaffCode", COL_VCHAR, er.cStaff, sizeof(er.cStaff), &cStaffLen,
				"C_StaffName", COL_VCHAR, er.nStaff, sizeof(er.nStaff), &nStaffLen,
				"C_WorkDate", COL_CHAR, er.workDate, sizeof(er.workDate), &dateLen,
				"C_ShiftCode", COL_CHAR, er.cShift, sizeof(er.cShift), &cShiftLen,
				"C_ShiftName", COL_VCHAR, er.nShift, sizeof(er.nShift), &nShiftLen,
				"L_ExceptType", COL_LONG, &er.excepttype, longSize, &longLen,
				"L_ExceptTM1", COL_LONG, &er.excepttm1, longSize, &longLen,
				"L_ExceptTM2", COL_LONG, &er.excepttm2, longSize, &longLen,
				"L_ExceptTime", COL_LONG, &er.excepttime, longSize, &longLen);
	if(retVal1 == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wExceptRecord] Fail to get Except_Record.!!!");
		bResult = false;
		goto LABEL_END;
	}

	retVal2 = udbWork.dbFetchWrite("wExceptRecord", 16,
				"L_UID", COL_LONG, &er.uid, longSize, &longLen,
				"C_Name", COL_VCHAR, er.name, sizeof(er.name), &nameLen,
				"C_Unique", COL_VCHAR, er.unique, sizeof(er.unique), &uniqueLen,
				"C_OfficeCode", COL_VCHAR, er.cOffice, sizeof(er.cOffice), &cOfficeLen,
				"C_OfficeName", COL_VCHAR, er.nOffice, sizeof(er.nOffice), &nOfficeLen,
				"C_PostCode", COL_VCHAR, er.cPost, sizeof(er.cPost), &cPostLen,
				"C_PostName", COL_VCHAR, er.nPost, sizeof(er.nPost), &nPostLen,
				"C_StaffCode", COL_VCHAR, er.cStaff, sizeof(er.cStaff), &cStaffLen,
				"C_StaffName", COL_VCHAR, er.nStaff, sizeof(er.nStaff), &nStaffLen,
				"C_WorkDate", COL_CHAR, er.workDate, sizeof(er.workDate), &dateLen,
				"C_ShiftCode", COL_CHAR, er.cShift, sizeof(er.cShift), &cShiftLen,
				"C_ShiftName", COL_VCHAR, er.nShift, sizeof(er.nShift), &nShiftLen,
				"L_ExceptType", COL_LONG, &er.excepttype, longSize, &longLen,
				"L_ExceptTM1", COL_LONG, &er.excepttm1, longSize, &longLen,
				"L_ExceptTM2", COL_LONG, &er.excepttm2, longSize, &longLen,
				"L_ExceptTime", COL_LONG, &er.excepttime, longSize, &longLen);
	if(retVal2 != RSP_OK)
	{
		udbWork.ErrorMessage("[FW:wExceptRecord] Fail to write Except_Record.!!!");
		bResult = false;
		goto LABEL_END;
	}

	while(bResult)
	{
		memset(&er, 0x00, sizeof(stExceptRecord));
		dateLen=nameLen=uniqueLen=cOfficeLen=nOfficeLen=cPostLen=nPostLen=cStaffLen=nStaffLen=cShiftLen=nShiftLen=0;
		retVal1 = theApp.udb.dbFetchGet();
		if(retVal1 == RSP_OK)
		{
			retVal2 = udbWork.dbFetchPut();
			if(retVal2 == RSP_OK)
			{
				nCount ++;
				str.Format("Progress %d(%%)", (nCount * 100) / nTotalCount);
				SetText(GetDlgItem(IDC_ED_STATUS), str);
			}
			else
			{
				udbWork.ErrorMessage("[FW:wExceptRecord] Fail to put Except_Record.!!!");
				bResult = false;
				goto LABEL_END;
			}
		}
		else if(retVal1 == RSP_NODATA)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
			goto LABEL_END;
		}
		else
		{
			bResult = false;
			goto LABEL_END;
		}
	}

LABEL_END:

	theApp.udb.dbFetchEnd();
	udbWork.dbFetchEnd();

	if(bResult)
	{
		m_strStatus = theApp.multiLang->GetTextItem(TDS_DONE_PROCESS);
	}
	else
	{
		m_strStatus = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
	}

	UpdateData(FALSE);

	return bResult;
}

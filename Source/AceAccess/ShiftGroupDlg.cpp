// NoticeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ShiftGroupDlg.h"
#include "ViewTerminal.h"
#include "ViewMonitor.h"
#include "SyncTerminalDlg.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CShiftGroupDlg dialog


CShiftGroupDlg::CShiftGroupDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CShiftGroupDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CShiftGroupDlg)
	m_dtdate1 = 0;
	m_dttime1 = 0;
	m_strAdmin = _T("");
	//}}AFX_DATA_INIT
}
CShiftGroupDlg::~CShiftGroupDlg()
{
	theApp.pSocket->UnRegisterWnd(m_hWnd);
}

void CShiftGroupDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CShiftGroupDlg)
	DDX_Control(pDX, IDC_CB_AFTER_GROUP, m_cbAfter);
	DDX_Control(pDX, IDC_CB_BEFORE_GROUP, m_cbBefore);
	DDX_Control(pDX, IDC_LIST_SHIFT, m_lstShift);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_dtdate1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME1, m_dttime1);
	DDX_Text(pDX, IDC_ED_ADMIN, m_strAdmin);
	//}}AFX_DATA_MAP
}

void CShiftGroupDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_GROUP_SHIFT_SETTINS));

	// Text 변경
	GetDlgItem(IDC_ST_ADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADMIN));
	GetDlgItem(IDC_ST_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESERVATION_TIME));
	GetDlgItem(IDC_ST_BEFORE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BEFORE_GROUP));
	GetDlgItem(IDC_ST_AFTER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AFTER_GROUP));
	
	GetDlgItem(IDC_BT_ADD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
//	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_SEND)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEND));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));

	/*
	// 버턴 변경
	m_btnRegist.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/
}

BEGIN_MESSAGE_MAP(CShiftGroupDlg, CDialog)
	//{{AFX_MSG_MAP(CShiftGroupDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SEND, OnBtSend)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_ADD, OnBtAdd)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CShiftGroupDlg message handlers

BOOL CShiftGroupDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE1))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));	
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME1))->SetFormat("HH:mm");	
	
	CTime dtdate = CTime::GetCurrentTime();
	m_dtdate1 = dtdate;//CTime(dtdate.GetYear(), dtdate.GetMonth(), dtdate.GetDay(), 0, 0, 0);
	m_dttime1 = CTime(dtdate.GetYear(), dtdate.GetMonth(), dtdate.GetDay(), dtdate.GetHour(), dtdate.GetMinute(), 0);

	RefreshControls();
	m_lstShift.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstShift.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstShift.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_RESERVATION_TIME), LVCFMT_LEFT, 130);
	m_lstShift.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_BEFORE_GROUP), LVCFMT_CENTER, 140);
	m_lstShift.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_AFTER_GROUP), LVCFMT_CENTER, 140);
//	m_lstShift.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 100);

	m_strAdmin.Format("%s : %s", Val2Str(sc.logon.uid, sc.uidCipher), sc.logon.sName);

	GetCodeNameToCombo(GetDlgItem(IDC_CB_BEFORE_GROUP), theApp.udb, "cAccessGroup");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AFTER_GROUP), theApp.udb, "cAccessGroup");

	m_cbBefore.SetCurSel(0);
	m_cbAfter.SetCurSel(0);

	long	d_Id = 0;
	char    d_Name[SIZE_NAME+1] = {0,};
	char	tFormat[30];
	sprintf(tFormat, "%%0%dd", sc.tidCipher);

	DWORD dwLen = 0;
	CString str;
	ACCESS_GROUP_SHIFT_INFO gs; memset(&gs, 0, sizeof(ACCESS_GROUP_SHIFT_INFO));
	str.Format("where L_AdminID=%d order by C_Date, C_Time", sc.logon.uid);
	

	char szBeforeName[SIZE_NAME+1]={0,};
	char szAfterName[SIZE_NAME+1]={0,};
	BYTE retVal = theApp.udb.dbFetchRead("tAccessGroupShift", 4, str,
		"C_Date", COL_CHAR, gs.Date, sizeof(gs.Date), &dwLen,
		"C_Time", COL_CHAR, gs.Time, sizeof(gs.Time), &dwLen,
		"C_Before", COL_CHAR, gs.Before, sizeof(gs.Before), &dwLen,
		"C_After", COL_CHAR, gs.After, sizeof(gs.Date), &dwLen,
		"L_Result", COL_CHAR, &gs.Result, sizeof(LONG), &dwLen);

	int i = 0;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			CString strDate;
			strDate.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
				&gs.Date[0], &gs.Date[4], &gs.Date[6], &gs.Time[0], &gs.Time[2], &gs.Time[4]);
			m_lstShift.InsertItem(m_lstShift.GetItemCount(), "");
			m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 1, strDate);
			m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 2, GetCodeNameString(sc.listAccess, gs.Before));
			m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 3, GetCodeNameString(sc.listAccess, gs.After));
			/*
			CString strResult;
			if(gs.Result == 0)
				strResult = theApp.multiLang->GetTextItem(TDS_WAITING);
			else
				strResult = theApp.multiLang->GetTextItem(TDS_FINISHED);
			m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 4, strResult);
			*/
			i++;
		}
	}
	retVal = theApp.udb.dbFetchEnd();
	
	theApp.pSocket->RegisterWnd(m_hWnd);
	
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CShiftGroupDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CShiftGroupDlg::OnBtAdd() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if(m_lstShift.GetItemCount() >= MAX_GROUP_SHIFT_RECORD) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXCESS_RECORD));
		return;
	}
	ACCESS_GROUP_SHIFT_INFO gs; memset(&gs, 0, sizeof(ACCESS_GROUP_SHIFT_INFO));
	CString str;
	
	sprintf(gs.Date,"%04d%02d%02d", m_dtdate1.GetYear(), m_dtdate1.GetMonth(), m_dtdate1.GetDay());
	sprintf(gs.Time,"%02d%02d%02d", m_dttime1.GetHour(), m_dttime1.GetMinute(), m_dttime1.GetSecond());
	CString strBefore; m_cbBefore.GetWindowText(strBefore);
	CString strAfter; m_cbAfter.GetWindowText(strAfter);
	sprintf(gs.Before, "%s", strBefore.Left(SIZE_CODE4));
	sprintf(gs.After, "%s", strAfter.Left(SIZE_CODE4));
	gs.AdminID = sc.logon.uid;
	gs.Result = 0;

	BYTE retVal = theApp.udb.dbRecordWrite("tAccessGroupShift", 6,
		"L_AdminID", COL_LONG, &gs.AdminID, sizeof(LONG),
		"C_Date", COL_CHAR, gs.Date, strlen(gs.Date),
		"C_Time", COL_CHAR, gs.Time, strlen(gs.Time),
		"C_Before", COL_CHAR, gs.Before, strlen(gs.Before),
		"C_After", COL_CHAR, gs.After, strlen(gs.After),
		"L_Result", COL_LONG, &gs.Result, sizeof(LONG));

	if(retVal == RSP_OK)
	{
		CString strDate;
		strDate.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
			&gs.Date[0], &gs.Date[4], &gs.Date[6], &gs.Time[0], &gs.Time[2], &gs.Time[4]);
		m_lstShift.InsertItem(m_lstShift.GetItemCount(), "");
		m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 1, strDate);
		m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 2, GetCodeNameString(sc.listAccess, gs.Before));
		m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 3, GetCodeNameString(sc.listAccess, gs.After));
		BroadcastClientModify(JOB_CLASS_ACCESS_GROUP_SHIFT, JOB_PROC_INSERT, gs.Before, 0, 0);
		/*
		CString strResult;
		if(gs.Result == 0)
			strResult = theApp.multiLang->GetTextItem(TDS_WAITING);
		else
			strResult = theApp.multiLang->GetTextItem(TDS_FINISHED);
		m_lstShift.SetItemText(m_lstShift.GetItemCount()-1, 4, strResult);
		*/
		m_lstShift.SortTextItems(1, TRUE);
	}
	else
	{
		theApp.udb.ErrorMessage("[W:tAccessGroupShift] Fail to reigist Shift Info");
	}
}

void CShiftGroupDlg::OnBtModify() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	ACCESS_GROUP_SHIFT_INFO gs; memset(&gs, 0, sizeof(ACCESS_GROUP_SHIFT_INFO));	
}

void CShiftGroupDlg::OnBtDelete() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	int nCount = 0;
	int nItem = 0;
	while((nItem = m_lstShift.GetNextCheckedItem(nItem)) >= 0)
	{
		char szDate[100]={0,}, szBefore[SIZE_CODE4+1]={0,}, szAfter[SIZE_CODE4+1]={0,};
		m_lstShift.GetItemText(nItem, 1, szDate, sizeof(szDate));
		m_lstShift.GetItemText(nItem, 2, szBefore, sizeof(szBefore));	
		m_lstShift.GetItemText(nItem, 3, szAfter, sizeof(szAfter));
		CString strDate;
		strDate = szDate;
		strDate.Remove('-'); strDate.Remove(' '); strDate.Remove(':');
		
		CString strQ;
		strQ.Format("where L_AdminID=%d and C_Date='%s' and C_Time='%s' and C_Before='%s' and C_After='%s'", sc.logon.uid, strDate.Left(8), strDate.Right(6), szBefore, szAfter);
		BYTE retVal = theApp.udb.dbRecordDelete("tAccessGroupShift", strQ);
		if(retVal != RSP_OK) 
		{
			theApp.udb.ErrorMessage("[D:tAccessGroupShift] Fail to delete record.!!!");
			break;
		}
		m_lstShift.DeleteItem(nItem);
		nCount ++;
	}

	if(nCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}

	BroadcastClientModify(JOB_CLASS_ACCESS_GROUP_SHIFT, JOB_PROC_INSERT, "", 0, 0);
}

void CShiftGroupDlg::OnBtSend() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(!sc.logon.auth.mgrTerminal) // 단말기 관리 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	char * pData = NULL;

	m_lstShift.SortTextItems(1, TRUE);
	int nCount = 0;
	for(int i = 0; i < m_lstShift.GetItemCount(); i ++)
	{
		//m_lstShift.SetItemText(i, 3, _T(""));
		if(m_lstShift.GetCheck(i) == TRUE)
		{
			char szDate[100]={0,}, szBefore[SIZE_CODE4+1]={0,}, szAfter[SIZE_CODE4+1]={0,};
			m_lstShift.GetItemText(i, 1, szDate, sizeof(szDate));
			m_lstShift.GetItemText(i, 2, szBefore, sizeof(szBefore));	
			m_lstShift.GetItemText(i, 3, szAfter, sizeof(szAfter));
			CString strDate;
			strDate = szDate;
			strDate.Remove('-'); strDate.Remove(' '); strDate.Remove(':');
			nCount ++;
			pData = (char*)realloc(pData, sizeof(ACCESS_GROUP_SHIFT_DATA) * nCount);
			ACCESS_GROUP_SHIFT_DATA gsd; memset(&gsd, 0, sizeof(ACCESS_GROUP_SHIFT_DATA));
			gsd.ReservationTime.year = atoi(strDate.Left(4));
			gsd.ReservationTime.mon = atoi(strDate.Mid(4, 2));
			gsd.ReservationTime.day = atoi(strDate.Mid(6, 2));
			gsd.ReservationTime.hour = atoi(strDate.Mid(8, 2));
			gsd.ReservationTime.min = atoi(strDate.Mid(10, 2));
			gsd.ReservationTime.sec = atoi(strDate.Mid(12, 2));
			memcpy(gsd.Before, szBefore, SIZE_CODE4);
			memcpy(gsd.After, szAfter, SIZE_CODE4);
			memcpy(&pData[sizeof(ACCESS_GROUP_SHIFT_DATA) * (nCount-1)], &gsd, sizeof(ACCESS_GROUP_SHIFT_DATA));
		
			if(nCount == MAX_GROUP_SHIFT_RECORD) break;
		}
	}

	/*
	if(nCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}
	*/

	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_SEND_GROUPSHIFT;
	dlg.m_pSynchData = (BYTE*)pData;
	dlg.m_nSynchLen = nCount * sizeof(ACCESS_GROUP_SHIFT_DATA);
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	sc.pTopDlg = NULL;	

	if(pData) free(pData);
}
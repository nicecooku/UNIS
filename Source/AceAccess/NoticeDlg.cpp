// NoticeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "NoticeDlg.h"
#include "ViewTerminal.h"
#include "ViewMonitor.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CNoticeDlg dialog


CNoticeDlg::CNoticeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CNoticeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CNoticeDlg)
	m_dtdate1 = 0;
	m_dtdate2 = 0;
	m_dttime1 = 0;
	m_dttime2 = 0;
	m_strNotice = _T("");
	m_TerminalCheckedIndex = -1;
	//}}AFX_DATA_INIT
}
CNoticeDlg::~CNoticeDlg()
{
	theApp.pSocket->UnRegisterWnd(m_hWnd);
}

void CNoticeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CNoticeDlg)
	DDX_Control(pDX, IDC_LIST_TERMINAL, m_lstTerminal);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_dtdate1);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE2, m_dtdate2);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME1, m_dttime1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME2, m_dttime2);
	DDX_Text(pDX, IDC_ED_NOTICE, m_strNotice);
	DDV_MaxChars(pDX, m_strNotice, 128);
	//}}AFX_DATA_MAP
}

void CNoticeDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_MESSAGE_BROADCAST));

	// Text 변경
	GetDlgItem(IDC_ST_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MESSAGE));
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_ST_TIMEZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIMEZONE));
	GetDlgItem(IDC_BT_SEND)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SETTINGS));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLEAR));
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

BEGIN_MESSAGE_MAP(CNoticeDlg, CDialog)
	//{{AFX_MSG_MAP(CNoticeDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_BT_SEND, OnBtSend)
	ON_WM_TIMER()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CNoticeDlg message handlers
LRESULT CNoticeDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
	
	if (rcvLen >= LEN_HEADER)
		memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	if(ph.Command == CMD_SEND_ALL_NOTICE)
	{
		KillTimer(TIMER_EVENT);

		if(ph.ErrorCode[0] == '0')
		{
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, 3, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else if(strnicmp((char*)ph.ErrorCode, "1010", 4) == 0)
		{
			// Time out
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, 3, theApp.multiLang->GetTextItem(TDS_FAIL));
		}
		else
		{
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, 3, theApp.multiLang->GetTextItem(TDS_UNSUPPORTED_FUNCTION));
		}
		
		SendNoticeMsg();
	}

	return 0L;
}

BOOL CNoticeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE1))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));	
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE2))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));	

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME1))->SetFormat("HH:mm");	
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME2))->SetFormat("HH:mm");	
	
	CTime dtdate = CTime::GetCurrentTime();
	m_dtdate1 = dtdate;//CTime(dtdate.GetYear(), dtdate.GetMonth(), dtdate.GetDay(), 0, 0, 0);
	m_dtdate2 = dtdate;//CTime(dtdate.GetYear(), dtdate.GetMonth(), dtdate.GetDay(), 0, 0, 0);
	m_dttime1 = CTime(dtdate.GetYear(), dtdate.GetMonth(), dtdate.GetDay(), 0, 0, 0);
	m_dttime2 = CTime(dtdate.GetYear(), dtdate.GetMonth(), dtdate.GetDay(), 23, 59, 59);

	RefreshControls();
	m_lstTerminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstTerminal.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstTerminal.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
	m_lstTerminal.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 150);
	m_lstTerminal.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_LEFT, 120);

	long	d_Id = 0;
	char    d_Name[SIZE_NAME+1] = {0,};
	char	tFormat[30];
	sprintf(tFormat, "%%0%dd", sc.tidCipher);
	
	CListCtrlView* pListView = &((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist;

	for(int i = 0; i < pListView->GetItemCount(); i ++)
	{
		char szTerminalID[SIZE_TERMINALIDSTR+1]={0};
		sprintf(szTerminalID, tFormat, atoi(pListView->GetItemText(i, 1)));
		m_lstTerminal.InsertItem(i, "");
		m_lstTerminal.SetItemText(i, 1, szTerminalID);
		m_lstTerminal.SetItemText(i, 2, pListView->GetItemText(i, 2));
	}

	int nCount = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemCount();

	for(i = 0; i < nCount; i ++)
	{
		//char szIdName[SIZE_STRID+SIZE_NAME+1]={0,};
		char szStatus[20]={0,};
		//((CViewTerminal*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(i, 0, szIdName, sizeof(szIdName));

		((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(i, 1, szStatus, sizeof(szStatus));

		if(strcmp(szStatus, theApp.multiLang->GetTextItem(TDS_DISCONNECT)) != 0)
			m_lstTerminal.SetCheck(i);

	}

	theApp.pSocket->RegisterWnd(m_hWnd);
	
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CNoticeDlg::OnBtSend() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	if(m_strNotice.GetLength() > SIZE_MESSAGE) return;
	
	m_Operation = 0x00; // 설정

	int nCount = 0;
	for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
	{
		m_lstTerminal.SetItemText(i, 3, _T(""));
		if(m_lstTerminal.GetCheck(i))
			nCount ++;
	}

	if(nCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}
	
	memset(&m_Notice, 0, sizeof(PUBLIC_NOTICE_MESSAGE));

	m_Notice.Length = sizeof(PUBLIC_NOTICE_MESSAGE);
	m_Notice.Year1 = m_dtdate1.GetYear();
	m_Notice.Month1 = m_dtdate1.GetMonth();
	m_Notice.Day1 = m_dtdate1.GetDay();
	m_Notice.Year2 = m_dtdate2.GetYear();
	m_Notice.Month2 = m_dtdate2.GetMonth();
	m_Notice.Day2 = m_dtdate2.GetDay();
	m_Notice.Hour1 = m_dttime1.GetHour();	
	m_Notice.Minute1 = m_dttime1.GetMinute();
	m_Notice.Hour2 = m_dttime2.GetHour();	
	m_Notice.Minute2 = m_dttime2.GetMinute();
	sprintf(m_Notice.Message, "%s", m_strNotice.Left(SIZE_MESSAGE));

	SendNoticeMsg();
}


void CNoticeDlg::OnBtDelete() 
{
	// TODO: Add your control notification handler code here
	m_Operation = 0x01; // 삭제
	
	int nCount = 0;
	for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
	{
		m_lstTerminal.SetItemText(i, 3, _T(""));
		if(m_lstTerminal.GetCheck(i))
			nCount ++;
	}

	if(nCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}

	SendNoticeMsg();
}

void CNoticeDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	ph;
		memset(&ph, 0x00, BLOCKHEADSIZE);
		ph.Start = START_MARK;
		ph.Command = CMD_SEND_ALL_NOTICE;
		ph.ClientID = sc.cid;
		ph.TerminalID = m_TerminalID;
		memcpy(ph.ErrorCode, "1010", 4); // Server Response TimeOut
		ph.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&ph, BLOCKHEADSIZE);
	}		
	CDialog::OnTimer(nIDEvent);
}


void CNoticeDlg::SendNoticeMsg()
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		GetDlgItem(IDC_BT_SEND)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(TRUE);
		return;
	}
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, 1));

	PACKET_HEADER ph;
	memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = CMD_SEND_ALL_NOTICE;
	ph.ClientID = sc.cid;
	ph.TerminalID = m_TerminalID;
	ph.Param3[0] = m_Operation;
	ph.ExtraDataLen = sizeof(PUBLIC_NOTICE_MESSAGE);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&m_Notice, ph.ExtraDataLen);

	theApp.pSocket->SendPacket(ph, &m_Notice);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, 3, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	
	GetDlgItem(IDC_BT_SEND)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
}

HBRUSH CNoticeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CNoticeDlg::OnOK() 
{
	// TODO: Add extra validation here
	
	CDialog::OnOK();
}

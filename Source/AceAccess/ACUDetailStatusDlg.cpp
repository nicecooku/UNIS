// ACUDetailStatusDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ACUDetailStatusDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CACUDetailStatusDlg dialog


CACUDetailStatusDlg::CACUDetailStatusDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CACUDetailStatusDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CACUDetailStatusDlg)
	mouse_down = false;
	m_pParent = pParent;
	//}}AFX_DATA_INIT
}


void CACUDetailStatusDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CACUDetailStatusDlg)
	DDX_Control(pDX, IDC_LIST_READERVER, m_lstReaderVer);
	DDX_Control(pDX, IDC_BT_8, m_idx8);
	DDX_Control(pDX, IDC_BT_7, m_idx7);
	DDX_Control(pDX, IDC_BT_6, m_idx6);
	DDX_Control(pDX, IDC_BT_5, m_idx5);
	DDX_Control(pDX, IDC_BT_4, m_idx4);
	DDX_Control(pDX, IDC_BT_3, m_idx3);
	DDX_Control(pDX, IDC_BT_2, m_idx2);
	DDX_Control(pDX, IDC_BT_1, m_idx1);

	DDX_Control(pDX, IDC_BT_RD_8, m_idxReader8);
	DDX_Control(pDX, IDC_BT_RD_7, m_idxReader7);
	DDX_Control(pDX, IDC_BT_RD_6, m_idxReader6);
	DDX_Control(pDX, IDC_BT_RD_5, m_idxReader5);
	DDX_Control(pDX, IDC_BT_RD_4, m_idxReader4);
	DDX_Control(pDX, IDC_BT_RD_3, m_idxReader3);
	DDX_Control(pDX, IDC_BT_RD_2, m_idxReader2);
	DDX_Control(pDX, IDC_BT_RD_1, m_idxReader1);

	DDX_Control(pDX, IDC_BT_PTT_4, m_ptt4);
	DDX_Control(pDX, IDC_BT_PTT_3, m_ptt3);
	DDX_Control(pDX, IDC_BT_PTT_2, m_ptt2);
	DDX_Control(pDX, IDC_BT_PTT_1, m_ptt1);
	DDX_Control(pDX, IDC_BT_PTT, m_pttLable);
	DDX_Control(pDX, IDC_BT_ZONE_8, m_zone8);
	DDX_Control(pDX, IDC_BT_ZONE_7, m_zone7);
	DDX_Control(pDX, IDC_BT_ZONE_6, m_zone6);
	DDX_Control(pDX, IDC_BT_ZONE_5, m_zone5);
	DDX_Control(pDX, IDC_BT_ZONE_4, m_zone4);
	DDX_Control(pDX, IDC_BT_ZONE_3, m_zone3);
	DDX_Control(pDX, IDC_BT_ZONE_2, m_zone2);
	DDX_Control(pDX, IDC_BT_ZONE_1, m_zone1);
	DDX_Control(pDX, IDC_BT_ZONE, m_zoneLable);
	DDX_Control(pDX, IDC_BT_LOCK_4, m_lock4);
	DDX_Control(pDX, IDC_BT_LOCK_3, m_lock3);
	DDX_Control(pDX, IDC_BT_LOCK_2, m_lock2);
	DDX_Control(pDX, IDC_BT_LOCK_1, m_lock1);
	DDX_Control(pDX, IDC_BT_LOCK, m_lockLable);
	DDX_Control(pDX, IDC_BT_READER_8, m_reader8);
	DDX_Control(pDX, IDC_BT_READER_7, m_reader7);
	DDX_Control(pDX, IDC_BT_READER_6, m_reader6);
	DDX_Control(pDX, IDC_BT_READER_5, m_reader5);
	DDX_Control(pDX, IDC_BT_READER_4, m_reader4);
	DDX_Control(pDX, IDC_BT_READER_3, m_reader3);
	DDX_Control(pDX, IDC_BT_READER_2, m_reader2);
	DDX_Control(pDX, IDC_BT_READER_1, m_reader1);
	DDX_Control(pDX, IDC_BT_READER, m_readerLable);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CACUDetailStatusDlg, CDialog)
	//{{AFX_MSG_MAP(CACUDetailStatusDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_EXIT, OnBtExit)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_TIMER()
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_MOUSEMOVE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CACUDetailStatusDlg message handlers

BOOL CACUDetailStatusDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	short	shBtnColor = 0;
	m_btnClose.SetIcon(IDI_CLOSE, (int)BTNST_AUTO_GRAY);
	m_btnClose.OffsetColor(CButtonST::BTNST_COLOR_BK_IN, shBtnColor);
	m_btnClose.SetTooltipText(_T(""));

	GetDlgItem(IDC_BT_TITLE)->SetWindowText(m_strTerminal);

	((CSubBtnMask*)GetDlgItem(IDC_BT_PTT))->clrEnableBkgrd = RGB(116,116,116);
	((CSubBtnMask*)GetDlgItem(IDC_BT_PTT))->fEnable = TRUE;
	((CSubBtnMask*)GetDlgItem(IDC_BT_PTT))->ctrl_class = TRUE;	

	((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE))->clrEnableBkgrd = RGB(116,116,116);
	((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE))->fEnable = TRUE;
	((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE))->ctrl_class = TRUE;	

	((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK))->clrEnableBkgrd = RGB(116,116,116);
	((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK))->fEnable = TRUE;
	((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK))->ctrl_class = TRUE;	

	((CSubBtnMask*)GetDlgItem(IDC_BT_READER))->clrEnableBkgrd = RGB(116,116,116);
	((CSubBtnMask*)GetDlgItem(IDC_BT_READER))->fEnable = TRUE;
	((CSubBtnMask*)GetDlgItem(IDC_BT_READER))->ctrl_class = TRUE;	

	for(int i = 0; i < MAX_ACU_ZONE; i ++)
	{
		((CSubBtnMask*)GetDlgItem(IDC_BT_1+i))->clrEnableBkgrd = RGB(0,84,255);
		((CSubBtnMask*)GetDlgItem(IDC_BT_1+i))->fEnable = TRUE;
		((CSubBtnMask*)GetDlgItem(IDC_BT_1+i))->ctrl_class = TRUE;	
	}

	for(i = 0; i < MAX_ACU_READER; i ++)
	{
		((CSubBtnMask*)GetDlgItem(IDC_BT_RD_1+i))->clrEnableBkgrd = RGB(0,84,255);
		((CSubBtnMask*)GetDlgItem(IDC_BT_RD_1+i))->fEnable = TRUE;
		((CSubBtnMask*)GetDlgItem(IDC_BT_RD_1+i))->ctrl_class = TRUE;	
	}

	m_pttLable.SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
	for(i = 0; i < MAX_ACU_PARTITION; i ++)
	{
		GetDlgItem(IDC_BT_PTT_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DISARM));
		((CSubBtnMask*)GetDlgItem(IDC_BT_PTT_1+i))->clrEnableBkgrd = RGB(213,213,213);
		((CSubBtnMask*)GetDlgItem(IDC_BT_PTT_1+i))->fEnable = TRUE;
		((CSubBtnMask*)GetDlgItem(IDC_BT_PTT_1+i))->ctrl_class = TRUE;		
	}

	m_zoneLable.SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE));
	for(i = 0; i < MAX_ACU_ZONE; i ++)
	{
		GetDlgItem(IDC_BT_ZONE_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NORMAL));
		((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE_1+i))->clrEnableBkgrd = RGB(213,213,213);
		((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE_1+i))->fEnable = TRUE;
		((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE_1+i))->ctrl_class = TRUE;
	}

	m_lockLable.SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCK));
	for(i = 0; i < MAX_ACU_LOCK; i ++)
	{
		GetDlgItem(IDC_BT_LOCK_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NORMAL));
		((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK_1+i))->clrEnableBkgrd = RGB(213,213,213);
		((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK_1+i))->fEnable = TRUE;
		((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK_1+i))->ctrl_class = TRUE;
	}

	m_readerLable.SetWindowText(theApp.multiLang->GetTextItem(TDS_READER));
	for(i = 0; i < MAX_ACU_READER; i ++)
	{
		GetDlgItem(IDC_BT_READER_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OK));
		((CSubBtnMask*)GetDlgItem(IDC_BT_READER_1+i))->clrEnableBkgrd = RGB(213,213,213);
		((CSubBtnMask*)GetDlgItem(IDC_BT_READER_1+i))->fEnable = TRUE;
		((CSubBtnMask*)GetDlgItem(IDC_BT_READER_1+i))->ctrl_class = TRUE;
	}

	ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게
	SetWindowPos(&CWnd::wndTopMost, 0, 0, 0, 0, SWP_NOMOVE|SWP_NOSIZE);
	
	LoadStatus(m_TerminalID);
	SetTimer(1, 2000, NULL);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CACUDetailStatusDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
		//return CreateSolidBrush(BLACK);
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CACUDetailStatusDlg::OnBtExit() 
{
	// TODO: Add your control notification handler code here
	
}

void CACUDetailStatusDlg::OnBtClose() 
{
	// TODO: Add your control notification handler code here
	m_pParent->PostMessage(UM_ACUSTATUS_WINDOW_CLOSED, 0, 0);	
	DestroyWindow();
	//CDialog::OnOK();
}

UINT CACUDetailStatusDlg::LoadStatus(long TerminalID)
{
	CString strQ; strQ.Format("where L_ID=%d", TerminalID);
	char szPartition[13]={0,};
	char szZone[25]={0,};
	char szLock[13]={0,};
	char szReader[25]={0,};
	char szReaderVer[MAX_ACU_READER][129]={0,};
	int  len;
	ACU_STATUS status; memset(&status, 0, sizeof(ACU_STATUS));

	
	BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 12, strQ,
		"C_PartitionStatus", COL_VCHAR, szPartition, sizeof(szPartition), &len,
		"C_ZoneStatus", COL_VCHAR, szZone, sizeof(szZone), &len,
		"C_LockStatus", COL_VCHAR, szLock, sizeof(szLock), &len,
		"C_ReaderStatus", COL_VCHAR, szReader, sizeof(szReader), &len,
		"C_ReaderVer1", COL_VCHAR, szReaderVer[0], sizeof(szReaderVer[0]), &len,
		"C_ReaderVer2", COL_VCHAR, szReaderVer[1], sizeof(szReaderVer[1]), &len,
		"C_ReaderVer3", COL_VCHAR, szReaderVer[2], sizeof(szReaderVer[2]), &len,
		"C_ReaderVer4", COL_VCHAR, szReaderVer[3], sizeof(szReaderVer[3]), &len,
		"C_ReaderVer5", COL_VCHAR, szReaderVer[4], sizeof(szReaderVer[4]), &len,
		"C_ReaderVer6", COL_VCHAR, szReaderVer[5], sizeof(szReaderVer[5]), &len,
		"C_ReaderVer7", COL_VCHAR, szReaderVer[6], sizeof(szReaderVer[6]), &len,
		"C_ReaderVer8", COL_VCHAR, szReaderVer[7], sizeof(szReaderVer[7]), &len);

	if(strlen(szPartition) != MAX_ACU_PARTITION || strlen(szZone) != MAX_ACU_ZONE || strlen(szLock) != MAX_ACU_LOCK || strlen(szReader) != MAX_ACU_READER) return 0;
	if(retVal == RSP_OK)
	{
		m_lstReaderVer.ResetContent();

		CString str;
		str = szPartition;

		for(int i = 0; i < MAX_ACU_PARTITION; i ++)
		{
			
			status.partition[i] = atoi(str.Mid(i, 1));
			
			switch(status.partition[i])
			{
				case 0: GetDlgItem(IDC_BT_PTT_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DISARM)); break;
				case 1: GetDlgItem(IDC_BT_PTT_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ARM)); break;
				case 2: GetDlgItem(IDC_BT_PTT_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARM)); break;
			}
			((CSubBtnMask*)GetDlgItem(IDC_BT_PTT_1+i))->Invalidate();
		}

		str = szZone;
		for(i = 0; i < MAX_ACU_ZONE; i ++)
		{
			status.zone[i] = atoi(str.Mid(i, 1));
			switch(status.zone[i])
			{
				case 0: GetDlgItem(IDC_BT_ZONE_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NORMAL)); break;
				case 1: GetDlgItem(IDC_BT_ZONE_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPEN)); break;
				case 2: GetDlgItem(IDC_BT_ZONE_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TROUBLE)); break;
				default: GetDlgItem(IDC_BT_ZONE_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NOTUSE)); break;
			}
			((CSubBtnMask*)GetDlgItem(IDC_BT_ZONE_1+i))->Invalidate();

		}

		str = szLock;
		for(i = 0; i < MAX_ACU_LOCK; i ++)
		{
			status.lock[i] = atoi(str.Mid(i, 1));
			switch(status.lock[i])
			{
				case 0: GetDlgItem(IDC_BT_LOCK_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CLOSE)); break;
				case 1: GetDlgItem(IDC_BT_LOCK_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPEN)); break;
			}
			((CSubBtnMask*)GetDlgItem(IDC_BT_LOCK_1+i))->Invalidate();
		}

		str = szReader;
		for(i = 0; i < MAX_ACU_READER; i ++)
		{
			status.reader[i] = atoi(str.Mid(i, 1));
			switch(status.reader[i])
			{
				case 0: GetDlgItem(IDC_BT_READER_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OK)); break;
				case 1: GetDlgItem(IDC_BT_READER_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ERROR)); break;
				case 2: GetDlgItem(IDC_BT_READER_1+i)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NOTUSE)); break;
			}
			((CSubBtnMask*)GetDlgItem(IDC_BT_READER_1+i))->Invalidate();

			m_lstReaderVer.AddString(szReaderVer[i]);

		}

	}

	return 0;
}

void CACUDetailStatusDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	KillTimer(nIDEvent);
	LoadStatus(m_TerminalID);
	SetTimer(1, 2000, NULL);
	CDialog::OnTimer(nIDEvent);
}

void CACUDetailStatusDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	mouse_down = true;	
	SetCapture();

	GetWindowRect(&curRect);
	ptMouseDown = point;

	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_SIZEALL));	
	CDialog::OnLButtonDown(nFlags, point);
}

void CACUDetailStatusDlg::OnLButtonUp(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	mouse_down = false;	
	ReleaseCapture();
	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_ARROW));
	
	SetRect(&curRect, curRect.left + (point.x - ptMouseDown.x),
					  curRect.top + (point.y - ptMouseDown.y),
					  curRect.right + (point.x - ptMouseDown.x),
					  curRect.bottom + (point.y - ptMouseDown.y));
	MoveWindow(&curRect, TRUE);	
	CDialog::OnLButtonUp(nFlags, point);
}

void CACUDetailStatusDlg::OnMouseMove(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	if(mouse_down)
	{
		SetRect(&curRect, curRect.left + (point.x - ptMouseDown.x),
						  curRect.top + (point.y - ptMouseDown.y),
						  curRect.right + (point.x - ptMouseDown.x),
						  curRect.bottom + (point.y - ptMouseDown.y));
		MoveWindow(&curRect, TRUE);
	}	
	CDialog::OnMouseMove(nFlags, point);
}


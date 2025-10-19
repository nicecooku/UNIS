// DVRConfigDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DVRConfigDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDVRConfigDlg dialog


CDVRConfigDlg::CDVRConfigDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDVRConfigDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDVRConfigDlg)
	m_sIP = _T("");
	m_nDVRID = -1;
	m_sLoginID = _T("");
	m_sLoginPW = _T("");
	m_nPort = 0;
	m_nPrevTime = 0;
	//}}AFX_DATA_INIT

	m_nSelectIndex = -1;
}


void CDVRConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDVRConfigDlg)
	DDX_Control(pDX, IDC_CB_DVRID, m_cbDVR);
	DDX_Control(pDX, IDC_LIST_DVR, m_lcdvr);
	DDX_Text(pDX, IDC_ED_IP, m_sIP);
	DDX_CBIndex(pDX, IDC_CB_DVRID, m_nDVRID);
	DDX_Text(pDX, IDC_ED_LOGINID, m_sLoginID);
	DDX_Text(pDX, IDC_ED_PASSWORD, m_sLoginPW);
	DDX_Text(pDX, IDC_ED_PORT, m_nPort);
	DDX_Text(pDX, IDC_ED_PREVTIME, m_nPrevTime);
	DDV_MinMaxUInt(pDX, m_nPrevTime, 0, 1800);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CDVRConfigDlg, CDialog)
	//{{AFX_MSG_MAP(CDVRConfigDlg)
	ON_BN_CLICKED(IDC_BTN_ADD, OnBtnAdd)
	ON_BN_CLICKED(IDC_BTN_MODIFY, OnBtnModify)
	ON_BN_CLICKED(IDC_BTN_DELETE, OnBtnDelete)
	ON_BN_CLICKED(IDC_BTN_CLOSE, OnBtnClose)
	ON_NOTIFY(NM_CLICK, IDC_LIST_DVR, OnClickListDvr)
	ON_NOTIFY(UDN_DELTAPOS, IDC_SPIN1, OnDeltaposSpin1)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDVRConfigDlg message handlers


BOOL CDVRConfigDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	RefreshControls();
	ReadData();


	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CDVRConfigDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_DVR));
	GetDlgItem(IDC_ST_DVR_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DVR_ID));
	GetDlgItem(IDC_ST_DVR_IP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DVR_IP));
	GetDlgItem(IDC_ST_DVR_PORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DVR_PORT));
	GetDlgItem(IDC_ST_LOGINID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DVR_LOGINID));
	GetDlgItem(IDC_ST_PASSWORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DVR_LOGINPW));
	GetDlgItem(IDC_ST_PREVTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DVR_PREV_PLAYTIME));

	GetDlgItem(IDC_BTN_ADD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BTN_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BTN_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BTN_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	m_lcdvr.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcdvr.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DVR_ID), LVCFMT_CENTER, 70);
	m_lcdvr.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_DVR_IP), LVCFMT_CENTER, 100);
	m_lcdvr.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_DVR_PORT), LVCFMT_CENTER, 100);
	m_lcdvr.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_DVR_LOGINID), LVCFMT_CENTER, 100);
	m_lcdvr.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_DVR_LOGINPW), LVCFMT_CENTER, 120);
	m_lcdvr.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_DVR_PREV_PLAYTIME), LVCFMT_CENTER, 120);


	((CEdit *)GetDlgItem(IDC_ED_PREVTIME))->SetLimitText(4);

	CString str;
	for(int i = 1; i <= sc.nUnisMaxDVR; i++)
	{
		str.Format("%d", i);
		m_cbDVR.AddString(str);
	}

	m_cbDVR.SetCurSel(0);
}

void CDVRConfigDlg::OnBtnAdd() 
{
	// TODO: Add your control notification handler code here
	
	UpdateData(TRUE);

	if(!CheckListExist(m_nDVRID + 1))
	{
		return ;
	}
	

	d_dvrID = m_nDVRID + 1;
	strcpy(d_dvrIP, m_sIP);
	d_dvrPort = m_nPort;
	strcpy(d_dvrLoginID, m_sLoginID);
	strcpy(d_dvrLoginPW, m_sLoginPW);
	d_prevTime = m_nPrevTime;;

	if(!CheckValidate())
	{
		return ;
	}

	BYTE retVal = theApp.udb.dbRecordWrite("iDVRInfo", 6, 
		"L_DVRID", COL_LONG, &d_dvrID, sizeof(LONG),
		"C_DVRIP", COL_VCHAR, d_dvrIP, strlen(d_dvrIP), 
		"L_DVRPort", COL_LONG, &d_dvrPort, sizeof(LONG),
		"C_DVRLoginID", COL_VCHAR, d_dvrLoginID, strlen(d_dvrLoginID),
		"C_DVRLoginPW", COL_VCHAR, d_dvrLoginPW, strlen(d_dvrLoginPW),
		"L_PrevTime", COL_LONG, &d_prevTime, sizeof(LONG));

	if(retVal != RSP_OK)
	{
		AfxMessageBox("iDVRInfo Write Fail");
	}
	else
	{
		int nIdx = m_lcdvr.GetItemCount();

		CString str;
		str.Format("%d", d_dvrID);
		m_lcdvr.InsertItem(nIdx, str);				//DVRID
		m_lcdvr.SetItemText(nIdx, 1, d_dvrIP);		//DVRIP
		str.Format("%d", d_dvrPort);
		m_lcdvr.SetItemText(nIdx, 2, str);			//DVRPort
		m_lcdvr.SetItemText(nIdx, 3, d_dvrLoginID);	//LoginID
		m_lcdvr.SetItemText(nIdx, 4, d_dvrLoginPW);	//Password
		str.Format("%d", d_prevTime);
		m_lcdvr.SetItemText(nIdx, 5, str);			//PrevTime

		DVRINFO *pDVRInfo = new DVRINFO;
		if(pDVRInfo != NULL)
		{
			pDVRInfo->dvrID = d_dvrID;
			strcpy(pDVRInfo->dvrIP, d_dvrIP);
			pDVRInfo->dvrPort = d_dvrPort;
			strcpy(pDVRInfo->dvrLoginID, d_dvrLoginID);
			strcpy(pDVRInfo->dvrLoginPW, d_dvrLoginPW);
			pDVRInfo->prevTime = d_prevTime;

			theApp.m_mapDVRInfo[d_dvrID] = pDVRInfo;
		}
	}

	m_nSelectIndex = -1;
}

void CDVRConfigDlg::OnBtnModify() 
{
	// TODO: Add your control notification handler code here
	
	if(m_nSelectIndex < 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return ;
	}

	UpdateData(TRUE);

	if(!CheckValidate())
	{
		return ;
	}

	d_dvrID = m_nDVRID + 1;
	strcpy(d_dvrIP, m_sIP);
	d_dvrPort = m_nPort;
	strcpy(d_dvrLoginID, m_sLoginID);
	strcpy(d_dvrLoginPW, m_sLoginPW);
	d_prevTime = m_nPrevTime;;

	CString strQ, str;
	strQ.Format("where L_DVRID = %d", m_nDVRID + 1);
	BYTE retVal = theApp.udb.dbRecordUpdate("iDVRInfo", 5, strQ,
		"C_DVRIP", COL_VCHAR, d_dvrIP, strlen(d_dvrIP),
		"L_DVRPort", COL_LONG, &d_dvrPort, sizeof(LONG),
		"C_DVRLoginID", COL_VCHAR, d_dvrLoginID, strlen(d_dvrLoginID),
		"C_DVRLoginPW", COL_VCHAR, d_dvrLoginPW, strlen(d_dvrLoginPW),
		"L_PrevTime", COL_LONG, &d_prevTime, sizeof(LONG));

	if(retVal != RSP_OK)
	{
		AfxMessageBox("iDVRInfo DB Update Fail");
	}
	else
	{
		m_lcdvr.SetItemText(m_nSelectIndex, 1, d_dvrIP);

		str.Format("%d", d_dvrPort);
		m_lcdvr.SetItemText(m_nSelectIndex, 2, str);

		m_lcdvr.SetItemText(m_nSelectIndex, 3, d_dvrLoginID);

		m_lcdvr.SetItemText(m_nSelectIndex, 4, d_dvrLoginPW);

		str.Format("%d", d_prevTime);
		m_lcdvr.SetItemText(m_nSelectIndex, 5, str);

		DVRINFO *pDVRInfo = theApp.m_mapDVRInfo[m_nDVRID + 1];
		if(pDVRInfo)
		{
			strcpy(pDVRInfo->dvrIP , d_dvrIP);
			pDVRInfo->dvrPort = d_dvrPort;
			strcpy(pDVRInfo->dvrLoginID , d_dvrLoginID);
			strcpy(pDVRInfo->dvrLoginPW , d_dvrLoginPW);
			pDVRInfo->prevTime = d_prevTime;
		}
	}	

	m_nSelectIndex = -1;
}

void CDVRConfigDlg::OnBtnDelete() 
{
	// TODO: Add your control notification handler code here
	
	if(m_nSelectIndex < 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return ;
	}
	
	UpdateData(TRUE);
	
	CString strDVRID = m_lcdvr.GetItemText(m_nSelectIndex, 0);
	
	
	CString strQ;
	strQ.Format("where L_DVRID = %d", atol(strDVRID));
	BYTE retVal = theApp.udb.dbRecordDelete("iDVRInfo", strQ);
	if(retVal == RSP_OK)
	{
		m_lcdvr.DeleteItem(m_nSelectIndex);
		
		theApp.m_DVRInfoIter = theApp.m_mapDVRInfo.begin();
		
		for(; theApp.m_DVRInfoIter != theApp.m_mapDVRInfo.end(); theApp.m_DVRInfoIter++)
		{
			DVRINFO *pDVRInfo = theApp.m_DVRInfoIter->second;
			if(pDVRInfo)
			{
				if(pDVRInfo->dvrID == atol(strDVRID))
				{
					delete pDVRInfo;
					theApp.m_mapDVRInfo.erase(theApp.m_DVRInfoIter++);					
					break;
				}
			}
		}
	}
	else
	{
		AfxMessageBox("iDVRInfo DB Delete Fail");
	}
	
	m_nSelectIndex = -1;
}

void CDVRConfigDlg::OnBtnClose() 
{
	// TODO: Add your control notification handler code here
	CDialog::OnOK();
}

BOOL CDVRConfigDlg::CheckValidate()
{
	if(strlen(m_sIP) <= 0)
	{
		AfxMessageBox("Input the IP Address");
		return FALSE;
	}

	if(strlen(m_sLoginID) <= 0)
	{
		AfxMessageBox("Input the Login ID");
		return FALSE;
	}
	
	return TRUE;
}

void CDVRConfigDlg::ReadData()
{
	m_lcdvr.DeleteAllItems();

	long nRow = 0;
	CString str;

	BYTE retVal = theApp.udb.dbFetchRead("iDVRInfo", 6, "",
		"L_DVRID", COL_LONG, &d_dvrID, sizeof(d_dvrID), &l_dvrID,
		"C_DVRIP", COL_VCHAR, d_dvrIP, sizeof(d_dvrIP), &l_dvrIP,
		"L_DVRPort", COL_LONG, &d_dvrPort, sizeof(d_dvrPort), &l_dvrPort,
		"C_DVRLoginID", COL_VCHAR, d_dvrLoginID, sizeof(d_dvrLoginID), &l_dvrLoginID,
		"C_DVRLoginPW", COL_VCHAR, d_dvrLoginPW, sizeof(d_dvrLoginPW), &l_dvrLoginPW,
		"L_PrevTime", COL_LONG, &d_prevTime, sizeof(d_prevTime), &l_prevTime);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%d", d_dvrID);
			m_lcdvr.InsertItem(nRow, str);

			m_lcdvr.SetItemText(nRow, 1, d_dvrIP);

			str.Format("%d", d_dvrPort);
			m_lcdvr.SetItemText(nRow, 2, str);

			m_lcdvr.SetItemText(nRow, 3, d_dvrLoginID);

			m_lcdvr.SetItemText(nRow, 4, d_dvrLoginPW);

			str.Format("%d", d_prevTime);
			m_lcdvr.SetItemText(nRow, 5, str);

			nRow++;
		}
	}
	theApp.udb.dbFetchEnd();
}

BOOL CDVRConfigDlg::CheckListExist(long dvrID)
{
	CString strID;
	int nCount = m_lcdvr.GetItemCount();

	for(int i = 0; i < nCount; i++)
	{
		strID = m_lcdvr.GetItemText(i, 0);
		if(atol(strID) == dvrID)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_ID));
			return FALSE;
		}
	}
	return TRUE;
}

void CDVRConfigDlg::OnClickListDvr(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	NM_LISTVIEW*  pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = pNMListView->iItem;
	if(nItem < 0) return;

	m_nSelectIndex = nItem;
	CString str;
	
	str = m_lcdvr.GetItemText(nItem, 0);
	m_nDVRID = atol(str) - 1;

	str = m_lcdvr.GetItemText(nItem, 1);
	m_sIP = str;

	str = m_lcdvr.GetItemText(nItem, 2);
	m_nPort = atol(str);

	str = m_lcdvr.GetItemText(nItem, 3);
	m_sLoginID = str;
	
	str = m_lcdvr.GetItemText(nItem, 4);
	m_sLoginPW = str;
	
	str = m_lcdvr.GetItemText(nItem, 5);
	m_nPrevTime = atol(str);

	UpdateData(FALSE);

	*pResult = 0;
}

void CDVRConfigDlg::OnDeltaposSpin1(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_UPDOWN* pNMUpDown = (NM_UPDOWN*)pNMHDR;
	// TODO: Add your control notification handler code here
	
	int nNow;
	CString str, sVal;
	GetDlgItem(IDC_ED_PREVTIME)->GetWindowText(str);
	
	if(pNMUpDown->iDelta > 0)	//¾Æ·¡ 
	{				
		nNow = max(atoi(str) -1, 0);
	}
	else						//À§
	{
		nNow = min(atoi(str) + 1, 1800);
	}
	
	str.Format("%d", nNow);
	GetDlgItem(IDC_ED_PREVTIME)->SetWindowText(str);
	*pResult = 0;
}

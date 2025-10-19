// CCTVImageDB.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MainFrm.h"
#include "CCTVImageDB.h"

#ifdef _NVR

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CCCTVImageDB dialog

CCCTVImageDB::CCCTVImageDB(CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVImageDB::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVImageDB)
		// NOTE: the ClassWizard will add member initialization here

	m_nSelectList = -1;	
	//}}AFX_DATA_INIT
}


void CCCTVImageDB::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVImageDB)
	DDX_Control(pDX, IDC_SLIDER1, m_ctl_Slider);
	DDX_Control(pDX, IDC_LIST_HDD, m_ctl_HDDList);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVImageDB, CDialog)
	//{{AFX_MSG_MAP(CCCTVImageDB)
	ON_BN_CLICKED(IDC_BTN_CREATEDB, OnBtnCreatedb)
	ON_NOTIFY(NM_CLICK, IDC_LIST_HDD, OnClickListHdd)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_HSCROLL()
	ON_BN_CLICKED(IDC_BTN_CANCEL, OnBtnCancel)
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
	
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCCTVImageDB message handlers

BOOL CCCTVImageDB::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	SetWindowText(theApp.multiLang->GetTextItem(TDS_IMAGEDB));
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	GetDlgItem(IDC_BTN_CREATEDB)->EnableWindow(FALSE);

	RefreshControls();
	RequestServerDiskInfo();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

LRESULT CCCTVImageDB::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER	ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	switch(ph.Command)
	{
		case 0xA1:
			{
				if(ph.Param3[0] == 0x00)	//Get
				{
					GetDlgItem(IDC_BTN_CREATEDB)->EnableWindow(TRUE);
					BYTE extData[SOCKET_BUFFSIZE];
					memset(extData, 0x00, sizeof(extData));
					memcpy(extData, &rcvBuf[LEN_HEADER], ph.ExtraDataLen);
					
					m_ctl_HDDList.DeleteAllItems();
					
					
					map<char, DISK_INFO *>::iterator iter;
					for(iter = m_mapDiskSize.begin() ; iter != m_mapDiskSize.end(); iter++)
					{
						DISK_INFO *pDiskInfo = iter->second;
						delete pDiskInfo;
						m_mapDiskSize.erase(iter++);						
					}

					for(int idx = 0; idx < ph.ExtraDataLen; )
					{
						DISK_INFO *pDiskInfo = new DISK_INFO;
						memcpy(pDiskInfo, &extData[idx], sizeof(DISK_INFO));			idx += sizeof(DISK_INFO);
						InsertDiskInfo(pDiskInfo);
						//InsertDiskInfo(DiskInfo.sDrive, DiskInfo.i64TotalBytes, DiskInfo.i64FreeBytes, DiskInfo.i64StorageBytes);

						m_mapDiskSize[pDiskInfo->sDrive[0]] = pDiskInfo;
					}
				}
				else
				{
					GetDlgItem(IDC_BTN_CREATEDB)->EnableWindow(TRUE);
					GetDlgItem(IDC_ST_RESULT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_SETTING));

#if 1	//hwang: 딜레이가 있는것 같아 임시 주석
					//PACKET_HEADER	bh;
					memset(&ph, 0x00, LEN_HEADER);
					ph.Start = START_MARK;
					ph.Command = 0xA1;
					ph.ClientID = sc.cid;
					ph.TerminalID = 0;
					ph.Param3[0] = 0x00; // Get
					memcpy(ph.ErrorCode, "0000", 4); // Server Response TimeOut
					ph.ExtraDataLen = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					theApp.pSocket->Send((BYTE *)&ph, LEN_HEADER); // Refresh 하기 위해 정보 다시 얻는다.
#endif
				}				
			}
			break;
	}
	return 0;
}

void CCCTVImageDB::OnBtnCreatedb() 
{
	// TODO: Add your control notification handler code here
	if(m_nSelectList < 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_DRIVELIST));
		return ;
	}

	CString strDrive = m_ctl_HDDList.GetItemText(m_nSelectList, 0);
	CString strStorage = m_ctl_HDDList.GetItemText(m_nSelectList, 3);
	int nIdx = strStorage.Find("%", 0);
	if(nIdx >= 0)
	{
//		if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NEW_ALLOC_SIZE), MB_OKCANCEL) == IDOK)
		{			
			int nLastIdx = strStorage.ReverseFind('(');
			CString strDiskSize = strStorage.Mid(nIdx + 2, nLastIdx - nIdx - 2);
			
			DISK_INFO DiskInfo;
			strcpy(DiskInfo.sDrive, strDrive);
			DiskInfo.i64StorageBytes = atoi(strDiskSize);
			DiskInfo.i64TotalBytes = 0;	//불필요한정보
			DiskInfo.i64FreeBytes = 0;	//불필요한정보
			DiskInfo.i64UsedBytes = 0;

			//hwang : NVRServer

			map<char, DISK_INFO *>::iterator iter;
			for(iter = m_mapDiskSize.begin(); iter != m_mapDiskSize.end(); iter++)
			{
				char drivename = iter->first;
				DISK_INFO *pDiskInfo = iter->second;
				if( pDiskInfo->sDrive[0] == strDrive.GetAt(0)) 
				{

					if( pDiskInfo->i64StorageBytes + 100 >= (DiskInfo.i64StorageBytes * 1024 * 1024))	// NVR 서버에서 1/100으로 변환시 문제가 될수 있어서 + 100을 추가함.
					{
						AfxMessageBox(theApp.multiLang->GetTextItem(TDS_APPEND_ALLOC));
						return ;
					}
					else
					{						
						if(pDiskInfo->i64StorageBytes > 0)
						{
							DiskInfo.i64StorageBytes = atoi(strDiskSize) - ((pDiskInfo->i64StorageBytes/1024)/1024);						
						}
					}
					break;
				}
			}

			BYTE extData[SOCKET_BUFFSIZE];
			memcpy(extData, &DiskInfo, sizeof(DISK_INFO));
			
			PACKET_HEADER	bh;
			memset(&bh, 0x00, LEN_HEADER);
			bh.Start = START_MARK;
			bh.Command = 0xA1;
			bh.ClientID = sc.cid;
			bh.TerminalID = 0;
			bh.Param3[0] = 0x01; // Set
			memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
			bh.ExtraDataLen = sizeof(DISK_INFO);
			bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
			bh.ExtraCheckSum = GetExtraCheckSum(extData, bh.ExtraDataLen);
			theApp.pSocket->SendPacket(bh, extData);

			GetDlgItem(IDC_ST_RESULT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_WAIT_FOR_CREATE));
			GetDlgItem(IDC_BTN_CREATEDB)->EnableWindow(FALSE);
			//BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_MODIFY, 1, 0, 0);	//서버를 stop, run
		}
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ALLOC_SIZE));
	}	
}

void CCCTVImageDB::RefreshControls()
{
	//하드디스크 리스트
	m_ctl_HDDList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_ctl_HDDList.ModifyStyle(0, LVS_SHOWSELALWAYS);
	m_ctl_HDDList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DRIVENAME), LVCFMT_CENTER);
	m_ctl_HDDList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TOTAL_SIZE), LVCFMT_CENTER);	
	m_ctl_HDDList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_FREE_SIZE), LVCFMT_CENTER);
	m_ctl_HDDList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_STORAGE_SIZE), LVCFMT_CENTER);

	m_ctl_HDDList.SetColumnWidth(0, 100);
	m_ctl_HDDList.SetColumnWidth(1, 120);
	m_ctl_HDDList.SetColumnWidth(2, 120);
	m_ctl_HDDList.SetColumnWidth(3, 140);

	GetDlgItem(IDC_BTN_CREATEDB)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BTN_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	m_ctl_Slider.SetRangeMin(0);
	m_ctl_Slider.SetRangeMax(100);
	m_ctl_Slider.SetPageSize(1);
	m_ctl_Slider.SetRange(0, 100);
	m_ctl_Slider.EnableWindow(FALSE);	
}

__int64 CCCTVImageDB::ByteToGiga(__int64 num)
{
	return (((num /1024)/1024)/1024);
}

__int64 CCCTVImageDB::ByteToMega(__int64 num)
{
	return ((num / 1024) / 1024);
}

void CCCTVImageDB::OnClickListHdd(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_ctl_HDDList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;	

	m_nSelectList = nItem;
	CString strFree = m_ctl_HDDList.GetItemText(nItem, 2);
	CString strImage = m_ctl_HDDList.GetItemText(nItem, 3);

	int nFirstIdx = 0;
	int nLastIdx = 0;
	int nFreeSize = 0;
	int nImageSize = 0;

	nFirstIdx = strFree.Find("(");	
	nFreeSize = atol(strFree.Left(nFirstIdx));


	nFirstIdx = strImage.Find("%");
	if(nFirstIdx >= 0)
	{
		nLastIdx = strImage.Find("(");
		nImageSize = atol(strImage.Mid(nFirstIdx + 2, nLastIdx - nFirstIdx));
	}
	else
	{
		nFirstIdx = strImage.Find("(");		
		nImageSize = atol(strImage.Left(nFirstIdx));
	}
	
	if(nImageSize == 0)
	{
		m_ctl_Slider.SetPos(nImageSize);
	}
	else
	{
		int nTotalSize = nImageSize + nFreeSize;		
		//m_ctl_Slider.SetPos( (nImageSize * 100)/nFreeSize );
		m_ctl_Slider.SetPos((nImageSize * 100) / nTotalSize);
	}	

	*pResult = 0;
	m_ctl_Slider.EnableWindow(TRUE);
}

BOOL CCCTVImageDB::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);

	return CDialog::DestroyWindow();
}

#if 1
void CCCTVImageDB::InsertDiskInfo(DISK_INFO *pDiskInfo)
{
	int nCount = m_ctl_HDDList.GetItemCount();
	
	CString strTotal, strFree, strStorage;

	strTotal.Format("%I64d(%I64d GB)", ByteToMega(pDiskInfo->i64TotalBytes), ByteToGiga(pDiskInfo->i64TotalBytes));
	strFree.Format("%I64d(%I64d GB)", ByteToMega(pDiskInfo->i64FreeBytes), ByteToGiga(pDiskInfo->i64FreeBytes));
	strStorage.Format("%I64d(%I64d GB)", ByteToMega(pDiskInfo->i64StorageBytes), ByteToGiga(pDiskInfo->i64StorageBytes));

	m_ctl_HDDList.InsertItem(nCount, pDiskInfo->sDrive);
	m_ctl_HDDList.SetItemText(nCount, 1, strTotal);	
	m_ctl_HDDList.SetItemText(nCount, 2, strFree);
	m_ctl_HDDList.SetItemText(nCount, 3, strStorage);
}
#else
void CCCTVImageDB::InsertDiskInfo(char *sDiskName, __int64 nTotalSize, __int64 nFreeSize, __int64 nStorageSize)
{
	int nCount = m_ctl_HDDList.GetItemCount();
	
	CString strTotal, strFree, strStorage;

	strTotal.Format("%I64d(%I64d GB)", ByteToMega(nTotalSize), ByteToGiga(nTotalSize));
	strFree.Format("%I64d(%I64d GB)", ByteToMega(nFreeSize), ByteToGiga(nFreeSize));
	strStorage.Format("%I64d(%I64d GB)", ByteToMega(nStorageSize), ByteToGiga(nStorageSize));

	m_ctl_HDDList.InsertItem(nCount, sDiskName);
	m_ctl_HDDList.SetItemText(nCount, 1, strTotal);	
	m_ctl_HDDList.SetItemText(nCount, 2, strFree);
	m_ctl_HDDList.SetItemText(nCount, 3, strStorage);
}
#endif

void CCCTVImageDB::RequestServerDiskInfo()
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = 0xA1;
	bh.ClientID = sc.cid;
	bh.TerminalID = 0;
	bh.Param3[0] = 0x00; // Get
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->Send((BYTE *)&bh, LEN_HEADER);
}

void CCCTVImageDB::OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar) 
{
	// TODO: Add your message handler code here and/or call default
	
	if(pScrollBar)
	{
		if(pScrollBar == (CScrollBar *)&m_ctl_Slider)
		{
			if(nSBCode == TB_PAGEUP)
			if(m_nSelectList < 0)
			{
				//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_DRIVELIST));
				return ;
			}
			
			int nPos = m_ctl_Slider.GetPos();
			CString strTotal = m_ctl_HDDList.GetItemText(m_nSelectList, 1);
			CString strFree = m_ctl_HDDList.GetItemText(m_nSelectList, 2);
			CString strStorage = m_ctl_HDDList.GetItemText(m_nSelectList, 3);

			__int64 nTotal = 0;
			__int64 nUsed = 0;
			__int64 nStorage = 0;
			__int64 nFree = 0;
		//	m_mapDiskSize[DiskInfo.sDrive[m_nSelectList]];
			CString strDrive = m_ctl_HDDList.GetItemText(m_nSelectList, 0);	//Drive Name
			map<char, DISK_INFO *>::iterator iter;
			for(iter = m_mapDiskSize.begin() ; iter != m_mapDiskSize.end(); iter++)
			{				
				DISK_INFO *pDiskInfo = (*iter).second;
				if(pDiskInfo && pDiskInfo->sDrive[0] == strDrive.GetAt(0))
				{
					nTotal = ByteToMega(pDiskInfo->i64TotalBytes - pDiskInfo->i64UsedBytes) ;						
					nStorage = (nPos * nTotal) / 100;					
					strStorage.Format("%d%% %ld(%ld GB)", nPos,   (long)nStorage, (long)nStorage/1024);			
					m_ctl_HDDList.SetItemText(m_nSelectList, 3, strStorage);
					break;
				}
			}
		}
	}

	CDialog::OnHScroll(nSBCode, nPos, pScrollBar);
}

void CCCTVImageDB::OnBtnCancel() 
{
	// TODO: Add your control notification handler code here
	CDialog::OnOK();
}

HBRUSH CCCTVImageDB::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CCCTVImageDB::OnDestroy() 
{
	CDialog::OnDestroy();
	
	map<char, DISK_INFO *>::iterator iter;
	for(iter = m_mapDiskSize.begin() ; iter != m_mapDiskSize.end(); iter++)
	{
		delete(iter->second);
		m_mapDiskSize.erase(iter++);						
	}
}

#endif //_NVR
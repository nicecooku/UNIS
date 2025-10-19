// AccessTypeTab_CARD.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "AccessTypeTab_CARD.h"

#include "InfoEmployeDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_CARD dialog


CAccessTypeTab_CARD::CAccessTypeTab_CARD(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTypeTab_CARD::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTypeTab_CARD)
	m_CardNum = _T("");
	//}}AFX_DATA_INIT
}


void CAccessTypeTab_CARD::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTypeTab_CARD)
	DDX_Control(pDX, IDC_LC_CARDNUM, m_lcCardNum);
	DDX_Text(pDX, IDC_ED_CARDNUM, m_CardNum);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTypeTab_CARD, CDialog)
	//{{AFX_MSG_MAP(CAccessTypeTab_CARD)
	ON_BN_CLICKED(IDC_BT_CARD_READ, OnBtCardRead)
	ON_BN_CLICKED(IDC_BT_CARD_INSERT, OnBtCardInsert)
	ON_BN_CLICKED(IDC_BT_CARD_DELETE, OnBtCardDelete)
	ON_WM_CTLCOLOR()
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_CARDNUM, OnItemchangedLcCardnum)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_CARD message handlers


BOOL CAccessTypeTab_CARD::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	pDlg = (CInfoEmployeDlg *)GetParent()->GetParent();

	RefreshControls();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}


void CAccessTypeTab_CARD::RefreshControls()
{
	// 카드리스트 정의
	m_lcCardNum.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcCardNum.InsertColumn(0, "", LVCFMT_LEFT, 200);	

	GetDlgItem(IDC_BT_CARD_READ)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CARD_READING));
	GetDlgItem(IDC_BT_CARD_INSERT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_CARD_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));

}

void CAccessTypeTab_CARD::OnBtCardRead() 
{
	// TODO: Add your control notification handler code here

	// 카드 레이아웃 얻어서
	// 일반카드(시리얼인증만), 지문카드는 시리얼번호 읽고
	// 데이타 카드는 레이아웃에 맞춰서 읽어들이자
	// 시리얼 번호 인증에 대해서 형식, 길이를 처리함.(단 미지정 or 지문카드 ==> RF:3,5Decimal, SC:Hexa String로 함.

	UpdateData(TRUE);

	d_cardtype = d_readtype = -1;
	long	serialType = 0; // 기본 지정

	BYTE retVal = theApp.udb.dbRecordRead("iCardInfo", 5, "",
			"L_CardSize", COL_LONG, &d_cardsize, sizeof LONG, &l_cardsize,
			"L_CardType", COL_LONG, &d_cardtype, sizeof LONG, &l_cardtype,
			"L_ReadType", COL_LONG, &d_readtype, sizeof LONG, &l_readtype,
			"L_TemplateSize", COL_LONG, &d_templatesize, sizeof LONG, &l_templatesize,
			"L_TemplateCount", COL_LONG, &d_templatecount, sizeof LONG, &l_templatecount);
	if(retVal == RSP_OK)
	{
		serialType = d_templatesize;
		if(d_cardtype == 1) 
		{
			serialType = 0; // 지문카드 ==> 기본으로 처리
		}
		else // 데이타 카드 중 MAD카드도 기본 시리얼로 처리
		{
			if(d_readtype == 2)
			{
				serialType = 0; // MAD 카드 ==> 기본으로 처리
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		serialType = 0; // 없음 ==> 기본으로 처리
	}
	else // RSP_ERROR
	{
		theApp.udb.ErrorMessage("[R:iCardInfo] Fail to Read Card");
		return;
	}
	
	UCBioAPI_UINT32				nNumDevice = 0;
	UCBioAPI_DEVICE_ID*			pDeviceID;
	UCBioAPI_DEVICE_INFO_EX*	pDeviceInfoEx;
	UCBioAPI_DEVICE_ID			DeviceID = 0;
	
	UCBioAPI_RETURN err = UCBioAPI_EnumerateDevice(sc.hUCBioAPI, &nNumDevice, &pDeviceID, &pDeviceInfoEx);
	if(err == UCBioAPIERROR_NONE)
	{
		for(int i = 0; i < nNumDevice; i++)
		{
			DeviceID = pDeviceID[i];
			break;
		}
	}
	else
	{
		BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
		return;
	}

	if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
	{
		if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
		{
			sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
		}
		else
		{
			BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
			return;
		}
	}
	
	m_CardNum = "Reading...";
	UpdateData(FALSE);
	UpdateWindow();

	m_CardNum = "";

	if(d_cardtype == 0 && d_readtype == 1) // 데이타 카드 ==> Layout 규약에 맞게 데이타 읽자
	{
		// Card Reader Power On
		err = UCBioAPI_SC_RFPowerOn(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
		if(err != UCBioAPIERROR_NONE)
		{
			BSPErrorMsg(_T("Failed to ready Card Reader.!"), err);
			m_CardNum = "Read Error. !!!";
			GetDlgItem(IDC_ED_CARDNUM)->UpdateData(FALSE);
			return;
		}
		BYTE	keyValue[20];
		BYTE	buff[32];
		WORD	buffLen;
		char	carddata[32];
		// Card Layout 데로 카드 읽어서 Data 완성함.
		retVal = theApp.udb.dbFetchRead("iCardLayout", 6, "order by L_Index",
			"L_Sector", COL_LONG, &d_sector, sizeof LONG, &l_sector,
			"L_Block", COL_LONG, &d_block, sizeof LONG, &l_block,
			"L_Start", COL_LONG, &d_start, sizeof LONG, &l_start,
			"L_Length", COL_LONG, &d_length, sizeof LONG, &l_length,
			"L_KeyType", COL_LONG, &d_keytype, sizeof LONG, &l_keytype,
			"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				StrToHex(d_keyvalue, keyValue, 12);
				//카드 Block 읽어 카드값에 저장
				err = UCBioAPI_SC_ReadBlock(sc.hUCBioAPI, d_keytype, d_sector, d_block, keyValue, buff, &buffLen, UCBioAPI_SC_LED_TOGGLE);
				if (err == UCBioAPIERROR_NONE)
				{
					memset(carddata, 0x00, sizeof carddata);
					strncpy(carddata, (char*)&buff[d_start], d_length);
					m_CardNum += carddata;
				}
				else
				{
					// 기타 에러 상황
					BSPErrorMsg(_T("Failed to get Card Data!!!"), err);
					m_CardNum = "";
				}
			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[FR:iCardLayout] Fail to Read Card");
			m_CardNum = "Read Error. !!!";
		}
		retVal = theApp.udb.dbFetchEnd();
	
		// Card Reader Power OFF
		UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
	}
	else // 일반 시리얼 혹은 지문카드 ==> 시리얼 번호 읽자
	{
		BYTE	buff[SIZE_CARDNUM] = {0,};
		WORD	len=0;
			
		UCBioAPI_RETURN err = UCBioAPI_SC_ReadSerial(sc.hUCBioAPI, buff, &len, UCBioAPI_SC_LED_TOGGLE);
		if (err == UCBioAPIERROR_NONE)
		{
			// 정상 처리
			char sCardNum[SIZE_CARDNUM]={0,};
			if(DeviceID == UCBioAPI_DEVICE_NAME_FOH02RF || DeviceID == UCBioAPI_DEVICE_NAME_FOH02RF_W || DeviceID == UCBioAPI_DEVICE_NAME_FOH02CRF)  // RF 카드리더기
			{
				if(serialType == 0) serialType = 3; // RF 기본 지정 ==> 3,5 Decimal
			}
			else // SC 카드리더기
			{
				if(serialType == 0) serialType = 1; // SC 기본 지정 ==> 8자리 HEX String
			}

			if(serialType == 1) // Hex String
			{
				BYTE temp[SIZE_CARDNUM] = {0,};
				if(sc.TotalSerialBytes > 0)
				{
					for(int i = 0; i < sc.TotalSerialBytes; i++)
					{
						temp[i] = buff[sc.SerialByteIndex[i]];
					}
					HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
				}
				else
				{
					HexToStr((BYTE*)sCardNum, (BYTE*)buff, len);
				}
			}
			else if(serialType == 2) // Decimal String
			{
				BYTE temp[SIZE_CARDNUM] = {0,};
				if(sc.TotalSerialBytes > 0)
				{					
					for(int i = 0; i < sc.TotalSerialBytes; i++)
					{
						temp[i] = buff[sc.SerialByteIndex[i]];
					}
					//HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
					DWORD valSerial = HexToVal(&temp[0], sc.TotalSerialBytes);
					sprintf(sCardNum, "%010u", valSerial);
				}
				else
				{
					int		idxStart = 0;
					if(len > 4)
					{
						idxStart = len - 4; // 앞부분 날리고 4자리를 Decimal로 표시함.
						len = 4;
					}
					DWORD valSerial = HexToVal(&buff[idxStart], len);
					sprintf(sCardNum, "%010u", valSerial);
				}
			}
			else if(serialType == 3) // 3,5 Decimal
			{
				WORD decimal = 0;
				decimal = buff[3];
				decimal = decimal << 8 | buff[4];
				sprintf(sCardNum, "%03d%05d", buff[2], decimal);
			}
			m_CardNum = sCardNum;
		}
		else if(err == UCBioAPIERROR_SC_NOT_SUPPORTED_DEVICE || err == UCBioAPIERROR_SC_NOT_SUPPORTED_FIRMWARE)
		{
			// 장비 점검 
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_CARDREADER));
			m_CardNum = "";
		}
		else if(err == UCBioAPIERROR_SC_FUNCTION_FAILED)
		{
			// 시간 초과
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_TIMEOVER_CARDREAD));
			m_CardNum = "";
		}
		else
		{
			// 기타 에러 상황
			BSPErrorMsg(_T("Failed to get Card Serial Number!"), err);
			m_CardNum = "";
		}
	}
	UpdateData(FALSE);	
}

void CAccessTypeTab_CARD::OnBtCardInsert() 
{
	// TODO: Add your control notification handler code here

	UpdateData(TRUE);
	if(m_CardNum.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CARDNUMBER));
		return;
	}
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_CardNum.GetBuffer(0);
	int iItem = m_lcCardNum.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CARDNUMBER));
		return;
	}
	if(m_lcCardNum.GetItemCount() >= MAX_REG_CARD)
	{
		CString str;
		str.Format(theApp.multiLang->GetTextItem(TDF_OVER_MAXCARD), MAX_REG_CARD);
		AfxMessageBox(str);
		return;
	}
	m_lcCardNum.InsertItem(0, m_CardNum);
	
	m_ChangedRFID = TRUE;
	UpdateData(FALSE);	
}

void CAccessTypeTab_CARD::OnBtCardDelete() 
{
	// TODO: Add your control notification handler code here
	
	UpdateData(TRUE);
	if(m_CardNum.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CARDNUMBER));
		return;
	}
	
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_CardNum.GetBuffer(0);
	int iItem = m_lcCardNum.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CARDNUMBER));
		return;
	}
	m_lcCardNum.DeleteItem(iItem);
	m_CardNum = "";
	
	m_ChangedRFID = TRUE;
	
	UpdateData(FALSE);
}

void CAccessTypeTab_CARD::RefreshData(long id)
{
	CString str;
	m_CardNum = "";
	m_lcCardNum.DeleteAllItems();
	m_lcCardNum.DeleteAllItems();
	
	str.Format("where L_UID = %d", id);
	BYTE retVal = theApp.udb.dbFetchRead("iUserCard", 1, str, 
		"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{	
			l_cardnum = m_lcCardNum.InsertItem(0, d_cardnum);
		}
		else if(retVal == RSP_NODATA)
		{
			l_cardnum = 0;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iUserCard] Fail to Refresh Employe");		
	}
	retVal = theApp.udb.dbFetchEnd();		
}

BOOL CAccessTypeTab_CARD::CheckDuplicateCardNumber(CString m_id)
{
	long	uid;
	char	name[SIZE_NAME+1];
	long	len;
	char	wq[1024];
	long	blacklist;
	CString	strCard, strMsg;
	int count = m_lcCardNum.GetItemCount();
	for(int i=0; i<count; i++)
	{
		blacklist = 0;
		
		strCard = m_lcCardNum.GetItemText(i, 0);
		sprintf(wq, "where a.L_ID = b.L_UID and b.C_CardNum = '%s' and b.L_UID <> %d", strCard, atol(m_id));
		BYTE retVal = theApp.udb.dbRecordRead("tUser a, iUserCard b", 3, wq,
			"a.L_ID", COL_LONG, &uid, sizeof uid, &len,
			"a.L_Blacklist", COL_LONG, &blacklist, sizeof blacklist, &len,
			"a.C_Name", COL_VCHAR, name, sizeof name, &len);
		if(retVal == RSP_OK)
		{
			if(sc.blacklist != false && blacklist == 1)
			{
				strMsg.Format(theApp.multiLang->GetTextItem(TDF_BLACKLIST_CARDINFO), Val2Str(uid, sc.uidCipher), name, strCard);
				strMsg = "\n" + strMsg;
				strMsg = theApp.multiLang->GetTextItem(TDS_BLACKLIST_CARD) + strMsg;
			}
			else
			{
				strMsg.Format("[CARD:%s][USER:%s-%s] %s", strCard, Val2Str(uid, sc.uidCipher), name, theApp.multiLang->GetTextItem(TDS_FAIL_CARDDUPLICATE));
			}
			AfxMessageBox(strMsg);
			return false;
		}
		else if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:tUser,iUserCard] Fail to check duplicate card of Employe");
			return false;
		}
		else // NoData
		{
		}
	}
	return true;
}

HBRUSH CAccessTypeTab_CARD::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CAccessTypeTab_CARD::ModifyCardInfo(long id)
{
	BOOL bResult = true;
	CString str;
		
	str.Format("where L_UID = %d", id);
	BYTE retVal = theApp.udb.dbRecordDelete("iUserCard", str);
	if(retVal != RSP_OK) 
	{
		theApp.udb.ErrorMessage("[D:iUserCard] Fail to Modify Employe");
		bResult = false;		
	}
	
	long iCount = m_lcCardNum.GetItemCount();
	for(int i=0; i<iCount; i++)
	{
		l_cardnum = m_lcCardNum.GetItemText(i, 0, d_cardnum, sizeof d_cardnum);
		retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
			"C_CardNum", COL_VCHAR, d_cardnum, l_cardnum,
			"L_UID", COL_LONG, &id, sizeof(LONG));
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[FP:iUserCard] Fail to Modify Employe");
			bResult = false;			
		}
	}

	return bResult;
}

void CAccessTypeTab_CARD::OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
		m_CardNum = m_lcCardNum.GetItemText(iItem, 0);
		UpdateData(FALSE);
	}
	*pResult = 0;
}

void CAccessTypeTab_CARD::Initialize()
{
	m_CardNum = "";
	m_lcCardNum.DeleteAllItems();

	UpdateData(FALSE);
}

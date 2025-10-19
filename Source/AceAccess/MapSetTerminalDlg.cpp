// MapSetTerminalDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapSetTerminalDlg.h"
#include "jpegfile.h"
#include "MapItemTerminalDlg.h"
#include "MapInfoTerminalDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMapSetTerminalDlg dialog
void CMapSetTerminalDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_MAPSETTERMINAL));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_GETIMAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_GETIMAGE));
	GetDlgItem(IDC_ST_METHOD_SET_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_METHOD_SET_TERMINAL));

	((CEdit*)GetDlgItem(IDC_ED_CODE))->SetLimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);

	// Frame 변경

	// 버턴 변경
	m_btnRegist.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnGetImage.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

CMapSetTerminalDlg::CMapSetTerminalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMapSetTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMapSetTerminalDlg)
	m_code = _T("");
	m_name = _T("");
	//}}AFX_DATA_INIT
}


void CMapSetTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMapSetTerminalDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_BT_GETIMAGE, m_btnGetImage);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btnModify);
	DDX_Control(pDX, IDC_BT_REGIST, m_btnRegist);
	DDX_Control(pDX, IDC_ST_MAPDESIGN, m_mapDesign);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMapSetTerminalDlg, CDialog)
	//{{AFX_MSG_MAP(CMapSetTerminalDlg)
	ON_BN_CLICKED(IDC_BT_GETIMAGE, OnBtGetImage)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_MAP_PAINT, OnMapPaint)
	ON_MESSAGE(WM_MAP_RBUTTONUP, OnMapRButtonUP)
	ON_MESSAGE(WM_MAP_LBUTTONDN, OnMapLButtonDN)
	ON_MESSAGE(WM_MAP_LBUTTONUP, OnMapLButtonUP)
	ON_MESSAGE(WM_MAP_MOUSEMOVE, OnMapMouseMove)
	ON_MESSAGE(WM_MAP_LBTNDBLCLK, OnMapLBtnDBLCLK)

END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMapSetTerminalDlg message handlers
BOOL CMapSetTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();	
	
	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 75);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 140);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_FILENAME), LVCFMT_LEFT, 160);

	fSetImage = false;
	fChangeImage = false;
	m_filepath = "";
	pSelectItem = NULL;

	m_mapDesign.GetClientRect(&rcClient);
	rcSpace.left = rcClient.left + MIN_ROUNDPIXEL;
	rcSpace.top = rcClient.top + MIN_ROUNDPIXEL;
	rcSpace.right = rcClient.right - MIN_ROUNDPIXEL;
	rcSpace.bottom = rcClient.bottom - MIN_ROUNDPIXEL;
	m_pMapDC = m_mapDesign.GetDC();

	bmp_access.LoadBitmap(IDB_MAPITEM_ACCESS);
	bmp_access.SetBitmapDimension(40, 30);
	bmp_school.LoadBitmap(IDB_MAPITEM_SCHOOL);
	bmp_school.SetBitmapDimension(40, 30);
	bmp_work.LoadBitmap(IDB_MAPITEM_WORK);
	bmp_work.SetBitmapDimension(40, 30);
	bmp_meal.LoadBitmap(IDB_MAPITEM_MEAL);
	bmp_meal.SetBitmapDimension(40, 30);

	RefreshData();

	curJob = JOB_Ready;
	return TRUE;  // return TRUE unless you set the focus to a control
}

void CMapSetTerminalDlg::RefreshData()
{
	m_lclist.DeleteAllItems();

	char	d_code[SIZE_CODE4+1];		long l_code;
	char	d_name[SIZE_NAME+1];		long l_name;
	char	d_filename[SIZE_NAME+1];	long l_filename;

	CString str;
	str.Format("where C_Code <> '%s' order by c_code", NONE_DEFINED);
	BYTE retVal = theApp.udb.dbFetchRead("tMapImage", 3, str,
		"C_Code", COL_CHAR, &d_code, sizeof d_code, &l_code,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
		"C_FileName", COL_VCHAR, d_filename, sizeof d_filename, &l_filename);

	int	nItem = 0;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lclist.InsertItem(nItem, d_code);
			m_lclist.SetItemText(nItem, 1, d_name);
			m_lclist.SetItemText(nItem, 2, d_filename);
			nItem ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tMapImage] Fail to get Map Image List.!!!");
	}
	theApp.udb.dbFetchEnd();
}

void CMapSetTerminalDlg::OnDestroy() 
{
	bmp_image.RemoveBitmap();

	bmp_access.DeleteObject();
	bmp_school.DeleteObject();
	bmp_work.DeleteObject();
	bmp_meal.DeleteObject();
	
	ReleaseDC(m_pMapDC);
	while(itemList.GetCount())
	{
		MapItemSt* pItem = (MapItemSt*)itemList.GetTail();
		free(pItem);
		itemList.RemoveTail();
	}
	CDialog::OnDestroy();
}

void CMapSetTerminalDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	if (!CheckValidInput(JOB_PROC_INSERT)) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}

	// 데이타 저장 (도면파일 Copy, 도면 이미지 저장, 도면 아이템 저장)
	// 등록시는 도면 변경과 상관없이 데이타 저장함
	CString destFile;
	BYTE* fileData = NULL;	long fileSize = 0;

	COleDateTime dt = COleDateTime::GetCurrentTime();
	m_filename.Format("MAP_%04d%02d%02d%02d%02d%02d.%s", dt.GetYear(), dt.GetMonth(), dt.GetDay(), 
		dt.GetHour(), dt.GetMinute(), dt.GetSecond(), m_filepath.Right(3));
	destFile.Format("%s\\%s", theApp.m_szMapFold, m_filename);
	if(!CopyFile(m_filepath, destFile, FALSE))
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILECOPY));
		return;
	}

	CFile	cf;
	if(!cf.Open(m_filepath, CFile::modeRead))
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEOPEN));
		return;
	}
	fileSize = cf.GetLength();
	fileData = (BYTE*)malloc(fileSize);
	if(fileSize != cf.ReadHuge(fileData, fileSize))
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
		return;
	}
	cf.Close();

	BYTE	retVal;
	// 도면 이미지 저장
	long	longLen = 4;
	retVal = theApp.udb.dbRecordWrite("tMapImage", 5,
			"c_Code", COL_CHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_Name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength(),
			"C_FileName", COL_CHAR, m_filename.GetBuffer(0), m_filename.GetLength(),
			"L_FileSize", COL_LONG, &fileSize, longLen,
			"B_FileData", COL_LVBINARY, fileData, fileSize);
	
	if(fileData) free(fileData);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:iMapItem] Fail to Regist Map Item");
		return;
	}

	// Item 모두 저장
	long	board_cx = rcSpace.right - rcSpace.left;
	long	board_cy = rcSpace.bottom - rcSpace.top;
	char	d_code[SIZE_CODE4+1]; long l_code;
	l_code = sprintf(d_code, "%s", m_code);
	
	long	d_tid, d_type, d_posx, d_posy;
	long	l_tid, l_type, l_posx, l_posy;

	retVal = theApp.udb.dbFetchWrite("iMapTerminal", 5,
			"C_MapCode", COL_CHAR, d_code, 5, &l_code,
			"L_TID", COL_LONG, &d_tid, sizeof(d_tid), &l_tid,
			"L_Type", COL_LONG, &d_type, sizeof(d_type), &l_type,
			"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
			"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);

	MapItemSt	*tItem;
	POSITION	pos = itemList.GetHeadPosition();
	while(pos != NULL)
	{
		tItem = (MapItemSt*)itemList.GetAt(pos);
		
		d_tid = tItem->itemID; l_tid = 4;
		d_type = tItem->itemType; l_type = 4;
		d_posx = tItem->pt.x * 0xffff / board_cx; l_posx = 4;
		d_posy = tItem->pt.y * 0xffff / board_cy; l_posy = 4;

		retVal = theApp.udb.dbFetchPut();
		
		if(retVal != RSP_OK) break;
		itemList.GetNext(pos);
	}
	retVal = theApp.udb.dbFetchEnd();

	m_lclist.InsertItem(0, m_code);
	m_lclist.SetItemText(0, 1, m_name);
	m_lclist.SetItemText(0, 2, m_filename);
	// 화면 초기화
	bmp_image.RemoveBitmap();
	while(itemList.GetCount())
	{
		MapItemSt* pItem = (MapItemSt*)itemList.GetTail();
		free(pItem);
		itemList.RemoveTail();
	}
	pSelectItem = NULL;
	fChangeImage = false;
	m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
	
	m_code = "";
	m_name = "";
	GetDlgItem(IDC_ED_CODE)->SetFocus();
	UpdateData(FALSE);
}

void CMapSetTerminalDlg::OnBtModify() 
{
	UpdateData(TRUE);

	if (!CheckValidInput(JOB_PROC_MODIFY)) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int nItem = m_lclist.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_MODIFY), MB_OKCANCEL) == IDCANCEL) return;
	
	// 데이타 저장 (도면파일 Copy, 도면 이미지 저장, 도면 아이템 저장)
	// 도면 변경시 도면 저장
	CString destFile;
	BYTE* fileData = NULL; long fileSize = 0;
	if(fChangeImage)
	{
		COleDateTime dt = COleDateTime::GetCurrentTime();
		m_filename.Format("MAP_%04d%02d%02d%02d%02d%02d.%s", dt.GetYear(), dt.GetMonth(), dt.GetDay(), 
			dt.GetHour(), dt.GetMinute(), dt.GetSecond(), m_filepath.Right(3));
		destFile.Format("%s\\%s", theApp.m_szMapFold, m_filename);
		if(!CopyFile(m_filepath, destFile, FALSE))
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILECOPY));
			return;
		}

		CFile	cf;
		if(!cf.Open(m_filepath, CFile::modeRead))
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEOPEN));
			return;
		}
		fileSize = cf.GetLength();
		fileData = (BYTE*)malloc(fileSize);
		if(fileSize != cf.ReadHuge(fileData, fileSize))
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
			return;
		}
		cf.Close();
	}

	BYTE	retVal;
	// 도면 이미지 저장
	long	longLen = 4;
	CString	strQ;
	strQ.Format("where c_code = '%s'", m_code);
	if(fChangeImage) // 이미지 변경
	{
		retVal = theApp.udb.dbRecordUpdate("tMapImage", 4, strQ,
				"c_Name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength(),
				"C_FileName", COL_CHAR, m_filename.GetBuffer(0), m_filename.GetLength(),
				"L_FileSize", COL_LONG, &fileSize, longLen,
				"B_FileData", COL_LVBINARY, fileData, fileSize);
	}
	else // 동일한 이미지
	{
		retVal = theApp.udb.dbRecordUpdate("tMapImage", 1, strQ,
				"c_Name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength());
	}
	if(fileData) free(fileData);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:iMapItem] Fail to Regist Map Item");
		return;
	}

	// Item 모두 저장(삭제 ==> 재저장)
	long	board_cx = rcSpace.right - rcSpace.left;
	long	board_cy = rcSpace.bottom - rcSpace.top;
	strQ.Format("where C_MapCode = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("iMapTerminal", strQ);

	char	d_code[SIZE_CODE4+1]; long l_code;
	l_code = sprintf(d_code, "%s", m_code);
	
	long	d_tid, d_type, d_posx, d_posy;
	long	l_tid, l_type, l_posx, l_posy;

	retVal = theApp.udb.dbFetchWrite("iMapTerminal", 5,
			"C_MapCode", COL_CHAR, d_code, 5, &l_code,
			"L_TID", COL_LONG, &d_tid, sizeof(d_tid), &l_tid,
			"L_Type", COL_LONG, &d_type, sizeof(d_type), &l_type,
			"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
			"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);

	MapItemSt	*tItem;
	POSITION	pos = itemList.GetHeadPosition();
	while(pos != NULL)
	{
		tItem = (MapItemSt*)itemList.GetAt(pos);
		
		d_tid = tItem->itemID; l_tid = 4;
		d_type = tItem->itemType; l_type = 4;
		d_posx = tItem->pt.x * 0xffff / board_cx; l_posx = 4;
		d_posy = tItem->pt.y * 0xffff / board_cy; l_posy = 4;

		retVal = theApp.udb.dbFetchPut();
		
		if(retVal != RSP_OK) break;
		itemList.GetNext(pos);
	}
	retVal = theApp.udb.dbFetchEnd();

	m_lclist.SetItemText(nItem, 1, m_name);
	m_lclist.SetItemText(nItem, 2, m_filename);

	fChangeImage = false;
	UpdateData(FALSE);
}

void CMapSetTerminalDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(m_code == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		return;
	}
	if(!IsRightCode(m_code, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int nItem = m_lclist.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;
	

	CString strQ;
	// 도면 정보 삭제
	strQ.Format("where c_code = '%s'", m_code);
	BYTE retVal = theApp.udb.dbRecordDelete("tMapImage", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tMapImage] Fail to Delete Map Image");
		return;
	}
	// 해당 도면 단말기 정보 삭제
	strQ.Format("where c_mapcode = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("iMapTerminal", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iMapTerminal] Fail to Delete Map Item(Terminal)");
		return;
	}
	m_lclist.DeleteItem(nItem);

	// 화면 초기화
	bmp_image.RemoveBitmap();
	while(itemList.GetCount())
	{
		MapItemSt* pItem = (MapItemSt*)itemList.GetTail();
		free(pItem);
		itemList.RemoveTail();
	}
	pSelectItem = NULL;
	fChangeImage = false;
	m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT	
	UpdateData(FALSE);

	Invalidate();
}

void CMapSetTerminalDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	nItem = pNMListView->iItem;
		m_code = m_lclist.GetItemText(nItem, 0);
		m_name = m_lclist.GetItemText(nItem, 1);
		m_filename = m_lclist.GetItemText(nItem, 2);

		// 기존 정보 삭제
		bmp_image.RemoveBitmap();
		while(itemList.GetCount())
		{
			MapItemSt* pItem = (MapItemSt*)itemList.GetTail();
			free(pItem);
			itemList.RemoveTail();
		}
		pSelectItem = NULL;

		// 배경 이미지 처리
		m_filepath.Format("%s\\%s", theApp.m_szMapFold, m_filename);
		m_filepath.MakeLower(); // 소문자로 변환
		if(m_filepath.Right(4) == ".bmp")
		{
			bmp_image.LoadBitmapFromFile(m_filepath);
		}
		if(m_filepath.Right(4) == ".jpg") // JPEG 파일
		{
			UINT	len;
			BITMAPINFO	*bi;
			bi = CreateBitmapFromJpeg(m_filepath, &len);
			bmp_image.ReceiveBitmapData((BYTE*)bi, len);
		}
		
		fSetImage = true;
		fChangeImage = false;

		// Item 가져오기
		long	board_cx = rcSpace.right - rcSpace.left;
		long	board_cy = rcSpace.bottom - rcSpace.top;
		long d_tid;		long l_tid = 4;
		long d_type;	long l_type = 4;
		long d_posx;	long l_posx = 4;
		long d_posy;	long l_posy = 4;

		CString strQ;
		strQ.Format("where C_MapCode = '%s'", m_code);
		BYTE retVal = theApp.udb.dbFetchRead("iMapTerminal", 4, strQ,
			"L_TID", COL_LONG, &d_tid, sizeof(d_tid), &l_tid,
			"L_Type", COL_LONG, &d_type, sizeof(d_type), &l_type,
			"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
			"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);

		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				MapItemSt* pItem = (MapItemSt*)malloc(sizeof MapItemSt);
				pItem->itemID = d_tid;
				pItem->itemClass = MAPITEM_TERMINAL;
				pItem->itemType = d_type;
				pItem->pt.x = d_posx * board_cx / 0xffff;
				pItem->pt.y = d_posy * board_cy / 0xffff;
				pItem->rc.left = pItem->pt.x - (MAPITEM_TERMINAL_CX/2);
				pItem->rc.top = pItem->pt.y - (MAPITEM_TERMINAL_CY/2);
				pItem->rc.right = pItem->rc.left + MAPITEM_TERMINAL_CX;
				pItem->rc.bottom = pItem->rc.top + MAPITEM_TERMINAL_CY;
				// 위치 보정
				int diff;
				if(pItem->rc.left < rcSpace.left) 
				{
					diff = rcSpace.left-pItem->rc.left;
					pItem->rc.left += diff; pItem->rc.right += diff;
				}
				if(pItem->rc.top < rcSpace.top)
				{
					diff = rcSpace.top-pItem->rc.top;
					pItem->rc.top += diff; pItem->rc.bottom += diff;
				}
				if(pItem->rc.right > rcSpace.right)
				{
					diff = pItem->rc.right-rcSpace.right;
					pItem->rc.right -= diff; pItem->rc.left -= diff;
				}
				if(pItem->rc.bottom > rcSpace.bottom)
				{
					diff = pItem->rc.bottom-rcSpace.bottom;
					pItem->rc.bottom -= diff; pItem->rc.top -= diff;
				}
				itemList.AddTail(pItem);
			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[FR:iMapTerminal] Fail to get Map Item Info(Terminal).!!!");
		}
		theApp.udb.dbFetchEnd();

		m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
		UpdateData(FALSE);
	}	
	*pResult = 0;
}

void CMapSetTerminalDlg::OnBtGetImage() 
{
	CFileDialog dlg(TRUE, "*", "*.jpg", OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
					"JPEC Files (*.jpg)|*.jpg|BMP Files (*.bmp)|*.bmp||", this);
	if (dlg.DoModal() == IDOK)
	{
		m_filepath = dlg.GetPathName();
		m_filepath.MakeLower(); // 소문자로 변환
		if(m_filepath.Right(4) == ".bmp")
		{
			fSetImage = true;
			fChangeImage = true;
			bmp_image.LoadBitmapFromFile(m_filepath);
		}
		if(m_filepath.Right(4) == ".jpg") // JPEG 파일
		{
			fSetImage = true;
			fChangeImage = true;
			UINT	len;
			BITMAPINFO	*bi;
			bi = CreateBitmapFromJpeg(m_filepath, &len);
			bmp_image.ReceiveBitmapData((BYTE*)bi, len);
		}
		m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
	}
}

void CMapSetTerminalDlg::OnMapPaint(WPARAM wParam, LPARAM lParam)
{
	// 배경이미지 처리
	bmp_image.DisplayBitmap(m_mapDesign.m_hWnd, rcClient, TRUE);
	// Item 처리
	MapItemSt *tItem;
	POSITION	pos;
	for(pos=itemList.GetHeadPosition(); pos != NULL; )
	{
		tItem = (MapItemSt*)itemList.GetAt(pos);
		DrawItem(m_pMapDC, tItem);
		itemList.GetNext(pos);
	}
	// 선택 마킹
	DrawSelectMark(m_pMapDC, pSelectItem);
}

void CMapSetTerminalDlg::OnMapRButtonUP(WPARAM wParam, LPARAM lParam)
{
	if(fSetImage == false) // 지정 이미지 없음
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SET_MAPIMAGE));
		return;
	}
	POINT pt = MakePoint(lParam);

	CMapItemTerminalDlg	dlg;
	dlg.mapCode = m_code;
	dlg.pItemList = &itemList;
	dlg.DoModal();

	if(dlg.T_ID <= 0) return;
	
	MapItemSt* pItem = (MapItemSt*)malloc(sizeof MapItemSt);
	pItem->itemClass = MAPITEM_TERMINAL;
	pItem->itemID = dlg.T_ID;
	pItem->itemType = dlg.T_Type;
	pItem->pt.x = pt.x;
	pItem->pt.y = pt.y;
	pItem->rc.left = pt.x-(MAPITEM_TERMINAL_CX/2);
	pItem->rc.top = pt.y-(MAPITEM_TERMINAL_CY/2);
	pItem->rc.right = pItem->rc.left + MAPITEM_TERMINAL_CX;
	pItem->rc.bottom = pItem->rc.top + MAPITEM_TERMINAL_CY;
	// 위치 보정
	int diff;
	if(pItem->rc.left < rcSpace.left) 
	{
		diff = rcSpace.left-pItem->rc.left;
		pItem->rc.left += diff; pItem->rc.right += diff;
	}
	if(pItem->rc.top < rcSpace.top)
	{
		diff = rcSpace.top-pItem->rc.top;
		pItem->rc.top += diff; pItem->rc.bottom += diff;
	}
	if(pItem->rc.right > rcSpace.right)
	{
		diff = pItem->rc.right-rcSpace.right;
		pItem->rc.right -= diff; pItem->rc.left -= diff;
	}
	if(pItem->rc.bottom > rcSpace.bottom)
	{
		diff = pItem->rc.bottom-rcSpace.bottom;
		pItem->rc.bottom -= diff; pItem->rc.top -= diff;
	}
	itemList.AddTail(pItem);
	fModify = true;

	if(pSelectItem == NULL) // 이전 선택 ITEM이 없다면
	{
		pSelectItem = pItem;
		DrawItem(m_pMapDC, pSelectItem);
		DrawSelectMark(m_pMapDC, pSelectItem);
	}
	else
	{
		pSelectItem = pItem;
		m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
	}
}

void CMapSetTerminalDlg::DrawItem(CDC* pDC, MapItemSt* pMapItem)
{
	if(pMapItem->itemType == 0) DrawTransBitmap(pDC, bmp_access, pMapItem->rc, RGB(224,0,192));
	if(pMapItem->itemType == 1) DrawTransBitmap(pDC, bmp_school, pMapItem->rc, RGB(224,0,192));
	if(pMapItem->itemType == 2) DrawTransBitmap(pDC, bmp_work, pMapItem->rc, RGB(224,0,192));
	if(pMapItem->itemType == 3) DrawTransBitmap(pDC, bmp_meal, pMapItem->rc, RGB(224,0,192));

	// 단말기 ID 표시
	UINT	fmt = DT_SINGLELINE;
	RECT	rc;
	if(pMapItem->rc.bottom < rcSpace.bottom - 100)
	{
		rc.top = pMapItem->rc.bottom + 2;
		rc.bottom = rc.top + 50;
		fmt |= DT_TOP;
	}
	else
	{
		rc.bottom = pMapItem->rc.top - 2;
		rc.top = rc.bottom - 50;
		fmt |= DT_BOTTOM;
	}
	if(pMapItem->rc.right < rcSpace.right - 100)
	{
		rc.left = pMapItem->rc.left;
		rc.right = rc.left + 100;
		fmt |= DT_LEFT;
	}
	else
	{
		rc.right = pMapItem->rc.right;
		rc.left = rc.right - 100;
		fmt |= DT_RIGHT;
	}
	pDC->SetBkColor(RGB(255, 255, 0));
	pDC->SetTextColor(RGB(0, 0, 255));
	pDC->DrawText(Val2Str(pMapItem->itemID, sc.tidCipher), &rc, fmt);
}

void CMapSetTerminalDlg::OnMapLButtonDN(WPARAM wParam, LPARAM lParam)
{
	POINT pt = MakePoint(lParam);

	MapItemSt* pMapItem = GetMapItemInPoint(itemList, pt);
	if(pMapItem != NULL) // 찍은 Item 있음
	{
		if(pMapItem == pSelectItem)  // 선택된 ITem을 찍었음
		{
			moveFlag = 0;
			ptMouseOld = ptMouseNew = pt;
		}
		else // 다른 Item을 찍었음
		{
			pSelectItem = pMapItem;
			moveFlag = 0;
			ptMouseOld = ptMouseNew = pt;
			m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
		}
		rcAreaOld = pSelectItem->rc;
		curJob = JOB_MoveItem;
		SetCursor(LoadCursor(NULL, IDC_SIZEALL));
	}
	else // 찍은 Item 없음 ==> 선택 Item 해제
	{
		if(pSelectItem != NULL)
		{
			pSelectItem = NULL;
			m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
		}
	}
}

void CMapSetTerminalDlg::OnMapMouseMove(WPARAM wParam, LPARAM lParam)
{
	POINT pt = MakePoint(lParam);
	
	if(curJob == JOB_Ready)
	{
		BYTE posCursor = GetCursorPosOnSelect(pSelectItem, pt);
		if(posCursor == POS_InSide)
		{
			SetCursor(LoadCursor(NULL, IDC_SIZEALL));
		}
		else
			SetCursor(LoadCursor(NULL, IDC_ARROW));
	}
	else if(curJob == JOB_MoveItem)
	{
		if(moveFlag == 0)
		{
			if(abs(pt.x-ptMouseOld.x) > MIN_MOVEDISTANCE || abs(pt.y-ptMouseOld.y) > MIN_MOVEDISTANCE)
			{
				SetCursor(LoadCursor(NULL, IDC_SIZEALL));
				moveFlag = 1;
				ptMouseNew = pt;
				int diffX = ptMouseNew.x - ptMouseOld.x;
				int diffY = ptMouseNew.y - ptMouseOld.y;
				rcAreaNew.left = rcAreaOld.left + diffX;
				rcAreaNew.top = rcAreaOld.top + diffY;
				rcAreaNew.right = rcAreaOld.right + diffX;
				rcAreaNew.bottom = rcAreaOld.bottom + diffY;
				if(rcAreaNew.left < rcSpace.left) diffX += (rcSpace.left - rcAreaNew.left);
				if(rcAreaNew.top < rcSpace.top) diffY += (rcSpace.top - rcAreaNew.top);
				if(rcAreaNew.right > rcSpace.right) diffX -= (rcAreaNew.right - rcSpace.right);
				if(rcAreaNew.bottom > rcSpace.bottom) diffY -= (rcAreaNew.bottom - rcSpace.bottom);
				ptMouseNew.x = ptMouseOld.x + diffX;
				ptMouseNew.y = ptMouseOld.y + diffY;
				DrawFocusSelectItem(m_pMapDC, pSelectItem, diffX, diffY);
			}
		}
		else
		{
			SetCursor(LoadCursor(NULL, IDC_SIZEALL));
			DrawFocusSelectItem(m_pMapDC, pSelectItem, ptMouseNew.x - ptMouseOld.x, ptMouseNew.y - ptMouseOld.y);
			ptMouseNew = pt;
			int diffX = ptMouseNew.x - ptMouseOld.x;
			int diffY = ptMouseNew.y - ptMouseOld.y;
			rcAreaNew.left = rcAreaOld.left + diffX;
			rcAreaNew.top = rcAreaOld.top + diffY;
			rcAreaNew.right = rcAreaOld.right + diffX;
			rcAreaNew.bottom = rcAreaOld.bottom + diffY;
			if(rcAreaNew.left < rcSpace.left) diffX += (rcSpace.left - rcAreaNew.left);
			if(rcAreaNew.top < rcSpace.top) diffY += (rcSpace.top - rcAreaNew.top);
			if(rcAreaNew.right > rcSpace.right) diffX -= (rcAreaNew.right - rcSpace.right);
			if(rcAreaNew.bottom > rcSpace.bottom) diffY -= (rcAreaNew.bottom - rcSpace.bottom);
			ptMouseNew.x = ptMouseOld.x + diffX;
			ptMouseNew.y = ptMouseOld.y + diffY;
			DrawFocusSelectItem(m_pMapDC, pSelectItem, diffX, diffY);
		}
	}
}

void CMapSetTerminalDlg::OnMapLButtonUP(WPARAM wParam, LPARAM lParam)
{
	if(curJob == JOB_MoveItem)
	{
		if(moveFlag == 1)
		{
			DrawFocusSelectItem(m_pMapDC, pSelectItem, ptMouseNew.x - ptMouseOld.x, ptMouseNew.y - ptMouseOld.y);
			MoveSelectItemPositon(pSelectItem,  ptMouseNew.x - ptMouseOld.x, ptMouseNew.y - ptMouseOld.y);
			pSelectItem->pt.x = (pSelectItem->rc.left + pSelectItem->rc.right) / 2;
			pSelectItem->pt.y = (pSelectItem->rc.top + pSelectItem->rc.bottom) / 2;
			fModify = true;
			m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
		}
		curJob = JOB_Ready;
	}
}

void CMapSetTerminalDlg::OnMapLBtnDBLCLK(WPARAM wParam, LPARAM lParam)
{
	POINT pt = MakePoint(lParam);

	MapItemSt* pMapItem = GetMapItemInPoint(itemList, pt);
	if(pMapItem != NULL) // 찍은 Item 있음
	{
		if(pMapItem == pSelectItem)  // 선택된 ITem을 찍었음
		{
			// 정보표시 Dialog 띄움
			CMapInfoTerminalDlg	dlg;
			dlg.m_tid = pMapItem->itemID;
			dlg.DoModal();
		}
	}
}

BOOL CMapSetTerminalDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == VK_DELETE)
	{
		if(m_mapDesign.bFocus == true && pSelectItem != NULL)
		{
			POSITION	pos;
			for(pos=itemList.GetHeadPosition(); pos != NULL; )
			{
				if(pSelectItem == (MapItemSt*)itemList.GetAt(pos)) break;
				itemList.GetNext(pos);
			}
			if(pos != NULL)
			{
				free(pSelectItem); pSelectItem = NULL;
				itemList.RemoveAt(pos);
				fModify = true;
				m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
			}
		}
	}
	return CDialog::PreTranslateMessage(pMsg);
}

HBRUSH CMapSetTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

bool CMapSetTerminalDlg::CheckValidInput(BYTE type)
{
	switch (type)
	{
	case JOB_PROC_INSERT:
	case JOB_PROC_MODIFY:
		if(itemList.GetCount() == 0)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NOSET_TERMINAL));
			return false;
		}
		
		if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		
		break;
	default:
		return false;
	}
	
	return true;
}

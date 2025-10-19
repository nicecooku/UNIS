// MapSetDrawingDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapSetDrawingDlg.h"
#include "jpegfile.h"
#include "MapItemDrawingDlg.h"
#include "MapInfoDrawingDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMapSetDrawingDlg dialog
void CMapSetDrawingDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_MAPSETDRAWING));

	// Text 변경
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_GETIMAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_GETIMAGE));
	GetDlgItem(IDC_ST_METHOD_SET_DRAWING)->SetWindowText(theApp.multiLang->GetTextItem(TDS_METHOD_SET_DRAWING));

	// 버턴 변경
	m_btnSave.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnGetImage.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

CMapSetDrawingDlg::CMapSetDrawingDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMapSetDrawingDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMapSetDrawingDlg)
	//}}AFX_DATA_INIT
}


void CMapSetDrawingDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMapSetDrawingDlg)
	DDX_Control(pDX, IDC_BT_SAVE, m_btnSave);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_BT_GETIMAGE, m_btnGetImage);
	DDX_Control(pDX, IDC_ST_MAPDESIGN, m_mapDesign);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMapSetDrawingDlg, CDialog)
	//{{AFX_MSG_MAP(CMapSetDrawingDlg)
	ON_BN_CLICKED(IDC_BT_GETIMAGE, OnBtGetImage)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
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
// CMapSetDrawingDlg message handlers
BOOL CMapSetDrawingDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();	
	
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

	bmp_drawing.LoadBitmap(IDB_MAPITEM_DRAWING);
	bmp_drawing.SetBitmapDimension(40, 30);

	RefreshData();
	
	curJob = JOB_Ready;
	return TRUE;  // return TRUE unless you set the focus to a control
}

void CMapSetDrawingDlg::RefreshData()
{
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
	char d_name[SIZE_NAME+1];		long l_name;
	char d_filename[SIZE_NAME+1];	long l_filename;
	CString strQ;
	strQ.Format("where C_Code = '%s'", NONE_DEFINED); // 기본 도면 파일
	BYTE retVal = theApp.udb.dbRecordRead("tMapImage", 2, strQ,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
		"C_FileName", COL_VCHAR, d_filename, sizeof d_filename, &l_filename);

	if(retVal == RSP_OK)
	{
		m_filepath.Format("%s\\%s", theApp.m_szMapFold, d_filename);
		m_filepath.MakeLower(); // 소문자로 변환
		if(m_filepath.Right(4) == ".bmp")
		{
			fSetImage = true;
			bmp_image.LoadBitmapFromFile(m_filepath);
		}
		if(m_filepath.Right(4) == ".jpg") // JPEG 파일
		{
			fSetImage = true;
			UINT	len;
			BITMAPINFO	*bi;
			bi = CreateBitmapFromJpeg(m_filepath, &len);
			bmp_image.ReceiveBitmapData((BYTE*)bi, len);
		}
	}
	
	fChangeImage = false;

	// Item 가져오기
	long	board_cx = rcSpace.right - rcSpace.left;
	long	board_cy = rcSpace.bottom - rcSpace.top;
	char d_code[SIZE_CODE4+1];	long l_code;
	long d_posx;	long l_posx = 4;
	long d_posy;	long l_posy = 4;
	retVal = theApp.udb.dbFetchRead("iMapDrawing", 3, "",
		"C_MapCode", COL_CHAR, d_code, sizeof(d_code), &l_code,
		"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
		"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			MapItemSt* pItem = (MapItemSt*)malloc(sizeof MapItemSt);
			pItem->itemClass = MAPITEM_DRAWING;
			strcpy(pItem->itemCode, d_code);
			pItem->pt.x = d_posx * board_cx / 0xffff;
			pItem->pt.y = d_posy * board_cy / 0xffff;
			pItem->rc.left = pItem->pt.x - (MAPITEM_DRAWING_CX/2);
			pItem->rc.top = pItem->pt.y - (MAPITEM_DRAWING_CY/2);
			pItem->rc.right = pItem->rc.left + MAPITEM_DRAWING_CX;
			pItem->rc.bottom = pItem->rc.top + MAPITEM_DRAWING_CY;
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
		theApp.udb.ErrorMessage("[FR:iMapDrawing] Fail to get Map Item Info(Drawing).!!!");
	}
	theApp.udb.dbFetchEnd();

	UpdateData(FALSE);
	m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
}

void CMapSetDrawingDlg::OnDestroy() 
{
	bmp_image.RemoveBitmap();

	bmp_drawing.DeleteObject();
	
	ReleaseDC(m_pMapDC);
	while(itemList.GetCount())
	{
		MapItemSt* pItem = (MapItemSt*)itemList.GetTail();
		free(pItem);
		itemList.RemoveTail();
	}
	CDialog::OnDestroy();
}

void CMapSetDrawingDlg::OnBtSave() 
{
	UpdateData(TRUE);

	// 데이타 저장 (도면파일 Copy, 도면 이미지 저장, 도면 아이템 저장)
	// 도면 변경시 도면 저장
	BYTE	retVal;
	CString	strQ;
	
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
		
		// 도면 이미지 저장(삭제 ==> 재저장)
		strQ.Format("where C_Code = '%s'", NONE_DEFINED);
		retVal = theApp.udb.dbRecordDelete("tMapImage", strQ);

		char d_code[SIZE_CODE4+1];
		long l_code = sprintf(d_code, NONE_DEFINED); // 전체도면
		char d_name[SIZE_NAME+1];
		long l_name = sprintf(d_name, "Whole Image");

		long	longLen = 4;
		retVal = theApp.udb.dbRecordWrite("tMapImage", 5,
				"C_Code", COL_CHAR, d_code, l_code,
				"C_Name", COL_VCHAR, d_name, l_name,
				"C_FileName", COL_CHAR, m_filename.GetBuffer(0), m_filename.GetLength(),
				"L_FileSize", COL_LONG, &fileSize, longLen,
				"B_FileData", COL_LVBINARY, fileData, fileSize);
		if(fileData) free(fileData);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tMapImage] Fail to Save Map Image");
			return;
		}
	}

	// Item 모두 저장(모두 삭제 ==> 재저장)
	retVal = theApp.udb.dbRecordDelete("iMapDrawing", "");

	long	board_cx = rcSpace.right - rcSpace.left;
	long	board_cy = rcSpace.bottom - rcSpace.top;
	char	d_code[SIZE_CODE4+1]; long l_code;
	l_code = sprintf(d_code, NONE_DEFINED);
	
	long	d_posx, d_posy;
	long	l_posx, l_posy;

	retVal = theApp.udb.dbFetchWrite("iMapDrawing", 3,
			"C_MapCode", COL_CHAR, d_code, 5, &l_code,
			"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
			"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);

	MapItemSt	*tItem;
	POSITION	pos = itemList.GetHeadPosition();
	while(pos != NULL)
	{
		tItem = (MapItemSt*)itemList.GetAt(pos);
		l_code = sprintf(d_code, "%s", tItem->itemCode);
		d_posx = tItem->pt.x * 0xffff / board_cx; l_posx = 4;
		d_posy = tItem->pt.y * 0xffff / board_cy; l_posy = 4;

		retVal = theApp.udb.dbFetchPut();
		
		if(retVal != RSP_OK) break;
		itemList.GetNext(pos);
	}
	retVal = theApp.udb.dbFetchEnd();

	pSelectItem = NULL; // 선택 도면 해제
	fChangeImage = false;
	m_mapDesign.InvalidateRect(NULL, TRUE); // Create WM_PAINT
	UpdateData(FALSE);

	Invalidate();
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
}

void CMapSetDrawingDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;

	CString strQ;
	// 도면 정보 삭제
	strQ.Format("where c_code = '%s'", NONE_DEFINED);
	BYTE retVal = theApp.udb.dbRecordDelete("tMapImage", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tMapImage] Fail to Delete Map Image");
		return;
	}
	
	// 해당 도면 정보 삭제(전체 테이블 삭제)
	retVal = theApp.udb.dbRecordDelete("iMapDrawing", "");
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iMapDrawing] Fail to Delete Map Item(Drawing)");
		return;
	}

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
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
}

void CMapSetDrawingDlg::OnBtGetImage() 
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

void CMapSetDrawingDlg::OnMapPaint(WPARAM wParam, LPARAM lParam)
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

void CMapSetDrawingDlg::OnMapRButtonUP(WPARAM wParam, LPARAM lParam)
{
	if(fSetImage == false) // 지정 이미지 없음
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SET_MAPIMAGE));
		return;
	}
	POINT pt = MakePoint(lParam);

	CMapItemDrawingDlg dlg;
	dlg.pItemList = &itemList;
	dlg.DoModal();

	if(strlen(dlg.m_code) == 0) return; // 선택없음
	
	MapItemSt* pItem = (MapItemSt*)malloc(sizeof MapItemSt);
	pItem->itemClass = MAPITEM_DRAWING;
	strcpy(pItem->itemCode, dlg.m_code);
	pItem->pt.x = pt.x;
	pItem->pt.y = pt.y;
	pItem->rc.left = pt.x-(MAPITEM_DRAWING_CX/2);
	pItem->rc.top = pt.y-(MAPITEM_DRAWING_CY/2);
	pItem->rc.right = pItem->rc.left + MAPITEM_DRAWING_CX;
	pItem->rc.bottom = pItem->rc.top + MAPITEM_DRAWING_CY;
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

void CMapSetDrawingDlg::DrawItem(CDC* pDC, MapItemSt* pMapItem)
{
	DrawTransBitmap(pDC, bmp_drawing, pMapItem->rc, RGB(224,0,192));

	// 도면 코드 표시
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
	pDC->DrawText(pMapItem->itemCode, &rc, fmt);
}

void CMapSetDrawingDlg::OnMapLButtonDN(WPARAM wParam, LPARAM lParam)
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

void CMapSetDrawingDlg::OnMapMouseMove(WPARAM wParam, LPARAM lParam)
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

void CMapSetDrawingDlg::OnMapLButtonUP(WPARAM wParam, LPARAM lParam)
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

void CMapSetDrawingDlg::OnMapLBtnDBLCLK(WPARAM wParam, LPARAM lParam)
{
	POINT pt = MakePoint(lParam);

	MapItemSt* pMapItem = GetMapItemInPoint(itemList, pt);
	if(pMapItem != NULL) // 찍은 Item 있음
	{
		if(pMapItem == pSelectItem)  // 선택된 ITem을 찍었음
		{
			// 정보표시 Dialog 띄움
			CMapInfoDrawingDlg	dlg;
			strcpy(dlg.itemCode, pMapItem->itemCode);
			dlg.DoModal();
		}
	}
}

BOOL CMapSetDrawingDlg::PreTranslateMessage(MSG* pMsg) 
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


HBRUSH CMapSetDrawingDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

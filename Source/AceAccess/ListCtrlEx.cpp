// ListCtrlEx.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ListCtrlEx.h"

#include "ViewMonitor.h"

#include "LogAccessDlg.h"

#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CListCtrlEx

CListCtrlEx::CListCtrlEx()
{
	nSortedCol = -1; 
    bSortAscending = TRUE; 

	m_colRow1 = WHITE;
	m_colRow2 = LISTLINE;	
}

CListCtrlEx::~CListCtrlEx()
{

}


BEGIN_MESSAGE_MAP(CListCtrlEx, CListCtrl)
	//{{AFX_MSG_MAP(CListCtrlEx)
	ON_NOTIFY(HDN_ITEMCLICKA, 0, OnHeaderClicked)
	ON_WM_ERASEBKGND()
	ON_WM_VSCROLL()
	ON_NOTIFY(HDN_ITEMCLICKW, 0, OnHeaderClicked)
	ON_NOTIFY_REFLECT(NM_CUSTOMDRAW, OnCustomDraw)
	//}}AFX_MSG_MAP

END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CListCtrlEx message handlers

void CListCtrlEx::SetRowHeight(long height) 
{
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1, height, ILC_COLORDDB, 1, 0); 
	SetImageList(&m_image,LVSIL_SMALL);
}

void CListCtrlEx::OnHeaderClicked(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NMHEADER *phdn = (NMHEADER *) pNMHDR;
	if( phdn->iButton == 0 )
	{
		int lenMark = strlen(theApp.multiLang->GetTextItem(TDS_MARK_ASCEND));
		// User clicked on header using left mouse button
		LVCOLUMN lvc;
		char szText[64];
		lvc.mask = LVCF_TEXT | LVCF_SUBITEM;
		lvc.iSubItem = phdn->iItem;
		lvc.pszText = szText;
		lvc.cchTextMax = sizeof szText;
		if( phdn->iItem == nSortedCol )
		{
            bSortAscending = !bSortAscending;
			GetColumn(phdn->iItem, &lvc);
			if(bSortAscending)
				memcpy(&lvc.pszText[strlen(lvc.pszText)-lenMark], theApp.multiLang->GetTextItem(TDS_MARK_ASCEND), lenMark);
			else
				memcpy(&lvc.pszText[strlen(lvc.pszText)-lenMark], theApp.multiLang->GetTextItem(TDS_MARK_DESCEND), lenMark);
			SetColumn(phdn->iItem, &lvc);
		}
        else
		{
			bSortAscending = TRUE;
			GetColumn(phdn->iItem, &lvc);
			strcat(lvc.pszText, theApp.multiLang->GetTextItem(TDS_MARK_ASCEND));
			SetColumn(phdn->iItem, &lvc);
			if(nSortedCol >= 0) //이전 sort column 헤더 원상태로
			{
				//이전 sort column 헤더 원상태로
				lvc.iSubItem = nSortedCol;
				GetColumn(nSortedCol, &lvc);
				memset(&lvc.pszText[strlen(lvc.pszText)-lenMark], 0x00, lenMark);
				SetColumn(nSortedCol, &lvc);
			}
			::PostMessage(GetParent()->m_hWnd, UM_LIST_HEADER, phdn->iItem, 0);
		}
        nSortedCol = phdn->iItem;
		SortTextItems( nSortedCol, bSortAscending );
    }
	*pResult = 0;
}

BOOL CListCtrlEx::SortTextItems( int nCol, BOOL bAscending, int low, int high)
{
	if( nCol >= ((CHeaderCtrl*)GetDlgItem(0))->GetItemCount() )
		return FALSE;

	if( high == -1 ) high = GetItemCount() - 1;

	int lo = low;
	int hi = high;
	CString midItem;

	if( hi <= lo ) return FALSE;

	midItem = GetItemText( (lo+hi)/2, nCol );

	// loop through the list until indices cross
	while( lo <= hi )
	{
		// rowText will hold all column text for one row
		CStringArray rowText;

		// find the first element that is greater than or equal to 
		// the partition element starting from the left Index.
		if( bAscending )
			while( ( lo < high ) && ( GetItemText(lo, nCol) < midItem ) )
				++lo;
		else
			while( ( lo < high ) && ( GetItemText(lo, nCol) > midItem ) )
				++lo;

		// find an element that is smaller than or equal to 
		// the partition element starting from the right Index.
		if( bAscending )
			while( ( hi > low ) && ( GetItemText(hi, nCol) > midItem ) )
				--hi;
		else
			while( ( hi > low ) && ( GetItemText(hi, nCol) < midItem ) )
				--hi;

		// if the indexes have not crossed, swap
		// and if the items are not equal
		if( lo <= hi )
		{
			// swap only if the items are not equal
			if( GetItemText(lo, nCol) != GetItemText(hi, nCol))
			{
				// swap the rows
				LV_ITEM lvitemlo, lvitemhi;
				int nColCount = 
					((CHeaderCtrl*)GetDlgItem(0))->GetItemCount();
				rowText.SetSize( nColCount );
				int i;
				for( i=0; i<nColCount; i++)
				{
					rowText[i] = GetItemText(lo, i);
				}
				lvitemlo.mask = LVIF_IMAGE | LVIF_PARAM | LVIF_STATE;
				lvitemlo.iItem = lo;
				lvitemlo.iSubItem = 0;
				lvitemlo.stateMask = LVIS_CUT | LVIS_DROPHILITED | 
						LVIS_FOCUSED |  LVIS_SELECTED | 
						LVIS_OVERLAYMASK | LVIS_STATEIMAGEMASK;

				lvitemhi = lvitemlo;
				lvitemhi.iItem = hi;

				GetItem( &lvitemlo );
				GetItem( &lvitemhi );

				for( i=0; i<nColCount; i++)
					SetItemText(lo, i, GetItemText(hi, i));

				lvitemhi.iItem = lo;
				SetItem( &lvitemhi );

				for( i=0; i<nColCount; i++)
					SetItemText(hi, i, rowText[i]);

				lvitemlo.iItem = hi;
				SetItem( &lvitemlo );
			}

			++lo;
			--hi;
		}
	}

	// If the right index has not reached the left side of array
	// must now sort the left partition.
	if( low < hi )
		SortTextItems( nCol, bAscending , low, hi);

	// If the left index has not reached the right side of array
	// must now sort the right partition.
	if( lo < high )
		SortTextItems( nCol, bAscending , lo, high );

	return TRUE;
}
  
void CListCtrlEx::InsertItemtoList(CString id, CString name)
{
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = id.GetBuffer(0);
	if(FindItem(&lvfi) < 0) // Not Exist
	{
		for(int i = 0; i < GetItemCount(); i++)
		{
			if(id < GetItemText(i, 0))
			{
				InsertItem(i, id);
				SetItemText(i, 1, name);
				SetItemState(i, LVIS_SELECTED, LVIS_SELECTED);
				return;
			}
		}
		InsertItem(i, id);
		SetItemText(i, 1, name);
		SetItemState(i, LVIS_SELECTED, LVIS_SELECTED);
	}
}

BOOL CListCtrlEx::RemoveItem(CString sItem)
{
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = sItem.GetBuffer(0);
	return DeleteItem(FindItem(&lvfi));
}

BOOL CListCtrlEx::UpdateItem(CString id, CString name)
{
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = id.GetBuffer(0);
	return SetItemText(FindItem(&lvfi), 1, name);
}

bool CListCtrlEx::MoveAllItemToAbleList(CListCtrl* ableList)
{
	int		aItem;
	char	buff[128];
	int		buffLen;

	aItem = ableList->GetItemCount();
	while((buffLen = GetItemText(0, 0, buff, sizeof(buff))) > 0)
	{
		ableList->InsertItem(aItem, buff);
		buffLen = GetItemText(0, 1, buff, sizeof(buff));
		ableList->SetItemText(aItem, 1, buff);
		aItem++;
		DeleteItem(0);
	}
	return(TRUE);
}

bool CListCtrlEx::SetItemFromAbleList(CListCtrl* ableList, BYTE *data, int iSize, int idEditSize)
{
	int		idx = 0;
	char	tFormat[30];
	int		sItem, aItem;
	char	buff[128];

	sprintf(tFormat, "%%0%dd", idEditSize);
	LVFINDINFO lvfi;
	lvfi.flags = LVFI_STRING;
	memcpy(&sItem, &data[idx], 4);
	idx += 4;
	for(int i = 0; i < sItem; i++)
	{
		int	id = 0;

		memcpy(&id, &data[idx], iSize);
		idx += iSize;
		sprintf(buff, tFormat, id);
		lvfi.psz = buff;
		if((aItem = ableList->FindItem(&lvfi)) >= 0)
		{
			InsertItem(0, buff);
			SetItemText(0,1,ableList->GetItemText(aItem,1));
			ableList->DeleteItem(aItem);
		}
	}
	return TRUE;
}

bool CListCtrlEx::PrintList(HDC hdc, int tx, int ty, int x, int colStart, int colEnd, int lineNum, int nItem)
{
	int mx = int(tx/20);
	int my = int(ty/12);
	int lgab = int((ty-2*my)/lineNum);
	LV_COLUMN lvc;
	CString temp;
	int colx[51];
	int fmt[51];
	char strCol[256];
	CRect rect;
	int nline = 0;
	CPen   pen(PS_SOLID, 3, RGB(0,0,0));
	CPen   spen(PS_DOT, 1, RGB(0,0,0));
	CPen*  oldpen;

	TEXTMETRIC tm;
	lvc.mask = LVCF_TEXT | LVCF_FMT;
	lvc.pszText = strCol;
	lvc.cchTextMax = 255;
	GetTextMetrics(hdc, &tm);
	int wi = (int)(tm.tmAveCharWidth*1);
	int hi = (int)(tm.tmHeight*1);
	oldpen = (CPen*)SelectObject(hdc, &pen);
	
	if(colStart < 0) colStart = 0;
	if(colEnd < 0 || colEnd > 49) colEnd = 49;

	int colCount = colEnd - colStart + 1;
	//세로선 위치
	colx[0] = 0;
	for(int i = 1; i < colCount+1; i++)
	{
		 colx[i] = colx[i-1] + GetColumnWidth(colStart + i - 1);
	}
	colx[0] = mx;
	for(i = 1; i < colCount; i++)
	{
		 colx[i] = mx + colx[i] * (tx-mx*2) / colx[colCount];
	}
	colx[colCount] = tx-mx;

	// Column Header 정보 추력
	MoveToEx(hdc, colx[0], my+(nline+1)*lgab, NULL); // 상단 가로줄
	LineTo(hdc, colx[colCount], my+(nline+1)*lgab);
	SelectObject(hdc, &spen);

	int mgLeft, mgRight; // Margin

	for(i = 0; i < colCount; i++)
	{
		GetColumn(colStart+i, &lvc);
		switch (lvc.fmt & 0x00000003)	// i번째 column의 fmt가 i번째 bit에 저장되어 있음
		{
		case 0:
			fmt[i] = DT_LEFT | DT_SINGLELINE | DT_VCENTER;
			mgLeft = 30;
			mgRight = 20;
			break;
		case 1:
			fmt[i] = DT_RIGHT | DT_SINGLELINE | DT_VCENTER;
			mgLeft = 20;
			mgRight = 30;
			break;
		default:
			fmt[i] = DT_CENTER | DT_SINGLELINE | DT_VCENTER;
			mgLeft = 20;
			mgRight = 20;
			break;
		}
		rect.SetRect(colx[i]+mgLeft, my+(nline+1)*lgab,colx[i+1]-mgRight,my+(nline+2)*lgab);
		if(rect.Width() > 0) DrawText(hdc, lvc.pszText, strlen(lvc.pszText), &rect, fmt[i]); // 헤드부 출력
		MoveToEx(hdc, colx[i], my+(nline+1)*lgab, NULL);
		LineTo(hdc, colx[i], my+(nline+2)*lgab);
	}
	MoveToEx(hdc, colx[0], my+(nline+2)*lgab, NULL); // 하단 가로줄
	LineTo(hdc, colx[colCount], my+(nline+2)*lgab);

	// List Item 출력
	int txtAlign;
	long nItemCount = GetItemCount();
	nline = 1;
	for(int nIndex = nItem; nIndex < nItemCount; nIndex ++)
	{
		if(nline > lineNum) break; // Page 작업 완료
		// Cloumn 정보 출력
		for(int i = 0; i < colCount; i++)
		{
			txtAlign = fmt[i] & 0x00000003;
			if(txtAlign == DT_LEFT)
			{
				mgLeft = 30;
				mgRight = 20;
			}
			else if(txtAlign == DT_RIGHT)
			{
				mgLeft = 20;
				mgRight = 30;
			}
			else
			{
				mgLeft = 20;
				mgRight = 20;
			}
			temp = GetItemText(nIndex, colStart+i);
			rect.SetRect(colx[i]+mgLeft, my+(nline+1)*lgab,colx[i+1]-mgRight,my+(nline+2)*lgab);
			if(rect.Width() > 0) DrawText(hdc, temp, temp.GetLength(), &rect, fmt[i]);
			MoveToEx(hdc, colx[i], my+(nline+1)*lgab, NULL); // 좌측 세로줄
			LineTo(hdc, colx[i], my+(nline+2)*lgab);
		}
		MoveToEx(hdc, colx[0], my+(nline+2)*lgab, NULL); // 하단 가로줄
		LineTo(hdc, colx[colCount], my+(nline+2)*lgab);
		nline++;
	}
	MoveToEx(hdc, colx[i], my+lgab, NULL); // 우측 세로줄(전체 마감)
	LineTo(hdc, colx[i], my+(nline+1)*lgab);
	
	SelectObject(hdc, oldpen);
	pen.DeleteObject();
	spen.DeleteObject();
	return true;
}

bool CListCtrlEx::PrintList(HDC hdc, int tx, int ty, int x, int colCount, int lineNum, int nItem)
{
	int mx = int(tx/20);
	int my = int(ty/12);
	int lgab = int((ty-2*my)/lineNum);
	LV_COLUMN lvc;
	CString temp;
	int colx[50];
	int fmt[50];
	char strCol[129];
	CRect rect;
	int nline = 0;
	CPen   pen(PS_SOLID, 3, RGB(0,0,0));
	CPen   spen(PS_DOT, 1, RGB(0,0,0));
	CPen*  oldpen;

	TEXTMETRIC tm;
	lvc.mask = LVCF_TEXT | LVCF_FMT;
	lvc.pszText = strCol;
	lvc.cchTextMax = 128;
	GetTextMetrics(hdc, &tm);
	int wi = (int)(tm.tmAveCharWidth*1);
	int hi = (int)(tm.tmHeight*1);
	oldpen = (CPen*)SelectObject(hdc, &pen);

	//세로선 위치
	colx[0] = 0;
	for(int i = 1; i < colCount+1; i++)
	{
		 colx[i] = colx[i-1] + GetColumnWidth(i-1);
		 if(i == 1) colx[i] += 10;
	}
	colx[0] = mx;
	for(i = 1; i < colCount; i++)
	{
		 colx[i] = mx + colx[i] * (tx-mx*2) / colx[colCount];
	}
	colx[colCount] = tx-mx;

	// Column Header 정보 추력
	MoveToEx(hdc, colx[0], my+(nline+1)*lgab, NULL);
	LineTo(hdc, colx[colCount], my+(nline+1)*lgab);
	MoveToEx(hdc, colx[0], my+(nline+2)*lgab, NULL);
	LineTo(hdc, colx[colCount], my+(nline+2)*lgab);
	SelectObject(hdc, &spen);
	for(i = 0; i < colCount; i++)
	{
		GetColumn(i, &lvc);
		switch (lvc.fmt & 0x00000003)	// i번째 column의 fmt가 i번째 bit에 저장되어 있음
		{
		case 0:
			fmt[i] = DT_LEFT | DT_SINGLELINE | DT_VCENTER;
			break;
		case 1:
			fmt[i] = DT_RIGHT | DT_SINGLELINE | DT_VCENTER;
			break;
		case 2:
			fmt[i] = DT_CENTER | DT_SINGLELINE | DT_VCENTER;
			break;
		default:
			fmt[i] = DT_LEFT | DT_SINGLELINE | DT_VCENTER;
			break;
		}
		rect.SetRect(colx[i]+10, my+(nline+1)*lgab,colx[i+1]-10,my+(nline+2)*lgab);
		DrawText(hdc, lvc.pszText, strlen(lvc.pszText), &rect, fmt[i]);
		MoveToEx(hdc, colx[i], my+(nline+1)*lgab, NULL);
		LineTo(hdc, colx[i], my+(nline+2)*lgab);
	}
	// List Item 출력
	nline = 1;
	for(int nIndex = nItem ; nIndex < GetItemCount() ; nIndex ++)
	{
		if(nline > lineNum) break; // 1 Page 작업 완료
		// Cloumn 정보 출력
		for(int i = 0; i < colCount; i++)
		{
			temp = GetItemText(nIndex, i);
			rect.SetRect(colx[i]+10, my+(nline+1)*lgab,colx[i+1]-10,my+(nline+2)*lgab);
			DrawText(hdc, temp, temp.GetLength(), &rect, fmt[i]);
			MoveToEx(hdc, colx[0], my+(nline+2)*lgab, NULL);
			LineTo(hdc, colx[i+1], my+(nline+2)*lgab);
			MoveToEx(hdc, colx[i], my+(nline+1)*lgab, NULL);
			LineTo(hdc, colx[i], my+(nline+2)*lgab);
		}
		nline++;
	}
	MoveToEx(hdc, colx[i], my+lgab, NULL);
	LineTo(hdc, colx[i], my+(nline+1)*lgab);
	
	SelectObject(hdc, oldpen);
	pen.DeleteObject();
	spen.DeleteObject();
	return true;
}

int CListCtrlEx::GetNextCheckedIndex(int startItem)
{
	int count = GetItemCount();

	for(int i=startItem;i<count; i++)
	{
		if(GetCheck(i)) 
		{
			SetItemState(i, LVIS_SELECTED, LVIS_SELECTED);
			EnsureVisible(i, FALSE);
			return(i);
		}
	}
	return(-1);
}

void CListCtrlEx::SetCheckWithConnection()
{
	char	id[10];
	
	// Check Initial
	int count = GetItemCount();
	for(int i=0;i<count;i++)
	{
		GetItemText(i, 0, id, sizeof(id));
		if(((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->IsGateConnection(id))
			SetCheck(i, TRUE);
		else
			SetCheck(i, FALSE);
	}
	return;
}

BOOL CListCtrlEx::OnEraseBkgnd(CDC* PaintDC) 
{
	CRect rect;
	CListCtrlEx::GetClientRect(rect);

	POINT mypoint;  
	CDC *pDC = GetDC(); // non-clipped DC

    CBrush brush0(m_colRow1);
	CBrush brush1(m_colRow2);

	//int chunk_height=GetCountPerPage();
	PaintDC->FillRect(&rect,&brush1);
	
	int index = GetTopIndex();
	int last_visible_index = index + GetCountPerPage() + 1;

	for (index;index<=last_visible_index;index++)
	{
		GetItemPosition(index,&mypoint);
		rect.top=mypoint.y ;
		GetItemPosition(index+1,&mypoint);
		rect.bottom =mypoint.y;
		PaintDC->FillRect(&rect,index %2 ? &brush1 : &brush0);
	}

	brush0.DeleteObject();
	brush1.DeleteObject();
	ReleaseDC(pDC);

	return FALSE;

}

int CListCtrlEx::FindItemWithColumnID(long nCol, CString strText, long flags)
{
	CString str;
	for(int i = 0; i < GetItemCount(); i ++)
	{
		if(flags == LVFI_STRING)
		{
			if(strcmp(strText, GetItemText(i, nCol)) == 0)
				return i;
		}
		else if(flags == LVFI_PARTIAL)
		{
			str = GetItemText(i, nCol);
			int ret = str.Find(strText, 0);
			if(ret != LB_ERR) return i;
		}
		//hwang: 20151116 : 모니터링 단말기 목록에서 단말기 명칭이 단말기ID + 명칭을 같이 표시하므로 이부분을 별도 처리해야 함.
	                        //이유는 단말기 ID와 명칭을 같게 하였을시 단말기 연결시 ID가 삭제되는 문제가 생김
		else if(flags == LVFI_WRAP)
		{
			str = GetItemText(i, nCol);
			int ret = str.Find(strText, 0);
			if(ret == 0)
				return i;
		}
		//~hwang
	}

	return -1;	
}

int CListCtrlEx::FindItemWithColumnID(long nCol, long length, CString strText)
{
	for(int i = 0; i < GetItemCount(); i ++)
	{
		if(strncmp(strText, GetItemText(i, nCol), length) == 0)
			return i;
	}

	return -1;	
}
void CListCtrlEx::OnVScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar) 
{
	// TODO: Add your message handler code here and/or call default
	
	CListCtrl::OnVScroll(nSBCode, nPos, pScrollBar);
	Invalidate(TRUE);
}

void CListCtrlEx::OnCustomDraw(NMHDR* pNMHDR, LRESULT* pResult)
{
    *pResult = 0;
    
    LPNMLVCUSTOMDRAW  lplvcd = (LPNMLVCUSTOMDRAW)pNMHDR;
    int iRow = lplvcd->nmcd.dwItemSpec;
    
    switch(lplvcd->nmcd.dwDrawStage)
    {
    case CDDS_PREPAINT :
        {
            *pResult = CDRF_NOTIFYITEMDRAW;
            return;
        }
        
        // Modify item text and or background
    case CDDS_ITEMPREPAINT:
        {
            if(m_szListName == "IndexUser")
            {   
               if(GetItemText(iRow, 2) == "0") 
				      lplvcd->clrText = RGB(128,0,255);	
			      else 
				      lplvcd->clrText = RGB(0,0,0); 
            }
            else if(m_szListName == "SearchView") 
            {
               if(GetItemText(iRow, 8) == "X")
				      lplvcd->clrText = RGB(255,0,0);	
			      else 
				      lplvcd->clrText = RGB(0,0,0);
            }
            else if(m_szListName == "MonitorView") 
            {
               if(GetItemText(iRow, 7) == "X") 
				      lplvcd->clrText = RGB(255,0,0);	
			      else 
				      lplvcd->clrText = RGB(0,0,0);
            }
            else if(m_szListName == "Monitor Result") 
            {
               if(atol(GetItemText(iRow, MNT_OVERCOUNT)) > 1) 

				      lplvcd->clrText = RGB(255,0,0);	
			      else 
				      lplvcd->clrText = RGB(0,0,0);
            }
            else if(m_szListName == "Log Search") 
            {
               if(atol(GetItemText(iRow, ACL_OVERCOUNT)) > 1) 

				      lplvcd->clrText = RGB(255,0,0);	
			      else 
				      lplvcd->clrText = RGB(0,0,0);
            }
			/*
			else if(m_szListName == "Access Area")
			{
				CString col1 = GetItemText(iRow, 1);
				CString col3 = GetItemText(iRow, 3); // Access Area Colume에서 값을 얻어온다.
				if(col1 != col3.Left(SIZE_CODE4) && col3.Left(SIZE_CODE4) != NONE_DEFINED) 
					lplvcd->clrText = RGB(200,200,200);	
				else
					lplvcd->clrText = RGB(0,0,0);

			}
			*/
            // If you want the sub items the same as the item,
            // set *pResult to CDRF_NEWFONT
            *pResult = CDRF_NOTIFYSUBITEMDRAW;
            return;
        }
        
        // Modify sub item text and/or background
    case CDDS_SUBITEM | CDDS_PREPAINT | CDDS_ITEM:
        {
            if(iRow % 2)
            {
                lplvcd->clrTextBk = m_colRow2;
            }
            else
            {
                lplvcd->clrTextBk = m_colRow1;
            }            			
        }
    default:
        {
            *pResult = CDRF_DODEFAULT;
            return;
        }
    }
}

int CListCtrlEx::GetFirstSelectedItem(bool fDirection)
{
	int nSelected = -1;
	if(fDirection) // 순방향
	{
		nSelected = GetNextItem(-1, LVNI_SELECTED);
	}
	else // 역방향
	{
		UINT itemState;
		for(int i=GetItemCount()-1; i >= 0; i--)
		{
			itemState = GetItemState(i, LVIS_SELECTED);
			if(itemState == LVIS_SELECTED)
			{
				nSelected = i;
				break;
			}
		}
	}
	return nSelected;
}


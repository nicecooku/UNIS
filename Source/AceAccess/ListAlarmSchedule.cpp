// ListTerminalAlarm.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ListAlarmSchedule.h"
#include "GlobalFunc.h"
#include "DBFunc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CListlAlarmSchedule

CListlAlarmSchedule::CListlAlarmSchedule()
{
	p_cbContents = NULL;
	p_cbworkcode = NULL;
	p_edworkcode = NULL;
	oldcbItem = oldcbCol = -1;
	oldedItem = oldedCol = -1;
	nEditLimitText = 0;
	strDefault = _T("");
}

CListlAlarmSchedule::~CListlAlarmSchedule()
{
	if(p_cbworkcode)
	{
		p_cbworkcode->DestroyWindow();
		delete p_cbworkcode;
		p_cbworkcode = NULL;
	}

	if(p_edworkcode)
	{
		p_edworkcode->DestroyWindow();
		delete p_edworkcode;
		p_edworkcode = NULL;
	}
}


BEGIN_MESSAGE_MAP(CListlAlarmSchedule, CListCtrl)
	//{{AFX_MSG_MAP(CListlAlarmSchedule)
	ON_WM_KILLFOCUS()
	ON_WM_PARENTNOTIFY()
	ON_WM_RBUTTONDOWN()
	ON_WM_LBUTTONDBLCLK()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CListlAlarmSchedule message handlers

void CListlAlarmSchedule::SetRowHeight(long height) 
{
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1, height, ILC_COLORDDB, 1, 0); 
	SetImageList(&m_image,LVSIL_SMALL);
}

bool CListlAlarmSchedule::GetItemPosition(int iItem, int iSubItem, RECT *rrc)
{
	// Make sure that the item is visible
	if( !EnsureVisible( iItem, TRUE ) ) return NULL;
	
	// Make sure that nCol is valid
	CHeaderCtrl* pHeader = (CHeaderCtrl*)GetDlgItem(0);
	int nColumnCount = pHeader->GetItemCount();

	// We have to take into account that the header may be reordered
	if( iSubItem >= nColumnCount )
	{
		return 0;
	}
	
	// Get the header order array to sum the column widths up to the selected cell.
	int *orderarray = new int[ nColumnCount ];
	Header_GetOrderArray( pHeader->m_hWnd, nColumnCount, orderarray );
	int offset = 0;
	int i;
	for( i = 0; orderarray[i] != iSubItem; i++ )
		offset += GetColumnWidth( orderarray[i] );
	int colwidth = GetColumnWidth( iSubItem );
	delete[] orderarray;
	
	CRect rect;
	GetItemRect( iItem, &rect, LVIR_BOUNDS );
	
	// Scroll if we need to expose the column
	CRect rcClient;
	GetClientRect( &rcClient );

	rect.left += offset+4;
	rect.right = rect.left + colwidth - 3 ;
	// The right end of the control should not go past the edge 
	// of the grid control.
	if( rect.right > rcClient.right) rect.right = rcClient.right;
	memcpy(rrc, &rect, sizeof(RECT));
	return 1;	
}

// 선택된 Column 외의 리스트 컨트롤부분(헤드)선택시 child 해지
void CListlAlarmSchedule::OnParentNotify(UINT message, LPARAM lParam) 
{
	CListCtrl::OnParentNotify(message, lParam);
	if(message == WM_LBUTTONDOWN)
	{
		int x = LOWORD(lParam);
		int y = HIWORD(lParam);
		
		CPoint point(x,y);
		if(!rcSelCol.PtInRect(point))
		{
			SetFocus();
		}
	}
}

void CListlAlarmSchedule::OnKillFocus(CWnd* pNewWnd) 
{
	if(pNewWnd != p_cbworkcode)
	{
		if(p_cbworkcode)
		{
			// Get Old Data
			CString oldStr = GetItemText(oldcbItem, oldcbCol);
			// Get New Data
			CString	newStr;
			p_cbworkcode->GetWindowText(newStr);
			int idx = p_cbworkcode->GetCurSel();
			if(newStr == "") newStr = strDefault;
			if(oldStr != newStr)
			{
				// Update ListCtrl
				SetItemText(oldcbItem, oldcbCol, newStr);
			}
			// Child Destroy
			p_cbworkcode->DestroyWindow(); 
			delete p_cbworkcode;
			p_cbworkcode = NULL;
			oldcbItem = -1;
			oldcbCol = -1;
		}
	}

	if(pNewWnd != p_edworkcode)
	{
		if(p_edworkcode)
		{
			// Get New Data
			CString	newStr;
			p_edworkcode->GetWindowText(newStr);
			// Update ListCtrl
			SetItemText(oldedItem, oldedCol, newStr);
			// Child Destroy
			p_edworkcode->DestroyWindow(); 
			delete p_edworkcode;
			p_edworkcode = NULL;
			oldedItem = -1;
			oldedCol = -1;
		}
	}
	CListCtrl::OnKillFocus(pNewWnd);
}

void CListlAlarmSchedule::ActiveListColumnWindow(int iItem, int iCol)
{
	RECT	rc;
	if(iCol == 2)
	{
		// 기존 콤보있으면 정리하고
		if(p_cbworkcode)
		{
			if(iItem == oldcbItem && iCol == oldcbCol) return;// 동일 위치에 찍었음
			p_cbworkcode->DestroyWindow(); 
			delete p_cbworkcode;
			p_cbworkcode = NULL;
		}

		// 새로 콤보 만들자
		CString str = GetItemText(iItem, iCol);
		GetItemPosition(iItem, iCol, &rc);
		rcSelCol.SetRect(rc.left-5, rc.top-5, rc.right, rc.bottom+500);
		p_cbworkcode = new CListColumnCombo();
		DWORD dwStyle = WS_CHILD|WS_VISIBLE|WS_HSCROLL|WS_VSCROLL|WS_CLIPSIBLINGS|CBS_DROPDOWN|CBS_SIMPLE;
		p_cbworkcode->Create(dwStyle, rcSelCol, this, 0);
		CFont *font = GetFont();
		p_cbworkcode->SetFont(font);
		if(p_cbContents) SetCodeNameToCombo(p_cbworkcode, *p_cbContents);
		p_cbworkcode->SelectString(-1, str);
		p_cbworkcode->SetFocus();
		p_cbworkcode->ShowDropDown(true);
		
		oldcbItem = iItem;
		oldcbCol = iCol;

	}		
/*	if(iCol == 3) // 직접 코드 입력 영역
	{
		// 기존 에디트 있으면 정리하고
		if(p_edworkcode)
		{
			if(iItem == oldedItem && iCol == oldedCol) return;// 동일 위치에 찍었음
			p_edworkcode->DestroyWindow(); 
			delete p_edworkcode;
			p_edworkcode = NULL;
		}

		// 새로 에디트 만들자
		CString str = GetItemText(iItem, iCol);
		GetItemPosition(iItem, iCol, &rc);
		rcSelCol.SetRect(rc.left-2, rc.top-2, rc.right, rc.bottom+1);
		p_edworkcode = new CListColumnEdit();
		DWORD dwStyle = WS_CHILD|WS_VISIBLE|WS_BORDER|WS_CLIPSIBLINGS|ES_AUTOHSCROLL;
		p_edworkcode->Create(dwStyle, rcSelCol, this, 0);
		if(nEditLimitText > 0) p_edworkcode->SetLimitText(nEditLimitText); // 입력 자리수 한정
		CFont *font = GetFont();
		p_edworkcode->SetFont(font);
		p_edworkcode->SetWindowText(str);
		p_edworkcode->SetSel(0, -1);
		p_edworkcode->SetFocus();

		oldedItem = iItem;
		oldedCol = iCol;
	}
	*/
}

void CListlAlarmSchedule::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	
	LVHITTESTINFO ht;
	ht.pt = point;

	// Test for which subitem was clicked.
	// Use macro since this is new and not in MFC.
	int rval = ListView_SubItemHitTest( m_hWnd, &ht );
	if(rval < 0) return;
	// Store the old column number and set the new column value.

	ActiveListColumnWindow(ht.iItem, ht.iSubItem);
	return;
}

void CListlAlarmSchedule::OnRButtonDown(UINT nFlags, CPoint point) 
{
	LVHITTESTINFO ht;
	ht.pt = point;

	// Test for which subitem was clicked.
	// Use macro since this is new and not in MFC.
	int rval = ListView_SubItemHitTest( m_hWnd, &ht );
	if(rval < 0) return;
	// Store the old column number and set the new column value.

	ActiveListColumnWindow(ht.iItem, ht.iSubItem);
	return;
}

BOOL CListlAlarmSchedule::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == 0x26) // Up Arrow(역방향 이동)
		{
			if(p_edworkcode && oldedItem > 0 && oldedItem < GetItemCount())
			{
				ActiveListColumnWindow(oldedItem-1, oldedCol);
				return TRUE;
			}
		}
		if(pMsg->wParam == 0x28) // Down Arrow(정방향 이동)
		{
			if(p_edworkcode && oldedItem > -1 && oldedItem < (GetItemCount()-1))
			{
				ActiveListColumnWindow(oldedItem+1, oldedCol);
				return TRUE;
			}
		}
	}
	return CListCtrl::PreTranslateMessage(pMsg);
}



#if !defined(AFX_LISTCTRLVIEW_H__C27E26B3_DCF2_11D3_B97B_00105A6CDAC0__INCLUDED_)
#define AFX_LISTCTRLVIEW_H__C27E26B3_DCF2_11D3_B97B_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ListCtrlView.h : header file
//

#define UM_LIST_ITEMCHANGED	(WM_USER+198)
#define UM_LIST_HEADER	(WM_USER+199)

/////////////////////////////////////////////////////////////////////////////
// CListCtrlView window

class CListCtrlView : public CListCtrl
{
// Construction
public:
	CListCtrlView();

// Attributes
public:
	int nSortedCol; 
	BOOL bSortAscending;
	CString m_szListName;
	COLORREF m_colRow1;
	COLORREF m_colRow2;
	
// Operations
public:
	int	FindItemWithString(int nCol, LPCSTR str, int nBase = 0);
	void SetRowHeight(long height);
	BOOL SortTextItems( int nCol, BOOL bAscending, int low = 0, int high = -1);
	int  GetItemWithID(long id);
	int	 GetNextCheckedItem(int startItem);
	int  FindItemWithColumnID(long nCol, CString strText);
	bool PrintList(HDC hdc, int tx, int ty, int x, int colStart, int colEnd, int lineNum, int nItem);
	void SetAllCheck(bool fCheck);
	int GetFirstSelectedItem(bool fDirection = true);

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CListCtrlView)
	//}}AFX_VIRTUAL

// Implementation
public:
	long GetCheckedItemCount(void);
	void ChangeFont(char* pszFontName);
	virtual ~CListCtrlView();

	// Generated message map functions
protected:
	//{{AFX_MSG(CListCtrlView)
	afx_msg void OnHeaderClicked(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnItemchanged(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
	afx_msg void OnVScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	//}}AFX_MSG
	afx_msg void CListCtrlView::OnCustomDraw(NMHDR* pNMHDR, LRESULT* pResult);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTCTRLVIEW_H__C27E26B3_DCF2_11D3_B97B_00105A6CDAC0__INCLUDED_)

#if !defined(AFX_LISTCTRLEX_H__C27E26B3_DCF2_11D3_B97B_00105A6CDAC0__INCLUDED_)
#define AFX_LISTCTRLEX_H__C27E26B3_DCF2_11D3_B97B_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ListCtrlEx.h : header file
//


#define UM_LIST_HEADER	(WM_USER+199)
/////////////////////////////////////////////////////////////////////////////
// CListCtrlEx window

class CListCtrlEx : public CListCtrl
{
// Construction
public:


	CListCtrlEx();

// Attributes
public:
	int nSortedCol; 
	BOOL bSortAscending;
	CString m_szListName;
	COLORREF m_colRow1;
	COLORREF m_colRow2;
	
// Operations
public:
	void SetRowHeight(long height);
	BOOL SortTextItems( int nCol, BOOL bAscending, int low = 0, int high = -1);
	void InsertItemtoList(CString id, CString name);
	BOOL RemoveItem(CString sItem);
	BOOL UpdateItem(CString id, CString name);
	bool MoveAllItemToAbleList(CListCtrl* ableList);
	bool SetItemFromAbleList(CListCtrl* ableList, BYTE *data, int iSize, int idEditSize);
	void ResetCheckFlag();
	void SetCheckWithConnection();
	bool PrintList(HDC hdc, int tx, int ty, int x, int colStart, int colEnd, int lineNum, int nItem);
	bool PrintList(HDC hdc, int tx, int ty, int x, int colCount, int lineNum, int nItem);

	int	 GetNextCheckedIndex(int startItem);
	int  FindItemWithColumnID(long nCol, CString strText, long flags = LVFI_STRING);
	int  FindItemWithColumnID(long nCol, long length, CString strText);
	int GetFirstSelectedItem(bool fDirection = true);

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CListCtrlEx)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CListCtrlEx();

	// Generated message map functions
protected:
	//{{AFX_MSG(CListCtrlEx)
	afx_msg void OnHeaderClicked(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
	afx_msg void OnVScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	//}}AFX_MSG
	afx_msg void CListCtrlEx::OnCustomDraw(NMHDR* pNMHDR, LRESULT* pResult);

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTCTRLEX_H__C27E26B3_DCF2_11D3_B97B_00105A6CDAC0__INCLUDED_)

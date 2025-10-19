// ImageButton.h: interface for the CImageButton class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_IMAGEBUTTON_H__886A001F_6F18_46B1_B4A9_7F2B4B34E02E__INCLUDED_)
#define AFX_IMAGEBUTTON_H__886A001F_6F18_46B1_B4A9_7F2B4B34E02E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

class CImageButton : public CBitmapButton
{
	DECLARE_DYNAMIC(CImageButton);

protected:
	BOOL	m_bTracking;
	BOOL	m_bOver;
	CBitmap mybitmap;
	CSize	m_ButtonSize;

public:
	void SetToolTipText(CString s);
	BOOL LoadBitmap(UINT bitmapid);

	void RelayEvent(UINT message, WPARAM wParam, LPARAM lParam);
	CImageButton();
	virtual ~CImageButton();

	CToolTipCtrl m_tooltip;
protected:
	virtual void DrawItem(LPDRAWITEMSTRUCT lpDrawItemStruct);
	afx_msg void OnMouseHover(WPARAM wparam, LPARAM lparam);
	afx_msg LRESULT OnMouseLeave(WPARAM wparam, LPARAM lparam);	
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	

	DECLARE_MESSAGE_MAP()
};

#endif // !defined(AFX_IMAGEBUTTON_H__886A001F_6F18_46B1_B4A9_7F2B4B34E02E__INCLUDED_)

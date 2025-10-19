// OutLookView.h: interface for the COutLookView class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_OUTLOOKVIEW_H__C02016D2_F2B5_4445_838E_06A0A1787C0A__INCLUDED_)
#define AFX_OUTLOOKVIEW_H__C02016D2_F2B5_4445_838E_06A0A1787C0A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "GuiOutLookView.h"
#include "GuiOutLook.h"

class COutLookView : public CGuiOutLookView  
{
public:
	COutLookView();
	DECLARE_DYNCREATE(COutLookView)
	virtual ~COutLookView();

public:
	void SetStyle(UINT guiStyle);
		
#if 1	//hwang: 20150121
	CGuiOutLook menu[VIEW_COUNT];
#else
	CGuiOutLook menu0;	// InitMenu
	CGuiOutLook menu1;	// Mornitering
	CGuiOutLook menu2;	// CCTVLive
	CGuiOutLook menu3;	// Terminal
	CGuiOutLook menu4;	// People Count
	CGuiOutLook menu5;	// Employee
	CGuiOutLook menu6;	// Visitor
	CGuiOutLook menu7;	// Access Control
	CGuiOutLook menu8;	// E-Map
	CGuiOutLook menu9;	// Attendance
	CGuiOutLook	menu10;  // Blacklist
	CGuiOutLook	menu11;  // Meal
#endif

protected:
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	DECLARE_MESSAGE_MAP();

};

#endif // !defined(AFX_OUTLOOKVIEW_H__C02016D2_F2B5_4445_838E_06A0A1787C0A__INCLUDED_)

#include "stdafx.h"
#include "CustomButton.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define TID_REPEAT_FIRST	100
#define TID_REPEAT			101

/////////////////////////////////////////////////////////////////////////////
// CCustomButton
CCustomButton::CCustomButton()
{
	m_strKeyType = "";
	m_strKey = "";

	m_bPanel = FALSE;
}
/////////////////////////////////////////////////////////////////////////////
CCustomButton::~CCustomButton()
{
}
/////////////////////////////////////////////////////////////////////////////
BEGIN_MESSAGE_MAP(CCustomButton, CButton)
	//{{AFX_MSG_MAP(CCustomButton)
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()



void CCustomButton::OnLButtonDown(UINT nFlags, CPoint point)
{
   //Default-process the message
	CButton::OnLButtonDown(nFlags, point);
    m_button_down = true;


	if (m_strKeyType != "")
	{
		if (GetParent())
		{
			GetParent()->PostMessage(WM_BTN_DOWN, 
				(WPARAM)(LPCTSTR)m_strKeyType, 
				(LPARAM)(LPCTSTR)m_strKey);
		}
		SetTimer(TID_REPEAT_FIRST, 700, NULL);
	}
}


void CCustomButton::OnLButtonUp(UINT nFlags, CPoint point)
{
    //TRACE("* %08X: up\n", ::GetTickCount());
	KillTimer(TID_REPEAT_FIRST);
	KillTimer(TID_REPEAT);
	if (m_strKeyType != "")
	{
		if (GetParent())
		{
			GetParent()->PostMessage(WM_BTN_UP, 
				(WPARAM)(LPCTSTR)m_strKeyType, 
				(LPARAM)(LPCTSTR)m_strKey);
		}
	}


    //Default-process the message
    m_button_down = false;
	CButton::OnLButtonUp(nFlags, point);


}


void CCustomButton::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	switch (nIDEvent)
	{
	case TID_REPEAT_FIRST:
		KillTimer(TID_REPEAT_FIRST);
		if (m_strKeyType != "")
		{
			if (GetParent())
			{
				GetParent()->PostMessage(WM_BTN_REPEAT, 
					(WPARAM)(LPCTSTR)m_strKeyType, 
					(LPARAM)(LPCTSTR)m_strKey);
			}
		}
		break;
	case TID_REPEAT:
		if (m_strKeyType != "")
		{
			if (GetParent())
			{
				GetParent()->PostMessage(WM_BTN_REPEAT, 
					(WPARAM)(LPCTSTR)m_strKeyType, 
					(LPARAM)(LPCTSTR)m_strKey);
			}
		}
		break;
	}
	
	CButton::OnTimer(nIDEvent);

	if (nIDEvent == TID_REPEAT_FIRST)
	{
		SetTimer(TID_REPEAT, 300, NULL);
	}
}

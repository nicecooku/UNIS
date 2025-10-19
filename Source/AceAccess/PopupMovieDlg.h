#if !defined(AFX_POPUPMOVIEDLG_H__944ACBED_E35F_47D1_BB8C_5C0CC716BA8B__INCLUDED_)
#define AFX_POPUPMOVIEDLG_H__944ACBED_E35F_47D1_BB8C_5C0CC716BA8B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// PopupMovieDlg.h : header file
//
#include <atlhost.h>
#include "./WMP/wmp.h"
#include "./WMP/wmpids.h"
#include "../resource.h"
#include "./WMP/RemoteHost.h"

static  _ATL_FUNC_INFO  PlayStateChangeInfo = { CC_STDCALL, VT_EMPTY, 1, {VT_I4} };
/////////////////////////////////////////////////////////////////////////////
// CPopupMovieDlg dialog

class CPopupMovieDlg : public CDialog
{
// Construction
public:
	CPopupMovieDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CPopupMovieDlg)
	enum { IDD = IDD_POPUP_MOVIE };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CPopupMovieDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CPopupMovieDlg)
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()


private:
    CAxWindow                       *m_pView;
    CComPtr<IWMPPlayer4>            m_spPlayer; 
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_POPUPMOVIEDLG_H__944ACBED_E35F_47D1_BB8C_5C0CC716BA8B__INCLUDED_)

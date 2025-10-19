#if !defined(AFX_USBCAMERADLG_H__081FE799_CB8F_486D_8B03_1F99EAD4D550__INCLUDED_)
#define AFX_USBCAMERADLG_H__081FE799_CB8F_486D_8B03_1F99EAD4D550__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// USBCameraDlg.h : header file
//
#include "vfw.h"

/////////////////////////////////////////////////////////////////////////////
// CUSBCameraDlg dialog

class CUSBCameraDlg : public CDialog
{
// Construction
public:
	CUSBCameraDlg(CWnd* pParent = NULL);   // standard constructor

   bool InitVideoCapture();
   HIC GetDeCompressor();
// Dialog Data
	//{{AFX_DATA(CUSBCameraDlg)
	enum { IDD = IDD_CAPTURE_DLG };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUSBCameraDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

public:
   // 영상관련 
   BITMAPINFO  m_InputBmp;
   BITMAPINFO  m_OutputBmp;
   HDRAWDIB    m_hDrawDib;
   int         m_driverID;
   BOOL        m_is_cam;
   HIC         m_hID;  //Decompressor

// Implementation
protected:

   HWND  m_hWndC;	   //영상캡쳐를 위한 윈도 핸들
	// Generated message map functions
	//{{AFX_MSG(CUSBCameraDlg)
	afx_msg void OnBtCapture();
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_USBCAMERADLG_H__081FE799_CB8F_486D_8B03_1F99EAD4D550__INCLUDED_)

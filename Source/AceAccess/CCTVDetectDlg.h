#if !defined(AFX_CCTVDETECTDLG_H__A5B1419E_86A4_4B70_BABB_E13CF92FBE5F__INCLUDED_)
#define AFX_CCTVDETECTDLG_H__A5B1419E_86A4_4B70_BABB_E13CF92FBE5F__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVDetectDlg.h : header file
//

#ifdef _NVR


#include "CCTVConfigDlg.h"
class CCTVConfigDlg;
/////////////////////////////////////////////////////////////////////////////
// CCCTVDetectDlg dialog

class CCCTVDetectDlg : public CDialog
{
// Construction
public:
	void RefreshControls();
	CCCTVConfigDlg * m_pParent;
	CCCTVDetectDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CCCTVDetectDlg)
	enum { IDD = IDD_CCTV_DETECT };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVDetectDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCCTVDetectDlg)
	afx_msg void OnBtnOk();
	afx_msg void OnBtnCancel();
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif //NVR

#endif // !defined(AFX_CCTVDETECTDLG_H__A5B1419E_86A4_4B70_BABB_E13CF92FBE5F__INCLUDED_)

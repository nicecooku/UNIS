#if !defined(AFX_REGCOMPANYINFO_H__77358A8E_CF1B_4504_A7BD_F24D24A78B89__INCLUDED_)
#define AFX_REGCOMPANYINFO_H__77358A8E_CF1B_4504_A7BD_F24D24A78B89__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegCompanyInfo.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CRegCompanyInfo dialog

class CRegCompanyInfo : public CDialog
{
// Construction
public:
	CRegCompanyInfo(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CRegCompanyInfo)
	enum { IDD = IDD_REG_COMPANY_INFO };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegCompanyInfo)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegCompanyInfo)
		// NOTE: the ClassWizard will add member functions here
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGCOMPANYINFO_H__77358A8E_CF1B_4504_A7BD_F24D24A78B89__INCLUDED_)

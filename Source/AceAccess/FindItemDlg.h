#if !defined(AFX_FINDITEMDLG_H__DA98CEA7_E751_4400_8078_1C2DBF5F6151__INCLUDED_)
#define AFX_FINDITEMDLG_H__DA98CEA7_E751_4400_8078_1C2DBF5F6151__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// FindItemDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CFindItemDlg dialog

class CFindItemDlg : public CDialog
{
// Construction
public:
	CFindItemDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CFindItemDlg)
	enum { IDD = IDD_FIND_ITEM };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CFindItemDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	// Generated message map functions
	//{{AFX_MSG(CFindItemDlg)
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_FINDITEMDLG_H__DA98CEA7_E751_4400_8078_1C2DBF5F6151__INCLUDED_)

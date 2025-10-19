#if !defined(AFX_SELECTSHIFTDLG_H__3CAF4E71_AB4C_46FC_A842_628BC87F0D1E__INCLUDED_)
#define AFX_SELECTSHIFTDLG_H__3CAF4E71_AB4C_46FC_A842_628BC87F0D1E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SelectShiftDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSelectShiftDlg dialog

class CSelectShiftDlg : public CDialog
{
// Construction
public:
	CSelectShiftDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");

// Dialog Data
	CString	m_strCode;
	int m_posX, m_posY;
	//{{AFX_DATA(CSelectShiftDlg)
	enum { IDD = IDD_SELECT_SHIFT };
	CListCtrlEx	m_lcList;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSelectShiftDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSelectShiftDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SELECTSHIFTDLG_H__3CAF4E71_AB4C_46FC_A842_628BC87F0D1E__INCLUDED_)

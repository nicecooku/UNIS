#if !defined(AFX_INFOUSERVOIPDLG_H__723DD19E_6AD8_423D_9BD2_92F077C0AE3B__INCLUDED_)
#define AFX_INFOUSERVOIPDLG_H__723DD19E_6AD8_423D_9BD2_92F077C0AE3B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// InfoUserVoipDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CInfoUserVoipDlg dialog

class CInfoUserVoipDlg : public CDialog
{
// Construction

public:
	void CheckID(int nType, CString sID);
	void RefreshControls();

	void SaveVoipData();
	void GetVoipData();
	CInfoUserVoipDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CInfoUserVoipDlg)
	enum { IDD = IDD_INFO_USER_VOIP };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CInfoUserVoipDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CInfoUserVoipDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnOk();
	afx_msg void OnBtnCancel();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnChkUse();
	afx_msg void OnDeltaposSpinRingcount1(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDeltaposSpinRingcount2(NMHDR* pNMHDR, LRESULT* pResult);	
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_INFOUSERVOIPDLG_H__723DD19E_6AD8_423D_9BD2_92F077C0AE3B__INCLUDED_)

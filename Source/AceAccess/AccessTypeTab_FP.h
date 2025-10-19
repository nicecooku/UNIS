#if !defined(AFX_ACCESSTYPETAB_FP_H__00286CCF_2891_4F99_8DE7_FEE6A696C45A__INCLUDED_)
#define AFX_ACCESSTYPETAB_FP_H__00286CCF_2891_4F99_8DE7_FEE6A696C45A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTypeTab_FP.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_FP dialog

class CAccessTypeTab_FP : public CDialog
{
// Construction
public:
	void Initialize();
	BOOL ModifyFpInfo(long id);
	BOOL IsSameFingerInFIR(UCBioAPI_EXPORT_DATA ExportData, long templateType);
	BOOL CheckFillFingerPrint();
	void GetDataFromView();
	void SetDataToView();
	void RefreshData(long id);
	void RefreshControls();

	CWnd	*pDlg;		//Parent Dlg
	UCBioAPI_FIR_TEXTENCODE		m_curFIR;		//지문데이터(String 형)	
	BOOL	m_ChangedFinger;
	CString m_id;			//사용자 ID

	// Finger Data(textFIR의 BIN Data)
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER+1];		long l_textfir;

	
	CAccessTypeTab_FP(CWnd* pParent = NULL);   // standard constructor




	

// Dialog Data
	//{{AFX_DATA(CAccessTypeTab_FP)
	enum { IDD = IDD_ACCESSTYPE_TAB_FP };
	CString	m_registLevel;
	BOOL	m_identify;
	int		m_nVerifyLevel;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTypeTab_FP)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTypeTab_FP)
	virtual BOOL OnInitDialog();
	afx_msg void OnSelchangeCbRegistlevel();
	afx_msg void OnDestroy();
	afx_msg void OnBtFpinput();
	afx_msg void OnBtFpdelete();
	afx_msg void OnBtnDuress();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnChIdentify();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTYPETAB_FP_H__00286CCF_2891_4F99_8DE7_FEE6A696C45A__INCLUDED_)

// MutiLangSampleDlg.h : header file
//

#if !defined(AFX_MUTILANGSAMPLEDLG_H__05E80ED2_8F7F_458B_AF14_078FD527E01B__INCLUDED_)
#define AFX_MUTILANGSAMPLEDLG_H__05E80ED2_8F7F_458B_AF14_078FD527E01B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CMutiLangSampleDlg dialog
class CUCMultiLang;

class CMutiLangSampleDlg : public CDialog
{
// Construction
public:
	CUCMultiLang * m_pUCMultiLang;
	
	CMutiLangSampleDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	//{{AFX_DATA(CMutiLangSampleDlg)
	enum { IDD = IDD_MUTILANGSAMPLE_DIALOG };
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMutiLangSampleDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CMutiLangSampleDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnBtOpen();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MUTILANGSAMPLEDLG_H__05E80ED2_8F7F_458B_AF14_078FD527E01B__INCLUDED_)

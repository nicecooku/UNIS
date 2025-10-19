#if !defined(AFX_LOGPICTUREDLG_H__BCA02604_A4DE_4866_A585_16EC53B8A762__INCLUDED_)
#define AFX_LOGPICTUREDLG_H__BCA02604_A4DE_4866_A585_16EC53B8A762__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogPictureDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CLogPictureDlg dialog

class CLogPictureDlg : public CDialog
{
// Construction
public:
	CLogPictureDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CLogPictureDlg)
	enum { IDD = IDD_LOG_PICTURE };
	CComboBox	m_cbFolder;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogPictureDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogPictureDlg)
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGPICTUREDLG_H__BCA02604_A4DE_4866_A585_16EC53B8A762__INCLUDED_)

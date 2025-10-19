#if !defined(AFX_MSGDLG_H__C3720C60_BDDC_46E6_AD10_61E7F671E415__INCLUDED_)
#define AFX_MSGDLG_H__C3720C60_BDDC_46E6_AD10_61E7F671E415__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MsgDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMsgDlg dialog

class CMsgDlg : public CDialog
{
// Construction
public:
	void BltBackground(CDC *pDC);
	void NewBackground(void);
	void DeleteBackground(void);
	void SetMsg(const char *psz_msg);
	CMsgDlg(CWnd* pParent = NULL);   // standard constructor
	~CMsgDlg();

	// background
	CDC			* m_pBackgroundDC;
	CBitmap		* m_pBackgroundBitmap;
	CSize		m_backgroundSize;
	CString		m_strMsg;

// Dialog Data
	//{{AFX_DATA(CMsgDlg)
	enum { IDD = IDD_DLG_MSG };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMsgDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMsgDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnShowWindow(BOOL bShow, UINT nStatus);
	afx_msg void OnPaint();
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MSGDLG_H__C3720C60_BDDC_46E6_AD10_61E7F671E415__INCLUDED_)

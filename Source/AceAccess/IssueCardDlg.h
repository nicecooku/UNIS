#if !defined(AFX_ISSUECARDDLG_H__25CA63AA_2277_4158_8318_2E25CAF7E3A0__INCLUDED_)
#define AFX_ISSUECARDDLG_H__25CA63AA_2277_4158_8318_2E25CAF7E3A0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

// IssueCardDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CIssueCardDlg dialog

class CIssueCardDlg : public CDialog
{
// Construction
public:
	CIssueCardDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	CString ReadSerial();

	
	// Card 정보
	long d_cardsize, d_cardtype;
	// User 정보
	FpCard_Header *pUD;
	// 지문 정보
	UCBioAPI_FIR_TEXTENCODE	*pFIR; // 지문 데이타(String형)

	BYTE	WriteData[8192];  // 최대 8K
	long	DataLen;
	long	WriteIndex;

	CString	tempSerial; // 발급 시작시 얻은 카드 시리얼
	CString	CardSerial;  // 발급 완료시 얻은 카드 시리얼

	long d_sector;			long l_sector;
	long d_keytype;			long l_keytype;
	BYTE d_keyvalue[20];	long l_keyvalue;

	BYTE				*m_FPData;
	int					m_nTotLen;
	int					m_nSector;
// Dialog Data
	//{{AFX_DATA(CIssueCardDlg)
	enum { IDD = IDD_ISSUE_CARD };
	CColorButton	m_btnStart;
	CColorButton	m_btnClose;
	CProgressCtrl	m_ProgCtrl;
	CString	m_strMessage;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CIssueCardDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL
	
// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CIssueCardDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtClose();
	afx_msg void OnBtStart();
	afx_msg void OnRButtonUp(UINT nFlags, CPoint point);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ISSUECARDDLG_H__25CA63AA_2277_4158_8318_2E25CAF7E3A0__INCLUDED_)

#if !defined(AFX_ACCESSTYPETAB_CARD_H__2B2F4F7F_119B_4C90_B58D_1FB889B5E6C5__INCLUDED_)
#define AFX_ACCESSTYPETAB_CARD_H__2B2F4F7F_119B_4C90_B58D_1FB889B5E6C5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTypeTab_CARD.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_CARD dialog

class CAccessTypeTab_CARD : public CDialog
{
// Construction
public:
	void Initialize();
	BOOL ModifyCardInfo(long id);
	CWnd	*pDlg;		//Parent Dlg

	BOOL CheckDuplicateCardNumber(CString m_id);
	void RefreshData(long id);
	void RefreshControls();

	char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;


	// Card Layout Data
	long d_cardsize;		long l_cardsize;
	long d_cardtype;		long l_cardtype;
	long d_readtype;		long l_readtype;
	long d_templatesize;	long l_templatesize;
	long d_templatecount;	long l_templatecount;
	long d_index;			long l_index;
	long d_sector;			long l_sector;
	long d_block;			long l_block;
	long d_start;			long l_start;
	long d_length;			long l_length;
	long d_keytype;			long l_keytype;
	BYTE d_keyvalue[20];	long l_keyvalue;
	
	BOOL m_ChangedRFID;

	CAccessTypeTab_CARD(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CAccessTypeTab_CARD)
	enum { IDD = IDD_ACCESSTYPE_TAB_CARD };
	CListCtrlEx	m_lcCardNum;
	CString	m_CardNum;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTypeTab_CARD)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTypeTab_CARD)
	afx_msg void OnBtCardRead();
	virtual BOOL OnInitDialog();
	afx_msg void OnBtCardInsert();
	afx_msg void OnBtCardDelete();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnItemchangedLcCardnum(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTYPETAB_CARD_H__2B2F4F7F_119B_4C90_B58D_1FB889B5E6C5__INCLUDED_)

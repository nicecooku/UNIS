#if !defined(AFX_SETFPCARDDLG_H__12E207D8_53D7_464C_BE7A_36CEFD083322__INCLUDED_)
#define AFX_SETFPCARDDLG_H__12E207D8_53D7_464C_BE7A_36CEFD083322__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetFpCardDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CSetFpCardDlg dialog

class CSetFpCardDlg : public CDialog
{
// Construction
public:
	CSetFpCardDlg(CWnd* pParent = NULL);   // standard constructor
	
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();
	bool LoadCardLayout();

	CString				m_strKeyValue;
	long	nCountSector;
	long d_LayoutInfo[10];
	long d_Block;
	long d_KeyType;
	char d_KeyValue[20];
public:
	void InitializeSectorNumber();
	void RefreshSectorList();
	void CalculateMinimumSector();


// Dialog Data
	long d_cardsize;		long l_cardsize;
	long d_templatesize;	long l_templatesize;
	long d_templatecount;	long l_templatecount;
	long d_sector;			long l_sector;
	long d_keytype;			long l_keytype;
	char d_keyvalue[20];	long l_keyvalue;

	//{{AFX_DATA(CSetFpCardDlg)
	enum { IDD = IDD_SET_FPCARD };
	CComboBox	m_cbSector;
	CColorButton	m_btnInsert;
	CColorButton	m_btnDelete;
	CListCtrlEx	m_lclist;
	CString	m_sTemplateSize;
	CString	m_sTemplateCount;
	int		m_nNeedSector;
	CString	m_sKeyValue1;
	CString	m_sKeyValue2;
	CString	m_sKeyValue3;
	CString	m_sKeyValue4;
	CString	m_sKeyValue5;
	CString	m_sKeyValue6;
	int		m_nKeyType;
	long	m_nSetSector;
	int		m_nSectorNumber;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetFpCardDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetFpCardDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSelchangeCbTemplateCount();
	afx_msg void OnSelchangeCbTemplateSize();
	afx_msg void OnBtInsert();
	afx_msg void OnBtDelete();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtInitialize();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETFPCARDDLG_H__12E207D8_53D7_464C_BE7A_36CEFD083322__INCLUDED_)

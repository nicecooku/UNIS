#if !defined(AFX_SETDATACARDDLG_H__7D62D933_A915_481D_B544_CC02DE5A2D50__INCLUDED_)
#define AFX_SETDATACARDDLG_H__7D62D933_A915_481D_B544_CC02DE5A2D50__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetDataCardDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CSetDataCardDlg dialog

class CSetDataCardDlg : public CDialog
{
// Construction
public:
	CSetDataCardDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();
	bool LoadCardLayout();
	void InitializeSectorNumber();

// Dialog Data
	long d_sector;			long l_sector;
	long d_block;			long l_block;
	long d_start;			long l_start;
	long d_length;			long l_length;
	long d_keytype;			long l_keytype;
	char d_keyvalue[20];	long l_keyvalue;
	char d_AIDCode[17];		long l_AIDCode;
	//{{AFX_DATA(CSetDataCardDlg)
	enum { IDD = IDD_SET_DATACARD };
	CColorButton	m_btnInitialize;
	CComboBox	m_cbSector;
	CColorButton	m_btnInsert;
	CColorButton	m_btnDelete;
	CListCtrlEx	m_lclist;
	int		m_nLength;
	int		m_nStart;
	int		m_nDataSize;
	CString	m_sKeyValue1;
	CString	m_sKeyValue2;
	CString	m_sKeyValue3;
	CString	m_sKeyValue4;
	CString	m_sKeyValue5;
	CString	m_sKeyValue6;
	int		m_nReadType;
	int		m_nKeyType;
	int		m_nBlock;
	CString m_sSectorNumber;
	CString	m_strAIDCode1;
	CString	m_strAIDCode2;
	int		m_nSerialType;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetDataCardDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetDataCardDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtInsert();
	afx_msg void OnBtDelete();
	afx_msg void OnRbReadType();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbSector();
	afx_msg void OnBtInitialize();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETDATACARDDLG_H__7D62D933_A915_481D_B544_CC02DE5A2D50__INCLUDED_)

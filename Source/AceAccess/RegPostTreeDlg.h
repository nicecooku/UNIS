#if !defined(AFX_REGPOSTTREEDLG_H__2D497DA1_1385_4DC0_A37F_55D45E83ECD2__INCLUDED_)
#define AFX_REGPOSTTREEDLG_H__2D497DA1_1385_4DC0_A37F_55D45E83ECD2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegPostTreeDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CRegPostTreeDlg dialog
#include "ListCtrlEx.h"
#include "dragdroptreectrl.h"

class CRegPostTreeDlg : public CDialog
{
// Construction
public:
	HTREEITEM FindTreeItem(HTREEITEM item, CString text);
	void GetPostFromDB(int nPatternID);
	void RefreshControls();

	//DB
	int m_nPatternID;
	char m_sPatternName[30];	
	char m_sParentName[30];
	char m_sNodeName[30];
	int m_nDepth;


	int FindNode(CString sName);	
	void FreeVoipData();
	int m_nNowNode;
	int m_nMaxDepth;

	VOIPDATA_DEPARTMENT_LIST	*pVoipdata_Department_List;

	int SaveTree(HTREEITEM & hItem, int indent, BOOL bSaveDB = FALSE, BOOL bSaveStruct = FALSE);
	void LoadPostList();
	CRegPostTreeDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CRegPostTreeDlg)
	enum { IDD = IDD_REG_POST_TREE };
	CListCtrlEx	m_ListPattern;
	//}}AFX_DATA

	CImageList			m_cImageList;
	CDragDropTreeCtrl	m_treeCtrl1;
	CDragDropTreeCtrl	m_treeCtrl2;


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegPostTreeDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegPostTreeDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnDel();
	afx_msg void OnBtnAdd();
	afx_msg void OnBtnModify();
	afx_msg void OnClickListPattern(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtnTreeinit();
	afx_msg void OnBtnSendterminal();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGPOSTTREEDLG_H__2D497DA1_1385_4DC0_A37F_55D45E83ECD2__INCLUDED_)

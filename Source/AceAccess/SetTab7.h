#if !defined(AFX_SETTAB7_H__790C145E_6E32_49EE_8B92_99B68B7FB83A__INCLUDED_)
#define AFX_SETTAB7_H__790C145E_6E32_49EE_8B92_99B68B7FB83A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetTab7.h : header file
//

#include "DragDropTreeCtrl.h"
#define INIPATH	"unioncommrc"
/////////////////////////////////////////////////////////////////////////////
// CSetTab7 dialog


typedef struct _stVoipProxyInfo
{
	char proxy_addr[256];
	char account_id[32];
	char account_pw[32];
}VOIP_PROXYINFO;

class CSetTab7 : public CDialog
{
	VOIP_PROXYINFO m_voip_proxyinfo;
// Construction
public:
	void CheckSipInfo(CString sIP, CString sID, CString sPW);
	void SaveConfiguration(BYTE *extData);
	void RefreshControl();
	void OnBtnSaveTree();
	void Visualble(BOOL bConfig);
	//unioncommrc 파일 정보
	char m_sProxyIP1[100];
	char m_sUserName1[100];
	char m_sPassword1[100];
	char m_sProxyIP2[100];
	char m_sUserName2[100];
	char m_sPassword2[100];

	//DB
	int m_nPatternID;
	char m_sPatternName[30];	
	char m_sParentName[30];
	char m_sNodeName[30];
	int m_nDepth;

	void ReadINI(CString sPath);
	void WriteINI(CString sPath);
	void GetExtraData(BYTE *pExtraData, int nExtraLen, BYTE nCmd);
	HTREEITEM FindTreeItem(HTREEITEM item,CString text);
	void FreeVoipData();
	VOIPDATA_DEPARTMENT_LIST	*pVoipdata_Department_List;
	CImageList			m_cImageList;
	int m_nNowNode;
	int m_nMaxDepth;
	void INIT_DATA();
	int SaveTree(HTREEITEM &hItem, int indent, BOOL bSaveStruct);
	CSetTab7(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetTab7)
	enum { IDD = IDD_SET_TERMINAL_CFG7 };
	CDragDropTreeCtrl	m_treeCtrl2;
	CDragDropTreeCtrl	m_treeCtrl1;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab7)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab7)
	virtual BOOL OnInitDialog();
	afx_msg void OnRdDepartment();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtnAdd1();
	afx_msg void OnBtnAdd2();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTAB7_H__790C145E_6E32_49EE_8B92_99B68B7FB83A__INCLUDED_)

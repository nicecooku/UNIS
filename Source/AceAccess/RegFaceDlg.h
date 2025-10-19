#if !defined(AFX_REGFACEDLG_H__C12DBE34_A5FE_4174_98E2_64D2F00F7519__INCLUDED_)
#define AFX_REGFACEDLG_H__C12DBE34_A5FE_4174_98E2_64D2F00F7519__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegFaceDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CRegFaceDlg dialog

class CRegFaceDlg : public CDialog
{
// Construction
public:
	CRegFaceDlg(CWnd* pParent = NULL);   // standard constructor
	int			m_nStepNum;		// 총 등록 단계 개수
	int			m_nCurrStep;	// 현재 진행 스텝
	FACE_DATA	m_fd;
	BYTE*		m_pFaceData;
	int*		m_pFaceLen;

	CBitmap		m_img_start;
	CBitmap		m_img_up;
	CBitmap		m_img_uup;
	CBitmap		m_img_down;
	CBitmap		m_img_ddown;


	POINT	ptMouseDown;
	RECT	curRect;
	BOOL	mouse_down;

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	char    d_ipAddr[SIZE_IPADDR+1];		long l_ipAddr;
	long	d_status;						long l_status;
	long	d_AuthType;						long l_AuthType;

	void InitFaceData(FACE_DATA* fd);
// Dialog Data
	//{{AFX_DATA(CRegFaceDlg)
	enum { IDD = IDD_REG_FACE };
	CStatic	m_stFaceImage;
	CProgressCtrl	m_ProgCtrl;
	CComboBox	m_cbTerminal;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegFaceDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegFaceDlg)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnBtStart();
	virtual BOOL OnInitDialog();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	afx_msg void OnSelchangeCbTerminal();
	afx_msg void OnBtCancel();
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGFACEDLG_H__C12DBE34_A5FE_4174_98E2_64D2F00F7519__INCLUDED_)

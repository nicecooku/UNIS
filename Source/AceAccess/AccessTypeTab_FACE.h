#if !defined(AFX_ACCESSTYPETAB_FACE_H__BE27A253_9DDA_4F0E_A372_7F65C6077E90__INCLUDED_)
#define AFX_ACCESSTYPETAB_FACE_H__BE27A253_9DDA_4F0E_A372_7F65C6077E90__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTypeTab_FACE.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_FACE dialog

class CAccessTypeTab_FACE : public CDialog
{
// Construction
public:
	void Initialize();
	CWnd	*pDlg;		//Parent Dlg
	BOOL ModifyFace(long d_id);
	void SaveFace(long id);
	void RefreshData(long id);
	void RefreshControls();
	CAccessTypeTab_FACE(CWnd* pParent = NULL);   // standard constructor

	// Face
	long d_Face1toN;	long l_Face1toN;

	BYTE d_faceA[SIZE_FACE];				long l_faceA;
	FACE_DATA m_fd;

// Dialog Data
	//{{AFX_DATA(CAccessTypeTab_FACE)
	enum { IDD = IDD_ACCESSTYPE_TAB_FACE };
	CButton	m_ctlBtnFaceAdd;
	CButton	m_ctlBtnFaceDel;
	CButton	m_ctlBtnFaceReg;
	BOOL	m_faceIdentify;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTypeTab_FACE)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTypeTab_FACE)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtFaceReg();
	afx_msg void OnBtFaceAdd();
	afx_msg void OnBtFaceDelete();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnChFaceIdentify();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTYPETAB_FACE_H__BE27A253_9DDA_4F0E_A372_7F65C6077E90__INCLUDED_)

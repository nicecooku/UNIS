#if !defined(AFX_POPUPPICTUREDLG_H__9290CA64_0FC1_4495_93E0_41CBCB7D2FF1__INCLUDED_)
#define AFX_POPUPPICTUREDLG_H__9290CA64_0FC1_4495_93E0_41CBCB7D2FF1__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// PopupPictureDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CPopupPictureDlg dialog

class CPopupPictureDlg : public CDialog
{
// Construction
public:
	BOOL LoadRegPicture(long UserID, FCObjImage* pObjImage);
	BOOL LoadRegPicture(BYTE* pRegPictureData, int RegPictureLen);
	void RefreshControls();
	void DisplayWindow();
	void InitData(long TerminalID, int UserID, LPCSTR UserName, CString DateTime, BYTE* pPictureData);
	void InitImage(BYTE* pPicData);
	CPopupPictureDlg(CWnd* pParent = NULL);   // standard constructor

	void ClearImage();
	void SetColorButton();

	void SavePosition();
	void SetPopupPosition();
	void GetPopupPosition();

	long startY;
	
	CWnd*			m_pParent;
	CWnd*			m_pParentClient;
	FCObjImage		m_Picture;
	FCObjImage		m_RegPicture;
	BYTE			m_JPGImage[SIZE_PICTURE_BUFF];
	BYTE			m_PictureData[SIZE_PICTURE_BUFF];
	int				m_Index;
	int				m_xPos;
	int				m_yPos;
	int				m_ImageType;
	int				m_UserID;
	int				m_TerminalID;
	CColorButton	m_btnOK;

	bool	mouse_down;
	POINT	ptMouseDown;
	RECT	curRect;

	HBRUSH m_br1;
	HBRUSH m_br2;
	HBRUSH m_br3;

// Dialog Data
	//{{AFX_DATA(CPopupPictureDlg)
	enum { IDD = IDD_POPUP_PICTURE };
	CStatic	m_ctlRegPicture;
	CStatic	m_ctlPicture;
	CString	m_szID;
	CString	m_szName;
	CString	m_szTerminal;
	CString	m_szTime;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CPopupPictureDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CPopupPictureDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg void OnTimer(UINT nIDEvent);
	virtual void OnOK();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg UINT OnNcHitTest(CPoint point);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_POPUPPICTUREDLG_H__9290CA64_0FC1_4495_93E0_41CBCB7D2FF1__INCLUDED_)

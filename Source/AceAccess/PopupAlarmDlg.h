#if !defined(AFX_POPUPALARMDLG_H__D90EF323_331B_4616_9436_5BC024A81D94__INCLUDED_)
#define AFX_POPUPALARMDLG_H__D90EF323_331B_4616_9436_5BC024A81D94__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// PopupAlarmDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CPopupAlarmDlg dialog

class CPopupAlarmDlg : public CDialog
{
// Construction
public:
	void GetPopupPosition();
	void DisplayWindow();
	void InitData(LPCSTR strID, LPCSTR strTerminalName, LPCSTR strEventTime, LPCSTR strEvent, LPCSTR strRemark = "");
	CPopupAlarmDlg(CWnd* pParent = NULL);   // standard constructor

	CWnd*			m_pParent;
	int				m_Index;
	int				m_xPos;
	int				m_yPos;
	CString			m_strTerminalID;
	CString			m_strTerminalName;
	CString			m_strEvent;
	CString			m_strTime;
	CString			m_strRemark;

	bool	mouse_down;
	POINT	ptMouseDown;
	RECT	curRect;

	HBRUSH			m_br1;
	HBRUSH			m_br2;

// Dialog Data
	//{{AFX_DATA(CPopupAlarmDlg)
	enum { IDD = IDD_POPUP_ALARM };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CPopupAlarmDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CPopupAlarmDlg)
	afx_msg void OnPaint();
	virtual BOOL OnInitDialog();
	virtual void OnOK();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_POPUPALARMDLG_H__D90EF323_331B_4616_9436_5BC024A81D94__INCLUDED_)

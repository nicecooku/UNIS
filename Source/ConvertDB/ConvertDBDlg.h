// ConvertDBDlg.h : header file
//

#if !defined(AFX_CONVERTDBDLG_H__70E6E997_3C9E_4902_9FB3_5BA9D6E58647__INCLUDED_)
#define AFX_CONVERTDBDLG_H__70E6E997_3C9E_4902_9FB3_5BA9D6E58647__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "../../Inc/UCBioAPI.h"
#include "../../Inc/UCBioAPI_Export.h"

// Binary Data Size
#define SIZE_FINGER			20000	// 지문 정보 최대 크기
#define SIZE_PICTURE		   30000	// 사진 정보 최대 크기



/////////////////////////////////////////////////////////////////////////////
// CConvertDBDlg dialog

class CConvertDBDlg : public CDialog
{
// Construction
public:
	void ConvertTGate();
	void ConvertTEnter();
	void ConvertTUser();
   int GetFingerID(int index, int* pFpname);


   void SettingTimezone();
   void SettingAccesstime();
   void SettingAllgroup();
   void SettingAccessArea();
   void SettingAccessGroup();

	CConvertDBDlg(CWnd* pParent = NULL);	// standard constructor

   UCBioAPI_HANDLE	m_hUCBioAPI;
   BOOL              m_bEndFlag;
   BOOL              m_bStartFlag;
   BOOL              m_bSkipFlag;

// Dialog Data
	//{{AFX_DATA(CConvertDBDlg)
	enum { IDD = IDD_CONVERTDB_DIALOG };
	CListBox	m_ctlLog;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CConvertDBDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CConvertDBDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	virtual void OnOK();
	virtual void OnCancel();
	afx_msg void OnBtnEnd();
	afx_msg UINT OnNcHitTest(CPoint point);
	afx_msg void OnBtnStart();
	afx_msg void OnDestroy();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CONVERTDBDLG_H__70E6E997_3C9E_4902_9FB3_5BA9D6E58647__INCLUDED_)

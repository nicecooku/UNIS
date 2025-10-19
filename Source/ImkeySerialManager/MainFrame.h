// MainFrame.h : interface of the CMainFrame class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MAINFRAME_H__2900F690_69C6_4BFC_8328_30F5F8A3109F__INCLUDED_)
#define AFX_MAINFRAME_H__2900F690_69C6_4BFC_8328_30F5F8A3109F__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Predefine.h"
class CNTServiceThread;
class CMobileKeyProcessor;

class CMainFrame : public CFrameWnd
{
	
protected: // create from serialization only
	
	DECLARE_DYNCREATE(CMainFrame)

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	//}}AFX_VIRTUAL

// Implementation
public:
	void CheckRecallList();
	BOOL ProcessPartnerSynch();
	void UploadExportBarcode();
	void DestoryObjects();
	CMainFrame();

	BOOL	m_bTerminate;
	BOOL bCheckThread;
	
	ARG				m_Arg;
	CNTServiceThread * m_pNTServiceThread;		
	HANDLE			m_hNTServiceEvent;

	CMobileKeyProcessor	* m_pMobileKeyProcessor;

	BOOL			m_fInitializeServer;

	virtual ~CMainFrame();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:  // control bar embedded members


// Generated message map functions
protected:
	//{{AFX_MSG(CMainFrame)
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg BOOL OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAINFRAME_H__2900F690_69C6_4BFC_8328_30F5F8A3109F__INCLUDED_)

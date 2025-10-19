// AceAccessDoc.h : interface of the CAceAccessDoc class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_ACEACCESSDOC_H__F780ACE2_14E9_478F_A702_0D6D0A8A2C67__INCLUDED_)
#define AFX_ACEACCESSDOC_H__F780ACE2_14E9_478F_A702_0D6D0A8A2C67__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CAceAccessDoc : public CDocument
{
protected: // create from serialization only
	CAceAccessDoc();
	DECLARE_DYNCREATE(CAceAccessDoc)

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAceAccessDoc)
	public:
	virtual BOOL OnNewDocument();
	virtual void Serialize(CArchive& ar);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CAceAccessDoc();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CAceAccessDoc)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACEACCESSDOC_H__F780ACE2_14E9_478F_A702_0D6D0A8A2C67__INCLUDED_)

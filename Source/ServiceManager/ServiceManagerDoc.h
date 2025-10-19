// ServiceManagerDoc.h : interface of the CServiceManagerDoc class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_SERVICEMANAGERDOC_H__A98BD6BD_7B74_4220_86CC_A59D4B4FA3AD__INCLUDED_)
#define AFX_SERVICEMANAGERDOC_H__A98BD6BD_7B74_4220_86CC_A59D4B4FA3AD__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CServiceManagerDoc : public CDocument
{
protected: // create from serialization only
	CServiceManagerDoc();
	DECLARE_DYNCREATE(CServiceManagerDoc)

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CServiceManagerDoc)
	public:
	virtual BOOL OnNewDocument();
	virtual void Serialize(CArchive& ar);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CServiceManagerDoc();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CServiceManagerDoc)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SERVICEMANAGERDOC_H__A98BD6BD_7B74_4220_86CC_A59D4B4FA3AD__INCLUDED_)

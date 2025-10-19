//header file CRulerSliderEx
//
#if !defined(AFX_RULERSLIDEREX_H__4E436D92_D7E4_11D3_98A1_0050045C444A__INCLUDED_)
#define AFX_RULERSLIDEREX_H__4E436D92_D7E4_11D3_98A1_0050045C444A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#define MAX_SLIDER	12
#define WM_CHANGE_SLIDER	(WM_USER + 1)

struct SLIDER_EX
{
	BOOL bCaptured;
	BOOL bRightSlider;
	BOOL bLeftSlider;
	CPoint ptRightPos;
	CPoint ptLeftPos;
};

struct OTHERINFO_EX
{
	int    *pCount;
	SLIDER_EX *pSlider[MAX_SLIDER];
};

class CRulerSliderEx : public CProgressCtrl
{
    DECLARE_DYNAMIC(CRulerSliderEx)

// Constructors
public:
    CRulerSliderEx();

// Methods
public:
	void SetPosMinute(BYTE *schedule);
	int GetLeftPos();
	int GetRightPos();
	void SetTick(BOOL tick, COLORREF solidColor);
	void Init();

// Attributes
	COLORREF		m_solidColor;
	int				m_count;
	int				m_select;
	BOOL			m_tickdown;
	SLIDER_EX		m_slider[MAX_SLIDER];
	OTHERINFO_EX	m_otherinfo;
	int				m_MaxSlider; // 최대 슬라이더 개수
private:
    LOGBRUSH m_logbrush;
    COLORREF m_penColor;
	

// Overrides
    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CRulerSliderEx)
	public:
    virtual BOOL Create(DWORD dwStyle, const RECT& rect, CWnd* pParentWnd, UINT nID);
	protected:
	virtual void PreSubclassWindow();
	//}}AFX_VIRTUAL

// Implementation
public:
	int CorrectMinute(int nTotalMinute);
	void SetPos(BYTE *schedule);
	virtual ~CRulerSliderEx();
protected:
//    void Init(const CRect rect);
    void DrawTicks(CDC* pDC);
	void ClearSlider();

    // Generated message map functions
    //{{AFX_MSG(CRulerSliderEx)
    afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
    afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
    afx_msg void OnMouseMove(UINT nFlags, CPoint point);
    afx_msg void OnPaint();
    afx_msg BOOL OnEraseBkgnd(CDC* pDC);
    afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnRButtonDown(UINT nFlags, CPoint point);
	//}}AFX_MSG
    DECLARE_MESSAGE_MAP()

};




#endif // !defined(AFX_RULERSLIDEREX_H__4E436D92_D7E4_11D3_98A1_0050045C444A__INCLUDED_)


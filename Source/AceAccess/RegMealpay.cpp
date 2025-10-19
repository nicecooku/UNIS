// RegMealpay.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegMealpay.h"
#include "ViewMeal.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegMealpay dialog


CRegMealpay::CRegMealpay(CWnd* pParent /*=NULL*/)
	: CDialog(CRegMealpay::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegMealpay)
	m_bChkBreakfast = FALSE;
	m_bChkDinner = FALSE;
	m_bChkLateSnack = FALSE;
	m_bChkLunch = FALSE;
	m_bChkSnack = FALSE;
	m_nBreakfast1 = 0;
	m_nBreakfast2 = 0;
	m_nBreakfast3 = 0;
	m_nBreakfast4 = 0;
	m_nDinner1 = 0;
	m_nDinner2 = 0;
	m_nDinner3 = 0;
	m_nDinner4 = 0;
	m_nLateSnack1 = 0;
	m_nLateSnack2 = 0;
	m_nLateSnack3 = 0;
	m_nLateSnack4 = 0;
	m_nLunch1 = 0;
	m_nLunch2 = 0;
	m_nLunch3 = 0;
	m_nLunch4 = 0;
	m_nSnack1 = 0;
	m_nSnack2 = 0;
	m_nSnack3 = 0;
	m_nSnack4 = 0;
	//}}AFX_DATA_INIT
}


void CRegMealpay::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegMealpay)
	DDX_Check(pDX, IDC_CHK_BREAKFAST, m_bChkBreakfast);
	DDX_Check(pDX, IDC_CHK_DINNER, m_bChkDinner);
	DDX_Check(pDX, IDC_CHK_LATESNACK, m_bChkLateSnack);
	DDX_Check(pDX, IDC_CHK_LUNCH, m_bChkLunch);
	DDX_Check(pDX, IDC_CHK_SNACK, m_bChkSnack);
	DDX_Text(pDX, IDC_ED_BREAKFAST1, m_nBreakfast1);
	DDV_MinMaxLong(pDX, m_nBreakfast1, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_BREAKFAST2, m_nBreakfast2);
	DDV_MinMaxLong(pDX, m_nBreakfast2, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_BREAKFAST3, m_nBreakfast3);
	DDV_MinMaxLong(pDX, m_nBreakfast3, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_BREAKFAST4, m_nBreakfast4);
	DDV_MinMaxLong(pDX, m_nBreakfast4, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_DINNER1, m_nDinner1);
	DDV_MinMaxLong(pDX, m_nDinner1, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_DINNER2, m_nDinner2);
	DDV_MinMaxLong(pDX, m_nDinner2, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_DINNER3, m_nDinner3);
	DDV_MinMaxLong(pDX, m_nDinner3, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_DINNER4, m_nDinner4);
	DDV_MinMaxLong(pDX, m_nDinner4, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LATESNACK1, m_nLateSnack1);
	DDV_MinMaxLong(pDX, m_nLateSnack1, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LATESNACK2, m_nLateSnack2);
	DDV_MinMaxLong(pDX, m_nLateSnack2, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LATESNACK3, m_nLateSnack3);
	DDV_MinMaxLong(pDX, m_nLateSnack3, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LATESNACK4, m_nLateSnack4);
	DDV_MinMaxLong(pDX, m_nLateSnack4, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LUNCH1, m_nLunch1);
	DDV_MinMaxLong(pDX, m_nLunch1, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LUNCH2, m_nLunch2);
	DDV_MinMaxLong(pDX, m_nLunch2, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LUNCH3, m_nLunch3);
	DDV_MinMaxLong(pDX, m_nLunch3, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_LUNCH4, m_nLunch4);
	DDV_MinMaxLong(pDX, m_nLunch4, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_SNACK1, m_nSnack1);
	DDV_MinMaxLong(pDX, m_nSnack1, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_SNACK2, m_nSnack2);
	DDV_MinMaxLong(pDX, m_nSnack2, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_SNACK3, m_nSnack3);
	DDV_MinMaxLong(pDX, m_nSnack3, 0, MAX_PRICE);
	DDX_Text(pDX, IDC_ED_SNACK4, m_nSnack4);
	DDV_MinMaxLong(pDX, m_nSnack4, 0, MAX_PRICE);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegMealpay, CDialog)
	//{{AFX_MSG_MAP(CRegMealpay)
	ON_BN_CLICKED(IDC_CHK_BREAKFAST, OnChkBreakfast)
	ON_BN_CLICKED(IDC_CHK_DINNER, OnChkDinner)
	ON_BN_CLICKED(IDC_CHK_LATESNACK, OnChkLatesnack)
	ON_BN_CLICKED(IDC_CHK_LUNCH, OnChkLunch)
	ON_BN_CLICKED(IDC_CHK_SNACK, OnChkSnack)
	ON_BN_CLICKED(IDC_BTN_CLOSE, OnBtnClose)
	ON_BN_CLICKED(IDC_BTN_SET, OnBtnSet)
	ON_WM_CTLCOLOR()
	ON_EN_CHANGE(IDC_ED_BREAKFAST1, OnChangeEdBreakfast1)
	ON_EN_CHANGE(IDC_ED_DINNER1, OnChangeEdDinner1)
	ON_EN_CHANGE(IDC_ED_LATESNACK1, OnChangeEdLatesnack1)
	ON_EN_CHANGE(IDC_ED_LUNCH1, OnChangeEdLunch1)
	ON_EN_CHANGE(IDC_ED_SNACK1, OnChangeEdSnack1)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegMealpay message handlers

BOOL CRegMealpay::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_MEALPAY));

	GetDlgItem(IDC_ST_BREAKFAST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST));
	GetDlgItem(IDC_ST_LUNCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH));
	GetDlgItem(IDC_ST_DINNER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_DINNER));
	GetDlgItem(IDC_ST_LATESNACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK));
	GetDlgItem(IDC_ST_SNACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_SNACK));

	GetDlgItem(IDC_BTN_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BTN_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));
	GetDlgItem(IDC_ST_SAME_PAY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ONE_MEALPAY));

	RefreshControls();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegMealpay::OnChkBreakfast() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bChkBreakfast)
	{
		m_nBreakfast2 = m_nBreakfast1;
		m_nBreakfast3 = m_nBreakfast1;
		m_nBreakfast4 = m_nBreakfast1;

		GetDlgItem(IDC_ED_BREAKFAST2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_BREAKFAST3)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_BREAKFAST4)->EnableWindow(FALSE);

		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_BREAKFAST2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_BREAKFAST3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_BREAKFAST4)->EnableWindow(TRUE);
	}
	
}

void CRegMealpay::OnChkDinner() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bChkDinner)
	{
		m_nDinner2 = m_nDinner1;
		m_nDinner3 = m_nDinner1;
		m_nDinner4 = m_nDinner1;

		GetDlgItem(IDC_ED_DINNER2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_DINNER3)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_DINNER4)->EnableWindow(FALSE);

		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_DINNER2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_DINNER3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_DINNER4)->EnableWindow(TRUE);
	}
	
}

void CRegMealpay::OnChkLatesnack() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bChkLateSnack)
	{
		m_nLateSnack2 = m_nLateSnack1;
		m_nLateSnack3 = m_nLateSnack1;
		m_nLateSnack4 = m_nLateSnack1;

		GetDlgItem(IDC_ED_LATESNACK2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LATESNACK3)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LATESNACK4)->EnableWindow(FALSE);

		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_LATESNACK2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LATESNACK3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LATESNACK4)->EnableWindow(TRUE);
	}
	
}

void CRegMealpay::OnChkLunch() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bChkLunch)
	{
		m_nLunch2 = m_nLunch1;
		m_nLunch3 = m_nLunch1;
		m_nLunch4 = m_nLunch1;

		GetDlgItem(IDC_ED_LUNCH2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LUNCH3)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LUNCH4)->EnableWindow(FALSE);

		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_LUNCH2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LUNCH3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LUNCH4)->EnableWindow(TRUE);
	}
	
}

void CRegMealpay::OnChkSnack() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if (m_bChkSnack)
	{
		m_nSnack2 = m_nSnack1;
		m_nSnack3 = m_nSnack1;
		m_nSnack4 = m_nSnack1;

		GetDlgItem(IDC_ED_SNACK2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SNACK3)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_SNACK4)->EnableWindow(FALSE);

		UpdateData(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ED_SNACK2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SNACK3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SNACK4)->EnableWindow(TRUE);
	}
	
}

void CRegMealpay::RefreshControls()
{
	CString sWhere;
	long d_mealtype=-1;
	long l_mealtype = 0;
	long d_menu1 = 0;
	long d_menu2 = 0;
	long d_menu3 = 0;
	long d_menu4 = 0;
	long lnglen = 0;
	long d_mealpay = 0;
	long l_mealpay = 0;
	BYTE retVal = 0;

	sWhere = "order by L_MealType";
	retVal = theApp.udb.dbFetchRead("iMealPay", 5, sWhere,
				"L_MealType",	COL_LONG, &d_mealtype, sizeof LONG, &lnglen,
				"L_Menu1",	COL_LONG, &d_menu1, sizeof LONG, &lnglen,
				"L_Menu2",	COL_LONG, &d_menu2, sizeof LONG, &lnglen,
				"L_Menu3",	COL_LONG, &d_menu3, sizeof LONG, &lnglen,
				"L_Menu4",	COL_LONG, &d_menu4, sizeof LONG, &lnglen);

	if (retVal == RSP_OK)
	{
		while (theApp.udb.dbFetchGet() == RSP_OK)
		{
			switch(d_mealtype)
			{
			case 0:

				m_nBreakfast1 = d_menu1;
				m_nBreakfast2 = d_menu2;
				m_nBreakfast3 = d_menu3;
				m_nBreakfast4 = d_menu4;
				break;

			case 1:
				m_nLunch1 = d_menu1;
				m_nLunch2 = d_menu2;
				m_nLunch3 = d_menu3;
				m_nLunch4 = d_menu4;
				break;
			case 2:
				m_nDinner1 = d_menu1;
				m_nDinner2 = d_menu2;
				m_nDinner3 = d_menu3;
				m_nDinner4 = d_menu4;
				break;
			case 3:
				m_nLateSnack1 = d_menu1;
				m_nLateSnack2 = d_menu2;
				m_nLateSnack3 = d_menu3;
				m_nLateSnack4 = d_menu4;
				break;
			case 4:
				m_nSnack1 = d_menu1;
				m_nSnack2 = d_menu2;
				m_nSnack3 = d_menu3;
				m_nSnack4 = d_menu4;
				break;
			}

			d_menu1 = 0;
			d_menu2 = 0;
			d_menu3 = 0;
			d_menu4 = 0;

		}
	}
	theApp.udb.dbFetchEnd();

	UpdateData(FALSE);

}

void CRegMealpay::OnBtnClose() 
{
	// TODO: Add your control notification handler code here
	SendMessage(WM_CLOSE);
}

void CRegMealpay::OnBtnSet() 
{
	// TODO: Add your control notification handler code here
	CString qry;
	CString sWhere;
	CString sValues;
	BYTE	retVal; 
	int		i = 0;
	long	d_nMealtype = -1;
	long	l_nMealtype=0;

	UpdateData(TRUE);

	if(!CheckValidation())
	{
		return ;
	}

	for (i = 0; i < 5; i++) 
	{
		sWhere.Format("WHERE L_MealType = %d ", i);
		retVal = theApp.udb.dbRecordRead("iMealpay", 1, sWhere,
			"L_MealType", COL_LONG, &d_nMealtype, sizeof LONG, &l_nMealtype);
		if (retVal == RSP_OK) 
		{
			qry = "UPDATE iMealPay SET ";
			switch(i)
			{
				case 0:
					sValues.Format(" L_Menu1=%d, L_Menu2=%d, L_Menu3=%d, L_Menu4=%d ", 
						m_nBreakfast1, m_nBreakfast2, m_nBreakfast3, m_nBreakfast4);
					break;
				case 1:
					sValues.Format(" L_Menu1=%d, L_Menu2=%d, L_Menu3=%d, L_Menu4=%d ", 
						m_nLunch1, m_nLunch2, m_nLunch3, m_nLunch4);
					break;
				case 2:
					sValues.Format(" L_Menu1=%d, L_Menu2=%d, L_Menu3=%d, L_Menu4=%d ", 
						m_nDinner1, m_nDinner2, m_nDinner3, m_nDinner4);
					break;
				case 3:
					sValues.Format(" L_Menu1=%d, L_Menu2=%d, L_Menu3=%d, L_Menu4=%d ", 
						m_nLateSnack1, m_nLateSnack2, m_nLateSnack3, m_nLateSnack4);
					break;
				case 4:
					sValues.Format(" L_Menu1=%d, L_Menu2=%d, L_Menu3=%d, L_Menu4=%d ", 
						m_nSnack1, m_nSnack2, m_nSnack3, m_nSnack4);
					break;
			}
			sWhere.Format(" WHERE L_MealType = %d ", i);

			qry = qry + sValues + sWhere;

		}
		else
		{
			qry = "INSERT INTO iMealPay (L_MealType, L_Menu1, L_Menu2, L_Menu3, L_Menu4) Values (";
			switch(i)
			{
				case 0:
					sValues.Format(" %d, %d, %d, %d, %d ", i, m_nBreakfast1, m_nBreakfast2, m_nBreakfast3, m_nBreakfast4);
					break;
				case 1:
					sValues.Format(" %d, %d, %d, %d, %d ", i, m_nLunch1, m_nLunch2, m_nLunch3, m_nLunch4);
					break;
				case 2:
					sValues.Format(" %d, %d, %d, %d, %d ", i, m_nDinner1, m_nDinner2, m_nDinner3, m_nDinner4);
					break;
				case 3:
					sValues.Format(" %d, %d, %d, %d, %d ", i, m_nLateSnack1, m_nLateSnack2, m_nLateSnack3, m_nLateSnack4);
					break;
				case 4:
					sValues.Format(" %d, %d, %d, %d, %d ", i, m_nSnack1, m_nSnack2, m_nSnack3, m_nSnack4);
					break;
			}

			qry = qry + sValues + ")";
		}
		retVal = theApp.udb.dbExecuteQuery(qry);


	}

	RefreshControls();

	((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealPay();
}

HBRUSH CRegMealpay::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CRegMealpay::OnChangeEdBreakfast1() 
{

	UpdateData(TRUE);

	if (m_bChkBreakfast)
	{
		m_nBreakfast2 = m_nBreakfast1;
		m_nBreakfast3 = m_nBreakfast1;
		m_nBreakfast4 = m_nBreakfast1;
		
		UpdateData(FALSE);
		
	}

	
}

void CRegMealpay::OnChangeEdDinner1() 
{
	UpdateData(TRUE);

	if (m_bChkDinner)
	{
		m_nDinner2 = m_nDinner1;
		m_nDinner3 = m_nDinner1;
		m_nDinner4 = m_nDinner1;
		
		UpdateData(FALSE);
		
	}
	
}

void CRegMealpay::OnChangeEdLatesnack1() 
{
	UpdateData(TRUE);

	if (m_bChkLateSnack)
	{
		m_nLateSnack2 = m_nLateSnack1;
		m_nLateSnack3 = m_nLateSnack1;
		m_nLateSnack4 = m_nLateSnack1;
		
		UpdateData(FALSE);
		
	}
	
}

void CRegMealpay::OnChangeEdLunch1() 
{
	UpdateData(TRUE);

	if (m_bChkLunch)
	{
		m_nLunch2 = m_nLunch1;
		m_nLunch3 = m_nLunch1;
		m_nLunch4 = m_nLunch1;
		
		UpdateData(FALSE);
		
	}
	
}

void CRegMealpay::OnChangeEdSnack1() 
{
	UpdateData(TRUE);

	if (m_bChkSnack)
	{
		m_nSnack2 = m_nSnack1;
		m_nSnack3 = m_nSnack1;
		m_nSnack4 = m_nSnack1;
		
		UpdateData(FALSE);
		
	}
	
}

BOOL CRegMealpay::CheckValidation()
{
	if(m_nBreakfast1 < 0 || m_nBreakfast1 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nBreakfast2 < 0 || m_nBreakfast2 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nBreakfast3 < 0 || m_nBreakfast3 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nBreakfast4 < 0 || m_nBreakfast4 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nDinner1 < 0 || m_nDinner1 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nDinner2 < 0 || m_nDinner2 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nDinner3 < 0 || m_nDinner3 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nDinner4 < 0 || m_nDinner4 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nLunch1 < 0 || m_nLunch1 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nLunch2 < 0 || m_nLunch2 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nLunch3 < 0 || m_nLunch3 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nLunch4 < 0 || m_nLunch4 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nLateSnack1 < 0 || m_nLateSnack1 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nLateSnack2 < 0 || m_nLateSnack2 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nLateSnack3 < 0 || m_nLateSnack3 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nLateSnack4 < 0 || m_nLateSnack4 > MAX_PRICE)
	{
		return FALSE;
	}

	if(m_nSnack1 < 0 || m_nSnack1 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nSnack2 < 0 || m_nSnack2 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nSnack3 < 0 || m_nSnack3 > MAX_PRICE)
	{
		return FALSE;
	}
	
	if(m_nSnack4 < 0 || m_nSnack4 > MAX_PRICE)
	{
		return FALSE;
	}

	return TRUE;
}

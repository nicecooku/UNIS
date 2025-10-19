// SetSDSIBoxAlarmDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetSDSIBoxAlarmDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

char g_cbContents[2][32] ={"활성","비활성"};
CPtrList g_ptrAlarmStatusList;
/////////////////////////////////////////////////////////////////////////////
// CSetSDSIBoxAlarmDlg dialog


CSetSDSIBoxAlarmDlg::CSetSDSIBoxAlarmDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetSDSIBoxAlarmDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetSDSIBoxAlarmDlg)
	m_cbEight = 0;
	m_strMsg = _T("");
	m_cbEighteen =0;
	m_cbEleven = 0;
	m_cbFifteen = 0;
	m_cbFive =0;
	m_cbFour = 0;
	m_cbFourteen =0;
	m_cbNine =0;
	m_cbNineteen =0;
	m_cbOne =0;
	m_cbSeven =0;
	m_cbSeventeen =0;
	m_cbSix = 0;
	m_cbSixteen = 0;
	m_cbTen =0;
	m_cbThirteen =0;
	m_cbThree = 0;
	m_cbTwelve = 0;
	m_cbTwenty = 0;
	m_cbTwentyOne =0;
	m_cbTwentyThree =0;
	m_cbTwentyTwo =0;
	m_cbTwo = 0;
	m_cbZero = 0;
	//}}AFX_DATA_INIT
}


void CSetSDSIBoxAlarmDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	
	//{{AFX_DATA_MAP(CSetSDSIBoxAlarmDlg)
	DDX_Control(pDX, IDC_LC_IBOX, m_lcSetAlarm);
	DDX_CBIndex(pDX, IDC_CB_EIGHT, m_cbEight);
	DDX_Text(pDX, IDC_ST_MSG, m_strMsg);
	DDX_CBIndex(pDX, IDC_CB_EIGHTEEN, m_cbEighteen);
	DDX_CBIndex(pDX, IDC_CB_ELEVEN, m_cbEleven);
	DDX_CBIndex(pDX, IDC_CB_FIFTEEN, m_cbFifteen);
	DDX_CBIndex(pDX, IDC_CB_FIVE, m_cbFive);
	DDX_CBIndex(pDX, IDC_CB_FOUR, m_cbFour);
	DDX_CBIndex(pDX, IDC_CB_FOURTEEN, m_cbFourteen);
	DDX_CBIndex(pDX, IDC_CB_NINE, m_cbNine);
	DDX_CBIndex(pDX, IDC_CB_NINETEEN, m_cbNineteen);
	DDX_CBIndex(pDX, IDC_CB_ONE, m_cbOne);
	DDX_CBIndex(pDX, IDC_CB_SEVEN, m_cbSeven);
	DDX_CBIndex(pDX, IDC_CB_SEVENTEEN, m_cbSeventeen);
	DDX_CBIndex(pDX, IDC_CB_SIX, m_cbSix);
	DDX_CBIndex(pDX, IDC_CB_SIXTEEN, m_cbSixteen);
	DDX_CBIndex(pDX, IDC_CB_TEN, m_cbTen);
	DDX_CBIndex(pDX, IDC_CB_THIRTEEN, m_cbThirteen);
	DDX_CBIndex(pDX, IDC_CB_THREE, m_cbThree);
	DDX_CBIndex(pDX, IDC_CB_TWELVE, m_cbTwelve);
	DDX_CBIndex(pDX, IDC_CB_TWENTY, m_cbTwenty);
	DDX_CBIndex(pDX, IDC_CB_TWENTYONE, m_cbTwentyOne);
	DDX_CBIndex(pDX, IDC_CB_TWENTYTHREE, m_cbTwentyThree);
	DDX_CBIndex(pDX, IDC_CB_TWENTYTWO, m_cbTwentyTwo);
	DDX_CBIndex(pDX, IDC_CB_TWO, m_cbTwo);
	DDX_CBIndex(pDX, IDC_CB_ZERO, m_cbZero);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetSDSIBoxAlarmDlg, CDialog)
	//{{AFX_MSG_MAP(CSetSDSIBoxAlarmDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetSDSIBoxAlarmDlg message handlers

BOOL CSetSDSIBoxAlarmDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	InitSchedule();
	InitTerminalList();
	
	m_strMsg=_T("설정값을 적용하실려면 적용 버튼을 클릭하세요");	

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetSDSIBoxAlarmDlg::OnBtClose() 
{
	// TODO: Add your control notification handler code here
	g_ptrAlarmStatusList.RemoveAll();
	CDialog::OnCancel();
}

void CSetSDSIBoxAlarmDlg::OnBtApply() 
{
	// TODO: Add your control notification handler code here
	BYTE	retVal;
	int d_Index=-1; long len;
	int d_Zero=((CComboBox*)GetDlgItem(IDC_CB_ZERO))->GetCurSel();	
	int d_One=((CComboBox*)GetDlgItem(IDC_CB_ONE))->GetCurSel();
	int d_Two=((CComboBox*)GetDlgItem(IDC_CB_TWO))->GetCurSel();
	int d_Three=((CComboBox*)GetDlgItem(IDC_CB_THREE))->GetCurSel();
	int d_Four=((CComboBox*)GetDlgItem(IDC_CB_FOUR))->GetCurSel();
	int d_Five=((CComboBox*)GetDlgItem(IDC_CB_FIVE))->GetCurSel();
	int d_Six=((CComboBox*)GetDlgItem(IDC_CB_SIX))->GetCurSel();
	int d_Seven=((CComboBox*)GetDlgItem(IDC_CB_SEVEN))->GetCurSel();
	int d_Eight=((CComboBox*)GetDlgItem(IDC_CB_EIGHT))->GetCurSel();
	int d_Nine=((CComboBox*)GetDlgItem(IDC_CB_NINE))->GetCurSel();
	int d_Ten=((CComboBox*)GetDlgItem(IDC_CB_TEN))->GetCurSel();
	int d_Eleven=((CComboBox*)GetDlgItem(IDC_CB_ELEVEN))->GetCurSel();
	int d_Twelve=((CComboBox*)GetDlgItem(IDC_CB_TWELVE))->GetCurSel();
	int d_Thirteen=((CComboBox*)GetDlgItem(IDC_CB_THIRTEEN))->GetCurSel();
	int d_Fourteen=((CComboBox*)GetDlgItem(IDC_CB_FOURTEEN))->GetCurSel();
	int d_Fifteen=((CComboBox*)GetDlgItem(IDC_CB_FIFTEEN))->GetCurSel();
	int d_Sixteen=((CComboBox*)GetDlgItem(IDC_CB_SIXTEEN))->GetCurSel();
	int d_Seventeen=((CComboBox*)GetDlgItem(IDC_CB_SEVENTEEN))->GetCurSel();
	int d_Eighteen=((CComboBox*)GetDlgItem(IDC_CB_EIGHTEEN))->GetCurSel();
	int d_Nineteen=((CComboBox*)GetDlgItem(IDC_CB_NINETEEN))->GetCurSel();
	int d_Twenty=((CComboBox*)GetDlgItem(IDC_CB_TWENTY))->GetCurSel();
	int d_TwentyOne=((CComboBox*)GetDlgItem(IDC_CB_TWENTYONE))->GetCurSel();
	int d_TwentyTwo=((CComboBox*)GetDlgItem(IDC_CB_TWENTYTWO))->GetCurSel();
	int d_TwentyThree=((CComboBox*)GetDlgItem(IDC_CB_TWENTYTHREE))->GetCurSel();
	//((CComboBox*)GetDlgItem(IDC_CB_ZERO))->SetCurSel(2);

	CString strQ="where L_Idex=1";
	retVal = theApp.udb.dbRecordRead("tAlarmSchedule", 1,strQ,
						"L_Idex", COL_LONG, &d_Index, sizeof(LONG),&len);
	if(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbRecordUpdate("tAlarmSchedule", 25,strQ,
				"L_Idex", COL_LONG, &d_Index, sizeof(LONG),
				"L_Zero", COL_LONG, &d_Zero, sizeof(LONG),
				"L_One", COL_LONG, &d_One, sizeof(LONG),
				"L_Two", COL_LONG, &d_Two, sizeof(LONG),
				"L_Three", COL_LONG, &d_Three, sizeof(LONG),
				"L_Four", COL_LONG, &d_Four, sizeof(LONG),
				"L_Five", COL_LONG, &d_Five, sizeof(LONG),
				"L_Six", COL_LONG, &d_Six, sizeof(LONG),
				"L_Seven", COL_LONG, &d_Seven, sizeof(LONG),
				"L_Eight", COL_LONG, &d_Eight, sizeof(LONG),
				"L_Nine", COL_LONG, &d_Nine, sizeof(LONG),
				"L_Ten", COL_LONG, &d_Ten, sizeof(LONG),
				"L_Eleven", COL_LONG, &d_Eleven, sizeof(LONG),
				"L_Twelve", COL_LONG, &d_Twelve, sizeof(LONG),
				"L_Thirteen", COL_LONG, &d_Thirteen, sizeof(LONG),
				"L_FourTeen", COL_LONG, &d_Fourteen, sizeof(LONG),
				"L_Fifteen", COL_LONG, &d_Fifteen, sizeof(LONG),
				"L_Sixteen", COL_LONG, &d_Sixteen, sizeof(LONG),
				"L_Seventeen", COL_LONG, &d_Seventeen, sizeof(LONG),
				"L_Eighteen", COL_LONG, &d_Eighteen, sizeof(LONG),
				"L_Nineteen", COL_LONG, &d_Nineteen, sizeof(LONG),
				"L_Twenty", COL_LONG, &d_Twenty, sizeof(LONG),
				"L_TwentyOne", COL_LONG, &d_TwentyOne, sizeof(LONG),
				"L_TwentyTwo", COL_LONG, &d_TwentyTwo, sizeof(LONG),
				"L_TwentyThree", COL_LONG, &d_TwentyThree, sizeof(LONG));	

	}
	else if(retVal == RSP_NODATA)
	{
		strQ=_T("");
		d_Index=1;
		retVal = theApp.udb.dbRecordWrite("tAlarmSchedule", 25,
					"L_Idex", COL_LONG, &d_Index, sizeof(LONG),
					"L_Zero", COL_LONG, &d_Zero, sizeof(LONG),
					"L_One", COL_LONG, &d_One, sizeof(LONG),
					"L_Two", COL_LONG, &d_Two, sizeof(LONG),
					"L_Three", COL_LONG, &d_Three, sizeof(LONG),
					"L_Four", COL_LONG, &d_Four, sizeof(LONG),
					"L_Five", COL_LONG, &d_Five, sizeof(LONG),
					"L_Six", COL_LONG, &d_Six, sizeof(LONG),
					"L_Seven", COL_LONG, &d_Seven, sizeof(LONG),
					"L_Eight", COL_LONG, &d_Eight, sizeof(LONG),
					"L_Nine", COL_LONG, &d_Nine, sizeof(LONG),
					"L_Ten", COL_LONG, &d_Ten, sizeof(LONG),
					"L_Eleven", COL_LONG, &d_Eleven, sizeof(LONG),
					"L_Twelve", COL_LONG, &d_Twelve, sizeof(LONG),
					"L_Thirteen", COL_LONG, &d_Thirteen, sizeof(LONG),
					"L_FourTeen", COL_LONG, &d_Fourteen, sizeof(LONG),
					"L_Fifteen", COL_LONG, &d_Fifteen, sizeof(LONG),
					"L_Sixteen", COL_LONG, &d_Sixteen, sizeof(LONG),
					"L_Seventeen", COL_LONG, &d_Seventeen, sizeof(LONG),
					"L_Eighteen", COL_LONG, &d_Eighteen, sizeof(LONG),
					"L_Nineteen", COL_LONG, &d_Nineteen, sizeof(LONG),
					"L_Twenty", COL_LONG, &d_Twenty, sizeof(LONG),
					"L_TwentyOne", COL_LONG, &d_TwentyOne, sizeof(LONG),
					"L_TwentyTwo", COL_LONG, &d_TwentyTwo, sizeof(LONG),
					"L_TwentyThree", COL_LONG, &d_TwentyThree, sizeof(LONG));	
	}


	int nCount = m_lcSetAlarm.GetItemCount();
	CString strTerminalID, strAlarmStatus, strAlarmNo;
	for(int nItem=0; nItem < nCount; nItem++) 
	{		
		strTerminalID = m_lcSetAlarm.GetItemText(nItem, 0);
		strAlarmStatus = m_lcSetAlarm.GetItemText(nItem, 2);
		strAlarmNo = m_lcSetAlarm.GetItemText(nItem, 3);
		
		long d_AlarmStatus;
		if(strAlarmStatus=="활성")
			d_AlarmStatus=1;
		else if(strAlarmStatus=="비활성")
			d_AlarmStatus=0;
		
		
		
		strQ.Format("where L_ID=%d",atoi(strTerminalID)); 
		retVal = theApp.udb.dbRecordUpdate("tTerminal", 2,strQ,
			"L_AlarmStatus", COL_LONG, &d_AlarmStatus, sizeof(LONG),
			"C_AlarmNo", COL_CHAR, strAlarmNo, sizeof strAlarmNo);

		PK_SDS_IBOX_CONFIG iboxConfig; memset(&iboxConfig, 0, sizeof(PK_SDS_IBOX_CONFIG));
		iboxConfig.AlarmInfo.AlarmStatus=d_AlarmStatus;
		//iboxConfig.AlarmInfo.AlarmNo=strAlarmNo; //음성번호 넣기

		iboxConfig.AlarmInfo.Zero= d_Zero;		
		iboxConfig.AlarmInfo.One= d_One;
		iboxConfig.AlarmInfo.Two= d_Two;
		iboxConfig.AlarmInfo.Three= d_Three;
		iboxConfig.AlarmInfo.Four= d_Four;
		iboxConfig.AlarmInfo.Five= d_Five;
		iboxConfig.AlarmInfo.Six= d_Six;
		iboxConfig.AlarmInfo.Seven= d_Seven;
		iboxConfig.AlarmInfo.Eight= d_Eight;
		iboxConfig.AlarmInfo.Nine= d_Nine;
		iboxConfig.AlarmInfo.Ten= d_Ten;
		iboxConfig.AlarmInfo.Eleven= d_Eleven;
		iboxConfig.AlarmInfo.Twelve= d_Twelve;
		iboxConfig.AlarmInfo.Thirteen= d_Thirteen;
		iboxConfig.AlarmInfo.Fourteen= d_Fourteen;
		iboxConfig.AlarmInfo.Fifteen= d_Fifteen;
		iboxConfig.AlarmInfo.Sixteen= d_Sixteen;
		iboxConfig.AlarmInfo.Seventeen= d_Seventeen;
		iboxConfig.AlarmInfo.Eighteen= d_Eighteen;
		iboxConfig.AlarmInfo.Nineteen= d_Nineteen;
		iboxConfig.AlarmInfo.Thirteen= d_Twenty;
		iboxConfig.AlarmInfo.TwentyOne= d_TwentyOne;
		iboxConfig.AlarmInfo.TwentyTwo= d_TwentyTwo;
		iboxConfig.AlarmInfo.TwentyThree= d_TwentyThree;
	
	SetIBoxConfig(&iboxConfig,atoi(strTerminalID));
	}
}

void CSetSDSIBoxAlarmDlg::InitSchedule()
{
	CString comboList[4];
	comboList[0]="무반응";
	comboList[1]="음성";
	comboList[2]="경광등";
	comboList[3]="음성+경광등";
	for(int comi=0;comi<4;comi++)
	{
		((CComboBox*)GetDlgItem(IDC_CB_ZERO))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_ONE))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TWO))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_THREE))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_FOUR))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_FIVE))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_SIX))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_SEVEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_EIGHT))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_NINE))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_ELEVEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TWELVE))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_THIRTEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_FOURTEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_FIFTEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_SIXTEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_SEVENTEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_EIGHTEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_NINETEEN))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTY))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTYONE))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTYTWO))->AddString(comboList[comi]);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTYTHREE))->AddString(comboList[comi]);
	}

	((CEdit*)GetDlgItem(IDC_ED_ONE1))->SetWindowText(_T("00:00"));
	((CEdit*)GetDlgItem(IDC_ED_ONE2))->SetWindowText(_T("00:59"));
	((CEdit*)GetDlgItem(IDC_ED_TWO1))->SetWindowText(_T("01:00"));
	((CEdit*)GetDlgItem(IDC_ED_TWO2))->SetWindowText(_T("01:59"));
	((CEdit*)GetDlgItem(IDC_ED_THREE1))->SetWindowText(_T("02:00"));
	((CEdit*)GetDlgItem(IDC_ED_THREE2))->SetWindowText(_T("02:59"));
	((CEdit*)GetDlgItem(IDC_ED_FOUR1))->SetWindowText(_T("03:00"));
	((CEdit*)GetDlgItem(IDC_ED_FOUR2))->SetWindowText(_T("03:59"));
	((CEdit*)GetDlgItem(IDC_ED_FIVE1))->SetWindowText(_T("04:00"));
	((CEdit*)GetDlgItem(IDC_ED_FIVE2))->SetWindowText(_T("04:59"));
	((CEdit*)GetDlgItem(IDC_ED_SIX1))->SetWindowText(_T("05:00"));
	((CEdit*)GetDlgItem(IDC_ED_SIX2))->SetWindowText(_T("05:59"));
	((CEdit*)GetDlgItem(IDC_ED_SEVEN1))->SetWindowText(_T("06:00"));
	((CEdit*)GetDlgItem(IDC_ED_SEVEN2))->SetWindowText(_T("06:59"));
	((CEdit*)GetDlgItem(IDC_ED_EIGHT1))->SetWindowText(_T("07:00"));
	((CEdit*)GetDlgItem(IDC_ED_EIGHT2))->SetWindowText(_T("07:59"));
	((CEdit*)GetDlgItem(IDC_ED_NINE1))->SetWindowText(_T("08:00"));
	((CEdit*)GetDlgItem(IDC_ED_NINE2))->SetWindowText(_T("08:59"));
	((CEdit*)GetDlgItem(IDC_ED_TEN1))->SetWindowText(_T("09:00"));
	((CEdit*)GetDlgItem(IDC_ED_TEN2))->SetWindowText(_T("09:59"));
	((CEdit*)GetDlgItem(IDC_ED_ELEVEN1))->SetWindowText(_T("10:00"));
	((CEdit*)GetDlgItem(IDC_ED_ELEVEN2))->SetWindowText(_T("10:59"));
	((CEdit*)GetDlgItem(IDC_ED_TWELVE1))->SetWindowText(_T("11:00"));
	((CEdit*)GetDlgItem(IDC_ED_TWELVE2))->SetWindowText(_T("11:59"));
	
	((CEdit*)GetDlgItem(IDC_ED_ONE3))->SetWindowText(_T("12:00"));
	((CEdit*)GetDlgItem(IDC_ED_ONE4))->SetWindowText(_T("12:59"));
	((CEdit*)GetDlgItem(IDC_ED_TWO3))->SetWindowText(_T("13:00"));
	((CEdit*)GetDlgItem(IDC_ED_TWO4))->SetWindowText(_T("13:59"));
	((CEdit*)GetDlgItem(IDC_ED_THREE3))->SetWindowText(_T("14:00"));
	((CEdit*)GetDlgItem(IDC_ED_THREE4))->SetWindowText(_T("14:59"));
	((CEdit*)GetDlgItem(IDC_ED_FOUR3))->SetWindowText(_T("15:00"));
	((CEdit*)GetDlgItem(IDC_ED_FOUR4))->SetWindowText(_T("15:59"));
	((CEdit*)GetDlgItem(IDC_ED_FIVE3))->SetWindowText(_T("16:00"));
	((CEdit*)GetDlgItem(IDC_ED_FIVE4))->SetWindowText(_T("16:59"));
	((CEdit*)GetDlgItem(IDC_ED_SIX3))->SetWindowText(_T("17:00"));
	((CEdit*)GetDlgItem(IDC_ED_SIX4))->SetWindowText(_T("17:59"));
	((CEdit*)GetDlgItem(IDC_ED_SEVEN3))->SetWindowText(_T("18:00"));
	((CEdit*)GetDlgItem(IDC_ED_SEVEN4))->SetWindowText(_T("18:59"));
	((CEdit*)GetDlgItem(IDC_ED_EIGHT3))->SetWindowText(_T("19:00"));
	((CEdit*)GetDlgItem(IDC_ED_EIGHT4))->SetWindowText(_T("19:59"));
	((CEdit*)GetDlgItem(IDC_ED_NINE3))->SetWindowText(_T("20:00"));
	((CEdit*)GetDlgItem(IDC_ED_NINE4))->SetWindowText(_T("20:59"));
	((CEdit*)GetDlgItem(IDC_ED_TEN3))->SetWindowText(_T("21:00"));
	((CEdit*)GetDlgItem(IDC_ED_TEN4))->SetWindowText(_T("21:59"));
	((CEdit*)GetDlgItem(IDC_ED_ELEVEN3))->SetWindowText(_T("22:00"));
	((CEdit*)GetDlgItem(IDC_ED_ELEVEN4))->SetWindowText(_T("22:59"));
	((CEdit*)GetDlgItem(IDC_ED_TWELVE3))->SetWindowText(_T("23:00"));
	((CEdit*)GetDlgItem(IDC_ED_TWELVE4))->SetWindowText(_T("23:59"));

	// 디비에서 설정값 불러 온다.
	BYTE	retVal;
	int d_Zero;		
	int d_One;
	int d_Two;
	int d_Three;
	int d_Four;
	int d_Five;
	int d_Six;
	int d_Seven;
	int d_Eight;
	int d_Nine;
	int d_Ten;
	int d_Eleven;
	int d_Twelve;
	int d_Thirteen;
	int d_Fourteen;
	int d_Fifteen;
	int d_Sixteen;
	int d_Seventeen;
	int d_Eighteen;
	int d_Nineteen;
	int d_Twenty;
	int d_TwentyOne;
	int d_TwentyTwo;
	int d_TwentyThree;
	long len;


	CString strQ=_T("");
	retVal = theApp.udb.dbRecordRead("tAlarmSchedule", 24,strQ,
						"L_Zero", COL_LONG, &d_Zero, sizeof(LONG),&len,
						"L_One", COL_LONG, &d_One, sizeof(LONG),&len,
						"L_Two", COL_LONG, &d_Two, sizeof(LONG),&len,
						"L_Three", COL_LONG, &d_Three, sizeof(LONG),&len,
						"L_Four", COL_LONG, &d_Four, sizeof(LONG),&len,
						"L_Five", COL_LONG, &d_Five, sizeof(LONG),&len,
						"L_Six", COL_LONG, &d_Six, sizeof(LONG),&len,
						"L_Seven", COL_LONG, &d_Seven, sizeof(LONG),&len,
						"L_Eight", COL_LONG, &d_Eight, sizeof(LONG),&len,
						"L_Nine", COL_LONG, &d_Nine, sizeof(LONG),&len,
						"L_Ten", COL_LONG, &d_Ten, sizeof(LONG),&len,
						"L_Eleven", COL_LONG, &d_Eleven, sizeof(LONG),&len,
						"L_Twelve", COL_LONG, &d_Twelve, sizeof(LONG),&len,
						"L_Thirteen", COL_LONG, &d_Thirteen, sizeof(LONG),&len,
						"L_FourTeen", COL_LONG, &d_Fourteen, sizeof(LONG),&len,
						"L_Fifteen", COL_LONG, &d_Fifteen, sizeof(LONG),&len,
						"L_Sixteen", COL_LONG, &d_Sixteen, sizeof(LONG),&len,
						"L_Seventeen", COL_LONG, &d_Seventeen, sizeof(LONG),&len,
						"L_Eighteen", COL_LONG, &d_Eighteen, sizeof(LONG),&len,
						"L_Nineteen", COL_LONG, &d_Nineteen, sizeof(LONG),&len,
						"L_Twenty", COL_LONG, &d_Twenty, sizeof(LONG),&len,
						"L_TwentyOne", COL_LONG, &d_TwentyOne, sizeof(LONG),&len,
						"L_TwentyTwo", COL_LONG, &d_TwentyTwo, sizeof(LONG),&len,
						"L_TwentyThree", COL_LONG, &d_TwentyThree, sizeof(LONG),&len);
	if(retVal == RSP_OK)
	{
		((CComboBox*)GetDlgItem(IDC_CB_ZERO))->SetCurSel(d_Zero);
		((CComboBox*)GetDlgItem(IDC_CB_ONE))->SetCurSel(d_One);
		((CComboBox*)GetDlgItem(IDC_CB_TWO))->SetCurSel(d_Two);
		((CComboBox*)GetDlgItem(IDC_CB_THREE))->SetCurSel(d_Three);
		((CComboBox*)GetDlgItem(IDC_CB_FOUR))->SetCurSel(d_Four);
		((CComboBox*)GetDlgItem(IDC_CB_FIVE))->SetCurSel(d_Five);
		((CComboBox*)GetDlgItem(IDC_CB_SIX))->SetCurSel(d_Six);
		((CComboBox*)GetDlgItem(IDC_CB_SEVEN))->SetCurSel(d_Seven);
		((CComboBox*)GetDlgItem(IDC_CB_EIGHT))->SetCurSel(d_Eight);
		((CComboBox*)GetDlgItem(IDC_CB_NINE))->SetCurSel(d_Nine);
		((CComboBox*)GetDlgItem(IDC_CB_TEN))->SetCurSel(d_Ten);
		((CComboBox*)GetDlgItem(IDC_CB_ELEVEN))->SetCurSel(d_Eleven);
		((CComboBox*)GetDlgItem(IDC_CB_TWELVE))->SetCurSel(d_Twelve);
		((CComboBox*)GetDlgItem(IDC_CB_THIRTEEN))->SetCurSel(d_Thirteen);
		((CComboBox*)GetDlgItem(IDC_CB_FOURTEEN))->SetCurSel(d_Fourteen);
		((CComboBox*)GetDlgItem(IDC_CB_FIFTEEN))->SetCurSel(d_Fifteen);
		((CComboBox*)GetDlgItem(IDC_CB_SIXTEEN))->SetCurSel(d_Sixteen);
		((CComboBox*)GetDlgItem(IDC_CB_SEVENTEEN))->SetCurSel(d_Seventeen);
		((CComboBox*)GetDlgItem(IDC_CB_EIGHTEEN))->SetCurSel(d_Eighteen);
		((CComboBox*)GetDlgItem(IDC_CB_NINETEEN))->SetCurSel(d_Nineteen);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTY))->SetCurSel(d_Twenty);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTYONE))->SetCurSel(d_TwentyOne);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTYTWO))->SetCurSel(d_TwentyTwo);
		((CComboBox*)GetDlgItem(IDC_CB_TWENTYTHREE))->SetCurSel(d_TwentyThree);

/*	m_cbZero;		
	m_cbOne;
	m_cbTwo;
	m_cbThree;
	m_cbFour;
	m_cbFive;
	m_cbSix;
	m_cbSeven;
	m_cbEight;
	m_cbNine;
	m_cbTen;
	m_cbEleven;
	m_cbTwelve;
	m_cbThirteen;
	m_cbFourteen;
	m_cbFifteen;
	m_cbSixteen;
	m_cbSeventeen;
	m_cbEighteen;
	m_cbNineteen;
	m_cbTwenty;
	m_cbTwentyOne;
	m_cbTwentyTwo;
	m_cbTwentyThree;
	int d_Zero;		
	int d_One;
	int d_Two;
	int d_Three;
	int d_Four;
	int d_Five;
	int d_Six;
	int d_Seven;
	int d_Eight;
	int d_Nine;
	int d_Ten;
	int d_Eleven;
	int d_Twelve;
	int d_Thirteen;
	int d_Fourteen;
	int d_Fifteen;
	int d_Sixteen;
	int d_Seventeen;
	int d_Eighteen;
	int d_Nineteen;
	int d_Twenty;
	int d_TwentyOne;
	int d_TwentyTwo;
	int d_TwentyThree;*/
	}
}

void CSetSDSIBoxAlarmDlg::InitTerminalList()
{
	m_lcSetAlarm.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcSetAlarm.InsertColumn(0, "단말기ID", LVCFMT_LEFT, 0);
	m_lcSetAlarm.InsertColumn(1, "단말기 위치", LVCFMT_LEFT, 80);
	m_lcSetAlarm.InsertColumn(2, "알람 상태", LVCFMT_CENTER, 100);
	m_lcSetAlarm.InsertColumn(3, "출력 음성", LVCFMT_CENTER, 60);
	m_lcSetAlarm.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_LEFT, 150);
	m_lcSetAlarm.SetRowHeight(15);

	 
	for(int i = 0; i < 5; i ++)
	{
		g_ptrAlarmStatusList.AddTail(g_cbContents[i]);
	}
	m_lcSetAlarm.p_cbContents = &g_ptrAlarmStatusList;
	m_lcSetAlarm.nEditLimitText = 4;
	m_lcSetAlarm.strDefault="0.무반응";//.Format("%s : %s", NONE_DEFINED2, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));

	BYTE	retVal;
	long d_TerminalID;					long l_ID;
	char d_Name[SIZE_NAME+1]={0,};		long l_name;
	char d_IPAddr[SIZE_IPADDR+1]={0,};	long l_ipAddr;
	long d_AlarmStatus;					long l_AlarmStatus;
	char d_AlarmNo[11]={0,};			long l_AlarmNo;
	int idx=0;
	CString strQuery;
	strQuery.Format("where L_FnWork = 1");
	retVal = theApp.udb.dbFetchRead("tTerminal", 5, strQuery,
					"L_ID",COL_LONG,&d_TerminalID,sizeof(LONG),&l_ID,
					"C_Name", COL_CHAR, d_Name, sizeof d_Name, &l_name,
					"C_IPAddr", COL_CHAR, d_IPAddr, sizeof d_IPAddr, &l_ipAddr,
					"L_AlarmStatus",COL_LONG,&d_AlarmStatus,sizeof(LONG),&l_AlarmStatus,
					"C_AlarmNo",COL_CHAR,d_AlarmNo,sizeof d_AlarmNo,&l_AlarmNo);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			CString str; str.Format("%d",d_TerminalID);
			m_lcSetAlarm.InsertItem(idx, str);
			m_lcSetAlarm.ActiveListColumnWindow(2,1);
			m_lcSetAlarm.SetItemText(idx, 1, d_Name);
			
			if(d_AlarmStatus==1)
				m_lcSetAlarm.SetItemText(idx, 2, "활성");
			else if(d_AlarmStatus==0)
				m_lcSetAlarm.SetItemText(idx, 2, "비활성");
				
			m_lcSetAlarm.SetItemText(idx, 3, d_AlarmNo);
			m_lcSetAlarm.SetItemText(idx, 4, d_IPAddr);
		}
		idx++;
	}
	theApp.udb.dbFetchEnd();

	//ptrList.RemoveAll();
}

void CSetSDSIBoxAlarmDlg::SetIBoxConfig(PK_SDS_IBOX_CONFIG* pKeyInfo,long nTerminalID)
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_SDS_IBOX_INFO;
	bh.ClientID = sc.cid;
	bh.TerminalID = nTerminalID;
	bh.Param3[0] = 0x01; // Set
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = sizeof(PK_SDS_IBOX_CONFIG);
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)pKeyInfo, sizeof(PK_SDS_IBOX_CONFIG));
	
	theApp.m_pSocket->Send(&bh, LEN_HEADER);
	theApp.m_pSocket->Send(pKeyInfo, sizeof(PK_SDS_IBOX_CONFIG));

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);

}
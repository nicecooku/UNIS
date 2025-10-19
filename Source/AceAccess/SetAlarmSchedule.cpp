// SetAlarmSchedule.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetAlarmSchedule.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


char g_strActivityArr[2][32] ={"Disable","Enable"};
char g_strOperationArr[4][32] ={"무반응","음성","경광등","음성+경광등"};

char g_strAlarmTypeList[42][100] ={"반출입이 승인되지 않은 노트북입니다",
							"반출이 승인되지 않은 노트북입니다",
							"반출 승인되지 않은 노트북입니다",
							"반출입이 승인되지 않은 노트북입니다. 확인바랍니다",
							"반출이 승인되지 않은 노트북입니다. 확인바랍니다",
							"반출 승인되지 않은 노트북입니다. 확인바랍니다 ",
							"미승인 노트북 반출입니다",
							"미승인 노트북 반출입입니다",
							"미승인 반출입니다",
							"미승인 반출입입니다",
							"노트북 반출입 위반입니다",
							"노트북 반출 위반입니다",
							"노트북 반출신청을 해주세요",
							"노트북무단반출입",
							"노트북 무단반출 ",
							"노트북 반출 신청이 안되었습니다",
							"노트북이 정상 반출입 되었습니다",
							"노트북이 정상 반출 되었습니다",
							"노트북 정상 반출입이 확인 되었습니다",
							"노트북 정상 반출이 확인 되었습니다", //20
							"노트북 정상 반출입입니다",
							"노트북 정상 반출입니다",
							"노트북정상반출입",
							"노트북 정상반출 ",
							"정상반출 ",
							"정상입니다",
							"승인되었습니다",
							"정상 반출입니다",
							"승인된 반출입니다",
							"출입인증을 해주시기바랍니다", //30
							"출입증을 찍어주세요",
							"출입위반입니다",
							"출입방법위반입니다",
							"정상 출입을 해주세요",
							"무단출입입니다",
							"무단출입",
							"출입증을 태그해 주세요",
							"출입확인 해주세요",
							"출입위반입니다. 출입증을 태그해 주세요",
							"출입위반입니다. 사원증을 태그해 주세요"};
CPtrList g_ptrActivity;
CPtrList g_ptrOperation;
CPtrList g_ptrOutput;

/////////////////////////////////////////////////////////////////////////////
// CSetAlarmSchedule dialog


CSetAlarmSchedule::CSetAlarmSchedule(CWnd* pParent /*=NULL*/)
	: CDialog(CSetAlarmSchedule::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetAlarmSchedule)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	memset(&m_iBoxConfig, 0, sizeof(PK_SDS_IBOX_CONFIG));
}


void CSetAlarmSchedule::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetAlarmSchedule)
	DDX_Control(pDX, IDC_ST_MSG, m_ctlMsg);
	DDX_Control(pDX, IDC_LC_SCHEDULE, m_lcSchedule);
	DDX_Control(pDX, IDC_LC_IBOX, m_lcIBox);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetAlarmSchedule, CDialog)
	//{{AFX_MSG_MAP(CSetAlarmSchedule)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_WM_CTLCOLOR()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetAlarmSchedule message handlers
LRESULT CSetAlarmSchedule::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER	bh;
	CString strMsg;

	memcpy(&bh, (BYTE*)rcvBuf, LEN_HEADER);
	UpdateData(TRUE);
	
	int nCount = m_lcIBox.GetItemCount();
			CString strTerminalID; strTerminalID.Format("%d",bh.TerminalID);
			for(int idx=0;idx<nCount;idx++)
			{
				if(strcmp(m_lcIBox.GetItemText(idx, 0),strTerminalID)==0)					
					break;
			}
	switch(bh.Command)
	{
		case CMD_SDS_IBOX_INFO:
			KillTimer(bh.TerminalID);

			if(bh.ErrorCode[0] == '0')
			{
				//strMsg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				//m_ctlMsg.SetWindowText(strMsg);
			
				// 상태 표시
				m_lcIBox.SetItemText(idx, 5, "성공");
			}
			else
			{
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				strMsg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				//m_ctlMsg.SetWindowText(strMsg);
				
				m_lcIBox.SetItemText(idx, 5, strMsg);
				return 0;
			}

			break;
	}

	return 0;
}

void CSetAlarmSchedule::OnDestroy() 
{
	CDialog::OnDestroy();
	theApp.pSocket->UnRegisterWnd(m_hWnd);
	
	// TODO: Add your message handler code here
	g_ptrActivity.RemoveAll();
	g_ptrOperation.RemoveAll();
	g_ptrOutput.RemoveAll();
	
}
BOOL CSetAlarmSchedule::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	m_lcSchedule.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcSchedule.InsertColumn(0, "시작", LVCFMT_CENTER, 100);
	m_lcSchedule.InsertColumn(1, "종료", LVCFMT_CENTER, 100);
	m_lcSchedule.InsertColumn(2, "동작", LVCFMT_CENTER, 300);

	m_lcSchedule.SetRowHeight(16);

	theApp.pSocket->RegisterWnd(m_hWnd);

	//g_ptrActivity.AddTail(g_strActivityArr[0]);
	//g_ptrActivity.AddTail(g_strActivityArr[1]);
	for(int i = 0; i < 2; i ++)
	{
		g_ptrActivity.AddTail(g_strActivityArr[i]);
	}

	for(int j = 0; j <40 ; j ++)
	{
		g_ptrOutput.AddTail(g_strAlarmTypeList[j]);
	}

	g_ptrOperation.AddTail(g_strOperationArr[0]);
	g_ptrOperation.AddTail(g_strOperationArr[1]);
	g_ptrOperation.AddTail(g_strOperationArr[2]);
	g_ptrOperation.AddTail(g_strOperationArr[3]);
	
	m_lcSchedule.p_cbContents = &g_ptrOperation;
	
	m_lcIBox.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcIBox.InsertColumn(0, "단말기ID", LVCFMT_CENTER, 0);
	m_lcIBox.InsertColumn(1, "단말기 위치", LVCFMT_CENTER, 100);
	m_lcIBox.InsertColumn(2, "알람 상태", LVCFMT_CENTER, 80);
	m_lcIBox.InsertColumn(3, "출력 음성", LVCFMT_CENTER, 200);
	m_lcIBox.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_LEFT, 120);
	m_lcIBox.InsertColumn(5, "상태", LVCFMT_LEFT, 100);

	m_lcIBox.SetRowHeight(16);


	LoadAlarmSchedule();
	LoadTerminalList();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

BOOL CSetAlarmSchedule::LoadAlarmSchedule() 
{
	long d_StartTime, d_EndTime, d_Operation;
	long len;

	BYTE retVal = theApp.udb.dbFetchRead("tAlarmSchedule", 3, "",
		"L_StartTime", COL_LONG, &d_StartTime,sizeof(LONG), &len,
		"L_EndTime", COL_LONG, &d_EndTime,sizeof(LONG), &len,
		"L_Operation", COL_LONG, &d_Operation,sizeof(LONG), &len);

	if(retVal == RSP_OK) m_lcSchedule.DeleteAllItems();
	
	int nItem = 0;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			CString str;
			str.Format("%04d", d_StartTime); str.Insert(2, ":");
			m_lcSchedule.InsertItem(nItem, str);
			str.Format("%04d", d_EndTime); str.Insert(2, ":");
			m_lcSchedule.SetItemText(nItem, 1, str);
			str.Format("%s", g_strOperationArr[d_Operation]);
			m_lcSchedule.SetItemText(nItem, 2, str);
			nItem ++;
		}
	}
	theApp.udb.dbFetchEnd();

	if(nItem == 0)
	{
		for(int i = 0; i < 24; i ++)
		{
			CString str;
			str.Format("%02d:00", i);
			m_lcSchedule.InsertItem(i, str);
			str.Format("%02d:59", i);
			m_lcSchedule.SetItemText(i, 1, str);
			str.Format("%s", g_strOperationArr[0]);
			m_lcSchedule.SetItemText(i, 2, str);
		}
	}
	return TRUE;
}


BOOL CSetAlarmSchedule::LoadTerminalList() 
{	 
	m_lcIBox.p_cbContents = &g_ptrActivity;
	m_lcIBox.P_cbAlarmListContents=&g_ptrOutput;
	m_lcIBox.nEditLimitText = 4;
	m_lcIBox.strDefault="0.무반응";//.Format("%s : %s", NONE_DEFINED2, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));

	BYTE	retVal;
	long d_TerminalID;					long l_ID;
	char d_Name[SIZE_NAME+1]={0,};		long l_name;
	char d_IPAddr[SIZE_IPADDR+1]={0,};	long l_ipAddr;
	long d_AlarmFlag;					long l_AlarmFlag;
	long d_AlarmType;					long l_AlarmType;
	int idx=0;
	CString strQuery;
	strQuery.Format("where L_FnWork = 1");
	retVal = theApp.udb.dbFetchRead("tTerminal", 5, strQuery,
					"L_ID",COL_LONG,&d_TerminalID,sizeof(LONG),&l_ID,
					"C_Name", COL_CHAR, d_Name, sizeof d_Name, &l_name,
					"C_IPAddr", COL_CHAR, d_IPAddr, sizeof d_IPAddr, &l_ipAddr,
					"L_AlarmFlag",COL_LONG,&d_AlarmFlag,sizeof(LONG),&l_AlarmFlag,
					"L_AlarmType",COL_LONG,&d_AlarmType,sizeof(LONG),&l_AlarmType);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			CString str; str.Format("%d",d_TerminalID);
			m_lcIBox.InsertItem(idx, str);
			m_lcIBox.ActiveListColumnWindow(2,1);
			m_lcIBox.SetItemText(idx, 1, d_Name);
			
			if(d_AlarmFlag==1)
				m_lcIBox.SetItemText(idx, 2, "Enable");
			else
				m_lcIBox.SetItemText(idx, 2, "Disable");
				
			m_lcIBox.SetItemText(idx, 3, g_strAlarmTypeList[d_AlarmType-1]);
			m_lcIBox.SetItemText(idx, 4, d_IPAddr);
		}
		if(retVal == RSP_ERROR) break;

		idx++;
	}
	theApp.udb.dbFetchEnd();
	
	if(retVal == RSP_ERROR)
	{
		return FALSE;
	}

	return TRUE;
}
void CSetAlarmSchedule::OnBtApply() 
{
	// TODO: Add your control notification handler code here
	SaveAlarmSchedule();

	SendAlarmSchedule();
	m_ctlMsg.SetWindowText("작업 완료 !!!");
}

BOOL CSetAlarmSchedule::SaveAlarmSchedule() 
{
	memset(&m_iBoxConfig, 0, sizeof(PK_SDS_IBOX_CONFIG));

	theApp.udb.dbExecuteQuery("delete from tAlarmSchedule");

	long d_StartTime, d_EndTime, d_Operation;
	BYTE retVal;

	for(int i = 0; i < 24; i ++)
	{
		CString str;
		str = m_lcSchedule.GetItemText(i, 0); str.Remove(':'); d_StartTime = atoi(str);
		str = m_lcSchedule.GetItemText(i, 1); str.Remove(':'); d_EndTime = atoi(str);
		str = m_lcSchedule.GetItemText(i, 2); 
		for(int j = 0; j < 4; j ++)
		{
			if(strcmp(g_strOperationArr[j], str) == 0) 
			{
				d_Operation = j; break;
			}
		}

		retVal = theApp.udb.dbRecordWrite("tAlarmSchedule", 3,
			"L_StartTime", COL_LONG, &d_StartTime, sizeof(LONG),
			"L_EndTime", COL_LONG, &d_EndTime, sizeof(LONG),
			"L_Operation", COL_LONG, &d_Operation, sizeof(LONG));

		if(retVal == RSP_ERROR) break;
		
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].AppName, "SAMSUNG SDS");
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].KeyName, "ALARM ZONE%d", i);
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].KeyValue, "%d", d_Operation);
		m_iBoxConfig.KeyInfoNum ++;
	}

	if(retVal == RSP_ERROR)
	{
		m_ctlMsg.SetWindowText("알람 스케쥴 저장 실패 !!!");
		return FALSE;
	}


	/////////////////////////////////////////////////////////////////////////////


	return TRUE;
}

BOOL CSetAlarmSchedule::SendAlarmSchedule() 
{
	// 각 단말기로 정보 전송
	BYTE retVal;
	int nCount = m_lcIBox.GetItemCount();
	CString strTerminalID, strAlarmStatus, strAlarmType;

	long d_AlarmType = 0;
	long d_AlarmFlag = 0;

	for(int i=0; i < nCount; i++) 
	{		
		strTerminalID = m_lcIBox.GetItemText(i, 0);
		strAlarmStatus = m_lcIBox.GetItemText(i, 2);
		strAlarmType = m_lcIBox.GetItemText(i, 3);

		for(int j = 0; j < 40 ; j ++)
		{
			if(strcmp(strAlarmType, g_strAlarmTypeList[j]) == 0)
			{
				d_AlarmType = j+1;
				break;
			}
		}

		if(j == 41) d_AlarmType = 32;

		if(strAlarmStatus == "Enable")
			d_AlarmFlag=1;
		else if(strAlarmStatus == "Disable")
			d_AlarmFlag=0;
		
		CString strQ;
		strQ.Format("where L_ID=%d",atoi(strTerminalID)); 
	    retVal = theApp.udb.dbRecordUpdate("tTerminal", 2,strQ,
			"L_AlarmFlag", COL_LONG, &d_AlarmFlag, sizeof(LONG),
			"L_AlarmType", COL_LONG, &d_AlarmType, sizeof(LONG));
			
		if(retVal == RSP_ERROR) break;

		// m_iBoxConfig 정보 넣기
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].AppName, "SAMSUNG SDS");
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].KeyName, "ALARM FLAG");
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].KeyValue, "%d", d_AlarmFlag);
		m_iBoxConfig.KeyInfoNum ++;

		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].AppName, "SAMSUNG SDS");
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].KeyName, "ALARM TYPE");
		sprintf(m_iBoxConfig.KeyInfo[m_iBoxConfig.KeyInfoNum].KeyValue, "%d", d_AlarmType);
		m_iBoxConfig.KeyInfoNum ++;
		
		SendIBoxConfigToIBox(&m_iBoxConfig, atoi(strTerminalID));
		m_iBoxConfig.KeyInfoNum = m_iBoxConfig.KeyInfoNum - 2;
	}
	
	if(retVal == RSP_ERROR)
	{
		m_ctlMsg.SetWindowText("단말기 알람 설정 저장 실패 !!!");
		return FALSE;
	}

	return TRUE;
}

void CSetAlarmSchedule::SendIBoxConfigToIBox(PK_SDS_IBOX_CONFIG* pKeyInfo, long nTerminalID)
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
	
	theApp.pSocket->SendPacket(bh, pKeyInfo);

	SetTimer(nTerminalID, TRANS_TIMEOUT/2, NULL);

}

HBRUSH CSetAlarmSchedule::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetAlarmSchedule::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	//if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	bh;
		memset(&bh, 0x00, LEN_HEADER);
		bh.Start = START_MARK;
		bh.Command = CMD_SDS_IBOX_INFO;
		bh.ClientID = m_ClientID;
		bh.TerminalID = nIDEvent;
		bh.Param3[0] = 0x01;	// Set
		memcpy(bh.ErrorCode, "1010", 4); // Server Response TimeOut
		bh.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&bh, LEN_HEADER);
	}		
	CDialog::OnTimer(nIDEvent);
}

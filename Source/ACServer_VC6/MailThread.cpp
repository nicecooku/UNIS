#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "MailThread.h"
#include "Util.h"
#include "User.h"

//hwang: stmp 테스트
#include "../common/SMTP/SMTPSender.h"


extern CMailThread			*g_pMailThread;

CMailThread::CMailThread(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);

	m_br = TRUE;
	Start();
}

CMailThread::~CMailThread()
{
	RemoveAllMailList();
	m_br = FALSE;
	WaitForTermination(5000);

	DeleteCriticalSection(&m_cs);
}

void CMailThread::Run()
{
	while(m_br)
	{
		SendMailProcess();

		if(m_br == FALSE) break;
		//Sleep(10); // 10mSec 마다 1개 실행
		Sleep(600000);		// 강제 실행 방지 - 181119 otk
	}
}

void CMailThread::AddAdminMailList(LPCSTR strSubject, long nTID, long nUID, LPCSTR strRemark, TIME_INFO tiOccur, bool bPicture)
{
	if(!theApp.m_sc.nMailFlag) return; // 메일 서비스 사용안함
	if(strlen(theApp.m_sc.sMailServer) == 0 || theApp.m_sc.nMailPort == 0) return; // 메일 서비스 불가

	EnterCriticalSection(&m_cs);
	MailItem *pMI = (MailItem*)malloc(sizeof(MailItem));
	if(pMI)
	{
		memset(pMI, 0x00, sizeof(MailItem));

		strcpy(pMI->sMailServer, theApp.m_sc.sMailServer);
		pMI->nMailPort = theApp.m_sc.nMailPort;
		strcpy(pMI->sMailID, theApp.m_sc.sMailID);
		strcpy(pMI->sMailPWD, theApp.m_sc.sMailPWD);
		strcpy(pMI->sMailSender, theApp.m_sc.sMailSender);
		strcpy(pMI->sMailFROM, theApp.m_sc.sMailFROM);
		strcpy(pMI->sMailTO, theApp.m_sc.sMailTO);
		strcpy(pMI->sMailCC, theApp.m_sc.sMailCC);
		strcpy(pMI->sMailBCC, theApp.m_sc.sMailBCC);
		pMI->nSecurity = theApp.m_sc.nSecurity;

		strncpy(pMI->subject, strSubject, SIZE_MAIL_CONTENT);
		pMI->tid = nTID;
		pMI->uid = nUID;
		strncpy(pMI->remark, strRemark, SIZE_MAIL_CONTENT);
		memcpy(&pMI->ti, &tiOccur, sizeof(TIME_INFO));
		if(theApp.m_sc.nAttachPicture == 1 && bPicture) pMI->bPicture = true;
		else pMI->bPicture = false;
		lstMail.AddTail(pMI);
	}
	LeaveCriticalSection(&m_cs);
}

void CMailThread::AddUserMailList(LPCSTR sMailServer, long nMailPort, LPCSTR sMailID, LPCSTR sMailPWD, LPCSTR sMailSender, LPCSTR sMailFROM, LPCSTR sMailTO, 
								  LPCSTR strSubject, long nTID, long nUID, LPCSTR strRemark, TIME_INFO tiOccur, bool bPicture)
{
	if(!theApp.m_sc.nMailFlag) return; // 메일 서비스 사용안함
	if(strlen(sMailServer) == 0 || nMailPort == 0) return; // 메일 서비스 불가

	EnterCriticalSection(&m_cs);
	MailItem *pMI = (MailItem*)malloc(sizeof(MailItem));
	if(pMI)
	{
		memset(pMI, 0x00, sizeof(MailItem));

		strcpy(pMI->sMailServer, sMailServer);
		pMI->nMailPort = nMailPort;
		strcpy(pMI->sMailID, sMailID);
		strcpy(pMI->sMailPWD, sMailPWD);
		strcpy(pMI->sMailSender, sMailSender);
		strcpy(pMI->sMailFROM, sMailFROM);
		strcpy(pMI->sMailTO, sMailTO);
		
		strncpy(pMI->subject, strSubject, SIZE_MAIL_CONTENT);
		pMI->tid = nTID;
		pMI->uid = nUID;
		strncpy(pMI->remark, strRemark, SIZE_MAIL_CONTENT);
		memcpy(&pMI->ti, &tiOccur, sizeof(TIME_INFO));
		pMI->nSecurity = theApp.m_sc.nSecurity;

		if(theApp.m_sc.nAttachPicture == 1 && bPicture) pMI->bPicture = true;
		else pMI->bPicture = false;
		lstMail.AddTail(pMI);
	}
	LeaveCriticalSection(&m_cs);
}

void CMailThread::RemoveAllMailList()
{
	EnterCriticalSection(&m_cs);
	MailItem *pMI;
	while(!lstMail.IsEmpty())
	{
		pMI = (MailItem*)lstMail.RemoveHead();
		if(pMI != NULL) free(pMI);
	}
	LeaveCriticalSection(&m_cs);
}

void CMailThread::SendMailProcess()
{
	if(lstMail.IsEmpty()) return;

	EnterCriticalSection(&m_cs);

	// 헤드 부터 하나씩 꺼내 메일링 처리함
	MailItem *pMI = (MailItem*)lstMail.GetHead();
	if(pMI)
	{
		COleDateTimeSpan tSpan;
		COleDateTime	tmTrans = COleDateTime::GetCurrentTime();
		if(pMI->bPicture == 1) // 사진있음(사진수신 대기필요:최대 10초 기다림==>사진 없으면 없는데로 전송)
		{
			COleDateTime	tmOccur(pMI->ti.year, pMI->ti.mon, pMI->ti.day, pMI->ti.hour, pMI->ti.min, pMI->ti.sec);
			tSpan = tmTrans - tmOccur;
			long nDiffSeconds = tSpan.GetTotalSeconds();
			if(nDiffSeconds > 2) // 2초후 부터 사진 체크하여 있으면 전송
			{
				long isPicture, len;
				CString strQ;
				strQ.Format("where C_Date = '%04d%02d%02d' and C_Time = '%02d%02d%02d' and L_Tid = %d and L_Uid = %d",
					pMI->ti.year, pMI->ti.mon, pMI->ti.day, pMI->ti.hour, pMI->ti.min, pMI->ti.sec, pMI->tid, pMI->uid);
				BYTE retVal = theApp.udbMain.dbRecordRead("tEnter", 1, strQ,
					"L_IsPicture", COL_LONG, &isPicture, sizeof(LONG), &len);
				if(retVal == RSP_OK && isPicture == 1) // 사진 있음 ==> 사진 첨부 전송
				{
					MailSend(pMI);
					lstMail.RemoveHead();
				}
				else
				{
					if(nDiffSeconds > 10) // 10초 이후는 사진없이 무조건 보냄
					{
						pMI->bPicture = 0;
						MailSend(pMI);
						lstMail.RemoveHead();
					}
				}
			}
			else if(nDiffSeconds < -60) // 1분 이후에 발생된 로그(뭔가 시스템 시간 설정 오류임==> 무조건 보내고 삭제함)
			{
				MailSend(pMI);
				lstMail.RemoveHead();
			}
		}
		else // 사진없음(즉시 전송)
		{
			MailSend(pMI);
			lstMail.RemoveHead();
		}
	}
	LeaveCriticalSection(&m_cs);
}

bool CMailThread::MailSend(MailItem *pMI)
{
	CString strSubject, strBody, strAttach;
	char szName[129]; long len;
	CString strID;
	CString str;

	CString strQ;
	BYTE retVal;

	strSubject.Format("[UNIS] %s", pMI->subject);
	// 단말기 정보
	memset(szName, 0x00, sizeof(szName));
	if(pMI->tid > 0)
	{
		strID = Val2Str(pMI->tid, theApp.m_sc.TIDCipher);
		strQ.Format("where L_Id = %d", pMI->tid);
		retVal = theApp.udbMain.dbRecordRead("tTerminal", 1, strQ,
			"C_Name", COL_VCHAR, szName, sizeof(szName), &len);
	}
	else // 미지정
	{
		strID = NONE_DEFINED;
		strcpy(szName, theApp.strNoneDefined);
	}


	str.Format("[%s] %s : %s", theApp.strTerminal, strID, szName);
	strBody += str;
	strBody += "\r\n";




	// 사용자 정보
	char szUserName[SIZE_USER_NAME+1];
	memset(szUserName, 0x00, sizeof(szUserName));
	if(pMI->uid > 0)
	{
		strID = Val2Str(pMI->uid, theApp.m_sc.UIDCipher);
		strQ.Format("where L_Id = %d", pMI->uid);
		retVal = theApp.udbMain.dbRecordRead("tUser", 1, strQ,
			"C_Name", COL_VCHAR, szUserName, sizeof(szUserName), &len);

		if(theApp.m_sc.encryptedUserinfo)
		{
			DecrytoString(szName, szUserName);
		}
		else
		{
			_snprintf(szName, SIZE_NAME, szUserName);
		}

	}
	else // 미지정 or Master
	{
		strID = NONE_DEFINED;
		strcpy(szName, theApp.strNoneDefined);
	}
	
	SYSTEMTIME	st;
	GetLocalTime(&st);

	str.Format("[%s] %s : %s", theApp.strUser, strID, szName);
	strBody += str;
	strBody += "\r\n";
	// Remark 첨부
	strBody += pMI->remark;
	strBody += "\r\n";
	// Occur Time
	str.Format("[%s] %04d-%02d-%02d %02d:%02d:%02d", theApp.strOccurTime, pMI->ti.year, pMI->ti.mon, pMI->ti.day, pMI->ti.hour, pMI->ti.min, pMI->ti.sec);
	strBody += str;
	strBody += "\r\n";
	// Trans Time
	str.Format("[%s] %04d-%02d-%02d %02d:%02d:%02d", theApp.strTransTime, st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	strBody += str;
	strBody += "\r\n";
	// 첨부파일 처리(파일로 저장 후 첨부 추가)
	if(pMI->bPicture)
	{
		CString strDate, strTime;
		BYTE	pPicBuff[10000];

		strDate.Format("%04d%02d%02d", pMI->ti.year, pMI->ti.mon, pMI->ti.day);
		strTime.Format("%02d%02d%02d", pMI->ti.hour, pMI->ti.min, pMI->ti.sec);
		long nPicSize = GetPictureImage(pPicBuff, strDate, strTime, pMI->tid, pMI->uid);
		if(nPicSize > 0)
		{
			strAttach.Format("%sMailPicture.jpg", theApp.m_szInstallDir);
			FILE *fp = fopen(strAttach, "wb");
			if(fp != NULL)
			{
				fwrite(pPicBuff, nPicSize, 1, fp);
				fclose(fp);
			}
			else strAttach = "";
		}
	}
	// 메일 보내기

#if 1	//hwang: SMTP 변경테스트

	CSMTPSender smtp;
	try
	{
		
		//보안메일 설정
		switch(pMI->nSecurity)
		{
		case 0:
			smtp.SetSecurityType(CSMTPSender::NO_SECURITY);
			break;
		case 1:
			smtp.SetSecurityType(CSMTPSender::USE_TLS);
			break;
		case 2:
			smtp.SetSecurityType(CSMTPSender::USE_SSL);
			break;
		}		

		smtp.SetSMTPServer(pMI->sMailServer, pMI->nMailPort);					//서버 및 포트
		smtp.SetSenderName(pMI->sMailSender);									//표시이름
		smtp.SetSenderMail(pMI->sMailFROM);										//보내는 사람		
		smtp.SetLogin(pMI->sMailID);											//ID
		smtp.SetPassword(pMI->sMailPWD);										//PW
		smtp.SetSubject(strSubject);											//제목
		smtp.SetXPriority( XPRIORITY_NORMAL );
		smtp.SetXMailer(" Professional ");

		CString strAddr, strToken;
		int nTokenIdx = 0;
		int i = 0;

		//수신인 리스트
		strAddr.Format("%s", pMI->sMailTO);								
		for(i = 0; i < strAddr.GetLength(); )
		{
			AfxExtractSubString(strToken, strAddr, nTokenIdx++, ';');
			i += strToken.GetLength() + 1;
			smtp.AddRecipient(strToken);
		}
		
		//참조
		nTokenIdx = 0;
		strAddr.Format("%s", pMI->sMailCC);
		for(i = 0; i < strAddr.GetLength(); )
		{
			AfxExtractSubString(strToken, strAddr, nTokenIdx++, ';');
			i += strToken.GetLength() + 1;
			smtp.AddCCRecipient(strToken);
		}
				
		//숨은참조
		nTokenIdx = 0;
		strAddr.Format("%s", pMI->sMailBCC);
		for(i = 0; i < strAddr.GetLength(); )
		{
			AfxExtractSubString(strToken, strAddr, nTokenIdx++, ';');
			i += strToken.GetLength() + 1;
			smtp.AddBCCRecipient(strToken);
		}		

		//본문
		smtp.AddMsgLine(strBody);												

		//첨부파일
		if(pMI->bPicture)
		{
			smtp.AddAttachment(strAttach);
		}
		smtp.Send();
	}
	catch(ECSmtp e)
	{
		message_output("Fail to Send_Mail! =>", e.GetErrorText().c_str());		
		return false;
	}

#else
	CSMTP smtp;
	smtp.SetServerProperties(pMI->sMailID, pMI->sMailPWD, pMI->sMailServer, pMI->nMailPort);
	if(!smtp.SendMail(pMI->sMailFROM, pMI->sMailTO, pMI->sMailCC, pMI->sMailBCC, pMI->sMailSender, strSubject, strBody, strAttach))
	{
		message_output("Fail to Send_Mail.(Error:%s)", smtp.GetErrorString());
		return false;
	}
#endif
	return true;
}



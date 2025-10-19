#ifndef MAIL_THREAD_H_HEADER
#define MAIL_THREAD_H_HEADER

#include "Predefine.h"
#include "Thread.h"

#if 1	//SMTP 테스트
//#include "../common/SMTP/SMTPSender.h"
#else
	#include "../common/SMTP/smtp.h"
#endif

#define SIZE_MAIL_CONTENT	255

typedef struct stMailItem
{
	char	sMailServer[128];
	long	nMailPort;
	char	sMailID[128], sMailPWD[128], sMailSender[128];
	char	sMailFROM[128], sMailTO[256], sMailCC[256], sMailBCC[256];
	char	subject[SIZE_MAIL_CONTENT+1];
	long	tid;
	long	uid;
	char	remark[SIZE_MAIL_CONTENT+1];
	TIME_INFO	ti;
	bool	bPicture; // 사진유무 0:사진없음(즉시전송), 1:사진첨부(사진수진대기:최대 10초)
	long	retryCount; // 3회 전송시도후 실패시 에러처리하고 삭제함
	long	nSecurity;	//보안메일 ( 0: None, 1: SSL, 2: TLS)
} MailItem;
 
class CMainFrame;
class CMailThread : public CThread   
{
public:
	CMailThread(CMainFrame& rMain);
	void RemoveAllMailList();
	void AddAdminMailList(LPCSTR strSubject, long nTID, long nUID, LPCSTR strRemark, TIME_INFO tiOccur, bool bPicture);
	void AddUserMailList(LPCSTR sMailServer, long nMailPort, LPCSTR sMailID, LPCSTR sMailPWD, LPCSTR sMailSender, LPCSTR sMailFROM, LPCSTR sMailTO, 
			LPCSTR strSubject, long nTID, long nUID, LPCSTR strRemark, TIME_INFO tiOccur, bool bPicture);

	void SendMailProcess();
	bool MailSend(MailItem *pMI);

	virtual ~CMailThread();

	void Run();

public:
	BOOL			m_br;
	CPtrList		lstMail;

private:
	CMainFrame&		m_rMain;
protected:
	CRITICAL_SECTION		m_cs;	
};


#endif  // MAIL_THREAD_H_HEADER

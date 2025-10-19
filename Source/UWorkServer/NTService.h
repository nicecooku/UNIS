// ntservice.h
//
// Definitions for CNTService
//
#include "ntservmsg.h" // Event message ids


#ifndef _NTSERVICE_H_
#define _NTSERVICE_H_


#define SERVICE_CONTROL_USER 128
// Event Type
#define _EVENTLOG_SUCCESS                '0'
#define _EVENTLOG_ERROR_TYPE             '1'
#define _EVENTLOG_WARNING_TYPE           '2'
#define _EVENTLOG_INFORMATION_TYPE       '3'

// Event Soruce
#define _SERVER   '0'
#define _CLIENT   '1'
#define _TERMINAL '2'

BOOL LogEvent(char bType, char bSrc, long srcId, char * event, char * content);

struct EVENT
{
	char type[2];
	char src[2];
	long srcid;
	char event[5];
	char comName[31];
};

class CNTService
{
public:
	
    LPTSTR                  m_srvName;
    int						m_iMajorVersion;
    int						m_iMinorVersion;
    SERVICE_STATUS_HANDLE	m_hServiceStatus;
    SERVICE_STATUS			m_Status;
    BOOL					m_bIsRunning;
	HANDLE					m_hThread;
	HANDLE					m_hEvent;		// not use
	DWORD					m_dwCurrState;
	LPTHREAD_START_ROUTINE  m_pThreadFn;	// not use
	HWND					m_hMainWnd;

    static CNTService  *	m_pInst; // nasty hack to get object ptr

protected:
	CNTService(LPTSTR pName, LPTHREAD_START_ROUTINE pThreadFunc, LPVOID pParams);

public:
    CNTService(const CNTService & s) {};
    virtual ~CNTService();
	
    BOOL ParseStandardArgs(int argc, char* argv[]);
	void GetInitializeValue(void);
    BOOL IsInstalled();
    BOOL Install();
	BOOL ReInstall();
    BOOL Uninstall();
	/*
    void LogEvent(WORD wType, DWORD dwID,
                  const char* pszS1 = NULL,
                  const char* pszS2 = NULL,
                  const char* pszS3 = NULL);
	*/

    BOOL StartService();
    BOOL TellSCM(DWORD dwState, DWORD dwExitCode, DWORD dwProgress);
    BOOL Initialize();

    virtual void Run();
	virtual BOOL OnInit();
    virtual void OnStop();
    virtual void OnInterrogate();
    virtual void OnPause();
    virtual void OnContinue();
    virtual void OnShutdown();
    virtual BOOL OnUserControl(DWORD dwOpcode);

    void DebugMsg(const char* pszFormat, ...);
    
    // static member functions
    static void WINAPI ServiceMain(DWORD dwArgc, LPTSTR* lpszArgv);
    static void WINAPI Handler(DWORD dwOpcode);
	static CNTService * Create(LPTSTR pName, LPTHREAD_START_ROUTINE pThreadFunc, LPVOID pParams = 0);

private:
    HANDLE m_hEventSource;

};

#endif // _NTSERVICE_H_

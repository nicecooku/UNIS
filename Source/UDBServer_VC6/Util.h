void message_output(int value, LPCSTR msg);
void message_output(LPCSTR msg, int value);
void message_output(int value1, LPCSTR msg, int value2);
void message_output(LPCSTR msg);

bool AddParamList(PacketItem *ppi, BYTE type, long len, void *data, CRITICAL_SECTION csParam);
bool AddParamList(PacketItem *ppi, BYTE type, CString str, CRITICAL_SECTION csParam);
void RemoveParamList(PacketItem *ppi, CRITICAL_SECTION csParam);
void RemoveColumnList(CPtrList& colList);
void RemoveBindingList(CPtrList& bindList);

bool ParsingPacket(PacketItem *ppi, BYTE *recvData, long recvLen, CRITICAL_SECTION csParam);
bool SendPacket(CMySocket *pSock, PacketItem* ppi, CRITICAL_SECTION csParam);
void ErrorProcess(BYTE type, LPCSTR code);
CString GetLastErrorCode();
CString GetSqlErrorCode(HENV hEnv, HDBC hDbc, HSTMT hStmt);
void WatchDog_Enable(bool fEnable);
void WatchDog_Check();
void GFSleep(DWORD dwWait);

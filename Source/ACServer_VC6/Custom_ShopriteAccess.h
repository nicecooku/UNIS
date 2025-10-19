#ifndef CUSTOM_SHOPRITE_ACCESS_H_HEADER
#define CUSTOM_SHOPRITE_ACCESS_H_HEADER

#ifdef _SHOPRITE_ACCESS

BYTE SynchUserInfoFromCenter(CMainFrame& rMain, long uid);

bool ProcessSynchUserFromCenter(CMainFrame& rMain);

bool DownloadInsertUserInfo(CMainFrame& rMain, long uid);
bool DownloadModifyUserInfo(CMainFrame& rMain, long uid);
bool DownloadDeleteUserInfo(CMainFrame& rMain, long uid);
bool DownloadDeleteBlacklist(CMainFrame& rMain, long uid);
bool DownloadInsertBlacklist(CMainFrame& rMain, long uid);
bool DownloadModifyBlacklist(CMainFrame& rMain, long uid);

bool SynchBlacklistFromCenter(CMainFrame& rMain, long uid);

bool DeleteCenterBlacklist(CMainFrame& rMain, long uid);
bool DeleteCenterUserInfo(CMainFrame& rMain, long uid);

#endif // END _SHOPRITE_ACCESS

#endif  // End of Customize

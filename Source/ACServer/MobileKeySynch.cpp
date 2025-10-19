#include "StdAfx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "MobileKeySynch.h"
#include "MobileKeyProcessor.h"
#include "User.h"

BOOL MobileKeyAuthSynch(CMainFrame &rMain)
{
	
	if(rMain.m_pMobileKeyProcessor == NULL)
	{
		return FALSE;
	}
	
	if(rMain.m_pMobileKeyProcessor->GetStatus() != ACSERVER_ERROR_NONE)
	{
		return FALSE;
	}
	
	ProcessSynch_User(rMain);

	return TRUE;
}


BOOL ProcessSynch_User(CMainFrame &rMain)
{
	BOOL bResult = TRUE;

	if(theApp.udbSynch.fConnSvr == false || theApp.udbSynch.fStateDB == false)
	{
		message_output("udb Synch fFonnSvr or fState DB Error!!");
		return false;
	}

	
	long d_id;								long l_id;
	//char d_name[SIZE_NAME + 1];				long l_name;
	char d_keyno[18 + 1];					long l_keyno;
	BYTE d_uuid[SIZE_UUID];					long l_uuid;
	char d_peroid[12*2 + 1];				long l_period;
	long d_authvalue;						long l_authvalue;
	char szUserName[SIZE_USER_NAME+1];		long l_name;

	char sUUID[SIZE_UUID * 2 + 1];
	PK_MKEY_MANUAL_UPDATE imkeyInfo;

	BYTE byData[2];
	USER_PROPERTY_EX up_ex;

	BOOL bModify = false;
	CString strQ, strPeriod;
	strQ.Format(" On (a.L_ID = b.L_UID)");
	BYTE retVal = theApp.udbSynch.dbFetchRead("tUser a left outer join iUserMobileKey b", 6, strQ,
		"a.L_ID", COL_LONG, &d_id, sizeof(LONG), &l_id,
		"a.C_Name", COL_VCHAR, szUserName, sizeof(szUserName), &l_name,
		"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG), &l_authvalue,
		"b.C_KeyNo", COL_VCHAR, d_keyno, sizeof(d_keyno), &l_keyno,
		"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid,
		"b.C_ImkeyPeriod", COL_VCHAR, d_peroid, sizeof(d_peroid), &l_period);

	while(retVal == RSP_OK)
	{
		memset(&szUserName, 0x00, sizeof(szUserName));
		memset(&d_keyno, 0x00, sizeof(d_keyno));
		memset(&d_uuid, 0x00, sizeof(d_uuid));
		memset(&d_peroid, 0x00, sizeof(d_peroid));

		memset(&byData, 0x00, sizeof(byData));
		memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));
		bModify = false;

		memset(&imkeyInfo, 0x00, sizeof(PK_MKEY_MANUAL_UPDATE));

		retVal = theApp.udbSynch.dbFetchGet();

		if(retVal == RSP_OK)
		{
			memcpy(&byData, &d_authvalue, sizeof(byData));
			memcpy(&up_ex, &byData[1], sizeof(USER_PROPERTY_EX));

			if(up_ex.mobilekey == 0)
			{
				continue;
			}

			
			if(l_uuid > 0)
			{				
				memset(&sUUID, 0x00, sizeof(sUUID));
				HexToStr((BYTE*)sUUID, d_uuid, SIZE_UUID);						
				
				DWORD dwRet = rMain.m_pMobileKeyProcessor->CompareSynch(sUUID  ,&imkeyInfo);

				if(dwRet == 404 || dwRet == 406)
				{
					CString strQuery;
					strQuery.Format("where L_UID = %d", d_id);
					theApp.udbMain.dbRecordDelete("iUserMobileKey", strQuery);
					rMain.ChangeUserInfo(JOB_PROC_MODIFY, d_id, NULL, NULL);
					BroadcastClientModify(rMain, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, 0, 0);
					CString strMBmsg; 
					strMBmsg.Format("[MobileKey] User Delete !! [Result %d]", dwRet);
					message_output(strMBmsg);
					continue;
				}
				else if(dwRet == 508)
				{					
					message_output("[MobileKey] User Stop !! [Result 508]");
					continue;
				}

				if( strlen( (char*)imkeyInfo.keyno) > 0)
				{
					USER_DATA *pUserData = rMain.m_pUser->GetUserWithID(d_id);
					if(pUserData != NULL)
					{
						if( memcmp(&d_keyno, &imkeyInfo.keyno, 18) != 0)
						{
							memcpy(&d_keyno, &imkeyInfo.keyno, 18);
							bModify = true;
						}
						
					//	if(strlen(d_peroid) == 24)
					//	{
							strPeriod = d_peroid;
							if( memcmp(strPeriod.Left(12), imkeyInfo.bvaliddt, 12) != 0 )
							{
								memcpy(&d_peroid, &imkeyInfo.bvaliddt, 12);		
								bModify = true;
							}
							if( memcmp(strPeriod.Mid(12, 12), imkeyInfo.evaliddt, 12) != 0 )
							{
								memcpy(&d_peroid[12], &imkeyInfo.evaliddt, 12);
								bModify = true;
							}
					//	}
						//else
						//{
						//	message_output("ProcessSynch_User() - UpdateImkeyInfo Update Error!", d_id, d_peroid);
						//}
						
						
						if(bModify)
						{
							strcpy(pUserData->UserInfo.ImkeyInfo.KeyNo, d_keyno);
							strcpy(pUserData->UserInfo.ImkeyInfo.Period, d_peroid);
							
							if(rMain.UpdateImkeyInfo(d_id, d_keyno, d_peroid) != RSP_OK)
							{
								message_output("ProcessSynch_User() - UpdateImkeyInfo Update Fail!");
							}
						}
					}
				}
			}
		}
	}	
	theApp.udbSynch.dbFetchEnd();

	return bResult;
}


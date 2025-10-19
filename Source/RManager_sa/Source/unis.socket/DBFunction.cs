using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using unis.datamodel;
using unis.socket;
using unis.socket.client;
using unis.common;
using UNIONCOMM.SDK.UCBioBSP;
//using System.IO.MemoryMappedFiles; .Net Framework 4.0 이상부터 지원

namespace unis.socket
{
    /// <summary>
    /// 데이터베이스 공통 함수
    /// </summary>
    public class DBFunction
    {
        public delegate void UpdateMsgDelegate(string msg, int cCount, int tCount);
        public event UpdateMsgDelegate onUpdateMsg;

        private LogManager log = new common.LogManager(LogType.Database);


        #region Change DB Layout
        public bool DBChangeDatabaseLayout() // DB 연결 직후 작업처리(DB 레이아웃 수정, 기본코드 랭귀지 처리 등)
        {
            // 레이아웃 변경시 하단부에 작업하세요(하단에서 Create하는경우 상단에서 Alter하면 에러발생함)

            bool bResult = true;
            string str;
            byte retVal;

            // 서버로 옴김
            // DB Layout 수정
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_AuthData int");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_AuthData = 0");
            //}
            //// 각 인덱스별 의미 :  0 (접속허용), 1 (출입문 제어), ...
            //// value : '1' (허용, 사용), '0' (불가, 사용안함)
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add C_WebOpen varchar(30)");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET C_WebOpen = '00'");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add C_MobileOpen varchar(30)");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET C_MobileOpen = '00'");
            //}
            ////retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_RemotePW varchar(30)");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_RemotePW varchar(64)"); // Seed 암호화 적용을 위한 사이즈 조절
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tUser SET C_RemotePW = C_Password ");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add L_WrongCount int");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tUser SET L_WrongCount = 0 ");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add L_LogonLocked int");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tUser SET L_LogonLocked = 0 ");
            //}
            //SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_LogonDateTime char(14)");
            //SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_UdatePassword char(14)");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_MustChgPwd char(1)");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("UPDATE tUser SET C_MustChgPwd = 'N' ");
            //}

            //retVal = SocketManager.UDBClient.dbExecuteQuery("create table tPWConfig (L_LengthMin int , L_LengthMax int , L_DayLimit int 	,"
            //                          + "C_NotAllowOldPW char(1) , L_WrongLimit int , C_NotAllowDupChar char(1) , C_FirstChgPW char(1) , "
            //                          + "C_UpperLowerSame char(1) 	, C_NotAllowSameID char(1) , C_CreateOpt char(1) 	, C_OptUpper char(1) 	,"
            //                          + "C_OptLower char(1) 	, C_OptNumeric char(1) , C_OptSymbol char(1) 	, L_InitValue int , C_InitPwd varchar(30) ) ");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    SocketManager.UDBClient.dbExecuteQuery("INSERT INTO tPWConfig (L_LengthMin 	, L_LengthMax , L_DayLimit , C_NotAllowOldPW "
            //                            + ", L_WrongLimit 	, C_NotAllowDupChar 	, C_FirstChgPW 	, C_UpperLowerSame 	, C_NotAllowSameID , C_CreateOpt "
            //                            + ", C_OptUpper 	, C_OptLower 	, C_OptNumeric , C_OptSymbol 	, L_InitValue 	, C_InitPwd )  values (  0 "
            //                            + ", 30 , 0 , 'N' 	, 0 , 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 'N' 	, 0  , '1234')");
            //}

            //SocketManager.UDBClient.dbExecuteQuery("create table tPasswdHistory (L_UID int, 	C_OldRemotePW varchar(30), C_NewRemotePW varchar(30), "
            //                            + " C_Action char(1), 	L_AdminID int, 	C_UDateTime char(14) ) ");

            //SocketManager.UDBClient.dbExecuteQuery("create table tLogonHistory (C_DateTime char(14), 	C_AccessType char(3), L_UID int, "
            //                            + " C_IP varchar(15), C_LogonSuccess char(1) ) ");

            //// Log 보존 기일 설정 추가
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_AccessLogDays int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_AccessLogDays = 0 ");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_EventLogDays int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_EventLogDays = 0 ");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_CmdDownDays int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_CmdDownDays = 0 ");
            //}

            //// E-Mail 설정 필드 추가
            //retVal = SocketManager.UDBClient.dbExecuteQuery("create table tMailConfig (L_MailFlag int, C_MailServer varchar(125), L_MailPort int, C_MailID varchar(127), C_MailPWD varchar(127), C_MailSender varchar(127), C_MailFROM varchar(127), "
            //                         + "C_MailTO varchar(255), C_MailCC varchar(255), C_MailBCC varchar(255), C_MailAttach varchar(255), L_Disconnect int, L_CoverOpen int, L_DoorPick int, L_NotClose int, L_LockError int, L_Emergency int, L_External int)");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // 신규 생성 ==> 초기값 넣기
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("Insert into tMailConfig values (0, '', 25, '', '', '', '', '', '', '', '', 0, 0, 0, 0, 0, 0, 0)");
            //}

            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tMailConfig add L_Blacklist int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tMailConfig SET L_Blacklist = 0 ");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tMailConfig add L_CounterError int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tMailConfig SET L_CounterError = 0 ");
            //}
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tMailConfig add L_TailGateError int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tMailConfig SET L_TailGateError = 0 ");
            //}
            //// 인증기록에 외부 장비 필더 추가(UNIS만 적용, UNIS_Temp는 서버에서 적용)
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tEnter add L_Device int");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("Update tEnter set L_Device = 0");
            //}

            //// 출입 그룹 변경 스케쥴 관련
            //retVal = SocketManager.UDBClient.dbExecuteQuery("create table tAccessShiftSchedule (C_AccessGroup char(4) NOT NULL, C_BasicDate char(8), L_SpinDays int, C_ShiftCode varchar(120))");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tAccessShiftSchedule ADD CONSTRAINT PK_tAccessShiftSchedule PRIMARY KEY (C_AccessGroup)");
            //}

            //// 로그 Property
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tEnter add C_Property varchar(8) NULL");

            #region 관리 권한 추가
            /*
            // 블랙리스트 관련 권한 추가 (v3.사용)
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_ChgBlacklist int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_RelBlacklist int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_ModBlacklist int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_DelBlacklist int");
            // 환경설정 관련 권한 추가 (v3.사용)
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetServer int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetPwd int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetMail int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetWorkOption int");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetEtc int");
            // v4.권한 추가
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MntMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MntClient int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MntTerminal int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MntAuthLog int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MntEvent int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnAdd int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnMod int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnDel int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnUpgrade int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnOption int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnAdmin int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TmnSendFile int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpAdd int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpMod int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpDel int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpSendTerminal int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpTerminalMng int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_EmpRegAdmin int");


            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_VstMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_VstAdd int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_VstMod int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_VstDel int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_BlckMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_BlckChange int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_BlckRelease int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_BlckDel int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_BlckMod int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_AccMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_AccSet int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MapMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MapSet int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaSet int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaSpecial int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaWork int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaOutState int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaOutExcRecord int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaSummary int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaSendResult int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_TnaDelData int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MealMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MealOutRecord int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MealDelData int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MealOutDept int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MealOutPerson int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_MealSet int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_LogMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_LogOutRecord int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_LogDelRecord int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_DataBackup int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetMgr int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetLocal int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetServer int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetPwd int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetMail int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetWork int");
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetEtc int");

            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetRegInfo int");

            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_Customized int NULL");
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbExecuteQuery("update cAuthority set L_Customized = 0");
            //}

            // 관리권한 초기값 이름 변경
            str = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL0);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAuthority", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            str = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL1);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAuthority", 1, "where c_code = '1000'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            str = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL2);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAuthority", 2, "where c_code = '2000'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str),
                    "L_TmnMgr", UDBClient.DefColType.COL_LONG, 1, 4);
            str = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL3);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAuthority", 2, "where c_code = '3000'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str),
                    "L_TmnMgr", UDBClient.DefColType.COL_LONG, 1, 4);
            str = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL4);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAuthority", 2, "where c_code = '4000'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str),
                    "L_TmnMgr", UDBClient.DefColType.COL_LONG, 1, 4);

            */
            #endregion

            /*******************************************************************************************************/
            // tConfig 블랙 리스트 플래그 추가(0:블랙리스트 관리안함, 1:블랙리스트 별도 관리함)
            //retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_Blacklist int NULL");
            //retVal = SocketManager.UDBClient.dbExecuteQuery("update tUser set L_Blacklist = 0 where L_Blacklist is null"); // 미적용 사용자 모두 0으로 셋팅

            str = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cOffice", 1, "where c_code = '****'",
                "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cPost", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cStaff", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessGroup", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessArea", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cPassback", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("tMealType", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cTimezone", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("cHoliday", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("tWorkType", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkShift", 1, "where c_code = '**'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));
            retVal = SocketManager.UDBClient.dbRecordUpdate("tMoney", 1, "where c_code = '****'",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, str, Common.GetLength(str));

            

#if _SGUMAIL
//	retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_SynchFlag int, C_SynchTime char(6)");
	bool bNowChange = true;
	if(SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_SynchFlag int") !=(byte)UDBClient.DefRsp. RSP_OK) bNowChange = false;
	if(SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add C_SynchTime char(6)") != (byte)UDBClient.DefRsp.RSP_OK) bNowChange = false;
	if(bNowChange) retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_SynchFlag = 0, C_SynchTime = '0000' ");
	retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add L_DelFlag int");
	// Add Ver 2.5.1 (2011/11/14)
	retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_DisplayPoint int");
	if(retVal ==  (byte)UDBClient.DefRsp.RSP_OK) retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_DisplayPoint = 1"); // 표시함 기본값
#endif

//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig ADD C_JpegPath varchar(255)");
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser ADD L_ExceptPassback int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tUser SET L_ExceptPassback = 0"); // 기존 사용자는 패스백 적용
//            }

//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_FillFingerEmploye int NULL"); // 최대 등록 지문 갯수 입력 채움(*사원용)
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_FillFingerEmploye = 0 "); // 기본 안채움
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_DownFpNum int NULL"); // 단말기로 다운로드하는 지문 최대 갯수(1~10)
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_DownFpNum = 10 "); // 기본 10(등록갯수와 비교하여 작은만큼만 전송함)

//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table cAuthority add L_SetShutdown int NULL"); // 단말기 폐쇄 권한
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE cAuthority SET L_SetShutdown = 0 "); // 기본 권한 없음

//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_CryptoPWD int"); // 로그온 비밀번호 암호화 종류(0:미사용, 1:SHA256사용)
//#if _CRYPTO
//    //retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_CryptoPWD = 1");
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add P_MasterPwd varchar(64)"); // 마스터 비밀번호 Hash 값 저장
//    if (retVal ==  (byte)UDBClient.DefRsp.RSP_OK)  // 비밀번호 초기값
//    {
//        retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET P_MasterPwd = '6B86B273FF34FCE19D6B804EFF5A3F5747ADA4EAA22F1D49C01E52DDB7875B4B'");
		
///*
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser drop column C_Name");
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_Name varchar(128)");
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser drop column C_Unique");
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add C_Unique varchar(128)");

//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tEnter drop column C_Name");
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tEnter add C_Name varchar(128)");
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tEnter drop column C_Unique");
//        retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tEnter add C_Unique varchar(128)");
//*/
//    }
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tUser add P_RemotePW varchar(64)"); // 로그온 비밀번호 Hash 값 저장
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tPasswdHistory add P_OldRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tPasswdHistory add P_NewRemotePW varchar(64)"); // 로그온 비밀번호 변경 이력 Hash 값 저장
//#else
//            //retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_CryptoPWD = 0");
//#endif

//#if _DYNIX
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table wWorkResult add L_ShortTime int");
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table wWorkResult add L_TargetTime int");
//    retVal = SocketManager.UDBClient.dbExecuteQuery("alter table wWorkResult add L_TotalTime int");
//#endif

//            // 단말기 속성추가(설치유형)
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tTerminal add L_InstallType int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) retVal = SocketManager.UDBClient.dbExecuteQuery("UPDATE tTerminal SET L_InstallType = 0"); // 기본 고정식으로

//            // 단말기 다운로드 손가락 순위 지정
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add C_FingerOrder char(10)");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                str = string.Format("UPDATE tConfig SET C_FingerOrder = '{0}'", Global.DEF_FINGER_ORDER);
//                retVal = SocketManager.UDBClient.dbExecuteQuery(str);
//            }

//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_BlockingTime int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_BlockingTime = 0");
//            }

//            // 관리자 권한 제한유무(기본:제한없음) by kks
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_AdminRestrict int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_AdminRestrict = 0");
//            }

//            // Admin Restrict 테이블 생성 by kks
//            retVal = SocketManager.UDBClient.dbExecuteQuery("create table iAdminRestrict (L_UID int, C_AccessGroup char(4) NOT NULL)");

//            // 출입그룹 미지정자(기본값) 출입 제한 시킴 옵션 추가 ==> kks
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_DefaultNotAccess int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_DefaultNotAccess = 0");
//            }

//            // 필수 입력 항목 지정 테이블 추가 ==> kks
//            retVal = SocketManager.UDBClient.dbExecuteQuery("create table iNecessityField (L_Type int, L_Index int)");

//            // 위치형상화 단말기 위치 사이즈 추가
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table iMapTerminal add L_Size int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                SocketManager.UDBClient.dbExecuteQuery("UPDATE iMapTerminal SET L_Size = 50");
//            }

//            // 지문으로 사용자 검색
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_FindUserByFP int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_FindUserByFP = 0");
//            }

//            // 서버 언어 설정
//            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table tConfig add L_ServerLanguage int");
//            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
//            {
//                SocketManager.UDBClient.dbExecuteQuery("UPDATE tConfig SET L_ServerLanguage = 0");
//            }

            // 주 52시간 근무제한 관련 항목 추가
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table wWorkConfig add L_StartWeekDay int");
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                SocketManager.UDBClient.dbExecuteQuery("UPDATE wWorkConfig SET L_StartWeekDay = 0"); // 기본값 일요일(0)
            }
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table wWorkConfig add L_AlarmWeekTotal int");
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                SocketManager.UDBClient.dbExecuteQuery("UPDATE wWorkConfig SET L_AlarmWeekTotal = 2400"); // 전체근무시간 경고시작 40시간
            }
            retVal = SocketManager.UDBClient.dbExecuteQuery("alter table wWorkConfig add L_AlarmWeekExtra int");
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                SocketManager.UDBClient.dbExecuteQuery("UPDATE wWorkConfig SET L_AlarmWeekExtra = 480"); // 초과근무시간 경고시작 8시간
            }

            log.Info("Complete layout changes");
            return bResult;
        }

        #endregion

        #region Get Set Server Configuration
        public ServerConfig GetServerConfig()
        {
            ServerConfig svrConfig = new ServerConfig();
            if (svrConfig.Gerneral == null)
                svrConfig.Gerneral = new ServerGeneralConfig();
            if (svrConfig.FingerPrint == null)
                svrConfig.FingerPrint = new FingerPrintConfig();
            if (svrConfig.Emergency == null)
                svrConfig.Emergency = new EmergencyConfig();
            if (svrConfig.TNA == null)
                svrConfig.TNA = new TimeAttendance();


            byte[] uniquetype = new byte[4];
#if _CRYPTO       
            byte[] masterpwd = new byte[129];
#else
            //byte[] masterpwd = new byte[30 + 1];
            byte[] masterpwd = new byte[64 + 1];
#endif
            byte[] l_masterpwd = new byte[4];

            byte[] regSameFp = new byte[4];
            byte[] autodown = new byte[4];
            byte[] dnTime = new byte[5];
            byte[] autoup = new byte[4];
            byte[] onlyConnTmAutoup = new byte[4];
            byte[] regFpNum = new byte[4];
            byte[] uidCipher = new byte[4];
            byte[] tidCipher = new byte[4];
            byte[] uniqueCipher = new byte[4];
            byte[] minVid = new byte[4];
            byte[] maxVid = new byte[4];
            byte[] useVid = new byte[4];
            byte[] tSockPort = new byte[4];
            byte[] polltime = new byte[4];
            byte[] savemode = new byte[4];
            byte[] doorevent = new byte[4];
            byte[] picturepath = new byte[SIZE.MAX_PATH]; byte[] l_picturepath = new byte[4];
            byte[] picturepath2 = new byte[SIZE.MAX_PATH]; byte[] l_picturepath2 = new byte[4];
            byte[] IsUserOverwrite = new byte[4];
            byte[] TemplateFormat = new byte[4];
            byte[] FingerFormat = new byte[4];
            byte[] IsAuthorizedFingerSave = new byte[4];
            byte[] IsUnAuthorizedFingerSave = new byte[4];
            byte[] FingerPath = new byte[SIZE.MAX_PATH]; byte[] l_FingerPath = new byte[4];
            byte[] transPicture = new byte[4];
            byte[] blacklist = new byte[4];
            byte[] accesslogdays = new byte[4];
            byte[] eventlogdays = new byte[4];
            byte[] cmddowndays = new byte[4];
            byte[] authdata = new byte[4];
            byte[] fillFingerEmploye = new byte[4];
            byte[] downFpNum = new byte[4];
            byte[] fingerOrder = new byte[11]; byte[] l_fingerOrder = new byte[4];
            byte[] blockingTime = new byte[4];
            byte[] NvrLivePort = new byte[4];
            byte[] NvrSearchPort = new byte[4];
            byte[] encryptedPacket = new byte[4];
            byte[] encryptedUserinfo = new byte[4];
            byte[] loginUnique = new byte[4];

            // 긴급 상황 정보
            byte[] fireRange = new byte[4];
            byte[] fireOpen = new byte[4];
            byte[] fireAlarm = new byte[4];
            byte[] fireFinish = new byte[4];
            byte[] panicRange = new byte[4];
            byte[] panicOpen = new byte[4];
            byte[] panicAlarm = new byte[4];
            byte[] panicFinish = new byte[4];
            byte[] panicDuress = new byte[4];
            byte[] crisisRange = new byte[4];
            byte[] crisisOpen = new byte[4];
            byte[] crisisAlarm = new byte[4];
            byte[] crisisFinish = new byte[4];
            byte[] ACUAlarm = new byte[4];

            byte[] adminRestrict = new byte[4];
            byte[] defNotAccess = new byte[4];

            byte[] findUserByFP = new byte[4];
            //byte[] szWebOpen = new byte[31]; byte[] l_szWebOpen = new byte[4];
            //byte[] szMobileOpen = new byte[31]; byte[] l_szMobileOpen = new byte[4];

            byte[] serverLanguage = new byte[4];
            //byte[] MainLogoPath = new byte[SIZE.MAX_PATH]; byte[] l_MainLogoPath = new byte[4];
            byte[] d_logoPicture = new byte[SIZE.PICTURE_BUFF + 1]; byte[] l_logoPicture = new byte[4];

            byte[] d_LFDLevel = new byte[4];

            byte[] len = new byte[4];

            // //황덕하: 서버얼굴인증 테스트
            //byte[] d_faceServerAuth = new byte[4];
            //byte[] d_faceSerial = new byte[SIZE.MAX_FACESERIAL + 1]; byte[] l_faceSerial = new byte[4];

            //#Elevator
            byte [] d_BasementCount = new byte[4];
            byte [] d_GroundCount = new byte[4];
            //~#Elevator


            byte retVal = SocketManager.UDBClient.dbRecordRead("tConfig", 60, "",

#if _CRYPTO
			    "P_MasterPwd", UDBClient.DefColType.COL_VCHAR, masterpwd,  masterpwd.Length, len,
#else
                "C_MasterPwd", UDBClient.DefColType.COL_VCHAR, masterpwd, masterpwd.Length, l_masterpwd,
#endif
 "L_UniqueType", UDBClient.DefColType.COL_LONG, uniquetype, uniquetype.Length, len,
                "L_RegSameFp", UDBClient.DefColType.COL_LONG, regSameFp, regSameFp.Length, len,
                "L_AutoDown", UDBClient.DefColType.COL_LONG, autodown, autodown.Length, len,
                "L_AutoDownOnlyConnTerminal", UDBClient.DefColType.COL_LONG, onlyConnTmAutoup, onlyConnTmAutoup.Length, len,
                "C_DownTime", UDBClient.DefColType.COL_CHAR, dnTime, dnTime.Length, len,
                "L_AutoUp", UDBClient.DefColType.COL_LONG, autoup, autoup.Length, len,
                "L_FpNum", UDBClient.DefColType.COL_LONG, regFpNum, regFpNum.Length, len,
                "L_UidCipher", UDBClient.DefColType.COL_LONG, uidCipher, uidCipher.Length, len,
                "L_TidCipher", UDBClient.DefColType.COL_LONG, tidCipher, tidCipher.Length, len,
                "L_UniqueCipher", UDBClient.DefColType.COL_LONG, uniqueCipher, uniqueCipher.Length, len,
                "L_MinVID", UDBClient.DefColType.COL_LONG, minVid, minVid.Length, len,
                "L_MaxVID", UDBClient.DefColType.COL_LONG, maxVid, maxVid.Length, len,
                "L_UseVID", UDBClient.DefColType.COL_LONG, useVid, useVid.Length, len,
                "L_tSockPort", UDBClient.DefColType.COL_LONG, tSockPort, tSockPort.Length, len,
                "L_PollTime", UDBClient.DefColType.COL_LONG, polltime, polltime.Length, len,
                "L_SaveMode", UDBClient.DefColType.COL_LONG, savemode, savemode.Length, len,
                "L_DoorEvent", UDBClient.DefColType.COL_LONG, doorevent, doorevent.Length, len,
                "C_PicturePath", UDBClient.DefColType.COL_VCHAR, picturepath, picturepath.Length, l_picturepath,
                "C_JpegPath", UDBClient.DefColType.COL_VCHAR, picturepath2, picturepath2.Length, l_picturepath2,
                "L_IsUserOverwrite", UDBClient.DefColType.COL_LONG, IsUserOverwrite, IsUserOverwrite.Length, len,
                "L_TemplateFormat", UDBClient.DefColType.COL_LONG, TemplateFormat, TemplateFormat.Length, len,
                "L_FingerFormat", UDBClient.DefColType.COL_LONG, FingerFormat, FingerFormat.Length, len,
                "L_IsAuthorizedFingerSave", UDBClient.DefColType.COL_LONG, IsAuthorizedFingerSave, IsAuthorizedFingerSave.Length, len,
                "L_IsUnAuthorizedFingerSave", UDBClient.DefColType.COL_LONG, IsUnAuthorizedFingerSave, IsUnAuthorizedFingerSave.Length, len,
                "C_FingerPath", UDBClient.DefColType.COL_VCHAR, FingerPath, FingerPath.Length, l_FingerPath,
                "L_TransPicture", UDBClient.DefColType.COL_LONG, transPicture, transPicture.Length, len,
                "L_Blacklist", UDBClient.DefColType.COL_LONG, blacklist, blacklist.Length, len,
                "L_ACCESSLOGDAYS", UDBClient.DefColType.COL_LONG, accesslogdays, accesslogdays.Length, len,
                "L_EVENTLOGDAYS", UDBClient.DefColType.COL_LONG, eventlogdays, eventlogdays.Length, len,
                "L_CMDDOWNDAYS", UDBClient.DefColType.COL_LONG, cmddowndays, cmddowndays.Length, len,
                "L_AuthData", UDBClient.DefColType.COL_LONG, authdata, authdata.Length, len,
                "L_FillFingerEmploye", UDBClient.DefColType.COL_LONG, fillFingerEmploye, fillFingerEmploye.Length, len,
                "L_DownFpNum", UDBClient.DefColType.COL_LONG, downFpNum, downFpNum.Length, len,
                "C_FingerOrder", UDBClient.DefColType.COL_CHAR, fingerOrder, fingerOrder.Length, l_fingerOrder,
                "L_BlockingTime", UDBClient.DefColType.COL_LONG, blockingTime, blockingTime.Length, len,
                //"L_NvrLivePort", UDBClient.DefColType.COL_LONG, NvrLivePort, 4, len,
                //"L_NvrSearchPort", UDBClient.DefColType.COL_LONG, NvrSearchPort, 4, len,
                "L_EncryptedPacket", UDBClient.DefColType.COL_LONG, encryptedPacket, encryptedPacket.Length, len,
                "L_EncryptedUserinfo", UDBClient.DefColType.COL_LONG, encryptedUserinfo, encryptedUserinfo.Length, len,
                "L_LoginUniqueID", UDBClient.DefColType.COL_LONG, loginUnique, loginUnique.Length, len,

                // 긴급 상황 정보 얻기
                "L_FireRange", UDBClient.DefColType.COL_LONG, fireRange, 4, len,
                "L_FireOpen", UDBClient.DefColType.COL_LONG, fireOpen, 4, len,
                "L_FireAlarm", UDBClient.DefColType.COL_LONG, fireAlarm, 4, len,
                "L_FireFinish", UDBClient.DefColType.COL_LONG, fireFinish, 4, len,
                "L_PanicRange", UDBClient.DefColType.COL_LONG, panicRange, 4, len,
                "L_PanicOpen", UDBClient.DefColType.COL_LONG, panicOpen, 4, len,
                "L_PanicAlarm", UDBClient.DefColType.COL_LONG, panicAlarm, 4, len,
                "L_PanicFinish", UDBClient.DefColType.COL_LONG, panicFinish, 4, len,
                "L_PanicDuress", UDBClient.DefColType.COL_LONG, panicDuress, 4, len,
                "L_CrisisRange", UDBClient.DefColType.COL_LONG, crisisRange, 4, len,
                "L_CrisisOpen", UDBClient.DefColType.COL_LONG, crisisOpen, 4, len,
                "L_CrisisAlarm", UDBClient.DefColType.COL_LONG, crisisAlarm, 4, len,
                "L_CrisisFinish", UDBClient.DefColType.COL_LONG, crisisFinish, 4, len,
                //"L_ACUAlarm", UDBClient.DefColType.COL_LONG, ACUAlarm, 4, len, // ACU Alarm
                "L_AdminRestrict", UDBClient.DefColType.COL_LONG, adminRestrict, 4, len,
                "L_DefaultNotAccess", UDBClient.DefColType.COL_LONG, defNotAccess, 4, len,
                "L_FindUserByFP", UDBClient.DefColType.COL_LONG, findUserByFP, 4, len,
                "L_ServerLanguage", UDBClient.DefColType.COL_LONG, serverLanguage, 4, len,
                "B_MainLogoPicture", UDBClient.DefColType.COL_LVBINARY, d_logoPicture, d_logoPicture.Length, l_logoPicture,
                "L_LFDLevel", UDBClient.DefColType.COL_LONG, d_LFDLevel, d_LFDLevel.Length, len,
                //"L_FaceServerAuth", UDBClient.DefColType.COL_LONG, d_faceServerAuth, 4, len,
                //"C_FaceSerial", UDBClient.DefColType.COL_VCHAR, d_faceSerial, d_faceSerial.Length, l_faceSerial

                //#Elevator
                "L_Basement", UDBClient.DefColType.COL_LONG, d_BasementCount, 4, len,
                "L_Ground", UDBClient.DefColType.COL_LONG, d_GroundCount, 4, len
                //~#Elevator

                );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                svrConfig.Gerneral.uniquetype = BitConverter.ToInt32(uniquetype, 0);
                svrConfig.MasterPwd = Common.GetString(masterpwd, 0, (int)BitConverter.ToInt32(l_masterpwd, 0));
                svrConfig.MasterPwd = svrConfig.MasterPwd.Replace("\0", "").Trim();
                svrConfig.FingerPrint.regSameFp = BitConverter.ToInt32(regSameFp, 0);
                svrConfig.Gerneral.autodown = BitConverter.ToInt32(autodown, 0);
                svrConfig.Gerneral.autoSynUserOnlyConnTerminal = BitConverter.ToInt32(onlyConnTmAutoup, 0);
                svrConfig.Gerneral.downtime = new byte[2];
                byte[] bArr = new byte[2];
                Buffer.BlockCopy(dnTime, 0, bArr, 0, 2);
                svrConfig.Gerneral.downtime[0] = (byte)Common.StrToVal(bArr, (byte)2, (byte)10);
                Buffer.BlockCopy(dnTime, 2, bArr, 0, 2);
                svrConfig.Gerneral.downtime[1] = (byte)Common.StrToVal(bArr, (byte)2, (byte)10);
                svrConfig.Gerneral.autoup = BitConverter.ToInt32(autoup, 0);
                svrConfig.FingerPrint.regFpNum = BitConverter.ToInt32(regFpNum, 0);
                svrConfig.uidCipher = BitConverter.ToInt32(uidCipher, 0);
                svrConfig.tidCipher = BitConverter.ToInt32(tidCipher, 0);
                svrConfig.uniqueCipher = BitConverter.ToInt32(uniqueCipher, 0);
                svrConfig.Gerneral.minVid = BitConverter.ToInt32(minVid, 0);
                svrConfig.Gerneral.maxVid = BitConverter.ToInt32(maxVid, 0);
                svrConfig.Gerneral.useVid = BitConverter.ToInt32(useVid, 0);
                svrConfig.Gerneral.tSockPort = BitConverter.ToInt32(tSockPort, 0);
                svrConfig.Gerneral.polltime = BitConverter.ToInt32(polltime, 0);
                svrConfig.Gerneral.savemode = BitConverter.ToInt32(savemode, 0);
                svrConfig.Gerneral.doorevent = BitConverter.ToInt32(doorevent, 0);
                svrConfig.Gerneral.picturepath = Common.GetString(picturepath, 0, (int)BitConverter.ToInt32(l_picturepath, 0));
                svrConfig.Gerneral.picturepath2 = Common.GetString(picturepath2, 0, (int)BitConverter.ToInt32(l_picturepath2, 0));
                svrConfig.Gerneral.IsUserOverwrite = BitConverter.ToInt32(IsUserOverwrite, 0);
                svrConfig.Gerneral.LoginAsUniqueID = BitConverter.ToInt32(loginUnique, 0);

                // 지문 관련 정보
                svrConfig.FingerPrint.TemplateFormat = BitConverter.ToInt32(TemplateFormat, 0);
                svrConfig.FingerPrint.FingerFormat = BitConverter.ToInt32(FingerFormat, 0);
                svrConfig.FingerPrint.IsAuthorizedFingerSave = BitConverter.ToInt32(IsAuthorizedFingerSave, 0);
                svrConfig.FingerPrint.IsUnAuthorizedFingerSave = BitConverter.ToInt32(IsUnAuthorizedFingerSave, 0);
                svrConfig.FingerPrint.FingerPath = Common.GetString(FingerPath, 0, (int)BitConverter.ToInt32(l_FingerPath, 0));
                svrConfig.FingerPrint.FindUserByFP = BitConverter.ToInt32(findUserByFP, 0);
                svrConfig.FingerPrint.LiveDetectLevel = BitConverter.ToInt32(d_LFDLevel, 0);

                svrConfig.Gerneral.transPicture = BitConverter.ToInt32(transPicture, 0);
                svrConfig.Gerneral.blacklist = BitConverter.ToInt32(blacklist, 0);
                svrConfig.Gerneral.accesslogdays = BitConverter.ToInt32(accesslogdays, 0);
                svrConfig.Gerneral.eventlogdays = BitConverter.ToInt32(eventlogdays, 0);
                svrConfig.Gerneral.cmddowndays = BitConverter.ToInt32(cmddowndays, 0);
                svrConfig.Gerneral.authdata = BitConverter.ToInt32(authdata, 0);
                svrConfig.FingerPrint.fillFingerEmploye = BitConverter.ToInt32(fillFingerEmploye, 0);
                svrConfig.FingerPrint.downFpNum = BitConverter.ToInt32(downFpNum, 0);
                svrConfig.FingerPrint.fingerOrder = Common.GetString(fingerOrder, 0, (int)BitConverter.ToInt32(l_fingerOrder, 0));
                svrConfig.Gerneral.blockingTime = BitConverter.ToInt32(blockingTime, 0);
                svrConfig.NvrLivePort = BitConverter.ToInt32(NvrLivePort, 0);
                svrConfig.NvrSearchPort = BitConverter.ToInt32(NvrSearchPort, 0);
                svrConfig.Gerneral.encryptedPacket = BitConverter.ToInt32(encryptedPacket, 0);
                svrConfig.Gerneral.encryptedUserinfo = BitConverter.ToInt32(encryptedUserinfo, 0);


                svrConfig.Gerneral.adminRestrict = BitConverter.ToInt32(adminRestrict, 0);
                svrConfig.Gerneral.defNotAccess = BitConverter.ToInt32(defNotAccess, 0);

                svrConfig.Gerneral.Language = BitConverter.ToInt32(serverLanguage, 0);
                svrConfig.Gerneral.MainLogoData = d_logoPicture;

                // 긴급 상황 정보 얻기
                svrConfig.Emergency.fireRange = BitConverter.ToInt32(fireRange, 0);
                svrConfig.Emergency.fireOpen = BitConverter.ToInt32(fireOpen, 0);
                svrConfig.Emergency.fireAlarm = BitConverter.ToInt32(fireAlarm, 0);
                svrConfig.Emergency.fireFinish = BitConverter.ToInt32(fireFinish, 0);
                svrConfig.Emergency.panicRange = BitConverter.ToInt32(panicRange, 0);
                svrConfig.Emergency.panicOpen = BitConverter.ToInt32(panicOpen, 0);
                svrConfig.Emergency.panicAlarm = BitConverter.ToInt32(panicAlarm, 0);
                svrConfig.Emergency.panicFinish = BitConverter.ToInt32(panicFinish, 0);
                svrConfig.Emergency.crisisRange = BitConverter.ToInt32(crisisRange, 0);
                svrConfig.Emergency.crisisOpen = BitConverter.ToInt32(crisisOpen, 0);
                svrConfig.Emergency.crisisAlarm = BitConverter.ToInt32(crisisAlarm, 0);
                svrConfig.Emergency.crisisFinish = BitConverter.ToInt32(crisisFinish, 0);
                // 기타

                if (svrConfig.Gerneral.accesslogdays < 0) svrConfig.Gerneral.accesslogdays = 0;
                if (svrConfig.Gerneral.accesslogdays > 5000) svrConfig.Gerneral.accesslogdays = 5000;
                if (svrConfig.Gerneral.eventlogdays < 0) svrConfig.Gerneral.eventlogdays = 0;
                if (svrConfig.Gerneral.eventlogdays > 5000) svrConfig.Gerneral.eventlogdays = 5000;
                if (svrConfig.Gerneral.cmddowndays < 0) svrConfig.Gerneral.cmddowndays = 0;
                if (svrConfig.Gerneral.cmddowndays > 5000) svrConfig.Gerneral.cmddowndays = 5000;


                //svrConfig.Gerneral.FaceServerAuth = BitConverter.ToInt32(d_faceServerAuth, 0);
                //svrConfig.Gerneral.FaceSerial = Common.GetString(d_faceSerial, 0, (int)BitConverter.ToInt32(l_faceSerial, 0));

                //#Elevator
                if (svrConfig.Gerneral.BasementFloorCount < 0)
                    svrConfig.Gerneral.BasementFloorCount = 0;
                else
                    svrConfig.Gerneral.BasementFloorCount = BitConverter.ToInt32(d_BasementCount, 0);

                if (svrConfig.Gerneral.GroundFloorCount < 0)
                    svrConfig.Gerneral.GroundFloorCount = 10;
                else
                    svrConfig.Gerneral.GroundFloorCount = BitConverter.ToInt32(d_GroundCount, 0);
                
                //~#Elevator

            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                // Modify Failure Value
                svrConfig.MasterPwd = "1";
                svrConfig.Gerneral.authdata = 0;
                svrConfig.FingerPrint.regSameFp = 0;
                svrConfig.FingerPrint.regFpNum = 3;
                svrConfig.uidCipher = 4;
                svrConfig.tidCipher = 4;
                svrConfig.FingerPrint.downFpNum = 10;
                svrConfig.FingerPrint.fillFingerEmploye = 0; // 지문입력 안채움
                svrConfig.Gerneral.blockingTime = 0;
                svrConfig.Gerneral.encryptedPacket = 0;
                svrConfig.Gerneral.encryptedUserinfo = 0;
            }
            else
            {
                log.Error("[R:tConfig] Fail to get config infomation");
                //bResult = false;
            }

            // FingerOrder 문제있으면 기본값으로 대치함(2017.06.16 by kks)
            if (string.IsNullOrEmpty(svrConfig.FingerPrint.fingerOrder.Trim()) || svrConfig.FingerPrint.fingerOrder.Length != 10)
                svrConfig.FingerPrint.fingerOrder = Global.DEF_FINGER_ORDER;

            return svrConfig;
        }

        public bool SetServerConfig(ServerConfig svrConfig)
        {
            string dnTime = "";
            dnTime = string.Format("{0}{1}", svrConfig.Gerneral.downtime[0], svrConfig.Gerneral.downtime[1]);
            int dnTimeLen = dnTime.Length;
            int longLen = 4;

            if (svrConfig.Gerneral.minVid > svrConfig.Gerneral.maxVid)
            {
                int nTempMin = svrConfig.Gerneral.minVid;
                svrConfig.Gerneral.minVid = svrConfig.Gerneral.maxVid;
                svrConfig.Gerneral.maxVid = nTempMin;
            }

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tConfig", 58, "",
                    "L_UniqueType", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.uniquetype, longLen,
                    "L_RegSameFp", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.regSameFp, longLen,
                    "L_AutoDown", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.autodown, longLen,
                    "L_AutoDownOnlyConnTerminal", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.autoSynUserOnlyConnTerminal, longLen,
                    "C_DownTime", UDBClient.DefColType.COL_CHAR, dnTime, Common.GetLength(dnTime),
                    "L_AutoUp", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.autoup, longLen,
                    "L_FpNum", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.regFpNum, longLen,
                    "L_UidCipher", UDBClient.DefColType.COL_LONG, svrConfig.uidCipher, longLen,
                    "L_TidCipher", UDBClient.DefColType.COL_LONG, svrConfig.tidCipher, longLen,
                    "L_UniqueCipher", UDBClient.DefColType.COL_LONG, svrConfig.uniqueCipher, longLen,
                    "L_MinVID", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.minVid, longLen,
                    "L_MaxVID", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.maxVid, longLen,
                    "L_UseVID", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.useVid, longLen,
                    "L_tSockPort", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.tSockPort, longLen,
                    "L_PollTime", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.polltime, longLen,
                    "L_SaveMode", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.savemode, longLen,
                    "L_DoorEvent", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.doorevent, longLen,
                    "C_PicturePath", UDBClient.DefColType.COL_VCHAR, svrConfig.Gerneral.picturepath, Common.GetLength(svrConfig.Gerneral.picturepath),
                    "C_JpegPath", UDBClient.DefColType.COL_VCHAR, svrConfig.Gerneral.picturepath2, Common.GetLength(svrConfig.Gerneral.picturepath2),
                    "L_IsUserOverwrite", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.IsUserOverwrite, longLen,
                    "L_TemplateFormat", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.TemplateFormat, longLen,
                    "L_FingerFormat", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.FingerFormat, longLen,
                    "L_IsAuthorizedFingerSave", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.IsAuthorizedFingerSave, longLen,
                    "L_IsUnAuthorizedFingerSave", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.IsUnAuthorizedFingerSave, longLen,
                    "C_FingerPath", UDBClient.DefColType.COL_VCHAR, svrConfig.FingerPrint.FingerPath, Common.GetLength(svrConfig.FingerPrint.FingerPath),
                    "L_TransPicture", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.transPicture, longLen,
                    "L_Blacklist", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.blacklist, longLen,
                    "L_ACCESSLOGDAYS", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.accesslogdays, longLen,
                    "L_EVENTLOGDAYS", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.eventlogdays, longLen,
                    "L_CMDDOWNDAYS", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.cmddowndays, longLen,
                    "L_AuthData", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.authdata, longLen,
                    "L_FillFingerEmploye", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.fillFingerEmploye, longLen,
                    "L_DownFpNum", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.downFpNum, longLen,
                    "C_FingerOrder", UDBClient.DefColType.COL_CHAR, svrConfig.FingerPrint.fingerOrder, Common.GetLength(svrConfig.FingerPrint.fingerOrder),
                    "L_BlockingTime", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.blockingTime, longLen,
                    "L_EncryptedPacket", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.encryptedPacket, longLen,
                    "L_EncryptedUserinfo", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.encryptedUserinfo, longLen,
                    "L_AdminRestrict", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.adminRestrict, longLen,
                    "L_DefaultNotAccess", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.defNotAccess, longLen,
                    "L_LoginUniqueID", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.LoginAsUniqueID, longLen,
                // 긴급 상황 정보 얻기
                    "L_FireRange", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.fireRange, longLen,
                    "L_FireOpen", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.fireOpen, longLen,
                    "L_FireAlarm", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.fireAlarm, longLen,
                    "L_FireFinish", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.fireFinish, longLen,
                    "L_PanicRange", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.panicRange, longLen,
                    "L_PanicOpen", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.panicOpen, longLen,
                    "L_PanicAlarm", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.panicAlarm, longLen,
                    "L_PanicFinish", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.panicFinish, longLen,
                    "L_CrisisRange", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.crisisRange, longLen,
                    "L_CrisisOpen", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.crisisOpen, longLen,
                    "L_CrisisAlarm", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.crisisAlarm, longLen,
                    "L_CrisisFinish", UDBClient.DefColType.COL_LONG, svrConfig.Emergency.crisisFinish, longLen,
                    "L_FindUserByFP", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.FindUserByFP, longLen,

                    "L_ServerLanguage", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.Language, longLen,
                    "B_MainLogoPicture", UDBClient.DefColType.COL_LVBINARY, svrConfig.Gerneral.MainLogoData, Common.GetLength(svrConfig.Gerneral.MainLogoData),
                    "L_LFDLevel", UDBClient.DefColType.COL_LONG, svrConfig.FingerPrint.LiveDetectLevel, longLen,                

                    //#Elevator
                    "L_Basement", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.BasementFloorCount, longLen,
                    "L_Ground", UDBClient.DefColType.COL_LONG, svrConfig.Gerneral.GroundFloorCount, longLen
                    //~#Elevator
                    );

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:tConfig] Fail to set Server Config");
                return false;
            }

            return true;
        }
        #endregion

        #region Get Set Password Configuration
        //public void GetPasswordConfig()
        //{
        //    byte[] nLengthMin = new byte[4];
        //    byte[] nLengthMax = new byte[4];
        //    byte[] nDayLimit = new byte[4];
        //    byte[] szNotAllowOldPW = new byte[2];
        //    byte[] nWrongLimit = new byte[4];
        //    byte[] szNotAllowDupChar = new byte[2];
        //    byte[] szFirstChgPW = new byte[2];
        //    byte[] szUpperLowerSame = new byte[2];
        //    byte[] szNotAllowSameID = new byte[2];
        //    byte[] szCreateOpt = new byte[2];
        //    byte[] szOptUpper = new byte[2];
        //    byte[] szOptLower = new byte[2];
        //    byte[] szOptNumber = new byte[2];
        //    byte[] szOptSymbol = new byte[2];
        //    byte[] nInitValue = new byte[4];
        //    byte[] szInitPwd = new byte[SIZE.REMOTEPWD + 1];
        //    byte[] l_szNotAllowOldPW = new byte[4];
        //    byte[] l_szNotAllowDupChar = new byte[4];
        //    byte[] l_szFirstChgPW = new byte[4];
        //    byte[] l_szUpperLowerSame = new byte[4];
        //    byte[] l_szNotAllowSameID = new byte[4];
        //    byte[] l_szCreateOpt = new byte[4];
        //    byte[] l_szOptUpper = new byte[4];
        //    byte[] l_szOptLower = new byte[4];
        //    byte[] l_szOptNumber = new byte[4];
        //    byte[] l_szOptSymbol = new byte[4];
        //    byte[] l_szInitPwd = new byte[4];
        //    byte[] len = new byte[4];

        //    byte retVal = SocketManager.UDBClient.dbRecordRead("tPWConfig", 16, "",
        //        "L_LengthMin", UDBClient.DefColType.COL_LONG, nLengthMin, nLengthMin.Length, len,
        //        "L_LengthMax", UDBClient.DefColType.COL_LONG, nLengthMax, nLengthMax.Length, len,
        //        "L_DayLimit", UDBClient.DefColType.COL_LONG, nDayLimit, nDayLimit.Length, len,
        //        "C_NotAllowOldPW", UDBClient.DefColType.COL_CHAR, szNotAllowOldPW, szNotAllowOldPW.Length, l_szNotAllowOldPW,
        //        "L_WrongLimit", UDBClient.DefColType.COL_LONG, nWrongLimit, nWrongLimit.Length, len,
        //        "C_NotAllowDupChar", UDBClient.DefColType.COL_CHAR, szNotAllowDupChar, szNotAllowDupChar.Length, l_szNotAllowDupChar,
        //        "C_FirstChgPW", UDBClient.DefColType.COL_CHAR, szFirstChgPW, szFirstChgPW.Length, l_szFirstChgPW,
        //        "C_UpperLowerSame", UDBClient.DefColType.COL_CHAR, szUpperLowerSame, szUpperLowerSame.Length, l_szUpperLowerSame,
        //        "C_NotAllowSameID", UDBClient.DefColType.COL_CHAR, szNotAllowSameID, szNotAllowSameID.Length, l_szNotAllowSameID,
        //        "C_CreateOpt", UDBClient.DefColType.COL_CHAR, szCreateOpt, szCreateOpt.Length, l_szCreateOpt,
        //        "C_OptUpper", UDBClient.DefColType.COL_CHAR, szOptUpper, szOptUpper.Length, l_szOptUpper,
        //        "C_OptLower", UDBClient.DefColType.COL_CHAR, szOptLower, szOptLower.Length, l_szOptLower,
        //        "C_OptNumeric", UDBClient.DefColType.COL_CHAR, szOptNumber, szOptNumber.Length, l_szOptNumber,
        //        "C_OptSymbol", UDBClient.DefColType.COL_CHAR, szOptSymbol, szOptSymbol.Length, l_szOptSymbol,
        //        "L_InitValue", UDBClient.DefColType.COL_LONG, nInitValue, nInitValue.Length, len,
        //        "C_InitPwd", UDBClient.DefColType.COL_CHAR, szInitPwd, szInitPwd.Length, l_szInitPwd);

        //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        SystemConfig.PwdConfig.nDayLimit = BitConverter.ToInt32(nDayLimit, 0);
        //        SystemConfig.PwdConfig.nInitValue = BitConverter.ToInt32(nInitValue, 0);
        //        SystemConfig.PwdConfig.nLengthMax = BitConverter.ToInt32(nLengthMax, 0);
        //        SystemConfig.PwdConfig.nLengthMin = BitConverter.ToInt32(nLengthMin, 0);
        //        SystemConfig.PwdConfig.nWrongLimit = BitConverter.ToInt32(nWrongLimit, 0);
        //        SystemConfig.PwdConfig.szCreateOpt = Common.GetString(szCreateOpt, 0, BitConverter.ToInt32(l_szCreateOpt, 0));
        //        SystemConfig.PwdConfig.szFirstChgPW = Common.GetString(szFirstChgPW, 0, BitConverter.ToInt32(l_szFirstChgPW, 0));
        //        SystemConfig.PwdConfig.szInitPwd = Common.GetString(szInitPwd, 0, BitConverter.ToInt32(l_szInitPwd, 0));
        //        SystemConfig.PwdConfig.szNotAllowDupChar = Common.GetString(szNotAllowDupChar, 0, BitConverter.ToInt32(l_szNotAllowDupChar, 0));
        //        SystemConfig.PwdConfig.szNotAllowOldPW = Common.GetString(szNotAllowOldPW, 0, BitConverter.ToInt32(l_szNotAllowOldPW, 0));
        //        SystemConfig.PwdConfig.szNotAllowSameID = Common.GetString(szNotAllowSameID, 0, BitConverter.ToInt32(l_szNotAllowSameID, 0));
        //        SystemConfig.PwdConfig.szOptLower = Common.GetString(szOptLower, 0, BitConverter.ToInt32(l_szOptLower, 0));
        //        SystemConfig.PwdConfig.szOptNumber = Common.GetString(szOptNumber, 0, BitConverter.ToInt32(l_szOptNumber, 0));
        //        SystemConfig.PwdConfig.szOptSymbol = Common.GetString(szOptSymbol, 0, BitConverter.ToInt32(l_szOptSymbol, 0));
        //        SystemConfig.PwdConfig.szOptUpper = Common.GetString(szOptUpper, 0, BitConverter.ToInt32(l_szOptUpper, 0));
        //        SystemConfig.PwdConfig.szUpperLowerSame = Common.GetString(szUpperLowerSame, 0, BitConverter.ToInt32(l_szUpperLowerSame, 0));


        //        //bResult = true;
        //    }
        //    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
        //    {
        //        // Modify Failure Value
        //    }
        //    else
        //    {
        //        log.Error("[R:tPWConfig] Fail to get Password Config");
        //        //bResult = false;
        //    }
        //}
        public PasswordConfig GetPasswordConfig()
        {
            PasswordConfig pwdConfig = new PasswordConfig();

            byte[] nLengthMin = new byte[4];
            byte[] nLengthMax = new byte[4];
            byte[] nDayLimit = new byte[4];
            byte[] szNotAllowOldPW = new byte[2];
            byte[] nWrongLimit = new byte[4];
            byte[] szNotAllowDupChar = new byte[2];
            byte[] szFirstChgPW = new byte[2];
            byte[] szUpperLowerSame = new byte[2];
            byte[] szNotAllowSameID = new byte[2];
            byte[] szCreateOpt = new byte[2];
            byte[] szOptUpper = new byte[2];
            byte[] szOptLower = new byte[2];
            byte[] szOptNumber = new byte[2];
            byte[] szOptSymbol = new byte[2];
            byte[] nInitValue = new byte[4];
            byte[] szInitPwd = new byte[SIZE.REMOTEPWD + 1];
            byte[] l_szNotAllowOldPW = new byte[4];
            byte[] l_szNotAllowDupChar = new byte[4];
            byte[] l_szFirstChgPW = new byte[4];
            byte[] l_szUpperLowerSame = new byte[4];
            byte[] l_szNotAllowSameID = new byte[4];
            byte[] l_szCreateOpt = new byte[4];
            byte[] l_szOptUpper = new byte[4];
            byte[] l_szOptLower = new byte[4];
            byte[] l_szOptNumber = new byte[4];
            byte[] l_szOptSymbol = new byte[4];
            byte[] l_szInitPwd = new byte[4];
            byte[] len = new byte[4];

            byte retVal = SocketManager.UDBClient.dbRecordRead("tPWConfig", 16, "",
                "L_LengthMin", UDBClient.DefColType.COL_LONG, nLengthMin, nLengthMin.Length, len,
                "L_LengthMax", UDBClient.DefColType.COL_LONG, nLengthMax, nLengthMax.Length, len,
                "L_DayLimit", UDBClient.DefColType.COL_LONG, nDayLimit, nDayLimit.Length, len,
                "C_NotAllowOldPW", UDBClient.DefColType.COL_CHAR, szNotAllowOldPW, szNotAllowOldPW.Length, l_szNotAllowOldPW,
                "L_WrongLimit", UDBClient.DefColType.COL_LONG, nWrongLimit, nWrongLimit.Length, len,
                "C_NotAllowDupChar", UDBClient.DefColType.COL_CHAR, szNotAllowDupChar, szNotAllowDupChar.Length, l_szNotAllowDupChar,
                "C_FirstChgPW", UDBClient.DefColType.COL_CHAR, szFirstChgPW, szFirstChgPW.Length, l_szFirstChgPW,
                "C_UpperLowerSame", UDBClient.DefColType.COL_CHAR, szUpperLowerSame, szUpperLowerSame.Length, l_szUpperLowerSame,
                "C_NotAllowSameID", UDBClient.DefColType.COL_CHAR, szNotAllowSameID, szNotAllowSameID.Length, l_szNotAllowSameID,
                "C_CreateOpt", UDBClient.DefColType.COL_CHAR, szCreateOpt, szCreateOpt.Length, l_szCreateOpt,
                "C_OptUpper", UDBClient.DefColType.COL_CHAR, szOptUpper, szOptUpper.Length, l_szOptUpper,
                "C_OptLower", UDBClient.DefColType.COL_CHAR, szOptLower, szOptLower.Length, l_szOptLower,
                "C_OptNumeric", UDBClient.DefColType.COL_CHAR, szOptNumber, szOptNumber.Length, l_szOptNumber,
                "C_OptSymbol", UDBClient.DefColType.COL_CHAR, szOptSymbol, szOptSymbol.Length, l_szOptSymbol,
                "L_InitValue", UDBClient.DefColType.COL_LONG, nInitValue, nInitValue.Length, len,
                "C_InitPwd", UDBClient.DefColType.COL_CHAR, szInitPwd, szInitPwd.Length, l_szInitPwd);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                pwdConfig.nDayLimit = BitConverter.ToInt32(nDayLimit, 0);
                pwdConfig.nInitValue = BitConverter.ToInt32(nInitValue, 0);
                pwdConfig.nLengthMax = BitConverter.ToInt32(nLengthMax, 0);
                pwdConfig.nLengthMin = BitConverter.ToInt32(nLengthMin, 0);
                pwdConfig.nWrongLimit = BitConverter.ToInt32(nWrongLimit, 0);
                pwdConfig.szCreateOpt = Common.GetString(szCreateOpt, 0, BitConverter.ToInt32(l_szCreateOpt, 0));
                pwdConfig.szFirstChgPW = Common.GetString(szFirstChgPW, 0, BitConverter.ToInt32(l_szFirstChgPW, 0));
                pwdConfig.szInitPwd = Common.GetString(szInitPwd, 0, BitConverter.ToInt32(l_szInitPwd, 0));
                pwdConfig.szNotAllowDupChar = Common.GetString(szNotAllowDupChar, 0, BitConverter.ToInt32(l_szNotAllowDupChar, 0));
                pwdConfig.szNotAllowOldPW = Common.GetString(szNotAllowOldPW, 0, BitConverter.ToInt32(l_szNotAllowOldPW, 0));
                pwdConfig.szNotAllowSameID = Common.GetString(szNotAllowSameID, 0, BitConverter.ToInt32(l_szNotAllowSameID, 0));
                pwdConfig.szOptLower = Common.GetString(szOptLower, 0, BitConverter.ToInt32(l_szOptLower, 0));
                pwdConfig.szOptNumber = Common.GetString(szOptNumber, 0, BitConverter.ToInt32(l_szOptNumber, 0));
                pwdConfig.szOptSymbol = Common.GetString(szOptSymbol, 0, BitConverter.ToInt32(l_szOptSymbol, 0));
                pwdConfig.szOptUpper = Common.GetString(szOptUpper, 0, BitConverter.ToInt32(l_szOptUpper, 0));
                pwdConfig.szUpperLowerSame = Common.GetString(szUpperLowerSame, 0, BitConverter.ToInt32(l_szUpperLowerSame, 0));

                //bResult = true;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                // Modify Failure Value
            }
            else
            {
                log.Error("[R:tPWConfig] Fail to get Password Config");
                //bResult = false;
            }

            return pwdConfig;
        }
        //public bool SetPasswordConfig()
        //{
        //    int longLen = 4;

        //    byte retVal = SocketManager.UDBClient.dbRecordUpdate("tPWConfig", 16, "",
        //        "L_LengthMin", UDBClient.DefColType.COL_LONG, SystemConfig.PwdConfig.nLengthMin, longLen,
        //        "L_LengthMax", UDBClient.DefColType.COL_LONG, SystemConfig.PwdConfig.nLengthMax, longLen,
        //        "L_DayLimit", UDBClient.DefColType.COL_LONG, SystemConfig.PwdConfig.nDayLimit, longLen,
        //        "C_NotAllowOldPW", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szNotAllowOldPW, Common.GetLength(SystemConfig.PwdConfig.szNotAllowOldPW),
        //        "L_WrongLimit", UDBClient.DefColType.COL_LONG, SystemConfig.PwdConfig.nWrongLimit, longLen,
        //        "C_NotAllowDupChar", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szNotAllowDupChar, Common.GetLength(SystemConfig.PwdConfig.szNotAllowDupChar),
        //        "C_FirstChgPW", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szFirstChgPW, Common.GetLength(SystemConfig.PwdConfig.szFirstChgPW),
        //        "C_UpperLowerSame", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szUpperLowerSame, Common.GetLength(SystemConfig.PwdConfig.szUpperLowerSame),
        //        "C_NotAllowSameID", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szNotAllowSameID, Common.GetLength(SystemConfig.PwdConfig.szNotAllowSameID),
        //        "C_CreateOpt", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szCreateOpt, Common.GetLength(SystemConfig.PwdConfig.szCreateOpt),
        //        "C_OptUpper", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szOptUpper, Common.GetLength(SystemConfig.PwdConfig.szOptUpper),
        //        "C_OptLower", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szOptLower, Common.GetLength(SystemConfig.PwdConfig.szOptLower),
        //        "C_OptNumeric", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szOptNumber, Common.GetLength(SystemConfig.PwdConfig.szOptNumber),
        //        "C_OptSymbol", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szOptSymbol, Common.GetLength(SystemConfig.PwdConfig.szOptSymbol),
        //        "L_InitValue", UDBClient.DefColType.COL_LONG, SystemConfig.PwdConfig.nInitValue, longLen,
        //        "C_InitPwd", UDBClient.DefColType.COL_CHAR, SystemConfig.PwdConfig.szInitPwd, Common.GetLength(SystemConfig.PwdConfig.szInitPwd));


        //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        log.Error("[U:tPWConfig] Fail to set Password Config");
        //        return false;
        //    }

        //    return true;
        //}
        public bool SetPasswordConfig(PasswordConfig pwdConfig)
        {
            int longLen = 4;

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tPWConfig", 16, "",
                "L_LengthMin", UDBClient.DefColType.COL_LONG, pwdConfig.nLengthMin, longLen,
                "L_LengthMax", UDBClient.DefColType.COL_LONG, pwdConfig.nLengthMax, longLen,
                "L_DayLimit", UDBClient.DefColType.COL_LONG, pwdConfig.nDayLimit, longLen,
                "C_NotAllowOldPW", UDBClient.DefColType.COL_CHAR, pwdConfig.szNotAllowOldPW, Common.GetLength(pwdConfig.szNotAllowOldPW),
                "L_WrongLimit", UDBClient.DefColType.COL_LONG, pwdConfig.nWrongLimit, longLen,
                "C_NotAllowDupChar", UDBClient.DefColType.COL_CHAR, pwdConfig.szNotAllowDupChar, Common.GetLength(pwdConfig.szNotAllowDupChar),
                "C_FirstChgPW", UDBClient.DefColType.COL_CHAR, pwdConfig.szFirstChgPW, Common.GetLength(pwdConfig.szFirstChgPW),
                "C_UpperLowerSame", UDBClient.DefColType.COL_CHAR, pwdConfig.szUpperLowerSame, Common.GetLength(pwdConfig.szUpperLowerSame),
                "C_NotAllowSameID", UDBClient.DefColType.COL_CHAR, pwdConfig.szNotAllowSameID, Common.GetLength(pwdConfig.szNotAllowSameID),
                "C_CreateOpt", UDBClient.DefColType.COL_CHAR, pwdConfig.szCreateOpt, Common.GetLength(pwdConfig.szCreateOpt),
                "C_OptUpper", UDBClient.DefColType.COL_CHAR, pwdConfig.szOptUpper, Common.GetLength(pwdConfig.szOptUpper),
                "C_OptLower", UDBClient.DefColType.COL_CHAR, pwdConfig.szOptLower, Common.GetLength(pwdConfig.szOptLower),
                "C_OptNumeric", UDBClient.DefColType.COL_CHAR, pwdConfig.szOptNumber, Common.GetLength(pwdConfig.szOptNumber),
                "C_OptSymbol", UDBClient.DefColType.COL_CHAR, pwdConfig.szOptSymbol, Common.GetLength(pwdConfig.szOptSymbol),
                "L_InitValue", UDBClient.DefColType.COL_LONG, pwdConfig.nInitValue, longLen,
                "C_InitPwd", UDBClient.DefColType.COL_CHAR, pwdConfig.szInitPwd, Common.GetLength(pwdConfig.szInitPwd));

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:tPWConfig] Fail to set Password Config");
                return false;
            }
            return true;
        }
        #endregion

        #region Get Set Mail Configuration
        public MailConfig GetMailConfig()
        {
            MailConfig config = null;

            byte[] nMailFlag = new byte[4];
            byte[] nMailPort = new byte[4];
            byte[] nDisconnect = new byte[4];
            byte[] nCoverOpen = new byte[4];
            byte[] nDoorPick = new byte[4];
            byte[] nNotClose = new byte[4];
            byte[] nLockError = new byte[4];
            byte[] nEmergency = new byte[4];
            byte[] nExternal = new byte[4];
            byte[] nBlacklist = new byte[4];
            byte[] nCounterError = new byte[4];
            //byte[] nTailGateError = new byte[4];
            byte[] nMailSecurity = new byte[4];

            byte[] nDuress = new byte[4];
            byte[] nACUAlarm = new byte[4];
            byte[] nMatchingFail = new byte[4];
            byte[] nAttachPicture = new byte[4];
            byte[] nNoPermission = new byte[4];

            byte[] sMailServer = new byte[128];
            byte[] sMailID = new byte[128];
            byte[] sMailPWD = new byte[128];
            byte[] sMailSender = new byte[128];
            byte[] sMailFROM = new byte[128];
            byte[] sMailTO = new byte[256];
            byte[] sMailCC = new byte[256];
            byte[] sMailBCC = new byte[256];
            byte[] l_sMailServer = new byte[4];
            byte[] l_sMailID = new byte[4];
            byte[] l_sMailPWD = new byte[4];
            byte[] l_sMailSender = new byte[4];
            byte[] l_sMailFROM = new byte[4];
            byte[] l_sMailTO = new byte[4];
            byte[] l_sMailCC = new byte[4];
            byte[] l_sMailBCC = new byte[4];

            byte[] len = new byte[4];

            // 메일 설정값 얻기

            byte retVal = SocketManager.UDBClient.dbRecordRead("tMailConfig", 25, "",
                                "L_MailFlag", UDBClient.DefColType.COL_LONG, nMailFlag, 4, len,
                                "C_MailServer", UDBClient.DefColType.COL_VCHAR, sMailServer, sMailServer.Length, l_sMailServer,
                                "L_MailPort", UDBClient.DefColType.COL_LONG, nMailPort, 4, len,
                                "C_MailID", UDBClient.DefColType.COL_VCHAR, sMailID, sMailID.Length, l_sMailID,
                                "C_MailPWD", UDBClient.DefColType.COL_VCHAR, sMailPWD, sMailPWD.Length, l_sMailPWD,
                                "C_MailSender", UDBClient.DefColType.COL_VCHAR, sMailSender, sMailSender.Length, l_sMailSender,
                                "C_MailFROM", UDBClient.DefColType.COL_VCHAR, sMailFROM, sMailFROM.Length, l_sMailFROM,
                                "C_MailTO", UDBClient.DefColType.COL_VCHAR, sMailTO, sMailTO.Length, l_sMailTO,
                                "C_MailCC", UDBClient.DefColType.COL_VCHAR, sMailCC, sMailCC.Length, l_sMailCC,
                                "C_MailBCC", UDBClient.DefColType.COL_VCHAR, sMailBCC, sMailBCC.Length, l_sMailBCC,
                                "L_Disconnect", UDBClient.DefColType.COL_LONG, nDisconnect, 4, len,
                                "L_CoverOpen", UDBClient.DefColType.COL_LONG, nCoverOpen, 4, len,
                                "L_DoorPick", UDBClient.DefColType.COL_LONG, nDoorPick, 4, len,
                                "L_NotClose", UDBClient.DefColType.COL_LONG, nNotClose, 4, len,
                                "L_LockError", UDBClient.DefColType.COL_LONG, nLockError, 4, len,
                                "L_Emergency", UDBClient.DefColType.COL_LONG, nEmergency, 4, len,
                                "L_External", UDBClient.DefColType.COL_LONG, nExternal, 4, len,
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, nBlacklist, 4, len,
                                "L_CounterError", UDBClient.DefColType.COL_LONG, nCounterError, 4, len,
                                //"L_TailGateError", UDBClient.DefColType.COL_LONG, nTailGateError, 4, len,
                                "L_MatchingFail", UDBClient.DefColType.COL_LONG, nMatchingFail, 4, len,
                                "L_AttachPicture", UDBClient.DefColType.COL_LONG, nAttachPicture, 4, len,
                                "L_Security", UDBClient.DefColType.COL_LONG, nMailSecurity, 4, len,
                                "L_DuressFinger", UDBClient.DefColType.COL_LONG, nDuress, 4, len,
                                "L_ACU", UDBClient.DefColType.COL_LONG, nACUAlarm, 4, len,
                                "L_NoPermission", UDBClient.DefColType.COL_LONG, nNoPermission, 4, len
                                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                config = new MailConfig();

                config.nMailFlag = BitConverter.ToInt32(nMailFlag, 0);
                config.nAttachPicture = BitConverter.ToInt32(nAttachPicture, 0);
                config.nSecurity = BitConverter.ToInt32(nMailSecurity, 0);

                config.sMailServer = Common.GetString(sMailServer, 0, BitConverter.ToInt32(l_sMailServer, 0));
                config.nMailPort = BitConverter.ToInt32(nMailPort, 0);
                config.sMailID = Common.GetString(sMailID, 0, BitConverter.ToInt32(l_sMailID, 0));
                config.sMailPWD = Common.GetString(sMailPWD, 0, BitConverter.ToInt32(l_sMailPWD, 0));
                config.sMailSender = Common.GetString(sMailSender, 0, BitConverter.ToInt32(l_sMailSender, 0));
                config.sMailFROM = Common.GetString(sMailFROM, 0, BitConverter.ToInt32(l_sMailFROM, 0));
                config.sMailTO = Common.GetString(sMailTO, 0, BitConverter.ToInt32(l_sMailTO, 0));
                config.sMailCC = Common.GetString(sMailCC, 0, BitConverter.ToInt32(l_sMailCC, 0));
                config.sMailBCC = Common.GetString(sMailBCC, 0, BitConverter.ToInt32(l_sMailBCC, 0));

                config.nDisconnect = BitConverter.ToInt32(nDisconnect, 0);
                config.nCoverOpen = BitConverter.ToInt32(nCoverOpen, 0);
                config.nDoorPick = BitConverter.ToInt32(nDoorPick, 0);
                config.nNotClose = BitConverter.ToInt32(nNotClose, 0);
                config.nLockError = BitConverter.ToInt32(nLockError, 0);
                config.nEmergency = BitConverter.ToInt32(nEmergency, 0);
                config.nExternal = BitConverter.ToInt32(nExternal, 0);
                config.nBlacklist = BitConverter.ToInt32(nBlacklist, 0);
                config.nCounterError = BitConverter.ToInt32(nCounterError, 0);
                //config.nTailGateError = BitConverter.ToInt32(nTailGateError, 0);
                config.nMatchingFail = BitConverter.ToInt32(nMatchingFail, 0);
                config.nDuress = BitConverter.ToInt32(nDuress, 0);
                config.nNoPermission = BitConverter.ToInt32(nNoPermission, 0);

                config.ACUAlarm.SetBits(BitConverter.ToInt32(nACUAlarm, 0));
            }
            else
            {
                log.Error("[R:tMailConfig] Fail to get Mail_Config.!!!");
            }
            return config;
        }

        public bool SetMailConfig(MailConfig config)
        {
            // 메일 설정값 저장
            int len = 4;
            int d_acuAlarm = config.ACUAlarm.GetValue();

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tMailConfig", 25, "",
                                "L_MailFlag", UDBClient.DefColType.COL_LONG, config.nMailFlag, len,
                                "C_MailServer", UDBClient.DefColType.COL_VCHAR, config.sMailServer, Common.GetLength(config.sMailServer),
                                "L_MailPort", UDBClient.DefColType.COL_LONG, config.nMailPort, len,
                                "C_MailID", UDBClient.DefColType.COL_VCHAR, config.sMailID, Common.GetLength(config.sMailID),
                                "C_MailPWD", UDBClient.DefColType.COL_VCHAR, config.sMailPWD, Common.GetLength(config.sMailPWD),
                                "C_MailSender", UDBClient.DefColType.COL_VCHAR, config.sMailSender, Common.GetLength(config.sMailSender),
                                "C_MailFROM", UDBClient.DefColType.COL_VCHAR, config.sMailFROM, Common.GetLength(config.sMailFROM),
                                "C_MailTO", UDBClient.DefColType.COL_VCHAR, config.sMailTO, Common.GetLength(config.sMailTO),
                                "C_MailCC", UDBClient.DefColType.COL_VCHAR, config.sMailCC, Common.GetLength(config.sMailCC),
                                "C_MailBCC", UDBClient.DefColType.COL_VCHAR, config.sMailBCC, Common.GetLength(config.sMailBCC),
                                "L_Disconnect", UDBClient.DefColType.COL_LONG, config.nDisconnect, len,
                                "L_CoverOpen", UDBClient.DefColType.COL_LONG, config.nCoverOpen, len,
                                "L_DoorPick", UDBClient.DefColType.COL_LONG, config.nDoorPick, len,
                                "L_NotClose", UDBClient.DefColType.COL_LONG, config.nNotClose, len,
                                "L_LockError", UDBClient.DefColType.COL_LONG, config.nLockError, len,
                                "L_Emergency", UDBClient.DefColType.COL_LONG, config.nEmergency, len,
                                "L_External", UDBClient.DefColType.COL_LONG, config.nExternal, len,
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, config.nBlacklist, len,
                                "L_CounterError", UDBClient.DefColType.COL_LONG, config.nCounterError, len,
                                //"L_TailGateError", UDBClient.DefColType.COL_LONG, config.nTailGateError, len,
                                "L_MatchingFail", UDBClient.DefColType.COL_LONG, config.nMatchingFail, len,
                                "L_AttachPicture", UDBClient.DefColType.COL_LONG, config.nAttachPicture, len,
                                "L_Security", UDBClient.DefColType.COL_LONG, config.nSecurity, len,
                                "L_DuressFinger", UDBClient.DefColType.COL_LONG, config.nDuress, len,
                                "L_ACU", UDBClient.DefColType.COL_LONG, d_acuAlarm, len,
                                "L_NoPermission", UDBClient.DefColType.COL_LONG, config.nNoPermission, len);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:tMailConfig] Fail to update Mail_Config.!!!");
                return false;
            }

            return true;
        }
        #endregion

        #region Get Set TNA Configuration
        public TimeAttendance GetWorkConfig()
        {
            TimeAttendance config = null;

            byte[] moneyDigit = new byte[4];
            byte[] timeShape = new byte[4];
            byte[] minuteDigit = new byte[4];
            byte[] sumPeriodType = new byte[4];
            byte[] sumStartDay = new byte[4];
            byte[] autoExecTime = new byte[4];
            byte[] wLastResultDate = new byte[10];
            byte[] wLastSumDate = new byte[10];
            byte[] wLastSumWeek = new byte[4];
            byte[] nStartWeekDay = new byte[4];
            byte[] nAlarmWeekTotal = new byte[4];
            byte[] nAlarmWeekExtra = new byte[4];
            byte[] neisUsed = new byte[4];
            byte[] neisSavePath = new byte[256];
            byte[] saeallUsed = new byte[4];
            // 시도 행정 기능 추가 - 191209 otk
            byte[] sidoUsed = new Byte[4];
            byte[] sidoSavePath = new byte[256];
            byte[] l_sidoSavePath = new byte[4];

            byte[] l_wLastResultDate = new byte[4];
            byte[] l_wLastSumDate = new byte[4];
            byte[] l_neisSavePath = new byte[4];
            byte[] len = new byte[4];

            // 메일 설정값 얻기

            byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkConfig", 17, "",               // 15 -> 17 시도행정추가 otk
                            "L_MoneyDigit", UDBClient.DefColType.COL_LONG, moneyDigit, moneyDigit.Length, len,
                            "L_TimeShape", UDBClient.DefColType.COL_LONG, timeShape, timeShape.Length, len,
                            "L_MinuteDigit", UDBClient.DefColType.COL_LONG, minuteDigit, minuteDigit.Length, len,
                            "L_SumPeriodType", UDBClient.DefColType.COL_LONG, sumPeriodType, sumPeriodType.Length, len,
                            "L_SumStartDay", UDBClient.DefColType.COL_LONG, sumStartDay, sumStartDay.Length, len,
                            "L_AutoExecTime", UDBClient.DefColType.COL_LONG, autoExecTime, autoExecTime.Length, len,
                            "C_LastResultDate", UDBClient.DefColType.COL_CHAR, wLastResultDate, wLastResultDate.Length, l_wLastResultDate,
                            "C_LastSumDate", UDBClient.DefColType.COL_CHAR, wLastSumDate, wLastSumDate.Length, l_wLastSumDate,
                            "L_LastSumWeek", UDBClient.DefColType.COL_LONG, wLastSumWeek, wLastSumWeek.Length, len,

                            "L_StartWeekDay", UDBClient.DefColType.COL_LONG, nStartWeekDay, nStartWeekDay.Length, len,
                            "L_AlarmWeekTotal", UDBClient.DefColType.COL_LONG, nAlarmWeekTotal, nAlarmWeekTotal.Length, len,
                            "L_AlarmWeekExtra", UDBClient.DefColType.COL_LONG, nAlarmWeekExtra, nAlarmWeekExtra.Length, len,
                //Neis
                            "C_NeisSavePath", UDBClient.DefColType.COL_VCHAR, neisSavePath, neisSavePath.Length, l_neisSavePath,
                            "L_NeisUsed", UDBClient.DefColType.COL_LONG, neisUsed, neisUsed.Length, len,
                            "L_SaeAllUsed", UDBClient.DefColType.COL_LONG, saeallUsed, saeallUsed.Length, len,
                // 시도행정
                            "L_SidoUsed", UDBClient.DefColType.COL_LONG, sidoUsed, sidoUsed.Length, len,
                            "C_SidoSavePath", UDBClient.DefColType.COL_VCHAR, sidoSavePath, sidoSavePath.Length, l_sidoSavePath    
                            );


            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                config = new TimeAttendance();

                config.moneyDigit = BitConverter.ToInt32(moneyDigit, 0);
                config.timeShape = BitConverter.ToInt32(timeShape, 0);
                config.minuteDigit = BitConverter.ToInt32(minuteDigit, 0);
                config.sumPeriodType = BitConverter.ToInt32(sumPeriodType, 0);
                config.sumStartDay = BitConverter.ToInt32(sumStartDay, 0); // > -29 ? BitConverter.ToInt32(sumStartDay, 0) : 1;
                config.autoExecTime = BitConverter.ToInt32(autoExecTime, 0);
                config.wLastResultDate = Common.GetString(wLastResultDate, 0, BitConverter.ToInt32(l_wLastResultDate, 0));
                config.wLastSumDate = Common.GetString(wLastSumDate, 0, BitConverter.ToInt32(l_wLastSumDate, 0));
                config.wLastSumWeek = BitConverter.ToInt32(wLastSumWeek, 0);
                config.nStartWeekDay = BitConverter.ToInt32(nStartWeekDay, 0);
                config.nAlarmWeekTotal = BitConverter.ToInt32(nAlarmWeekTotal, 0);
                config.nAlarmWeekExtra = BitConverter.ToInt32(nAlarmWeekExtra, 0);
                config.nNeisUsed = BitConverter.ToInt32(neisUsed, 0);
                config.NeisSavePath = Common.GetString(neisSavePath, 0, BitConverter.ToInt32(l_neisSavePath, 0));
                config.nSaeAllUsed = BitConverter.ToInt32(saeallUsed, 0);
                // 시도행정 기능 추가 - 191209 otk
                config.nSidoUsed = BitConverter.ToInt32(sidoUsed, 0);
                config.SidoSavePath = Common.GetString(sidoSavePath, 0, BitConverter.ToInt32(l_sidoSavePath, 0));

                if (config.autoExecTime >= 4320) config.autoExecTime = 2880; // 담날 00:00(+00:00)
                if (config.wLastResultDate.Length != 8) config.wLastResultDate = "20010101";
                if (config.wLastSumDate.Length != 8) config.wLastSumDate = "20010101";
            }
            else
            {
                log.Error("[R:wWorkConfig] Fail to get Server Config about Work.!!!");
            }
            return config;
        }

        public bool SetWorkConfig(TimeAttendance config)
        {
            // 메일 설정값 저장
            int len = 4;
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkConfig", 15, "",
                            "L_MoneyDigit", UDBClient.DefColType.COL_LONG, config.moneyDigit, len,
                            "L_TimeShape", UDBClient.DefColType.COL_LONG, config.timeShape, len,
                            "L_MinuteDigit", UDBClient.DefColType.COL_LONG, config.minuteDigit, len,
                            "L_SumPeriodType", UDBClient.DefColType.COL_LONG, config.sumPeriodType, len,
                            "L_SumStartDay", UDBClient.DefColType.COL_LONG, config.sumStartDay, len,
                            "L_AutoExecTime", UDBClient.DefColType.COL_LONG, config.autoExecTime, len,
                            "C_LastResultDate", UDBClient.DefColType.COL_CHAR, config.wLastResultDate, Common.GetLength(config.wLastResultDate),
                            "C_LastSumDate", UDBClient.DefColType.COL_CHAR, config.wLastSumDate, Common.GetLength(config.wLastSumDate),
                            "L_LastSumWeek", UDBClient.DefColType.COL_LONG, config.wLastSumWeek, len,
                // 주간 짒계 설정값
                            "L_StartWeekDay", UDBClient.DefColType.COL_LONG, config.nStartWeekDay, len,
                            "L_AlarmWeekTotal", UDBClient.DefColType.COL_LONG, config.nAlarmWeekTotal, len,
                            "L_AlarmWeekExtra", UDBClient.DefColType.COL_LONG, config.nAlarmWeekExtra, len,
                //Neis
                            "C_NeisSavePath", UDBClient.DefColType.COL_VCHAR, config.NeisSavePath, Common.GetLength(config.NeisSavePath),
                            "L_NeisUsed", UDBClient.DefColType.COL_LONG, config.nNeisUsed, len,
                            "L_SaeAllUsed", UDBClient.DefColType.COL_LONG, config.nSaeAllUsed, len,
                // 시도행정
                            "L_SidoUsed", UDBClient.DefColType.COL_LONG, config.nSidoUsed, len,
                            "C_SidoSavePath", UDBClient.DefColType.COL_VCHAR, config.SidoSavePath, Common.GetLength(config.SidoSavePath)
                            );
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:wWorkConfig] Fail to set Server Config about Work.!!!");
                return false;
            }

            return true;
        }
        #endregion

        #region 사원 정보 가져오기

        public void GetEmployeeList_사용안함() { GetEmployeeList_사용안함(SocketManager.UDBClient); }
        public void GetEmployeeList_사용안함(UDBClient udbClient)
        {
            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_accesstype = new byte[4]; byte[] l_accesstype = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
#if _CRYPTO
	        byte[]	d_remotepwd= new byte[129];				byte[] l_remotepwd = new byte[4];
#else
            //char	d_remotepwd[SIZE.REMOTEPWD+1];	byte[] l_remotepwd;
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
#endif

            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];
            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            // byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            //byte[] d_loginid2 = new byte[20]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            //byte[] d_sipaddr2 = new byte[36]; byte[] l_sipaddr2 = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];


            // Employee infomation
            byte[] d_includeDate = new byte[SIZE.DATEONLY + 1]; byte[] l_includeDate = new byte[4];
            byte[] d_retiredDate = new byte[SIZE.DATEONLY + 1]; byte[] l_retiredDate = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];

            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];
            byte[] d_RegServer = new byte[4]; byte[] l_RegServer = new byte[4];
            byte[] len = new byte[4];

            string str = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID ", Global.USER_EMPLOYE);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Post = '{1}' or b.C_Post = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }
            //if (SystemConfig.blacklist == 1)  // DB에서는 다 가져오는걸로 분류는 코딩상으로 함
            //{
            //    str += " and a.L_BlackList = 0";
            //}

            int nTotalCount = 0;
            udbClient.dbGetRecordCount("tUser a, tEmploye b", str, ref nTotalCount);

            str += " order by a.L_ID"; // ID 순으로                     

            byte retVal = udbClient.dbFetchRead("tUser a, tEmploye b", 45, str,
            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                //"a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, longSize, l_enablemeta2,            
            "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                //"a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, longSize, l_ringcount2,
            "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                //"a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, (d_loginid2), l_loginid2,
            "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                //"a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, (d_sipaddr2), l_sipaddr2,            
            "a.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "a.C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "a.L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "a.C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "a.L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, d_accesstype.Length, l_accesstype,
            "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "a.L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "a.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "a.L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "a.C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
 "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "a.C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "a.L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
            "a.L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
            "a.B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_duressfinger, d_duressfinger.Length, l_duressfinger,
            "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue,
            "a.L_RegServer", UDBClient.DefColType.COL_LONG, d_RegServer, d_RegServer.Length, l_RegServer,
                // Employee infomation
            "b.C_IncludeDate", UDBClient.DefColType.COL_VCHAR, d_includeDate, d_includeDate.Length, l_includeDate,
            "b.C_RetiredDate", UDBClient.DefColType.COL_VCHAR, d_retiredDate, d_retiredDate.Length, l_retiredDate,
            "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, d_staff.Length, l_staff,
            "b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, d_authority.Length, l_authority,
            "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, d_work.Length, l_work,
            "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, d_meal.Length, l_meal,
            "b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, d_money.Length, l_money,
            "b.C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "b.C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "b.C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "b.C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
            );

            int nCount = 0;
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    User usr = new User();
                    usr.ID = BitConverter.ToInt32(d_id, 0);
                    usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    usr.Type = BitConverter.ToInt32(d_type, 0);
                    usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                    usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                    usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                    usr.AccessType = BitConverter.ToInt32(d_accesstype, 0);
                    usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                    usr.Identify = BitConverter.ToInt32(d_identify, 0);
                    usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                    usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                    usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                    usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);
                    usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                    usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                    usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                    usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                    usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                    usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                    usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                    usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                    usr.DuressFinger = (byte[])d_duressfinger.Clone();
                    usr.UserVoip = new UserVoipInfo();
                    usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                    usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                    usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    //usr.UserVoip.EnableMeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                    usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                    usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                    usr.AuthValue = BitConverter.ToInt32(d_AuthValue, 0);

                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                        usr.Name = Common.GetString(tmpArr);
                        usr.Name = usr.Name.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                        usr.Unique = Common.GetString(tmpArr);
                        usr.Unique = usr.Unique.Replace("\0", "");
                        // 단말기 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                        usr.Password = Common.GetString(tmpArr);
                        usr.Password = usr.Password.Replace("\0", "");
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                        usr.RemotePW = Common.GetString(tmpArr);
                        usr.RemotePW = usr.RemotePW.Replace("\0", "");
                    }

                    SystemConfig.UserInfo.Add(usr);

                    // Employee information
                    Employee emp = new Employee();
                    emp.ID = BitConverter.ToInt32(d_id, 0);
                    emp.IncludeDate = Common.GetString(d_includeDate, 0, BitConverter.ToInt32(l_includeDate, 0));
                    emp.RetiredDate = Common.GetString(d_retiredDate, 0, BitConverter.ToInt32(l_retiredDate, 0));
                    emp.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    emp.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                    emp.Staff = Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0));
                    emp.Authority = Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0));
                    emp.Work = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                    emp.Meal = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                    emp.Money = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                    emp.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    emp.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                    emp.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                    emp.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                    SystemConfig.EmployeeInfo.Add(emp);

                    nCount++;
                    if (onUpdateMsg != null) onUpdateMsg("TDS_USER_INFO", nCount, nTotalCount);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to get User List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();
        }

        /// <summary>
        /// 
        /// </summary>
        public void GetEmployeeListEx(Users usrs, Employees emps) { GetEmployeeListEx(usrs, emps, SocketManager.UDBClient); }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="udbClient"></param>
        public void GetEmployeeListEx_Old(Users usrs, Employees emps, UDBClient udbClient)
        {
            if (usrs == null) usrs = new Users();
            if (emps == null) emps = new Employees();

            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_accesstype = new byte[4]; byte[] l_accesstype = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];
            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            // Face Data
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];

            // Employee infomation
            byte[] d_includeDate = new byte[SIZE.DATEONLY + 1]; byte[] l_includeDate = new byte[4];
            byte[] d_retiredDate = new byte[SIZE.DATEONLY + 1]; byte[] l_retiredDate = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];
            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];
            byte[] d_RegServer = new byte[4]; byte[] l_RegServer = new byte[4];

            byte[] len = new byte[4];

            string strQ1 = "";
            string strQ2 = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                strQ1 = string.Format(" where a.L_Type = {0}", Global.USER_EMPLOYE);
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID ", Global.USER_EMPLOYE);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                strQ1 = string.Format(" where a.L_Type = {0} and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                strQ1 = string.Format(" where a.L_Type = {0} and (b.C_Office = '{1}' or b.C_Office = '{2}') and (b.C_Post = '{3}' or b.C_Post = '{4}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') and (b.C_Post = '{3}' or b.C_Post = '{4}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }
            //if (SystemConfig.blacklist == 1)  // DB에서는 다 가져오는걸로 분류는 코딩상으로 함
            //{
            //    str += " and a.L_BlackList = 0";
            //}

            int nTotalCount = 0;
            udbClient.dbGetRecordCount("tUser a, tEmploye b", strQ2, ref nTotalCount);

            strQ1 += " order by a.L_ID"; // ID 순으로  

            // tUser, tEmploye, iUserFinger, iUserFace를 left outer join하여 한번에 가져온다.
            byte retVal = udbClient.dbFetchRead("((((tuser a left outer join tEmploye b on a.L_ID=b.L_UID) left outer join iUserFinger c on a.L_ID = c.L_UID) left outer join iUserFace d on a.L_ID=d.L_UID) left outer join iUserIris d on a.L_ID=f.L_UID) left outer join (select  L_UID,count(*) as CardNum from iUserCard Group by L_UID) e on a.L_ID=e.L_UID ", 51, strQ1,
            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                //"a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, longSize, l_enablemeta2,            
            "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                //"a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, longSize, l_ringcount2,
            "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                //"a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, (d_loginid2), l_loginid2,
            "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                //"a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, (d_sipaddr2), l_sipaddr2,            
            "a.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "a.C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "a.L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "a.C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "a.L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, d_accesstype.Length, l_accesstype,
            "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "a.L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "a.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "a.L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "a.C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
 "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "a.C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "a.L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
            "a.L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
            "a.B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_duressfinger, d_duressfinger.Length, l_duressfinger,
            "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue,
            "a.L_RegServer", UDBClient.DefColType.COL_LONG, d_RegServer, d_RegServer.Length, l_RegServer,
                // Employee infomation
            "b.C_IncludeDate", UDBClient.DefColType.COL_VCHAR, d_includeDate, d_includeDate.Length, l_includeDate,
            "b.C_RetiredDate", UDBClient.DefColType.COL_VCHAR, d_retiredDate, d_retiredDate.Length, l_retiredDate,
            "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, d_staff.Length, l_staff,
            "b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, d_authority.Length, l_authority,
            "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, d_work.Length, l_work,
            "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, d_meal.Length, l_meal,
            "b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, d_money.Length, l_money,
            "b.C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "b.C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "b.C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "b.C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark,
            "c.L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
            "c.B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir,
            "d.B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, d_faceA.Length, l_faceA,
            "f.B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris,
            "e.CardNum", UDBClient.DefColType.COL_LONG, d_cardCount, d_cardCount.Length, len
            );

            int nCount = 0;
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                Array.Clear(d_RegServer, 0, d_RegServer.Length);
                Array.Clear(d_cardCount, 0, d_cardCount.Length);

                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    User usr = new User();
                    usr.ID = BitConverter.ToInt32(d_id, 0);
                    usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    usr.Type = BitConverter.ToInt32(d_type, 0);
                    usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                    usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                    usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                    usr.AccessType = BitConverter.ToInt32(d_accesstype, 0);
                    usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                    usr.Identify = BitConverter.ToInt32(d_identify, 0);
                    usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                    usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                    usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                    usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);
                    usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                    usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                    usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                    usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                    usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                    usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                    usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                    usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                    usr.DuressFinger = (byte[])d_duressfinger.Clone();
                    usr.UserVoip = new UserVoipInfo();
                    usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                    usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                    usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    //usr.UserVoip.EnableMeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                    usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                    usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                    usr.AuthValue = BitConverter.ToInt32(d_AuthValue, 0);
                    usr.RegServer = BitConverter.ToInt32(d_RegServer, 0);
                    usr.CardCount = BitConverter.ToInt32(d_cardCount, 0);

                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                        usr.Name = Common.GetString(tmpArr);
                        usr.Name = usr.Name.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                        usr.Unique = Common.GetString(tmpArr);
                        usr.Unique = usr.Unique.Replace("\0", "");
                        // 단말기 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                        usr.Password = Common.GetString(tmpArr);
                        usr.Password = usr.Password.Replace("\0", "");
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                        usr.RemotePW = Common.GetString(tmpArr);
                        usr.RemotePW = usr.RemotePW.Replace("\0", "");
                    }

                    // Employee information
                    //usr.emp = new Employee();
                    Employee emp = new Employee();
                    emp.ID = BitConverter.ToInt32(d_id, 0);
                    emp.IncludeDate = Common.GetString(d_includeDate, 0, BitConverter.ToInt32(l_includeDate, 0));
                    emp.RetiredDate = Common.GetString(d_retiredDate, 0, BitConverter.ToInt32(l_retiredDate, 0));
                    emp.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    emp.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                    emp.Staff = Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0));
                    emp.Authority = Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0));
                    emp.Work = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                    emp.Meal = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                    emp.Money = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                    emp.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    emp.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                    emp.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                    emp.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                    // 지문 데이터 처리
                    usr.FingerCount = 0;
                    if (BitConverter.ToInt32(l_textfir, 0) > 0)
                    {
                        string strTextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));

                        UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                        tFir.IsWideChar = false;
                        tFir.TextFIR = strTextFIR;// Common.GetString(usrFingerArr[i].TextFIR, 0, usrFingerArr[i].TextFirSize);
                        UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                        inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                        inFir.InputFIR.TextFIR = tFir;

                        UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                        UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);

                        UCBioAPI.Type.TEMPLATE_TYPE templateType;
                        if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                            templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                        else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                            templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                        else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                            templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                        else
                            templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                        //export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                        export.FIRToTemplate(inFir, out pExportData, templateType);
                        usr.FingerCount = pExportData.FingerNum;

                        if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                        {
                            UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                            Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usr.ID, out sampleInfo);
                        }
                        Array.Clear(d_textfir, 0, d_textfir.Length);
                    }

                    // 얼굴 데이터 처리
                    usr.FaceCount = 0;
                    if (BitConverter.ToInt32(l_faceA, 0) > 0)
                    {
                        byte[] bArr = new byte[4];
                        Common.memcpy(bArr, 0, d_faceA, 8, 4);
                        usr.FaceCount = BitConverter.ToInt32(bArr, 0);
                        Array.Clear(d_faceA, 0, d_faceA.Length);
                        Array.Clear(l_faceA, 0, l_faceA.Length);
                    }
                    // 홍채 데이터 처리
                    usr.IrisCount = 0;
                    if (BitConverter.ToInt32(l_iris, 0) > 0)
                    {
                        byte[] bArr = new byte[4];
                        Common.memcpy(bArr, 0, d_iris, 8, 4);
                        usr.IrisCount = BitConverter.ToInt32(bArr, 0);
                        Array.Clear(d_iris, 0, d_iris.Length);
                        Array.Clear(l_iris, 0, l_iris.Length);
                    }
                    usrs.Add(usr);
                    emps.Add(emp);

                    nCount++;
                    //if (onUpdateMsg != null) 
                    if (nCount % 100 == 0 || nCount == nTotalCount)
                        onUpdateMsg("TDS_USER_INFO", nCount, nTotalCount);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to get User List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();
        }

        public void GetEmployeeListEx(Users usrs, Employees emps, UDBClient udbClient)
        {
            if (usrs == null) usrs = new Users();
            if (emps == null) emps = new Employees();

            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_accesstype = new byte[4]; byte[] l_accesstype = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];
            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            // Face Data
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];

            // Employee infomation
            byte[] d_includeDate = new byte[SIZE.DATEONLY + 1]; byte[] l_includeDate = new byte[4];
            byte[] d_retiredDate = new byte[SIZE.DATEONLY + 1]; byte[] l_retiredDate = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];
            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];
            byte[] d_RegServer = new byte[4]; byte[] l_RegServer = new byte[4];

            byte[] len = new byte[4];
            int nNextId = 1;
            int nRow = 0;
            int nCount = 0;
            int nTotalCount = 0;

            while (nNextId > 0)
            {
                nRow = 0;
                string strQ1 = "";
                string strQ2 = "";
                string strColumn = "";

                if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
                {
                    strQ1 = string.Format(" where a.L_Type = {0} and a.l_ID >= {1}", Global.USER_EMPLOYE, nNextId);
                    strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID ", Global.USER_EMPLOYE);
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                {
                    strQ1 = string.Format(" where a.L_Type = {0} and (b.C_Office = '{1}' or b.C_Office = '{2}') and a.l_ID >= {3} ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, nNextId);
                    strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
                }
                else // 부서
                {
                    strQ1 = string.Format(" where a.L_Type = {0} and (b.C_Office = '{1}' or b.C_Office = '{2}') and (b.C_Post = '{3}' or b.C_Post = '{4}') and a.l_ID >= {5} ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost, nNextId);
                    strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') and (b.C_Post = '{3}' or b.C_Post = '{4}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
                }
                //if (SystemConfig.blacklist == 1)  // DB에서는 다 가져오는걸로 분류는 코딩상으로 함
                //{
                //    str += " and a.L_BlackList = 0";
                //}
                if (nTotalCount == 0)
                    udbClient.dbGetRecordCount("tUser a, tEmploye b", strQ2, ref nTotalCount);

                  
                if(SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ORACLE)
                {
                    strQ1 += " ROWNUM <= 100 order by a.L_ID"; // ID 순으로
                    strColumn = string.Format("a.L_ID");
                }
                else if(SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_MYSQL)
                {
                    strQ1 += "  order by a.L_ID LIMIT 0, 100";
                    strColumn = string.Format("a.L_ID");
                }
                else
                {
                    strQ1 += " order by a.L_ID"; // ID 순으로
                    strColumn = string.Format("top 100 a.L_ID");
                }
                // tUser, tEmploye, iUserFinger, iUserFace를 left outer join하여 한번에 가져온다.
                byte retVal = udbClient.dbFetchRead("((((tuser a left outer join tEmploye b on a.L_ID=b.L_UID) left outer join iUserFinger c on a.L_ID = c.L_UID) left outer join iUserFace d on a.L_ID=d.L_UID) left outer join iUserIris f on a.L_ID=f.L_UID) left outer join (select  L_UID,count(*) as CardNum from iUserCard Group by L_UID) e on a.L_ID=e.L_UID ", 51, strQ1,
                strColumn, UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
                "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
                "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
                "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                    //"a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, longSize, l_enablemeta2,            
                "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                    //"a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, longSize, l_ringcount2,
                "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                    //"a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, (d_loginid2), l_loginid2,
                "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                    //"a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, (d_sipaddr2), l_sipaddr2,            
                "a.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                "a.C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
                "a.L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
                "a.C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
                "a.L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, d_accesstype.Length, l_accesstype,
                "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
                "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
                "a.L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
                "a.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
                "a.L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
                "a.C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
                "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
#if _CRYPTO
			    "a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
                "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
                "a.C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
                "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
                "a.L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
                "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
                "a.L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
                "a.B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_duressfinger, d_duressfinger.Length, l_duressfinger,
                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue,
                "a.L_RegServer", UDBClient.DefColType.COL_LONG, d_RegServer, d_RegServer.Length, l_RegServer,
                    // Employee infomation
                "b.C_IncludeDate", UDBClient.DefColType.COL_VCHAR, d_includeDate, d_includeDate.Length, l_includeDate,
                "b.C_RetiredDate", UDBClient.DefColType.COL_VCHAR, d_retiredDate, d_retiredDate.Length, l_retiredDate,
                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
                "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, d_staff.Length, l_staff,
                "b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, d_authority.Length, l_authority,
                "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, d_work.Length, l_work,
                "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, d_meal.Length, l_meal,
                "b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, d_money.Length, l_money,
                "b.C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
                "b.C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
                "b.C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
                "b.C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark,
                "c.L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
                "c.B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir,
                "d.B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, d_faceA.Length, l_faceA,
                "f.B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris,
                "e.CardNum", UDBClient.DefColType.COL_LONG, d_cardCount, d_cardCount.Length, len
                );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Array.Clear(d_RegServer, 0, d_RegServer.Length);
                    Array.Clear(d_cardCount, 0, d_cardCount.Length);

                    retVal = udbClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        User usr = new User();
                        usr.ID = nNextId = BitConverter.ToInt32(d_id, 0);
                        usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        usr.Type = BitConverter.ToInt32(d_type, 0);
                        usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                        usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                        usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                        usr.AccessType = BitConverter.ToInt32(d_accesstype, 0);
                        usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                        usr.Identify = BitConverter.ToInt32(d_identify, 0);
                        usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                        usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                        usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                        usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                        usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);
                        usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                        usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                        usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                        usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                        usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                        usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                        usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                        usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                        usr.DuressFinger = (byte[])d_duressfinger.Clone();
                        usr.UserVoip = new UserVoipInfo();
                        usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                        usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                        usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                        usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                        //usr.UserVoip.EnableMeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                        usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                        usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                        usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                        usr.AuthValue = BitConverter.ToInt32(d_AuthValue, 0);
                        usr.RegServer = BitConverter.ToInt32(d_RegServer, 0);
                        usr.CardCount = BitConverter.ToInt32(d_cardCount, 0);

                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            // 이름
                            byte[] tmpArr = new byte[65];
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                            usr.Name = Common.GetString(tmpArr);
                            usr.Name = usr.Name.Replace("\0", "");
                            // 사원번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                            usr.Unique = Common.GetString(tmpArr);
                            usr.Unique = usr.Unique.Replace("\0", "");
                            // 단말기 비밀번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                            usr.Password = Common.GetString(tmpArr);
                            usr.Password = usr.Password.Replace("\0", "");
                            // 원격 비밀번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                            usr.RemotePW = Common.GetString(tmpArr);
                            usr.RemotePW = usr.RemotePW.Replace("\0", "");
                        }

                        // Employee information
                        //usr.emp = new Employee();
                        Employee emp = new Employee();
                        emp.ID = BitConverter.ToInt32(d_id, 0);
                        emp.IncludeDate = Common.GetString(d_includeDate, 0, BitConverter.ToInt32(l_includeDate, 0));
                        emp.RetiredDate = Common.GetString(d_retiredDate, 0, BitConverter.ToInt32(l_retiredDate, 0));
                        emp.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                        emp.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                        emp.Staff = Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0));
                        emp.Authority = Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0));
                        emp.Work = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                        emp.Meal = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                        emp.Money = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                        emp.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                        emp.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                        emp.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                        emp.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                        // 지문 데이터 처리
                        usr.FingerCount = 0;
                        if (BitConverter.ToInt32(l_textfir, 0) > 0)
                        {
                            string strTextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));

                            UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                            tFir.IsWideChar = false;
                            tFir.TextFIR = strTextFIR;// Common.GetString(usrFingerArr[i].TextFIR, 0, usrFingerArr[i].TextFirSize);
                            UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                            inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                            inFir.InputFIR.TextFIR = tFir;

                            UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                            UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);

                            UCBioAPI.Type.TEMPLATE_TYPE templateType;
                            if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                            else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                            else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                            else
                                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                            //export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                            export.FIRToTemplate(inFir, out pExportData, templateType);
                            usr.FingerCount = pExportData.FingerNum;

                            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                            {
                                UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                                Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usr.ID, out sampleInfo);
                            }
                            Array.Clear(d_textfir, 0, d_textfir.Length);
                        }

                        // 얼굴 데이터 처리
                        usr.FaceCount = 0;
                        if (BitConverter.ToInt32(l_faceA, 0) > 0)
                        {
                            byte[] bArr = new byte[4];
                            Common.memcpy(bArr, 0, d_faceA, 8, 4);
                            usr.FaceCount = BitConverter.ToInt32(bArr, 0);
                            Array.Clear(d_faceA, 0, d_faceA.Length);
                            Array.Clear(l_faceA, 0, l_faceA.Length);
                        }

                        // 홍채 데이터 처리
                        usr.IrisCount = 0;
                        if (BitConverter.ToInt32(l_iris, 0) > 0)
                        {
                            byte[] bArr = new byte[4];
                            Common.memcpy(bArr, 0, d_iris, 8, 4);
                            usr.IrisCount = BitConverter.ToInt32(bArr, 0);
                            Array.Clear(d_iris, 0, d_iris.Length);
                            Array.Clear(l_iris, 0, l_iris.Length);
                        }

                        nCount++;
                        nRow++;

                        if (nRow < 100)
                        {
                            usrs.Add(usr);
                            emps.Add(emp);
                        }

                        if (onUpdateMsg != null)
                            onUpdateMsg("TDS_USER_INFO", nCount, nTotalCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser] Fail to get User List.!!!");
                    //bResult = false;
                }
                udbClient.dbFetchEnd();
                if (nRow < 100) nNextId = 0;
            }
        }

        public Employee GetEmployee(int uid)
        {
            Employee emp = null;

            byte[] d_id = new byte[4];

            byte[] d_includeDate = new byte[SIZE.DATEONLY + 1]; byte[] l_includeDate = new byte[4];
            byte[] d_retiredDate = new byte[SIZE.DATEONLY + 1]; byte[] l_retiredDate = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            //Mobile Key
            byte[] d_mobilephone = new byte[20 + 1]; byte[] l_mobilephone = new byte[4];
            byte[] d_countrycode = new byte[10 + 1]; byte[] l_countrycode = new byte[4];
            byte[] d_mobile_keytype = new byte[4]; byte[] l_mobile_keytype = new byte[4];
            byte[] d_startdate = new byte[8 + 1]; byte[] l_startdate = new byte[4];
            byte[] d_enddate = new byte[8 + 1]; byte[] l_enddate = new byte[4];

            byte[] len = new byte[4];

            string str = string.Format(" where L_UID = {0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tEmploye", 13, str,
            "C_IncludeDate", UDBClient.DefColType.COL_VCHAR, d_includeDate, d_includeDate.Length, l_includeDate,
            "C_RetiredDate", UDBClient.DefColType.COL_VCHAR, d_retiredDate, d_retiredDate.Length, l_retiredDate,
            "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, d_staff.Length, l_staff,
            "C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, d_authority.Length, l_authority,
            "C_Work", UDBClient.DefColType.COL_CHAR, d_work, d_work.Length, l_work,
            "C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, d_meal.Length, l_meal,
            "C_Money", UDBClient.DefColType.COL_CHAR, d_money, d_money.Length, l_money,
            "C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
                /*
                    //Mobile Key
                "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, d_mobilephone.Length, l_mobilephone,
                "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, d_countrycode.Length, l_countrycode,
                "L_KeyType", UDBClient.DefColType.COL_LONG, d_mobile_keytype, d_mobile_keytype.Length, l_mobile_keytype,
                "C_StartDate", UDBClient.DefColType.COL_CHAR, d_startdate, d_startdate.Length, l_startdate,
                "C_EndDate", UDBClient.DefColType.COL_CHAR, d_enddate, d_enddate.Length, l_enddate
                */
            );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                emp = new Employee();
                emp.ID = uid;
                emp.IncludeDate = Common.GetString(d_includeDate, 0, BitConverter.ToInt32(l_includeDate, 0));
                emp.RetiredDate = Common.GetString(d_retiredDate, 0, BitConverter.ToInt32(l_retiredDate, 0));
                emp.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                emp.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                emp.Staff = Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0));
                emp.Authority = Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0));
                emp.Work = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                emp.Meal = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                emp.Money = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                emp.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                emp.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                emp.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                emp.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                /*
                // 모바일 키
                emp.MobilePhone = Common.GetString(d_mobilephone, 0, BitConverter.ToInt32(l_mobilephone, 0));
                emp.CountryCode = Common.GetString(d_countrycode, 0, BitConverter.ToInt32(l_countrycode, 0));
                emp.KeyType = BitConverter.ToInt32(d_mobile_keytype, 0);
                emp.StartDate = Common.GetString(d_startdate, 0, BitConverter.ToInt32(l_startdate, 0));
                emp.EndDate = Common.GetString(d_enddate, 0, BitConverter.ToInt32(l_enddate, 0));
                */
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tEmploye] Fail to get Employe Item.!!!");
            }
            return emp;
        }

        public string GetEmployeeOffice(int uid)
        {
            byte[] d_id = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_name = new byte[SIZE.OFFICE_NAME + 1]; byte[] l_name = new byte[4];
            byte[] len = new byte[4];

            string str = string.Format(" where a.L_UID = {0}", uid);
            string officename = "";
            byte retVal = SocketManager.UDBClient.dbRecordRead("tEmploye a left outer join cOffice b on (a.c_office = b.c_code) ", 2, str,
                "b.C_Code", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "b.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                officename = string.Format("{0} : {1}", Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0)), Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));
            }
          
            return officename;
        }

        #endregion

        #region 방문자 정보 가져오기

        public void GetVisitorList() { GetVisitorList(SocketManager.UDBClient); }
        public void GetVisitorList(UDBClient udbClient)
        {
            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            //byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            //byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            //byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            //byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            //byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
#if _CRYPTO
            byte[] d_remotepwd = new byte[129]; byte[] l_remotepwd = new byte[4];
#else
            //char	d_remotepwd[SIZE.REMOTEPWD+1];	byte[] l_remotepwd;
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
#endif

            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];

            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];

            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            // byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            //byte[] d_loginid2 = new byte[20]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            //byte[] d_sipaddr2 = new byte[36]; byte[] l_sipaddr2 = new byte[4];

            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];
            // Visitor Infomation
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

            byte[] len = new byte[4];

            string str = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                //str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID ", USER_EMPLOYE);
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID", Global.USER_VISITOR);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                //str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Office = '%s' or b.C_Office = '%s') ", USER_EMPLOYE, NONE_DEFINED, sc.logon.cOffice);
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                //str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Post = '%s' or b.C_Post = '%s') ", USER_EMPLOYE, NONE_DEFINED, sc.logon.cPost);
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Post = '{1}' or b.C_Post = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }

            //if (SystemConfig.blacklist == 1) // DB에서는 다 가져오는걸로 분류는 코딩상으로 함
            //{
            //    str += " and a.L_BlackList = 0";
            //}

            int nTotalCount = 0;
            udbClient.dbGetRecordCount("tUser a, tVisitor b", str, ref nTotalCount);

            str += " order by a.L_ID"; // ID 순으로 

            byte retVal = udbClient.dbFetchRead("tUser a, tVisitor b", 39, str,
            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                //"a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, longSize, l_enablemeta2,            
            "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                //"a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, longSize, l_ringcount2,
            "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                //"a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, (d_loginid2), l_loginid2,
            "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                //"a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, (d_sipaddr2), l_sipaddr2,            
            "a.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "a.C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "a.L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "a.C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
            "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "a.L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "a.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "a.L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "a.C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
 "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "a.C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "a.L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
                // Visitor Infomation
             "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "b.C_Target", UDBClient.DefColType.COL_CHAR, d_target, d_target.Length, l_target,
            "b.C_Goal", UDBClient.DefColType.COL_CHAR, d_goal, d_goal.Length, l_goal,
            "b.C_Company", UDBClient.DefColType.COL_CHAR, d_company, d_company.Length, l_company,
            "b.C_Info", UDBClient.DefColType.COL_CHAR, d_info, d_info.Length, l_info,
            "b.C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "b.C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "b.C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "b.C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
            );

            int nCount = 0;
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    User usr = new User();
                    usr.ID = BitConverter.ToInt32(d_id, 0);
                    usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    usr.Type = BitConverter.ToInt32(d_type, 0);
                    usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                    usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                    usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                    usr.AuthValue = BitConverter.ToInt32(d_authvalue, 0);
                    usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                    usr.Identify = BitConverter.ToInt32(d_identify, 0);
                    usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                    usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                    usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                    usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);
                    usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                    usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                    usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                    usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                    usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                    usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                    usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                    usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                    usr.UserVoip = new UserVoipInfo();
                    usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                    usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                    usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    //usr.EnableMeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                    usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                    usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                        usr.Name = Common.GetString(tmpArr);
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                        usr.Unique = Common.GetString(tmpArr);
                        // 단말기 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                        usr.Password = Common.GetString(tmpArr);
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                        usr.RemotePW = Common.GetString(tmpArr);
                    }

                    SystemConfig.UserInfo.Add(usr);

                    // Visitor Infomation
                    Visitor vst = new Visitor();
                    vst.ID = BitConverter.ToInt32(d_id, 0);
                    vst.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    vst.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                    vst.Target = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                    vst.Goal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));
                    vst.Company = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                    vst.Info = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                    vst.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    vst.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                    vst.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                    vst.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                    SystemConfig.VisitorInfo.Add(vst);

                    nCount++;
                    if (onUpdateMsg != null) onUpdateMsg("TDS_VISITOR_INFO", nCount, nTotalCount);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to get User List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();
        }

        /// <summary>
        /// 
        /// </summary>
        public void GetVisitorListEx(Users usrs, Visitors vsts) { GetVisitorListEx(usrs, vsts, SocketManager.UDBClient); }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="udbClient"></param>
        public void GetVisitorListEx(Users usrs, Visitors vsts, UDBClient udbClient)
        {
            if (usrs == null) usrs = new Users();
            if (vsts == null) vsts = new Visitors();

            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            //byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            //byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            //byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            //byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            //byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];

            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];

            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            // byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            //byte[] d_loginid2 = new byte[20]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            //byte[] d_sipaddr2 = new byte[36]; byte[] l_sipaddr2 = new byte[4];

            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];
            // Visitor Infomation
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

            byte[] d_CardCount = new byte[4]; byte[] l_CardCount = new byte[4];

            byte[] len = new byte[4];

            string strQ1 = "";
            string strQ2 = "";

            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                //str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID ", USER_EMPLOYE);
                strQ1 = string.Format(" where a.L_Type = {0}", Global.USER_VISITOR);
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID", Global.USER_VISITOR);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                //str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Office = '%s' or b.C_Office = '%s') ", USER_EMPLOYE, NONE_DEFINED, sc.logon.cOffice);
                strQ1 = string.Format(" where a.L_Type = {0} and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                //str.Format(" where a.L_Type = %d and a.L_ID = b.L_UID and (b.C_Post = '%s' or b.C_Post = '%s') ", USER_EMPLOYE, NONE_DEFINED, sc.logon.cPost);
                strQ1 = string.Format(" where a.L_Type = {0} and (b.C_Post = '{1}' or b.C_Post = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Post = '{1}' or b.C_Post = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }

            //if (SystemConfig.blacklist == 1) // DB에서는 다 가져오는걸로 분류는 코딩상으로 함
            //{
            //    str += " and a.L_BlackList = 0";
            //}

            int nTotalCount = 0;
            udbClient.dbGetRecordCount("tUser a, tVisitor b", strQ2, ref nTotalCount);

            strQ1 += " order by a.L_ID"; // ID 순으로 

            byte retVal = udbClient.dbFetchRead("((((tUser a left outer join tVisitor b on a.L_ID=b.L_UID) left outer join iUserFinger c on a.L_ID = c.L_UID) left outer join iUserFace d on a.L_ID=d.L_UID) left outer join iUserIris f on a.L_ID=f.L_UID) left outer join (select  L_UID,count(*) as CardNum from iUserCard Group by L_UID) e on a.L_ID=e.L_UID", 45, strQ1,
            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                //"a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, longSize, l_enablemeta2,            
            "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                //"a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, longSize, l_ringcount2,
            "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                //"a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, (d_loginid2), l_loginid2,
            "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                //"a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, (d_sipaddr2), l_sipaddr2,            
            "a.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "a.C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "a.L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "a.C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
            "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "a.L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "a.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "a.L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "a.C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
 "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "a.C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "a.L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
            "a.L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
                // Visitor Infomation
            "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "b.C_Target", UDBClient.DefColType.COL_CHAR, d_target, d_target.Length, l_target,
            "b.C_Goal", UDBClient.DefColType.COL_CHAR, d_goal, d_goal.Length, l_goal,
            "b.C_Company", UDBClient.DefColType.COL_CHAR, d_company, d_company.Length, l_company,
            "b.C_Info", UDBClient.DefColType.COL_CHAR, d_info, d_info.Length, l_info,
            "b.C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "b.C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "b.C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "b.C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark,
            "c.L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
            "c.B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir,
            "d.B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, d_faceA.Length, l_faceA,
            "f.B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris,
            "e.CardNum", UDBClient.DefColType.COL_LONG, d_cardCount, d_cardCount.Length, len
            );

            int nCount = 0;
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    User usr = new User();
                    usr.ID = BitConverter.ToInt32(d_id, 0);
                    usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    usr.Type = BitConverter.ToInt32(d_type, 0);
                    usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                    usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                    usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                    usr.AuthValue = BitConverter.ToInt32(d_authvalue, 0);
                    usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                    usr.Identify = BitConverter.ToInt32(d_identify, 0);
                    usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                    usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                    usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                    usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);
                    usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                    usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                    usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                    usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                    usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                    usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                    usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                    usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                    usr.UserVoip = new UserVoipInfo();
                    usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                    usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                    usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    //usr.EnableMeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                    usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                    usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                    usr.CardCount = BitConverter.ToInt32(d_cardCount, 0);
                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                        usr.Name = Common.GetString(tmpArr);
                        usr.Name = usr.Name.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                        usr.Unique = Common.GetString(tmpArr);
                        usr.Unique = usr.Unique.Replace("\0", "");
                        // 단말기 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                        usr.Password = Common.GetString(tmpArr);
                        usr.Password = usr.Password.Replace("\0", "");
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                        usr.RemotePW = Common.GetString(tmpArr);
                        usr.RemotePW = usr.RemotePW.Replace("\0", "");
                    }

                    // Visitor Infomation
                    Visitor vst = new Visitor();
                    vst.ID = BitConverter.ToInt32(d_id, 0);
                    vst.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    vst.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                    vst.Target = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                    vst.Goal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));
                    vst.Company = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                    vst.Info = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                    vst.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    vst.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                    vst.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                    vst.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                    usr.FingerCount = 0;
                    if (BitConverter.ToInt32(l_textfir, 0) > 0)
                    {
                        string strFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));

                        UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                        tFir.IsWideChar = false;
                        tFir.TextFIR = strFIR;// Common.GetString(usrFingerArr[i].TextFIR, 0, usrFingerArr[i].TextFirSize);
                        UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                        inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                        inFir.InputFIR.TextFIR = tFir;

                        UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                        UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                        export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                        usr.FingerCount = pExportData.FingerNum;

                        if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                        {
                            UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                            Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usr.ID, out sampleInfo);
                        }
                    }

                    // 얼굴 데이터 처리
                    usr.FaceCount = 0;
                    if (BitConverter.ToInt32(l_faceA, 0) > 0)
                    {
                        byte[] bArr = new byte[4];
                        Common.memcpy(bArr, 0, d_faceA, 8, 4);
                        usr.FaceCount = BitConverter.ToInt32(bArr, 0);
                    }

                    // 홍채 데이터 처리
                    usr.IrisCount = 0;
                    if (BitConverter.ToInt32(l_iris, 0) > 0)
                    {
                        byte[] bArr = new byte[4];
                        Common.memcpy(bArr, 0, d_iris, 8, 4);
                        usr.IrisCount = BitConverter.ToInt32(bArr, 0);
                    }

                    usrs.Add(usr);
                    vsts.Add(vst);

                    nCount++;
                    if (onUpdateMsg != null) onUpdateMsg("TDS_VISITOR_INFO", nCount, nTotalCount);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to get User List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();
        }
        public Visitor GetVisitor(int uid)
        {
            Visitor vst = null;

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE]; byte[] l_post = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL]; byte[] l_goal = new byte[4];
            byte[] d_company = new byte[SIZE.COMPANY]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO]; byte[] l_info = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK]; byte[] l_remark = new byte[4];

            string str = string.Format(" where L_UID = {0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tVisitor", 11, str,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                                "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                                "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
                                "C_Target", UDBClient.DefColType.COL_CHAR, d_target, d_target.Length, l_target,
                                "C_Goal", UDBClient.DefColType.COL_CHAR, d_goal, d_goal.Length, l_goal,
                                "C_Company", UDBClient.DefColType.COL_CHAR, d_company, d_company.Length, l_company,
                                "C_Info", UDBClient.DefColType.COL_CHAR, d_info, d_info.Length, l_info,
                                "C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
                                "C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
                                "C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
                                "C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
                                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                vst = new Visitor();
                vst.ID = BitConverter.ToInt32(d_id, 0);
                vst.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                vst.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                vst.Target = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                vst.Goal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));
                vst.Company = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                vst.Info = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                vst.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                vst.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                vst.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                vst.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tVisitor] Fail to get Visitor Item.!!!");
            }

            return vst;
        }
        #endregion

        #region User 정보 얻어오기
        public Users GetUsers()
        {
            Users usrs = new Users();

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_accesstype = new byte[4]; byte[] l_accesstype = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
#if _CRYPTO
            byte[] d_remotepwd = new byte[129]; byte[] l_remotepwd = new byte[4];
#else
            //char	d_remotepwd[SIZE.REMOTEPWD+1];	byte[] l_remotepwd;
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
#endif

            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];
            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            // byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            //byte[] d_loginid2 = new byte[20]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            //byte[] d_sipaddr2 = new byte[36]; byte[] l_sipaddr2 = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];
            byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];
            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];
            byte[] d_RegServer = new byte[4]; byte[] l_RegServer = new byte[4];
            string str;
            str = string.Format("order by L_ID");

            byte retVal = SocketManager.UDBClient.dbFetchRead("tUser", 32, str,
            "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
            "L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
            "C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
            "C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
            "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, d_accesstype.Length, l_accesstype,
            "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
 "L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
            "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
            "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_duressfinger, d_duressfinger.Length, l_duressfinger,
            "L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue,
            "L_RegServer", UDBClient.DefColType.COL_LONG, d_RegServer, d_RegServer.Length, l_RegServer
            );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    User usr = new User();

                    usr.ID = BitConverter.ToInt32(d_id, 0);
                    usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    usr.Type = BitConverter.ToInt32(d_type, 0);
                    usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                    usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                    usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                    usr.AccessType = BitConverter.ToInt32(d_accesstype, 0);
                    usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                    usr.Identify = BitConverter.ToInt32(d_identify, 0);
                    usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                    usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                    usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                    usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                    usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                    usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                    usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                    usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                    usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                    usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                    usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                    usr.DuressFinger = d_duressfinger;

                    usr.UserVoip = new UserVoipInfo();
                    usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                    usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                    usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                    usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                    usr.AuthValue = BitConverter.ToInt32(d_AuthValue, 0);
                    usr.RegServer = BitConverter.ToInt32(d_RegServer, 0);


                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                        usr.Name = Common.GetString(tmpArr);
                        usr.Name = usr.Name.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                        usr.Unique = Common.GetString(tmpArr);
                        usr.Unique = usr.Unique.Replace("\0", "");
                        // 단말기 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                        usr.Password = Common.GetString(tmpArr);
                        usr.Password = usr.Password.Replace("\0", "");
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                        usr.RemotePW = Common.GetString(tmpArr);
                        usr.RemotePW = usr.RemotePW.Replace("\0", "");
                    }

                    usrs.Add(usr);
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                { }
                else
                {
                    log.Error("[R:tUser] Fail to Select user Item.!!!");
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to Select user Item.!!!");
            }

            SocketManager.UDBClient.dbFetchEnd();

            return usrs;
        }

        public User GetUser(int uid)
        {
            User usr = null;

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_accesstype = new byte[4]; byte[] l_accesstype = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
#if _CRYPTO
            byte[] d_remotepwd = new byte[129]; byte[] l_remotepwd = new byte[4];
#else
            //char	d_remotepwd[SIZE.REMOTEPWD+1];	byte[] l_remotepwd;
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
#endif

            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];
            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            // byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            //byte[] d_loginid2 = new byte[20]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            //byte[] d_sipaddr2 = new byte[36]; byte[] l_sipaddr2 = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];
            byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];
            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];
            byte[] d_RegServer = new byte[4]; byte[] l_RegServer = new byte[4];
            string str;
            str = string.Format(" where L_ID = {0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 33, str,
            "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
            "L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
            "C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
            "C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
            "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, d_accesstype.Length, l_accesstype,
            "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
            "L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
            "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
            "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_duressfinger, d_duressfinger.Length, l_duressfinger,
            "L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue,
            "L_RegServer", UDBClient.DefColType.COL_LONG, d_RegServer, d_RegServer.Length, l_RegServer,
            "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length,l_blacklist
            );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                usr = new User();

                usr.ID = BitConverter.ToInt32(d_id, 0);
                usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                usr.Type = BitConverter.ToInt32(d_type, 0);
                usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                usr.AccessType = BitConverter.ToInt32(d_accesstype, 0);
                usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                usr.Identify = BitConverter.ToInt32(d_identify, 0);
                usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                usr.DuressFinger = d_duressfinger;

                usr.UserVoip = new UserVoipInfo();
                usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                usr.AuthValue = BitConverter.ToInt32(d_AuthValue, 0);
                usr.RegServer = BitConverter.ToInt32(d_RegServer, 0);

                usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);

                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // 이름
                    byte[] tmpArr = new byte[65];
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                    usr.Name = Common.GetString(tmpArr);
                    usr.Name = usr.Name.Replace("\0", "");
                    // 사원번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                    usr.Unique = Common.GetString(tmpArr);
                    usr.Unique = usr.Unique.Replace("\0", "");
                    // 단말기 비밀번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                    usr.Password = Common.GetString(tmpArr);
                    usr.Password = usr.Password.Replace("\0", "");
                    // 원격 비밀번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                    usr.RemotePW = Common.GetString(tmpArr);
                    usr.RemotePW = usr.RemotePW.Replace("\0", "");
                }
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            { }
            else
            {
                log.Error("[R:tUser] Fail to Select user Item.!!!");
            }

            return usr;
        }
        #endregion

        #region Visitor infomation (pre)
        /*
        public void GetVisitorList()
        {
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];

            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

            byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tVisitor, 11, "",
            "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
            "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "C_Target", UDBClient.DefColType.COL_CHAR, d_target, d_target.Length, l_target,
            "C_Goal", UDBClient.DefColType.COL_CHAR, d_goal, d_goal.Length, l_goal,
            "C_Company", UDBClient.DefColType.COL_CHAR, d_company, d_company.Length, l_company,
            "C_Info", UDBClient.DefColType.COL_CHAR, d_info, d_info.Length, l_info,
            "C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
            );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Visitor vst = new Visitor();
                    vst.ID = BitConverter.ToInt32(d_id, 0);
                    vst.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    vst.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                    vst.Target = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                    vst.Goal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));
                    vst.Company = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                    vst.Info = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                    vst.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    vst.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                    vst.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                    vst.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                    SystemConfig.VisitorInfo.Add(vst);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tVisitor] Fail to get Visitor List.!!!");
                //bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();
        }
        */
        #endregion

        #region 지문 정보 가져오기
        /// <summary>
        /// 모든 지문 UserFingerInfo에 가져오기
        /// </summary>
        public List<UserFinger> GetUserFingerList() { return GetUserFingerList(SocketManager.UDBClient); }
        public List<UserFinger> GetUserFingerList(UDBClient udbClient)
        {
            List<UserFinger> usrFinger = new List<UserFinger>();

            byte[] d_id = new byte[4];
            byte[] d_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            byte[] len = new byte[4];

            byte retVal = udbClient.dbFetchRead("iUserFinger", 3, "order by L_UID",
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
                "B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir
                );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                Array.Clear(d_textfir, 0, d_textfir.Length);

                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    UserFinger uf = new UserFinger();
                    uf.ID = BitConverter.ToInt32(d_id, 0);
                    uf.IsWideChar = BitConverter.ToInt32(d_iswidechar, 0);
                    uf.strTextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                    //uf.TextFirSize = BitConverter.ToInt32(l_textfir, 0);
                    //Common.memcpy(uf.TextFIR, 0, d_textfir, 0, uf.TextFirSize);

                    usrFinger.Add(uf);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserFinger] Fail to get User Finger List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();

            return usrFinger;
        }

        public UserFinger GetUserFinger(int uid)
        {
            byte[] d_id = new byte[4];
            byte[] d_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            byte[] len = new byte[4];
            string str = string.Format(" where L_UID = {0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserFinger, 3, str,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
                "B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir
                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                UserFinger uf = new UserFinger();
                uf.ID = BitConverter.ToInt32(d_id, 0);
                uf.IsWideChar = BitConverter.ToInt32(d_iswidechar, 0);
                //uf.TextFirSize = BitConverter.ToInt32(l_textfir, 0);
                //uf.TextFIR = (byte[])d_textfir.Clone();
                //Common.memcpy(uf.TextFIR, 0, d_textfir, 0, uf.TextFirSize);
                uf.strTextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));

                return uf;
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tEmploye] Fail to get Employe Item.!!!");
            }
            return null;

        }

        //public UserFinger GetUserFinger(int uid)
        //{
        //    byte[] d_id = new byte[4];
        //    byte[] d_iswidechar = new byte[4];
        //    byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
        //    byte[] len = new byte[4];
        //    UserFinger uf = null;
        //    string strQuery = string.Format("Where L_UID = {0}", uid);
        //    byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserFinger, 2, strQuery,
        //        //"L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
        //        "isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
        //        "textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir
        //        );

        //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        uf = new UserFinger();
        //        uf.ID = BitConverter.ToInt32(d_id, 0);
        //        uf.IsWideChar = BitConverter.ToInt32(d_iswidechar, 0);
        //        uf.TextFIR = new byte[d_textfir.Length];
        //        uf.TextFIR = (byte[])d_textfir.Clone();
        //        SystemConfig.UserFingerInfo.Add(uf);
        //    }
        //    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
        //    {
        //        log.Error(string.Format("[R:iUserFinger] Fail to get ID:{0} User Finger List.!!!", uid));
        //        //bResult = false;
        //    }
        //    return uf;
        //}
        #endregion

        #region 카드 정보
        public UserCards GetUserCards() { return GetUserCards(SocketManager.UDBClient); }
        public UserCards GetUserCards(UDBClient udbClient)
        {
            UserCards usrCards = new UserCards();

            //byte[] d_cardNum = new byte[SIZE.CARDNUM + 1];
            byte[] d_cardNum = new byte[40 + 1];
            byte[] l_cardNum = new byte[4];
            byte[] d_id = new byte[4];
            //byte[] d_index = new byte[4];
            //byte[] d_checkData = new byte[4];
            byte[] len = new byte[4];

            int nTotalCount = 0;
            udbClient.dbGetRecordCount("iUserCard", "", ref nTotalCount);

            byte retVal = udbClient.dbFetchRead(DBTable.iUserCard, 2, "",
                "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_cardNum, d_cardNum.Length, l_cardNum,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len
                //"L_Index", UDBClient.DefColType.COL_LONG, d_index, d_index.Length, len,
                //"L_CheckData", UDBClient.DefColType.COL_LONG, d_checkData, d_checkData.Length, len
                );

            int nCount = 0;
            string strPattern = @"^[a-zA-Z0-9]*$";
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int nUID = BitConverter.ToInt32(d_id, 0);

                    string strCardNo = Common.GetString(d_cardNum, 0, BitConverter.ToInt32(l_cardNum, 0)).Replace("\0", "");
                    //string strCardNo = Common.GetString(d_cardNum, 0, BitConverter.ToInt32(l_cardNum, 0));
                    //int nIdx = strCardNo.IndexOf("\0");
                    //strCardNo = strCardNo.Remove(nIdx);

                    UserCard uc = new UserCard();
                    uc.CardNum = strCardNo;
                    uc.ID = nUID;

                    bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
                    //if (isMatch)
                    //{
                    //uc.Index = BitConverter.ToInt32(d_index, 0);
                    //uc.CheckData = BitConverter.ToInt32(d_checkData, 0);

                    usrCards.Add(uc);

                    nCount++;
                    if (onUpdateMsg != null) onUpdateMsg("TDS_CARD_INFO", nCount, nTotalCount);
                    //}
                    //else
                    //{
                    //    if (invalidCards == null)
                    //        invalidCards = new List<UserCard>();
                    //    invalidCards.Add(uc);
                    if (!isMatch)
                        log.Info(string.Format("[DBFunction] Invalid card value : {0}, User ID :{1}", strCardNo, nUID));
                    //}

                    Array.Clear(d_cardNum, 0, d_cardNum.Length);
                    Array.Clear(d_id, 0, d_id.Length);

                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserCard] Fail to get User Card List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();

            return usrCards;
        }
        //public void GetUserCardList() { GetUserCardList(SocketManager.UDBClient); }
        //public void GetUserCardList(UDBClient udbClient)
        //{
        //    //List<UserCard> invalidCards = null;

        //    //byte[] d_cardNum = new byte[SIZE.CARDNUM + 1];
        //    byte[] d_cardNum = new byte[40 + 1];
        //    byte[] l_cardNum = new byte[4];
        //    byte[] d_id = new byte[4];
        //    //byte[] d_index = new byte[4];
        //    //byte[] d_checkData = new byte[4];
        //    byte[] len = new byte[4];

        //    int nTotalCount = 0;
        //    udbClient.dbGetRecordCount("iUserCard", "", ref nTotalCount);

        //    byte retVal = udbClient.dbFetchRead(DBTable.iUserCard, 2, "",
        //        "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_cardNum, d_cardNum.Length, l_cardNum,
        //        "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len
        //        //"L_Index", UDBClient.DefColType.COL_LONG, d_index, d_index.Length, len,
        //        //"L_CheckData", UDBClient.DefColType.COL_LONG, d_checkData, d_checkData.Length, len
        //        );

        //    int nCount = 0;
        //    string strPattern = @"^[a-zA-Z0-9]*$";
        //    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        retVal = udbClient.dbFetchGet();
        //        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //        {
        //            int nUID = BitConverter.ToInt32(d_id, 0);

        //            string strCardNo = Common.GetString(d_cardNum, 0, BitConverter.ToInt32(l_cardNum, 0)).Replace("\0", "");
        //            //string strCardNo = Common.GetString(d_cardNum, 0, BitConverter.ToInt32(l_cardNum, 0));
        //            //int nIdx = strCardNo.IndexOf("\0");
        //            //strCardNo = strCardNo.Remove(nIdx);



        //            UserCard uc = new UserCard();
        //            uc.CardNum = strCardNo;
        //            uc.ID = nUID;

        //            bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
        //            //if (isMatch)
        //            //{
        //            //uc.Index = BitConverter.ToInt32(d_index, 0);
        //            //uc.CheckData = BitConverter.ToInt32(d_checkData, 0);

        //            SystemConfig.UserCardInfo.Add(uc);

        //            nCount++;
        //            if (onUpdateMsg != null) onUpdateMsg(nTotalCount, nCount, "TDS_CARD_INFO");
        //            //}
        //            //else
        //            //{
        //            //    if (invalidCards == null)
        //            //        invalidCards = new List<UserCard>();
        //            //    invalidCards.Add(uc);
        //            if (!isMatch)
        //                log.Info(string.Format("[DBFunction] Invalid card value : {0}, User ID :{1}", strCardNo, nUID));
        //            //}

        //            Array.Clear(d_cardNum, 0, d_cardNum.Length);
        //            Array.Clear(d_id, 0, d_id.Length);

        //        }
        //    }
        //    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
        //    {
        //        log.Error("[R:iUserCard] Fail to get User Card List.!!!");
        //        //bResult = false;
        //    }
        //    udbClient.dbFetchEnd();

        //    //if (invalidCards != null)
        //    //{
        //    //    foreach (UserCard delCard in invalidCards)
        //    //    {
        //    //        string strDel = string.Format("delete from iUsercard where L_uid = {0} and C_CardNum = '{1}'", delCard.ID, delCard.CardNum);
        //    //        retVal = SocketManager.UDBClient.dbExecuteQuery(strDel);
        //    //    }
        //    //}
        //}

        public List<UserCard> GetUserCard(int uid)
        {
            List<UserCard> usrCards = null;
            //List<UserCard> invalidCards = null;

            byte[] d_cardNum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardNum = new byte[4];
            byte[] d_id = new byte[4];
            //byte[] d_index = new byte[4];
            //byte[] d_checkData = new byte[4];
            byte[] len = new byte[4];
            string strWhere = string.Format("Where L_UID = {0}", uid);
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.iUserCard, 2, strWhere,
                "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_cardNum, d_cardNum.Length, l_cardNum,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len
                    //"L_Index", UDBClient.DefColType.COL_LONG, d_index, d_index.Length, len,
                    //"L_CheckData", UDBClient.DefColType.COL_LONG, d_checkData, d_checkData.Length, len
                );

                string strPattern = @"^[a-zA-Z0-9]*$";
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (usrCards == null) usrCards = new List<UserCard>();

                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nUID = BitConverter.ToInt32(d_id, 0);
                        string strCardNo = Common.GetString(d_cardNum, 0, BitConverter.ToInt32(l_cardNum, 0)).Replace("\0", "");
                        //string strCardNo = Common.GetString(d_cardNum, 0, BitConverter.ToInt32(l_cardNum, 0));
                        //int nIdx = strCardNo.IndexOf("\0");
                        //if (nIdx > 0)
                        //    strCardNo = strCardNo.Remove(nIdx);

                        UserCard uc = new UserCard();
                        uc.CardNum = strCardNo;
                        uc.ID = nUID;

                        bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
                        //if (isMatch)
                        //{
                        usrCards.Add(uc);
                        //}
                        //else
                        //{
                        //    if (invalidCards == null)
                        //        invalidCards = new List<UserCard>();

                        //    invalidCards.Add(uc);
                        if (!isMatch)
                            log.Info(string.Format("[DBFunction] Invalid card value : {0}, User ID :{1}", strCardNo, nUID));
                        //}
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:iUserCard] Fail to get User Card List.!!!");
                }

                //if (invalidCards != null)
                //{
                //    foreach (UserCard delCard in invalidCards)
                //    {
                //        string strDel = string.Format("delete from iUsercard where L_uid = {0} and C_CardNum = {1}", delCard.ID, delCard.CardNum);
                //        SocketManager.UDBClient.dbExecuteQuery(strDel);
                //    }
                //}
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            return usrCards;
        }
        #endregion

        #region 사진 정보
        public void GetUserPictuerList() { GetUserPictuerList(SocketManager.UDBClient, ""); }
        public void GetUserPictuerList(UDBClient udbClient, string Query)
        {
            string strQuery = "";
            byte[] d_id = new byte[4];
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF + 1]; byte[] l_picture = new byte[4];
            byte[] len = new byte[4];

            if (Query == "") strQuery = "where a.L_ID=b.L_UID and a.L_ID=c.L_UID orderby a.L_ID";

            byte retVal = udbClient.dbFetchRead(DBTable.iUserPicture, 2, strQuery,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //d_picture = new byte[SIZE.PICTURE_BUFF + 1];  

                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    UserPicture up = new UserPicture();
                    up.ID = BitConverter.ToInt32(d_id, 0);
                    //up.Picture = (byte[])d_picture.Clone();
                    Common.memcpy(up.Picture, 0, d_picture, 0, BitConverter.ToInt32(l_picture, 0));
                    //SystemConfig.UserPictureInfo.Add(up);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserPicture] Fail to get User Picture List.!!!");
            }
            udbClient.dbFetchEnd();
        }

        public UserPicture GetUserPictuer(int uid)
        {
            byte[] d_id = new byte[4];
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF + 1]; byte[] l_picture = new byte[4];
            byte[] len = new byte[4];
            string str = string.Format("Where L_UID={0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserPicture, 2, str,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                UserPicture up = new UserPicture();
                up.ID = BitConverter.ToInt32(d_id, 0);
                up.Picture = new byte[d_picture.Length];
                //up.Picture = (byte[])d_picture.Clone();
                Common.memcpy(up.Picture, 0, d_picture, 0, BitConverter.ToInt32(l_picture, 0));

                return up;
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserPicture] Fail to get User Picture List.!!!");
            }
            return null;
        }
        #endregion

        #region 얼굴 정보
        public List<UserFace> GetUserFaceList() { return GetUserFaceList(SocketManager.UDBClient); }
        public List<UserFace> GetUserFaceList(UDBClient udbClient)
        {
            List<UserFace> usrFace = new List<UserFace>();

            byte[] d_id = new byte[4];
            byte[] d_face = new byte[SIZE.FACE + 1]; byte[] l_face = new byte[4];
            byte[] len = new byte[4];

            byte retVal = udbClient.dbFetchRead(DBTable.iUserFace, 2, "",
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_face, d_face.Length, l_face
                );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    UserFace uf = new UserFace();
                    uf.ID = BitConverter.ToInt32(d_id, 0);
                    uf.FaceLen = BitConverter.ToInt32(l_face, 0);
                    Common.memcpy(uf.Face, 0, d_face, 0, uf.FaceLen);

                    usrFace.Add(uf);
                }

                Array.Clear(d_id, 0, 4);
                Array.Clear(d_face, 0, SIZE.FACE + 1);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserFace] Fail to get User Face List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();

            return usrFace;
        }

        public UserFace GetUserFace(int uid)
        {
            byte[] d_id = new byte[4];
            byte[] d_face = new byte[SIZE.FACE + 1]; byte[] l_face = new byte[4];
            byte[] len = new byte[4];
            string str = string.Format("Where L_UID={0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("iUserFace", 2, str,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_face, d_face.Length, l_face
                );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                UserFace uf = new UserFace();
                uf.ID = BitConverter.ToInt32(d_id, 0);
                uf.FaceLen = BitConverter.ToInt32(l_face, 0);
                Common.memcpy(uf.Face, 0, d_face, 0, uf.FaceLen);

                return uf;
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserFace] Fail to get User Face List.!!!");
                //bResult = false;
            }
            return null;
        }
        #endregion

        #region 홍채 정보
        public List<UserIris> GetUserIrisList() { return GetUserIrisList(SocketManager.UDBClient); }
        public List<UserIris> GetUserIrisList(UDBClient udbClient)
        {
            List<UserIris> usrIris = new List<UserIris>();

            byte[] d_id = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS + 1]; byte[] l_iris = new byte[4];
            byte[] len = new byte[4];

            byte retVal = udbClient.dbFetchRead(DBTable.iUserIris, 2, "",
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris
                );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    UserIris uf = new UserIris();
                    uf.ID = BitConverter.ToInt32(d_id, 0);
                    uf.IrisLen = BitConverter.ToInt32(l_iris, 0);
                    Common.memcpy(uf.Iris, 0, d_iris, 0, uf.IrisLen);

                    usrIris.Add(uf);
                }

                Array.Clear(d_id, 0, 4);
                Array.Clear(d_iris, 0, SIZE.IRIS + 1);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserIris] Fail to get User Iris List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();

            return usrIris;
        }
        public UserIris GetUserIris(int uid)
        {
            byte[] d_id = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS + 1]; byte[] l_iris = new byte[4];
            byte[] len = new byte[4];
            string str = string.Format("Where L_UID={0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("iUserIris", 2, str,
                "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                UserIris uf = new UserIris();
                uf.ID = BitConverter.ToInt32(d_id, 0);
                uf.IrisLen = BitConverter.ToInt32(l_iris, 0);
                Common.memcpy(uf.Iris, 0, d_iris, 0, uf.IrisLen);

                return uf;
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserIris] Fail to get User Iris List.!!!");
                //bResult = false;
            }
            return null;
        }
        #endregion

        #region 모바일키 정보
        public List<UserMobileKey> GetUserMobileKeyList()
        {
            List<UserMobileKey> imkeyInfo = new List<UserMobileKey>();

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_mobilephone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_mobilephone = new byte[4];
            byte[] d_keytype = new byte[4]; byte[] l_keytype = new byte[4];
            byte[] d_countrycode = new byte[SIZE.COUNTRYCODE + 1]; byte[] l_countrycode = new byte[4];
            byte[] d_period = new byte[SIZE.LEN_IMKEYPERIOD + 1]; byte[] l_period = new byte[4];
            byte[] d_issuecount = new byte[4]; byte[] l_issuecount = new byte[4];
            byte[] d_keyno = new byte[SIZE.LEN_KEYNO + 1]; byte[] l_keyno = new byte[4];
            byte[] d_nowissue = new byte[4]; byte[] l_nowissue = new byte[4];
            byte[] d_uuid = new byte[SIZE.UUID]; byte[] l_uuid = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.iUserMobileKey, 9, "",
                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                    "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, d_mobilephone.Length, l_mobilephone,
                    "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, d_countrycode.Length, l_countrycode,
                    "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, d_keytype.Length, l_keytype,
                    "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_period, d_period.Length, l_period,
                    "L_Issuecount", UDBClient.DefColType.COL_LONG, d_issuecount, d_issuecount.Length, l_issuecount,
                    "C_KeyNo", UDBClient.DefColType.COL_VCHAR, d_keyno, d_keyno.Length, l_keyno,
                    "L_NowIssue", UDBClient.DefColType.COL_LONG, d_nowissue, d_nowissue.Length, l_nowissue,
                    "B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length, l_uuid
                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        UserMobileKey umk = new UserMobileKey();

                        umk.ID = BitConverter.ToInt32(d_id, 0);
                        umk.MobilePhone = Common.GetString(d_mobilephone, 0, BitConverter.ToInt32(l_mobilephone, 0));
                        umk.CountryCode = Common.GetString(d_countrycode, 0, BitConverter.ToInt32(l_countrycode, 0));
                        umk.KeyType = BitConverter.ToInt32(d_keytype, 0);
                        umk.period = Common.GetString(d_period, 0, BitConverter.ToInt32(l_period, 0));
                        umk.IssueCount = BitConverter.ToInt32(d_issuecount, 0);
                        umk.KeyNo = Common.GetString(d_keyno, 0, BitConverter.ToInt32(l_keyno, 0));
                        umk.NowIssue = BitConverter.ToInt32(d_nowissue, 0);
                        Common.memcpy(umk.UUID, 0, d_uuid, 0, SIZE.UUID);

                        imkeyInfo.Add(umk);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:iUserMobileKey] Fail to get MobileKey List.!!!");
                    //bResult = false;
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            return imkeyInfo;
        }

        public UserMobileKey GetUserMobileKey(int uid)
        {
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_mobilephone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_mobilephone = new byte[4];
            byte[] d_keytype = new byte[4]; byte[] l_keytype = new byte[4];
            byte[] d_countrycode = new byte[SIZE.COUNTRYCODE + 1]; byte[] l_countrycode = new byte[4];
            byte[] d_period = new byte[SIZE.LEN_IMKEYPERIOD + 1]; byte[] l_period = new byte[4];
            byte[] d_issuecount = new byte[4]; byte[] l_issuecount = new byte[4];
            byte[] d_keyno = new byte[SIZE.LEN_KEYNO + 1]; byte[] l_keyno = new byte[4];
            byte[] d_nowissue = new byte[4]; byte[] l_nowissue = new byte[4];
            byte[] d_uuid = new byte[SIZE.UUID]; byte[] l_uuid = new byte[4];
            string str = string.Format("Where L_UID={0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserMobileKey, 9, str,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                    "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, d_mobilephone.Length, l_mobilephone,
                    "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, d_countrycode.Length, l_countrycode,
                    "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, d_keytype.Length, l_keytype,
                    "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_period, d_period.Length, l_period,
                    "L_Issuecount", UDBClient.DefColType.COL_LONG, d_issuecount, d_issuecount.Length, l_issuecount,
                    "C_KeyNo", UDBClient.DefColType.COL_VCHAR, d_keyno, d_keyno.Length, l_keyno,
                    "L_NowIssue", UDBClient.DefColType.COL_LONG, d_nowissue, d_nowissue.Length, l_nowissue,
                    "B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length, l_uuid
                );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                UserMobileKey umk = new UserMobileKey();
                umk.ID = BitConverter.ToInt32(d_id, 0);
                umk.MobilePhone = Common.GetString(d_mobilephone, 0, BitConverter.ToInt32(l_mobilephone, 0));
                umk.CountryCode = Common.GetString(d_countrycode, 0, BitConverter.ToInt32(l_countrycode, 0));
                umk.KeyType = BitConverter.ToInt32(d_keytype, 0);
                umk.period = Common.GetString(d_period, 0, BitConverter.ToInt32(l_period, 0));
                umk.IssueCount = BitConverter.ToInt32(d_issuecount, 0);
                umk.KeyNo = Common.GetString(d_keyno, 0, BitConverter.ToInt32(l_keyno, 0));
                umk.NowIssue = BitConverter.ToInt32(d_nowissue, 0);
                umk.UUID = new byte[SIZE.UUID];
                Common.memcpy(umk.UUID, 0, d_uuid, 0, SIZE.UUID);

                return umk;
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iUserMobileKey] Fail to get User MobileKey List.!!!");
                //bResult = false;
            }
            return null;
        }

        #endregion

        #region 내방자 정보 가져오기
        public List<Visited> GetVisitedList()
        {
            List<Visited> vstInfo = new List<Visited>();
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_regDate = new byte[SIZE.DATETIME + 1]; byte[] l_regDate = new byte[4];
            byte[] d_lastDate = new byte[SIZE.DATEONLY + 1]; byte[] l_lastDate = new byte[4];

            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tVisited, 10, "",
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                    "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                    "C_RegDate", UDBClient.DefColType.COL_VCHAR, d_regDate, d_regDate.Length, l_regDate,
                    "C_LastDate", UDBClient.DefColType.COL_CHAR, d_lastDate, d_lastDate.Length, l_lastDate,
                    "C_Company", UDBClient.DefColType.COL_CHAR, d_company, d_company.Length, l_company,
                    "C_Info", UDBClient.DefColType.COL_CHAR, d_info, d_info.Length, l_info,
                    "C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
                    "C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
                    "C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
                    "C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Visited vst = new Visited();
                        vst.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        vst.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        vst.RegDate = Common.GetString(d_regDate, 0, BitConverter.ToInt32(l_regDate, 0));
                        vst.LastDate = Common.GetString(d_lastDate, 0, BitConverter.ToInt32(l_lastDate, 0));
                        vst.Company = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                        vst.Info = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                        vst.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                        vst.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                        vst.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                        vst.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                        vstInfo.Add(vst);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tVisitor] Fail to get Visitor List.!!!");
                    //bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
            return vstInfo;
        }
        #endregion

        #region Unis Work Database info
        #region Get Code Name List
        public CodeNames GetCodeNameList(DBTable table, string query = "")
        {
            CodeNames cns = new CodeNames();

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            if (table == DBTable.cAuthority)
            {
                //byte[] setLocal = new byte[4];
                //byte[] regInfo = new byte[4];
                //byte[] dataBackup = new byte[4];
                //byte[] mgrTerminal = new byte[4];
                //byte[] regControl = new byte[4];
                //byte[] delControl = new byte[4];
                //byte[] setShutdown = new byte[4];
                //byte[] regAdmin = new byte[4];
                //byte[] modAdmin = new byte[4];
                //byte[] regEmploye = new byte[4];
                //byte[] modEmploye = new byte[4];
                //byte[] outEmploye = new byte[4];
                //byte[] regVisitor = new byte[4];
                //byte[] outVisitor = new byte[4];
                //byte[] chgBlacklist = new byte[4];
                //byte[] relBlacklist = new byte[4];
                //byte[] modBlacklist = new byte[4];
                //byte[] delBlacklist = new byte[4];
                //byte[] regMoney = new byte[4];
                //byte[] regWork = new byte[4];
                //byte[] setWork = new byte[4];
                //byte[] modWork = new byte[4];
                //byte[] regMeal = new byte[4];
                //byte[] setMeal = new byte[4];
                //byte[] modMeal = new byte[4];
                //byte[] delResult = new byte[4];
                //byte[] delWork = new byte[4];
                //byte[] delMeal = new byte[4];
                //byte[] mgrScope = new byte[4];
                //byte[] customized = new byte[4];
                byte[] d_mgrScope = new byte[4];

                byte[] d_MntMgr = new byte[4];
                byte[] d_MntClient = new byte[4];
                byte[] d_MntTerminal = new byte[4];
                byte[] d_MntAuthLog = new byte[4];
                byte[] d_MntEvent = new byte[4];

                byte[] d_TmnMgr = new byte[4];
                byte[] d_TmnAdd = new byte[4];
                byte[] d_TmnMod = new byte[4];
                byte[] d_TmnDel = new byte[4];
                byte[] d_TmnUpgrade = new byte[4];
                byte[] d_TmnOption = new byte[4];
                byte[] d_TmnAdmin = new byte[4];
                byte[] d_TmnSendFile = new byte[4];

                byte[] d_EmpMgr = new byte[4];
                byte[] d_EmpAdd = new byte[4];
                byte[] d_EmpMod = new byte[4];
                byte[] d_EmpDel = new byte[4];
                byte[] d_EmpSendTerminal = new byte[4];
                byte[] d_EmpTerminalMng = new byte[4];
                byte[] d_EmpRegAdmin = new byte[4];

                byte[] d_VstMgr = new byte[4];
                byte[] d_VstAdd = new byte[4];
                byte[] d_VstMod = new byte[4];
                byte[] d_VstDel = new byte[4];

                byte[] d_BlckMgr = new byte[4];
                byte[] d_BlckChange = new byte[4];
                byte[] d_BlckRelease = new byte[4];
                byte[] d_BlckDel = new byte[4];
                byte[] d_BlckMod = new byte[4];

                byte[] d_AccMgr = new byte[4];
                byte[] d_AccSet = new byte[4];

                byte[] d_MapMgr = new byte[4];
                byte[] d_MapSet = new byte[4];

                byte[] d_TnaMgr = new byte[4];
                byte[] d_TnaSet = new byte[4];
                byte[] d_TnaSpecial = new byte[4];
                byte[] d_TnaWork = new byte[4];
                byte[] d_TnaOutState = new byte[4];
                byte[] d_TnaOutExcRecord = new byte[4];
                byte[] d_TnaSummary = new byte[4];
                byte[] d_TnaSendResult = new byte[4];
                byte[] d_TnaDelData = new byte[4];

                byte[] d_MealMgr = new byte[4];
                byte[] d_MealOutRecord = new byte[4];
                byte[] d_MealDelData = new byte[4];
                byte[] d_MealOutDept = new byte[4];
                byte[] d_MealOutPerson = new byte[4];
                byte[] d_MealSet = new byte[4];

                byte[] d_LogMgr = new byte[4];
                byte[] d_LogOutRecord = new byte[4];
                byte[] d_LogDelRecord = new byte[4];
                byte[] d_DataBackup = new byte[4];

                byte[] d_SetMgr = new byte[4];
                byte[] d_SetLocal = new byte[4];
                byte[] d_SetServer = new byte[4];
                byte[] d_SetPwd = new byte[4];
                byte[] d_SetMail = new byte[4];
                byte[] d_SetWork = new byte[4];
                byte[] d_SetEtc = new byte[4];

                byte[] d_SetRegInfo = new byte[4];
                byte[] len = new byte[4];
                int longSize = 4;

                query += " order by C_Code";

                try
                {
                    byte retVal = SocketManager.UDBClient.dbFetchRead(table, 63, query,
                        "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                        //"L_SetLocal", UDBClient.DefColType.COL_LONG, setLocal, longSize, len,
                        //"L_RegInfo", UDBClient.DefColType.COL_LONG, regInfo, longSize, len,
                        //"L_DataBackup", UDBClient.DefColType.COL_LONG, dataBackup, longSize, len,
                        //"L_MgrTerminal", UDBClient.DefColType.COL_LONG, mgrTerminal, longSize, len,
                        //"L_RegControl", UDBClient.DefColType.COL_LONG, regControl, longSize, len,
                        //"L_SetControl", UDBClient.DefColType.COL_LONG, delControl, longSize, len,
                        //"L_SetShutdown", UDBClient.DefColType.COL_LONG, setShutdown, longSize, len,
                        //"L_RegAdmin", UDBClient.DefColType.COL_LONG, regAdmin, longSize, len,
                        //"L_ModAdmin", UDBClient.DefColType.COL_LONG, modAdmin, longSize, len,
                        //"L_RegEmploye", UDBClient.DefColType.COL_LONG, regEmploye, longSize, len,
                        //"L_ModEmploye", UDBClient.DefColType.COL_LONG, modEmploye, longSize, len,
                        //"L_OutEmploye", UDBClient.DefColType.COL_LONG, outEmploye, longSize, len,
                        //"L_RegVisitor", UDBClient.DefColType.COL_LONG, regVisitor, longSize, len,
                        //"L_OutVisitor", UDBClient.DefColType.COL_LONG, outVisitor, longSize, len,
                        //"L_ChgBlacklist", UDBClient.DefColType.COL_LONG, chgBlacklist, longSize, len,
                        //"L_RelBlacklist", UDBClient.DefColType.COL_LONG, relBlacklist, longSize, len,
                        //"L_ModBlacklist", UDBClient.DefColType.COL_LONG, modBlacklist, longSize, len,
                        //"L_DelBlacklist", UDBClient.DefColType.COL_LONG, delBlacklist, longSize, len,
                        //"L_RegMoney", UDBClient.DefColType.COL_LONG, regMoney, longSize, len,
                        //"L_RegWork", UDBClient.DefColType.COL_LONG, regWork, longSize, len,
                        //"L_SetWork", UDBClient.DefColType.COL_LONG, setWork, longSize, len,
                        //"L_ModWork", UDBClient.DefColType.COL_LONG, modWork, longSize, len,
                        //"L_RegMeal", UDBClient.DefColType.COL_LONG, regMeal, longSize, len,
                        //"L_SetMeal", UDBClient.DefColType.COL_LONG, setMeal, longSize, len,
                        //"L_ModMeal", UDBClient.DefColType.COL_LONG, modMeal, longSize, len,
                        //"L_DelResult", UDBClient.DefColType.COL_LONG, delResult, longSize, len,
                        //"L_DelWork", UDBClient.DefColType.COL_LONG, delWork, longSize, len,
                        //"L_DelMeal", UDBClient.DefColType.COL_LONG, delMeal, longSize, len,
                        //"L_MgrScope", UDBClient.DefColType.COL_LONG, mgrScope, longSize, len,
                        //"L_Customized", UDBClient.DefColType.COL_LONG, customized, longSize, len
                        "L_MgrScope", UDBClient.DefColType.COL_LONG, d_mgrScope, longSize, len,

                        "L_MntMgr", UDBClient.DefColType.COL_LONG, d_MntMgr, longSize, len,
                        "L_MntClient", UDBClient.DefColType.COL_LONG, d_MntClient, longSize, len,
                        "L_MntTerminal", UDBClient.DefColType.COL_LONG, d_MntTerminal, longSize, len,
                        "L_MntAuthLog", UDBClient.DefColType.COL_LONG, d_MntAuthLog, longSize, len,
                        "L_MntEvent", UDBClient.DefColType.COL_LONG, d_MntEvent, longSize, len,
                        "L_TmnMgr", UDBClient.DefColType.COL_LONG, d_TmnMgr, longSize, len,
                        "L_TmnAdd", UDBClient.DefColType.COL_LONG, d_TmnAdd, longSize, len,
                        "L_TmnMod", UDBClient.DefColType.COL_LONG, d_TmnMod, longSize, len,
                        "L_TmnDel", UDBClient.DefColType.COL_LONG, d_TmnDel, longSize, len,
                        "L_TmnUpgrade", UDBClient.DefColType.COL_LONG, d_TmnUpgrade, longSize, len,
                        "L_TmnOption", UDBClient.DefColType.COL_LONG, d_TmnOption, longSize, len,
                        "L_TmnAdmin", UDBClient.DefColType.COL_LONG, d_TmnAdmin, longSize, len,
                        "L_TmnSendFile", UDBClient.DefColType.COL_LONG, d_TmnSendFile, longSize, len,
                        "L_EmpMgr", UDBClient.DefColType.COL_LONG, d_EmpMgr, longSize, len,
                        "L_EmpAdd", UDBClient.DefColType.COL_LONG, d_EmpAdd, longSize, len,
                        "L_EmpMod", UDBClient.DefColType.COL_LONG, d_EmpMod, longSize, len,
                        "L_EmpDel", UDBClient.DefColType.COL_LONG, d_EmpDel, longSize, len,
                        "L_EmpSendTerminal", UDBClient.DefColType.COL_LONG, d_EmpSendTerminal, longSize, len,
                        "L_EmpTerminalMng", UDBClient.DefColType.COL_LONG, d_EmpTerminalMng, longSize, len,
                        "L_EmpRegAdmin", UDBClient.DefColType.COL_LONG, d_EmpRegAdmin, longSize, len,
                        "L_VstMgr", UDBClient.DefColType.COL_LONG, d_VstMgr, longSize, len,
                        "L_VstAdd", UDBClient.DefColType.COL_LONG, d_VstAdd, longSize, len,
                        "L_VstMod", UDBClient.DefColType.COL_LONG, d_VstMod, longSize, len,
                        "L_VstDel", UDBClient.DefColType.COL_LONG, d_VstDel, longSize, len,
                        "L_BlckMgr", UDBClient.DefColType.COL_LONG, d_BlckMgr, longSize, len,
                        "L_BlckChange", UDBClient.DefColType.COL_LONG, d_BlckChange, longSize, len,
                        "L_BlckRelease", UDBClient.DefColType.COL_LONG, d_BlckRelease, longSize, len,
                        "L_BlckDel", UDBClient.DefColType.COL_LONG, d_BlckDel, longSize, len,
                        "L_BlckMod", UDBClient.DefColType.COL_LONG, d_BlckMod, longSize, len,
                        "L_AccMgr", UDBClient.DefColType.COL_LONG, d_AccMgr, longSize, len,
                        "L_AccSet", UDBClient.DefColType.COL_LONG, d_AccSet, longSize, len,
                        "L_MapMgr", UDBClient.DefColType.COL_LONG, d_MapMgr, longSize, len,
                        "L_MapSet", UDBClient.DefColType.COL_LONG, d_MapSet, longSize, len,
                        "L_TnaMgr", UDBClient.DefColType.COL_LONG, d_TnaMgr, longSize, len,
                        "L_TnaSet", UDBClient.DefColType.COL_LONG, d_TnaSet, longSize, len,
                        "L_TnaSpecial", UDBClient.DefColType.COL_LONG, d_TnaSpecial, longSize, len,
                        "L_TnaWork", UDBClient.DefColType.COL_LONG, d_TnaWork, longSize, len,
                        "L_TnaOutState", UDBClient.DefColType.COL_LONG, d_TnaOutState, longSize, len,
                        "L_TnaOutExcRecord", UDBClient.DefColType.COL_LONG, d_TnaOutExcRecord, longSize, len,
                        "L_TnaSummary", UDBClient.DefColType.COL_LONG, d_TnaSummary, longSize, len,
                        "L_TnaSendResult", UDBClient.DefColType.COL_LONG, d_TnaSendResult, longSize, len,
                        "L_TnaDelData", UDBClient.DefColType.COL_LONG, d_TnaDelData, longSize, len,
                        "L_MealMgr", UDBClient.DefColType.COL_LONG, d_MealMgr, longSize, len,
                        "L_MealOutRecord", UDBClient.DefColType.COL_LONG, d_MealOutRecord, longSize, len,
                        "L_MealDelData", UDBClient.DefColType.COL_LONG, d_MealDelData, longSize, len,
                        "L_MealOutDept", UDBClient.DefColType.COL_LONG, d_MealOutDept, longSize, len,
                        "L_MealOutPerson", UDBClient.DefColType.COL_LONG, d_MealOutPerson, longSize, len,
                        "L_MealSet", UDBClient.DefColType.COL_LONG, d_MealSet, longSize, len,
                        "L_LogMgr", UDBClient.DefColType.COL_LONG, d_LogMgr, longSize, len,
                        "L_LogOutRecord", UDBClient.DefColType.COL_LONG, d_LogOutRecord, longSize, len,
                        "L_LogDelRecord", UDBClient.DefColType.COL_LONG, d_LogDelRecord, longSize, len,
                        "L_DataBackup", UDBClient.DefColType.COL_LONG, d_DataBackup, longSize, len,
                        "L_SetMgr", UDBClient.DefColType.COL_LONG, d_SetMgr, longSize, len,
                        "L_SetLocal", UDBClient.DefColType.COL_LONG, d_SetLocal, longSize, len,
                        "L_SetServer", UDBClient.DefColType.COL_LONG, d_SetServer, longSize, len,
                        "L_SetPwd", UDBClient.DefColType.COL_LONG, d_SetPwd, longSize, len,
                        "L_SetMail", UDBClient.DefColType.COL_LONG, d_SetMail, longSize, len,
                        "L_SetWork", UDBClient.DefColType.COL_LONG, d_SetWork, longSize, len,
                        "L_SetEtc", UDBClient.DefColType.COL_LONG, d_SetEtc, longSize, len,
                        "L_SetRegInfo", UDBClient.DefColType.COL_LONG, d_SetRegInfo, longSize, len
                    );
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            CodeName cn = new CodeName();
                            cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                            AuthorityItem auth = new AuthorityItem();
                            //auth.chgBlacklist = Convert.ToBoolean(BitConverter.ToInt32(chgBlacklist, 0));
                            //auth.customized = Convert.ToBoolean(BitConverter.ToInt32(customized, 0));
                            //auth.dataBackup = Convert.ToBoolean(BitConverter.ToInt32(dataBackup, 0));
                            //auth.delBlacklist = Convert.ToBoolean(BitConverter.ToInt32(delBlacklist, 0));
                            //auth.delControl = Convert.ToBoolean(BitConverter.ToInt32(delControl, 0));
                            //auth.delMeal = Convert.ToBoolean(BitConverter.ToInt32(delMeal, 0));
                            //auth.delResult = Convert.ToBoolean(BitConverter.ToInt32(delResult, 0));
                            //auth.delWork = Convert.ToBoolean(BitConverter.ToInt32(delWork, 0));
                            //auth.mgrScope = BitConverter.ToInt32(mgrScope, 0);
                            //auth.mgrTerminal = Convert.ToBoolean(BitConverter.ToInt32(mgrTerminal, 0));
                            //auth.modAdmin = Convert.ToBoolean(BitConverter.ToInt32(modAdmin, 0));
                            //auth.modBlacklist = Convert.ToBoolean(BitConverter.ToInt32(modBlacklist, 0));
                            //auth.modEmploye = Convert.ToBoolean(BitConverter.ToInt32(modEmploye, 0));
                            //auth.modMeal = Convert.ToBoolean(BitConverter.ToInt32(modMeal, 0));
                            //auth.modWork = Convert.ToBoolean(BitConverter.ToInt32(modWork, 0));
                            //auth.outEmploye = Convert.ToBoolean(BitConverter.ToInt32(outEmploye, 0));
                            //auth.outVisitor = Convert.ToBoolean(BitConverter.ToInt32(outVisitor, 0));
                            //auth.regAdmin = Convert.ToBoolean(BitConverter.ToInt32(regAdmin, 0));
                            //auth.regControl = Convert.ToBoolean(BitConverter.ToInt32(regControl, 0));
                            //auth.regEmploye = Convert.ToBoolean(BitConverter.ToInt32(regEmploye, 0));
                            //auth.regInfo = Convert.ToBoolean(BitConverter.ToInt32(regInfo, 0));
                            //auth.regMeal = Convert.ToBoolean(BitConverter.ToInt32(regMeal, 0));
                            //auth.regMoney = Convert.ToBoolean(BitConverter.ToInt32(regMoney, 0));
                            //auth.regVisitor = Convert.ToBoolean(BitConverter.ToInt32(regVisitor, 0));
                            //auth.regWork = Convert.ToBoolean(BitConverter.ToInt32(regWork, 0));
                            //auth.relBlacklist = Convert.ToBoolean(BitConverter.ToInt32(relBlacklist, 0));
                            //auth.setLocal = Convert.ToBoolean(BitConverter.ToInt32(setLocal, 0));
                            //auth.setMeal = Convert.ToBoolean(BitConverter.ToInt32(setMeal, 0));
                            //auth.setShutdown = Convert.ToBoolean(BitConverter.ToInt32(setShutdown, 0));
                            //auth.setWork = Convert.ToBoolean(BitConverter.ToInt32(setWork, 0));
                            auth.mgrScope = BitConverter.ToInt32(d_mgrScope, 0);

                            auth.Monitor_client = BitConverter.ToInt32(d_MntClient, 0) > 0 ? true : false;
                            auth.Monitor_terminal = BitConverter.ToInt32(d_MntTerminal, 0) > 0 ? true : false;
                            auth.Monitor_authLog = BitConverter.ToInt32(d_MntAuthLog, 0) > 0 ? true : false;
                            auth.Monitor_event = BitConverter.ToInt32(d_MntEvent, 0) > 0 ? true : false;

                            auth.TerminalMgr = BitConverter.ToInt32(d_TmnMgr, 0) > 0 ? true : false;
                            auth.Terminal_add = BitConverter.ToInt32(d_TmnAdd, 0) > 0 ? true : false;
                            auth.Terminal_mod = BitConverter.ToInt32(d_TmnMod, 0) > 0 ? true : false;
                            auth.Terminal_del = BitConverter.ToInt32(d_TmnDel, 0) > 0 ? true : false;
                            auth.Terminal_upgrade = BitConverter.ToInt32(d_TmnUpgrade, 0) > 0 ? true : false;
                            auth.Terminal_option = BitConverter.ToInt32(d_TmnOption, 0) > 0 ? true : false;
                            auth.Terminal_admin = BitConverter.ToInt32(d_TmnAdmin, 0) > 0 ? true : false;
                            auth.Terminal_sendfile = BitConverter.ToInt32(d_TmnSendFile, 0) > 0 ? true : false;

                            auth.EmployeeMgr = BitConverter.ToInt32(d_EmpMgr, 0) > 0 ? true : false;
                            auth.Emp_add = BitConverter.ToInt32(d_EmpAdd, 0) > 0 ? true : false;
                            auth.Emp_mod = BitConverter.ToInt32(d_EmpMod, 0) > 0 ? true : false;
                            auth.Emp_del = BitConverter.ToInt32(d_EmpDel, 0) > 0 ? true : false;
                            auth.Emp_send = BitConverter.ToInt32(d_EmpSendTerminal, 0) > 0 ? true : false;
                            auth.Emp_terminalMgm = BitConverter.ToInt32(d_EmpTerminalMng, 0) > 0 ? true : false;
                            auth.Emp_regAdmin = BitConverter.ToInt32(d_EmpRegAdmin, 0) > 0 ? true : false;

                            auth.VisitorMgr = BitConverter.ToInt32(d_VstMgr, 0) > 0 ? true : false;
                            auth.Visitor_add = BitConverter.ToInt32(d_VstAdd, 0) > 0 ? true : false;
                            auth.Visitor_mod = BitConverter.ToInt32(d_VstMod, 0) > 0 ? true : false;
                            auth.Visitor_del = BitConverter.ToInt32(d_VstDel, 0) > 0 ? true : false;

                            auth.BlacklistMgr = BitConverter.ToInt32(d_BlckMgr, 0) > 0 ? true : false;
                            auth.Blacklist_change = BitConverter.ToInt32(d_BlckChange, 0) > 0 ? true : false;
                            auth.Blacklist_release = BitConverter.ToInt32(d_BlckRelease, 0) > 0 ? true : false;
                            auth.Blacklist_del = BitConverter.ToInt32(d_BlckDel, 0) > 0 ? true : false;
                            auth.Blacklist_mod = BitConverter.ToInt32(d_BlckMod, 0) > 0 ? true : false;

                            auth.AccessMgr = BitConverter.ToInt32(d_AccMgr, 0) > 0 ? true : false;
                            auth.Access_set = BitConverter.ToInt32(d_AccSet, 0) > 0 ? true : false;

                            auth.MapMgr = BitConverter.ToInt32(d_MapMgr, 0) > 0 ? true : false;
                            auth.Map_set = BitConverter.ToInt32(d_MapSet, 0) > 0 ? true : false;

                            // Mgr Delete
                            auth.TNAMgr = BitConverter.ToInt32(d_TnaMgr, 0) > 0 ? true : false;
                            auth.Tna_set = BitConverter.ToInt32(d_TnaSet, 0) > 0 ? true : false;
                            auth.Tna_special = BitConverter.ToInt32(d_TnaSpecial, 0) > 0 ? true : false;
                            auth.Tna_work = BitConverter.ToInt32(d_TnaWork, 0) > 0 ? true : false;
                            auth.Tna_outWorkState = BitConverter.ToInt32(d_TnaOutState, 0) > 0 ? true : false;
                            auth.Tna_outExceptRecord = BitConverter.ToInt32(d_TnaOutExcRecord, 0) > 0 ? true : false;
                            auth.Tna_summary = BitConverter.ToInt32(d_TnaSummary, 0) > 0 ? true : false;
                            auth.Tna_sendResult = BitConverter.ToInt32(d_TnaSendResult, 0) > 0 ? true : false;
                            auth.Tna_delData = BitConverter.ToInt32(d_TnaDelData, 0) > 0 ? true : false;

                            auth.MealMgr = BitConverter.ToInt32(d_MealMgr, 0) > 0 ? true : false;
                            auth.Meal_outRecord = BitConverter.ToInt32(d_MealOutRecord, 0) > 0 ? true : false;
                            auth.Meal_delData = BitConverter.ToInt32(d_MealDelData, 0) > 0 ? true : false;
                            auth.Meal_outDept = BitConverter.ToInt32(d_MealOutDept, 0) > 0 ? true : false;
                            auth.Meal_outPerson = BitConverter.ToInt32(d_MealOutPerson, 0) > 0 ? true : false;
                            auth.Meal_set = BitConverter.ToInt32(d_MealSet, 0) > 0 ? true : false;

                            auth.Log_outRecord = BitConverter.ToInt32(d_LogOutRecord, 0) > 0 ? true : false;
                            auth.Log_delRecord = BitConverter.ToInt32(d_LogDelRecord, 0) > 0 ? true : false;
                            auth.DataBackup = BitConverter.ToInt32(d_DataBackup, 0) > 0 ? true : false;

                            auth.Set_local = BitConverter.ToInt32(d_SetLocal, 0) > 0 ? true : false;
                            auth.Set_server = BitConverter.ToInt32(d_SetServer, 0) > 0 ? true : false;
                            auth.Set_pwd = BitConverter.ToInt32(d_SetPwd, 0) > 0 ? true : false;
                            auth.Set_mail = BitConverter.ToInt32(d_SetMail, 0) > 0 ? true : false;
                            auth.Set_work = BitConverter.ToInt32(d_SetWork, 0) > 0 ? true : false;
                            auth.Set_etc = BitConverter.ToInt32(d_SetEtc, 0) > 0 ? true : false;

                            auth.RegInfo = BitConverter.ToInt32(d_SetRegInfo, 0) > 0 ? true : false;
                            cn.ExInfo = auth;
                            cns.Add(cn);
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
                //AuthorityItem
            }
            else
            {
                try
                {
                    query += " order by C_Code";
                    byte retVal = SocketManager.UDBClient.dbFetchRead(table, 2, query,
                            "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            CodeName cn = new CodeName();
                            cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                            cns.Add(cn);
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }

            return cns;
        }
        #endregion

        public CodeNames CreateRestrictAccessGroupList()
        {
            // 기존 Access Group List 삭제 후 재 생성함	
            CodeNames codeNames = new CodeNames();

            bool bResult = true;
            byte retVal;
            string strQ;
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            try
            {
                // 마스타의 경우 전체 출입그룹 리스트 || Admin Restrict 미적용시 ==> 전체 Access Group 리스트 사용
                if (SystemConfig.LogonInfo.uid == 0 || SystemConfig.ServerConfig.Gerneral.adminRestrict == 0)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("cAccessGroup", 2, "order by C_Code",
                                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            string name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                            CodeName cn = new CodeName();
                            cn.Code = code;
                            cn.Name = name;
                            codeNames.Add(cn);
                        }
                    }
                }
                else // Admin Restrict 적용시 ==> 허가된 Access Group만 리스트 생성
                {
                    // 기본 항목(**** : 미지정) 무조건 추가
                    CodeName cn = new CodeName();
                    cn.Code = Global.NONE_DEFINED;
                    cn.Name = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
                    codeNames.Add(cn);

                    // 사용가능한 Acccess Group 리스트 생성함
                    strQ = string.Format("where iAdminRestrict.C_AccessGroup = cAccessGroup.C_Code and iAdminRestrict.l_uid = {0} order by iAdminRestrict.C_AccessGroup", SystemConfig.LogonInfo.uid);
                    retVal = SocketManager.UDBClient.dbFetchRead("iAdminRestrict, cAccessGroup", 2, strQ,
                                    "iAdminRestrict.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                    "cAccessGroup.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            string name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                            cn = new CodeName();
                            cn.Code = code;
                            cn.Name = name;
                            codeNames.Add(cn);
                        }
                    }
                }

                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:iAdminRestrict] Fail to get Code Name List.!!!");
                    bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return codeNames;
        }


        public CodeNames GetAntiPassbackList()
        {
            CodeNames codeNames = new CodeNames();

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_zoneOut = new byte[4 + 1]; byte[] l_zoneOut = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.cPassback, 4, "order by C_Code",
                        "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                        "L_ZoneOut", UDBClient.DefColType.COL_LONG, d_zoneOut, 4, l_zoneOut,
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        CodeName cn = new CodeName();
                        cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        cn.ExInfo = BitConverter.ToInt32(d_zoneOut, 0);
                        //anti.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                        codeNames.Add(cn);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return codeNames;
        }

        #region Work Shift Info
        public CodeNames GetWorkShiftList()
        {
            CodeNames codeNames = new CodeNames();

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] InOutMode = new byte[4];	// 출퇴근 모드(0:구분없음, 1:구분함)
            byte[] RangeTime1 = new byte[4];	// 근태처리 시작시각
            byte[] RangeTime2 = new byte[4]; // 근태처리 종료시각
            byte[] IgnoreAbsent = new byte[4];	// 결근시 무시함(휴일시 적용)
            byte[] MultiRange = new byte[4];	// 다중 출퇴근 처리 구간 사용유무(0:미사용, 1:사용)
            byte[] LateTime = new byte[4];
            byte[] LackTime = new byte[4];
            byte[] AutoInTime = new byte[4];
            byte[] AutoOutTime = new byte[4];
            byte[] Range1tm1 = new byte[4], Range1tm2 = new byte[4];
            byte[] Range2tm1 = new byte[4], Range2tm2 = new byte[4];
            byte[] Range3tm1 = new byte[4], Range3tm2 = new byte[4];
            byte[] Range4tm1 = new byte[4], Range4tm2 = new byte[4];
            byte[] ExceptExit = new byte[4];
            byte[] ExceptRtnMode = new byte[4];
            byte[] ExceptOut = new byte[4];
            byte[] ExceptInMode = new byte[4];
            byte[] Except1tm1 = new byte[4], Except1tm2 = new byte[4];
            byte[] Except2tm1 = new byte[4], Except2tm2 = new byte[4];
            byte[] Except3tm1 = new byte[4], Except3tm2 = new byte[4];
            byte[] Except4tm1 = new byte[4], Except4tm2 = new byte[4];
            byte[] Except5tm1 = new byte[4], Except5tm2 = new byte[4];

            byte[] SF1_Work = new byte[4];
            byte[] SF1_Type = new byte[4];
            byte[] SF1_Time1 = new byte[4];
            byte[] SF1_Time2 = new byte[4];
            byte[] SF1_Range = new byte[4];
            byte[] SF1_AutoOut = new byte[4];
            byte[] SF1_Unit = new byte[4];
            byte[] SF1_Min = new byte[4];
            byte[] SF1_Max = new byte[4];
            byte[] SF1_Rate = new byte[4];
            byte[] SF2_Work = new byte[4];
            byte[] SF2_Type = new byte[4];
            byte[] SF2_Time1 = new byte[4];
            byte[] SF2_Time2 = new byte[4];
            byte[] SF2_Range = new byte[4];
            byte[] SF2_AutoOut = new byte[4];
            byte[] SF2_Unit = new byte[4];
            byte[] SF2_Min = new byte[4];
            byte[] SF2_Max = new byte[4];
            byte[] SF2_Rate = new byte[4];
            byte[] SF3_Work = new byte[4];
            byte[] SF3_Type = new byte[4];
            byte[] SF3_Time1 = new byte[4];
            byte[] SF3_Time2 = new byte[4];
            byte[] SF3_Range = new byte[4];
            byte[] SF3_AutoOut = new byte[4];
            byte[] SF3_Unit = new byte[4];
            byte[] SF3_Min = new byte[4];
            byte[] SF3_Max = new byte[4];
            byte[] SF3_Rate = new byte[4];
            byte[] SF4_Work = new byte[4];
            byte[] SF4_Type = new byte[4];
            byte[] SF4_Time1 = new byte[4];
            byte[] SF4_Time2 = new byte[4];
            byte[] SF4_Range = new byte[4];
            byte[] SF4_AutoOut = new byte[4];
            byte[] SF4_Unit = new byte[4];
            byte[] SF4_Min = new byte[4];
            byte[] SF4_Max = new byte[4];
            byte[] SF4_Rate = new byte[4];
            byte[] SF5_Work = new byte[4];
            byte[] SF5_Type = new byte[4];
            byte[] SF5_Time1 = new byte[4];
            byte[] SF5_Time2 = new byte[4];
            byte[] SF5_Range = new byte[4];
            byte[] SF5_AutoOut = new byte[4];
            byte[] SF5_Unit = new byte[4];
            byte[] SF5_Min = new byte[4];
            byte[] SF5_Max = new byte[4];
            byte[] SF5_Rate = new byte[4];

            byte[] len = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.wWorkShift, 83, "order by C_Code",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "L_InOutMode", UDBClient.DefColType.COL_LONG, InOutMode, 4, len,
                "L_RangeTime1", UDBClient.DefColType.COL_LONG, RangeTime1, 4, len,
                "L_RangeTime2", UDBClient.DefColType.COL_LONG, RangeTime2, 4, len,
                "L_IgnoreAbsent", UDBClient.DefColType.COL_LONG, IgnoreAbsent, 4, len,
                "L_MultiRange", UDBClient.DefColType.COL_LONG, MultiRange, 4, len,
                "L_LateTime", UDBClient.DefColType.COL_LONG, LateTime, 4, len,
                "L_LackTime", UDBClient.DefColType.COL_LONG, LackTime, 4, len,
                "L_AutoInTime", UDBClient.DefColType.COL_LONG, AutoInTime, 4, len,
                "L_AutoOutTime", UDBClient.DefColType.COL_LONG, AutoOutTime, 4, len,
                "L_Range1TM1", UDBClient.DefColType.COL_LONG, Range1tm1, 4, len,
                "L_Range1TM2", UDBClient.DefColType.COL_LONG, Range1tm2, 4, len,
                "L_Range2TM1", UDBClient.DefColType.COL_LONG, Range2tm1, 4, len,
                "L_Range2TM2", UDBClient.DefColType.COL_LONG, Range2tm2, 4, len,
                "L_Range3TM1", UDBClient.DefColType.COL_LONG, Range3tm1, 4, len,
                "L_Range3TM2", UDBClient.DefColType.COL_LONG, Range3tm2, 4, len,
                "L_Range4TM1", UDBClient.DefColType.COL_LONG, Range4tm1, 4, len,
                "L_Range4TM2", UDBClient.DefColType.COL_LONG, Range4tm2, 4, len,
                "L_ExceptExit", UDBClient.DefColType.COL_LONG, ExceptExit, 4, len,
                "L_ExceptRtnMode", UDBClient.DefColType.COL_LONG, ExceptRtnMode, 4, len,
                "L_ExceptOut", UDBClient.DefColType.COL_LONG, ExceptOut, 4, len,
                "L_ExceptInMode", UDBClient.DefColType.COL_LONG, ExceptInMode, 4, len,
                "L_Except1TM1", UDBClient.DefColType.COL_LONG, Except1tm1, 4, len,
                "L_Except1TM2", UDBClient.DefColType.COL_LONG, Except1tm2, 4, len,
                "L_Except2TM1", UDBClient.DefColType.COL_LONG, Except2tm1, 4, len,
                "L_Except2TM2", UDBClient.DefColType.COL_LONG, Except2tm2, 4, len,
                "L_Except3TM1", UDBClient.DefColType.COL_LONG, Except3tm1, 4, len,
                "L_Except3TM2", UDBClient.DefColType.COL_LONG, Except3tm2, 4, len,
                "L_Except4TM1", UDBClient.DefColType.COL_LONG, Except4tm1, 4, len,
                "L_Except4TM2", UDBClient.DefColType.COL_LONG, Except4tm2, 4, len,
                "L_Except5TM1", UDBClient.DefColType.COL_LONG, Except5tm1, 4, len,
                "L_Except5TM2", UDBClient.DefColType.COL_LONG, Except5tm2, 4, len,
                "L_SF1Work", UDBClient.DefColType.COL_LONG, SF1_Work, 4, len,
                "L_SF1Type", UDBClient.DefColType.COL_LONG, SF1_Type, 4, len,
                "L_SF1Time1", UDBClient.DefColType.COL_LONG, SF1_Time1, 4, len,
                "L_SF1Time2", UDBClient.DefColType.COL_LONG, SF1_Time2, 4, len,
                "L_SF1Range", UDBClient.DefColType.COL_LONG, SF1_Range, 4, len,
                "L_SF1AutoOut", UDBClient.DefColType.COL_LONG, SF1_AutoOut, 4, len,
                "L_SF1Unit", UDBClient.DefColType.COL_LONG, SF1_Unit, 4, len,
                "L_SF1Min", UDBClient.DefColType.COL_LONG, SF1_Min, 4, len,
                "L_SF1Max", UDBClient.DefColType.COL_LONG, SF1_Max, 4, len,
                "L_SF1Rate", UDBClient.DefColType.COL_LONG, SF1_Rate, 4, len,
                "L_SF2Work", UDBClient.DefColType.COL_LONG, SF2_Work, 4, len,
                "L_SF2Type", UDBClient.DefColType.COL_LONG, SF2_Type, 4, len,
                "L_SF2Time1", UDBClient.DefColType.COL_LONG, SF2_Time1, 4, len,
                "L_SF2Time2", UDBClient.DefColType.COL_LONG, SF2_Time2, 4, len,
                "L_SF2Range", UDBClient.DefColType.COL_LONG, SF2_Range, 4, len,
                "L_SF2AutoOut", UDBClient.DefColType.COL_LONG, SF2_AutoOut, 4, len,
                "L_SF2Unit", UDBClient.DefColType.COL_LONG, SF2_Unit, 4, len,
                "L_SF2Min", UDBClient.DefColType.COL_LONG, SF2_Min, 4, len,
                "L_SF2Max", UDBClient.DefColType.COL_LONG, SF2_Max, 4, len,
                "L_SF2Rate", UDBClient.DefColType.COL_LONG, SF2_Rate, 4, len,
                "L_SF3Work", UDBClient.DefColType.COL_LONG, SF3_Work, 4, len,
                "L_SF3Type", UDBClient.DefColType.COL_LONG, SF3_Type, 4, len,
                "L_SF3Time1", UDBClient.DefColType.COL_LONG, SF3_Time1, 4, len,
                "L_SF3Time2", UDBClient.DefColType.COL_LONG, SF3_Time2, 4, len,
                "L_SF3Range", UDBClient.DefColType.COL_LONG, SF3_Range, 4, len,
                "L_SF3AutoOut", UDBClient.DefColType.COL_LONG, SF3_AutoOut, 4, len,
                "L_SF3Unit", UDBClient.DefColType.COL_LONG, SF3_Unit, 4, len,
                "L_SF3Min", UDBClient.DefColType.COL_LONG, SF3_Min, 4, len,
                "L_SF3Max", UDBClient.DefColType.COL_LONG, SF3_Max, 4, len,
                "L_SF3Rate", UDBClient.DefColType.COL_LONG, SF3_Rate, 4, len,
                "L_SF4Work", UDBClient.DefColType.COL_LONG, SF4_Work, 4, len,
                "L_SF4Type", UDBClient.DefColType.COL_LONG, SF4_Type, 4, len,
                "L_SF4Time1", UDBClient.DefColType.COL_LONG, SF4_Time1, 4, len,
                "L_SF4Time2", UDBClient.DefColType.COL_LONG, SF4_Time2, 4, len,
                "L_SF4Range", UDBClient.DefColType.COL_LONG, SF4_Range, 4, len,
                "L_SF4AutoOut", UDBClient.DefColType.COL_LONG, SF4_AutoOut, 4, len,
                "L_SF4Unit", UDBClient.DefColType.COL_LONG, SF4_Unit, 4, len,
                "L_SF4Min", UDBClient.DefColType.COL_LONG, SF4_Min, 4, len,
                "L_SF4Max", UDBClient.DefColType.COL_LONG, SF4_Max, 4, len,
                "L_SF4Rate", UDBClient.DefColType.COL_LONG, SF4_Rate, 4, len,
                "L_SF5Work", UDBClient.DefColType.COL_LONG, SF5_Work, 4, len,
                "L_SF5Type", UDBClient.DefColType.COL_LONG, SF5_Type, 4, len,
                "L_SF5Time1", UDBClient.DefColType.COL_LONG, SF5_Time1, 4, len,
                "L_SF5Time2", UDBClient.DefColType.COL_LONG, SF5_Time2, 4, len,
                "L_SF5Range", UDBClient.DefColType.COL_LONG, SF5_Range, 4, len,
                "L_SF5AutoOut", UDBClient.DefColType.COL_LONG, SF5_AutoOut, 4, len,
                "L_SF5Unit", UDBClient.DefColType.COL_LONG, SF5_Unit, 4, len,
                "L_SF5Min", UDBClient.DefColType.COL_LONG, SF5_Min, 4, len,
                "L_SF5Max", UDBClient.DefColType.COL_LONG, SF5_Max, 4, len,
                "L_SF5Rate", UDBClient.DefColType.COL_LONG, SF5_Rate, 4, len
                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        CodeName cn = new CodeName();
                        cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                        ShiftData sd = new ShiftData();
                        sd.InOutMode = BitConverter.ToInt32(InOutMode, 0);	// 출퇴근 모드(0:구분없음, 1:구분함)
                        sd.RangeTime1 = BitConverter.ToInt32(RangeTime1, 0);	// 근태처리 시작시각
                        sd.RangeTime2 = BitConverter.ToInt32(RangeTime2, 0); // 근태처리 종료시각
                        sd.IgnoreAbsent = BitConverter.ToInt32(IgnoreAbsent, 0);	// 결근시 무시함(휴일시 적용)
                        sd.MultiRange = BitConverter.ToInt32(MultiRange, 0);	// 다중 출퇴근 처리 구간 사용유무(0:미사용, 1:사용)
                        sd.LateTime = BitConverter.ToInt32(LateTime, 0);
                        sd.LackTime = BitConverter.ToInt32(LackTime, 0);
                        sd.AutoInTime = BitConverter.ToInt32(AutoInTime, 0);
                        sd.AutoOutTime = BitConverter.ToInt32(AutoOutTime, 0);
                        sd.Range1TM1 = BitConverter.ToInt32(Range1tm1, 0); sd.Range1TM2 = BitConverter.ToInt32(Range1tm2, 0);
                        sd.Range2TM1 = BitConverter.ToInt32(Range2tm1, 0); sd.Range2TM2 = BitConverter.ToInt32(Range2tm2, 0);
                        sd.Range3TM1 = BitConverter.ToInt32(Range3tm1, 0); sd.Range3TM2 = BitConverter.ToInt32(Range3tm2, 0);
                        sd.Range4TM1 = BitConverter.ToInt32(Range4tm1, 0); sd.Range4TM2 = BitConverter.ToInt32(Range4tm2, 0);
                        sd.ExceptExit = BitConverter.ToInt32(ExceptExit, 0);
                        sd.ExceptRtnMode = BitConverter.ToInt32(ExceptRtnMode, 0);
                        sd.ExceptOut = BitConverter.ToInt32(ExceptOut, 0);
                        sd.ExceptInMode = BitConverter.ToInt32(ExceptInMode, 0);
                        sd.Except1TM1 = BitConverter.ToInt32(Except1tm1, 0); sd.Except1TM2 = BitConverter.ToInt32(Except1tm2, 0);
                        sd.Except2TM1 = BitConverter.ToInt32(Except2tm1, 0); sd.Except2TM2 = BitConverter.ToInt32(Except2tm2, 0);
                        sd.Except3TM1 = BitConverter.ToInt32(Except3tm1, 0); sd.Except3TM2 = BitConverter.ToInt32(Except3tm2, 0);
                        sd.Except4TM1 = BitConverter.ToInt32(Except4tm1, 0); sd.Except4TM2 = BitConverter.ToInt32(Except4tm2, 0);
                        sd.Except5TM1 = BitConverter.ToInt32(Except5tm1, 0); sd.Except5TM2 = BitConverter.ToInt32(Except5tm2, 0);

                        sd.SF1 = new ShiftDetail();
                        sd.SF1.Work = BitConverter.ToInt32(SF1_Work, 0);
                        sd.SF1.Type = BitConverter.ToInt32(SF1_Type, 0);
                        sd.SF1.Time1 = BitConverter.ToInt32(SF1_Time1, 0);
                        sd.SF1.Time2 = BitConverter.ToInt32(SF1_Time2, 0);
                        sd.SF1.Range = BitConverter.ToInt32(SF1_Range, 0);
                        sd.SF1.AutoOut = BitConverter.ToInt32(SF1_AutoOut, 0);
                        sd.SF1.Unit = BitConverter.ToInt32(SF1_Unit, 0);
                        sd.SF1.Min = BitConverter.ToInt32(SF1_Min, 0);
                        sd.SF1.Max = BitConverter.ToInt32(SF1_Max, 0);
                        sd.SF1.Rate = BitConverter.ToInt32(SF1_Rate, 0);

                        sd.SF2 = new ShiftDetail();
                        sd.SF2.Work = BitConverter.ToInt32(SF2_Work, 0);
                        sd.SF2.Type = BitConverter.ToInt32(SF2_Type, 0);
                        sd.SF2.Time1 = BitConverter.ToInt32(SF2_Time1, 0);
                        sd.SF2.Time2 = BitConverter.ToInt32(SF2_Time2, 0);
                        sd.SF2.Range = BitConverter.ToInt32(SF2_Range, 0);
                        sd.SF2.AutoOut = BitConverter.ToInt32(SF2_AutoOut, 0);
                        sd.SF2.Unit = BitConverter.ToInt32(SF2_Unit, 0);
                        sd.SF2.Min = BitConverter.ToInt32(SF2_Min, 0);
                        sd.SF2.Max = BitConverter.ToInt32(SF2_Max, 0);
                        sd.SF2.Rate = BitConverter.ToInt32(SF2_Rate, 0);

                        sd.SF3 = new ShiftDetail();
                        sd.SF3.Work = BitConverter.ToInt32(SF3_Work, 0);
                        sd.SF3.Type = BitConverter.ToInt32(SF3_Type, 0);
                        sd.SF3.Time1 = BitConverter.ToInt32(SF3_Time1, 0);
                        sd.SF3.Time2 = BitConverter.ToInt32(SF3_Time2, 0);
                        sd.SF3.Range = BitConverter.ToInt32(SF3_Range, 0);
                        sd.SF3.AutoOut = BitConverter.ToInt32(SF3_AutoOut, 0);
                        sd.SF3.Unit = BitConverter.ToInt32(SF3_Unit, 0);
                        sd.SF3.Min = BitConverter.ToInt32(SF3_Min, 0);
                        sd.SF3.Max = BitConverter.ToInt32(SF3_Max, 0);
                        sd.SF3.Rate = BitConverter.ToInt32(SF3_Rate, 0);

                        sd.SF4 = new ShiftDetail();
                        sd.SF4.Work = BitConverter.ToInt32(SF4_Work, 0);
                        sd.SF4.Type = BitConverter.ToInt32(SF4_Type, 0);
                        sd.SF4.Time1 = BitConverter.ToInt32(SF4_Time1, 0);
                        sd.SF4.Time2 = BitConverter.ToInt32(SF4_Time2, 0);
                        sd.SF4.Range = BitConverter.ToInt32(SF4_Range, 0);
                        sd.SF4.AutoOut = BitConverter.ToInt32(SF4_AutoOut, 0);
                        sd.SF4.Unit = BitConverter.ToInt32(SF4_Unit, 0);
                        sd.SF4.Min = BitConverter.ToInt32(SF4_Min, 0);
                        sd.SF4.Max = BitConverter.ToInt32(SF4_Max, 0);
                        sd.SF4.Rate = BitConverter.ToInt32(SF4_Rate, 0);

                        sd.SF5 = new ShiftDetail();
                        sd.SF5.Work = BitConverter.ToInt32(SF5_Work, 0);
                        sd.SF5.Type = BitConverter.ToInt32(SF5_Type, 0);
                        sd.SF5.Time1 = BitConverter.ToInt32(SF5_Time1, 0);
                        sd.SF5.Time2 = BitConverter.ToInt32(SF5_Time2, 0);
                        sd.SF5.Range = BitConverter.ToInt32(SF5_Range, 0);
                        sd.SF5.AutoOut = BitConverter.ToInt32(SF5_AutoOut, 0);
                        sd.SF5.Unit = BitConverter.ToInt32(SF5_Unit, 0);
                        sd.SF5.Min = BitConverter.ToInt32(SF5_Min, 0);
                        sd.SF5.Max = BitConverter.ToInt32(SF5_Max, 0);
                        sd.SF5.Rate = BitConverter.ToInt32(SF5_Rate, 0);

                        cn.ExInfo = sd;
                        codeNames.Add(cn);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:wWorkShift] Fail to get Work Shift List.!!!");
                    //bResult = false;
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            return codeNames;
        }

        public CodeName GetWorkShift(string code)
        {
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] InOutMode = new byte[4];	// 출퇴근 모드(0:구분없음, 1:구분함)
            byte[] RangeTime1 = new byte[4];	// 근태처리 시작시각
            byte[] RangeTime2 = new byte[4]; // 근태처리 종료시각
            byte[] IgnoreAbsent = new byte[4];	// 결근시 무시함(휴일시 적용)
            byte[] MultiRange = new byte[4];	// 다중 출퇴근 처리 구간 사용유무(0:미사용, 1:사용)
            byte[] LateTime = new byte[4];
            byte[] LackTime = new byte[4];
            byte[] AutoInTime = new byte[4];
            byte[] AutoOutTime = new byte[4];
            byte[] Range1tm1 = new byte[4], Range1tm2 = new byte[4];
            byte[] Range2tm1 = new byte[4], Range2tm2 = new byte[4];
            byte[] Range3tm1 = new byte[4], Range3tm2 = new byte[4];
            byte[] Range4tm1 = new byte[4], Range4tm2 = new byte[4];
            byte[] ExceptExit = new byte[4];
            byte[] ExceptRtnMode = new byte[4];
            byte[] ExceptOut = new byte[4];
            byte[] ExceptInMode = new byte[4];
            byte[] Except1tm1 = new byte[4], Except1tm2 = new byte[4];
            byte[] Except2tm1 = new byte[4], Except2tm2 = new byte[4];
            byte[] Except3tm1 = new byte[4], Except3tm2 = new byte[4];
            byte[] Except4tm1 = new byte[4], Except4tm2 = new byte[4];
            byte[] Except5tm1 = new byte[4], Except5tm2 = new byte[4];

            byte[] SF1_Work = new byte[4];
            byte[] SF1_Type = new byte[4];
            byte[] SF1_Time1 = new byte[4];
            byte[] SF1_Time2 = new byte[4];
            byte[] SF1_Range = new byte[4];
            byte[] SF1_AutoOut = new byte[4];
            byte[] SF1_Unit = new byte[4];
            byte[] SF1_Min = new byte[4];
            byte[] SF1_Max = new byte[4];
            byte[] SF1_Rate = new byte[4];
            byte[] SF2_Work = new byte[4];
            byte[] SF2_Type = new byte[4];
            byte[] SF2_Time1 = new byte[4];
            byte[] SF2_Time2 = new byte[4];
            byte[] SF2_Range = new byte[4];
            byte[] SF2_AutoOut = new byte[4];
            byte[] SF2_Unit = new byte[4];
            byte[] SF2_Min = new byte[4];
            byte[] SF2_Max = new byte[4];
            byte[] SF2_Rate = new byte[4];
            byte[] SF3_Work = new byte[4];
            byte[] SF3_Type = new byte[4];
            byte[] SF3_Time1 = new byte[4];
            byte[] SF3_Time2 = new byte[4];
            byte[] SF3_Range = new byte[4];
            byte[] SF3_AutoOut = new byte[4];
            byte[] SF3_Unit = new byte[4];
            byte[] SF3_Min = new byte[4];
            byte[] SF3_Max = new byte[4];
            byte[] SF3_Rate = new byte[4];
            byte[] SF4_Work = new byte[4];
            byte[] SF4_Type = new byte[4];
            byte[] SF4_Time1 = new byte[4];
            byte[] SF4_Time2 = new byte[4];
            byte[] SF4_Range = new byte[4];
            byte[] SF4_AutoOut = new byte[4];
            byte[] SF4_Unit = new byte[4];
            byte[] SF4_Min = new byte[4];
            byte[] SF4_Max = new byte[4];
            byte[] SF4_Rate = new byte[4];
            byte[] SF5_Work = new byte[4];
            byte[] SF5_Type = new byte[4];
            byte[] SF5_Time1 = new byte[4];
            byte[] SF5_Time2 = new byte[4];
            byte[] SF5_Range = new byte[4];
            byte[] SF5_AutoOut = new byte[4];
            byte[] SF5_Unit = new byte[4];
            byte[] SF5_Min = new byte[4];
            byte[] SF5_Max = new byte[4];
            byte[] SF5_Rate = new byte[4];

            byte[] len = new byte[4];
            string strQuery = string.Format("Where C_Code = '{0}' order by C_Code", code);

            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.wWorkShift, 83, strQuery,
               "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "L_InOutMode", UDBClient.DefColType.COL_LONG, InOutMode, 4, len,
                "L_RangeTime1", UDBClient.DefColType.COL_LONG, RangeTime1, 4, len,
                "L_RangeTime2", UDBClient.DefColType.COL_LONG, RangeTime2, 4, len,
                "L_IgnoreAbsent", UDBClient.DefColType.COL_LONG, IgnoreAbsent, 4, len,
                "L_MultiRange", UDBClient.DefColType.COL_LONG, MultiRange, 4, len,
                "L_LateTime", UDBClient.DefColType.COL_LONG, LateTime, 4, len,
                "L_LackTime", UDBClient.DefColType.COL_LONG, LackTime, 4, len,
                "L_AutoInTime", UDBClient.DefColType.COL_LONG, AutoInTime, 4, len,
                "L_AutoOutTime", UDBClient.DefColType.COL_LONG, AutoOutTime, 4, len,
                "L_Range1TM1", UDBClient.DefColType.COL_LONG, Range1tm1, 4, len,
                "L_Range1TM2", UDBClient.DefColType.COL_LONG, Range1tm2, 4, len,
                "L_Range2TM1", UDBClient.DefColType.COL_LONG, Range2tm1, 4, len,
                "L_Range2TM2", UDBClient.DefColType.COL_LONG, Range2tm2, 4, len,
                "L_Range3TM1", UDBClient.DefColType.COL_LONG, Range3tm1, 4, len,
                "L_Range3TM2", UDBClient.DefColType.COL_LONG, Range3tm2, 4, len,
                "L_Range4TM1", UDBClient.DefColType.COL_LONG, Range4tm1, 4, len,
                "L_Range4TM2", UDBClient.DefColType.COL_LONG, Range4tm2, 4, len,
                "L_ExceptExit", UDBClient.DefColType.COL_LONG, ExceptExit, 4, len,
                "L_ExceptRtnMode", UDBClient.DefColType.COL_LONG, ExceptRtnMode, 4, len,
                "L_ExceptOut", UDBClient.DefColType.COL_LONG, ExceptOut, 4, len,
                "L_ExceptInMode", UDBClient.DefColType.COL_LONG, ExceptInMode, 4, len,
                "L_Except1TM1", UDBClient.DefColType.COL_LONG, Except1tm1, 4, len,
                "L_Except1TM2", UDBClient.DefColType.COL_LONG, Except1tm2, 4, len,
                "L_Except2TM1", UDBClient.DefColType.COL_LONG, Except2tm1, 4, len,
                "L_Except2TM2", UDBClient.DefColType.COL_LONG, Except2tm2, 4, len,
                "L_Except3TM1", UDBClient.DefColType.COL_LONG, Except3tm1, 4, len,
                "L_Except3TM2", UDBClient.DefColType.COL_LONG, Except3tm2, 4, len,
                "L_Except4TM1", UDBClient.DefColType.COL_LONG, Except4tm1, 4, len,
                "L_Except4TM2", UDBClient.DefColType.COL_LONG, Except4tm2, 4, len,
                "L_Except5TM1", UDBClient.DefColType.COL_LONG, Except5tm1, 4, len,
                "L_Except5TM2", UDBClient.DefColType.COL_LONG, Except5tm2, 4, len,
                "L_SF1Work", UDBClient.DefColType.COL_LONG, SF1_Work, 4, len,
                "L_SF1Type", UDBClient.DefColType.COL_LONG, SF1_Type, 4, len,
                "L_SF1Time1", UDBClient.DefColType.COL_LONG, SF1_Time1, 4, len,
                "L_SF1Time2", UDBClient.DefColType.COL_LONG, SF1_Time2, 4, len,
                "L_SF1Range", UDBClient.DefColType.COL_LONG, SF1_Range, 4, len,
                "L_SF1AutoOut", UDBClient.DefColType.COL_LONG, SF1_AutoOut, 4, len,
                "L_SF1Unit", UDBClient.DefColType.COL_LONG, SF1_Unit, 4, len,
                "L_SF1Min", UDBClient.DefColType.COL_LONG, SF1_Min, 4, len,
                "L_SF1Max", UDBClient.DefColType.COL_LONG, SF1_Max, 4, len,
                "L_SF1Rate", UDBClient.DefColType.COL_LONG, SF1_Rate, 4, len,
                "L_SF2Work", UDBClient.DefColType.COL_LONG, SF2_Work, 4, len,
                "L_SF2Type", UDBClient.DefColType.COL_LONG, SF2_Type, 4, len,
                "L_SF2Time1", UDBClient.DefColType.COL_LONG, SF2_Time1, 4, len,
                "L_SF2Time2", UDBClient.DefColType.COL_LONG, SF2_Time2, 4, len,
                "L_SF2Range", UDBClient.DefColType.COL_LONG, SF2_Range, 4, len,
                "L_SF2AutoOut", UDBClient.DefColType.COL_LONG, SF2_AutoOut, 4, len,
                "L_SF2Unit", UDBClient.DefColType.COL_LONG, SF2_Unit, 4, len,
                "L_SF2Min", UDBClient.DefColType.COL_LONG, SF2_Min, 4, len,
                "L_SF2Max", UDBClient.DefColType.COL_LONG, SF2_Max, 4, len,
                "L_SF2Rate", UDBClient.DefColType.COL_LONG, SF2_Rate, 4, len,
                "L_SF3Work", UDBClient.DefColType.COL_LONG, SF3_Work, 4, len,
                "L_SF3Type", UDBClient.DefColType.COL_LONG, SF3_Type, 4, len,
                "L_SF3Time1", UDBClient.DefColType.COL_LONG, SF3_Time1, 4, len,
                "L_SF3Time2", UDBClient.DefColType.COL_LONG, SF3_Time2, 4, len,
                "L_SF3Range", UDBClient.DefColType.COL_LONG, SF3_Range, 4, len,
                "L_SF3AutoOut", UDBClient.DefColType.COL_LONG, SF3_AutoOut, 4, len,
                "L_SF3Unit", UDBClient.DefColType.COL_LONG, SF3_Unit, 4, len,
                "L_SF3Min", UDBClient.DefColType.COL_LONG, SF3_Min, 4, len,
                "L_SF3Max", UDBClient.DefColType.COL_LONG, SF3_Max, 4, len,
                "L_SF3Rate", UDBClient.DefColType.COL_LONG, SF3_Rate, 4, len,
                "L_SF4Work", UDBClient.DefColType.COL_LONG, SF4_Work, 4, len,
                "L_SF4Type", UDBClient.DefColType.COL_LONG, SF4_Type, 4, len,
                "L_SF4Time1", UDBClient.DefColType.COL_LONG, SF4_Time1, 4, len,
                "L_SF4Time2", UDBClient.DefColType.COL_LONG, SF4_Time2, 4, len,
                "L_SF4Range", UDBClient.DefColType.COL_LONG, SF4_Range, 4, len,
                "L_SF4AutoOut", UDBClient.DefColType.COL_LONG, SF4_AutoOut, 4, len,
                "L_SF4Unit", UDBClient.DefColType.COL_LONG, SF4_Unit, 4, len,
                "L_SF4Min", UDBClient.DefColType.COL_LONG, SF4_Min, 4, len,
                "L_SF4Max", UDBClient.DefColType.COL_LONG, SF4_Max, 4, len,
                "L_SF4Rate", UDBClient.DefColType.COL_LONG, SF4_Rate, 4, len,
                "L_SF5Work", UDBClient.DefColType.COL_LONG, SF5_Work, 4, len,
                "L_SF5Type", UDBClient.DefColType.COL_LONG, SF5_Type, 4, len,
                "L_SF5Time1", UDBClient.DefColType.COL_LONG, SF5_Time1, 4, len,
                "L_SF5Time2", UDBClient.DefColType.COL_LONG, SF5_Time2, 4, len,
                "L_SF5Range", UDBClient.DefColType.COL_LONG, SF5_Range, 4, len,
                "L_SF5AutoOut", UDBClient.DefColType.COL_LONG, SF5_AutoOut, 4, len,
                "L_SF5Unit", UDBClient.DefColType.COL_LONG, SF5_Unit, 4, len,
                "L_SF5Min", UDBClient.DefColType.COL_LONG, SF5_Min, 4, len,
                "L_SF5Max", UDBClient.DefColType.COL_LONG, SF5_Max, 4, len,
                "L_SF5Rate", UDBClient.DefColType.COL_LONG, SF5_Rate, 4, len
           );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                ShiftData sd = new ShiftData();
                sd.InOutMode = BitConverter.ToInt32(InOutMode, 0);	// 출퇴근 모드(0:구분없음, 1:구분함)
                sd.RangeTime1 = BitConverter.ToInt32(RangeTime1, 0);	// 근태처리 시작시각
                sd.RangeTime2 = BitConverter.ToInt32(RangeTime2, 0); // 근태처리 종료시각
                sd.IgnoreAbsent = BitConverter.ToInt32(IgnoreAbsent, 0);	// 결근시 무시함(휴일시 적용)
                sd.MultiRange = BitConverter.ToInt32(MultiRange, 0);	// 다중 출퇴근 처리 구간 사용유무(0:미사용, 1:사용)
                sd.LateTime = BitConverter.ToInt32(LateTime, 0);
                sd.LackTime = BitConverter.ToInt32(LackTime, 0);
                sd.AutoInTime = BitConverter.ToInt32(AutoInTime, 0);
                sd.AutoOutTime = BitConverter.ToInt32(AutoOutTime, 0);
                sd.Range1TM1 = BitConverter.ToInt32(Range1tm1, 0); sd.Range1TM2 = BitConverter.ToInt32(Range1tm2, 0);
                sd.Range2TM1 = BitConverter.ToInt32(Range2tm1, 0); sd.Range2TM2 = BitConverter.ToInt32(Range2tm2, 0);
                sd.Range3TM1 = BitConverter.ToInt32(Range3tm1, 0); sd.Range3TM2 = BitConverter.ToInt32(Range3tm2, 0);
                sd.Range4TM1 = BitConverter.ToInt32(Range4tm1, 0); sd.Range4TM2 = BitConverter.ToInt32(Range4tm2, 0);
                sd.ExceptExit = BitConverter.ToInt32(ExceptExit, 0);
                sd.ExceptRtnMode = BitConverter.ToInt32(ExceptRtnMode, 0);
                sd.ExceptOut = BitConverter.ToInt32(ExceptOut, 0);
                sd.ExceptInMode = BitConverter.ToInt32(ExceptInMode, 0);
                sd.Except1TM1 = BitConverter.ToInt32(Except1tm1, 0); sd.Except1TM2 = BitConverter.ToInt32(Except1tm2, 0);
                sd.Except2TM1 = BitConverter.ToInt32(Except2tm1, 0); sd.Except2TM2 = BitConverter.ToInt32(Except2tm2, 0);
                sd.Except3TM1 = BitConverter.ToInt32(Except3tm1, 0); sd.Except3TM2 = BitConverter.ToInt32(Except3tm2, 0);
                sd.Except4TM1 = BitConverter.ToInt32(Except4tm1, 0); sd.Except4TM2 = BitConverter.ToInt32(Except4tm2, 0);
                sd.Except5TM1 = BitConverter.ToInt32(Except5tm1, 0); sd.Except5TM2 = BitConverter.ToInt32(Except5tm2, 0);

                sd.SF1 = new ShiftDetail();
                sd.SF1.Work = BitConverter.ToInt32(SF1_Work, 0);
                sd.SF1.Type = BitConverter.ToInt32(SF1_Type, 0);
                sd.SF1.Time1 = BitConverter.ToInt32(SF1_Time1, 0);
                sd.SF1.Time2 = BitConverter.ToInt32(SF1_Time2, 0);
                sd.SF1.Range = BitConverter.ToInt32(SF1_Range, 0);
                sd.SF1.AutoOut = BitConverter.ToInt32(SF1_AutoOut, 0);
                sd.SF1.Unit = BitConverter.ToInt32(SF1_Unit, 0);
                sd.SF1.Min = BitConverter.ToInt32(SF1_Min, 0);
                sd.SF1.Max = BitConverter.ToInt32(SF1_Max, 0);
                sd.SF1.Rate = BitConverter.ToInt32(SF1_Rate, 0);

                sd.SF2 = new ShiftDetail();
                sd.SF2.Work = BitConverter.ToInt32(SF2_Work, 0);
                sd.SF2.Type = BitConverter.ToInt32(SF2_Type, 0);
                sd.SF2.Time1 = BitConverter.ToInt32(SF2_Time1, 0);
                sd.SF2.Time2 = BitConverter.ToInt32(SF2_Time2, 0);
                sd.SF2.Range = BitConverter.ToInt32(SF2_Range, 0);
                sd.SF2.AutoOut = BitConverter.ToInt32(SF2_AutoOut, 0);
                sd.SF2.Unit = BitConverter.ToInt32(SF2_Unit, 0);
                sd.SF2.Min = BitConverter.ToInt32(SF2_Min, 0);
                sd.SF2.Max = BitConverter.ToInt32(SF2_Max, 0);
                sd.SF2.Rate = BitConverter.ToInt32(SF2_Rate, 0);

                sd.SF3 = new ShiftDetail();
                sd.SF3.Work = BitConverter.ToInt32(SF3_Work, 0);
                sd.SF3.Type = BitConverter.ToInt32(SF3_Type, 0);
                sd.SF3.Time1 = BitConverter.ToInt32(SF3_Time1, 0);
                sd.SF3.Time2 = BitConverter.ToInt32(SF3_Time2, 0);
                sd.SF3.Range = BitConverter.ToInt32(SF3_Range, 0);
                sd.SF3.AutoOut = BitConverter.ToInt32(SF3_AutoOut, 0);
                sd.SF3.Unit = BitConverter.ToInt32(SF3_Unit, 0);
                sd.SF3.Min = BitConverter.ToInt32(SF3_Min, 0);
                sd.SF3.Max = BitConverter.ToInt32(SF3_Max, 0);
                sd.SF3.Rate = BitConverter.ToInt32(SF3_Rate, 0);

                sd.SF4 = new ShiftDetail();
                sd.SF4.Work = BitConverter.ToInt32(SF4_Work, 0);
                sd.SF4.Type = BitConverter.ToInt32(SF4_Type, 0);
                sd.SF4.Time1 = BitConverter.ToInt32(SF4_Time1, 0);
                sd.SF4.Time2 = BitConverter.ToInt32(SF4_Time2, 0);
                sd.SF4.Range = BitConverter.ToInt32(SF4_Range, 0);
                sd.SF4.AutoOut = BitConverter.ToInt32(SF4_AutoOut, 0);
                sd.SF4.Unit = BitConverter.ToInt32(SF4_Unit, 0);
                sd.SF4.Min = BitConverter.ToInt32(SF4_Min, 0);
                sd.SF4.Max = BitConverter.ToInt32(SF4_Max, 0);
                sd.SF4.Rate = BitConverter.ToInt32(SF4_Rate, 0);

                sd.SF5 = new ShiftDetail();
                sd.SF5.Work = BitConverter.ToInt32(SF5_Work, 0);
                sd.SF5.Type = BitConverter.ToInt32(SF5_Type, 0);
                sd.SF5.Time1 = BitConverter.ToInt32(SF5_Time1, 0);
                sd.SF5.Time2 = BitConverter.ToInt32(SF5_Time2, 0);
                sd.SF5.Range = BitConverter.ToInt32(SF5_Range, 0);
                sd.SF5.AutoOut = BitConverter.ToInt32(SF5_AutoOut, 0);
                sd.SF5.Unit = BitConverter.ToInt32(SF5_Unit, 0);
                sd.SF5.Min = BitConverter.ToInt32(SF5_Min, 0);
                sd.SF5.Max = BitConverter.ToInt32(SF5_Max, 0);
                sd.SF5.Rate = BitConverter.ToInt32(SF5_Rate, 0);

                cn.ExInfo = sd;
                return cn;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:wWorkShift] Fail to get Work Shift List.!!!");
                return null;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Work Type List Info
        public CodeNames GetWorkTypeList()
        {
            CodeNames codeNames = new CodeNames();

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] BasicDay = new byte[9]; byte[] l_BasicDay = new byte[4];
            byte[] SpinCount = new byte[4];
            byte[] ShiftCode = new byte[61]; byte[] l_ShiftCode = new byte[4];
            byte[] HoliCode = new byte[5]; byte[] l_HoliCode = new byte[4];
            byte[] HoliShift = new byte[3]; byte[] l_HoliShift = new byte[4];
            byte[] WT1_Unit = new byte[4];
            byte[] WT1_AddTime = new byte[4];
            byte[] WT1_AddCondi = new byte[4];
            byte[] WT1_DelTime = new byte[4];
            byte[] WT1_DelCondi = new byte[4];
            byte[] WT1_Min = new byte[4];
            byte[] WT1_Max = new byte[4];
            byte[] WT1_Rate = new byte[4];
            byte[] ST1_AddTime = new byte[4];
            byte[] ST1_AddCondi = new byte[4];
            byte[] ST1_DelTime = new byte[4];
            byte[] ST1_DelCondi = new byte[4];
            byte[] ST1_Min = new byte[4];
            byte[] ST1_Max = new byte[4];
            byte[] ST1_Trans = new byte[4];
            byte[] WT2_Unit = new byte[4];
            byte[] WT2_AddTime = new byte[4];
            byte[] WT2_AddCondi = new byte[4];
            byte[] WT2_DelTime = new byte[4];
            byte[] WT2_DelCondi = new byte[4];
            byte[] WT2_Min = new byte[4];
            byte[] WT2_Max = new byte[4];
            byte[] WT2_Rate = new byte[4];
            byte[] ST2_AddTime = new byte[4];
            byte[] ST2_AddCondi = new byte[4];
            byte[] ST2_DelTime = new byte[4];
            byte[] ST2_DelCondi = new byte[4];
            byte[] ST2_Min = new byte[4];
            byte[] ST2_Max = new byte[4];
            byte[] ST2_Trans = new byte[4];
            byte[] WT3_Unit = new byte[4];
            byte[] WT3_AddTime = new byte[4];
            byte[] WT3_AddCondi = new byte[4];
            byte[] WT3_DelTime = new byte[4];
            byte[] WT3_DelCondi = new byte[4];
            byte[] WT3_Min = new byte[4];
            byte[] WT3_Max = new byte[4];
            byte[] WT3_Rate = new byte[4];
            byte[] ST3_AddTime = new byte[4];
            byte[] ST3_AddCondi = new byte[4];
            byte[] ST3_DelTime = new byte[4];
            byte[] ST3_DelCondi = new byte[4];
            byte[] ST3_Min = new byte[4];
            byte[] ST3_Max = new byte[4];
            byte[] ST3_Trans = new byte[4];
            byte[] WT4_Unit = new byte[4];
            byte[] WT4_AddTime = new byte[4];
            byte[] WT4_AddCondi = new byte[4];
            byte[] WT4_DelTime = new byte[4];
            byte[] WT4_DelCondi = new byte[4];
            byte[] WT4_Min = new byte[4];
            byte[] WT4_Max = new byte[4];
            byte[] WT4_Rate = new byte[4];
            byte[] ST4_AddTime = new byte[4];
            byte[] ST4_AddCondi = new byte[4];
            byte[] ST4_DelTime = new byte[4];
            byte[] ST4_DelCondi = new byte[4];
            byte[] ST4_Min = new byte[4];
            byte[] ST4_Max = new byte[4];
            byte[] ST4_Trans = new byte[4];
            byte[] WT5_Unit = new byte[4];
            byte[] WT5_AddTime = new byte[4];
            byte[] WT5_AddCondi = new byte[4];
            byte[] WT5_DelTime = new byte[4];
            byte[] WT5_DelCondi = new byte[4];
            byte[] WT5_Min = new byte[4];
            byte[] WT5_Max = new byte[4];
            byte[] WT5_Rate = new byte[4];
            byte[] ST5_AddTime = new byte[4];
            byte[] ST5_AddCondi = new byte[4];
            byte[] ST5_DelTime = new byte[4];
            byte[] ST5_DelCondi = new byte[4];
            byte[] ST5_Min = new byte[4];
            byte[] ST5_Max = new byte[4];
            byte[] ST5_Trans = new byte[4];
            byte[] WT6_Unit = new byte[4];
            byte[] WT6_AddTime = new byte[4];
            byte[] WT6_AddCondi = new byte[4];
            byte[] WT6_DelTime = new byte[4];
            byte[] WT6_DelCondi = new byte[4];
            byte[] WT6_Min = new byte[4];
            byte[] WT6_Max = new byte[4];
            byte[] WT6_Rate = new byte[4];
            byte[] ST6_AddTime = new byte[4];
            byte[] ST6_AddCondi = new byte[4];
            byte[] ST6_DelTime = new byte[4];
            byte[] ST6_DelCondi = new byte[4];
            byte[] ST6_Min = new byte[4];
            byte[] ST6_Max = new byte[4];
            byte[] ST6_Trans = new byte[4];

            byte[] len = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tWorkType, 97, "order by C_Code",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "C_BasicDay", UDBClient.DefColType.COL_CHAR, BasicDay, BasicDay.Length, l_BasicDay,
                "L_SpinCount", UDBClient.DefColType.COL_LONG, SpinCount, 4, len,
                "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, ShiftCode, ShiftCode.Length, l_ShiftCode,
                "C_HoliCode", UDBClient.DefColType.COL_CHAR, HoliCode, HoliCode.Length, l_HoliCode,
                "C_HoliShift", UDBClient.DefColType.COL_CHAR, HoliShift, HoliShift.Length, l_HoliShift,

                "L_WT1Unit", UDBClient.DefColType.COL_LONG, WT1_Unit, 4, len,
                "L_WT1AddTime", UDBClient.DefColType.COL_LONG, WT1_AddTime, 4, len,
                "L_WT1AddCondi", UDBClient.DefColType.COL_LONG, WT1_DelCondi, 4, len,
                "L_WT1DelTime", UDBClient.DefColType.COL_LONG, WT1_DelTime, 4, len,
                "L_WT1DelCondi", UDBClient.DefColType.COL_LONG, WT1_DelCondi, 4, len,
                "L_WT1Min", UDBClient.DefColType.COL_LONG, WT1_Min, 4, len,
                "L_WT1Max", UDBClient.DefColType.COL_LONG, WT1_Max, 4, len,
                "L_WT1Rate", UDBClient.DefColType.COL_LONG, WT1_Rate, 4, len,
                "L_ST1AddTime", UDBClient.DefColType.COL_LONG, ST1_AddTime, 4, len,
                "L_ST1AddCondi", UDBClient.DefColType.COL_LONG, ST1_AddCondi, 4, len,
                "L_ST1DelTime", UDBClient.DefColType.COL_LONG, WT1_DelTime, 4, len,
                "L_ST1DelCondi", UDBClient.DefColType.COL_LONG, ST1_DelCondi, 4, len,
                "L_ST1Min", UDBClient.DefColType.COL_LONG, ST1_Min, 4, len,
                "L_ST1Max", UDBClient.DefColType.COL_LONG, ST1_Max, 4, len,
                "L_ST1Trans", UDBClient.DefColType.COL_LONG, ST1_Trans, 4, len,
                              "L_WT2Unit", UDBClient.DefColType.COL_LONG, WT2_Unit, 4, len,
                "L_WT2AddTime", UDBClient.DefColType.COL_LONG, WT2_AddTime, 4, len,
                "L_WT2AddCondi", UDBClient.DefColType.COL_LONG, WT2_DelCondi, 4, len,
                "L_WT2DelTime", UDBClient.DefColType.COL_LONG, WT2_DelTime, 4, len,
                "L_WT2DelCondi", UDBClient.DefColType.COL_LONG, WT2_DelCondi, 4, len,
                "L_WT2Min", UDBClient.DefColType.COL_LONG, WT2_Min, 4, len,
                "L_WT2Max", UDBClient.DefColType.COL_LONG, WT2_Max, 4, len,
                "L_WT2Rate", UDBClient.DefColType.COL_LONG, WT2_Rate, 4, len,
                "L_ST2AddTime", UDBClient.DefColType.COL_LONG, ST2_AddTime, 4, len,
                "L_ST2AddCondi", UDBClient.DefColType.COL_LONG, ST2_AddCondi, 4, len,
                "L_ST2DelTime", UDBClient.DefColType.COL_LONG, WT2_DelTime, 4, len,
                "L_ST2DelCondi", UDBClient.DefColType.COL_LONG, ST2_DelCondi, 4, len,
                "L_ST2Min", UDBClient.DefColType.COL_LONG, ST2_Min, 4, len,
                "L_ST2Max", UDBClient.DefColType.COL_LONG, ST2_Max, 4, len,
                "L_ST2Trans", UDBClient.DefColType.COL_LONG, ST2_Trans, 4, len,
                                "L_WT3Unit", UDBClient.DefColType.COL_LONG, WT3_Unit, 4, len,
                "L_WT3AddTime", UDBClient.DefColType.COL_LONG, WT3_AddTime, 4, len,
                "L_WT3AddCondi", UDBClient.DefColType.COL_LONG, WT3_DelCondi, 4, len,
                "L_WT3DelTime", UDBClient.DefColType.COL_LONG, WT3_DelTime, 4, len,
                "L_WT3DelCondi", UDBClient.DefColType.COL_LONG, WT3_DelCondi, 4, len,
                "L_WT3Min", UDBClient.DefColType.COL_LONG, WT3_Min, 4, len,
                "L_WT3Max", UDBClient.DefColType.COL_LONG, WT3_Max, 4, len,
                "L_WT3Rate", UDBClient.DefColType.COL_LONG, WT3_Rate, 4, len,
                "L_ST3AddTime", UDBClient.DefColType.COL_LONG, ST3_AddTime, 4, len,
                "L_ST3AddCondi", UDBClient.DefColType.COL_LONG, ST3_AddCondi, 4, len,
                "L_ST3DelTime", UDBClient.DefColType.COL_LONG, WT3_DelTime, 4, len,
                "L_ST3DelCondi", UDBClient.DefColType.COL_LONG, ST3_DelCondi, 4, len,
                "L_ST3Min", UDBClient.DefColType.COL_LONG, ST3_Min, 4, len,
                "L_ST3Max", UDBClient.DefColType.COL_LONG, ST3_Max, 4, len,
                "L_ST3Trans", UDBClient.DefColType.COL_LONG, ST3_Trans, 4, len,
                                "L_WT4Unit", UDBClient.DefColType.COL_LONG, WT4_Unit, 4, len,
                "L_WT4AddTime", UDBClient.DefColType.COL_LONG, WT4_AddTime, 4, len,
                "L_WT4AddCondi", UDBClient.DefColType.COL_LONG, WT4_DelCondi, 4, len,
                "L_WT4DelTime", UDBClient.DefColType.COL_LONG, WT4_DelTime, 4, len,
                "L_WT4DelCondi", UDBClient.DefColType.COL_LONG, WT4_DelCondi, 4, len,
                "L_WT4Min", UDBClient.DefColType.COL_LONG, WT4_Min, 4, len,
                "L_WT4Max", UDBClient.DefColType.COL_LONG, WT4_Max, 4, len,
                "L_WT4Rate", UDBClient.DefColType.COL_LONG, WT4_Rate, 4, len,
                "L_ST4AddTime", UDBClient.DefColType.COL_LONG, ST4_AddTime, 4, len,
                "L_ST4AddCondi", UDBClient.DefColType.COL_LONG, ST4_AddCondi, 4, len,
                "L_ST4DelTime", UDBClient.DefColType.COL_LONG, WT4_DelTime, 4, len,
                "L_ST4DelCondi", UDBClient.DefColType.COL_LONG, ST4_DelCondi, 4, len,
                "L_ST4Min", UDBClient.DefColType.COL_LONG, ST4_Min, 4, len,
                "L_ST4Max", UDBClient.DefColType.COL_LONG, ST4_Max, 4, len,
                "L_ST4Trans", UDBClient.DefColType.COL_LONG, ST4_Trans, 4, len,
                                "L_WT5Unit", UDBClient.DefColType.COL_LONG, WT5_Unit, 4, len,
                "L_WT5AddTime", UDBClient.DefColType.COL_LONG, WT5_AddTime, 4, len,
                "L_WT5AddCondi", UDBClient.DefColType.COL_LONG, WT5_DelCondi, 4, len,
                "L_WT5DelTime", UDBClient.DefColType.COL_LONG, WT5_DelTime, 4, len,
                "L_WT5DelCondi", UDBClient.DefColType.COL_LONG, WT5_DelCondi, 4, len,
                "L_WT5Min", UDBClient.DefColType.COL_LONG, WT5_Min, 4, len,
                "L_WT5Max", UDBClient.DefColType.COL_LONG, WT5_Max, 4, len,
                "L_WT5Rate", UDBClient.DefColType.COL_LONG, WT5_Rate, 4, len,
                "L_ST5AddTime", UDBClient.DefColType.COL_LONG, ST5_AddTime, 4, len,
                "L_ST5AddCondi", UDBClient.DefColType.COL_LONG, ST5_AddCondi, 4, len,
                "L_ST5DelTime", UDBClient.DefColType.COL_LONG, WT5_DelTime, 4, len,
                "L_ST5DelCondi", UDBClient.DefColType.COL_LONG, ST5_DelCondi, 4, len,
                "L_ST5Min", UDBClient.DefColType.COL_LONG, ST5_Min, 4, len,
                "L_ST5Max", UDBClient.DefColType.COL_LONG, ST5_Max, 4, len,
                "L_ST5Trans", UDBClient.DefColType.COL_LONG, ST5_Trans, 4, len,
                                "L_WT6Unit", UDBClient.DefColType.COL_LONG, WT6_Unit, 4, len,
                "L_WT6AddTime", UDBClient.DefColType.COL_LONG, WT6_AddTime, 4, len,
                "L_WT6AddCondi", UDBClient.DefColType.COL_LONG, WT6_DelCondi, 4, len,
                "L_WT6DelTime", UDBClient.DefColType.COL_LONG, WT6_DelTime, 4, len,
                "L_WT6DelCondi", UDBClient.DefColType.COL_LONG, WT6_DelCondi, 4, len,
                "L_WT6Min", UDBClient.DefColType.COL_LONG, WT6_Min, 4, len,
                "L_WT6Max", UDBClient.DefColType.COL_LONG, WT6_Max, 4, len,
                "L_WT6Rate", UDBClient.DefColType.COL_LONG, WT6_Rate, 4, len,
                "L_ST6AddTime", UDBClient.DefColType.COL_LONG, ST6_AddTime, 4, len,
                "L_ST6AddCondi", UDBClient.DefColType.COL_LONG, ST6_AddCondi, 4, len,
                "L_ST6DelTime", UDBClient.DefColType.COL_LONG, ST6_DelTime, 4, len,
                "L_ST6DelCondi", UDBClient.DefColType.COL_LONG, ST6_DelCondi, 4, len,
                "L_ST6Min", UDBClient.DefColType.COL_LONG, ST6_Min, 4, len,
                "L_ST6Max", UDBClient.DefColType.COL_LONG, ST6_Max, 4, len,
                "L_ST6Trans", UDBClient.DefColType.COL_LONG, ST6_Trans, 4, len

                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        CodeName cn = new CodeName();
                        cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                        WorkData wd = new WorkData();
                        wd.BasicDay = Common.GetString(BasicDay, 0, BitConverter.ToInt32(l_BasicDay, 0));
                        wd.SpinCount = BitConverter.ToInt32(SpinCount, 0);
                        wd.ShiftCode = Common.GetString(ShiftCode, 0, BitConverter.ToInt32(l_ShiftCode, 0));
                        wd.HoliCode = Common.GetString(HoliCode, 0, BitConverter.ToInt32(l_HoliCode, 0));
                        wd.HoliShift = Common.GetString(HoliShift, 0, BitConverter.ToInt32(l_HoliShift, 0));

                        wd.WT1 = new WorkTimeDetail();
                        wd.WT1.Unit = BitConverter.ToInt32(WT1_Unit, 0);
                        wd.WT1.AddTime = BitConverter.ToInt32(WT1_AddTime, 0);
                        wd.WT1.AddCondi = BitConverter.ToInt32(WT1_AddCondi, 0);
                        wd.WT1.DelTime = BitConverter.ToInt32(WT1_DelTime, 0);
                        wd.WT1.DelCondi = BitConverter.ToInt32(WT1_DelCondi, 0);
                        wd.WT1.Min = BitConverter.ToInt32(WT1_Min, 0);
                        wd.WT1.Max = BitConverter.ToInt32(WT1_Max, 0);
                        wd.WT1.Rate = BitConverter.ToInt32(WT1_Rate, 0);
                        wd.ST1 = new SumTimeDetail();
                        wd.ST1.AddTime = BitConverter.ToInt32(ST1_AddTime, 0);
                        wd.ST1.AddCondi = BitConverter.ToInt32(ST1_AddCondi, 0);
                        wd.ST1.DelTime = BitConverter.ToInt32(ST1_DelTime, 0);
                        wd.ST1.DelCondi = BitConverter.ToInt32(ST1_DelCondi, 0);
                        wd.ST1.Min = BitConverter.ToInt32(ST1_Min, 0);
                        wd.ST1.Max = BitConverter.ToInt32(ST1_Max, 0);
                        wd.ST1.Trans = BitConverter.ToInt32(ST1_Trans, 0);

                        wd.WT2 = new WorkTimeDetail();
                        wd.WT2.Unit = BitConverter.ToInt32(WT2_Unit, 0);
                        wd.WT2.AddTime = BitConverter.ToInt32(WT2_AddTime, 0);
                        wd.WT2.AddCondi = BitConverter.ToInt32(WT2_AddCondi, 0);
                        wd.WT2.DelTime = BitConverter.ToInt32(WT2_DelTime, 0);
                        wd.WT2.DelCondi = BitConverter.ToInt32(WT2_DelCondi, 0);
                        wd.WT2.Min = BitConverter.ToInt32(WT2_Min, 0);
                        wd.WT2.Max = BitConverter.ToInt32(WT2_Max, 0);
                        wd.WT2.Rate = BitConverter.ToInt32(WT2_Rate, 0);
                        wd.ST2 = new SumTimeDetail();
                        wd.ST2.AddTime = BitConverter.ToInt32(ST2_AddTime, 0);
                        wd.ST2.AddCondi = BitConverter.ToInt32(ST2_AddCondi, 0);
                        wd.ST2.DelTime = BitConverter.ToInt32(ST2_DelTime, 0);
                        wd.ST2.DelCondi = BitConverter.ToInt32(ST2_DelCondi, 0);
                        wd.ST2.Min = BitConverter.ToInt32(ST2_Min, 0);
                        wd.ST2.Max = BitConverter.ToInt32(ST2_Max, 0);
                        wd.ST2.Trans = BitConverter.ToInt32(ST2_Trans, 0);

                        wd.WT3 = new WorkTimeDetail();
                        wd.WT3.Unit = BitConverter.ToInt32(WT3_Unit, 0);
                        wd.WT3.AddTime = BitConverter.ToInt32(WT3_AddTime, 0);
                        wd.WT3.AddCondi = BitConverter.ToInt32(WT3_AddCondi, 0);
                        wd.WT3.DelTime = BitConverter.ToInt32(WT3_DelTime, 0);
                        wd.WT3.DelCondi = BitConverter.ToInt32(WT3_DelCondi, 0);
                        wd.WT3.Min = BitConverter.ToInt32(WT3_Min, 0);
                        wd.WT3.Max = BitConverter.ToInt32(WT3_Max, 0);
                        wd.WT3.Rate = BitConverter.ToInt32(WT3_Rate, 0);
                        wd.ST3 = new SumTimeDetail();
                        wd.ST3.AddTime = BitConverter.ToInt32(ST3_AddTime, 0);
                        wd.ST3.AddCondi = BitConverter.ToInt32(ST3_AddCondi, 0);
                        wd.ST3.DelTime = BitConverter.ToInt32(ST3_DelTime, 0);
                        wd.ST3.DelCondi = BitConverter.ToInt32(ST3_DelCondi, 0);
                        wd.ST3.Min = BitConverter.ToInt32(ST3_Min, 0);
                        wd.ST3.Max = BitConverter.ToInt32(ST3_Max, 0);
                        wd.ST3.Trans = BitConverter.ToInt32(ST3_Trans, 0);

                        wd.WT4 = new WorkTimeDetail();
                        wd.WT4.Unit = BitConverter.ToInt32(WT4_Unit, 0);
                        wd.WT4.AddTime = BitConverter.ToInt32(WT4_AddTime, 0);
                        wd.WT4.AddCondi = BitConverter.ToInt32(WT4_AddCondi, 0);
                        wd.WT4.DelTime = BitConverter.ToInt32(WT4_DelTime, 0);
                        wd.WT4.DelCondi = BitConverter.ToInt32(WT4_DelCondi, 0);
                        wd.WT4.Min = BitConverter.ToInt32(WT4_Min, 0);
                        wd.WT4.Max = BitConverter.ToInt32(WT4_Max, 0);
                        wd.WT4.Rate = BitConverter.ToInt32(WT4_Rate, 0);
                        wd.ST4 = new SumTimeDetail();
                        wd.ST4.AddTime = BitConverter.ToInt32(ST4_AddTime, 0);
                        wd.ST4.AddCondi = BitConverter.ToInt32(ST4_AddCondi, 0);
                        wd.ST4.DelTime = BitConverter.ToInt32(ST4_DelTime, 0);
                        wd.ST4.DelCondi = BitConverter.ToInt32(ST4_DelCondi, 0);
                        wd.ST4.Min = BitConverter.ToInt32(ST4_Min, 0);
                        wd.ST4.Max = BitConverter.ToInt32(ST4_Max, 0);
                        wd.ST4.Trans = BitConverter.ToInt32(ST4_Trans, 0);

                        wd.WT5 = new WorkTimeDetail();
                        wd.WT5.Unit = BitConverter.ToInt32(WT5_Unit, 0);
                        wd.WT5.AddTime = BitConverter.ToInt32(WT5_AddTime, 0);
                        wd.WT5.AddCondi = BitConverter.ToInt32(WT5_AddCondi, 0);
                        wd.WT5.DelTime = BitConverter.ToInt32(WT5_DelTime, 0);
                        wd.WT5.DelCondi = BitConverter.ToInt32(WT5_DelCondi, 0);
                        wd.WT5.Min = BitConverter.ToInt32(WT5_Min, 0);
                        wd.WT5.Max = BitConverter.ToInt32(WT5_Max, 0);
                        wd.WT5.Rate = BitConverter.ToInt32(WT5_Rate, 0);
                        wd.ST5 = new SumTimeDetail();
                        wd.ST5.AddTime = BitConverter.ToInt32(ST5_AddTime, 0);
                        wd.ST5.AddCondi = BitConverter.ToInt32(ST5_AddCondi, 0);
                        wd.ST5.DelTime = BitConverter.ToInt32(ST5_DelTime, 0);
                        wd.ST5.DelCondi = BitConverter.ToInt32(ST5_DelCondi, 0);
                        wd.ST5.Min = BitConverter.ToInt32(ST5_Min, 0);
                        wd.ST5.Max = BitConverter.ToInt32(ST5_Max, 0);
                        wd.ST5.Trans = BitConverter.ToInt32(ST5_Trans, 0);

                        wd.WT6 = new WorkTimeDetail();
                        wd.WT6.Unit = BitConverter.ToInt32(WT6_Unit, 0);
                        wd.WT6.AddTime = BitConverter.ToInt32(WT6_AddTime, 0);
                        wd.WT6.AddCondi = BitConverter.ToInt32(WT6_AddCondi, 0);
                        wd.WT6.DelTime = BitConverter.ToInt32(WT6_DelTime, 0);
                        wd.WT6.DelCondi = BitConverter.ToInt32(WT6_DelCondi, 0);
                        wd.WT6.Min = BitConverter.ToInt32(WT6_Min, 0);
                        wd.WT6.Max = BitConverter.ToInt32(WT6_Max, 0);
                        wd.WT6.Rate = BitConverter.ToInt32(WT6_Rate, 0);
                        wd.ST6 = new SumTimeDetail();
                        wd.ST6.AddTime = BitConverter.ToInt32(ST6_AddTime, 0);
                        wd.ST6.AddCondi = BitConverter.ToInt32(ST6_AddCondi, 0);
                        wd.ST6.DelTime = BitConverter.ToInt32(ST6_DelTime, 0);
                        wd.ST6.DelCondi = BitConverter.ToInt32(ST6_DelCondi, 0);
                        wd.ST6.Min = BitConverter.ToInt32(ST6_Min, 0);
                        wd.ST6.Max = BitConverter.ToInt32(ST6_Max, 0);
                        wd.ST6.Trans = BitConverter.ToInt32(ST6_Trans, 0);

                        cn.ExInfo = wd;
                        codeNames.Add(cn);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:wWorkType] Fail to get Work Type List.!!!");
                    //bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return codeNames;
        }

        public CodeName GetWorkType(string code)
        {
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] BasicDay = new byte[9]; byte[] l_BasicDay = new byte[4];
            byte[] SpinCount = new byte[4];
            byte[] ShiftCode = new byte[61]; byte[] l_ShiftCode = new byte[4];
            byte[] HoliCode = new byte[5]; byte[] l_HoliCode = new byte[4];
            byte[] HoliShift = new byte[3]; byte[] l_HoliShift = new byte[4];
            byte[] WT1_Unit = new byte[4];
            byte[] WT1_AddTime = new byte[4];
            byte[] WT1_AddCondi = new byte[4];
            byte[] WT1_DelTime = new byte[4];
            byte[] WT1_DelCondi = new byte[4];
            byte[] WT1_Min = new byte[4];
            byte[] WT1_Max = new byte[4];
            byte[] WT1_Rate = new byte[4];
            byte[] ST1_AddTime = new byte[4];
            byte[] ST1_AddCondi = new byte[4];
            byte[] ST1_DelTime = new byte[4];
            byte[] ST1_DelCondi = new byte[4];
            byte[] ST1_Min = new byte[4];
            byte[] ST1_Max = new byte[4];
            byte[] ST1_Trans = new byte[4];
            byte[] WT2_Unit = new byte[4];
            byte[] WT2_AddTime = new byte[4];
            byte[] WT2_AddCondi = new byte[4];
            byte[] WT2_DelTime = new byte[4];
            byte[] WT2_DelCondi = new byte[4];
            byte[] WT2_Min = new byte[4];
            byte[] WT2_Max = new byte[4];
            byte[] WT2_Rate = new byte[4];
            byte[] ST2_AddTime = new byte[4];
            byte[] ST2_AddCondi = new byte[4];
            byte[] ST2_DelTime = new byte[4];
            byte[] ST2_DelCondi = new byte[4];
            byte[] ST2_Min = new byte[4];
            byte[] ST2_Max = new byte[4];
            byte[] ST2_Trans = new byte[4];
            byte[] WT3_Unit = new byte[4];
            byte[] WT3_AddTime = new byte[4];
            byte[] WT3_AddCondi = new byte[4];
            byte[] WT3_DelTime = new byte[4];
            byte[] WT3_DelCondi = new byte[4];
            byte[] WT3_Min = new byte[4];
            byte[] WT3_Max = new byte[4];
            byte[] WT3_Rate = new byte[4];
            byte[] ST3_AddTime = new byte[4];
            byte[] ST3_AddCondi = new byte[4];
            byte[] ST3_DelTime = new byte[4];
            byte[] ST3_DelCondi = new byte[4];
            byte[] ST3_Min = new byte[4];
            byte[] ST3_Max = new byte[4];
            byte[] ST3_Trans = new byte[4];
            byte[] WT4_Unit = new byte[4];
            byte[] WT4_AddTime = new byte[4];
            byte[] WT4_AddCondi = new byte[4];
            byte[] WT4_DelTime = new byte[4];
            byte[] WT4_DelCondi = new byte[4];
            byte[] WT4_Min = new byte[4];
            byte[] WT4_Max = new byte[4];
            byte[] WT4_Rate = new byte[4];
            byte[] ST4_AddTime = new byte[4];
            byte[] ST4_AddCondi = new byte[4];
            byte[] ST4_DelTime = new byte[4];
            byte[] ST4_DelCondi = new byte[4];
            byte[] ST4_Min = new byte[4];
            byte[] ST4_Max = new byte[4];
            byte[] ST4_Trans = new byte[4];
            byte[] WT5_Unit = new byte[4];
            byte[] WT5_AddTime = new byte[4];
            byte[] WT5_AddCondi = new byte[4];
            byte[] WT5_DelTime = new byte[4];
            byte[] WT5_DelCondi = new byte[4];
            byte[] WT5_Min = new byte[4];
            byte[] WT5_Max = new byte[4];
            byte[] WT5_Rate = new byte[4];
            byte[] ST5_AddTime = new byte[4];
            byte[] ST5_AddCondi = new byte[4];
            byte[] ST5_DelTime = new byte[4];
            byte[] ST5_DelCondi = new byte[4];
            byte[] ST5_Min = new byte[4];
            byte[] ST5_Max = new byte[4];
            byte[] ST5_Trans = new byte[4];
            byte[] WT6_Unit = new byte[4];
            byte[] WT6_AddTime = new byte[4];
            byte[] WT6_AddCondi = new byte[4];
            byte[] WT6_DelTime = new byte[4];
            byte[] WT6_DelCondi = new byte[4];
            byte[] WT6_Min = new byte[4];
            byte[] WT6_Max = new byte[4];
            byte[] WT6_Rate = new byte[4];
            byte[] ST6_AddTime = new byte[4];
            byte[] ST6_AddCondi = new byte[4];
            byte[] ST6_DelTime = new byte[4];
            byte[] ST6_DelCondi = new byte[4];
            byte[] ST6_Min = new byte[4];
            byte[] ST6_Max = new byte[4];
            byte[] ST6_Trans = new byte[4];

            byte[] len = new byte[4];
            string strQuery = string.Format("Where c_code= '{0}' order by C_Code", code);

            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tWorkType, 97, strQuery,
               "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "C_BasicDay", UDBClient.DefColType.COL_CHAR, BasicDay, BasicDay.Length, l_BasicDay,
                "L_SpinCount", UDBClient.DefColType.COL_LONG, SpinCount, 4, len,
                "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, ShiftCode, ShiftCode.Length, l_ShiftCode,
                "C_HoliCode", UDBClient.DefColType.COL_CHAR, HoliCode, HoliCode.Length, l_HoliCode,
                "C_HoliShift", UDBClient.DefColType.COL_CHAR, HoliShift, HoliShift.Length, l_HoliShift,

                "L_WT1Unit", UDBClient.DefColType.COL_LONG, WT1_Unit, 4, len,
                "L_WT1AddTime", UDBClient.DefColType.COL_LONG, WT1_AddTime, 4, len,
                "L_WT1AddCondi", UDBClient.DefColType.COL_LONG, WT1_DelCondi, 4, len,
                "L_WT1DelTime", UDBClient.DefColType.COL_LONG, WT1_DelTime, 4, len,
                "L_WT1DelCondi", UDBClient.DefColType.COL_LONG, WT1_DelCondi, 4, len,
                "L_WT1Min", UDBClient.DefColType.COL_LONG, WT1_Min, 4, len,
                "L_WT1Max", UDBClient.DefColType.COL_LONG, WT1_Max, 4, len,
                "L_WT1Rate", UDBClient.DefColType.COL_LONG, WT1_Rate, 4, len,
                "L_ST1AddTime", UDBClient.DefColType.COL_LONG, ST1_AddTime, 4, len,
                "L_ST1AddCondi", UDBClient.DefColType.COL_LONG, ST1_AddCondi, 4, len,
                "L_ST1DelTime", UDBClient.DefColType.COL_LONG, ST1_DelTime, 4, len,
                "L_ST1DelCondi", UDBClient.DefColType.COL_LONG, ST1_DelCondi, 4, len,
                "L_ST1Min", UDBClient.DefColType.COL_LONG, ST1_Min, 4, len,
                "L_ST1Max", UDBClient.DefColType.COL_LONG, ST1_Max, 4, len,
                "L_ST1Trans", UDBClient.DefColType.COL_LONG, ST1_Trans, 4, len,
                "L_WT2Unit", UDBClient.DefColType.COL_LONG, WT2_Unit, 4, len,
                "L_WT2AddTime", UDBClient.DefColType.COL_LONG, WT2_AddTime, 4, len,
                "L_WT2AddCondi", UDBClient.DefColType.COL_LONG, WT2_DelCondi, 4, len,
                "L_WT2DelTime", UDBClient.DefColType.COL_LONG, WT2_DelTime, 4, len,
                "L_WT2DelCondi", UDBClient.DefColType.COL_LONG, WT2_DelCondi, 4, len,
                "L_WT2Min", UDBClient.DefColType.COL_LONG, WT2_Min, 4, len,
                "L_WT2Max", UDBClient.DefColType.COL_LONG, WT2_Max, 4, len,
                "L_WT2Rate", UDBClient.DefColType.COL_LONG, WT2_Rate, 4, len,
                "L_ST2AddTime", UDBClient.DefColType.COL_LONG, ST2_AddTime, 4, len,
                "L_ST2AddCondi", UDBClient.DefColType.COL_LONG, ST2_AddCondi, 4, len,
                "L_ST2DelTime", UDBClient.DefColType.COL_LONG, ST2_DelTime, 4, len,         //Modify - RQA Unis_0628
                "L_ST2DelCondi", UDBClient.DefColType.COL_LONG, ST2_DelCondi, 4, len,
                "L_ST2Min", UDBClient.DefColType.COL_LONG, ST2_Min, 4, len,
                "L_ST2Max", UDBClient.DefColType.COL_LONG, ST2_Max, 4, len,
                "L_ST2Trans", UDBClient.DefColType.COL_LONG, ST2_Trans, 4, len,
                "L_WT3Unit", UDBClient.DefColType.COL_LONG, WT3_Unit, 4, len,
                "L_WT3AddTime", UDBClient.DefColType.COL_LONG, WT3_AddTime, 4, len,
                "L_WT3AddCondi", UDBClient.DefColType.COL_LONG, WT3_DelCondi, 4, len,
                "L_WT3DelTime", UDBClient.DefColType.COL_LONG, WT3_DelTime, 4, len,
                "L_WT3DelCondi", UDBClient.DefColType.COL_LONG, WT3_DelCondi, 4, len,
                "L_WT3Min", UDBClient.DefColType.COL_LONG, WT3_Min, 4, len,
                "L_WT3Max", UDBClient.DefColType.COL_LONG, WT3_Max, 4, len,
                "L_WT3Rate", UDBClient.DefColType.COL_LONG, WT3_Rate, 4, len,
                "L_ST3AddTime", UDBClient.DefColType.COL_LONG, ST3_AddTime, 4, len,
                "L_ST3AddCondi", UDBClient.DefColType.COL_LONG, ST3_AddCondi, 4, len,
                "L_ST3DelTime", UDBClient.DefColType.COL_LONG, ST3_DelTime, 4, len,         //Modify - RQA Unis_0628
                "L_ST3DelCondi", UDBClient.DefColType.COL_LONG, ST3_DelCondi, 4, len,
                "L_ST3Min", UDBClient.DefColType.COL_LONG, ST3_Min, 4, len,
                "L_ST3Max", UDBClient.DefColType.COL_LONG, ST3_Max, 4, len,
                "L_ST3Trans", UDBClient.DefColType.COL_LONG, ST3_Trans, 4, len,
                "L_WT4Unit", UDBClient.DefColType.COL_LONG, WT4_Unit, 4, len,
                "L_WT4AddTime", UDBClient.DefColType.COL_LONG, WT4_AddTime, 4, len,
                "L_WT4AddCondi", UDBClient.DefColType.COL_LONG, WT4_DelCondi, 4, len,
                "L_WT4DelTime", UDBClient.DefColType.COL_LONG, WT4_DelTime, 4, len,
                "L_WT4DelCondi", UDBClient.DefColType.COL_LONG, WT4_DelCondi, 4, len,
                "L_WT4Min", UDBClient.DefColType.COL_LONG, WT4_Min, 4, len,
                "L_WT4Max", UDBClient.DefColType.COL_LONG, WT4_Max, 4, len,
                "L_WT4Rate", UDBClient.DefColType.COL_LONG, WT4_Rate, 4, len,
                "L_ST4AddTime", UDBClient.DefColType.COL_LONG, ST4_AddTime, 4, len,
                "L_ST4AddCondi", UDBClient.DefColType.COL_LONG, ST4_AddCondi, 4, len,
                "L_ST4DelTime", UDBClient.DefColType.COL_LONG, ST4_DelTime, 4, len,         //Modify - RQA Unis_0628
                "L_ST4DelCondi", UDBClient.DefColType.COL_LONG, ST4_DelCondi, 4, len,
                "L_ST4Min", UDBClient.DefColType.COL_LONG, ST4_Min, 4, len,
                "L_ST4Max", UDBClient.DefColType.COL_LONG, ST4_Max, 4, len,
                "L_ST4Trans", UDBClient.DefColType.COL_LONG, ST4_Trans, 4, len,
                "L_WT5Unit", UDBClient.DefColType.COL_LONG, WT5_Unit, 4, len,
                "L_WT5AddTime", UDBClient.DefColType.COL_LONG, WT5_AddTime, 4, len,
                "L_WT5AddCondi", UDBClient.DefColType.COL_LONG, WT5_DelCondi, 4, len,
                "L_WT5DelTime", UDBClient.DefColType.COL_LONG, WT5_DelTime, 4, len,
                "L_WT5DelCondi", UDBClient.DefColType.COL_LONG, WT5_DelCondi, 4, len,
                "L_WT5Min", UDBClient.DefColType.COL_LONG, WT5_Min, 4, len,
                "L_WT5Max", UDBClient.DefColType.COL_LONG, WT5_Max, 4, len,
                "L_WT5Rate", UDBClient.DefColType.COL_LONG, WT5_Rate, 4, len,
                "L_ST5AddTime", UDBClient.DefColType.COL_LONG, ST5_AddTime, 4, len,
                "L_ST5AddCondi", UDBClient.DefColType.COL_LONG, ST5_AddCondi, 4, len,
                "L_ST5DelTime", UDBClient.DefColType.COL_LONG, ST5_DelTime, 4, len,         //Modify - RQA Unis_0628
                "L_ST5DelCondi", UDBClient.DefColType.COL_LONG, ST5_DelCondi, 4, len,
                "L_ST5Min", UDBClient.DefColType.COL_LONG, ST5_Min, 4, len,
                "L_ST5Max", UDBClient.DefColType.COL_LONG, ST5_Max, 4, len,
                "L_ST5Trans", UDBClient.DefColType.COL_LONG, ST5_Trans, 4, len,
                "L_WT6Unit", UDBClient.DefColType.COL_LONG, WT6_Unit, 4, len,
                "L_WT6AddTime", UDBClient.DefColType.COL_LONG, WT6_AddTime, 4, len,
                "L_WT6AddCondi", UDBClient.DefColType.COL_LONG, WT6_DelCondi, 4, len,
                "L_WT6DelTime", UDBClient.DefColType.COL_LONG, WT6_DelTime, 4, len,
                "L_WT6DelCondi", UDBClient.DefColType.COL_LONG, WT6_DelCondi, 4, len,
                "L_WT6Min", UDBClient.DefColType.COL_LONG, WT6_Min, 4, len,
                "L_WT6Max", UDBClient.DefColType.COL_LONG, WT6_Max, 4, len,
                "L_WT6Rate", UDBClient.DefColType.COL_LONG, WT6_Rate, 4, len,
                "L_ST6AddTime", UDBClient.DefColType.COL_LONG, ST6_AddTime, 4, len,
                "L_ST6AddCondi", UDBClient.DefColType.COL_LONG, ST6_AddCondi, 4, len,
                "L_ST6DelTime", UDBClient.DefColType.COL_LONG, ST6_DelTime, 4, len,
                "L_ST6DelCondi", UDBClient.DefColType.COL_LONG, ST6_DelCondi, 4, len,
                "L_ST6Min", UDBClient.DefColType.COL_LONG, ST6_Min, 4, len,
                "L_ST6Max", UDBClient.DefColType.COL_LONG, ST6_Max, 4, len,
                "L_ST6Trans", UDBClient.DefColType.COL_LONG, ST6_Trans, 4, len

           );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                WorkData wd = new WorkData();
                wd.BasicDay = Common.GetString(BasicDay, 0, BitConverter.ToInt32(l_BasicDay, 0));
                wd.SpinCount = BitConverter.ToInt32(SpinCount, 0);
                wd.ShiftCode = Common.GetString(ShiftCode, 0, BitConverter.ToInt32(l_ShiftCode, 0));
                wd.HoliCode = Common.GetString(HoliCode, 0, BitConverter.ToInt32(l_HoliCode, 0));
                wd.HoliShift = Common.GetString(HoliShift, 0, BitConverter.ToInt32(l_HoliShift, 0));

                wd.WT1 = new WorkTimeDetail();
                wd.WT1.Unit = BitConverter.ToInt32(WT1_Unit, 0);
                wd.WT1.AddTime = BitConverter.ToInt32(WT1_AddTime, 0);
                wd.WT1.AddCondi = BitConverter.ToInt32(WT1_AddCondi, 0);
                wd.WT1.DelTime = BitConverter.ToInt32(WT1_DelTime, 0);
                wd.WT1.DelCondi = BitConverter.ToInt32(WT1_DelCondi, 0);
                wd.WT1.Min = BitConverter.ToInt32(WT1_Min, 0);
                wd.WT1.Max = BitConverter.ToInt32(WT1_Max, 0);
                wd.WT1.Rate = BitConverter.ToInt32(WT1_Rate, 0);
                wd.ST1 = new SumTimeDetail();
                wd.ST1.AddTime = BitConverter.ToInt32(ST1_AddTime, 0);
                wd.ST1.AddCondi = BitConverter.ToInt32(ST1_AddCondi, 0);
                wd.ST1.DelTime = BitConverter.ToInt32(ST1_DelTime, 0);
                wd.ST1.DelCondi = BitConverter.ToInt32(ST1_DelCondi, 0);
                wd.ST1.Min = BitConverter.ToInt32(ST1_Min, 0);
                wd.ST1.Max = BitConverter.ToInt32(ST1_Max, 0);
                wd.ST1.Trans = BitConverter.ToInt32(ST1_Trans, 0);

                wd.WT2 = new WorkTimeDetail();
                wd.WT2.Unit = BitConverter.ToInt32(WT2_Unit, 0);
                wd.WT2.AddTime = BitConverter.ToInt32(WT2_AddTime, 0);
                wd.WT2.AddCondi = BitConverter.ToInt32(WT2_AddCondi, 0);
                wd.WT2.DelTime = BitConverter.ToInt32(WT2_DelTime, 0);
                wd.WT2.DelCondi = BitConverter.ToInt32(WT2_DelCondi, 0);
                wd.WT2.Min = BitConverter.ToInt32(WT2_Min, 0);
                wd.WT2.Max = BitConverter.ToInt32(WT2_Max, 0);
                wd.WT2.Rate = BitConverter.ToInt32(WT2_Rate, 0);
                wd.ST2 = new SumTimeDetail();
                wd.ST2.AddTime = BitConverter.ToInt32(ST2_AddTime, 0);
                wd.ST2.AddCondi = BitConverter.ToInt32(ST2_AddCondi, 0);
                wd.ST2.DelTime = BitConverter.ToInt32(ST2_DelTime, 0);
                wd.ST2.DelCondi = BitConverter.ToInt32(ST2_DelCondi, 0);
                wd.ST2.Min = BitConverter.ToInt32(ST2_Min, 0);
                wd.ST2.Max = BitConverter.ToInt32(ST2_Max, 0);
                wd.ST2.Trans = BitConverter.ToInt32(ST2_Trans, 0);

                wd.WT3 = new WorkTimeDetail();
                wd.WT3.Unit = BitConverter.ToInt32(WT3_Unit, 0);
                wd.WT3.AddTime = BitConverter.ToInt32(WT3_AddTime, 0);
                wd.WT3.AddCondi = BitConverter.ToInt32(WT3_AddCondi, 0);
                wd.WT3.DelTime = BitConverter.ToInt32(WT3_DelTime, 0);
                wd.WT3.DelCondi = BitConverter.ToInt32(WT3_DelCondi, 0);
                wd.WT3.Min = BitConverter.ToInt32(WT3_Min, 0);
                wd.WT3.Max = BitConverter.ToInt32(WT3_Max, 0);
                wd.WT3.Rate = BitConverter.ToInt32(WT3_Rate, 0);
                wd.ST3 = new SumTimeDetail();
                wd.ST3.AddTime = BitConverter.ToInt32(ST3_AddTime, 0);
                wd.ST3.AddCondi = BitConverter.ToInt32(ST3_AddCondi, 0);
                wd.ST3.DelTime = BitConverter.ToInt32(ST3_DelTime, 0);
                wd.ST3.DelCondi = BitConverter.ToInt32(ST3_DelCondi, 0);
                wd.ST3.Min = BitConverter.ToInt32(ST3_Min, 0);
                wd.ST3.Max = BitConverter.ToInt32(ST3_Max, 0);
                wd.ST3.Trans = BitConverter.ToInt32(ST3_Trans, 0);

                wd.WT4 = new WorkTimeDetail();
                wd.WT4.Unit = BitConverter.ToInt32(WT4_Unit, 0);
                wd.WT4.AddTime = BitConverter.ToInt32(WT4_AddTime, 0);
                wd.WT4.AddCondi = BitConverter.ToInt32(WT4_AddCondi, 0);
                wd.WT4.DelTime = BitConverter.ToInt32(WT4_DelTime, 0);
                wd.WT4.DelCondi = BitConverter.ToInt32(WT4_DelCondi, 0);
                wd.WT4.Min = BitConverter.ToInt32(WT4_Min, 0);
                wd.WT4.Max = BitConverter.ToInt32(WT4_Max, 0);
                wd.WT4.Rate = BitConverter.ToInt32(WT4_Rate, 0);
                wd.ST4 = new SumTimeDetail();
                wd.ST4.AddTime = BitConverter.ToInt32(ST4_AddTime, 0);
                wd.ST4.AddCondi = BitConverter.ToInt32(ST4_AddCondi, 0);
                wd.ST4.DelTime = BitConverter.ToInt32(ST4_DelTime, 0);
                wd.ST4.DelCondi = BitConverter.ToInt32(ST4_DelCondi, 0);
                wd.ST4.Min = BitConverter.ToInt32(ST4_Min, 0);
                wd.ST4.Max = BitConverter.ToInt32(ST4_Max, 0);
                wd.ST4.Trans = BitConverter.ToInt32(ST4_Trans, 0);

                wd.WT5 = new WorkTimeDetail();
                wd.WT5.Unit = BitConverter.ToInt32(WT5_Unit, 0);
                wd.WT5.AddTime = BitConverter.ToInt32(WT5_AddTime, 0);
                wd.WT5.AddCondi = BitConverter.ToInt32(WT5_AddCondi, 0);
                wd.WT5.DelTime = BitConverter.ToInt32(WT5_DelTime, 0);
                wd.WT5.DelCondi = BitConverter.ToInt32(WT5_DelCondi, 0);
                wd.WT5.Min = BitConverter.ToInt32(WT5_Min, 0);
                wd.WT5.Max = BitConverter.ToInt32(WT5_Max, 0);
                wd.WT5.Rate = BitConverter.ToInt32(WT5_Rate, 0);
                wd.ST5 = new SumTimeDetail();
                wd.ST5.AddTime = BitConverter.ToInt32(ST5_AddTime, 0);
                wd.ST5.AddCondi = BitConverter.ToInt32(ST5_AddCondi, 0);
                wd.ST5.DelTime = BitConverter.ToInt32(ST5_DelTime, 0);
                wd.ST5.DelCondi = BitConverter.ToInt32(ST5_DelCondi, 0);
                wd.ST5.Min = BitConverter.ToInt32(ST5_Min, 0);
                wd.ST5.Max = BitConverter.ToInt32(ST5_Max, 0);
                wd.ST5.Trans = BitConverter.ToInt32(ST5_Trans, 0);

                wd.WT6 = new WorkTimeDetail();
                wd.WT6.Unit = BitConverter.ToInt32(WT6_Unit, 0);
                wd.WT6.AddTime = BitConverter.ToInt32(WT6_AddTime, 0);
                wd.WT6.AddCondi = BitConverter.ToInt32(WT6_AddCondi, 0);
                wd.WT6.DelTime = BitConverter.ToInt32(WT6_DelTime, 0);
                wd.WT6.DelCondi = BitConverter.ToInt32(WT6_DelCondi, 0);
                wd.WT6.Min = BitConverter.ToInt32(WT6_Min, 0);
                wd.WT6.Max = BitConverter.ToInt32(WT6_Max, 0);
                wd.WT6.Rate = BitConverter.ToInt32(WT6_Rate, 0);
                wd.ST6 = new SumTimeDetail();
                wd.ST6.AddTime = BitConverter.ToInt32(ST6_AddTime, 0);
                wd.ST6.AddCondi = BitConverter.ToInt32(ST6_AddCondi, 0);
                wd.ST6.DelTime = BitConverter.ToInt32(ST6_DelTime, 0);
                wd.ST6.DelCondi = BitConverter.ToInt32(ST6_DelCondi, 0);
                wd.ST6.Min = BitConverter.ToInt32(ST6_Min, 0);
                wd.ST6.Max = BitConverter.ToInt32(ST6_Max, 0);
                wd.ST6.Trans = BitConverter.ToInt32(ST6_Trans, 0);

                cn.ExInfo = wd;
                return cn;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                return null;
            }
            else // if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:wWorkType] Fail to get Work Type List.!!!");
                return null;
            }
        }
        #endregion

        #region Work Money List Info
        public CodeNames GetWorkMoneyList()
        {
            CodeNames codeNames = new CodeNames();

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            byte[] payunit = new byte[4];
            byte[] wt1 = new byte[8];
            byte[] wt2 = new byte[8];
            byte[] wt3 = new byte[8];
            byte[] wt4 = new byte[8];
            byte[] wt5 = new byte[8];
            byte[] wt6 = new byte[8];

            byte[] len = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tMoney, 9, "order by C_Code",
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,

                "L_PayUnit", UDBClient.DefColType.COL_LONG, payunit, 4, len,
                "D_WT1Money", UDBClient.DefColType.COL_DOUBLE, wt1, 8, len,
                "D_WT2Money", UDBClient.DefColType.COL_DOUBLE, wt2, 8, len,
                "D_WT3Money", UDBClient.DefColType.COL_DOUBLE, wt3, 8, len,
                "D_WT4Money", UDBClient.DefColType.COL_DOUBLE, wt4, 8, len,
                "D_WT5Money", UDBClient.DefColType.COL_DOUBLE, wt5, 8, len,
                "D_WT6Money", UDBClient.DefColType.COL_DOUBLE, wt6, 8, len
                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        CodeName cn = new CodeName();
                        cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                        MoneyInfo mn = new MoneyInfo();
                        mn.PayUnit = BitConverter.ToInt32(payunit, 0);
                        mn.WT1 = BitConverter.ToDouble(wt1, 0);
                        mn.WT2 = BitConverter.ToDouble(wt2, 0);
                        mn.WT3 = BitConverter.ToDouble(wt3, 0);
                        mn.WT4 = BitConverter.ToDouble(wt4, 0);
                        mn.WT5 = BitConverter.ToDouble(wt5, 0);
                        mn.WT6 = BitConverter.ToDouble(wt6, 0);

                        cn.ExInfo = mn;
                        codeNames.Add(cn);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tMoney] Fail to get Work Money List.!!!");
                    //bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return codeNames;
        }

        public CodeName GetWorkMoney(string code)
        {
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            byte[] payunit = new byte[4];
            byte[] wt1 = new byte[8];
            byte[] wt2 = new byte[8];
            byte[] wt3 = new byte[8];
            byte[] wt4 = new byte[8];
            byte[] wt5 = new byte[8];
            byte[] wt6 = new byte[8];

            byte[] len = new byte[4];

            string strQuery = string.Format("Where C_Code = '{0}' order by C_Code", code);

            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tMoney, 9, strQuery,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,

                "L_PayUnit", UDBClient.DefColType.COL_LONG, payunit, 4, len,
                "D_WT1Money", UDBClient.DefColType.COL_DOUBLE, wt1, 8, len,
                "D_WT2Money", UDBClient.DefColType.COL_DOUBLE, wt2, 8, len,
                "D_WT3Money", UDBClient.DefColType.COL_DOUBLE, wt3, 8, len,
                "D_WT4Money", UDBClient.DefColType.COL_DOUBLE, wt4, 8, len,
                "D_WT5Money", UDBClient.DefColType.COL_DOUBLE, wt5, 8, len,
                "D_WT6Money", UDBClient.DefColType.COL_DOUBLE, wt6, 8, len
           );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                cn.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                MoneyInfo mn = new MoneyInfo();
                mn.PayUnit = BitConverter.ToInt32(payunit, 0);
                mn.WT1 = BitConverter.ToDouble(wt1, 0);
                mn.WT2 = BitConverter.ToDouble(wt2, 0);
                mn.WT3 = BitConverter.ToDouble(wt3, 0);
                mn.WT4 = BitConverter.ToDouble(wt4, 0);
                mn.WT5 = BitConverter.ToDouble(wt5, 0);
                mn.WT6 = BitConverter.ToDouble(wt6, 0);

                cn.ExInfo = mn;
                return cn;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                return null;
            }
            else
            {
                log.Error("[R:tMoney] Fail to get Work Money List.!!!");
                return null;
            }
        }
        #endregion
        #endregion

        #region Meal Type List INfo
        public MealTypes GetMealTypeList()
        {
            MealTypes mealTypes = new MealTypes();

            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            byte[] DayLimit = new byte[4];
            byte[] MonthLimit = new byte[4];
            byte[] Period = new byte[21]; byte[] l_Period = new byte[4];


            byte[] len = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tMealType, 5, "order by C_Code",
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,

                "L_DayLimit", UDBClient.DefColType.COL_LONG, DayLimit, 4, len,
                "L_MonthLimit", UDBClient.DefColType.COL_LONG, MonthLimit, 4, len,
                "C_Period", UDBClient.DefColType.COL_CHAR, Period, Period.Length, l_Period
                 );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MealType my = new MealType();
                        my.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        my.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                        my.DayLimit = BitConverter.ToInt32(DayLimit, 0);
                        my.MonthLimit = BitConverter.ToInt32(MonthLimit, 0);
                        my.Period = Common.GetString(Period, 0, BitConverter.ToInt32(l_Period, 0));

                        mealTypes.Add(my);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tMealType] Fail to get Meal Type List.!!!");
                    //bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return mealTypes;
        }

        public MealType GetMealType(string code)
        {
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            byte[] DayLimit = new byte[4];
            byte[] MonthLimit = new byte[4];
            byte[] Period = new byte[21]; byte[] l_Period = new byte[4];


            byte[] len = new byte[4];


            string strQ = string.Format("WHERE C_Code = '{0}'", code);
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tMealType, 5, strQ,
            "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "L_DayLimit", UDBClient.DefColType.COL_LONG, DayLimit, 4, len,
            "L_MonthLimit", UDBClient.DefColType.COL_LONG, MonthLimit, 4, len,
            "C_Period", UDBClient.DefColType.COL_CHAR, Period, Period.Length, l_Period
             );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MealType my = new MealType();
                my.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                my.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                my.DayLimit = BitConverter.ToInt32(DayLimit, 0);
                my.MonthLimit = BitConverter.ToInt32(MonthLimit, 0);
                my.Period = Common.GetString(Period, 0, BitConverter.ToInt32(l_Period, 0));

                return my;
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tMealType] Fail to get Meal Type List.!!!");
                //bResult = false;                    
            }
            return null;
        }
        #endregion

        #region 단말기 정보
        /// <summary>
        /// 모든 단말기 다시 가져오기
        /// </summary>
        public Terminals GetTerminals()
        {
            Terminals terminals = new Terminals();

            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] d_install = new byte[4];
            byte[] d_fnwork = new byte[4];
            byte[] d_fnmeal = new byte[4];
            byte[] d_fnschool = new byte[4];
            byte[] d_version = new byte[SIZE.VERSION + 1];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1];
            byte[] d_place = new byte[SIZE.PLACE + 1];
            byte[] d_ipaddr = new byte[SIZE.IPADDR + 1];
            byte[] d_passback = new byte[4];
            byte[] d_areain = new byte[SIZE.CODE4 + 1];
            byte[] d_areaout = new byte[SIZE.CODE4 + 1];
            byte[] d_remote = new byte[4];
            byte[] d_tzUseFlag = new byte[4];
            byte[] d_tzBias = new byte[4];
            byte[] d_tzIndex = new byte[4];
            byte[] d_tzKeyName = new byte[128];
            byte[] d_type = new byte[4];
            byte[] d_MacAddr = new byte[SIZE.MAC_ADDR + 1];
            byte[] d_regDate = new byte[SIZE.DATETIME + 1];
            byte[] d_remark = new byte[SIZE.REMARK + 1];
            byte[] d_softPassback = new byte[4];
            byte[] d_status = new byte[4];
            byte[] d_authtype = new byte[4];

            byte[] l_id = new byte[4];
            byte[] l_name = new byte[4];
            byte[] l_install = new byte[4];
            byte[] l_fnwork = new byte[4];
            byte[] l_fnmeal = new byte[4];
            byte[] l_fnschool = new byte[4];
            byte[] l_version = new byte[4];
            byte[] l_office = new byte[4];
            byte[] l_place = new byte[4];
            byte[] l_ipaddr = new byte[4];
            byte[] l_passback = new byte[4];
            byte[] l_areain = new byte[4];
            byte[] l_areaout = new byte[4];
            byte[] l_remote = new byte[4];
            byte[] l_tzUseFlag = new byte[4];
            byte[] l_tzBias = new byte[4];
            byte[] l_tzIndex = new byte[4];
            byte[] l_tzKeyName = new byte[4];
            byte[] l_type = new byte[4];
            byte[] l_macaddr = new byte[4];
            byte[] l_regDate = new byte[4];
            byte[] l_remark = new byte[4];
            byte[] l_softPassback = new byte[4];
            byte[] l_status = new byte[4];
            byte[] l_authtype = new byte[4];

            //DVR
            byte[] d_dvrID = new byte[4]; byte[] l_dvrID = new byte[4];
            byte[] d_chnl1 = new byte[4]; byte[] l_chnl1 = new byte[4];
            byte[] d_chnl2 = new byte[4]; byte[] l_chnl2 = new byte[4];
            //~DVR

            byte[][] d_ReaderName = new byte[Global.MAX_ACU_READER][];
            byte[][] l_ReaderName = new byte[Global.MAX_ACU_READER][];
            for (int i = 0; i < Global.MAX_ACU_READER; i++)
            {
                d_ReaderName[i] = new byte[128];
                l_ReaderName[i] = new byte[4];
            }
            byte[][] d_WiegandName = new byte[4][];
            byte[][] l_WiegandName = new byte[4][];
            for (int i = 0; i < 4; i++)
            {
                d_WiegandName[i] = new byte[128];
                l_WiegandName[i] = new byte[4];
            }

            string str;
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) //전체
                str = "order by t.l_id"; // 조건 없음
            else //사업장 ==> 소속 사업장 단말기만 가능
                str = string.Format("where t.C_Office = '{0}' or t.C_Office = '{1}' order by t.l_id", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);


            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("tTerminal t left outer join iACUInfo i on t.L_ID = i.l_tid", 40, str,
                "t.L_Id", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                "t.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "t.L_FnWork", UDBClient.DefColType.COL_LONG, d_fnwork, d_fnwork.Length, l_fnwork,
                "t.L_FnMeal", UDBClient.DefColType.COL_LONG, d_fnmeal, d_fnmeal.Length, l_fnmeal,
                "t.L_FnSchool", UDBClient.DefColType.COL_LONG, d_fnschool, d_fnschool.Length, l_fnschool,
                "t.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "t.C_Place", UDBClient.DefColType.COL_VCHAR, d_place, d_place.Length, l_place,
                "t.C_RegDate", UDBClient.DefColType.COL_CHAR, d_regDate, d_regDate.Length, l_regDate,
                    //"C_CommType", UDBClient.DefColType.COL_VCHAR, d_commType, d_commType, l_commType,
                "t.C_IPAddr", UDBClient.DefColType.COL_VCHAR, d_ipaddr, d_ipaddr.Length, l_ipaddr,
                    //"L_IPPort", UDBClient.DefColType.COL_LONG, d_ipPort, d_ipPort, l_ipPort,
                    //"L_ComPort", UDBClient.DefColType.COL_LONG, d_comPort, d_comPort, l_comPort,                
                "t.L_InstallType", UDBClient.DefColType.COL_LONG, d_install, d_install.Length, l_install,
                "t.C_Version", UDBClient.DefColType.COL_VCHAR, d_version, d_version.Length, l_version,
                "t.L_Passback", UDBClient.DefColType.COL_LONG, d_passback, d_passback.Length, l_passback,
                "t.C_AreaIn", UDBClient.DefColType.COL_CHAR, d_areain, d_areain.Length, l_areain,
                "t.C_AreaOut", UDBClient.DefColType.COL_CHAR, d_areaout, d_areaout.Length, l_areaout,
                "t.L_RemoteCtrl", UDBClient.DefColType.COL_LONG, d_remote, d_remote.Length, l_remote,
                "t.C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark,
                "t.L_SoftPassback", UDBClient.DefColType.COL_LONG, d_softPassback, d_softPassback.Length, l_softPassback,
                "t.L_tzUseFlag", UDBClient.DefColType.COL_LONG, d_tzUseFlag, 4, l_tzUseFlag,
                "t.L_tzBias", UDBClient.DefColType.COL_LONG, d_tzBias, d_tzBias.Length, l_tzBias,
                "t.L_tzIndex", UDBClient.DefColType.COL_LONG, d_tzIndex, d_tzIndex.Length, l_tzIndex,
                "t.C_tzKeyName", UDBClient.DefColType.COL_VCHAR, d_tzKeyName, d_tzKeyName.Length, l_tzKeyName,
                "t.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                "t.L_Status", UDBClient.DefColType.COL_LONG, d_status, d_status.Length, l_status,
                "t.C_MacAddr", UDBClient.DefColType.COL_CHAR, d_MacAddr, d_MacAddr.Length, l_macaddr,
                "t.L_AuthType", UDBClient.DefColType.COL_LONG, d_authtype, d_authtype.Length, l_authtype,
                    //DVR
                "t.L_DVRID", UDBClient.DefColType.COL_LONG, d_dvrID, d_dvrID.Length, l_dvrID,
                "t.L_Chnl1", UDBClient.DefColType.COL_LONG, d_chnl1, d_chnl1.Length, l_chnl1,
                "t.L_Chnl2", UDBClient.DefColType.COL_LONG, d_chnl2, d_chnl2.Length, l_chnl2,
                    //~DVR
                "i.C_ReaderName0", UDBClient.DefColType.COL_VCHAR, d_ReaderName[0], d_ReaderName[0].Length, l_ReaderName[0],
                "i.C_ReaderName1", UDBClient.DefColType.COL_VCHAR, d_ReaderName[1], d_ReaderName[1].Length, l_ReaderName[1],
                "i.C_ReaderName2", UDBClient.DefColType.COL_VCHAR, d_ReaderName[2], d_ReaderName[2].Length, l_ReaderName[2],
                "i.C_ReaderName3", UDBClient.DefColType.COL_VCHAR, d_ReaderName[3], d_ReaderName[3].Length, l_ReaderName[3],
                "i.C_ReaderName4", UDBClient.DefColType.COL_VCHAR, d_ReaderName[4], d_ReaderName[4].Length, l_ReaderName[4],
                "i.C_ReaderName5", UDBClient.DefColType.COL_VCHAR, d_ReaderName[5], d_ReaderName[5].Length, l_ReaderName[5],
                "i.C_ReaderName6", UDBClient.DefColType.COL_VCHAR, d_ReaderName[6], d_ReaderName[6].Length, l_ReaderName[6],
                "i.C_ReaderName7", UDBClient.DefColType.COL_VCHAR, d_ReaderName[7], d_ReaderName[7].Length, l_ReaderName[7],
                "i.C_WiegandName1", UDBClient.DefColType.COL_VCHAR, d_WiegandName[0], d_WiegandName[0].Length, l_WiegandName[0],
                "i.C_WiegandName2", UDBClient.DefColType.COL_VCHAR, d_WiegandName[1], d_WiegandName[1].Length, l_WiegandName[1],
                "i.C_WiegandName3", UDBClient.DefColType.COL_VCHAR, d_WiegandName[2], d_WiegandName[2].Length, l_WiegandName[2],
                "i.C_WiegandName4", UDBClient.DefColType.COL_VCHAR, d_WiegandName[3], d_WiegandName[3].Length, l_WiegandName[3]
                );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Terminal t = new Terminal();
                        //t.ReaderName = new string[Global.MAX_ACU_READER];

                        t.ID = BitConverter.ToInt32(d_id, 0);
                        t.Name = Common.GetString(d_name, 0, (int)BitConverter.ToInt32(l_name, 0));
                        t.InstallType = BitConverter.ToInt32(d_install, 0);
                        t.FnWork = BitConverter.ToInt32(d_fnwork, 0);
                        t.FnMeal = BitConverter.ToInt32(d_fnmeal, 0);
                        t.FnSchool = BitConverter.ToInt32(d_fnschool, 0);
                        t.Version = Common.GetString(d_version, 0, BitConverter.ToInt32(l_version, 0));
                        t.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                        t.Place = Common.GetString(d_place, 0, BitConverter.ToInt32(l_place, 0));
                        t.IPAddr = Common.GetString(d_ipaddr, 0, BitConverter.ToInt32(l_ipaddr, 0));
                        t.passback = BitConverter.ToInt32(d_passback, 0);
                        t.AreaIn = Common.GetString(d_areain, 0, BitConverter.ToInt32(l_areain, 0));
                        t.AreaOut = Common.GetString(d_areaout, 0, BitConverter.ToInt32(l_areaout, 0));
                        t.RemoteCtrl = BitConverter.ToInt32(d_remote, 0);
                        t.tzUseFlag = BitConverter.ToInt32(d_tzUseFlag, 0);
                        t.tzBias = BitConverter.ToInt32(d_tzBias, 0);
                        t.tzIndex = BitConverter.ToInt32(d_tzIndex, 0);
                        t.tzKeyName = Common.GetString(d_tzKeyName, 0, BitConverter.ToInt32(l_tzKeyName, 0));
                        t.Type = BitConverter.ToInt32(d_type, 0);
                        t.MacAddr = Common.GetString(d_MacAddr, 0, BitConverter.ToInt32(l_macaddr, 0));
                        t.RegDate = Common.GetString(d_regDate, 0, BitConverter.ToInt32(l_regDate, 0));
                        t.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                        t.SoftPassback = BitConverter.ToInt32(d_softPassback, 0);
                        t.Status = BitConverter.ToInt32(d_status, 0);
                        t.AuthType = BitConverter.ToInt32(d_authtype, 0);

                        // DVR
                        t.DVRID = BitConverter.ToInt32(d_dvrID, 0);
                        t.DVRChannel1 = BitConverter.ToInt32(d_chnl1, 0);
                        t.DVRChannel2 = BitConverter.ToInt32(d_chnl2, 0);

                        for (int i = 0; i < Global.MAX_ACU_READER; i++)
                        {
                            //t.ReaderName[i] = new string[128];
                            t.ReaderName[i] = Common.GetString(d_ReaderName[i], 0, BitConverter.ToInt32(l_ReaderName[i], 0));
                        }
                        for (int i = 0; i < 4; i++)
                        {
                            //t.ReaderName[i] = new string[128];
                            t.WiegandName[i] = Common.GetString(d_WiegandName[i], 0, BitConverter.ToInt32(l_WiegandName[i], 0));
                        }

                        terminals.Add(t);
                    }
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
            return terminals;
        }

        /// <summary>
        /// 모든 단말기 가져오기
        /// </summary>
        //public void GetTerminalList()
        //{
        //    byte[] d_id = new byte[4];
        //    byte[] d_name = new byte[SIZE.NAME + 1];
        //    byte[] d_install = new byte[4];
        //    byte[] d_fnwork = new byte[4];
        //    byte[] d_fnmeal = new byte[4];
        //    byte[] d_fnschool = new byte[4];
        //    byte[] d_version = new byte[SIZE.VERSION + 1];
        //    byte[] d_office = new byte[SIZE.OFFICE_CODE + 1];
        //    byte[] d_place = new byte[SIZE.PLACE + 1];
        //    byte[] d_ipaddr = new byte[SIZE.IPADDR + 1];
        //    byte[] d_passback = new byte[4];
        //    byte[] d_areain = new byte[SIZE.CODE4 + 1];
        //    byte[] d_areaout = new byte[SIZE.CODE4 + 1];
        //    byte[] d_remote = new byte[4];
        //    byte[] d_tzUseFlag = new byte[4];
        //    byte[] d_tzBias = new byte[4];
        //    byte[] d_tzIndex = new byte[4];
        //    byte[] d_tzKeyName = new byte[128];
        //    byte[] d_type = new byte[4];
        //    byte[] d_MacAddr = new byte[SIZE.MAC_ADDR + 1];
        //    byte[] d_regDate = new byte[SIZE.DATETIME + 1];
        //    byte[] d_remark = new byte[SIZE.REMARK + 1];
        //    byte[] d_softPassback = new byte[4];
        //    byte[] d_status = new byte[4];
        //    byte[] d_authtype = new byte[4];

        //    byte[] l_id = new byte[4];
        //    byte[] l_name = new byte[4];
        //    byte[] l_install = new byte[4];
        //    byte[] l_fnwork = new byte[4];
        //    byte[] l_fnmeal = new byte[4];
        //    byte[] l_fnschool = new byte[4];
        //    byte[] l_version = new byte[4];
        //    byte[] l_office = new byte[4];
        //    byte[] l_place = new byte[4];
        //    byte[] l_ipaddr = new byte[4];
        //    byte[] l_passback = new byte[4];
        //    byte[] l_areain = new byte[4];
        //    byte[] l_areaout = new byte[4];
        //    byte[] l_remote = new byte[4];
        //    byte[] l_tzUseFlag = new byte[4];
        //    byte[] l_tzBias = new byte[4];
        //    byte[] l_tzIndex = new byte[4];
        //    byte[] l_tzKeyName = new byte[4];
        //    byte[] l_type = new byte[4];
        //    byte[] l_macaddr = new byte[4];
        //    byte[] l_regDate = new byte[4];
        //    byte[] l_remark = new byte[4];
        //    byte[] l_softPassback = new byte[4];
        //    byte[] l_status = new byte[4];
        //    byte[] l_authtype = new byte[4];

        //    //DVR
        //    byte[] d_dvrID = new byte[4]; byte[] l_dvrID = new byte[4];
        //    byte[] d_chnl1 = new byte[4]; byte[] l_chnl1 = new byte[4];
        //    byte[] d_chnl2 = new byte[4]; byte[] l_chnl2 = new byte[4];
        //    //~DVR

        //    byte[][] d_ReaderName = new byte[Global.MAX_ACU_READER][];
        //    for (int i = 0; i < Global.MAX_ACU_READER; i++) d_ReaderName[i] = new byte[128];
        //    byte[][] l_ReaderName = new byte[Global.MAX_ACU_READER][];
        //    for (int i = 0; i < Global.MAX_ACU_READER; i++) l_ReaderName[i] = new byte[4];

        //    byte[][] d_WiegandName = new byte[4][];
        //    for (int i = 0; i < 4; i++) d_WiegandName[i] = new byte[128];
        //    byte[][] l_WiegandName = new byte[4][];
        //    for (int i = 0; i < 4; i++) l_WiegandName[i] = new byte[4];


        //    /*
        //    byte[] d_ReaderName0 = new byte[128]; byte[] l_ReaderName0 = new byte[4];
        //    byte[] d_ReaderName1 = new byte[128]; byte[] l_ReaderName1 = new byte[4];
        //    byte[] d_ReaderName2 = new byte[128]; byte[] l_ReaderName2 = new byte[4];
        //    byte[] d_ReaderName3 = new byte[128]; byte[] l_ReaderName3 = new byte[4];
        //    byte[] d_ReaderName4 = new byte[128]; byte[] l_ReaderName4 = new byte[4];
        //    byte[] d_ReaderName5 = new byte[128]; byte[] l_ReaderName5 = new byte[4];
        //    byte[] d_ReaderName6 = new byte[128]; byte[] l_ReaderName6 = new byte[4];
        //    byte[] d_ReaderName7 = new byte[128]; byte[] l_ReaderName7 = new byte[4];
        //    */

        //    string str;
        //    if (SystemConfig.LogonInfo.auth.mgrScope == 2) //전체
        //        str = "order by t.l_id"; // 조건 없음
        //    else //사업장 ==> 소속 사업장 단말기만 가능
        //        str = string.Format("where t.C_Office = '{0}' or t.C_Office = '{1}' order by t.l_id", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);

        //    try
        //    {
        //        byte retVal = SocketManager.UDBClient.dbFetchRead("tTerminal t left outer join iACUInfo i on t.L_ID = i.l_tid", 40, str,
        //        "t.L_Id", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
        //        "t.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
        //        "t.L_FnWork", UDBClient.DefColType.COL_LONG, d_fnwork, d_fnwork.Length, l_fnwork,
        //        "t.L_FnMeal", UDBClient.DefColType.COL_LONG, d_fnmeal, d_fnmeal.Length, l_fnmeal,
        //        "t.L_FnSchool", UDBClient.DefColType.COL_LONG, d_fnschool, d_fnschool.Length, l_fnschool,
        //        "t.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
        //        "t.C_Place", UDBClient.DefColType.COL_VCHAR, d_place, d_place.Length, l_place,
        //        "t.C_RegDate", UDBClient.DefColType.COL_CHAR, d_regDate, d_regDate.Length, l_regDate,
        //            //"C_CommType", UDBClient.DefColType.COL_VCHAR, d_commType, d_commType, l_commType,
        //        "t.C_IPAddr", UDBClient.DefColType.COL_VCHAR, d_ipaddr, d_ipaddr.Length, l_ipaddr,
        //            //"L_IPPort", UDBClient.DefColType.COL_LONG, d_ipPort, d_ipPort, l_ipPort,
        //            //"L_ComPort", UDBClient.DefColType.COL_LONG, d_comPort, d_comPort, l_comPort,                
        //        "t.L_InstallType", UDBClient.DefColType.COL_LONG, d_install, d_install.Length, l_install,
        //        "t.C_Version", UDBClient.DefColType.COL_VCHAR, d_version, d_version.Length, l_version,
        //        "t.L_Passback", UDBClient.DefColType.COL_LONG, d_passback, d_passback.Length, l_passback,
        //        "t.C_AreaIn", UDBClient.DefColType.COL_CHAR, d_areain, d_areain.Length, l_areain,
        //        "t.C_AreaOut", UDBClient.DefColType.COL_CHAR, d_areaout, d_areaout.Length, l_areaout,
        //        "t.L_RemoteCtrl", UDBClient.DefColType.COL_LONG, d_remote, d_remote.Length, l_remote,
        //        "t.C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark,
        //        "t.L_SoftPassback", UDBClient.DefColType.COL_LONG, d_softPassback, d_softPassback.Length, l_softPassback,
        //        "t.L_tzUseFlag", UDBClient.DefColType.COL_LONG, d_tzUseFlag, 4, l_tzUseFlag,
        //        "t.L_tzBias", UDBClient.DefColType.COL_LONG, d_tzBias, d_tzBias.Length, l_tzBias,
        //        "t.L_tzIndex", UDBClient.DefColType.COL_LONG, d_tzIndex, d_tzIndex.Length, l_tzIndex,
        //        "t.C_tzKeyName", UDBClient.DefColType.COL_VCHAR, d_tzKeyName, d_tzKeyName.Length, l_tzKeyName,
        //        "t.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
        //        "t.L_Status", UDBClient.DefColType.COL_LONG, d_status, d_status.Length, l_status,
        //        "t.C_MacAddr", UDBClient.DefColType.COL_CHAR, d_MacAddr, d_MacAddr.Length, l_macaddr,
        //        "t.L_AuthType", UDBClient.DefColType.COL_LONG, d_authtype, d_authtype.Length, l_authtype,
        //            //DVR
        //        "t.L_DVRID", UDBClient.DefColType.COL_LONG, d_dvrID, d_dvrID.Length, l_dvrID,
        //        "t.L_Chnl1", UDBClient.DefColType.COL_LONG, d_chnl1, d_chnl1.Length, l_chnl1,
        //        "t.L_Chnl2", UDBClient.DefColType.COL_LONG, d_chnl2, d_chnl2.Length, l_chnl2,
        //            //~DVR
        //        "i.C_ReaderName0", UDBClient.DefColType.COL_VCHAR, d_ReaderName[0], d_ReaderName[0].Length, l_ReaderName[0],
        //        "i.C_ReaderName1", UDBClient.DefColType.COL_VCHAR, d_ReaderName[1], d_ReaderName[1].Length, l_ReaderName[1],
        //        "i.C_ReaderName2", UDBClient.DefColType.COL_VCHAR, d_ReaderName[2], d_ReaderName[2].Length, l_ReaderName[2],
        //        "i.C_ReaderName3", UDBClient.DefColType.COL_VCHAR, d_ReaderName[3], d_ReaderName[3].Length, l_ReaderName[3],
        //        "i.C_ReaderName4", UDBClient.DefColType.COL_VCHAR, d_ReaderName[4], d_ReaderName[4].Length, l_ReaderName[4],
        //        "i.C_ReaderName5", UDBClient.DefColType.COL_VCHAR, d_ReaderName[5], d_ReaderName[5].Length, l_ReaderName[5],
        //        "i.C_ReaderName6", UDBClient.DefColType.COL_VCHAR, d_ReaderName[6], d_ReaderName[6].Length, l_ReaderName[6],
        //        "i.C_ReaderName7", UDBClient.DefColType.COL_VCHAR, d_ReaderName[7], d_ReaderName[7].Length, l_ReaderName[7],
        //        "i.C_WiegandName1", UDBClient.DefColType.COL_VCHAR, d_WiegandName[0], d_WiegandName[0].Length, l_WiegandName[0],
        //        "i.C_WiegandName2", UDBClient.DefColType.COL_VCHAR, d_WiegandName[1], d_WiegandName[1].Length, l_WiegandName[1],
        //        "i.C_WiegandName3", UDBClient.DefColType.COL_VCHAR, d_WiegandName[2], d_WiegandName[2].Length, l_WiegandName[2],
        //        "i.C_WiegandName4", UDBClient.DefColType.COL_VCHAR, d_WiegandName[3], d_WiegandName[3].Length, l_WiegandName[3]
        //        );

        //        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //        {
        //            retVal = SocketManager.UDBClient.dbFetchGet();
        //            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //            {
        //                Terminal t = new Terminal();
        //                //t.ReaderName = new string[Global.MAX_ACU_READER];

        //                t.ID = BitConverter.ToInt32(d_id, 0);
        //                t.Name = Common.GetString(d_name, 0, (int)BitConverter.ToInt32(l_name, 0));
        //                t.InstallType = BitConverter.ToInt32(d_install, 0);
        //                t.FnWork = BitConverter.ToInt32(d_fnwork, 0);
        //                t.FnMeal = BitConverter.ToInt32(d_fnmeal, 0);
        //                t.FnSchool = BitConverter.ToInt32(d_fnschool, 0);
        //                t.Version = Common.GetString(d_version, 0, BitConverter.ToInt32(l_version, 0));
        //                t.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
        //                t.Place = Common.GetString(d_place, 0, BitConverter.ToInt32(l_place, 0));
        //                t.IPAddr = Common.GetString(d_ipaddr, 0, BitConverter.ToInt32(l_ipaddr, 0));
        //                t.passback = BitConverter.ToInt32(d_passback, 0);
        //                t.AreaIn = Common.GetString(d_areain, 0, BitConverter.ToInt32(l_areain, 0));
        //                t.AreaOut = Common.GetString(d_areaout, 0, BitConverter.ToInt32(l_areaout, 0));
        //                t.RemoteCtrl = BitConverter.ToInt32(d_remote, 0);
        //                t.tzUseFlag = BitConverter.ToInt32(d_tzUseFlag, 0);
        //                t.tzBias = BitConverter.ToInt32(d_tzBias, 0);
        //                t.tzIndex = BitConverter.ToInt32(d_tzIndex, 0);
        //                t.tzKeyName = Common.GetString(d_tzKeyName, 0, BitConverter.ToInt32(l_tzKeyName, 0));
        //                t.Type = BitConverter.ToInt32(d_type, 0);
        //                t.MacAddr = Common.GetString(d_MacAddr, 0, BitConverter.ToInt32(l_macaddr, 0));
        //                t.RegDate = Common.GetString(d_regDate, 0, BitConverter.ToInt32(l_regDate, 0));
        //                t.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
        //                t.SoftPassback = BitConverter.ToInt32(d_softPassback, 0);
        //                t.Status = BitConverter.ToInt32(d_status, 0);
        //                t.AuthType = BitConverter.ToInt32(d_authtype, 0);

        //                // DVR
        //                t.DVRID = BitConverter.ToInt32(d_dvrID, 0);
        //                t.DVRChannel1 = BitConverter.ToInt32(d_chnl1, 0);
        //                t.DVRChannel2 = BitConverter.ToInt32(d_chnl2, 0);

        //                for (int i = 0; i < Global.MAX_ACU_READER; i++)
        //                {
        //                    //t.ReaderName[i] = new string[128];
        //                    t.ReaderName[i] = Common.GetString(d_ReaderName[i], 0, BitConverter.ToInt32(l_ReaderName[i], 0));
        //                }
        //                for (int i = 0; i < 4; i++)
        //                {
        //                    //t.ReaderName[i] = new string[128];
        //                    t.WiegandName[i] = Common.GetString(d_WiegandName[i], 0, BitConverter.ToInt32(l_WiegandName[i], 0));
        //                }

        //                SystemConfig.TerminalInfo.Add(t);
        //            }
        //        }
        //    }
        //    finally
        //    { SocketManager.UDBClient.dbFetchEnd(); }
        //}

        /// <summary>
        /// 단말기 가져오기
        /// </summary>
        /// <param name="tid">단말기 ID</param>
        /// <returns></returns>
        public Terminal GetTerminal(int tid)
        {
            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] d_install = new byte[4];
            byte[] d_fnwork = new byte[4];
            byte[] d_fnmeal = new byte[4];
            byte[] d_fnschool = new byte[4];
            byte[] d_version = new byte[SIZE.VERSION + 1];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1];
            byte[] d_place = new byte[SIZE.PLACE + 1];
            byte[] d_ipaddr = new byte[SIZE.IPADDR + 1];
            byte[] d_passback = new byte[4];
            byte[] d_areain = new byte[SIZE.CODE4 + 1];
            byte[] d_areaout = new byte[SIZE.CODE4 + 1];
            byte[] d_remote = new byte[4];
            byte[] d_tzUseFlag = new byte[4];
            byte[] d_tzBias = new byte[4];
            byte[] d_tzIndex = new byte[4];
            byte[] d_tzKeyName = new byte[128];
            byte[] d_type = new byte[4];
            byte[] d_MacAddr = new byte[SIZE.MAC_ADDR + 1];
            byte[] d_regDate = new byte[SIZE.DATETIME + 1];
            byte[] d_remark = new byte[SIZE.REMARK + 1];
            byte[] d_softPassback = new byte[4];
            byte[] d_status = new byte[4];

            byte[] l_id = new byte[4];
            byte[] l_name = new byte[4];
            byte[] l_install = new byte[4];
            byte[] l_fnwork = new byte[4];
            byte[] l_fnmeal = new byte[4];
            byte[] l_fnschool = new byte[4];
            byte[] l_version = new byte[4];
            byte[] l_office = new byte[4];
            byte[] l_place = new byte[4];
            byte[] l_ipaddr = new byte[4];
            byte[] l_passback = new byte[4];
            byte[] l_areain = new byte[4];
            byte[] l_areaout = new byte[4];
            byte[] l_remote = new byte[4];
            byte[] l_tzUseFlag = new byte[4];
            byte[] l_tzBias = new byte[4];
            byte[] l_tzIndex = new byte[4];
            byte[] l_tzKeyName = new byte[4];
            byte[] l_type = new byte[4];
            byte[] l_macaddr = new byte[4];
            byte[] l_regDate = new byte[4];
            byte[] l_remark = new byte[4];
            byte[] l_softPassback = new byte[4];
            byte[] l_status = new byte[4];

            //DVR
            byte[] d_dvrID = new byte[4]; byte[] l_dvrID = new byte[4];
            byte[] d_chnl1 = new byte[4]; byte[] l_chnl1 = new byte[4];
            byte[] d_chnl2 = new byte[4]; byte[] l_chnl2 = new byte[4];
            //~DVR
            byte[][] d_ReaderName = new byte[Global.MAX_ACU_READER][];
            for (int i = 0; i < Global.MAX_ACU_READER; i++) d_ReaderName[i] = new byte[128];
            byte[][] l_ReaderName = new byte[Global.MAX_ACU_READER][];
            for (int i = 0; i < Global.MAX_ACU_READER; i++) l_ReaderName[i] = new byte[4];

            byte[][] d_WiegandName = new byte[4][];
            for (int i = 0; i < 4; i++) d_WiegandName[i] = new byte[128];
            byte[][] l_WiegandName = new byte[4][];
            for (int i = 0; i < 4; i++) l_WiegandName[i] = new byte[4];

            string str;
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) //전체
                str = string.Format("Where t.L_ID = {0} Order by t.l_id", tid); // 조건 없음
            else //사업장 ==> 소속 사업장 단말기만 가능
                str = string.Format("where t.C_Office = '{0}' or t.C_Office = '{1}' and t.L_ID = {2} order by t.l_id", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, tid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tTerminal t left outer join iACUInfo i on t.L_ID = i.l_tid", 39, str,
                "t.L_Id", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                "t.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "t.L_FnWork", UDBClient.DefColType.COL_LONG, d_fnwork, d_fnwork.Length, l_fnwork,
                "t.L_FnMeal", UDBClient.DefColType.COL_LONG, d_fnmeal, d_fnmeal.Length, l_fnmeal,
                "t.L_FnSchool", UDBClient.DefColType.COL_LONG, d_fnschool, d_fnschool.Length, l_fnschool,
                "t.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "t.C_Place", UDBClient.DefColType.COL_VCHAR, d_place, d_place.Length, l_place,
                "t.C_RegDate", UDBClient.DefColType.COL_CHAR, d_regDate, d_regDate.Length, l_regDate,
                //"C_CommType", UDBClient.DefColType.COL_VCHAR, d_commType, d_commType, l_commType,
                "t.C_IPAddr", UDBClient.DefColType.COL_VCHAR, d_ipaddr, d_ipaddr.Length, l_ipaddr,
                //"L_IPPort", UDBClient.DefColType.COL_LONG, d_ipPort, d_ipPort, l_ipPort,
                //"L_ComPort", UDBClient.DefColType.COL_LONG, d_comPort, d_comPort, l_comPort,                
                "t.L_InstallType", UDBClient.DefColType.COL_LONG, d_install, d_install.Length, l_install,
                "t.C_Version", UDBClient.DefColType.COL_VCHAR, d_version, d_version.Length, l_version,
                "t.L_Passback", UDBClient.DefColType.COL_LONG, d_passback, d_passback.Length, l_passback,
                "t.C_AreaIn", UDBClient.DefColType.COL_CHAR, d_areain, d_areain.Length, l_areain,
                "t.C_AreaOut", UDBClient.DefColType.COL_CHAR, d_areaout, d_areaout.Length, l_areaout,
                "t.L_RemoteCtrl", UDBClient.DefColType.COL_LONG, d_remote, d_remote.Length, l_remote,
                "t.C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark,
                "t.L_SoftPassback", UDBClient.DefColType.COL_LONG, d_softPassback, d_softPassback.Length, l_softPassback,
                "t.L_tzUseFlag", UDBClient.DefColType.COL_LONG, d_tzUseFlag, 4, l_tzUseFlag,
                "t.L_tzBias", UDBClient.DefColType.COL_LONG, d_tzBias, d_tzBias.Length, l_tzBias,
                "t.L_tzIndex", UDBClient.DefColType.COL_LONG, d_tzIndex, d_tzIndex.Length, l_tzIndex,
                "t.C_tzKeyName", UDBClient.DefColType.COL_VCHAR, d_tzKeyName, d_tzKeyName.Length, l_tzKeyName,
                "t.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                "t.L_Status", UDBClient.DefColType.COL_LONG, d_status, d_status.Length, l_status,
                "t.C_MacAddr", UDBClient.DefColType.COL_CHAR, d_MacAddr, d_MacAddr.Length, l_macaddr,
                //DVR
                "t.L_DVRID", UDBClient.DefColType.COL_LONG, d_dvrID, d_dvrID.Length, l_dvrID,
                "t.L_Chnl1", UDBClient.DefColType.COL_LONG, d_chnl1, d_chnl1.Length, l_chnl1,
                "t.L_Chnl2", UDBClient.DefColType.COL_LONG, d_chnl2, d_chnl2.Length, l_chnl2,
                //~DVR
                "i.C_ReaderName0", UDBClient.DefColType.COL_VCHAR, d_ReaderName[0], d_ReaderName[0].Length, l_ReaderName[0],
                "i.C_ReaderName1", UDBClient.DefColType.COL_VCHAR, d_ReaderName[1], d_ReaderName[1].Length, l_ReaderName[1],
                "i.C_ReaderName2", UDBClient.DefColType.COL_VCHAR, d_ReaderName[2], d_ReaderName[2].Length, l_ReaderName[2],
                "i.C_ReaderName3", UDBClient.DefColType.COL_VCHAR, d_ReaderName[3], d_ReaderName[3].Length, l_ReaderName[3],
                "i.C_ReaderName4", UDBClient.DefColType.COL_VCHAR, d_ReaderName[4], d_ReaderName[4].Length, l_ReaderName[4],
                "i.C_ReaderName5", UDBClient.DefColType.COL_VCHAR, d_ReaderName[5], d_ReaderName[5].Length, l_ReaderName[5],
                "i.C_ReaderName6", UDBClient.DefColType.COL_VCHAR, d_ReaderName[6], d_ReaderName[6].Length, l_ReaderName[6],
                "i.C_ReaderName7", UDBClient.DefColType.COL_VCHAR, d_ReaderName[7], d_ReaderName[7].Length, l_ReaderName[7],
                "i.C_WiegandName1", UDBClient.DefColType.COL_VCHAR, d_WiegandName[0], d_WiegandName[0].Length, l_WiegandName[0],
                "i.C_WiegandName2", UDBClient.DefColType.COL_VCHAR, d_WiegandName[1], d_WiegandName[1].Length, l_WiegandName[1],
                "i.C_WiegandName3", UDBClient.DefColType.COL_VCHAR, d_WiegandName[2], d_WiegandName[2].Length, l_WiegandName[2],
                "i.C_WiegandName4", UDBClient.DefColType.COL_VCHAR, d_WiegandName[3], d_WiegandName[3].Length, l_WiegandName[3]
                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                Terminal t = new Terminal();
                t.ID = BitConverter.ToInt32(d_id, 0);
                t.Name = Common.GetString(d_name, 0, (int)BitConverter.ToInt32(l_name, 0));
                t.InstallType = BitConverter.ToInt32(d_install, 0);
                t.FnWork = BitConverter.ToInt32(d_fnwork, 0);
                t.FnMeal = BitConverter.ToInt32(d_fnmeal, 0);
                t.FnSchool = BitConverter.ToInt32(d_fnschool, 0);
                t.Version = Common.GetString(d_version, 0, BitConverter.ToInt32(l_version, 0));
                t.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                t.Place = Common.GetString(d_place, 0, BitConverter.ToInt32(l_place, 0));
                t.IPAddr = Common.GetString(d_ipaddr, 0, BitConverter.ToInt32(l_ipaddr, 0));
                t.passback = BitConverter.ToInt32(d_passback, 0);
                t.AreaIn = Common.GetString(d_areain, 0, BitConverter.ToInt32(l_areain, 0));
                t.AreaOut = Common.GetString(d_areaout, 0, BitConverter.ToInt32(l_areaout, 0));
                t.RemoteCtrl = BitConverter.ToInt32(d_remote, 0);
                t.tzUseFlag = BitConverter.ToInt32(d_tzUseFlag, 0);
                t.tzBias = BitConverter.ToInt32(d_tzBias, 0);
                t.tzIndex = BitConverter.ToInt32(d_tzIndex, 0);
                t.tzKeyName = Common.GetString(d_tzKeyName, 0, BitConverter.ToInt32(l_tzKeyName, 0));
                t.Type = BitConverter.ToInt32(d_type, 0);
                t.MacAddr = Common.GetString(d_MacAddr, 0, BitConverter.ToInt32(l_macaddr, 0));
                t.RegDate = Common.GetString(d_regDate, 0, BitConverter.ToInt32(l_regDate, 0));
                t.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                t.SoftPassback = BitConverter.ToInt32(d_softPassback, 0);
                t.Status = BitConverter.ToInt32(d_status, 0);
                // DVR
                t.DVRID = BitConverter.ToInt32(d_dvrID, 0);
                t.DVRChannel1 = BitConverter.ToInt32(d_chnl1, 0);
                t.DVRChannel2 = BitConverter.ToInt32(d_chnl2, 0);

                for (int i = 0; i < Global.MAX_ACU_READER; i++)
                {
                    //t.ReaderName[i] = new string[128];
                    t.ReaderName[i] = Common.GetString(d_ReaderName[i], 0, BitConverter.ToInt32(l_ReaderName[i], 0));
                }
                for (int i = 0; i < 4; i++)
                {
                    //t.ReaderName[i] = new string[128];
                    t.WiegandName[i] = Common.GetString(d_WiegandName[i], 0, BitConverter.ToInt32(l_WiegandName[i], 0));
                }

                return t;
            }
            return null;
        }

        public Terminal GetTerminalInfo(int tid)
        {
            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] d_install = new byte[4];
            byte[] d_fnwork = new byte[4];
            byte[] d_fnmeal = new byte[4];
            byte[] d_fnschool = new byte[4];
            byte[] d_version = new byte[SIZE.VERSION + 1];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1];
            byte[] d_place = new byte[SIZE.PLACE + 1];
            byte[] d_ipaddr = new byte[SIZE.IPADDR + 1];
            byte[] d_passback = new byte[4];
            byte[] d_areain = new byte[SIZE.CODE4 + 1];
            byte[] d_areaout = new byte[SIZE.CODE4 + 1];
            byte[] d_remote = new byte[4];
            byte[] d_tzUseFlag = new byte[4];
            byte[] d_tzBias = new byte[4];
            byte[] d_tzIndex = new byte[4];
            byte[] d_tzKeyName = new byte[128];
            byte[] d_type = new byte[4];
            byte[] d_MacAddr = new byte[SIZE.MAC_ADDR + 1];
            byte[] d_regDate = new byte[SIZE.DATETIME + 1];
            byte[] d_remark = new byte[SIZE.REMARK + 1];
            byte[] d_softPassback = new byte[4];
            byte[] d_status = new byte[4];

            byte[] l_id = new byte[4];
            byte[] l_name = new byte[4];
            byte[] l_install = new byte[4];
            byte[] l_fnwork = new byte[4];
            byte[] l_fnmeal = new byte[4];
            byte[] l_fnschool = new byte[4];
            byte[] l_version = new byte[4];
            byte[] l_office = new byte[4];
            byte[] l_place = new byte[4];
            byte[] l_ipaddr = new byte[4];
            byte[] l_passback = new byte[4];
            byte[] l_areain = new byte[4];
            byte[] l_areaout = new byte[4];
            byte[] l_remote = new byte[4];
            byte[] l_tzUseFlag = new byte[4];
            byte[] l_tzBias = new byte[4];
            byte[] l_tzIndex = new byte[4];
            byte[] l_tzKeyName = new byte[4];
            byte[] l_type = new byte[4];
            byte[] l_macaddr = new byte[4];
            byte[] l_regDate = new byte[4];
            byte[] l_remark = new byte[4];
            byte[] l_softPassback = new byte[4];
            byte[] l_status = new byte[4];

            //DVR
            byte[] d_dvrID = new byte[4]; byte[] l_dvrID = new byte[4];
            byte[] d_chnl1 = new byte[4]; byte[] l_chnl1 = new byte[4];
            byte[] d_chnl2 = new byte[4]; byte[] l_chnl2 = new byte[4];
            //~DVR
            byte[][] d_ReaderName = new byte[Global.MAX_ACU_READER][];
            for (int i = 0; i < Global.MAX_ACU_READER; i++) d_ReaderName[i] = new byte[128];
            byte[][] l_ReaderName = new byte[Global.MAX_ACU_READER][];
            for (int i = 0; i < Global.MAX_ACU_READER; i++) l_ReaderName[i] = new byte[4];

            byte[][] d_WiegandName = new byte[4][];
            for (int i = 0; i < 4; i++) d_WiegandName[i] = new byte[128];
            byte[][] l_WiegandName = new byte[4][];
            for (int i = 0; i < 4; i++) l_WiegandName[i] = new byte[4];

            string str;
            //if (SystemConfig.LogonInfo.auth.mgrScope == 2) //전체
                str = string.Format("Where t.L_ID = {0} ", tid); // 조건 없음
            //else //사업장 ==> 소속 사업장 단말기만 가능
            //    str = string.Format("where t.C_Office = '{0}' or t.C_Office = '{1}' and t.L_ID = {2} order by t.l_id", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, tid);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tTerminal t left outer join iACUInfo i on t.L_ID = i.l_tid", 39, str,
                "t.L_Id", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                "t.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "t.L_FnWork", UDBClient.DefColType.COL_LONG, d_fnwork, d_fnwork.Length, l_fnwork,
                "t.L_FnMeal", UDBClient.DefColType.COL_LONG, d_fnmeal, d_fnmeal.Length, l_fnmeal,
                "t.L_FnSchool", UDBClient.DefColType.COL_LONG, d_fnschool, d_fnschool.Length, l_fnschool,
                "t.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "t.C_Place", UDBClient.DefColType.COL_VCHAR, d_place, d_place.Length, l_place,
                "t.C_RegDate", UDBClient.DefColType.COL_CHAR, d_regDate, d_regDate.Length, l_regDate,
                //"C_CommType", UDBClient.DefColType.COL_VCHAR, d_commType, d_commType, l_commType,
                "t.C_IPAddr", UDBClient.DefColType.COL_VCHAR, d_ipaddr, d_ipaddr.Length, l_ipaddr,
                //"L_IPPort", UDBClient.DefColType.COL_LONG, d_ipPort, d_ipPort, l_ipPort,
                //"L_ComPort", UDBClient.DefColType.COL_LONG, d_comPort, d_comPort, l_comPort,                
                "t.L_InstallType", UDBClient.DefColType.COL_LONG, d_install, d_install.Length, l_install,
                "t.C_Version", UDBClient.DefColType.COL_VCHAR, d_version, d_version.Length, l_version,
                "t.L_Passback", UDBClient.DefColType.COL_LONG, d_passback, d_passback.Length, l_passback,
                "t.C_AreaIn", UDBClient.DefColType.COL_CHAR, d_areain, d_areain.Length, l_areain,
                "t.C_AreaOut", UDBClient.DefColType.COL_CHAR, d_areaout, d_areaout.Length, l_areaout,
                "t.L_RemoteCtrl", UDBClient.DefColType.COL_LONG, d_remote, d_remote.Length, l_remote,
                "t.C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark,
                "t.L_SoftPassback", UDBClient.DefColType.COL_LONG, d_softPassback, d_softPassback.Length, l_softPassback,
                "t.L_tzUseFlag", UDBClient.DefColType.COL_LONG, d_tzUseFlag, 4, l_tzUseFlag,
                "t.L_tzBias", UDBClient.DefColType.COL_LONG, d_tzBias, d_tzBias.Length, l_tzBias,
                "t.L_tzIndex", UDBClient.DefColType.COL_LONG, d_tzIndex, d_tzIndex.Length, l_tzIndex,
                "t.C_tzKeyName", UDBClient.DefColType.COL_VCHAR, d_tzKeyName, d_tzKeyName.Length, l_tzKeyName,
                "t.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                "t.L_Status", UDBClient.DefColType.COL_LONG, d_status, d_status.Length, l_status,
                "t.C_MacAddr", UDBClient.DefColType.COL_CHAR, d_MacAddr, d_MacAddr.Length, l_macaddr,
                //DVR
                "t.L_DVRID", UDBClient.DefColType.COL_LONG, d_dvrID, d_dvrID.Length, l_dvrID,
                "t.L_Chnl1", UDBClient.DefColType.COL_LONG, d_chnl1, d_chnl1.Length, l_chnl1,
                "t.L_Chnl2", UDBClient.DefColType.COL_LONG, d_chnl2, d_chnl2.Length, l_chnl2,
                //~DVR
                "i.C_ReaderName0", UDBClient.DefColType.COL_VCHAR, d_ReaderName[0], d_ReaderName[0].Length, l_ReaderName[0],
                "i.C_ReaderName1", UDBClient.DefColType.COL_VCHAR, d_ReaderName[1], d_ReaderName[1].Length, l_ReaderName[1],
                "i.C_ReaderName2", UDBClient.DefColType.COL_VCHAR, d_ReaderName[2], d_ReaderName[2].Length, l_ReaderName[2],
                "i.C_ReaderName3", UDBClient.DefColType.COL_VCHAR, d_ReaderName[3], d_ReaderName[3].Length, l_ReaderName[3],
                "i.C_ReaderName4", UDBClient.DefColType.COL_VCHAR, d_ReaderName[4], d_ReaderName[4].Length, l_ReaderName[4],
                "i.C_ReaderName5", UDBClient.DefColType.COL_VCHAR, d_ReaderName[5], d_ReaderName[5].Length, l_ReaderName[5],
                "i.C_ReaderName6", UDBClient.DefColType.COL_VCHAR, d_ReaderName[6], d_ReaderName[6].Length, l_ReaderName[6],
                "i.C_ReaderName7", UDBClient.DefColType.COL_VCHAR, d_ReaderName[7], d_ReaderName[7].Length, l_ReaderName[7],
                "i.C_WiegandName1", UDBClient.DefColType.COL_VCHAR, d_WiegandName[0], d_WiegandName[0].Length, l_WiegandName[0],
                "i.C_WiegandName2", UDBClient.DefColType.COL_VCHAR, d_WiegandName[1], d_WiegandName[1].Length, l_WiegandName[1],
                "i.C_WiegandName3", UDBClient.DefColType.COL_VCHAR, d_WiegandName[2], d_WiegandName[2].Length, l_WiegandName[2],
                "i.C_WiegandName4", UDBClient.DefColType.COL_VCHAR, d_WiegandName[3], d_WiegandName[3].Length, l_WiegandName[3]
                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                Terminal t = new Terminal();
                t.ID = BitConverter.ToInt32(d_id, 0);
                t.Name = Common.GetString(d_name, 0, (int)BitConverter.ToInt32(l_name, 0));
                t.InstallType = BitConverter.ToInt32(d_install, 0);
                t.FnWork = BitConverter.ToInt32(d_fnwork, 0);
                t.FnMeal = BitConverter.ToInt32(d_fnmeal, 0);
                t.FnSchool = BitConverter.ToInt32(d_fnschool, 0);
                t.Version = Common.GetString(d_version, 0, BitConverter.ToInt32(l_version, 0));
                t.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                t.Place = Common.GetString(d_place, 0, BitConverter.ToInt32(l_place, 0));
                t.IPAddr = Common.GetString(d_ipaddr, 0, BitConverter.ToInt32(l_ipaddr, 0));
                t.passback = BitConverter.ToInt32(d_passback, 0);
                t.AreaIn = Common.GetString(d_areain, 0, BitConverter.ToInt32(l_areain, 0));
                t.AreaOut = Common.GetString(d_areaout, 0, BitConverter.ToInt32(l_areaout, 0));
                t.RemoteCtrl = BitConverter.ToInt32(d_remote, 0);
                t.tzUseFlag = BitConverter.ToInt32(d_tzUseFlag, 0);
                t.tzBias = BitConverter.ToInt32(d_tzBias, 0);
                t.tzIndex = BitConverter.ToInt32(d_tzIndex, 0);
                t.tzKeyName = Common.GetString(d_tzKeyName, 0, BitConverter.ToInt32(l_tzKeyName, 0));
                t.Type = BitConverter.ToInt32(d_type, 0);
                t.MacAddr = Common.GetString(d_MacAddr, 0, BitConverter.ToInt32(l_macaddr, 0));
                t.RegDate = Common.GetString(d_regDate, 0, BitConverter.ToInt32(l_regDate, 0));
                t.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                t.SoftPassback = BitConverter.ToInt32(d_softPassback, 0);
                t.Status = BitConverter.ToInt32(d_status, 0);
                // DVR
                t.DVRID = BitConverter.ToInt32(d_dvrID, 0);
                t.DVRChannel1 = BitConverter.ToInt32(d_chnl1, 0);
                t.DVRChannel2 = BitConverter.ToInt32(d_chnl2, 0);

                for (int i = 0; i < Global.MAX_ACU_READER; i++)
                {
                    //t.ReaderName[i] = new string[128];
                    t.ReaderName[i] = Common.GetString(d_ReaderName[i], 0, BitConverter.ToInt32(l_ReaderName[i], 0));
                }
                for (int i = 0; i < 4; i++)
                {
                    //t.ReaderName[i] = new string[128];
                    t.WiegandName[i] = Common.GetString(d_WiegandName[i], 0, BitConverter.ToInt32(l_WiegandName[i], 0));
                }

                return t;
            }
            return null;
        }
        #endregion

        #region 사원 삭제
        public bool DBDeleteEmploye(int id)
        {
            // 단말기 사용자 삭제
            //if(!DBAddCommandDeleteUser(id)) return false; // 왜 있는거지?

            bool bResult = true;
            byte retVal;
            string strQ;

            byte[] d_blacklist = new byte[4];
            int blacklist = 0;
            byte[] dwLen = new byte[4];
            // 블랙리스트인지 아닌지 체크
            strQ = string.Format("where L_ID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQ,
                "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4, dwLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[R:tUser] Fail to get blaclist value for Delete Employe.!!!");
                return false;
            }

            blacklist = BitConverter.ToInt32(d_blacklist, 0);

            retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            strQ = string.Format("where L_ID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("tUser", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tUser] Fail to Delete Employe");
                bResult = false;
            }

            strQ = string.Format("where L_UID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("tEmploye", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tEmploye] Fail to Delete Employe");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserFinger] Fail to Delete Employe");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFace", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserFace] Fail to Delete Employe");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserIris", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserIris] Fail to Delete Employe");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserCard", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserCard] Fail to Delete Employe");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserPicture", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserPicture] Fail to Delete Employe");
                bResult = false;
            }
            strQ = string.Format("where L_UID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iTerminalAdmin] Fail to Delete Employe");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserMobileKey] Fail to Delete Employe");
                bResult = false;
            }

            DeleteAutoDownCommand(JOB.CLASS_EMPLOYE, id); // autodown command

            if (bResult)
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                SocketFunction socFuntion = new SocketFunction();
                if (blacklist == 0) // 일반 사원
                {
                    DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_INFOMATION, LOG.PROC_DELETE, id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    socFuntion.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
                else // 블랙리스트
                {
                    DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_BLACKLIST, LOG.DETAIL_INFOMATION, LOG.PROC_DELETE, id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    socFuntion.BroadcastClientModify(JOB.CLASS_BLACKLIST, JOB.PROC_DELETE, id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
            }
            else
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }

            return bResult;
        }
        #endregion

        #region 방문객 삭제

        public bool DBDeleteVisitor(int id)
        {
            // 단말기 사용자 삭제
            //if (!DBAddCommandDeleteUser(id)) return false;

            bool bResult = true;
            byte retVal;
            string strQ;

            byte[] blacklist = new byte[4];
            byte[] dwLen = new byte[4];
            // 블랙리스트인지 아닌지 체크
            strQ = string.Format("where L_ID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQ,
                "L_Blacklist", UDBClient.DefColType.COL_LONG, blacklist, blacklist.Length, dwLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[R:tUser] Fail to get blaclist value for Delete Employe.!!!");
                return false;
            }

            retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            strQ = string.Format("where L_ID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("tUser", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tUser] Fail to Delete Visitor");
                bResult = false;
            }

            strQ = string.Format("where L_UID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("tVisitor", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tVisitor] Fail to Delete Visitor");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserFinger] Fail to Delete Visitor");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFace", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserFace] Fail to Delete Visitor");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserCard", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserCard] Fail to Delete Visitor");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserPicture", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserPicture] Fail to Delete Visitor");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iUserMobileKey] Fail to Delete Employe");
                bResult = false;
            }

            if (bResult)
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                SocketFunction socFuntion = new SocketFunction();
                if (BitConverter.ToInt32(blacklist, 0) == 0) //일반 방문객
                {
                    DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_VISITOR, LOG.DETAIL_INFOMATION, LOG.PROC_DELETE, id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    socFuntion.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_DELETE, id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
                else // 블랙리스트
                {
                    DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_BLACKLIST, LOG.DETAIL_INFOMATION, LOG.PROC_DELETE, id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    socFuntion.BroadcastClientModify(JOB.CLASS_BLACKLIST, JOB.PROC_DELETE, id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
            }
            else
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }

            return bResult;
        }
        #endregion

        #region 단말기 삭제
        public bool DBDeleteTerminal(int id)
        {
            bool bResult = true;
            byte retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            string strQ;
            strQ = string.Format("where L_ID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("tTerminal", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tTerminal] Fail to Delete Terminal");
                bResult = false;
            }
            // 이미지 형상화 테이블 삭제
            strQ = string.Format("where L_TID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapTerminal", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iMapTerminal] Fail to Delete Terminal");
                bResult = false;
            }

            strQ = string.Format("where L_TID = {0}", id);
            retVal = SocketManager.UDBClient.dbRecordDelete("iACUInfo", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iACUInfo] Fail to Delete Terminal");
                bResult = false;
            }

            DeleteAutoDownCommand(JOB.CLASS_TERMINAL, id); // autodown command

            if (bResult)
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_INFOMATION, LOG.PROC_DELETE, id.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                SocketFunction socFuntion = new SocketFunction();
                socFuntion.BroadcastClientModify(JOB.CLASS_TERMINAL, JOB.PROC_DELETE, id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }

            return bResult;
        }
        #endregion

        #region 로그 정보
        public void DBSaveClientLog(int id, int type, int result, string ip)
        {

            byte[] logonID = BitConverter.GetBytes(id);
            byte[] logType = BitConverter.GetBytes(type);
            byte[] logResult = BitConverter.GetBytes(result);


            string strEventTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            byte[] bEventTime = Encoding.Default.GetBytes(strEventTime);

            byte retVal = SocketManager.UDBClient.dbRecordWrite("tClientLog", 5,
                                 "C_EventTime", UDBClient.DefColType.COL_CHAR, bEventTime, Common.GetLength(bEventTime),
                                 "L_LogonID", UDBClient.DefColType.COL_LONG, logonID, 4,
                                 "L_Type", UDBClient.DefColType.COL_LONG, logType, 4,
                                 "L_Result", UDBClient.DefColType.COL_LONG, logResult, 4,
                                 "C_IPAddr", UDBClient.DefColType.COL_CHAR, ip, Common.GetLength(ip)
                                  );
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:tClintLog] Fail to save Client Log");

            }
        }

        //public bool DBSaveAuditServerLog(int logonID, JOB section, JOB process, string target)
        //{
        //    return DBSaveAuditServerLog(logonID, section, process, target, 0);
        //}

        public bool DBSaveAuditServerLog(int logonID, LOG section, LOG detail, LOG proc, string target, string remark = "")
        {
            string sEventTime = DateTime.Now.ToString("yyyyMMddHHmmss");

            byte retVal = SocketManager.UDBClient.dbRecordWrite(DBTable.tAuditServer, 7,
                            "C_EventTime", UDBClient.DefColType.COL_CHAR, sEventTime, Common.GetLength(sEventTime),
                            "L_LogonID", UDBClient.DefColType.COL_LONG, logonID, 4,
                            "L_Section", UDBClient.DefColType.COL_LONG, (int)section, 4,
                            "L_Detail", UDBClient.DefColType.COL_LONG, (int)detail, 4,
                            "C_Target", UDBClient.DefColType.COL_VCHAR, target, Common.GetLength(target),
                            "L_Process", UDBClient.DefColType.COL_LONG, (int)proc, 4,
                            "C_Remark", UDBClient.DefColType.COL_VCHAR, remark, Common.GetLength(remark)
                            );

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:tAuditServer] Fail to save Audit Log");
                return false;
            }

            return true;
        }

        //public bool DBSaveAuditServerLog(int logonID, JOB section, JOB process, string target, int detail = 0, string remark = "")
        //{
        //    string sEventTime = DateTime.Now.ToString("yyyyMMddHHmmss");

        //    byte retVal = SocketManager.UDBClient.dbRecordWrite(DBTable.tAuditServer, 7,
        //                    "C_EventTime", UDBClient.DefColType.COL_CHAR, sEventTime, Common.GetLength(sEventTime),
        //                    "L_LogonID", UDBClient.DefColType.COL_LONG, logonID, 4,
        //                    "L_Section", UDBClient.DefColType.COL_LONG, (int)section, 4,
        //                    "C_Target", UDBClient.DefColType.COL_VCHAR, target, Common.GetLength(target),
        //                    "L_Process", UDBClient.DefColType.COL_LONG, (int)process, 4,
        //                    "L_Detail", UDBClient.DefColType.COL_LONG, detail, 4,
        //                    "C_Remark", UDBClient.DefColType.COL_VCHAR, remark, Common.GetLength(remark)
        //                    );

        //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        log.Error("[W:tAuditServer] Fail to save Audit Log");
        //        return false;
        //    }

        //    return true;
        //}

        //public bool DBSaveAuditServerLog(long logonID, long section, long process, string target, long detail)
        //{
        //    string sEventTime = DateTime.Now.ToString("yyyyMMddHHmmss");

        //    byte retVal = SocketManager.UDBClient.dbRecordWrite("tAuditServer", 6,
        //                    "C_EventTime", UDBClient.DefColType.COL_CHAR, sEventTime, Common.GetLength(sEventTime),
        //                    "L_LogonID", UDBClient.DefColType.COL_LONG, logonID, 4,
        //                    "L_Section", UDBClient.DefColType.COL_LONG, section, 4,
        //                    "C_Target", UDBClient.DefColType.COL_VCHAR, target, Common.GetLength(target),
        //                    "L_Process", UDBClient.DefColType.COL_LONG, process, 4,
        //                    "L_Detail", UDBClient.DefColType.COL_LONG, detail, 4);

        //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        log.Error("[W:tAuditServer] Fail to save Audit Log");
        //        return false;
        //    }

        //    return true;
        //}

        #endregion

        #region 자동 동기화 정보
        public bool InsertAutoDownList(JOB Target, JOB Process, int id, string AccessGroup, string OffceCode)
        {
            return InsertAutoDownList(SocketManager.UDBClient, Target, Process, id, AccessGroup, OffceCode, false);
        }

        public bool InsertAutoDownList(UDBClient udbClient, JOB Target, JOB Process, int id, string AccessGroup, string OffceCode)
        {
            return InsertAutoDownList(udbClient, Target, Process, id, AccessGroup, OffceCode, false);
        }

        public bool InsertAutoDownList(JOB Target, JOB Process, int id, string AccessGroup, string OffceCode, bool bForce)
        {
            return InsertAutoDownList(SocketManager.UDBClient, Target, Process, id, AccessGroup, OffceCode, false);
        }

        public bool InsertAutoDownList(UDBClient udbClient, JOB Target, JOB Process, int id, string AccessGroup, string OffceCode, bool bForce)
        {
            if (bForce == false && SystemConfig.ServerConfig.Gerneral.autodown == 0) return true; // 강제가 아니면 자동 다운로드 안함.

            bool bResult = true;
            string sRegTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            int nRetryCount = 0;

            int tid = 0;
            int uid = 0;
            if (Target == JOB.CLASS_TERMINAL)
                tid = id;
            if (Target == JOB.CLASS_EMPLOYE)
                uid = id;

            byte retVal = udbClient.dbRecordWrite("tAutoDown", 10,
                                "C_RegTime", UDBClient.DefColType.COL_CHAR, sRegTime, Common.GetLength(sRegTime),
                                "L_CID", UDBClient.DefColType.COL_LONG, SystemConfig.CID, 4,
                                "L_Index", UDBClient.DefColType.COL_LONG, SystemConfig.idxProcess, 4,
                                "L_Target", UDBClient.DefColType.COL_LONG, (int)Target, 4,
                                "L_Process", UDBClient.DefColType.COL_LONG, (int)Process, 4,
                                "L_TID", UDBClient.DefColType.COL_LONG, tid, 4,
                                "L_UID", UDBClient.DefColType.COL_LONG, uid, 4,
                                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, AccessGroup, Common.GetLength(AccessGroup),
                                "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, OffceCode, Common.GetLength(OffceCode),
                                "L_RetryCount", UDBClient.DefColType.COL_LONG, nRetryCount, 4);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:tAutoDown] Fail to insert list.!!!");
                bResult = false;
            }
            SystemConfig.idxProcess++; if (SystemConfig.idxProcess > 99999999) SystemConfig.idxProcess = 1;

            return bResult;
        }

        /// <summary>
        /// 자동 동기화 삭제
        /// </summary>
        /// <param name="Target"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool DeleteAutoDownCommand(JOB Target, int id)
        {
            bool bResult = true;
            byte retVal;
            string strQ = "";

            if (Target == JOB.CLASS_EMPLOYE)
                strQ = string.Format(" where L_UID = {0}", id);
            else if (Target == JOB.CLASS_TERMINAL)
                strQ = string.Format(" where L_TID = {0}", id);

            // tAutoDown Table 삭제
            retVal = SocketManager.UDBClient.dbRecordDelete("tAutoDown", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tAutoDown] Fail to remove auto down.!!!");
                bResult = false;
            }
            // tCommandDown Table 삭제
            retVal = SocketManager.UDBClient.dbRecordDelete("tCommandDown", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tCommandDown] Fail to remove command down.!!!");
                bResult = false;
            }


            return bResult;
        }

        public bool DBChangedInfo(string datetime, int target, int proc, int id, string code)
        {
            return DBChangedInfo(SocketManager.UDBClient, datetime, target, proc, id, code);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time">yyyyMMddHHmmss</param>
        /// <param name="target"></param>
        /// <param name="proc"></param>
        /// <param name="id"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool DBChangedInfo(UDBClient udbClient, string datetime, int target, int proc, int id, string code)
        {
            string sEventTime = DateTime.Now.ToString("yyyyMMddHHmmss");

            byte retVal = udbClient.dbRecordWrite("tChangedInfo", 6,
                            "C_CreateTime", UDBClient.DefColType.COL_CHAR, datetime, Common.GetLength(datetime),
                            "L_Target", UDBClient.DefColType.COL_LONG, target, 4,
                            "L_Procedure", UDBClient.DefColType.COL_LONG, proc, 4,
                            "L_TargetID", UDBClient.DefColType.COL_LONG, id, 4,
                            "C_TargetCode", UDBClient.DefColType.COL_VCHAR, code, Common.GetLength(code),
                            "L_ClientID", UDBClient.DefColType.COL_LONG, SystemConfig.CID, 4
                            );

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:tChangedInfo] Fail to save ChangedInfo");
                return false;
            }

            return true;
        }

        #endregion

        #region 공휴일 정보
        /// <summary>
        /// 공휴일 가져오기
        /// </summary>
        /// <param name="code">코드값</param>
        /// <returns></returns>
        public CodeNames GetiHoliday(string code)
        {
            CodeNames cns = new CodeNames();

            //byte[] d_code = new byte[4];
            byte[] d_day = new byte[4 + 1]; byte[] l_day = new byte[4];
            byte[] d_dayName = new byte[30 + 1]; byte[] l_dayName = new byte[4];
            //byte[] dwLen = new byte[4];

            string query = string.Format("Where C_Code = '{0}'", code);
            byte retVal = SocketManager.UDBClient.dbFetchRead("iHoliday", 2, query,
                //"C_Code", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, dwLen,
                           "C_Holiday", UDBClient.DefColType.COL_VCHAR, d_day, d_day.Length, l_day,
                           "C_DayName", UDBClient.DefColType.COL_VCHAR, d_dayName, d_dayName.Length, l_dayName);
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    CodeName cn = new CodeName();
                    cn.Code = Common.GetString(d_day, 0, BitConverter.ToInt32(l_day, 0));
                    cn.Name = Common.GetString(d_dayName, 0, BitConverter.ToInt32(l_dayName, 0));

                    cns.Add(cn);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iHoliday] Fail to get iHoliday.!!!");
                //bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();

            return cns;
        }
        #endregion

        public byte DBRecordGetNameWithUnique(string tableName, string UniqueID, string name, string where)
        {
            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] len = new byte[4];
            string strQuery, strTemp;

            if (where == null)
            {
                strQuery = string.Format("where C_Unique = '{0}'", UniqueID);
            }
            else
            {
                strQuery = where;
                strTemp = string.Format(" and C_Unique = '{0}'", UniqueID);
                strQuery += strTemp;
            }

            byte retVal = SocketManager.UDBClient.dbRecordRead(tableName, 1, strQuery, "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, len);
            name = Common.GetString(d_name, 0, BitConverter.ToInt32(len, 0));
            return retVal;
        }

        public NecessityFieldConfig GetNecessityField()  // 필수 입력 항목 읽기
        {
            NecessityFieldConfig necessFieldConfig = new NecessityFieldConfig();
            necessFieldConfig.Employee = new NeedsField[SIZE.MAX_FIELD_COUNT];
            necessFieldConfig.Visitor = new NeedsField[SIZE.MAX_FIELD_COUNT];
            necessFieldConfig.Terminal = new NeedsField[SIZE.MAX_FIELD_COUNT];

            // 항목 먼저 선정하고 DB에서 자료읽어 처리함

            int cnt = 0;
            // 사용자 항목 설정
            cnt = 0;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // ID
            necessFieldConfig.Employee[cnt].Default = true; // 필수 항목 
            necessFieldConfig.Employee[cnt].Necessify = true; // 필수 입력
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // Name
            necessFieldConfig.Employee[cnt].Default = true; // 필수 항목
            necessFieldConfig.Employee[cnt].Necessify = true; // 필수 입력
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID); // 사원번호
            necessFieldConfig.Employee[cnt].Default = false; // 필수 항목
            necessFieldConfig.Employee[cnt].Necessify = false; // 필수 항목
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Employee[cnt] = new NeedsField();
            necessFieldConfig.Employee[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS);
            necessFieldConfig.Employee[cnt].Default = false;
            necessFieldConfig.Employee[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.nfCntEmploye = cnt;

            // 방문객 항목 설정
            cnt = 0;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // ID
            necessFieldConfig.Visitor[cnt].Default = true; // 필수 항목 
            necessFieldConfig.Visitor[cnt].Necessify = true; // 필수 입력
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // Name
            necessFieldConfig.Visitor[cnt].Default = true; // 필수 항목
            necessFieldConfig.Visitor[cnt].Necessify = true; // 필수 입력
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID); // 고유번호
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_COMPANY);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_INFO);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_DEPARTMENT);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PERSON);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PURPOSE);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Visitor[cnt] = new NeedsField();
            necessFieldConfig.Visitor[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            necessFieldConfig.Visitor[cnt].Default = false;
            necessFieldConfig.Visitor[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.nfCntVisitor = cnt;

            // 단말기 항목 설정
            cnt = 0;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // ID
            necessFieldConfig.Terminal[cnt].Default = true; // 필수 항목 
            necessFieldConfig.Terminal[cnt].Necessify = true; // 필수 입력
            cnt++;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // Name
            necessFieldConfig.Terminal[cnt].Default = true; // 필수 항목
            necessFieldConfig.Terminal[cnt].Necessify = true; // 필수 입력
            cnt++;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH); // 사업장
            necessFieldConfig.Terminal[cnt].Default = false;
            necessFieldConfig.Terminal[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            necessFieldConfig.Terminal[cnt].Default = false;
            necessFieldConfig.Terminal[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_ENTER);
            necessFieldConfig.Terminal[cnt].Default = false;
            necessFieldConfig.Terminal[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_EXIT);
            necessFieldConfig.Terminal[cnt].Default = false;
            necessFieldConfig.Terminal[cnt].Necessify = false;
            cnt++;
            necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.Terminal[cnt].Title = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_ADMIN);
            necessFieldConfig.Terminal[cnt].Default = false;
            necessFieldConfig.Terminal[cnt].Necessify = false;
            cnt++;
            //necessFieldConfig.Terminal[cnt] = new NeedsField();
            necessFieldConfig.nfCntTerminal = cnt;

            // DB에 저장된거 읽어서 반영시킴
            bool bResult = true;
            byte retVal;

            int nType = 0;
            int nIndex = 0;
            byte[] d_type = new byte[4];
            byte[] d_index = new byte[4];
            byte[] len = new byte[4];

            // 사원정보 필수 입력항목 적용
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iNecessityField", 2, "",
                "L_Type", UDBClient.DefColType.COL_LONG, d_type, 4, len,
                "L_Index", UDBClient.DefColType.COL_LONG, d_index, 4, len);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        nType = BitConverter.ToInt32(d_type, 0);
                        nIndex = BitConverter.ToInt32(d_index, 0);

                        if (nType == 0) // 사용자 정보 항목
                        {
                            if (nIndex < necessFieldConfig.nfCntEmploye)
                                necessFieldConfig.Employee[nIndex].Necessify = true;
                        }
                        else if (nType == 1) // 방문객 정보 항목
                        {
                            if (nIndex < necessFieldConfig.nfCntVisitor)
                                necessFieldConfig.Visitor[nIndex].Necessify = true;
                        }
                        else if (nType == 2) // 단말기 정보 항목
                        {
                            if (nIndex < necessFieldConfig.nfCntTerminal)
                                necessFieldConfig.Terminal[nIndex].Necessify = true;
                        }
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("Fail to get Necessitry Field.!!!");
                    bResult = false;
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            return necessFieldConfig;
        }

        public bool DBCheckConnectServer()
        {
            bool bResult = true;

            byte[] d_cntServer = new byte[4];
            byte[] dwLen = new byte[4];

            byte retVal = SocketManager.UDBClient.dbRecordRead("tConnectServer", 1, "",
                            "COUNT(*)", UDBClient.DefColType.COL_LONG, d_cntServer, 4, dwLen);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                int cntServer = BitConverter.ToInt32(d_cntServer, 0);
                if (cntServer > 1) // 여러개의 서버가 UNIS에 연결된 상태임
                {
                    string strMsg;
                    strMsg = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_OVERCONNECT_SERVER);
                    strMsg += "\r\n===== Server Info(IPAddress : System Name) =====\r\n";

                    string str;
                    byte[] sysAddr = new byte[30]; byte[] l_sysAddr = new byte[4];
                    byte[] sysName = new byte[128]; byte[] l_sysName = new byte[4];

                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("tConnectServer", 2, "",
                            "C_SystemAddr", UDBClient.DefColType.COL_VCHAR, sysAddr, sysAddr.Length, l_sysAddr,
                            "C_SystemName", UDBClient.DefColType.COL_VCHAR, sysName, sysName.Length, l_sysName);
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                str = string.Format("{0} : {1} \r\n", Common.GetString(sysAddr, 0, BitConverter.ToInt32(l_sysAddr, 0)), Common.GetString(sysName, 0, BitConverter.ToInt32(l_sysName, 0)));
                                strMsg += str;
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            log.Error("[FR:tConnectServer] Fail to read Connected Server.!!!");
                            bResult = false;
                        }
                    }
                    finally
                    { SocketManager.UDBClient.dbFetchEnd(); }
                    log.Info(strMsg);
                    bResult = false;
                }
            }
            else // Error
            {
                log.Error("[R:tConnectServer] Fail to get Connected Server Count.!!!");
                bResult = false;
            }
            return bResult;
        }

        public void GetUserList사용안하는메소드(UDBClient udbClient)
        {
            byte[] d_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_accesstype = new byte[4]; byte[] l_accesstype = new byte[4];
            //byte[] d_password = new byte[SIZE.PASSWORD + 1]; byte[] l_password = new byte[4];
            byte[] d_password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_password = new byte[4];
            byte[] d_cardnum = new byte[SIZE.CARDNUM + 1]; byte[] l_cardnum = new byte[4];
            byte[] d_identify = new byte[4]; byte[] l_identify = new byte[4];
            byte[] d_verifylevel = new byte[4]; byte[] l_verifylevel = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_notice = new byte[SIZE.MESSAGE + 1]; byte[] l_notice = new byte[4];
            byte[] d_isnotice = new byte[4]; byte[] l_isnotice = new byte[4];
            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1]; byte[] l_usermsg = new byte[4];
            byte[] d_indexno = new byte[11]; byte[] l_indexno = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
#if _CRYPTO
	        byte[]	d_remotepwd= new byte[129];				byte[] l_remotepwd = new byte[4];
#else
            //char	d_remotepwd[SIZE.REMOTEPWD+1];	byte[] l_remotepwd;
            byte[] d_remotepwd = new byte[64]; byte[] l_remotepwd = new byte[4]; // 암호화 적용을 위한
#endif

            byte[] d_logonlocked = new byte[4]; byte[] l_logonlocked = new byte[4];
            byte[] d_exceptpassback = new byte[4]; byte[] l_exceptpassback = new byte[4];
            byte[] d_Partition = new byte[4]; byte[] l_Partition = new byte[4];
            // Finger Data(textFIR의 BIN Data)
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            // Picture Data(Binary)
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];
            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            // byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];
            byte[] d_loginid1 = new byte[20]; byte[] l_loginid1 = new byte[4];
            //byte[] d_loginid2 = new byte[20]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36]; byte[] l_sipaddr1 = new byte[4];
            //byte[] d_sipaddr2 = new byte[36]; byte[] l_sipaddr2 = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_cardCount = new byte[4]; byte[] l_cardCount = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];


            // Employee infomation
            byte[] d_includeDate = new byte[SIZE.DATEONLY + 1]; byte[] l_includeDate = new byte[4];
            byte[] d_retiredDate = new byte[SIZE.DATEONLY + 1]; byte[] l_retiredDate = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
            byte[] d_address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];
            byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];

            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];
            byte[] d_RegServer = new byte[4]; byte[] l_RegServer = new byte[4];
            byte[] len = new byte[4];

            string str = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID ", Global.USER_EMPLOYE);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                str = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Post = '{1}' or b.C_Post = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }
            //if (SystemConfig.blacklist == 1)  // DB에서는 다 가져오는걸로 분류는 코딩상으로 함
            //{
            //    str += " and a.L_BlackList = 0";
            //}

            int nTotalCount = 0;
            udbClient.dbGetRecordCount("tUser a, tEmploye b", str, ref nTotalCount);

            str += " order by a.L_ID"; // ID 순으로                     

            byte retVal = udbClient.dbFetchRead("tUser a, tEmploye b", 45, str,
            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
            "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
            "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
            "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                //"a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, longSize, l_enablemeta2,            
            "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                //"a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, longSize, l_ringcount2,
            "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                //"a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, (d_loginid2), l_loginid2,
            "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                //"a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, (d_sipaddr2), l_sipaddr2,            
            "a.L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            "a.C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length, l_regdate,
            "a.L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, d_optdatelimit.Length, l_optdatelimit,
            "a.C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length, l_datelimit,
            "a.L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, d_accesstype.Length, l_accesstype,
            "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password,
            "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, d_identify.Length, l_identify,
            "a.L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, d_verifylevel.Length, l_verifylevel,
            "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
            "a.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
            "a.L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, d_isnotice.Length, l_isnotice,
            "a.C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg,
            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
#if _CRYPTO
			"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd,  d_remotepwd.Length, l_remotepwd,
#else
 "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, d_remotepwd.Length, l_remotepwd,
#endif
 "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_logonlocked, d_logonlocked.Length, l_logonlocked,
            "a.C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, d_notice.Length, l_notice,
            "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback,
            "a.L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, d_Partition.Length, l_Partition,
            "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, d_Face1toN.Length, l_Face1toN,
            "a.L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, d_Iris1toN.Length, l_Iris1toN,
            "a.B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_duressfinger, d_duressfinger.Length, l_duressfinger,
            "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue,
            "a.L_RegServer", UDBClient.DefColType.COL_LONG, d_RegServer, d_RegServer.Length, l_RegServer,
                // Employee infomation
            "b.C_IncludeDate", UDBClient.DefColType.COL_VCHAR, d_includeDate, d_includeDate.Length, l_includeDate,
            "b.C_RetiredDate", UDBClient.DefColType.COL_VCHAR, d_retiredDate, d_retiredDate.Length, l_retiredDate,
            "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
            "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, d_staff.Length, l_staff,
            "b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, d_authority.Length, l_authority,
            "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, d_work.Length, l_work,
            "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, d_meal.Length, l_meal,
            "b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, d_money.Length, l_money,
            "b.C_Phone", UDBClient.DefColType.COL_CHAR, d_phone, d_phone.Length, l_phone,
            "b.C_Email", UDBClient.DefColType.COL_CHAR, d_email, d_email.Length, l_email,
            "b.C_Address", UDBClient.DefColType.COL_CHAR, d_address, d_address.Length, l_address,
            "b.C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, d_remark.Length, l_remark
            );

            int nCount = 0;
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = udbClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    User usr = new User();
                    usr.ID = BitConverter.ToInt32(d_id, 0);
                    usr.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    usr.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    usr.Type = BitConverter.ToInt32(d_type, 0);
                    usr.RegDate = Common.GetString(d_regdate, 0, BitConverter.ToInt32(l_regdate, 0));
                    usr.OptDateLimit = BitConverter.ToInt32(d_optdatelimit, 0);
                    usr.DateLimit = Common.GetString(d_datelimit, 0, BitConverter.ToInt32(l_datelimit, 0));
                    usr.AccessType = BitConverter.ToInt32(d_accesstype, 0);
                    usr.Password = Common.GetString(d_password, 0, BitConverter.ToInt32(l_password, 0)).Trim();
                    usr.Identify = BitConverter.ToInt32(d_identify, 0);
                    usr.VerifyLevel = BitConverter.ToInt32(d_verifylevel, 0);
                    usr.AccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                    usr.IsNotice = BitConverter.ToInt32(d_isnotice, 0);
                    usr.Blacklist = BitConverter.ToInt32(d_blacklist, 0);
                    usr.UserMessage = Common.GetString(d_usermsg, 0, BitConverter.ToInt32(l_usermsg, 0));
                    usr.RemotePW = Common.GetString(d_remotepwd, 0, BitConverter.ToInt32(l_remotepwd, 0)).Trim();
                    usr.LogonLocked = BitConverter.ToInt32(d_logonlocked, 0);
                    usr.Notice = Common.GetString(d_notice, 0, BitConverter.ToInt32(l_notice, 0));
                    usr.ExceptPassback = BitConverter.ToInt32(d_exceptpassback, 0);
                    usr.Partition = BitConverter.ToInt32(d_Partition, 0);
                    usr.FaceIdentify = BitConverter.ToInt32(d_Face1toN, 0);
                    usr.IrisIdentify = BitConverter.ToInt32(d_Iris1toN, 0);
                    usr.DuressFinger = (byte[])d_duressfinger.Clone();
                    usr.UserVoip = new UserVoipInfo();
                    usr.UserVoip.Voipused = BitConverter.ToInt32(d_voipused, 0);
                    usr.UserVoip.Dooropen = BitConverter.ToInt32(d_dooropen, 0);
                    usr.UserVoip.Autoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    usr.UserVoip.EnableMeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    //usr.UserVoip.EnableMeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                    usr.UserVoip.Ringcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    usr.UserVoip.Loginid1 = Common.GetString(d_loginid1, 0, BitConverter.ToInt32(l_loginid1, 0));
                    usr.UserVoip.Sipaddr1 = Common.GetString(d_sipaddr1, 0, BitConverter.ToInt32(l_sipaddr1, 0));
                    usr.AuthValue = BitConverter.ToInt32(d_AuthValue, 0);
                    usr.RegServer = BitConverter.ToInt32(d_RegServer, 0);
                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Name);
                        usr.Name = Common.GetString(tmpArr);
                        usr.Name = usr.Name.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Unique);
                        usr.Unique = Common.GetString(tmpArr);
                        usr.Unique = usr.Unique.Replace("\0", "");
                        // 단말기 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.Password);
                        usr.Password = Common.GetString(tmpArr);
                        usr.Password = usr.Password.Replace("\0", "");
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, usr.RemotePW);
                        usr.RemotePW = Common.GetString(tmpArr);
                        usr.RemotePW = usr.RemotePW.Replace("\0", "");
                    }
                    SystemConfig.UserInfo.Add(usr);

                    // Employee information
                    Employee emp = new Employee();
                    emp.ID = BitConverter.ToInt32(d_id, 0);
                    emp.IncludeDate = Common.GetString(d_includeDate, 0, BitConverter.ToInt32(l_includeDate, 0));
                    emp.RetiredDate = Common.GetString(d_retiredDate, 0, BitConverter.ToInt32(l_retiredDate, 0));
                    emp.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    emp.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                    emp.Staff = Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0));
                    emp.Authority = Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0));
                    emp.Work = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                    emp.Meal = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                    emp.Money = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                    emp.Phone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    emp.Email = Common.GetString(d_email, 0, BitConverter.ToInt32(l_email, 0));
                    emp.Address = Common.GetString(d_address, 0, BitConverter.ToInt32(l_address, 0));
                    emp.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                    SystemConfig.EmployeeInfo.Add(emp);

                    nCount++;
                    if (onUpdateMsg != null) onUpdateMsg("TDS_USER_INFO", nCount, nTotalCount);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to get User List.!!!");
                //bResult = false;
            }
            udbClient.dbFetchEnd();
        }



    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum MainClassType : int
    {
        Logon = 0,
        Main,
        Monitor,
        Terminal,
        Employee,
        Visitor,
        Blacklist,
        Access,
        Location,
        TimeAndAttendance,
        Meal,
        SiteMap,
        Exit,
        Envirenment,
        SubMenu,
        Temp

    }

    public enum SubClassType : int
    {
        None = 0,
        /// <summary>
        /// 추가
        /// </summary>
        Add,
        /// <summary>
        /// 수정
        /// </summary>
        Modify,
        /// <summary>
        /// 삭제
        /// </summary>
        Delete,

        // ----------------------------- 단말기 관리 -----------------------------
        /// <summary>
        /// 펌웨어 전송
        /// </summary>
        SendFirmware,
        /// <summary>
        /// 단말기 옵션 설정
        /// </summary>
        TerminalOption,
        /// <summary>
        /// 단말기 관리자 지정
        /// </summary>
        TerminalAdmin,
        /// <summary>
        /// 사용자 파일 전송
        /// </summary>
        SendUserFile,

        // ----------------------------- 사원 관리 -----------------------------
        /// <summary>
        /// 사용자 단말기로 전송
        /// </summary>
        SendUserToTerminal,
        /// <summary>
        /// 단말기 사용자 관리
        /// </summary>
        TerminalUserMgr,
        /// <summary>
        /// 모바일키 발급 관리
        /// </summary>
        MobileKeyIssueManagements,
        /// <summary>
        /// 인증 수단 조회
        /// </summary>
        SearchUserAuthType,

        // ----------------------------- 블랙리스트 -----------------------------
        /// <summary>
        /// 블랙리스트 다운로드
        /// </summary>
        BlacklistDownload,

        // ----------------------------- 출입통제 관리 -----------------------------
        /// <summary>
        /// 타임존 추가
        /// </summary>
        TimeZone,
        /// <summary>
        /// 출입시간 추가
        /// </summary>
        AccessTime,
        /// <summary>
        /// 출입구역 추가
        /// </summary>
        AccessArea,
        /// <summary>
        /// 출입그룹 추가
        /// </summary>
        AccessGroup,
        /// <summary>
        /// 단말로 전송
        /// </summary>
        SendAccessToTerminal,
        /// <summary>
        /// 출입통제 마법사
        /// </summary>
        AccessWizard,

        // ----------------------------- 위치 형상화 -----------------------------
        /// <summary>
        /// 단말기 위치 설정
        /// </summary>
        TerminalLocation,
        /// <summary>
        /// 도면 위치 설정
        /// </summary>
        MapLocation,

        SearchEventLog,
        /// <summary>
        /// 위치 형상화 마법사
        /// </summary>
        WizardMap,

        // ----------------------------- 근태 -----------------------------
        /// <summary>
        /// 근무 시간 등록
        /// </summary>
        RegWorkShift,
        /// <summary>
        /// 근무 형태 등록
        /// </summary>
        RegWorkType,
        /// <summary>
        /// 사원 근태 지정
        /// </summary>
        SetEmployeeWork,
        /// <summary>
        /// 근태 지급액 등록
        /// </summary>
        RegPayMoney,
        /// <summary>
        /// 근태 설정 마법사
        /// </summary>
        WizardWork,
        /// <summary>
        /// 특별 근무 지정
        /// </summary>
        SpecialShift,
        /// <summary>
        /// 사원 근태 처리
        /// </summary>
        ProcEmpWork,
        /// <summary>
        /// 근태 결과 수정
        /// </summary>
        ModWorkResult,
        //ModifyWorkResult,
        /// <summary>
        /// 기간별 근태 조회
        /// </summary>
        SearchPeriodResult,
        /// <summary>
        /// 개인별 근태 조회
        /// </summary>
        SearchPersonResult,
        /// <summary>
        /// 근무 현황 조회
        /// </summary>
        WorkState,
        /// <summary>
        /// 제외 기록 조회
        /// </summary>
        ExceptResult,
        /// <summary>
        /// 근태 집계 처리
        /// </summary>
        ProcWorkSummary,
        /// <summary>
        /// 근태 집계 수정
        /// </summary>
        ModWorkSummary,
        /// <summary>
        /// 기간별 집계 조회
        /// </summary>
        SearchPeriodSummary,
        /// <summary>
        /// 개인별 집계 조회
        /// </summary>
        SearchPersonSummary,
        /// <summary>
        /// 근태 결과 전송
        /// </summary>
        SendResult,
        SearchWeekResult,

        // ----------------------------- 식수 -----------------------------
        /// <summary>
        /// 식수 기록 조회
        /// </summary>
        SearchMealHistory,
        /// <summary>
        /// 부서별 식수 조회
        /// </summary>
        SearchDeptMeal,
        /// <summary>
        /// 개인별 식수 조회
        /// </summary>
        SearchPersonMeal,
        /// <summary>
        /// 식수 설정 마법사
        /// </summary>
        WizardMeal,
        /// <summary>
        /// 끼니 코드 
        /// </summary>
        SetMealCode,
        /// <summary>
        /// 식수 코드
        /// </summary>
        SetMealsCode,
        /// <summary>
        /// 식당가 설정
        /// </summary>
        SetMealPay,


        // ----------------------------- 메뉴 -----------------------------
        CompanyInfo,
        HolidayInfo,
        AntiPassbackInfo,
        UserBatch,
        ExportToUser,
        ImportUser,
        ImportLog,
        InOutBoard,        
        ResetEmergency,
        SetLockdown,
        ReleaseLockdown,
        DoorOpen,
        DoorUnlock,
        DoorLock,
        SendToNotice,
        AccessGroupSchedule,
        CardLayout,
        CardIssue,
        ChangeMasterPwd,
        ServerControl,
        SearchLogData,
        SearchLogData1,
        SearchLogData2,
        ExportAthenLog,
        ImportAthenLog,
        SearchUserData,
        RegAuthority,
        WiegandFormat,        
        DVRSetting,
        MobileKey,
        SearchTerminalData,
        // ----------------------------- 도움말 -----------------------------
        Info,
        Help,
        SetEnvirenment,
    }
}

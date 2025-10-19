using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum DBTable
    {
        tConfig,
        tMailConfig,
        tConnectServer,
        tStatusCheck,
        cOffice,
        cPost,
        cStaff,
        tOraganization,
        cHoliday,
        iHoliday,
        cAuthority,
        tTerminal,
        iTerminalAdmin,
        tUser,
        iUserFinger,
        iUserCard,
        iUserPicture,
        iUserFace,
        iUserIris,
        iUserMobileKey,
        tEmploye,
        tVisitor,
        tVisited,
        
        iCantTerminal,
        cTimeZone,
        iTimeZone,
        cAccessTime,
        cAccessArea,
        cAccessGroup,
        iAccessCroup,
        tAccessShiftSchedule,
        iExceptArea,
        iAcceptTime,
        cPassback,
        iPassback,
        tWiegand,
        iCardInfo,
        iCardLayout,
        tEnter,
        tAutoDown,
        tCommandDown,
        tAuditServer,
        tAuditTerminal,
        tTerminalStateLog,
        tTerminalLog,
        tClientLog,
        cChangeInfo,
        tAccessGroupShift,
        tPWConfig,
        tPasswdHistory,
        tLogonHistory,
        tSynchUser,

        // Talbes for Time & Attendence
        wWorkConfig,
        wWorkShift,
        tWorkType,
        wSpecialShift,
        tMoney,
        wExceptRecord,
        wWorkResult,
        wWorkSummary,

        // Table for Meal Management
        /// <summary>
        /// 식수 사용 기록
        /// </summary>
        tMealEnter,
        /// <summary>
        /// 식단가
        /// </summary>
        iMealPay,
        /// <summary>
        /// 식수 코드
        /// </summary>
        tMealType,
        /// <summary>
        /// 끼니 코드
        /// </summary>
        iMeal,
        /// <summary>
        /// 식수 코드, 끼니 코드 매칭 테이블
        /// </summary>
        tMealInfo,

    }
}

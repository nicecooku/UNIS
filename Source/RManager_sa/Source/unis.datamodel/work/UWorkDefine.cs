using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class UWorkDefine
    {
        public const short WPERR_NONE = 0;
        public const short WPERR_MEMORY = 1;
        public const short WPERR_DATABASE = 2;

        public const string TDS_ERR_MEMORY = "System Memory Error.!!!";

        // 근태 Time Event Define

        /// <summary>
        /// 출근
        /// </summary>
        public const ushort WE_ENTER1 = 11;
        /// <summary>
        /// 퇴근
        /// </summary>
        public const ushort WE_ENTER2 = 12;	
        /// <summary>
        /// 일반
        /// </summary>
        public const ushort WE_ENTER3 = 13;
	    /// <summary>
        /// 외출
	    /// </summary>
        public const ushort WE_ENTER4 = 14;
        /// <summary>
        /// 귀사
        /// </summary>
        public const ushort WE_ENTER5 = 15;	
        /// <summary>
        /// 전날 퇴근시간
        /// </summary>
        public const ushort WE_PREVOUT = 20;	
        /// <summary>
        /// 메인구간 출근시각
        /// </summary>
        public const ushort WE_WORKIN = 21;	
        /// <summary>
        /// 메인구간 퇴근시각
        /// </summary>
        public const ushort WE_WORKOUT = 22;	
        /// <summary>
        /// 전체 출퇴근 구간 시작
        /// </summary>
        public const ushort WE_RANGETIME1 = 31;
        /// <summary>
        /// 전체 출퇴근 구간 종료
        /// </summary>
        public const ushort WE_RANGETIME2 = 32;
        /// <summary>
        /// 기록 제외구간(외출) 시작
        /// </summary>
        public const ushort WE_EXCEPT_EXIT_TM1 = 51;
        /// <summary>
        /// 기록 제외구간(외출) 종료
        /// </summary>
        public const ushort WE_EXCEPT_EXIT_TM2 = 52;
	    /// <summary>
        /// 기록 제외구간(중퇴) 시작
	    /// </summary>
        public const ushort WE_EXCEPT_MOUT_TM1 = 53;
        /// <summary>
        /// 기록 제외구간(중퇴) 종료
        /// </summary>
        public const ushort WE_EXCEPT_MOUT_TM2 = 54;	
        /// <summary>
        /// 제 1 고정 제외시간 시작
        /// </summary>
        public const ushort WE_EXCEPT1TM1 = 60;
        /// <summary>
        /// 제 1 고정 제외시간 종료
        /// </summary>
        public const ushort WE_EXCEPT1TM2 = 61;
        /// <summary>
        /// 제 2 고정 제외시간 시작
        /// </summary>
        public const ushort WE_EXCEPT2TM1 = 62;
        /// <summary>
        /// 제 2 고정 제외시간 종료
        /// </summary>
        public const ushort WE_EXCEPT2TM2 = 63;	
        /// <summary>
        /// 제 3 고정 제외시간 시작
        /// </summary>
        public const ushort WE_EXCEPT3TM1 = 64;	
        /// <summary>
        /// 제 3 고정 제외시간 종료
        /// </summary>
        public const ushort WE_EXCEPT3TM2 = 65;	
        /// <summary>
        /// 제 4 고정 제외시간 시작
        /// </summary>
        public const ushort WE_EXCEPT4TM1 = 66;	
        /// <summary>
        /// 제 4 고정 제외시간 종료
        /// </summary>
        public const ushort WE_EXCEPT4TM2 = 67;	
        /// <summary>
        /// 제 5 고정 제외시간 시작
        /// </summary>
        public const ushort WE_EXCEPT5TM1 = 68;	
        /// <summary>
        /// 제 5 고정 제외시간 종료
        /// </summary>
        public const ushort WE_EXCEPT5TM2 = 69;	
        /// <summary>
        /// 1 Shift 시작
        /// </summary>
        public const ushort WE_SHIFT1TM1 = 71;	
        /// <summary>
        /// 1 Shift 종료
        /// </summary>
        public const ushort WE_SHIFT1TM2 = 72;	
        /// <summary>
        /// 2 Shift 시작
        /// </summary>
        public const ushort WE_SHIFT2TM1 = 73;	
        /// <summary>
        /// 2 Shift 종료
        /// </summary>
        public const ushort WE_SHIFT2TM2 = 74;	
        /// <summary>
        /// 3 Shift 시작
        /// </summary>
        public const ushort WE_SHIFT3TM1 = 75;	
        /// <summary>
        /// 3 Shift 종료
        /// </summary>
        public const ushort WE_SHIFT3TM2 = 76;	
        /// <summary>
        /// 4 Shift 시작
        /// </summary>
        public const ushort WE_SHIFT4TM1 = 77;	
        /// <summary>
        /// 4 Shift 종료
        /// </summary>
        public const ushort WE_SHIFT4TM2 = 78;	
        /// <summary>
        /// 5 Shift 시작
        /// </summary>
        public const ushort WE_SHIFT5TM1 = 79;	
        /// <summary>
        /// 5 Shift 종료
        /// </summary>
        public const ushort WE_SHIFT5TM2 = 80;	

        /// <summary>
        /// 구간내 출근시각
        /// </summary>
        public const ushort WE_RANGE_IN = 23;
        /// <summary>
        /// 구간내 퇴근시각
        /// </summary>
        public const ushort WE_RANGE_OUT = 24;
	    /// <summary>
        ///  구간 시작
	    /// </summary>
        public const ushort WE_RANGE_TM1 = 81;
        /// <summary>
        /// 구간 종료
        /// </summary>
        public const ushort WE_RANGE_TM2 = 82;
	    /// <summary>
        /// Shift 시작
	    /// </summary>
        public const ushort WE_SHIFT_TM1 = 91;
        /// <summary>
        /// Shift 종료
        /// </summary>
        public const ushort WE_SHIFT_TM2 = 92;

    }
}

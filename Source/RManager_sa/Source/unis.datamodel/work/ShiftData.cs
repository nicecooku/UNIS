using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class ShiftData
    {
        /// <summary>
        /// 출퇴근 인증 모드
        /// (0:출퇴근 모드 구분없음, 1 : 출퇴근 모드 구분함)
        /// </summary>
        public int InOutMode { get; set; }
        /// <summary>
        /// 일일 근태 처리 시작 시각
        /// </summary>
        public int RangeTime1 { get; set; }
        /// <summary>
        /// 일일 근태 처리 종료 시각
        /// </summary>
        public int RangeTime2 { get; set; }
        /// <summary>
        /// 결근시 무시함(0:결근 처리함, 1:무시함-휴일에 적용)
        /// </summary>
        public int IgnoreAbsent { get; set; }
        /// <summary>
        /// 다중 출퇴근 구간 적용 유무(0:미적용, 1:적용)
        /// </summary>
        public int MultiRange { get; set; }
        /// <summary>
        /// 지각 체크 시각(-1:없음, 0~4320)
        /// </summary>
        public int LateTime { get; set; }
        /// <summary>
        /// 조퇴 체크 시각(-1:없음, 0~4320)
        /// </summary>
        public int LackTime { get; set; }
        /// <summary>
        /// 출근기록 자동생성(-1:생성없음, 0~4320:삽입시각)
        /// </summary>
        public int AutoInTime { get; set; }
        /// <summary>
        /// 퇴근기록 자동생성(-1:생성없음, 0~4320:삽입시각)
        /// </summary>
        public int AutoOutTime { get; set; }
        /// <summary>
        /// Range 1 구간적용 시작시각(-1:미사용)
        /// </summary>
        public int Range1TM1 { get; set; }
        /// <summary>
        /// Range 1 구간적용 종료시각(-1:미사용)
        /// </summary>
        public int Range1TM2 { get; set; }
        public int Range2TM1 { get; set; }
        public int Range2TM2 { get; set; }
        public int Range3TM1 { get; set; }
        public int Range3TM2 { get; set; }
        public int Range4TM1 { get; set; }
        public int Range4TM2 { get; set; }
        /// <summary>
        /// 외출시간 근무제외(0:제외없음, 1:제외함)
        /// </summary>
        public int ExceptExit { get; set; }
        /// <summary>
        /// 외출 후 복귀 모드(0:모든 모드 적용, 1:복귀 모드만 적용)
        /// </summary>
        public int ExceptRtnMode { get; set; }
        /// <summary>
        /// 중퇴시간 근무제외(0:제외없음, 1:제외함)
        /// </summary>
        public int ExceptOut { get; set; }
        /// <summary>
        /// 중퇴 후 출근 모드(0:모든 모드 적용, 1:출근 모드만 적용)
        /// </summary>
        public int ExceptInMode { get; set; }
        /// <summary>
        /// 고정 제외시간 1 시작시각(-1:미사용)
        /// </summary>
        public int Except1TM1 { get; set; }
        /// <summary>
        /// 고정 제외시간 1 종료시각(-1:미사용)
        /// </summary>
        public int Except1TM2 { get; set; }
        public int Except2TM1 { get; set; }
        public int Except2TM2 { get; set; }
        public int Except3TM1 { get; set; }
        public int Except3TM2 { get; set; }
        public int Except4TM1 { get; set; }
        public int Except4TM2 { get; set; }
        public int Except5TM1 { get; set; }
        public int Except5TM2 { get; set; }

        public ShiftDetail SF1 { get; set; }
        public ShiftDetail SF2 { get; set; }
        public ShiftDetail SF3 { get; set; }
        public ShiftDetail SF4 { get; set; }
        public ShiftDetail SF5 { get; set; }

        public ShiftData()
        {
            SF1 = new ShiftDetail();
            SF2 = new ShiftDetail();
            SF3 = new ShiftDetail();
            SF4 = new ShiftDetail();
            SF5 = new ShiftDetail();
        }
    }

    public class ShiftDetail
    {
        /// <summary>
        /// 근무시간 종류(* 근무시간 종류 상세 참조)
        /// </summary>
        public int Work { get; set; }
        /// <summary>
        /// 설정 조건(* 근무시간 설정 상세설명 참조)
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 설정 시각 1
        /// </summary>
        public int Time1 { get; set; }
        /// <summary>
        /// 설정 시각 2
        /// </summary>
        public int Time2 { get; set; }
        /// <summary>
        /// 다중 출근 적용 범위(0:전체, 1~3:적용 다중출근)
        /// </summary>
        public int Range { get; set; }
        /// <summary>
        /// 구간 종료시 퇴근처리(0:처리없음, 1:자동처리)
        /// * 다중 출근 사용시만 유효
        /// </summary>
        public int AutoOut { get; set; }
        /// <summary>
        /// 시간 산정 단위(* 시간 산정 상세 참조)
        /// </summary>
        public int Unit { get; set; }
        /// <summary>
        /// 최소 인증 시간(0:기본) *분단위
        /// </summary>
        public int Min { get; set; }
        /// <summary>
        /// 최대 인증 시간(9999:기본) *분단위
        /// </summary>
        public int Max { get; set; }
        /// <summary>
        /// 할증 비율(%)
        /// </summary>
        public int Rate { get; set; }
    }
}

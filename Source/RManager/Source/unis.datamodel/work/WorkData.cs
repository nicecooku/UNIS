using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class WorkData
    {
        /// <summary>
        /// 근무일 적용 시작일(YYYYMMDD) 
        /// * 요일별 설정시 고정일자 부여
        /// </summary>
        public string BasicDay { get; set; }
        /// <summary>
        /// 근무일 회전일수(1..30)
        /// </summary>
        public int SpinCount { get; set; }
        /// <summary>
        /// 일일 근무코드(2 * 30일)
        /// </summary>
        public string ShiftCode { get; set; }
        /// <summary>
        /// 공휴일 코드(‘****’:미지정)
        /// </summary>
        public string HoliCode { get; set; }
        /// <summary>
        /// 공휴일 적용할 근무일 코드(‘** : 미지정)
        /// </summary>
        public string HoliShift { get; set; }

        /// <summary>
        /// 기본 근무 근태 처리 시 상세 설정
        /// </summary>
        public WorkTimeDetail WT1 { get; set; }
        /// <summary>
        /// 조기 근무 근태 처리 시 상세 설정
        /// </summary>
        public WorkTimeDetail WT2 { get; set; }
        /// <summary>
        /// 연장 근무 근태 처리 시 상세 설정
        /// </summary>
        public WorkTimeDetail WT3 { get; set; }
        /// <summary>
        /// 야간 근무 근태 처리 시 상세 설정
        /// </summary>
        public WorkTimeDetail WT4 { get; set; }
        /// <summary>
        /// 휴일 근무 근태 처리 시 상세 설정
        /// </summary>
        public WorkTimeDetail WT5 { get; set; }
        /// <summary>
        /// 초과 근무 근태 처리 시 상세 설정
        /// </summary>
        public WorkTimeDetail WT6 { get; set; }

        /// <summary>
        /// 기본 근무 집계 처리 시 상세 설정
        /// </summary>
        public SumTimeDetail ST1 { get; set; }
        /// <summary>
        /// 조기 근무 집계 처리 시 상세 설정
        /// </summary>
        public SumTimeDetail ST2 { get; set; }
        /// <summary>
        /// 연장 근무 집계 처리 시 상세 설정
        /// </summary>
        public SumTimeDetail ST3 { get; set; }
        /// <summary>
        /// 야간 근무 집계 처리 시 상세 설정
        /// </summary>
        public SumTimeDetail ST4 { get; set; }
        /// <summary>
        /// 휴일 근무 집계 처리 시 상세 설정
        /// </summary>
        public SumTimeDetail ST5 { get; set; }
        /// <summary>
        /// 초과 근무 집계 처리 시 상세 설정
        /// </summary>
        public SumTimeDetail ST6 { get; set; }

        public WorkData Clone()
        {
            WorkData wd = new WorkData();
            wd.BasicDay = this.BasicDay;
            wd.SpinCount = this.SpinCount;
            wd.ShiftCode = this.ShiftCode;
            wd.HoliCode = this.HoliCode;
            wd.HoliShift = this.HoliShift;

            wd.WT1 = this.WT1.Clone();
            wd.WT2 = this.WT2.Clone();
            wd.WT3 = this.WT3.Clone();
            wd.WT4 = this.WT4.Clone();
            wd.WT5 = this.WT5.Clone();
            wd.WT6 = this.WT6.Clone();

            wd.ST1 = this.ST1.Clone();
            wd.ST2 = this.ST2.Clone();
            wd.ST3 = this.ST3.Clone();
            wd.ST4 = this.ST4.Clone();
            wd.ST5 = this.ST5.Clone();
            wd.ST6 = this.ST6.Clone();

            return wd;
        }
    }

    public class WorkTimeDetail
    {
        /// <summary>
        /// 근무 시간 산정 단위(* 시간 산정 상세 참조)
        /// </summary>
        public int Unit { get; set; }
        /// <summary>
        /// 근무 시간에 추가되는 시간(분)
        /// </summary>
        public int AddTime { get; set; }
        /// <summary>
        /// 근무 추가조건 최소 시간(분)
        /// </summary>
        public int AddCondi { get; set; }
        /// <summary>
        /// 근무 시간에 공제되는 시간(분)
        /// </summary>
        public int DelTime { get; set; }
        /// <summary>
        /// 근무 공제조건 최소 시간(분)
        /// </summary>
        public int DelCondi { get; set; }
        /// <summary>
        /// 근무 최소 인증 시간(0:기본) *분단위
        /// </summary>
        public int Min { get; set; }
        /// <summary>
        /// 근무 최대 인증 시간(9999:기본) *분단위
        /// </summary>
        public int Max { get; set; }
        /// <summary>
        /// 근무 할증 비율(%)
        /// </summary>
        public int Rate { get; set; }

        public WorkTimeDetail Clone()
        {
            WorkTimeDetail wtd = new WorkTimeDetail();
            wtd.Unit = this.Unit;
            wtd.AddTime = this.AddTime;
            wtd.AddCondi = this.AddCondi;
            wtd.DelTime = this.DelTime;
            wtd.DelCondi = this.DelCondi;
            wtd.Min = this.Min;
            wtd.Max = this.Max;
            wtd.Rate = this.Rate;
            return wtd;
        }
    }

    public class SumTimeDetail
    {
        /// <summary>
        /// 근무 집계시 추가되는 근무 시간(분)
        /// </summary>
        public int AddTime { get; set; }
        /// <summary>
        /// 근무 집계시 추가되는 최소 근무 일수(0~365)
        /// </summary>
        public int AddCondi { get; set; }
        /// <summary>
        /// 근무 집계시 공제되는 근무 시간(분)
        /// </summary>
        public int DelTime { get; set; }
        /// <summary>
        /// 근무 집계시 공제되는 최소 근무 일수(0~365)
        /// </summary>
        public int DelCondi { get; set; }
        /// <summary>
        /// 근무 집계시 최소 인증 시간
        /// </summary>
        public int Min { get; set; }
        /// <summary>
        /// 근무 집계시 최대 인증 시간
        /// </summary>
        public int Max { get; set; }
        /// <summary>
        /// 근무 집계결과 타 근무시간에 합산(0~6)
        /// </summary>
        public int Trans { get; set; }

        public SumTimeDetail Clone()
        {
            SumTimeDetail std = new SumTimeDetail();

            std.AddTime = this.AddTime;
            std.AddCondi = this.AddCondi;
            std.DelTime = this.DelTime;
            std.DelCondi = this.DelCondi;
            std.Min = this.Min;
            std.Max = this.Max;
            std.Trans = this.Trans;

            return std;
        }
    }
}

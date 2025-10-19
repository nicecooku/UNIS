using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class MoneyInfo
    { 
        /// <summary>
        /// 지급 단위(0:시간급, 1:30분급, 2:15분급, 3:10분급, 4:1분급)
        /// </summary>
        public int PayUnit { get; set; }
        /// <summary>
        /// 제 1 근무시간 지급금액(기본근무)
        /// </summary>
        public Double WT1 { get; set; }
        /// <summary>
        /// 제 2 근무시간 지급금액(조기근무)
        /// </summary>
        public Double WT2 { get; set; }
        /// <summary>
        /// 제 3 근무시간 지급금액(연장근무)
        /// </summary>
        public Double WT3 { get; set; }
        /// <summary>
        /// 제 4 근무시간 지급금액(야간근무)
        /// </summary>
        public Double WT4 { get; set; }
        /// <summary>
        /// 제 5 근무시간 지급금액(휴일근무)
        /// </summary>
        public Double WT5 { get; set; }
        /// <summary>
        /// 제 6 근무시간 지급금액(초과근무)
        /// </summary>
        public Double WT6 { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class WorkResult
    {
        public int uid { get; set; }
        public string name { get; set; }
        public string unique { get; set; }
        public string dInclude { get; set; }
        public string dRetired { get; set; }
        public string cOffice { get; set; }
        public string nOffice { get; set; }
        public string cPost { get; set; }
        public string nPost { get; set; }
        public string cStaff { get; set; }
        public string nStaff { get; set; }
        public string workDate { get; set; }
        public string cShift { get; set; }
        public string nShift { get; set; }
        public int complete { get; set; } // 근태처리 완성여부(0:완성, 1:미완성)
        public int workState { get; set; }	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
        public int multiRange { get; set; } // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
        public int intime { get; set; }
        public int outtime { get; set; } // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
        public int latetime { get; set; }
        public int lacktime { get; set; }

        public int[] wtin { get; set; }
        public int[] wtout { get; set; }
        public int[] wtlate { get; set; }
        public int[] wtlack { get; set; }
        public int[] wttime { get; set; }

        public double paymoney { get; set; }
        public int fmodify { get; set; }
        public string remark { get; set; }

        public WorkResult()
        {
            wtin = new int[6];
            wtout = new int[6];
            wtlate = new int[6];
            wtlack = new int[6];
            wttime = new int[6];
        }
    }
}

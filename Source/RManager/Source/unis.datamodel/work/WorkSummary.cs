using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class WorkSummary
    {
        public int uid;
        public string name { get; set; }
        public string unique { get; set; }
        public string cOffice { get; set; }
        public string nOffice { get; set; }
        public string cPost { get; set; }
        public string nPost { get; set; }
        public string cStaff { get; set; }
        public string nStaff { get; set; }
        public string cWork { get; set; }
        public string nWork { get; set; }
        public string sumDate { get; set; }
        public string period1 { get; set; }
        public string period2 { get; set; }
        public int latetime { get; set; }
        public int lacktime { get; set; }
        public int st1late { get; set; }
        public int st1lack { get; set; }
        public int st1time { get; set; }
        public int st2late { get; set; }
        public int st2lack { get; set; }
        public int st2time { get; set; }
        public int st3late { get; set; }
        public int st3lack { get; set; }
        public int st3time { get; set; }
        public int st4late { get; set; }
        public int st4lack { get; set; }
        public int st4time { get; set; }
        public int st5late { get; set; }
        public int st5lack { get; set; }
        public int st5time { get; set; }
        public int st6late { get; set; }
        public int st6lack { get; set; }
        public int st6time { get; set; }
        public double paymoney { get; set; }
        public int fmodify { get; set; }
        public string remark { get; set; }
    }
}

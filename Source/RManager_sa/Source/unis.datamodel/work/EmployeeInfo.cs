using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class EmployeeInfo
    {
        public int uid { get; set; }
        public string name { get; set; }
        public string unique { get; set; }
        public string dInclude { get; set; }// 입사일
        public string dRetired { get; set; }// 퇴사일
        public string cOffice { get; set; }
        public string nOffice { get; set; }
        public string cPost { get; set; }
        public string nPost { get; set; }
        public string cStaff { get; set; }
        public string nStaff { get; set; }
        public string cWork { get; set; }
        public string nWork { get; set; }
        public string cMoney { get; set; }
    }
}

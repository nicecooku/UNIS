using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class ExceptRecord
    {
        public int uid;
        public string name;//[SIZE_NAME+1];
        public string unique;//[SIZE_UNIQUEID+1];
        public string dInclude;//[SIZE_DATEONLY+1]; // 입사일
        public string dRetired;//[SIZE_DATEONLY+1]; // 퇴사일
        public string cOffice;//[SIZE_OFFICE_CODE+1];
        public string nOffice;//[SIZE_NAME+1];
        public string cPost;//[SIZE_POST_CODE+1];
        public string nPost;//[SIZE_NAME+1];
        public string cStaff;//[SIZE_STAFF_CODE+1];
        public string nStaff;//[SIZE_NAME+1];
        public string workDate;//[SIZE_DATEONLY+1];
        public string cShift;//[SIZE_CODE2+1];
        public string nShift;//[SIZE_NAME+1];
        public int excepttype;
        public int excepttm1, excepttm2, excepttime;
    }
}

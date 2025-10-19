using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace unis.datamodel
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class HolidayInfo
    {
        public int HoliCount { get; set; }
             
        /// <summary>
        /// 공휴일은 , 로 구분하여 나눠짐
        /// </summary>
        public string Holiday { get; set; }
        
    }
}

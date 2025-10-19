using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace unis.datamodel
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class stDefContent
    {
        //public char[] strTitle = new char[100];    //항목 명칭
        /// <summary>
        /// 항목 명칭
        /// </summary>
        public string strTitle;    
        /// <summary>
        /// 기본 컬럼 사이즈
        /// </summary>
        public byte nColSize;      
        /// <summary>
        /// 기본위치
        /// </summary>
        public byte nDefIndex;    
        /// <summary>
        /// 출력사용 Flag(0:미사용, 1:사용, 2: 필수항목)
        /// </summary>
        public byte fOutput;

        public bool bEditable;
    }
}

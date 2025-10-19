using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum SocketType: short
    {
        /// <summary>
        /// 동기 방식
        /// </summary>
        SyncSocket =0,
        /// <summary>
        /// 비동기 방식 (구현 덜됨)
        /// </summary>
        AsyncSocket
    }
}

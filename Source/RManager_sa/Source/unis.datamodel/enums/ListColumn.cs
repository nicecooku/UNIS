using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel.enums
{
    /// <summary>
    /// 인증결과 리스트 컬럼
    /// </summary>
    public enum LogAuthResultColumn: int
    {
        Check = 0,
        Date,
        Time,
        TerminalID,
        UserID,
        UserName,
        Unique,
        Office,
        Class,
        Mode,
        Type,
        CardSerial,
        Result,
        Property,
        ExternalDevice,
        Coordinate,

    }
}

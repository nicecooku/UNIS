using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum TerminalStatusIcon
    {
        None = 0,
        Select,
        /// <summary>
        /// 단절
        /// </summary>
        Disconnect,
        /// <summary>
        /// 연결
        /// </summary>
        Connect,
        /// <summary>
        /// 잠김
        /// </summary>
        TLock,
        /// <summary>
        /// 폐쇄
        /// </summary>
        Shutdown,
        /// <summary>
        /// 열림
        /// </summary>
        Open,
        /// <summary>
        /// 닫힘
        /// </summary>
        Close,
        /// <summary>
        /// 해정
        /// </summary>
        Unlock,
        /// <summary>
        /// 방치
        /// </summary>
        NotClose,
        /// <summary>
        /// 침입
        /// </summary>
        DoorPick,
        /// <summary>
        /// 장애
        /// </summary>
        LockError,
        /// <summary>
        /// 분리
        /// </summary>
        Cover,
        /// <summary>
        /// 신호
        /// </summary>
        Check,
        /// <summary>
        /// 화재
        /// </summary>
        Fire,
        /// <summary>
        /// 패닉
        /// </summary>
        Panic,
        /// <summary>
        /// 비상
        /// </summary>
        Crisis
    }
}

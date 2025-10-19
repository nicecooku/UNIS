using System;
using System.Net;
using System.Text;
using unis.datamodel;
using System.Net.Sockets;
using System.Collections;
using unis.socket.client;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using unis.common;
using System.Threading;
using System.Diagnostics;
//using static unis.socket.DBFunction;
//using unis.socket;

namespace unis.socket.client
{
    public class UDBClient : MySocket
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("database");
        private LogManager log = new common.LogManager(LogType.Database);

        private readonly object syncLock = new object();
        private readonly object _syncSend = new object();
        private readonly object _syncReceived = new object();

        ManualResetEvent m_ManualRsEvt = new ManualResetEvent(true);

        /// <summary>
        /// UDB Name
        /// </summary>
        private string UDB_Name;
        /// <summary>
        /// ODBC 등록상태 ==> 0:미확인(확인필요), 1:등록확인(Entry에 있음), 2:미등록확인(Entry에 없음) * 최초 1회만 체크함
        /// </summary>
        public Int32 regState;
        /// <summary>
        /// 서버 연결상태 (F:단절, T:연결)
        /// </summary>
        public bool fConnSvr;
        /// <summary>
        /// DB 상태(F:비정상=>재접속필요, T:정상)
        /// </summary>
        public bool fStateDB;
        /// <summary>
        /// 0:Unknown, 1:Access, 2:MSSQL, 3:Oracle, 4:UNISQL
        /// </summary>
        public Int32 dbType;
        public byte errType;

        public string odbcName;
        public string errCode;

        private const int WAIT_TIMEOUT = 60000 * 5;

        private static bool m_isProcessing;
        private readonly object _csSyncLock = new object();
        /// <summary>
        /// 현재 DB 처리중인가?
        /// </summary>
        public bool IsProcessing
        {
            get { lock (_csSyncLock) { return m_isProcessing; } }
            set { lock (_csSyncLock) { m_isProcessing = value; } }
        }

        public struct ParamData
        {
            public byte type;      // Param Item Type
            public Int32 len;      // Param Item Type
            public byte[] data;    // Param Item Type
        }
        public struct PacketItem
        {
            public byte type; // Packet Type
            public ArrayList paramList;
        }
        public struct ColumnInfo
        {
            public byte type;
            public int size;
            public object pBuf;
            //public IntPtr pLen;
            public byte[] pLen;
        }

        public PacketItem spi = new PacketItem(); // Send Packet Item
        public PacketItem rpi = new PacketItem(); // recv Packet Item

        /// <summary>
        /// Column List
        /// </summary>
        ArrayList m_colList = new ArrayList();
        //ArrayList m_bindList = new ArrayList();


        string strMsgFold;

        // 데이타 베이스 종류
        public enum DefDB
        {
            DB_UNKNOWN = 0,
            DB_ACCESS = 1,
            DB_MSSQL = 2,
            DB_ORACLE = 3,
            DB_UNISQL = 4
        }

        public enum DefParamType
        {
            PMT_NORMAL = 0x00,	// Not Use(None Error Setting)
            PMT_STRING = 0x11,
            PMT_VALUE1 = 0x12,	// 1Byte Value(char, byte)
            PMT_VALUE2 = 0x13,	// 2Byte Value(short)
            PMT_VALUE4 = 0x14,	// 4Byte Value(int, long) 
            PMT_COLTYPE = 0x20,
            PMT_COLDATA = 0x21,
            PMT_COLITEM = 0x22,
            PMT_ERRORSYS = 0x91,
            PMT_ERRORSOCK = 0x92,
            PMT_ERRORDB = 0x93,
            PMT_ERRORETC = 0x94,
            PMT_ERRORCMD = 0x95
        }

        public enum DefRsp : byte
        {
            RSP_OK = 0,
            RSP_NODATA = 1,
            RSP_ERROR = 0x99
        }
        // 프로토콜 Command 정의
        public enum DefCmd
        {
            CMD_SVRCONNECT = 0x01,
            CMD_ODBCGETSOURCE = 0x11,
            CMD_ODBCSETENTRY = 0x12,
            CMD_CONNECTOPT = 0x20,
            CMD_DBCONNECT = 0x21,
            CMD_DISCONNECT = 0x22,
            CMD_SETTRANSACTMODE = 0x23,	// 독립 odbc는 에러남
            CMD_RECORDREAD = 0x31,
            CMD_RECORDWRITE = 0x32,
            CMD_RECORDUPDATE = 0x33,
            CMD_RECORDDELETE = 0x34,
            CMD_FETCHREAD = 0x35,
            CMD_FETCHGET = 0x36,
            CMD_FETCHWRITE = 0x37,
            CMD_FETCHPUT = 0x38,
            CMD_FETCHEND = 0x39,
            CMD_GETRECORDCOUNT = 0x50,
            CMD_GETFIELDLENGTH = 0x51,
            CMD_FETCHBINDCOL = 0x52,
            CMD_CALLPROCDIRECT = 0x61,
            CMD_CALLPROCBINDING = 0x62,
            CMD_EXECUTEQUERY = 0x90,
            CMD_EXECUTETRANSACT = 0x91,	// 독립 odbc는 에러남
            CMD_BACKUPDB = 0x92,
            CMD_GETMDBPATH = 0x93,	// mdb의 경우만 처리됨(단 connect 상태에서 처리됨)
            CMD_TESTFUNC = 0x99
        }
        // Define Column Type
        public enum DefColType
        {
            COL_CHAR = 0x01,
            COL_VCHAR = 0x02,
            COL_LVCHAR = 0x03,
            COL_BINARY = 0x04,
            COL_VBINARY = 0x05,
            COL_LVBINARY = 0x06,
            COL_BYTE = 0x07,
            COL_SHORT = 0x08,
            COL_LONG = 0x09,
            COL_DOUBLE = 0x10,
            COL_TIMESTAMP = 0x11
        }

        public enum DefEndTran
        {
            SQL_AUTOCOMMIT_OFF = 0,
            SQL_AUTOCOMMIT_ON,
            SQL_AUTOCOMMIT_DEFAULT = 0
        }
        public enum DefAutoCommit
        {
            SQL_COMMIT = 0,
            SQL_ROLLBACK
        }

        public enum TransacMode : int
        {
            SQL_AUTOCOMMIT_OFF = 0,
            SQL_AUTOCOMMIT_ON = 1,

            /* SQLEndTran() options */
            SQL_COMMIT = 0,
            SQL_ROLLBACK = 1
        }

        // Define Error Code(PMT_ERRORETC)
        public const string ERR_MUTEX = "MUTEX";
        public string ERR_REGKEY = "REGKY";
        public string ERR_THREAD = "THRED";
        public string ERR_TIMEOUT = "TMOUT";
        public string ERR_FORMAT = "ERFMT";
        public string ERR_SETENTRY = "ESENT";
        public string ERR_MEMORY = "OFMEM";
        public string ERR_RECONNECT = "RECON";
        public string ERR_SOCKFAIL = "SFAIL";
        public string ERR_SOCKCLOSED = "SCLSD";
        public string ERR_SENDFAIL = "SNDFL";
        public string ERR_SENDTIMEOUT = "SNDTO";
        public string ERR_RECVCLOSED = "RCVCL";
        public string ERR_RECVFAIL = "RCVFL";
        public string ERR_RECVTIMEOUT = "RCVTO";
        public string ERR_MISMATCHHEAD = "MISHD";
        public string ERR_ALLOCHENV = "AHENV";
        public string ERR_ALLOCHDBC = "AHDBC";
        public string ERR_ALLOCSTMT = "ASTMT";
        public string ERR_DBCONNECT = "DBCON";
        public string ERR_DBLHDBC = "DHDBC";
        public string ERR_DBLSTMT = "DSTMT";
        public string ERR_DBSTATE = "DBSTE";
        public string ERR_NONEHDBC = "NHDBC";
        public string ERR_NONESTMT = "NSTMT";
        public string ERR_COMMAND = "ERCMD";
        public string ERR_NOSOURCE = "NOSRC";
        public string ERR_UNKNOWNDB = "UNKDB";
        public string ERR_NOACCESSDB = "NOMDB";
        public string ERR_ERRORFILE = "ERRFL";
        public string ERR_ERRORCOMPACT = "ERRCP";
        public string ERR_COMPACTRECONN = "CPRCN";
        public string ERR_ISOLATETRANS = "ISTRS";
        public string ERR_DBTYPE = "ERTYP";
        public string ERR_CMDFETCH = "ERFET"; // Fetch 에러 Fetch 중에 다른 커맨드 수행시 발생
        public string ERR_CMDMISMATCH = "RSPMM"; // 수신 커맨드 Mismatch

        int RECV_TIMEOUT = 180000;	// 기본 180초(3분) Recv 타임아웃
        int MAX_SOCKETBUFSIZE = 21000;	// Buffer Size

        /*
        protected string _GetLastErrorCode()
        {
            string str;
            int err = m_So
        }
        */

        public UDBClient(string name)
        {
            UDB_Name = name;

            strMsgFold = "C:\\";
            odbcName = "";
            regState = 0;
            fConnSvr = false;
            fStateDB = false;

            spi.paramList = new ArrayList();
            rpi.paramList = new ArrayList();

        }
        ~UDBClient()
        {
            //_RemoveParamList(spi);
            //_RemoveParamList(rpi);
            //_RemoveParamList(spi);
            odbcName = "";
            //if (fConnSvr) Close();


        }

        // 유틸리티 함수
        /*
        // byte arrary --> byte arrary
        public void memcpy(byte[] dest, int destIdx, byte[] source, int sourceIdx, int len)
        {
            if (dest.Length < len)
                Buffer.BlockCopy(source, sourceIdx, dest, destIdx, dest.Length);
            else
                Buffer.BlockCopy(source, sourceIdx, dest, destIdx, len);
        }

        // byte arrary --> int16
        public void memcpy(ref short dest, byte[] source, int idx)
        {
            dest = BitConverter.ToInt16(source, idx);
        }

        // byte arrary --> int32
        public void memcpy(ref int dest, byte[] source, int idx)
        {
            dest = (int)BitConverter.ToInt32(source, idx);
        }

        // byte arrary --> int64
        public void memcpy(ref double dest, byte[] source, int idx)
        {
            dest = (int)BitConverter.ToInt64(source, idx);
        }

        // Int --> byte arrary
        public void memcpy(byte[] dest, int idx, int source)
        {
            IntPtr tmp = (IntPtr)source;
            Marshal.WriteIntPtr(dest, idx, tmp);
        }

        public void memcpy(byte[] dest, int dstIdx, object src, int srcIdx, int len)
        {
            if (src is string)
            {
                byte[] temp = Common.GetBytes((string)src);
                //Buffer.BlockCopy(temp, 0, dest, dstIdx, temp.Length);
                if (temp.Length <= 0) len = 0;
                else if (temp.Length != len)
                {
                    if (dest.Length > temp.Length) len = temp.Length;
                    else if (dest.Length < temp.Length) len = dest.Length;
                }
                Buffer.BlockCopy(temp, 0, dest, dstIdx, len);

            }
            else if (src is int)
            {
                IntPtr tmp = (IntPtr)(int)src;
                Marshal.WriteIntPtr(dest, dstIdx, tmp);
            }
            else if (src is double)
            {
                IntPtr tmp = (IntPtr)(double)src;
                Marshal.WriteIntPtr(dest, dstIdx, tmp);
            }
            else if (src is Array)
            {
                Buffer.BlockCopy((byte[])src, srcIdx, dest, dstIdx, len);
            }
        }

        // A count of the bytes
        public int GetLength(object obj)
        {
            byte[] target = null;

            if (obj is string)
            {
                target = Common.GetBytes((string)obj);
            }
            else if (obj is char)
            {
                return 1;
            }
            else if (obj is Array)
            {
                target = (byte[])obj;
            }
            else if (obj is int)
            {
                return sizeof(int);
            }
            else if (obj is Int16)
            {
                return sizeof(Int16);
            }
            else if (obj is Int64)
            {
                return sizeof(Int64);
            }

            return target.Length;
        }
        */

        public byte GetErrorCode(ref string code)
        {
            code = errCode;
            return errType;
        }

        public byte svrConnect(string ip, int port, ref string version)
        {
            lock (syncLock)
            {
                byte retVal;

                if (fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_RECONNECT;
                    return (byte)DefRsp.RSP_ERROR;
                }

                fConnSvr = false;
                if (!Create())
                {
                    errType = (byte)DefParamType.PMT_ERRORSOCK;
                    //errCode = _GetLastErrorCode();
                    return (byte)DefRsp.RSP_ERROR;
                }

                // Recv TimeOut 지정
                int nRecvTimeout = RECV_TIMEOUT;
                m_Socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, nRecvTimeout);

                if (!Connect(ip, port))
                {
                    errType = (byte)DefParamType.PMT_ERRORSOCK;
                    //errCode = _GetLastErrorCode();
                    Close();
                    return (byte)DefRsp.RSP_ERROR;

                }

                // Send & Recv Packet
                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_SVRCONNECT;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                if (retVal == (byte)DefRsp.RSP_OK)
                {
                    log.Info(string.Format("UDB Socket Connection! IP:{0}, Port:{1}", ip, port));

                    fConnSvr = true;
                    retVal = rpi.type;
                    // Get Version
                    foreach (ParamData ppd in rpi.paramList)
                    {
                        version = Common.GetString(ppd.data, 0, ppd.len);
                    }
                }
                spi.paramList.Clear();
                rpi.paramList.Clear();
                /*
                _RemoveParamList(&spi);
                _RemoveParamList(&rpi);

                LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
                */
                return retVal;
            }
        }

        public byte svrDisconnect()
        {
            lock (syncLock)
            {
                Close();
                fConnSvr = false;
                fStateDB = false;
                log.Info(string.Format("Database Socket Close! - {0}", UDB_Name));

            }
            return (byte)DefRsp.RSP_OK;
        }

        public byte dbGetsource(string on, string ou, string op, ref string Desp)
        {
            byte retVal;

            lock (syncLock)
            {
                odbcName = on;
                if (!fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_SOCKCLOSED;
                    return (byte)DefRsp.RSP_ERROR;
                }
                regState = 0; // 미확인

                // Make Packet Data
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(on), on);
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(ou), ou);
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(op), op);

                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_ODBCGETSOURCE;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;
                if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                if (retVal == (byte)DefRsp.RSP_OK)
                {
                    regState = 1; // 등록확인
                    // Parsing Column Data
                    int idx = 0;
                    foreach (ParamData ppd in rpi.paramList)
                    {
                        if (idx == 0)
                        {
                            if (ppd.len == 4)
                            {
                                Common.memcpy(ref dbType, ppd.data, 0);
                            }

                        }
                        else
                        {
                            Desp = Common.GetString(ppd.data, 0, ppd.data.Length);
                            break;
                        }
                        idx++;

                    }
                }
                else
                {
                    regState = 2; // 미등록확인
                    dbType = (int)DefDB.DB_UNKNOWN;
                }
                spi.paramList.Clear();
                rpi.paramList.Clear();

                //_RemoveParamList(&spi);
                //_RemoveParamList(&rpi);
                //LeaveCriticalSection(&m_cs);                
            }
            return retVal;
        }
        public byte dbSetEntry(string dsn, int dbType, string path, string file)
        {
            byte retVal;

            lock (syncLock)
            {
                if (!fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_SOCKCLOSED;
                    return (byte)DefRsp.RSP_ERROR;
                }

                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(dsn), dsn);
                _AddParamList(spi, (byte)DefParamType.PMT_VALUE4, 4, dbType);
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(path), path);
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(file), file);

                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_ODBCSETENTRY;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;
                if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                if (retVal == (byte)DefRsp.RSP_OK) regState = 1; // 등록확인

                spi.paramList.Clear();
                rpi.paramList.Clear();

                //_RemoveParamList(&spi);
                //_RemoveParamList(&rpi);                
            }
            return retVal;
        }

        public byte dbConnectOption(int fIsolate, int param2, int param3)
        {
            byte retVal;
            lock (syncLock)
            {
                if (!fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_SOCKCLOSED;
                    return (byte)DefRsp.RSP_ERROR;
                }
                _AddParamList(spi, (byte)DefParamType.PMT_VALUE4, 4, fIsolate);
                _AddParamList(spi, (byte)DefParamType.PMT_VALUE4, 4, param2);
                _AddParamList(spi, (byte)DefParamType.PMT_VALUE4, 4, param3);

                // Send & Recv Packet
                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_CONNECTOPT;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                spi.paramList.Clear();
                rpi.paramList.Clear();

                //_RemoveParamList(&spi);
                //_RemoveParamList(&rpi);

            }
            return (byte)retVal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="on">Database Name</param>
        /// <param name="ou">User ID</param>
        /// <param name="op">Password</param>
        /// <returns>0:Ok, else:Error Type</returns>
        public byte dbConnect(string on, string ou, string op)
        {
            byte retVal;

            lock (syncLock)
            {
                if (!fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_SOCKCLOSED;
                    return (byte)DefRsp.RSP_ERROR;
                }

                // Make Packet Data
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(on), on);
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(ou), ou);
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(op), op);

                // Send & Recv Packet
                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_DBCONNECT;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;
                if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                if (retVal == (byte)DefRsp.RSP_OK)
                {
                    fStateDB = true;
                    log.Info(string.Format("Database Connection! UDB:{0} Database:{1}", UDB_Name, on));
                }

                spi.paramList.Clear();
                rpi.paramList.Clear();
                //_RemoveParamList(&spi);
                //_RemoveParamList(&rpi);

            }
            return retVal;
        }

        public byte dbDisconnect()
        {
            byte retVal;

            lock (syncLock)
            {
                if (!fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_SOCKCLOSED;
                    return (byte)DefRsp.RSP_ERROR;
                }
                fStateDB = false;

                // Send & Recv Packet
                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_DISCONNECT;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;
                if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                spi.paramList.Clear();
                rpi.paramList.Clear();
                //_RemoveParamList(&spi);
                //_RemoveParamList(&rpi);
            }

            return retVal;
        }

        public byte dbRecordRead(DBTable tName, int count, string wq, params object[] args)
        {
            return dbRecordRead(tName.ToString(), count, wq, args);
        }

        public byte dbRecordRead(string tName, int count, string wq, params object[] args)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;
            byte retVal = 0;

            if (!fConnSvr)
            {
                errType = (byte)DefParamType.PMT_ERRORETC;
                errCode = ERR_SOCKCLOSED;

                m_ManualRsEvt.Set();
                m_isProcessing = false;
                return (byte)DefRsp.RSP_ERROR;
            }

            if (count <= 0)
            {
                errType = (byte)DefParamType.PMT_ERRORETC;
                errCode = ERR_FORMAT;

                m_ManualRsEvt.Set();
                m_isProcessing = false;
                return (byte)DefRsp.RSP_ERROR;
            }

            try
            {
                lock (syncLock)
                {
                    string query = "select ";
                    string colName;
                    int idx = 0;
                    int col = 0;
                    byte[] colBuffer = new byte[4096];
                    int colLen = 0;

                    for (int i = 0; i < count; i++)
                    {
                        ColumnInfo pci = new ColumnInfo();
                        pci.pLen = new byte[4];
                        colName = args[col++].ToString();   // char*
                        int type = (int)args[col++];        // byte
                        pci.type = (byte)type;
                        pci.pBuf = args[col++];             // void*
                        pci.size = (int)args[col++];        // int  


                        //pci.pLen = (IntPtr)args[col++];     // long*
                        pci.pLen = (byte[])args[col++];     // long*
                        query += colName;

                        colBuffer[colLen] = pci.type; colLen += 1;
                        Common.memcpy(colBuffer, colLen, pci.size); colLen += 4;
                        m_colList.Add(pci);
                        idx++;
                        if (idx >= count) break;
                        query += ", "; // Insert separate;
                    }

                    string tStr = " from " + tName + " " + wq;
                    query += tStr;

                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);
                    _AddParamList(spi, (byte)DefParamType.PMT_COLTYPE, colLen, colBuffer);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_RECORDREAD;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK)
                    {
                        retVal = rpi.type;
                        if (retVal == (byte)DefRsp.RSP_OK)
                        {
                            // Parsing Column Data
                            if (rpi.paramList == null || rpi.paramList.Count == 0)
                            {
                                return (int)DefRsp.RSP_NODATA;
                            }
                            ParamData ppd = (ParamData)rpi.paramList[0];
                            idx = 0;
                            for (int i = 0; i < m_colList.Count; i++)
                            {
                                ColumnInfo pci = (ColumnInfo)m_colList[i];

                                if (pci.pBuf is string)
                                {

                                }
                                byte[] temp = (byte[])pci.pBuf;
                                //byte[] source = ppd.data;

                                Common.memcpy(pci.pLen, 0, ppd.data, idx, 4); idx += 4;

                                int len = 0;
                                Common.memcpy(ref len, pci.pLen, 0);
                                Common.memcpy(temp, 0, ppd.data, idx, (int)len); idx += len;

                                // COL_CHAR, COL_VCHAR, COL_LVCHAR 타입은 String으로 간주 Null Terminate처리함.
                                // 단 Buffer Size > data Length 경우만 처리함.
                                if (pci.type == (byte)DefColType.COL_CHAR || pci.type == (byte)DefColType.COL_VCHAR || pci.type == (byte)DefColType.COL_LVCHAR)
                                {
                                    if (pci.size > len) temp[len] = 0;// ((char*)pci->pBuf)[*pci->pLen] = NULL;
                                }
                            }

                        }
                    }
                    /*
                        //_RemoveColumnList(colList);
                        //_RemoveParamList(&spi);
                        //_RemoveParamList(&rpi);                
                     * */
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }
            return retVal;
        }

        public byte dbFetchRead(DBTable tName, int count, string wq, params object[] args)
        {
            return dbFetchRead(tName.ToString(), count, wq, args);
        }

        public byte dbFetchRead(string tName, int count, string wq, params object[] args)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();


            m_isProcessing = true;

            byte retVal = 0;

            if (!fConnSvr)
            {
                errType = (byte)DefParamType.PMT_ERRORETC;
                errCode = ERR_SOCKCLOSED;

                m_ManualRsEvt.Set();
                m_isProcessing = false;
                return (byte)DefRsp.RSP_ERROR;
            }

            if (count <= 0)
            {
                errType = (byte)DefParamType.PMT_ERRORETC;
                errCode = ERR_FORMAT;

                m_ManualRsEvt.Set();
                m_isProcessing = false;
                return (byte)DefRsp.RSP_ERROR;
            }

            try
            {
                lock (syncLock)
                {
                    string query = "select ";
                    string colName;
                    int idx = 0;
                    int col = 0;
                    byte[] colBuffer = new byte[4096];
                    int colLen = 0;

                    for (int i = 0; i < count; i++)
                    {
                        ColumnInfo pci = new ColumnInfo();
                        pci.pLen = new byte[4];
                        colName = args[col++].ToString();   // char*
                        int type = (int)args[col++];        // byte
                        pci.type = (byte)type;
                        pci.pBuf = args[col++];             // void*
                        pci.size = (int)args[col++];        // int
                        //pci.pLen = (IntPtr)args[col++];     // long*
                        pci.pLen = (byte[])args[col++];     // long*
                        query += colName;

                        colBuffer[colLen] = pci.type; colLen += 1;
                        Common.memcpy(colBuffer, colLen, pci.size); colLen += 4;
                        m_colList.Add(pci);
                        idx++;
                        if (idx >= count) break;
                        query += ", "; // Insert separate;
                    }

                    string tStr = " from " + tName + " " + wq;
                    query += tStr;

                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);
                    _AddParamList(spi, (byte)DefParamType.PMT_COLTYPE, colLen, colBuffer);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_FETCHREAD;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                    //_RemoveColumnList(colList);
                    //_RemoveParamList(&spi);
                    //_RemoveParamList(&rpi);       
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                spi.paramList.Clear();
                rpi.paramList.Clear();
            }

            return retVal;
        }



        public byte dbFetchGet()
        {
            byte retVal = 0;

            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }
                    // Create Packet Item
                    // Send & Recv Packet      
                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_FETCHGET;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK)
                    {
                        retVal = rpi.type;
                        if (retVal == (byte)DefRsp.RSP_OK)
                        {
                            // Parsing Column Data
                            ParamData ppd = (ParamData)rpi.paramList[0];
                            int idx = 0;

                            for (int i = 0; i < m_colList.Count; i++)
                            {
                                ColumnInfo pci = (ColumnInfo)m_colList[i];                              

                                byte[] temp = (byte[])pci.pBuf;
                                //byte[] source = ppd.data;
                                if (ppd.data.Length < idx + 4) break;
                                Common.memcpy(pci.pLen, 0, ppd.data, idx, 4);
                                idx += 4;

                                int len = 0;
                                Common.memcpy(ref len, pci.pLen, 0);

                                Common.memcpy(temp, 0, ppd.data, idx, (int)len);
                                idx += len;

                                // COL_CHAR, COL_VCHAR, COL_LVCHAR 타입은 String으로 간주 Null Terminate처리함.
                                // 단 Buffer Size > data Length 경우만 처리함.
                                if (pci.type == (byte)DefColType.COL_CHAR || pci.type == (byte)DefColType.COL_VCHAR || pci.type == (byte)DefColType.COL_LVCHAR)
                                {
                                    if (pci.size > len)
                                        temp[len] = 0;// ((char*)pci->pBuf)[*pci->pLen] = NULL;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                spi.paramList.Clear();
                rpi.paramList.Clear();
            }
            return retVal;
        }

        /*
        public byte dbFetchGet(ref unis.socket.DBFunction.UNISDB_USER_COLUMN user)
        {
            byte retVal = 0;

            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }
                    // Create Packet Item
                    // Send & Recv Packet      
                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_FETCHGET;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK)
                    {
                        retVal = rpi.type;
                        if (retVal == (byte)DefRsp.RSP_OK)
                        {
                            // Parsing Column Data
                            ParamData ppd = (ParamData)rpi.paramList[0];
                            int idx = 0;
                            
                            byte[] bytefoo = new byte[Marshal.SizeOf(user)];

                            int arrayIndex = 0;
                            for (int i = 0; i < m_colList.Count; i++)
                            {                           
                                ColumnInfo pci = (ColumnInfo)m_colList[i];
                                byte[] temp = (byte[])pci.pBuf;

                                if (ppd.data.Length < idx + 4) break;
                                Common.memcpy(pci.pLen, 0, ppd.data, idx, 4);
                                //idx += 4;
                                                                
                                int len = 0;
                                Common.memcpy(ref len, pci.pLen, 0);
                                
                                switch ( i )
                                {
                                    case 0:
                                        Common.memcpy(bytefoo, arrayIndex, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 1:
                                        //user.Name = new char[len];
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int), ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 2:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.USER_NAME + 1 , ppd.data, idx, 4); //77
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4 , ppd.data, idx, (int)len); //81
                                        //user.unique = new char[len];
                                        break;
                                    case 3:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.USER_UNIQUEID + 1, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 4:
                                    case 5:
                                    case 6:
                                    case 7:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int), ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 8:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.loginid1 = new char[len];
                                        break;
                                    case 9:
                                        Common.memcpy(bytefoo, arrayIndex += 20 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.sipaddr1 = new char[len];
                                        break;
                                    case 10:
                                        Common.memcpy(bytefoo, arrayIndex += 36 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 11:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.regdate = new char[len];
                                        break;
                                    case 12:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.DATETIME + 1, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 13:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.datelimit = new char[len];
                                        break;
                                    case 14:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.PERIOD + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 15:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.password = new char[len];
                                        break;
                                    case 16:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.CRYPTO_64 + 1, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;                                        
                                    case 17:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int), ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 18:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.accessgroup = new char[len];
                                        break;
                                    case 19:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.CODE4 + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.passbackstatus = new char[len];
                                        break;
                                    case 20:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.CODE4 + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 21:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int), ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.usermsg = new char[len];
                                        break;
                                    case 22:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.MESSAGE + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 23:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.remotepwd = new char[len];
                                        break;
                                    case 24: //LogonLocked
                                        Common.memcpy(bytefoo, arrayIndex += 64, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 25: // Notice
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.notice = new char[len];
                                        break;
                                    case 26: //ExceptPassback                    
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.MESSAGE + 1, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 27: // Partition
                                    case 28: // FaceIdentify
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int), ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 29: //Office
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int) , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.office = new char[len];
                                        break;
                                    case 30: 
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.OFFICE_CODE + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.post = new char[len];
                                        break;
                                    case 31:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.POST_CODE + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.target = new char[len];
                                        break;
                                    case 32:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.TARGET + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.goal = new char[len];
                                        break;
                                    case 33:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.GOAL + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.company = new char[len];
                                        break;
                                    case 34:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.COMPANY + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.info = new char[len];
                                        break;
                                    case 35:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.INFO + 1, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.phone = new char[len];
                                        break;
                                    case 36:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.PHONE + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.email = new char[len];
                                        break;
                                    case 37:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.EMAIL + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.address = new char[len];
                                        break;
                                    case 38:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.ADDRESS + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.remark = new char[len];
                                        break;
                                    case 39:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.REMARK + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                    case 40:
                                        Common.memcpy(bytefoo, arrayIndex += sizeof(int),  ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.textfir = new byte[len];
                                        break;
                                    case 41:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.FINGER + 1, ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        //user.faceA = new byte[len];
                                        break;
                                    case 42:
                                        Common.memcpy(bytefoo, arrayIndex += SIZE.FACE + 1 , ppd.data, idx, 4);
                                        idx += 4;
                                        Common.memcpy(bytefoo, arrayIndex += 4, ppd.data, idx, (int)len);
                                        break;
                                }

                                //Common.memcpy(temp, 0, ppd.data, idx, (int)len);
                                idx += len;

                            }

                            user = Common.ByteArraytoStruct<unis.socket.DBFunction.UNISDB_USER_COLUMN>(bytefoo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                spi.paramList.Clear();
                rpi.paramList.Clear();
            }
            return retVal;
        }
        */

        public byte dbFetchEnd()
        {
            byte retVal = 0;

            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;
                        spi.paramList.Clear();
                        rpi.paramList.Clear();
                        m_colList.Clear();

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_FETCHEND;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;
                }

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                spi.paramList.Clear();
                rpi.paramList.Clear();
                m_colList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }
            return retVal;
        }

        public byte dbRecordWrite(DBTable tName, int count, params object[] args)
        {
            return dbRecordWrite(tName.ToString(), count, args);
        }

        public byte dbRecordWrite(string tName, int count, params object[] args)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();
            m_isProcessing = true;

            byte retVal = 0;

            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    if (count <= 0)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_FORMAT;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    string query = "insert into " + tName + "(";
                    string colName;
                    int idx = 0;
                    int col = 0;
                    //byte[] colBuffer = new byte[4096]; // kyc
                    byte[] colBuffer = new byte[0]; // kyc
                    int colLen = 0;

                    for (int i = 0; i < count; i++)
                    {
                        ColumnInfo pci = new ColumnInfo();
                        pci.pLen = new byte[4];
                        colName = args[col++].ToString();   // char*
                        int type = (int)args[col++];        // byte
                        pci.type = (byte)type;
                        pci.pBuf = args[col++];             // void*
                        pci.size = (int)args[col++];        // int
                        query += colName;

                        if (colBuffer.Length == 0) // kyc
                            colBuffer = new byte[5 + pci.size];
                        else
                            Array.Resize<byte>(ref colBuffer, colLen + 5 + pci.size);

                        // Make Column Data
                        colBuffer[colLen] = pci.type; colLen += 1;
                        Common.memcpy(colBuffer, colLen, pci.size); colLen += 4;
                        Common.memcpy(colBuffer, colLen, pci.pBuf, 0, pci.size); colLen += pci.size;

                        m_colList.Add(pci);
                        idx++;
                        if (idx >= count) break;
                        query += ", "; // Insert separate;
                    }

                    query += ") values (";
                    for (idx = 1; idx < count; idx++) query += "?, ";
                    query += "?)";

                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);
                    _AddParamList(spi, (byte)DefParamType.PMT_COLTYPE, colLen, colBuffer);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_RECORDWRITE;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;


                    //_RemoveColumnList(colList);
                    //_RemoveParamList(&spi);
                    //_RemoveParamList(&rpi);           
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }

            return retVal;
        }

        public byte dbFetchWrite(string tName, int count, params object[] args)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;
            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    if (count <= 0)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_FORMAT;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    string query = "insert into " + tName + "(";
                    string colName;
                    int idx = 0;
                    int col = 0;
                    byte[] colBuffer = new byte[4096];
                    int colLen = 0;

                    for (int i = 0; i < count; i++)
                    {
                        ColumnInfo pci = new ColumnInfo();
                        pci.pLen = new byte[4];
                        colName = args[col++].ToString();   // char*
                        int type = (int)args[col++];        // byte
                        pci.type = (byte)type;
                        pci.pBuf = args[col++];             // void*
                        pci.size = (int)args[col++];        // int
                        //pci.pLen = (IntPtr)args[col++];     // long*
                        pci.pLen = (byte[])args[col++];     // long*
                        query += colName;

                        colBuffer[colLen] = pci.type; colLen += 1;
                        Common.memcpy(colBuffer, colLen, pci.size); colLen += 4;
                        m_colList.Add(pci);
                        idx++;
                        if (idx >= count) break;
                        query += ", "; // Insert separate;
                    }
                    query += ") values (";
                    for (idx = 1; idx < count; idx++) query += "?, ";
                    query += "?)";

                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);
                    _AddParamList(spi, (byte)DefParamType.PMT_COLTYPE, colLen, colBuffer);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_FETCHWRITE;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;



                    //_RemoveColumnList(colList);
                    //_RemoveParamList(&spi);
                    //_RemoveParamList(&rpi);               
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                spi.paramList.Clear();
                rpi.paramList.Clear();
            }
            return retVal;
        }

        public byte dbFetchPut()
        {
            byte retVal = 0;

            if (!fConnSvr)
            {
                errType = (byte)DefParamType.PMT_ERRORETC;
                errCode = ERR_SOCKCLOSED;
                return (byte)DefRsp.RSP_ERROR;
            }

            int colLen = 0;
            byte[] colBuffer = new byte[4096];

            // Parsing Column Data
            for (int i = 0; i < m_colList.Count; i++)
            {
                ColumnInfo pci = (ColumnInfo)m_colList[i];

                int len = 0;
                Common.memcpy(ref len, pci.pLen, 0);

                Common.memcpy(colBuffer, colLen, len); colLen += 4;
                // memcpy(colBuffer, colLen, (byte[])pci.pBuf, 0, len); colLen += len;
                Common.memcpy(colBuffer, colLen, pci.pBuf, 0, len); colLen += len;

            }

            // Create Packet Item
            _AddParamList(spi, (byte)DefParamType.PMT_COLDATA, colLen, colBuffer);

            // Send & Recv Packet
            retVal = (byte)DefRsp.RSP_OK;
            spi.type = (byte)DefCmd.CMD_FETCHPUT;
            if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
            else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

            if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

            spi.paramList.Clear();
            rpi.paramList.Clear();

            //_RemoveColumnList(colList);
            //_RemoveParamList(&spi);
            //_RemoveParamList(&rpi);

            return retVal;

        }



        public byte dbRecordUpdate(string tName, int count, string wq, params object[] args)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;

            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    if (count <= 0)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_FORMAT;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    string query = "update " + tName + " set ";
                    string colName;
                    int idx = 0;
                    int col = 0;
                    //byte[] colBuffer = new byte[4096]; //kyc
                    byte[] colBuffer = new byte[0]; //kyc

                    int colLen = 0;

                    for (int i = 0; i < count; i++)
                    {
                        ColumnInfo pci = new ColumnInfo();
                        pci.pLen = new byte[4];
                        colName = args[col++].ToString();   // char*
                        int type = (int)args[col++];        // byte
                        pci.type = (byte)type;
                        pci.pBuf = args[col++];             // void*
                        pci.size = (int)args[col++];        // int

                        query += colName;

                        if (colBuffer.Length == 0) // kyc
                            colBuffer = new byte[5 + pci.size];
                        else
                            Array.Resize<byte>(ref colBuffer, colLen + 5 + pci.size);

                        colBuffer[colLen] = pci.type; colLen += 1;

                        Common.memcpy(colBuffer, colLen, pci.size); colLen += 4;
                        Common.memcpy(colBuffer, colLen, pci.pBuf, 0, pci.size); colLen += pci.size;
                        m_colList.Add(pci);
                        idx++;
                        if (idx >= count) break;
                        //query += ", "; // Insert separate; 
                        query += "=?, "; // Insert separate; // kyc
                    }


                    string tStr = "=? " + wq;
                    query += tStr;


                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);
                    _AddParamList(spi, (byte)DefParamType.PMT_COLITEM, colLen, colBuffer);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_RECORDUPDATE;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;



                    //_RemoveColumnList(colList);
                    //_RemoveParamList(&spi);
                    //_RemoveParamList(&rpi);
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }

            return retVal;
        }

        public byte dbRecordDelete(string tName, string wq)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;
            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    string query = "delete from " + tName + " " + wq;

                    // Make Packet Data
                    //_AddParamList(spi, (byte)DefParamType.PMT_STRING, GetLength(query), query);
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);


                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_EXECUTEQUERY;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;



                    //_RemoveColumnList(colList);
                    //_RemoveParamList(&spi);
                    //_RemoveParamList(&rpi);        
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }
            return retVal;
        }


        // 독립형 UDB에서는 에러남("ISTRS")
        public byte dbSetTransactMode(int mode)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            byte retVal = 0;
            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_VALUE4, 4, mode);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_SETTRANSACTMODE;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;


                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }
            return retVal;
        }

        public byte dbGetRecordCount(string tName, string wq, ref int pRet)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;
            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }
                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(tName), tName);
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(wq), wq);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_GETRECORDCOUNT;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK)
                    {
                        retVal = rpi.type;

                        if (retVal == (byte)DefRsp.RSP_OK)
                        {
                            // Parsing Column Data
                            ParamData ppd = (ParamData)rpi.paramList[0];
                            if (ppd.type == (byte)DefParamType.PMT_VALUE4 && ppd.len == 4)
                            {
                                Common.memcpy(ref pRet, (byte[])ppd.data, 0);
                            }
                            else
                            {
                                pRet = -1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }

            return retVal;
        }

        public byte dbExecuteQuery(string query)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;

            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;

                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }
                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(query), query);
                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_EXECUTEQUERY;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }

            return retVal;
        }

        public byte dbExecuteTransact(int endTran)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            byte retVal = 0;
            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;
                        return (byte)DefRsp.RSP_ERROR;
                    }

                    // Make Packet Data
                    _AddParamList(spi, (byte)DefParamType.PMT_VALUE4, 4, endTran);

                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_EXECUTETRANSACT;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;


                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }
            return retVal;
        }

        public byte dbBackup(string strFileName)
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;

            try
            {
                if (!fConnSvr)
                {
                    errType = (byte)DefParamType.PMT_ERRORETC;
                    errCode = ERR_SOCKCLOSED;
                    m_ManualRsEvt.Set();
                    m_isProcessing = false;
                    return (byte)DefRsp.RSP_ERROR;
                }

                // Make Packet Data
                _AddParamList(spi, (byte)DefParamType.PMT_STRING, Common.GetLength(strFileName), strFileName);

                // Send & Recv Packet
                retVal = (byte)DefRsp.RSP_OK;
                spi.type = (byte)DefCmd.CMD_BACKUPDB;
                if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }

            return retVal;
        }

        public byte dbTestFun()
        {
            m_ManualRsEvt.WaitOne(WAIT_TIMEOUT);
            m_ManualRsEvt.Reset();

            m_isProcessing = true;

            byte retVal = 0;
            try
            {
                lock (syncLock)
                {
                    if (!fConnSvr)
                    {
                        errType = (byte)DefParamType.PMT_ERRORETC;
                        errCode = ERR_SOCKCLOSED;
                        m_ManualRsEvt.Set();
                        m_isProcessing = false;
                        return (byte)DefRsp.RSP_ERROR;
                    }
                    // Make Packet Data
                    //_AddParamList(spi, (byte)DefParamType.PMT_STRING, GetLength(query), query);
                    // Send & Recv Packet
                    retVal = (byte)DefRsp.RSP_OK;
                    spi.type = (byte)DefCmd.CMD_TESTFUNC;
                    if (!_SendPacket(ref spi)) retVal = (byte)DefRsp.RSP_ERROR;
                    else if (!_RecvPacket(spi.type, ref rpi)) retVal = (byte)DefRsp.RSP_ERROR;

                    if (retVal == (byte)DefRsp.RSP_OK) retVal = rpi.type;

                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace();
                log.Error(ex, st);
                retVal = (int)DefRsp.RSP_ERROR;
            }
            finally
            {
                m_colList.Clear();
                spi.paramList.Clear();
                rpi.paramList.Clear();

                m_ManualRsEvt.Set();
                m_isProcessing = false;
            }

            return retVal;
        }

        protected bool _SendPacket(ref PacketItem ppi)
        {
            lock (_syncSend)
            {
                // 전송할 Packet 실제 길이 계산

                int sendLen = 4 + 1;

                foreach (ParamData param in ppi.paramList)
                {
                    sendLen += 4 + 1 + param.len;
                }

                // length, type setting
                byte[] sendData;
                byte[] sendBuf = new byte[MAX_SOCKETBUFSIZE];

                if (sendLen > MAX_SOCKETBUFSIZE)
                {
                    sendData = new byte[sendLen];
                    /*
                    if (sendData = null)
                    {
                        errType = (byte)DefParamType.PMT_ERRORSYS;
                        errCode = (byte)ERR_MEMORY;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                    */
                }
                else
                {
                    sendData = sendBuf;

                }

                int idx = 0;
                Common.memcpy(sendData, idx, sendLen); idx += 4;
                sendData[idx] = ppi.type; idx += 1;

                // parameter setting
                foreach (ParamData param in ppi.paramList)
                {
                    sendData[idx] = param.type; idx += 1;
                    Common.memcpy(sendData, idx, param.len); idx += 4;
                    Common.memcpy(sendData, idx, param.data, 0, param.len); idx += param.len;
                }

                int retryCount = 0;
                int len = 0;
                idx = 0;
                while (idx < sendLen)
                {
                    len = Send(sendData, idx, sendLen - idx, SocketFlags.None);
                    if (len == -1)
                    {
                        errType = (byte)DefParamType.PMT_ERRORSOCK;
                        errCode = ERR_SENDFAIL;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                    idx += len;
                    retryCount++;
                    if (retryCount > 10) // 10번 이상시 Timeout으로 간주
                    {
                        errType = (byte)DefParamType.PMT_ERRORSOCK;
                        errCode = ERR_SENDTIMEOUT;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                }
            }
            return true;
        }
        protected bool _RecvPacket(byte sendType, ref PacketItem ppi)
        {
            //bool retVal = true;
            lock (_syncReceived)
            {
                int recvLen = 0;
                int len;
                byte[] recvData;
                byte[] recvBuf = new byte[MAX_SOCKETBUFSIZE];

                recvData = recvBuf;

                // Packet Length 수신
                int idx = 0;

                while (idx < 4)
                {
                    len = Receive(ref recvData, idx, 4 - idx, SocketFlags.None);
                    if (len == 0)
                    {
                        errType = (byte)DefParamType.PMT_ERRORSOCK;
                        errCode = ERR_RECVCLOSED;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                    else if (len == -1)
                    {
                        errType = (byte)DefParamType.PMT_ERRORSOCK;
                        errCode = ERR_RECVFAIL;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                    idx += len;
                }

                Common.memcpy(ref recvLen, recvData, 0);

                if (recvLen > MAX_SOCKETBUFSIZE)
                {
                    Common.memcpy(recvBuf, 0, recvData, 0, 4);
                    recvData = new byte[recvLen];
                    Common.memcpy(recvData, 0, recvBuf, 0, 4);
                }

                // 나머지 Packet 수신
                while (idx < recvLen)
                {
                    len = Receive(ref recvData, idx, recvLen - idx, SocketFlags.None);
                    if (len == 0)
                    {
                        errType = (byte)DefParamType.PMT_ERRORSOCK;
                        errCode = ERR_RECVCLOSED;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                    else if (len == -1)
                    {
                        errType = (byte)DefParamType.PMT_ERRORSOCK;
                        errCode = ERR_RECVFAIL;
                        fConnSvr = false;
                        fStateDB = false;
                        return false;
                    }
                    idx += len;
                }

                // Pakcet Data 생성
                idx = 4;
                ppi.type = recvData[idx]; idx += 1; // Packet Type

                // Parameter List 생성
                ParamData param;
                while (idx < recvLen)
                {
                    param = new ParamData();
                    param.type = recvData[idx]; idx += 1;
                    Common.memcpy(ref param.len, recvData, idx); idx += 4;

                    param.data = new byte[param.len];
                    Common.memcpy(param.data, 0, recvData, idx, param.len); idx += param.len;
                    ppi.paramList.Add(param);
                }
            }

            return true;
        }
        protected bool _AddParamList(PacketItem ppi, byte type, int len, byte[] data)
        {
            int cpLen = 0;

            ParamData param = new ParamData();
            param.type = type;
            param.len = len;
            param.data = new byte[param.len];

            Common.memcpy(param.data, 0, data, 0, param.len);
            ppi.paramList.Add(param);
            return true;
        }

        protected bool _AddParamList(PacketItem ppi, byte type, int len, string data)
        {
            int cpLen = 0;

            ParamData param = new ParamData();
            param.type = type;
            cpLen = len;
            if (type == (byte)DefParamType.PMT_STRING) param.len = len + 1; // NULL 포함
            else param.len = len;

            param.data = new byte[param.len];
            byte[] temp = new byte[param.len];

            Common.memcpy(temp, 0, Common.GetBytes(data), 0, cpLen);

            Common.memcpy(param.data, 0, temp, 0, param.len);
            ppi.paramList.Add(param);
            return true;
        }
        protected bool _AddParamList(PacketItem ppi, byte type, int len, int data)
        {
            ParamData param = new ParamData();
            param.type = type;
            param.len = len;

            param.data = new byte[param.len];
            Common.memcpy(param.data, 0, data);
            ppi.paramList.Add(param);
            return true;
        }
    }


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using unis.datamodel;
using unis.socket;
using unis.common.converter;

namespace unis.common
{
    /// <summary>
    /// 소켓 통신 공통 함수
    /// </summary>
    public class SocketFunction
    {
        public void SendClientLogon()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.REQUEST_CLIENTLOGON;
            ph.Param1 = SystemConfig.LogonInfo.uid;
            ph.Param3[2] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Major; // MAJOR_PROTOCOL_VER;
            ph.Param3[3] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Minor; // MINOR_PROTOCOL_VER; 

            byte[] ipArr = new byte[4] { Convert.ToByte(Global.LocalIpAddress.Split('.')[0]), Convert.ToByte(Global.LocalIpAddress.Split('.')[1]), Convert.ToByte(Global.LocalIpAddress.Split('.')[2]), Convert.ToByte(Global.LocalIpAddress.Split('.')[3]) };
            ph.Param2 = BitConverter.ToInt32(ipArr, 0);
            ph.ExtraDataLen = (ushort)Encoding.Default.GetBytes(Global.Version).Length;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(Encoding.Default.GetBytes(Global.Version));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), Encoding.Default.GetBytes(Global.Version), false);
        }

        public void SendClientLogOff()
        {
            // Server Logout
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.NOTIFY_CLIENTLOGOFF;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            DBFunction m_dbFunc = new DBFunction();
            m_dbFunc.DBSaveClientLog(SystemConfig.LogonInfo.uid, 2, 1, Global.LocalIpAddress); // 해지 로그 남김
        }

        public void SendRequireTerminalInfo()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_TERMINALLIST_2;
            ph.ClientID = 0;// Convert.ToInt16(SystemInfo.LoginInfo.ID);
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }

        public void SendRequireClientInfo()
        {
            PACKET_HEADER ph = new PACKET_HEADER();

            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_CLIENTLIST_2; // Full Version 받음
            ph.ClientID = SystemConfig.CID;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }

        public bool BroadcastClientModify(JOB jobClass, JOB jobType, int jobDest, CHANGED_USERDATA_PROPERTY_1 up1, CHANGED_USERDATA_PROPERTY_2 up2/*BOOL ChangeFinger, BOOL ChangeRFID*/)
        {
            if (!SocketManager.Client.IsConnected) return false;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.BROADCAST_SYNCH_DATA;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = (int)jobClass;
            ph.Param2 = (int)jobType;
            Common.memcpy(ph.Param3, 0, jobDest, 0, 4);
            //memcpy(ph.Param3, &jobDest, sizeof(long));
            if (up1.GetByte() > 0)
                ph.Param3[4] = up1.GetByte();
            else
                ph.Param3[4] = 0;
            if (up2.GetByte() > 0)
                ph.Param3[5] = up2.GetByte();
            else
                ph.Param3[5] = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            return true;
        }

        public bool BroadcastClientModify(JOB jobClass, JOB jobType, object jobDest, CHANGED_USERDATA_PROPERTY_1 up1, CHANGED_USERDATA_PROPERTY_2 up2/*BOOL ChangeFinger, BOOL ChangeRFID*/)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.BROADCAST_SYNCH_DATA;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = (int)jobClass;
            ph.Param2 = (int)jobType;
            //hwang: max ==> min 수정함(기존코드 버그임)
            //memcpy(bh.Param3, jobDest, min(4, strlen(jobDest))); // 4byte 까지만 넣음 ==> by kks
            Common.memcpy(ph.Param3, 0, jobDest, 0, 4);

            if (up1.GetByte() > 0)
                ph.Param3[4] = up1.GetByte();
            else
                ph.Param3[4] = 0;
            if (up2.GetByte() > 0)
                ph.Param3[5] = up2.GetByte();
            else
                ph.Param3[5] = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
            return true;
        }

        public bool BroadcastClientModify(JOB jobClass, JOB jobType, object jobDest, CHANGED_USERDATA_PROPERTY_1 up1, CHANGED_USERDATA_PROPERTY_2 up2, byte[] exinfo = null)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.BROADCAST_SYNCH_DATA;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = (int)jobClass;
            ph.Param2 = (int)jobType;
            //hwang: max ==> min 수정함(기존코드 버그임)
            //memcpy(bh.Param3, jobDest, min(4, strlen(jobDest))); // 4byte 까지만 넣음 ==> by kks
            Common.memcpy(ph.Param3, 0, jobDest, 0, 4);

            if (up1.GetByte() > 0)
                ph.Param3[4] = up1.GetByte();
            else
                ph.Param3[4] = 0;
            if (up2.GetByte() > 0)
                ph.Param3[5] = up2.GetByte();
            else
                ph.Param3[5] = 0;

            if (exinfo == null)
            {
                ph.ExtraDataLen = 0;
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = 0;
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
            }
            else
            {
                ph.ExtraDataLen = (ushort)exinfo.Length;
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(exinfo);
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), exinfo, exinfo.Length, false);
            }
            return true;
        }

        public void SendDoorOpenCommand(int tid, int uid, byte opt)
        {
            SendDoorOpenCommand(tid, uid, opt, 0);
        }
        public void SendDoorOpenCommand(int tid, int uid, byte opt, int door)
        {
            // 관리자 Audit Log 저장
            LOG detail;
            if (opt == 0)
                detail = LOG.DETAIL_OPEN;
            else if (opt == 1)
                detail = LOG.DETAIL_UNLOCK;
            else if (opt == 2)
                detail = LOG.DETAIL_LOCK;
            else
                detail = LOG.DETAIL_ELSE;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_OPENDOOR;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = tid;
            ph.Param1 = uid;
            ph.Param3[0] = opt;  // open option
            ph.Param3[7] = (byte)door; // door 1 ~ 4
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.CmdInfo[0] = opt;
            SocketManager.CmdInfo[7] = (byte)door;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            DBFunction dbFunction = new DBFunction();
            dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, detail, LOG.PROC_SEND, tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

        }

        public void ClientTestCommand()
        {
            PACKET_HEADER ph = new PACKET_HEADER();

            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.TEST_COMMAND;
            ph.ClientID = SystemConfig.CID;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            byte[] retValue = SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }


        #region 얼굴 관련 통신

        /// <summary>
        /// 얼굴 등록 요청
        /// </summary>
        /// <param name="tid">얼굴 등록할 단말기 ID</param>
        /// <param name="isReg">0:등록, 1:취소</param>
        /// <param name="faceCount">등록할 얼굴 갯수 0:얼굴3개등록, 1:얼굴5개등록</param>
        public void SendRegFace(int tid, byte isReg, byte faceCount = 1)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_FACE_REG;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = tid;          
            ph.Param3[0] = 0x00; // Registration Type (N/A)
            ph.Param3[1] = isReg; // 0x00; // Start
            ph.Param3[3] = faceCount; // 0:얼굴3개등록, 1:얼굴5개등록
            ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
            ph.HeaderCheckSum = unis.common.converter.DataManager.GetHeaderCheckSum(unis.common.converter.DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(unis.common.converter.DataManager.StructToByte(ph), false);
        }
        public void SendRegIris(int tid, byte isReg, byte irisCount = 1)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_IRIS_REG;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = tid;
            ph.Param3[0] = 1; // Registration Type (IRIS)
            ph.Param3[1] = isReg; // 0x00; // Start
            ph.Param3[3] = irisCount; // 0:얼굴3개등록, 1:얼굴5개등록
            ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
            ph.HeaderCheckSum = unis.common.converter.DataManager.GetHeaderCheckSum(unis.common.converter.DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(unis.common.converter.DataManager.StructToByte(ph), false);
        }
        /// <summary>
        /// 유사 얼굴 체크
        /// </summary>
        /// <param name="buff">얼굴 데이터</param>
        /// <param name="buffSize">얼굴 데이터 사이즈</param>
        public void SendRequestDuplicateFaceCheck(byte[] buff, int buffSize)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_DUPLICATE_FACE;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0;
            ph.Param1 = 0; // 0:요청 1:응답            
            ph.ErrorCode = Common.GetBytes("1010");
            ph.ExtraDataLen = (ushort)buffSize;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(buff);
            SocketManager.Client.SendMessage(ph, buff, buffSize, false);
        }
        #endregion

    }
}

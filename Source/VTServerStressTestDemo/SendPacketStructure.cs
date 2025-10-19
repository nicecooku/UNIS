using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace VTServerStressTestDemo
{
    public class SendPacketStructure
    {
        public const int START_MARK = 33; //0x21 , !

        public void TerminalLogon(SocketClient client)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.NOTIFY_LOGON;
            ph.TerminalID = client.TerminalID;
            byte[] ipArr = new byte[4] {
                Convert.ToByte(client.TerminalIP.Split('.')[3]), 
                Convert.ToByte(client.TerminalIP.Split('.')[2]),
                Convert.ToByte(client.TerminalIP.Split('.')[1]), 
                Convert.ToByte(client.TerminalIP.Split('.')[0]) };
            ph.Param1 = BitConverter.ToInt32(ipArr, 0);
            ph.Param2 = 0; // terminal type
            ph.Param3[2] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Major; // MAJOR_PROTOCOL_VER;
            ph.Param3[3] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Minor; // MINOR_PROTOCOL_VER; 
            ph.Param3[4] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Build;
            ph.Param3[5] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Revision;
            ph.Param3[6] = (byte)0; // cardreader version
            ph.Param3[7] = (byte)0; // cardreader version          
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
            //ph.ExtraCheckSum = Util.GetExtraCheckSum(Encoding.Default.GetBytes(Global.Version));
            client.SendMessage(Util.StructToByte(ph));
        }

        public void TerminalLogOff(SocketClient client)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.NOTIFY_LOGOFF;
            ph.TerminalID = client.TerminalID;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            client.SendMessage(Util.StructToByte(ph));
        }

        public void SendFirmwareVersion(SocketClient client)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.REQUEST_FWVERSION;
            ph.TerminalID = client.TerminalID;
            ph.Param3[2] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Major; // MAJOR_PROTOCOL_VER;
            ph.Param3[3] = (Byte)System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Minor; // MINOR_PROTOCOL_VER; 
            ph.ExtraDataLen = (ushort)Encoding.Default.GetBytes("Stress Virtual Terminal").Length;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            client.SendMessage(Util.StructToByte(ph), Encoding.Default.GetBytes("Stress Virtual Terminal"));
        }

        public void SendStatus(SocketClient client, bool isRandomStatus = false)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.NOTIFY_STATUS;
            ph.TerminalID = client.TerminalID;
            ph.Param3[0] = 0;
            ph.Param3[1] = isRandomStatus ? (byte)new Random().Next(0, 10) : (byte)2;
            ph.Param3[2] = 0;
            ph.Param3[3] = 0;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
            client.SendMessage(Util.StructToByte(ph));
        }

        public void SendCertifiedResult(SocketClient client, byte matchingType)
        {
            SendCertifiedResult(client, (byte)new Random().Next(1, 1000), 3, matchingType, 0);
        }

        public void SendCertifiedResult(SocketClient client, short uid, byte matchMode, byte matchType, byte matchResult)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.NOTIFY_CERTIFIED_RESULT_2;
            ph.ClientID = uid;
            ph.TerminalID = client.TerminalID;
            ph.Param1 = uid;
            ph.Param3[3] = 0; // 이미지 첨부 없음
            ph.Param3[4] = 0; // 안티패스백 사용 안함
            ph.Param3[5] = 0; // 서버 인증 이미지 전송 안함
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Pk_log_data_30());

            Pk_log_data_30 logData = new Pk_log_data_30();
            logData.UserID = uid;
            logData.TimeInfo = new Time_info();
            logData.TimeInfo.year = (ushort)DateTime.Now.Year;
            logData.TimeInfo.mon = (byte)DateTime.Now.Month;
            logData.TimeInfo.day = (byte)DateTime.Now.Day;
            logData.TimeInfo.hour = (byte)DateTime.Now.Hour;
            logData.TimeInfo.min = (byte)DateTime.Now.Minute;
            logData.TimeInfo.sec = (byte)DateTime.Now.Second;
            logData.Mode = matchMode;
            logData.MatchingType = matchType; // 0:FP, 3:Card
            logData.Result = matchResult;
            logData.RFID = new byte[24];
            Buffer.BlockCopy(new byte[9] { 49, 50, 51, 52, 53, 54, 55, 56, 57 }, 0, logData.RFID, 0, 8);
            logData.MatchedTime = 0;
            logData.TemplateCount = 0;
            logData.Device = 0;
            logData.JobCode = 0;
            client.SendMessage(Util.StructToByte(ph), Util.StructToByte(logData));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="client"></param>
        /// <param name="keyType">0x00:UserID를 Key로 사용, 0x01:CardID를 Key로 사용, 0x02:UniqueID를 Key로 사용, 0x03:모바일키(UUID)를 Key로 사용
        /// </param>
        public void RequestAuthMethod(SocketClient client, byte keyType)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.REQUEST_AUTH_METHOD;
            ph.ClientID = (short)0;
            ph.TerminalID = client.TerminalID;
            ph.Param1 = -1;// (byte)new Random().Next(1, 1000);
            ph.Param3[2] = keyType;
            ph.Param3[3] = 3; // 이미지 첨부 없음
            ph.Param3[4] = 0; // 안티패스백 사용 안함
            ph.Param3[5] = 0; // 서버 인증 이미지 전송 안함
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            byte[] bRFID = new byte[24];
            Buffer.BlockCopy(new byte[9] { 49, 50, 51, 52, 53, 54, 55, 56, 57 }, 0, bRFID, 0, 8);
            ph.ExtraDataLen = (ushort)bRFID.Length;

            client.SendMessage(Util.StructToByte(ph), bRFID);
        }

        public void RequestServerAuthentication(SocketClient client, byte matchingType, byte[] buff)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = START_MARK; //0x21;
            ph.Command = (byte)SocketClient.CMD.REQUEST_SERVER_AUTH;
            ph.ClientID = (byte)new Random().Next(1, 1000);
            ph.TerminalID = client.TerminalID;
            ph.Param1 = -1;
            ph.Param2 = 0;
            ph.Param3[0] = 3;
            ph.Param3[1] = matchingType;
            ph.Param3[3] = 84;
            ph.Param3[4] = 0; // 안티패스백 사용 안함
            ph.Param3[5] = 0; // 서버 인증 이미지 전송 안함
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            if (matchingType != 3)
            {
                ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Auth_Info());

                Auth_Info ai = new Auth_Info();
                ai.AuthDataLength = buff.Length;
                Buffer.BlockCopy(buff, 0, ai.AuthData, 0, buff.Length);
                client.SendMessage(Util.StructToByte(ph), Util.StructToByte(ai));
            }
            else
            {
                client.SendMessage(Util.StructToByte(ph));
            }
        }


        #region Russia KeyBox
        
        #endregion




    }


}

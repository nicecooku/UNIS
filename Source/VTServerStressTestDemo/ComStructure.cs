using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace VTServerStressTestDemo
{
    public class ComStructure
    {
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PACKET_HEADER
    {
        public Byte Start;
        public Byte Command;
        public short ClientID;
        public int TerminalID;

        public int Param1;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        //public Byte[] Param2;
        public int Param2;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public Byte[] Param3;
        //public long Param3; 

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] ErrorCode;
        //public int ErrorCode;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public ushort ExtraDataLen;
        public Byte HeaderCheckSum; // 30 Bytes 에대한 체크섬
        public Byte ExtraCheckSum;

        public PACKET_HEADER()
        {
            Start = 33;  // ! Start of Packet Maker            
            //Param2 = new Byte[4];
            Param3 = new Byte[8];
            //ErrorCode = new byte[4];
            ErrorCode = new byte[4] { 0x30, 0x30, 0x30, 0x30 };
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Pk_log_data_30
    {
        public int UserID;
        public Time_info TimeInfo;
        public byte Mode;
        public byte MatchingType;		// 0xFF 인경우 피플카운트 로그
        public byte Result;
        public byte Reserved1;			// MatchingType=0xFF 인경우 이값은 0=Today, 1=Previous 의미를 갖는다.
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] RFID; // Card Number SIZE_CARDNUM
        public short MatchedTime;		// Matched time
        public short TemplateCount;		// Total template count for authentication

        // for people count start
        public int InTotalCount;		// Total in count
        public int OutTotalCount;		// Total out count
        public byte Zone;				// 1: Zone1, 2: Zone2, ...
        // MatchingType=0xFF 가 아닌경우 이값은 TailGate의 OverCount 의미를 갖는다.

        public byte InCount;			// Currnet in count
        public byte OutCount;			// Current out count
        public byte Device;				// 외부 장비 종류(0:Main Terminal, 1:Secondary Dummy Reader, 2~11:MCP040 Reader)
        // people count end
        public int JobCode;			// 단말기에서 입력된 Job Code
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Reserved2;		// 테일게이트 인증값 tEnter  0: insert , 1: update

        public Pk_log_data_30()
        {
            RFID = new byte[24]; // Card Number
            Reserved2 = new byte[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Time_info
    {
        public ushort year;
        public Byte mon;
        public Byte day;
        public Byte hour;
        public Byte min;
        public Byte sec;
        public Byte dummy;
    }


    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Auth_Info
    {
        public int UniqueIDLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public Byte[] szUniqueID;
        public Byte DeviceType;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
        public Byte[] Reserved;
        public int AuthType;
        public int AuthDataLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5000)]
        public Byte[] AuthData;

        public Auth_Info()
        {
            szUniqueID = new Byte[20];
            Reserved = new Byte[15];
            AuthData = new Byte[5000];
        }
    }

    #region Russia Keybox
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class cpf_status
    {
        public byte MCnum;
        public byte CPFnum;
        public byte act_st;
        public byte type;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] data;

        public cpf_status()
        {
            data = new byte[8];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class KEYBOX_INFO
    {
        public int MC;
        public int Slot;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] Name;

        public KEYBOX_INFO()
        {
            Name = new byte[20];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class KEY_INFO
    {
        public int Key;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] RFID;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] Name;
        public byte ToxicKey;
        public byte ImportKey;
        public byte MC;
        public byte Slot;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Time1;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Time2;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Time3;

        public KEY_INFO()
        {
            RFID = new byte[8];
            Name = new byte[20];
            Time1 = new byte[8];
            Time2 = new byte[8];
            Time3 = new byte[8];
        }
    }

    #endregion



}

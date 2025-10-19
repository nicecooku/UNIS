using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections;

namespace unis.datamodel
{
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
    public class Version_Info
    {
        public Byte MajorVer;
        public Byte MinorVer;
    }

    public struct Terminal_state
    {
        [BitfieldLength(1)]
        public uint conn;
        [BitfieldLength(2)]
        public uint tlock;
        [BitfieldLength(1)]
        public uint dlock;
        [BitfieldLength(3)]
        public uint door;
        [BitfieldLength(1)]
        public uint cover;
        [BitfieldLength(1)]
        public uint dopt;
        [BitfieldLength(1)]
        public uint fire;
        [BitfieldLength(1)]
        public uint panic;
        [BitfieldLength(1)]
        public uint crisis;
        [BitfieldLength(1)]
        public uint extnal1;
        [BitfieldLength(1)]
        public uint extnal2;
        [BitfieldLength(1)]
        public uint extnal3;
        [BitfieldLength(1)]
        public uint extnal4;
        [BitfieldLength(1)]
        public uint counter1;
        [BitfieldLength(1)]
        public uint counter2;
        [BitfieldLength(1)]
        public uint counter3;
        [BitfieldLength(1)]
        public uint counter4;
        [BitfieldLength(1)]
        public uint duress;
        [BitfieldLength(1)]
        public uint reserved2;
        [BitfieldLength(1)]
        public uint reserved3;
        [BitfieldLength(1)]
        public uint reserved4;
        [BitfieldLength(1)]
        public uint tailgate;
    }

    /*
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Terminal_state
    {
        //public uint state;

        //public class each
        //{
        public byte conn = 1; // 0:단절, 1:연결
        public byte tlock = 2; // 0:해제, 1:잠김, 2:폐쇄
        public byte dlock = 1; // 0:정상, 1:고장
        public byte door = 3; // 0:닫힘, 1:열림, 2:미체크, 3:침입, 4:방치
        public byte cover = 1; // 0:결함, 1:분리
        public byte dopt = 1; // 0:시정, 1:해정
        public byte fire = 1; // 0:정상, 1:화재발생
        public byte panic = 1; // 0:정상, 1:패닉상황
        public byte crisis = 1; // 0:정상, 1:비상상태
        public byte extnal1 = 1; // 0:종료, 1:시작
        public byte extnal2 = 1; // 0:종료, 1:시작
        public byte extnal3 = 1; // 0:종료, 1:시작
        public byte extnal4 = 1; // 0:종료, 1:시작
        public byte counter1 = 1; // 0:정상, 1:고장 for 피플카운트
        public byte counter2 = 1; // 0:정상, 1:고장 for 피플카운트
        public byte counter3 = 1; // 0:정상, 1:고장 for 피플카운트
        public byte counter4 = 1; // 0:정상, 1:고장 for 피플카운트
        public byte reserved1 = 1;
        public byte reserved2 = 1;
        public byte reserved3 = 1;
        public byte reserved4 = 1;
        public byte tailgate = 1;
        //}

        public Terminal_state(uint state)
        {
            string status = "";
            status = Convert.ToString(state, 2);
            status = status.PadLeft(25, '0');
            char[] cArray = status.ToCharArray();
            char[] statusArray = new char[25];
            int idx = 0;
            for (int i = cArray.Length - 1; i >= 0; i--)
            {
                statusArray[idx++] = cArray[i];
            }

            conn = Convert.ToByte(statusArray[0].ToString());
            string strTemp = string.Format("{0}{1}", statusArray[1].ToString(), statusArray[2].ToString());
            tlock = (byte)Convert.ToInt16(strTemp, 2);
            dlock = Convert.ToByte(statusArray[3].ToString());
            strTemp = string.Format("{0}{1}{2}", statusArray[4].ToString(), statusArray[5].ToString(), statusArray[6].ToString());
            door = (byte)(byte)Convert.ToInt16(strTemp, 2);
            cover = Convert.ToByte(statusArray[7].ToString());
            dopt = Convert.ToByte(statusArray[8].ToString());
            fire = Convert.ToByte(statusArray[9].ToString());
            panic = Convert.ToByte(statusArray[10].ToString());
            crisis = Convert.ToByte(statusArray[11].ToString());
            extnal1 = Convert.ToByte(statusArray[12].ToString());
            extnal2 = Convert.ToByte(statusArray[13].ToString());
            extnal3 = Convert.ToByte(statusArray[14].ToString());
            extnal4 = Convert.ToByte(statusArray[15].ToString());
            counter1 = Convert.ToByte(statusArray[16].ToString());
            counter2 = Convert.ToByte(statusArray[17].ToString());
            counter3 = Convert.ToByte(statusArray[18].ToString());
            counter4 = Convert.ToByte(statusArray[19].ToString());
            reserved1 = Convert.ToByte(statusArray[20].ToString());
            reserved2 = Convert.ToByte(statusArray[21].ToString());
            reserved3 = Convert.ToByte(statusArray[22].ToString());
            reserved4 = Convert.ToByte(statusArray[23].ToString());
            tailgate = Convert.ToByte(statusArray[24].ToString());

        }
    }
    */



    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Terminal_status_2
    {
        public int TerminalID;
        public uint nTS;
        //public Terminal_state ts;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] TerminalIP;
        public Version_Info Firmware;
        public Version_Info Protocol;
        public Version_Info CardReader;
        public short ModelNo;
        public Terminal_status_2()
        {
            TerminalIP = new Byte[4];
        }

        public void SetWeekDayFlag(Terminal_state ts)
        {
            nTS = PrimitiveConversion.ToUInt(ts); ;
        }

        public Terminal_state GetTerminalStatus()
        {
            string strBitArry = "";
            for (int i = 31; i >= 0; i--)
            {
                strBitArry += (((nTS & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            int idx = 31;
            Terminal_state retST = new Terminal_state();
            retST.conn = Convert.ToUInt32(btArray[idx--]);
            retST.tlock = Convert.ToUInt32(string.Format("{1}{0}", btArray[idx--], btArray[idx--]), 2);
            retST.dlock = Convert.ToUInt32(btArray[idx--]);
            retST.door = Convert.ToUInt32(string.Format("{2}{1}{0}", btArray[idx--], btArray[idx--], btArray[idx--]), 2);
            retST.cover = Convert.ToUInt32(btArray[idx--]);
            retST.dopt = Convert.ToUInt32(btArray[idx--]);
            retST.fire = Convert.ToUInt32(btArray[idx--]);
            retST.panic = Convert.ToUInt32(btArray[idx--]);
            retST.crisis = Convert.ToUInt32(btArray[idx--]);
            retST.extnal1 = Convert.ToUInt32(btArray[idx--]);
            retST.extnal2 = Convert.ToUInt32(btArray[idx--]);
            retST.extnal3 = Convert.ToUInt32(btArray[idx--]);
            retST.extnal4 = Convert.ToUInt32(btArray[idx--]);
            retST.counter1 = Convert.ToUInt32(btArray[idx--]);
            retST.counter2 = Convert.ToUInt32(btArray[idx--]);
            retST.counter3 = Convert.ToUInt32(btArray[idx--]);
            retST.counter4 = Convert.ToUInt32(btArray[idx--]);
            retST.duress = Convert.ToUInt32(btArray[idx--]);
            retST.reserved2 = Convert.ToUInt32(btArray[idx--]);
            retST.reserved3 = Convert.ToUInt32(btArray[idx--]);
            retST.reserved4 = Convert.ToUInt32(btArray[idx--]);
            retST.tailgate = Convert.ToUInt32(btArray[idx--]);
            return retST;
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
    public class Access_Date
    {
        public ushort s_year;
        public Byte s_mon;
        public Byte s_day;
        public ushort e_year;
        public Byte e_mon;
        public Byte e_day;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Access_Time
    {
        public Byte s_hour;
        public Byte s_min;
        public Byte e_hour;
        public Byte e_min;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Log_Data
    {
        public int uid;
        public Time_info ti;
        public Byte mode;
        public Byte type;
        public Byte result;
        public Byte reserved;
    }

    /*
    [StructLayout(LayoutKind.Explicit)]
    public struct terminal_state
    {
        [FieldOffset(0)]
        public uint state;

        [FieldOffset(0)]
        public bool conn;
        [FieldOffset(1)]
        public byte tlock1;
        //[FieldOffset(2)]
        //public bool tlock2;
        //[FieldOffset(3)]
        //public bool dlock;
        [FieldOffset(2)]
        public byte door1;
        //[FieldOffset(5)]
        //public bool door2;
        //[FieldOffset(6)]
        //public bool door3;
        //[FieldOffset(7)]
        //public bool cover;
        [FieldOffset(3)]
        public bool dopt;
        [FieldOffset(3)]
        public bool fire;
        [FieldOffset(4)]
        public bool panic;
        [FieldOffset(5)]
        public bool crisis;

        [FieldOffset(12)]
        public bool extnal1;
        [FieldOffset(13)]
        public bool extnal2;
        [FieldOffset(14)]
        public bool extnal3;
        [FieldOffset(15)]
        public bool extnal4;
        [FieldOffset(16)]
        public bool counter1;
        [FieldOffset(17)]
        public bool counter2;
        [FieldOffset(18)]
        public bool counter3;
        [FieldOffset(19)]
        public bool counter4;
        [FieldOffset(20)]
        public bool reserved1;
        [FieldOffset(21)]
        public bool reserved2;
        [FieldOffset(22)]
        public bool reserved3;
        [FieldOffset(23)]
        public bool reserved4;
        [FieldOffset(24)]
        public bool tailgate;


        //// Color components
        //[FieldOffset(3)]
        //public byte A;
        //[FieldOffset(2)]
        //public bool R;
        //[FieldOffset(1)]
        //public bool G;
        //[MarshalAs(UnmanagedType.Bool, SizeConst = 3)]
        //[FieldOffset(0)]
        //public bool[] B;
    }
        */

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Picture_header
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] Type;
        public int Size;

        public Picture_header()
        {
            Type = new byte[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    //public struct Alarm_data
    public class Alarm_data
    {
        public Time_info Time;
        public int Account; // CCCC, Accunt
        public int Qualifier;  // 1 = alarm, 3 = restore
        public int Event;
        public int Partition;
        public int TargetID; // ZoneID or UserID

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] Source; // CCCC 18 Q EEE GG ZZZ
        //string Source; // "CCCC 18 Q EEE GG ZZZ";

        public Alarm_data()
        {
            Source = new byte[16];
        }

    }

    //[StructLayout(LayoutKind.Explicit)]
    public struct WeekDay_Flag
    {
        [BitfieldLength(1)]
        public byte Sunday;
        [BitfieldLength(1)]
        public byte Monday;
        [BitfieldLength(1)]
        public byte Tuesday;
        [BitfieldLength(1)]
        public byte Wednesday;
        [BitfieldLength(1)]
        public byte Thursday;
        [BitfieldLength(1)]
        public byte Friday;
        [BitfieldLength(1)]
        public byte Saturday;
        [BitfieldLength(1)]
        public byte OffHoliday;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Alarm_Config
    {
        public byte Hour;       // 시
        public byte Min;	      // 분
        //public WeekDay_Flag wf;	// 요일지정
        /// <summary>
        /// WeekDay_Flag
        /// </summary>
        public byte WF;	// 요일지정	
        public byte Duration;   // 지속시간
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Reserved;

        public void SetWeekDayFlag(WeekDay_Flag wf)
        {
            WF = PrimitiveConversion.ToByte(wf); ;
        }

        public WeekDay_Flag GetWeekDayFlag()
        {
            string strBitArry = "";
            for (int i = 7; i >= 0; i--)
            {
                strBitArry += (((WF & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            WeekDay_Flag retWf = new WeekDay_Flag();
            retWf.Sunday = btArray[7];
            retWf.Monday = btArray[6];
            retWf.Tuesday = btArray[5];
            retWf.Wednesday = btArray[4];
            retWf.Thursday = btArray[3];
            retWf.Friday = btArray[2];
            retWf.Saturday = btArray[1];
            retWf.OffHoliday = btArray[0];
            return retWf;
        }

    }


    public struct CHANGED_USERDATA_PROPERTY_1
    {
        BitArray bits;

        public bool finger;
        public bool rfid;
        public bool reserved1;
        public bool reserved2;
        public bool reserved3;
        public bool reserved4;
        public bool reserved5;
        public bool authtype;

        public void SetByte(byte b)
        {
            //finger = (b & (1 << 1 - 1)) != 0;
            //rfid = (b & (1 << 2 - 1)) != 0;
            //reserved1 = (b & (1 << 3 - 1)) != 0;
            //reserved2 = (b & (1 << 4 - 1)) != 0;
            //reserved3 = (b & (1 << 5 - 1)) != 0;
            //reserved4 = (b & (1 << 6 - 1)) != 0;
            //reserved5 = (b & (1 << 7 - 1)) != 0;
            //authtype = (b & (1 << 8 - 1)) != 0;

            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            finger = bits.Get(0);
            rfid = bits.Get(1);
            reserved1 = bits.Get(2);
            reserved2 = bits.Get(3);
            reserved3 = bits.Get(4);
            reserved4 = bits.Get(5);
            reserved5 = bits.Get(6);
            authtype = bits.Get(7);
        }

        public Byte GetByte()
        {
            byte retByte = 0;

            if (finger)
                retByte |= (byte)(1 << (0));
            if (rfid)
                retByte |= (byte)(1 << (1));
            if (reserved1)
                retByte |= (byte)(1 << (2));
            if (reserved2)
                retByte |= (byte)(1 << (3));
            if (reserved3)
                retByte |= (byte)(1 << (4));
            if (reserved4)
                retByte |= (byte)(1 << (5));
            if (reserved5)
                retByte |= (byte)(1 << (6));
            if (authtype)
                retByte |= (byte)(1 << (7));
            return retByte;
        }
    }

    public struct CHANGED_USERDATA_PROPERTY_2
    {
        BitArray bits;

        public bool reserved1;
        public bool reserved2;
        public bool reserved3;
        public bool reserved4;
        public bool reserved5;
        public bool reserved6;
        public bool reserved7;
        public bool reserved8;

        public void SetByte(byte b)
        {
            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            reserved1 = bits.Get(0);
            reserved2 = bits.Get(1);
            reserved3 = bits.Get(2);
            reserved4 = bits.Get(3);
            reserved5 = bits.Get(4);
            reserved6 = bits.Get(5);
            reserved7 = bits.Get(6);
            reserved8 = bits.Get(7);
        }

        public Byte GetByte()
        {
            byte retByte = 0;

            if (reserved1)
                retByte |= (byte)(1 << (0));
            if (reserved2)
                retByte |= (byte)(1 << (1));
            if (reserved3)
                retByte |= (byte)(1 << (2));
            if (reserved4)
                retByte |= (byte)(1 << (3));
            if (reserved5)
                retByte |= (byte)(1 << (4));
            if (reserved6)
                retByte |= (byte)(1 << (5));
            if (reserved7)
                retByte |= (byte)(1 << (6));
            if (reserved8)
                retByte |= (byte)(1 << (7));
            return retByte;
        }
    }

    /// <summary>
    /// 단만기에서 지원하는 인증 타입
    /// </summary>
    public class TERMINAL_AUTHPROPERTY
    {
        BitArray bits;

        public bool bFinger;
        public bool bCard;
        public bool bFace;
        public bool bPassword;
        public bool bMobileKey;
        public bool bToc;
        public bool bIris;
        public bool[] bReserved = new bool[9];

        public ushort Finger;
        public ushort Card;
        public ushort Face;
        public ushort Password;
        public ushort MobileKey;
        public ushort Toc;
        public ushort Iris;
        public ushort Reserved;

        public void SetShort(ushort b)
        {
            byte[] setB = new byte[2];

            setB = shortToByte(b, 0);
            bits = new BitArray(setB);

            bFinger = bits.Get(0);
            bCard = bits.Get(1);
            bFace = bits.Get(2);
            bPassword = bits.Get(3);
            bMobileKey = bits.Get(4);
            bToc = bits.Get(5);
            bIris = bits.Get(6);
            for (int i = 0; i < 16 - 7; i++)
            {
                bReserved[i] = bits.Get(i + 3);
            }

        }

        public Byte[] GetByte()
        {
            if (bits == null)
                return null;
            int numBytes = bits.Count / 8;
            if (bits.Count % 8 != 0) numBytes++;

            byte[] bytes = new byte[numBytes];
            int byteIndex = 0, bitIndex = 0;

            for (int i = 0; i < bits.Count; i++)
            {
                if (bits[i])
                    bytes[byteIndex] |= (byte)(1 << (7 - bitIndex));

                bitIndex++;
                if (bitIndex == 8)
                {
                    bitIndex = 0;
                    byteIndex++;
                }
            }
            return bytes;
        }

        private byte[] shortToByte(ushort srcShort, int start)
        {
            byte[] dstByte = new byte[2];
            dstByte[1 + start] = (byte)((srcShort & 0x0000ff00) >> 8);
            dstByte[0 + start] = (byte)(srcShort & 0x000000ff);
            return dstByte;
        }


    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class USER_PROPERTY
    {
        BitArray bits;

        public bool finger;
        public bool fpcard;
        public bool password;
        public bool card;
        public bool cardid;
        public bool operation;
        public bool identify;
        public bool admin;

        public void SetByte(byte b)
        {
            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            finger = bits.Get(0);
            fpcard = bits.Get(1);
            password = bits.Get(2);
            card = bits.Get(3);
            cardid = bits.Get(4);
            operation = bits.Get(5);
            identify = bits.Get(6);
            admin = bits.Get(7);
        }

        public Byte GetByte()
        {
            //if (bits != null) // kyc 이 bits arry 복사 부분을 사용하지 마세요. 직접계산해야 하는부분이 있습니다.
            //{
            //    byte[] retByte = new byte[1];
            //    bits.CopyTo(retByte, 0);
            //    return retByte[0];
            //}
            //else
            //{
            byte retByte = 0;
            if (finger)
                retByte |= (byte)(1 << (0));
            if (fpcard)
                retByte |= (byte)(1 << (1));
            if (password)
                retByte |= (byte)(1 << (2));
            if (card)
                retByte |= (byte)(1 << (3));
            if (cardid)
                retByte |= (byte)(1 << (4));
            if (operation)
                retByte |= (byte)(1 << (5));
            if (identify)
                retByte |= (byte)(1 << (6));
            if (admin)
                retByte |= (byte)(1 << (7));
            return retByte;
        }
        //}
    }

    public class USER_PROPERTY_EX
    {
        BitArray bits;

        public bool face;
        public bool mobilekey;
        public bool ccid;
        public bool iris;
        public bool reserved1;
        public bool reserved2;
        public bool reserved3;
        public bool reserved4;

        public void SetByte(byte b)
        {
            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            face = bits.Get(0);
            mobilekey = bits.Get(1);
            ccid = bits.Get(2);
            iris = bits.Get(3);
            reserved1 = bits.Get(4);
            reserved2 = bits.Get(5);
            reserved3 = bits.Get(6);
            reserved4 = bits.Get(7);
        }

        public Byte GetByte()
        {
            //if (bits != null) // kyc 이 bits arry 복사 부분을 사용하지 마세요. 직접계산해야 하는부분이 있습니다.
            //{
            //    byte[] retByte = new byte[1];
            //    bits.CopyTo(retByte, 0);
            //    return retByte[0];
            //}
            //else
            //{
            byte retByte = 0;

            if (face)
                retByte |= (byte)(1 << (0));
            if (mobilekey)
                retByte |= (byte)(1 << (1));
            if (ccid)
                retByte |= (byte)(1 << (2));
            if (iris)
                retByte |= (byte)(1 << (3));
            if (reserved1)
                retByte |= (byte)(1 << (4));
            if (reserved2)
                retByte |= (byte)(1 << (5));
            if (reserved3)
                retByte |= (byte)(1 << (6));
            if (reserved4)
                retByte |= (byte)(1 << (7));
            return retByte;
        }
        //}
    }

    public class ACCESS_FLAG
    {
        BitArray bits;

        public bool blacklist;
        public bool Face1toN;
        public bool Iris1toN;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public bool[] reserved;
        public bool exceptpassback;

        public ACCESS_FLAG()
        {
            reserved = new bool[4];
        }

        public void SetByte(byte b)
        {
            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            blacklist = bits.Get(0);
            Face1toN = bits.Get(1);
            Iris1toN = bits.Get(2);
            reserved[0] = bits.Get(3);
            reserved[1] = bits.Get(4);
            reserved[2] = bits.Get(5);
            reserved[3] = bits.Get(6);
            //reserved[4] = bits.Get(6);
            exceptpassback = bits.Get(7);
        }

        public Byte GetByte()
        {
            //if (bits != null)  // kyc 이 bits arry 복사 부분을 사용하지 마세요. 직접계산해야 하는부분이 있어 사용처가 다릅니다.
            //{
            //    byte[] retByte = new byte[1];
            //    bits.CopyTo(retByte, 0);
            //    return retByte[0];
            //}
            //else
            //{
            byte retByte = 0;

            if (blacklist)
                retByte |= (byte)(1 << (0));
            if (Face1toN)
                retByte |= (byte)(1 << (1));
            if (Iris1toN)
                retByte |= (byte)(1 << (2));
            if (reserved[0])
                retByte |= (byte)(1 << (3));
            if (reserved[1])
                retByte |= (byte)(1 << (4));
            if (reserved[2])
                retByte |= (byte)(1 << (5));
            if (reserved[3])
                retByte |= (byte)(1 << (6));
            if (exceptpassback)
                retByte |= (byte)(1 << (7));
            return retByte;
            //}
        }
    }


    /// <summary>
    /// 단말 송수신용 (PK_ 로 시작하는 것은 프로토콜 용)
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PK_USER_INFO
    {
        public int UserID;
        public byte Property;
        /// <summary>
        /// 단말기에서만 사용함
        /// </summary>
        public byte PicDirNumber;
        public Security_Level SecuLevel;
        public byte OptDateLimit;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] StartDate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] EndDate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] AccessGroup;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] UserName;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] Unique;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Password;
        public byte AccessFlag;
        /// <summary>
        /// 이 값이 1 ~ 26의 값을 갖는 경우 UserProperty의 AuthType 보다 우선된다.
        /// </summary>
        public byte AuthTypeEx;
        /// <summary>
        /// ACU 파티션(사용자가 접근 가능한 파티션 정보)
        /// </summary>
        public byte Partition;
        /// <summary>
        /// 인증방식 확장된 정보(face, mobilekey, iris 등)
        /// </summary>
        public byte Property_Ex;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Reserved;

        public PK_USER_INFO()
        {
            StartDate = new byte[4];
            EndDate = new byte[4];
            AccessGroup = new byte[4];
            UserName = new byte[16];
            Unique = new byte[20];
            Password = new byte[8];
            Reserved = new byte[5];

            //Property = new USER_PROPERTY();
            SecuLevel = new Security_Level();
            //AccessFlag = new ACCESS_FLAG();
        }

        public USER_PROPERTY User_Property()
        {
            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte(Property);
            return up;
        }

        public void User_Property(USER_PROPERTY up)
        {
            Property = up.GetByte();
        }

        public USER_PROPERTY_EX User_PropertyEx()
        {
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up_ex.SetByte(Property_Ex);
            return up_ex;
        }

        public void User_PropertyEx(USER_PROPERTY_EX up_ex)
        {
            Property_Ex = up_ex.GetByte();
        }

        public ACCESS_FLAG Access_Flag()
        {
            ACCESS_FLAG up = new ACCESS_FLAG();
            up.SetByte(AccessFlag);
            return up;
        }

        public void Access_Flag(ACCESS_FLAG up)
        {
            AccessFlag = up.GetByte();
        }
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    //public struct TIME_INFO
    //{
    //    public short year;
    //    public byte mon;
    //    public byte day;
    //    public byte hour;
    //    public byte min;
    //    public byte sec;
    //    public byte dummy;
    //}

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
    /*
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Pk_log_data_30
    {
        public int UserID;

        //public Time_info TimeInfo;
        public ushort TimeInfo_year;
        public Byte TimeInfo_mon;
        public Byte TimeInfo_day;
        public Byte TimeInfo_hour;
        public Byte TimeInfo_min;
        public Byte TimeInfo_sec;
        public Byte TimeInfo_dummy;


        public Byte Mode;
        public Byte MatchingType;		// 0xFF 인경우 피플카운트 로그
        public Byte Result;
        public Byte Reserved1;			// MatchingType=0xFF 인경우 이값은 0=Today, 1=Previous 의미를 갖는다.

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public Byte[] RFID; // Card Number

        public short MatchedTime;		// Matched time
        public short TemplateCount;		// Total template count for authentication

        // for people count start
        public int InTotalCount;		// Total in count
        public int OutTotalCount;		// Total out count
        public Byte Zone;				// 1: Zone1, 2: Zone2, ...
        // MatchingType=0xFF 가 아닌경우 이값은 TailGate의 OverCount 의미를 갖는다.

        public Byte InCount;			// Currnet in count
        public Byte OutCount;			// Current out count
        public Byte Device;				// 외부 장비 종류(0:Main Terminal, 1:Secondary Dummy Reader, 2~11:MCP040 Reader)
        // people count end
        public int JobCode;			// 단말기에서 입력된 Job Code
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] Reserved2;		// 테일게이트 인증값 tEnter  0: insert , 1: update

#if _SAMSUNG_SDS
	    public Byte	EmpNo[20];
	    public Byte	EventName[45];
	    public Byte	Reserved10[57];
#endif
    }
     */

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class TERMINAL_TYPE
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] Reserved1;
        /// <summary>
        ///  0=Normal, 1=Normal Card, 2=MCP-040, 3=Attached Terminal on MCP-040
        /// </summary>
        public byte Type;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
        public byte[] Reserved2;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PICTURE_INFO
    {
        public ushort TimeInfo_year;
        public Byte TimeInfo_mon;
        public Byte TimeInfo_day;
        public Byte TimeInfo_hour;
        public Byte TimeInfo_min;
        public Byte TimeInfo_sec;
        public Byte TimeInfo_dummy;

        public int TerminalID;
        public int UserID;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class FACE_BLOCK
    {
        public int Length;
        public Byte Type; // N/A
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public Byte[] Reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1004)]
        public Byte[] Data;

        public FACE_BLOCK()
        {
            Reserved = new Byte[3];
            Data = new byte[1004];
        }
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class IRIS_BLOCK
    {
        public int Length;
        public Byte Type; // N/A
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public Byte[] Reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1004)]
        public Byte[] Data;

        public IRIS_BLOCK()
        {
            Reserved = new Byte[3];
            Data = new byte[1004];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class FACE_DATA
    {
        public int Length;
        public int FaceType;
        public int FaceNumber;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1012)]
        public FACE_BLOCK[] FaceInfo;




        //public int Info_Length;
        //public Byte Info_Type;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        //public Byte[] Info_Reserved;

        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1004)]
        //public Byte[] Info_Data;


        //public FACE_DATA()
        //{
        //    Info_Reserved = new Byte[3];
        //    Info_Data = new byte[1004];
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class IRIS_DATA
    {
        public int Length;
        public int IrisType;
        public int IrisNumber;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1012)]
        public IRIS_BLOCK[] IrisInfo;




        //public int Info_Length;
        //public Byte Info_Type;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        //public Byte[] Info_Reserved;

        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1004)]
        //public Byte[] Info_Data;


        //public FACE_DATA()
        //{
        //    Info_Reserved = new Byte[3];
        //    Info_Data = new byte[1004];
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class FpCard_Header
    {
        public int UserID;
        public int TemplateSize;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Password;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] AccessGroup;
        public Byte TemplateCount;
        public Byte AuthType;

        public Byte dummy;
        public Byte OptDateLimit;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] StartDate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] EndDate;

        public FpCard_Header()
        {
            Password = new byte[8];
            AccessGroup = new byte[4];
            StartDate = new byte[4];
            EndDate = new byte[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class VOIPDATA_USER_DATA
    {
        public VOIPDATA_USER_HEADER_ST header;
        public VOIPDATA_USER_INFO user_info;

        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        //public byte[] header_version;
        //public short header_size;	//size of voip user data structure(VOIP_USER_DATA)

        //byte info_property_permission;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        //byte[] info_property_reserved;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        //byte[] info_property_department_code;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        //byte[] info_property_department;

        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        //byte[] info_addr_meta1;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        //byte[] info_addr_logon_id1;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        //byte[] info_addr_sip_addr1;

        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        //byte[] info_addr_meta2;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        //byte[] info_addr_logon_id2;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        //byte[] info_addr_sip_addr2;

    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class VOIPDATA_USER_HEADER_ST
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] version;
        public short size;	//size of voip user data structure(VOIP_USER_DATA)

        public VOIPDATA_USER_HEADER_ST()
        {
            version = new byte[2];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class VOIPDATA_USER_INFO
    {
        //VOIPDATA_PROPERTY
        public byte property_permission;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] property_reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] property_department_code;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] property_department;


        //VOIPDATA_SIPADDR
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] addr1_meta;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] addr1_logon_id;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        public byte[] addr1_sip_addr;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] addr2_meta;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] addr2_logon_id;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        public byte[] addr2_sip_addr;

        public VOIPDATA_USER_INFO()
        {
            property_reserved = new byte[3];
            property_department_code = new byte[4];
            property_department = new byte[32];

            addr1_meta = new byte[8];
            addr1_logon_id = new byte[20];
            addr1_sip_addr = new byte[36];
            addr2_meta = new byte[8];
            addr2_logon_id = new byte[20];
            addr2_sip_addr = new byte[36];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Network_Info
    {
        public Byte type;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] ip;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] subnet;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] gateway;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Server_Info
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Byte[] ip;
        public short port;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Terminal_Config_Ex1
    {

        public Byte Connect;
        public Byte Work;
        public Byte Passback;

        public Network_Info Ni;
        public Server_Info Si;

        public Byte UserKey;
        public Byte LimitedLevel;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public Byte[] Name;

    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Terminal_Config_Ex2
    {
        public int DoorOpen;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 60)]
        public Byte[] Reserved;
    }


    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Security_Level
    {
        //BYTE	verify		:4;
        //BYTE	identify	:4;

        public byte Value;

        public void SetVerify(byte bt)
        {
            // 0000 0000
            //      뒷부분

            string strBit = Convert.ToString(Value, 2).PadLeft(8, '0');
            string strVerifyBit = Convert.ToString(bt, 2).PadLeft(4, '0');

            strBit = strBit.Remove(4, 4);
            strBit += strVerifyBit;

            Value = Convert.ToByte(strBit, 2);
        }

        public byte GetVerify()
        {
            string strBit = Convert.ToString(Value, 2).PadLeft(8, '0');
            strBit = strBit.Remove(0, 4);
            return Convert.ToByte(strBit, 2);
        }

        public void SetIdentify(byte bt)
        {
            // 0000 0000
            // 앞부분

            string strBit = Convert.ToString(Value, 2).PadLeft(8, '0');
            string strIdentifyBit = Convert.ToString(bt, 2).PadLeft(4, '0');

            strBit = strBit.Remove(0, 4);
            strBit = strIdentifyBit + strBit;

            Value = Convert.ToByte(strBit, 2);
        }

        public byte GetIdentify()
        {
            string strBit = Convert.ToString(Value, 2).PadLeft(8, '0');
            strBit = strBit.Remove(4, 4);
            return Convert.ToByte(strBit, 2);
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Terminal_Config
    {
        public short bright;     // 0 - 320
        public short contrast;	// 0 - 360
        public short gain;		// 1 - 4
        public Security_Level sl;
        public Byte mic_level;	// 0 - 7
        public Byte id_length;	// 4 - 8
        public Byte autoenter;	// 0/1
        public Byte use_voice;	// 0/1
        public Byte reserved;
        //	Schedule_Config sc;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Schedule_Config
    {
        public short tyear1;
        public Byte tmonth1;
        public Byte tday1;
        public short tyear2;
        public Byte tmonth2;
        public Byte tday2;
        public Byte thour1;
        public Byte tmin1;
        public Byte thour2;
        public Byte tmin2;

        public short dyear1;
        public Byte dmonth1;
        public Byte dday1;
        public short dyear2;
        public Byte dmonth2;
        public Byte dday2;
        public Byte dhour1;
        public Byte dmin1;
        public Byte dhour2;
        public Byte dmin2;

    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Schedule_Config_Ex
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 300)]
        public Byte[] bSchedule;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 300)]
        public Byte[] bHoliday;
    };

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Meal_Time
    {
        public Byte sHour;
        public Byte sMinute;
        public Byte eHour;
        public Byte eMinute;
    };

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Terminal_Meal_Config
    {
        public Meal_Time breakfast;
        public Meal_Time lunch;
        public Meal_Time dinner;
        public Meal_Time latesnack;
        public Meal_Time snack;
        public ushort month_limit;
        public Byte day_limit;
        /// <summary>
        /// 중복 인증 여부
        /// </summary>
        public Byte duplicate; //reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] meal_name;

    };

    public struct Terminal_Config_Flag
    {
        [BitfieldLength(1)]
        public byte reserved;
        [BitfieldLength(1)]
        public byte sc;
        [BitfieldLength(1)]
        public byte use_voice;
        [BitfieldLength(1)]
        public byte autoenter;
        [BitfieldLength(1)]
        public byte id_length;
        [BitfieldLength(1)]
        public byte mic_level;
        [BitfieldLength(1)]
        public byte sl;
        [BitfieldLength(1)]
        public byte quality;

    }

    public struct Terminal_Config_Flag_Ex1
    {
        [BitfieldLength(1)]
        public byte textprint;
        [BitfieldLength(1)]
        public byte limitedlevel;
        [BitfieldLength(1)]
        public byte idkey;
        [BitfieldLength(1)]
        public byte server;
        [BitfieldLength(1)]
        public byte network;
        [BitfieldLength(1)]
        public byte passback;
        [BitfieldLength(1)]
        public byte work;
        [BitfieldLength(1)]
        public byte connect;
    }

    public struct Terminal_Config_Flag_Ex2
    {
        [BitfieldLength(1)]
        public byte dooropen;
        [BitfieldLength(1)]
        public byte reserved1;
        [BitfieldLength(1)]
        public byte reserved2;
        [BitfieldLength(1)]
        public byte reserved3;
        [BitfieldLength(1)]
        public byte reserved4;
        [BitfieldLength(1)]
        public byte reserved5;
        [BitfieldLength(1)]
        public byte reserved6;
        [BitfieldLength(1)]
        public byte reserved7;
    }
    /// <summary>
    /// TCF = Terminal_Config_Flag;
    /// TCF_Ex1 = Terminal_Config_Flag_Ex1
    /// </summary>
    public class TerminalConfig_Flag
    {
        public byte TCF;
        public byte TCF_Ex1;
        public byte TCF_Ex2;

        public void SetTerminalConfigFlag(Terminal_Config_Flag tc)
        {
            TCF = PrimitiveConversion.ToByte(tc); ;
        }

        public Terminal_Config_Flag GetTerminalConfigFlag()
        {
            string strBitArry = "";
            for (int i = 7; i >= 0; i--)
            {
                strBitArry += (((TCF & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            Terminal_Config_Flag retTC = new Terminal_Config_Flag();
            retTC.reserved = btArray[7];
            retTC.sc = btArray[6];
            retTC.use_voice = btArray[5];
            retTC.autoenter = btArray[4];
            retTC.id_length = btArray[3];
            retTC.mic_level = btArray[2];
            retTC.sl = btArray[1];
            retTC.quality = btArray[0];
            return retTC;
        }

        public void SetTerminalConfigFlag(Terminal_Config_Flag_Ex1 tc)
        {
            TCF_Ex1 = PrimitiveConversion.ToByte(tc); ;
        }

        public Terminal_Config_Flag_Ex1 GetTerminalConfigFlag_Ex1()
        {
            string strBitArry = "";
            for (int i = 7; i >= 0; i--)
            {
                strBitArry += (((TCF & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            Terminal_Config_Flag_Ex1 retTC_Ex1 = new Terminal_Config_Flag_Ex1();
            retTC_Ex1.textprint = btArray[7];
            retTC_Ex1.limitedlevel = btArray[6];
            retTC_Ex1.idkey = btArray[5];
            retTC_Ex1.server = btArray[4];
            retTC_Ex1.network = btArray[3];
            retTC_Ex1.passback = btArray[2];
            retTC_Ex1.work = btArray[1];
            retTC_Ex1.connect = btArray[0];
            return retTC_Ex1;
        }

        public void SetTerminalConfigFlag(Terminal_Config_Flag_Ex2 tc)
        {
            TCF_Ex2 = PrimitiveConversion.ToByte(tc);
        }

        public Terminal_Config_Flag_Ex2 GetTerminalConfigFlag_Ex2()
        {
            string strBitArry = "";
            for (int i = 7; i >= 0; i--)
            {
                strBitArry += (((TCF & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            Terminal_Config_Flag_Ex2 retTC_Ex2 = new Terminal_Config_Flag_Ex2();
            retTC_Ex2.dooropen = btArray[0];
            return retTC_Ex2;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class USB_USER_INFO
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Type;// = new byte[4];
        public int Length;
        public PK_USER_INFO pkUserInfo;

        public USB_USER_INFO()
        {
            Type = new byte[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class USB_FILE_HEADER
    {
        public byte Format;					// 파일포맷 = 0x01
        public byte Encryption;				// 0=None, 1=Seed256
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] Reserved1;// = new byte[2];
        public ushort RecordNum;		// 총 사용자 레코드 수
        public ushort UserInfoSize;	//	User Information 구조체의 크기
        public uint TotalSize;		// Header를 제외한 파일 크기
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] Reserved2;// = new byte[12];

        public USB_FILE_HEADER()
        {
            Reserved1 = new byte[2];
            Reserved2 = new byte[12];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Usb_log_info
    {
        public Pk_log_data_30 LogData;
        public int PictureDataLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024 * 8)]
        public byte[] PictureData;

        public Usb_log_info()
        {
            PictureData = new byte[1024 * 8];
        }
    }


    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class DataCardLayout
    {
        public byte SectorNumber;   // 읽을 data 위치의 Sector 번호(0~255)
        public byte KeyType;        // 사용되는 키타입 (Key A:0x60, Key B:0x61)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public byte[] KeyData;     // 지정된 Key 값
        public byte BlockNumber;	// *Sector 내의 Block 위치(0..3)
        public byte Start;          // *Block Data(16BYTE) 중 Data의 시작 위치
        public byte Length;         // *Data의 길이
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] AIDCode;	// AID Code
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] Dummy;

        public DataCardLayout()
        {
            KeyData = new byte[6];
            AIDCode = new byte[2];
            Dummy = new byte[3];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PUBLIC_NOTICE_MESSAGE
    {
        public short Length;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] Reserved;

        public short Year1;
        public byte Month1;
        public byte Day1;

        public short Year2;
        public byte Month2;
        public byte Day2;

        public byte Hour1;
        public byte Minute1;
        public byte Hour2;
        public byte Minute2;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] message;

        public PUBLIC_NOTICE_MESSAGE()
        {
            Reserved = new byte[2];
            message = new byte[128];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct stWiegandParity
    {
        public byte type; // 0:Unused, 1:Odd Parity, 2:Even Parity
        public byte position;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] bitMask;

        //public stWiegandParity()
        //{
        //    reserved = new byte[2];
        //    bitMask = new byte[16];
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct stWiegandCardInfo
    {
        /// <summary>
        /// 0:Unused, 1:Binary, 2:Decimal String, 3:Hexa String
        /// </summary>
        public byte type;
        public byte digit;
        /// <summary>
        /// 0:MSBit:MSByte, 1:LSBit:MSByte, 2:MSBit:LSByte, 3:LSBit:LSByte
        /// </summary>
        public byte endian;
        public byte reserved0;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] bitMask;

        //public stWiegandCardInfo()
        //{
        //    bitMask = new byte[16];
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class stWiegandIn
    {
        public byte bitLen;
        public byte portState;
        public byte parityBitCnt;
        public byte reserved0;
        public int tpi;
        public int tpw;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
        public stWiegandCardInfo[] ci;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public stWiegandParity[] pi;

        public stWiegandIn()
        {
            ci = new stWiegandCardInfo[5];
            pi = new stWiegandParity[10];
        }

        //public stWiegandIn Clone()
        //{
        //    stWiegandIn wi = new stWiegandIn();
        //    wi.bitLen = this.bitLen;
        //    wi.portState = this.portState;
        //    wi.parityBitCnt = this.parityBitCnt;
        //    wi.reserved0 = this.reserved0;
        //    wi.tpi = this.tpi;
        //    wi.tpw = this.tpw;
        //    wi.ci = this.ci;
        //    wi.pi = this.pi;
        //    return wi;
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class stWiegandOut
    {
        public byte bitLen;
        public byte portState;
        public byte parityBitCnt;
        public byte sendFail;
        public byte byPass; // Output Type
        public byte reserved0;
        public byte reserved1;
        public byte reserved2;
        public int tpi; // Intervar Time
        public int tpw; // Width Time
        public int siteCode;
        public int failID; // fail data
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] maskValue0;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] maskValue1;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] maskSiteCode;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] maskUserID;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public stWiegandParity[] pi;

        public stWiegandOut()
        {
            maskValue0 = new byte[16];
            maskValue1 = new byte[16];
            maskSiteCode = new byte[16];
            maskUserID = new byte[16];

            pi = new stWiegandParity[10];
        }

        //public stWiegandOut Clone()
        //{
        //    stWiegandOut wo = new stWiegandOut();
        //    wo.bitLen = this.bitLen;
        //    wo.portState = this.portState;
        //    wo.parityBitCnt = this.parityBitCnt;
        //    wo.sendFail = this.sendFail;
        //    wo.byPass = this.byPass;
        //    wo.reserved0 = this.reserved0;
        //    wo.reserved1 = this.reserved1;
        //    wo.reserved2 = this.reserved2;
        //    wo.tpi = this.tpi;
        //    wo.tpw = this.tpw;
        //    wo.siteCode = this.siteCode;
        //    wo.failID = this.failID;
        //    wo.maskValue0 = (byte[])this.maskValue0.Clone();
        //    wo.maskValue1 = (byte[])this.maskValue1.Clone();
        //    wo.maskSiteCode = (byte[])this.maskSiteCode.Clone();
        //    wo.maskUserID = (byte[])this.maskUserID.Clone();
        //    wo.pi = this.pi;

        //    return wo;
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class HOLIDAYS
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] cCode;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public short[] sHoliday;

        public HOLIDAYS()
        {
            cCode = new char[4];
            sHoliday = new short[32];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PK_DDNS_CONFIG
    {
        public byte IsUse;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] Reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] ContractNo;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] HostName;
        public int UpdateTerm;

        public PK_DDNS_CONFIG()
        {
            Reserved = new byte[3];
            ContractNo = new byte[12];
            HostName = new byte[32];
        }
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class AUTH_PROPERTY
    {
        BitArray bits;

        public bool finger;
        public bool fpcard;
        public bool password;
        public bool card;
        public bool iris;
        public bool operation;
        public bool face;
        public bool mobilekey;

        public void SetByte(byte b)
        {
            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            finger = bits.Get(0);
            fpcard = bits.Get(1);
            password = bits.Get(2);
            card = bits.Get(3);
            iris = bits.Get(4);
            operation = bits.Get(5);
            face = bits.Get(6);
            mobilekey = bits.Get(7);
        }

        public Byte GetByte()
        {
            byte retByte = 0;

            if (finger)
                retByte |= (byte)(1 << (0));
            if (fpcard)
                retByte |= (byte)(1 << (1));
            if (password)
                retByte |= (byte)(1 << (2));
            if (card)
                retByte |= (byte)(1 << (3));
            if (iris)
                retByte |= (byte)(1 << (4));
            if (operation)
                retByte |= (byte)(1 << (5));
            if (face)
                retByte |= (byte)(1 << (6));
            if (mobilekey)
                retByte |= (byte)(1 << (7));
            return retByte;

            //BitArray bits = new BitArray(8);
            //bits.Set(0, finger);
            //bits.Set(1, fpcard);
            //bits.Set(2, password);
            //bits.Set(3, card);
            //bits.Set(4, cardid);
            //bits.Set(5, operation);
            //bits.Set(6, identify);
            //bits.Set(7, admin);

            if (bits == null)
                return 0;
            int numBytes = bits.Count / 8;
            if (bits.Count % 8 != 0) numBytes++;

            byte[] bytes = new byte[numBytes];
            int byteIndex = 0, bitIndex = 0;

            //for (int i = 0; i < bits.Count; i++)
            for (int i = bits.Count - 1; i >= 0; i--)
            {
                if (bits[i])
                    bytes[byteIndex] |= (byte)(1 << (7 - bitIndex));

                bitIndex++;
                if (bitIndex == 8)
                {
                    bitIndex = 0;
                    byteIndex++;
                }
            }
            return bytes[0];
        }
    }



    #region --------------------------------------------------- MCP ---------------------------------------------------

    public enum _readerTypes
    {
        CPMASTER,
        VSR20DSC,
        VSR20DRF,
        ACF100,
        AC1000,
        AC2100,
        AC4000,
        AC5000,
        AC6000,
        SR100,
        WIEGAND,
        UNKNOWN,
        OEM,
        AC7000,
        AC2200,
        HID,
        FMD,
        SW101_M2,
        eNBioAccess_T1,
        eNBioAccess_T2,
        eNBioAccess_T3,
        AC1100,
        MAX_TYPE = 25,
        ENDTYPE = 0XFF
    }
    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ReaderOptions  // 32bytes
    {
        public byte type;				// Smart-RD, ACF100, other..
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
        public byte[] partlock;		    // partition bits upper/lock bits lower
        public byte openTime;         // door open period 0 = always locked, FF=always open ( 1~254 seconds)
        public byte mode;             // 0=access, 1=arm/disarm, 2=all

        public ReaderPassback pb;

        public byte logmode;         // 2016.03.04 이재우 추가
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
        public byte[] resv;          // reserved

        //public ReaderOptions()
        //{
        //    partlock = new byte[1];
        //    resv = new byte[16];
        //}
    }

    public struct ReaderPassback
    {
        /// <summary>
        /// antipass-back entry code ascii
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] entry;
        /// <summary>
        /// antipass-back exit code ascii
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] exit;
        /// <summary>
        /// antipass-back type = 0 disabled, 1 hard, 2 soft, 3 timed
        /// </summary>
        public byte type;

        public byte time_hour;		// 0-23
        public byte time_min;			// 0-59
        public byte time_sec;		    // 0-59
    }

    public struct Mcp040_partlock
    {
        BitArray bits;

        public bool lock1;
        public bool lock2;
        public bool lock3;
        public bool lock4;

        public bool part1;
        public bool part2;
        public bool part3;
        public bool part4;

        public void SetByte(byte b)
        {
            byte[] setB = new byte[1];
            setB[0] = b;
            bits = new BitArray(setB);

            lock1 = bits.Get(0);
            lock2 = bits.Get(1);
            lock3 = bits.Get(2);
            lock4 = bits.Get(3);
            part1 = bits.Get(4);
            part2 = bits.Get(5);
            part3 = bits.Get(6);
            part4 = bits.Get(7);
        }

        public Byte GetByte()
        {
            byte retByte = 0;

            if (lock1)
                retByte |= (byte)(1 << (0));
            if (lock2)
                retByte |= (byte)(1 << (1));
            if (lock3)
                retByte |= (byte)(1 << (2));
            if (lock4)
                retByte |= (byte)(1 << (3));
            if (part1)
                retByte |= (byte)(1 << (4));
            if (part2)
                retByte |= (byte)(1 << (5));
            if (part3)
                retByte |= (byte)(1 << (6));
            if (part4)
                retByte |= (byte)(1 << (7));
            return retByte;
        }
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCP_Partition  // 32 bytes
    {
        public byte Enable;				//0 : Disable, 1 : Enable
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] resv;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] name;			// partition name
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Account;			// not used
        public byte Part_EntryDelay1;	//0 ~ 255 Sec		
        public byte Part_EntryDelay2;	//0 ~ 255 Sec		
        public byte Part_ExitDelay1;	//0 ~ 255 Sec		
        public byte Part_ExitDelay2;	//0 ~ 255 Sec		
        public short sirenTime;          // 0-no action, 1~65535 seconds
        public byte alarmCount;			// 0~255     
        public byte options;			// see 'partOptions' bit define

        //public MCP_Partition()
        //{
        //    resv = new byte[3];
        //    name = new byte[16];
        //    Account = new byte[4];
        //}
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCP_Zone
    {
        public byte num;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public byte[] name;
        /// <summary>
        /// fast = 1, 0 = slow
        /// </summary>
        public byte resp;
        /// <summary>
        /// 1= enable 0=disable (zone double)
        /// </summary>
        public byte dble;
        /// <summary>
        /// 0-3
        /// </summary>
        public byte partition;
        public byte type;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
        public byte[] resv;

        //public MCP_Zone()
        //{
        //    name = new byte[10];
        //    resv = new byte[17];
        //}
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCP_Output //__pgmOptions__
    {
        //PGM_TypeDef type; 
        /// <summary>
        /// activation time - 255 = toggle, 0-254 seconds
        /// </summary>
        public byte time;
        /// <summary>
        /// door#, partition#, schedule# 0-255
        /// </summary>
        public byte param1;
        public byte param2;
        /// <summary>
        /// PGM_TypeDef
        /// </summary>
        public byte type;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] resv;

        //public MCP_Output()
        //{ resv = new byte[4]; }
    }


    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCP_Input //__inputOptions__
    {
        public byte type;					// see PGM_TypeInDef
        public byte time;
        public byte option;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
        public byte[] resv;

        //public MCP_Input()
        //{ resv = new byte[5]; }
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCP_DoorOption // __doorOptions__//8bytes
    {
        /// <summary>
        /// assign zone number 0-7, 0xff = N/A
        /// </summary>
        public byte zone;
        /// <summary>
        /// 0x01 - door forced enabled/disabled
        /// </summary>
        public byte option;
        /// <summary>
        /// delay before open too long warning 0-255
        /// </summary>
        public byte otlwarn;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
        public byte[] resv;

        //public MCP_DoorOption()
        //{ resv = new byte[5]; }
    }

    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCP_Schedule
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 300)]
        public byte[] scheduletmp;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 30)]
        public byte[] scheduletype;

        //public MCP_Schedule()
        //{
        //    scheduletmp = new byte[300];
        //    scheduletype = new byte[30];
        //}
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MCP_IP_ADDRESS
    {
        //public int ul;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] uc;

        public MCP_IP_ADDRESS()
        {
            uc = new byte[4];
        }

    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MCP_NetInfo
    {
        public int nettype;
        public MCP_IP_ADDRESS addr_cip;
        public MCP_IP_ADDRESS addr_gw;
        public MCP_IP_ADDRESS addr_subnet;
        public MCP_IP_ADDRESS addr_sip;
        public MCP_IP_ADDRESS dhcp_addr_cip;
        public MCP_IP_ADDRESS dhcp_addr_gw;
        public MCP_IP_ADDRESS dhcp_addr_subnet;
        public int sport;

        public MCP_NetInfo()
        {
            addr_cip = new MCP_IP_ADDRESS();
            addr_gw = new MCP_IP_ADDRESS();
            addr_subnet = new MCP_IP_ADDRESS();
            addr_sip = new MCP_IP_ADDRESS();
            dhcp_addr_cip = new MCP_IP_ADDRESS();
            dhcp_addr_gw = new MCP_IP_ADDRESS();
            dhcp_addr_subnet = new MCP_IP_ADDRESS();
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MCP_SystemOptions
    {
        public byte ForceArm;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] card_format;		// (0=Default, 1=Hexa, 2=Decimal, 3=3:5Decimal
        public byte LineTestTime;
        public int term_id;
        public byte time_sync;
        public byte zoneEOL;				// 1 = zone require resistors, 0= no resistors
        public byte insoplog;
        public byte connectmode;			//new v2.0 firmware
        public byte passbackmode;			//new v2.0 firmware
        public byte doorInterlocking;			
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
        public byte[] resv;

        public MCP_SystemOptions()
        {
            card_format = new byte[2];
            resv = new byte[19];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class Udp_setconfig
    {
        public byte lock_flag;	// 0=UDP¸1=UDP
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] reserved;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] sitekey;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] password;

        public Udp_setconfig()
        {
            reserved = new byte[3];
            sitekey = new byte[24];
            password = new byte[16];
        }
    }

    public class MCP040_OPTION_FLAG
    {
        public bool Console;
        public bool Partition;
        public bool Zone;
        public bool PgmOutput;
        public bool PgmInput;
        public bool Door;
        public bool System;
        public bool Network;

        public int GetValue()
        {
            int nValue = 0;

            if (Console)
                nValue |= (int)(1 << (0));
            if (Partition)
                nValue |= (int)(1 << (1));
            if (Zone)
                nValue |= (int)(1 << (2));
            if (PgmOutput)
                nValue |= (int)(1 << (3));
            if (PgmInput)
                nValue |= (int)(1 << (4));
            if (Door)
                nValue |= (int)(1 << (5));
            if (System)
                nValue |= (int)(1 << (6));
            if (Network)
                nValue |= (int)(1 << (7));

            return nValue;
        }
        public void SetValue(int value)
        {    //rfid = (b & (1 << 2 - 1)) != 0;
            //reserved1 = (b & (1 << 3 - 1)) != 0;
            //reserved2 = (b & (1 << 4 - 1)) != 0;
            //reserved3 = (b & (1 << 5 - 1)) != 0;
            //reserved4 = (b & (1 << 6 - 1)) != 0;
            //reserved5 = (b & (1 << 7 - 1)) != 0;
            //authtype = (b & (1 << 8 - 1)) != 0;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MCP_Alarm_Config
    {
        public byte Hour;       // 시
        public byte Min;	      // 분
        //public WeekDay_Flag wf;	// 요일지정
        /// <summary>
        /// WeekDay_Flag
        /// </summary>
        public byte WF;	// 요일지정	
        public byte Duration;   // 지속시간
        public byte AAP;		// auto-arm partition mask
        public byte ADP;		// auto-disarm partition mask	
        public byte Output;				// output activation mask
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
        public byte[] Reserved;

        public void SetWeekDayFlag(WeekDay_Flag wf)
        {
            WF = PrimitiveConversion.ToByte(wf); ;
        }

        public WeekDay_Flag GetWeekDayFlag()
        {
            string strBitArry = "";
            for (int i = 7; i >= 0; i--)
            {
                strBitArry += (((WF & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            WeekDay_Flag retWf = new WeekDay_Flag();
            retWf.Sunday = btArray[7];
            retWf.Monday = btArray[6];
            retWf.Tuesday = btArray[5];
            retWf.Wednesday = btArray[4];
            retWf.Thursday = btArray[3];
            retWf.Friday = btArray[2];
            retWf.Saturday = btArray[1];
            retWf.OffHoliday = btArray[0];
            return retWf;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">0:AAP, 1:ADP, 2:Output</param>
        /// <param name="wf"></param>
        public void SetBitFlag(int type, MCP040_Bit_Flag bf)
        {
            if (type == 0)
                AAP = PrimitiveConversion.ToByte(bf);
            else if (type == 1)
                ADP = PrimitiveConversion.ToByte(bf);
            else if (type == 2)
                Output = PrimitiveConversion.ToByte(bf);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">0:AAP, 1:ADP, 2:Output</param>
        /// <returns></returns>
        public MCP040_Bit_Flag GetBitFlag(int type)
        {
            string strBitArry = "";

            for (int i = 7; i >= 0; i--)
            {
                if (type == 0)
                {
                    strBitArry += (((AAP & (1l << i)) > 0) ? "1" : "0");
                }
                else if (type == 1)
                { strBitArry += (((ADP & (1l << i)) > 0) ? "1" : "0"); }
                else if (type == 2)
                { strBitArry += (((Output & (1l << i)) > 0) ? "1" : "0"); }
            }


            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            MCP040_Bit_Flag retBF = new MCP040_Bit_Flag();
            retBF.b0 = btArray[7];
            retBF.b1 = btArray[6];
            retBF.b2 = btArray[5];
            retBF.b3 = btArray[4];
            retBF.b4 = btArray[3];
            retBF.b5 = btArray[2];
            retBF.b6 = btArray[1];
            retBF.b7 = btArray[0];
            return retBF;
        }
    }

    public struct MCP040_Bit_Flag
    {
        [BitfieldLength(1)]
        public byte b0;
        [BitfieldLength(1)]
        public byte b1;
        [BitfieldLength(1)]
        public byte b2;
        [BitfieldLength(1)]
        public byte b3;
        [BitfieldLength(1)]
        public byte b4;
        [BitfieldLength(1)]
        public byte b5;
        [BitfieldLength(1)]
        public byte b6;
        [BitfieldLength(1)]
        public byte b7;
    }
    #endregion

    #region 모바일키 등록 정보

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MobileKeySetupInfo
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public byte[] szServerDNS; //서버 주소
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 45)]
        public byte[] szClientID;			//클라이언트 ID
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public byte[] szClientSecret;	//클라이언트 비밀키값
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public byte[] szUserEMail;		//관리자 이메일
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] szUserPassword;	//관리자패스워드
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] szCountryCode;						//국가코드
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] szPhoneNo;				//전화번호
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public byte[] szSiteCode;								//사이트코드
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public byte[] szTimeZone;								//단말기 타임존(UNIS 서버)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public byte[] szCompany;          //고객사명
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] szCountry;          //고객사 국가코드명(영문2자리)

        public int idxSitecode;             // 사이트코드 , 고객사명 선택 인덱스

        public MobileKeySetupInfo()
        {
            szServerDNS = new byte[100];
            szClientID = new byte[45];
            szClientSecret = new byte[100];
            szUserEMail = new byte[100];
            szUserPassword = new byte[20];
            szCountryCode = new byte[4];
            szPhoneNo = new byte[12];
            szSiteCode = new byte[6];
            szTimeZone = new byte[10];
            szCompany = new byte[100];
            szCountry = new byte[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MobileKeyAutoRenewList
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] keyno;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] keycode;
        public int issuecnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] country;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] mobile;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] time_zone;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] bvaliddt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] evaliddt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] autorenew;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] expired;
        public int userid;

        public MobileKeyAutoRenewList()
        {
            keyno = new byte[20];
            keycode = new byte[32];
            country = new byte[4];
            mobile = new byte[12];
            time_zone = new byte[12];
            bvaliddt = new byte[12];
            evaliddt = new byte[12];
            autorenew = new byte[4];
            expired = new byte[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MobileKeyManualUpdate
    {
        public int uid;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
        public byte[] keyno;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] bvaliddt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] evaliddt;

        public MobileKeyManualUpdate()
        {
            keyno = new byte[18];
            bvaliddt = new byte[12];
            evaliddt = new byte[12];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MobileKeyAutorenewSearch
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12 + 1)]
        public byte[] phone;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16 + 1)]
        public byte[] period;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20 + 1)]
        public byte[] userno;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] autorenew;

        public MobileKeyAutorenewSearch()
        {
            phone = new byte[12 + 1];
            period = new byte[16 + 1];
            userno = new byte[20 + 1];
            autorenew = new byte[2];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MobileKeyUpdateList	//모바일키 자동갱신 목록
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
        public byte[] keyno;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] autorenew;

        public MobileKeyUpdateList()
        {
            keyno = new byte[18];
            autorenew = new byte[2];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class SendMobileKeyInfo
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8 + 1)]
        public byte[] szUserid;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32 + 1)]
        public byte[] szUserName;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4 + 1)]
        public byte[] szCountryCode;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12 + 1)]
        public byte[] szPhoneNo;
        public int nType;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14)]
        public byte[] szStartDay;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14)]
        public byte[] szEndDay;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public byte[] szMobileAdminPwd;

        public SendMobileKeyInfo()
        {
            szUserid = new byte[8 + 1];
            szUserName = new byte[32 + 1];
            szCountryCode = new byte[4 + 1];
            szPhoneNo = new byte[12 + 1];
            szStartDay = new byte[14];
            szEndDay = new byte[14];
            szMobileAdminPwd = new byte[100];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MobileKeyIssueLog
    {
        public int uid;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 14 + 1)]
        public byte[] eventdt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100 + 1)]
        public byte[] email;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3 + 1)]
        public byte[] action;

        public MobileKeyIssueLog()
        {
            eventdt = new byte[14 + 1];
            email = new byte[100 + 1];
            action = new byte[3 + 1];
        }
    }


    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PK_PHONE_INFO
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] countrycode;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] phonenumber;

        public PK_PHONE_INFO()
        {
            countrycode = new byte[4];
            phonenumber = new byte[12];
        }
    }



    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class PK_MKEY_INFO
    {

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] uuid;

        public PK_PHONE_INFO phone_info;
        public byte issuecount;


        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 19)]
        public byte[] reserved;

        public PK_MKEY_INFO()
        {
            uuid = new byte[16];
            reserved = new byte[19];
            phone_info = new PK_PHONE_INFO();
        }
    }

    #endregion

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class DATABASE_INFO
    {
        public bool IsUsed;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128 + 1)]
        public byte[] OdbcName;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128 + 1)]
        public byte[] LogonID;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128 + 1)]
        public byte[] LogonPW;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)] // c++ IsUsed bool 형식에 맞추기 위해 1bytes 추가
        public byte[] Reserved1;
        public bool IsEncrypt;				// 계정정보 암호호화 유무
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128 + 1)]
        public byte[] DBMS;			// DBMS 종류를 스트링으로 입력
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128 + 1)]
        public byte[] SiteName;		// 사이트 명
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] // c++ IsUsed bool 형식에 맞추기 위해 2bytes 추가
        public byte[] Reserved2;
        public int SiteCode;				// 사이트 코드
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public byte[] QueryForCheck;	// 연결 체크를 위한 쿼리


        public DATABASE_INFO()
        {
            OdbcName = new byte[128 + 1];
            LogonID = new byte[128 + 1];
            LogonPW = new byte[128 + 1];
            DBMS = new byte[128 + 1];			// DBMS 종류를 스트링으로 입력
            SiteName = new byte[128 + 1];		// 사이트 명
            QueryForCheck = new byte[1024];	// 연결 체크를 위한 쿼리
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class SERVICE_CONTROL_INFO
    {
        public char UServer_AutoStart;
        public char UServer_SetStop;
        public char UServer_Status;
        public char UServer_Reserved;

        public char UDBServer_AutoStart;
        public char UDBServer_SetStop;
        public char UDBServer_Status;
        public char UDBServer_Reserved;

        public char CMDServer_AutoStart;
        public char CMDServer_SetStop;
        public char CMDServer_Status;
        public char CMDServer_Reserved;

        public char UWORKServer_AutoStart;
        public char UWORKServer_SetStop;
        public char UWORKServer_Status;
        public char UWORKServer_Reserved;

    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ACU_READER_VER
    {
        public byte hw;
        public byte major;
        public byte minor;
        public byte custom1;
        public byte custom2;
        public byte order;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] reserved; //[2];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ACU_READER
    {
        public byte id;
        public byte reader_type;
        public ACU_READER_VER ver;
        //	ACU_PASSBACK passback; // v2.0에서 추가됨
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class ACU_STATUS
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] partition; //[MAX_ACU_PARTITION];		// 00 = disarm, 01 = armed, 02 = alarm
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] zone; //[MAX_ACU_ZONE];			// 00 = normal, 01=Opened, 02=Trouble    
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] aclock; //[MAX_ACU_LOCK];			// 00 = closed 01 = opened  
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] reader; //[MAX_ACU_READER];

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public ACU_READER[] reader_ver; //[MAX_ACU_READER];

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] Reserved; //[8];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct USER_DATA_INFO // 2016-06-01 추가됨.
    {
        public uint MaxUser; // 등록 가능한 최대 사용자 개수
        public uint FP_1toN; // 1:N 등록 되어있는 지문 개수(Template 개수 아님)
        public uint FP_MAX_1toN; // 1:N 등록 가능한 최대 지문 개수
        public uint FP_1to1; // 1:1 등록 되어있는 지문 개수(Template 개수 아님)
        public uint FP_MAX_1to1; // 1:1 등록 되어있는 지문 개수(Template 개수 아님)
        public uint Face_1toN; // 1:N 등록 되어있는 얼굴 개수(Template 개수 아님)
        public uint Face_MAX_1toN; // 1:N 등록 가능한 최대 얼굴 개수
        public uint Face_1to1; // 1:1 등록 되어있는 얼굴 개수(Template 개수 아님)
        public uint Face_MAX_1to1; // 1:1 등록 가능한 최대 얼굴 개수
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] Reserved;
    }







    #region bitarray primitive conversion
    [global::System.AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class BitfieldLengthAttribute : Attribute
    {
        uint length;

        public BitfieldLengthAttribute(uint length)
        {
            this.length = length;
        }

        public uint Length { get { return length; } }
    }

    public static class PrimitiveConversion
    {
        public static long ToLong<T>(T t) where T : struct
        {
            long r = 0;
            int offset = 0;

            // For every field suitably attributed with a BitfieldLength
            foreach (System.Reflection.FieldInfo f in t.GetType().GetFields())
            {
                object[] attrs = f.GetCustomAttributes(typeof(BitfieldLengthAttribute), false);
                if (attrs.Length == 1)
                {
                    uint fieldLength = ((BitfieldLengthAttribute)attrs[0]).Length;

                    // Calculate a bitmask of the desired length
                    long mask = 0;
                    for (int i = 0; i < fieldLength; i++)
                        mask |= 1 << i;

                    r |= ((UInt32)f.GetValue(t) & mask) << offset;

                    offset += (int)fieldLength;
                }
            }

            return r;
        }

        public static uint ToUInt<T>(T t) where T : struct
        {
            int r = 0;
            int offset = 0;

            // For every field suitably attributed with a BitfieldLength
            foreach (System.Reflection.FieldInfo f in t.GetType().GetFields())
            {
                object[] attrs = f.GetCustomAttributes(typeof(BitfieldLengthAttribute), false);
                if (attrs.Length == 1)
                {
                    uint fieldLength = ((BitfieldLengthAttribute)attrs[0]).Length;

                    // Calculate a bitmask of the desired length
                    int mask = 0;
                    for (int i = 0; i < fieldLength; i++)
                        mask |= 1 << i;

                    r |= ((int)((uint)f.GetValue(t) & mask)) << offset;

                    offset += (int)fieldLength;
                }
            }

            return (uint)r;
        }

        public static byte ToByte<T>(T t) where T : struct
        {
            byte r = 0;
            byte offset = 0;

            // For every field suitably attributed with a BitfieldLength
            foreach (System.Reflection.FieldInfo f in t.GetType().GetFields())
            {
                object[] attrs = f.GetCustomAttributes(typeof(BitfieldLengthAttribute), false);
                if (attrs.Length == 1)
                {
                    uint fieldLength = ((BitfieldLengthAttribute)attrs[0]).Length;

                    // Calculate a bitmask of the desired length
                    byte mask = 0;
                    for (byte i = 0; i < fieldLength; i++)
                        mask |= (byte)(1 << i);

                    r |= (byte)(((byte)((byte)f.GetValue(t) & mask)) << offset);
                    offset += (byte)fieldLength;
                }
            }

            return r;
        }

        public static short ToShort<T>(T t) where T : struct
        {
            short r = 0;
            byte offset = 0;

            // For every field suitably attributed with a BitfieldLength
            foreach (System.Reflection.FieldInfo f in t.GetType().GetFields())
            {
                object[] attrs = f.GetCustomAttributes(typeof(BitfieldLengthAttribute), false);
                if (attrs.Length == 1)
                {
                    uint fieldLength = ((BitfieldLengthAttribute)attrs[0]).Length;

                    // Calculate a bitmask of the desired length
                    byte mask = 0;
                    for (byte i = 0; i < fieldLength; i++)
                        mask |= (byte)(1 << i);

                    r |= (short)(((short)((short)f.GetValue(t) & mask)) << offset);
                    offset += (byte)fieldLength;
                }
            }

            return r;
        }
    }
    #endregion




}


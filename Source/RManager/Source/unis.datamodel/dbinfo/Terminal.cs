/*
 * [2015-06-09]
 * Sorts the elements in the entire List<T> using the specified System.Comparison<T>.
 * if partition size is fewer than 16 elements, t uses an insertion sort algorithm
 * if the number of partitions exceeds 2* LogN, where N is the ragne of the input array, it uses a Heapsort algorithm
 * 
 * */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class Terminal : IEquatable<Terminal>, IComparable<Terminal>
    {
        public int ID { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// 근태처리 사용 여부(0:미사용, 1:사용)
        /// </summary>
        public int FnWork { get; set; }
        /// <summary>
        /// 식수처리 사용 여부(0:미사용, 1:사용)
        /// </summary>
        public int FnMeal { get; set; }
        /// <summary>
        /// 학사처리 사용 여부(0:미사용, 1:사용)
        /// </summary>
        public int FnSchool { get; set; }
        /// <summary>
        /// 단말 추가 인증 수단(0:기본대로, 1:지문만, 2:비번까지)
        /// </summary>
        public int Security { get; set; }
        /// <summary>
        /// 소속된 사업장 코드
        /// </summary>
        public string Office { get; set; }
        /// <summary>
        /// 설치 장소
        /// </summary>
        public string Place { get; set; }
        /// <summary>
        /// 설치 일자(YYYYMMDDHHMMSS)
        /// </summary>
        public string RegDate { get; set; }
        /// <summary>
        /// 통신 타입(0=TCP/IP, 1=Serial, 2=USB)
        /// </summary>
        public int CommType { get; set; }
        /// <summary>
        /// 단말기 IP
        /// </summary>
        public string IPAddr { get; set; }
        /// <summary>
        /// 단말기 IP Port
        /// </summary>
        public int IPPort { get; set; }
        /// <summary>
        /// 단말기 통신 포트
        /// </summary>
        public int ComPort { get; set; }
        /// <summary>
        /// 단말기 통신 속도
        /// </summary>
        public int Baudrate { get; set; }
        /// <summary>
        /// 패스백 사용 레벨(0:미사용, 1:단절시 허용, 2:단절시 불가)
        /// </summary>
        public int passback { get; set; }
        /// <summary>
        ///	패스백 진입 영역 코드
        /// </summary>
        public string AreaIn { get; set; }
        /// <summary>
        /// 패스백 진출 영역 코드
        /// </summary>
        public string AreaOut { get; set; }
        /// <summary>
        /// 최종 출입로그 Upload Time(YYYYMMDDHHMMSS)
        /// </summary>
        public string Lastup { get; set; }
        /// <summary>
        /// 단말기 버전(접속시 받음)
        /// </summary>
        public string Version { get; set; }
        /// <summary>
        /// 출입문 원격제어 허용 범위
        /// 0; 모두 사용 함.(기본값)
        /// 1: 모두 사용 안함
        /// 2: 일시 개방만 허용함
        /// </summary>
        public int RemoteCtrl { get; set; }
        /// <summary>
        /// 단말기의 Mac 주소
        /// 피플카운트 Web Hosting 시에만 사용된다.
        /// </summary>
        public string MacAddr { get; set; }
        /// <summary>
        /// 세계표준시 타임존 관련(N/A)
        /// </summary>
        public int tzBias { get; set; }
        /// <summary>
        /// 세계표준시 타임존 관련(N/A)
        /// </summary>
        public int tzIndex { get; set; }
        /// <summary>
        /// 세계표준시 타임존 사용 여부 (0:사용안함, 1:사용함)
        /// </summary>
        public int tzUseFlag { get; set; }
        /// <summary>
        /// 세계표준시 타임존 키 이름
        /// </summary>
        public string tzKeyName { get; set; }
        /// <summary>
        /// 기타사항
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 단말기의 현재 상태 (0:단절, 그외:연결 1기본상태, 2긴급또는문상태감지)
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 설치 타입(0:고정형, 1:이동형)
        /// </summary>
        public int InstallType { get; set; }
        /// <summary>
        /// 동기화 Data 유효성(0:무시)
        /// </summary>
        public int CheckData { get; set; }
        /// <summary>
        /// Soft Passback 사용유무(0:사용안함, 1: 사용함)
        /// </summary>
        public int SoftPassback { get; set; }
        /// <summary>
        /// 단말기 타입
        /// 0 = Normal
        /// 1 = Reserved
        /// 2 = MCP-040
        /// 3 = Attached terminal(dummy) on MCP-040
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 파티션(1~4) 상태
        /// 0=disarm, 1=arm, 2=alarm 
        /// </summary>
        public string PartitionStatus { get; set; }

        /// <summary>
        /// Zone(1~8) 상태
        ///	0=normal, 1=opened, 2=trouble
        /// </summary>
        public string ZoneStatus { get; set; }
        /// <summary>
        /// Lock(1~4) 상태
        /// 0=closed, 1=opened
        /// </summary>
        public string LockStatus { get; set; }
        /// <summary>
        /// MCP-040의 Reader Version 정보
        /// </summary>
        public string ReaderVer { get; set; }
        public string[] ReaderName { get; set; }
        public string[] WiegandName { get; set; }

        // DVR
        public int DVRID { get; set; }
        public int DVRChannel1 { get; set; }
        public int DVRChannel2 { get; set; }

        // 단말기 인증 수단 정보
        public int AuthType { get; set; }

        public Terminal_state TerminalStatus { get; set; }

        public Terminal()
        {
            //ReaderName = new string[Global.MAX_ACU_READER];
            ReaderName = new string[8];
            WiegandName = new string[4];
        }
        public Terminal Clone()
        {
            Terminal t = new Terminal();
            t.ID = this.ID;
            t.Name = Name;
            t.FnWork = FnWork;
            t.FnMeal = FnMeal;
            t.FnSchool = FnSchool;
            t.Security = Security;
            t.Office = Office;
            t.Place = Place;
            t.RegDate = RegDate;
            t.CommType = CommType;
            t.IPAddr = IPAddr;
            t.IPPort = IPPort;
            t.ComPort = ComPort;
            t.Baudrate = Baudrate;
            t.passback = passback;
            t.AreaIn = AreaIn;
            t.AreaOut = AreaOut;
            t.Lastup = Lastup;
            t.Version = Version;
            t.RemoteCtrl = RemoteCtrl;
            t.MacAddr = MacAddr;
            t.tzBias = tzBias;
            t.tzIndex = tzIndex;
            t.tzUseFlag = tzUseFlag;
            t.tzKeyName = tzKeyName;
            t.Remark = Remark;
            t.Status = Status;
            t.InstallType = InstallType;
            t.CheckData = CheckData;
            t.SoftPassback = SoftPassback;
            t.Type = Type;
            t.PartitionStatus = PartitionStatus;
            t.ZoneStatus = ZoneStatus;
            t.LockStatus = LockStatus;
            t.ReaderVer = ReaderVer;
            t.ReaderName = (string[])ReaderName.Clone();
            t.WiegandName = (string[])WiegandName.Clone();
            t.TerminalStatus = TerminalStatus;
            return t;
        }

        public override string ToString()
        {
            return "ID: " + ID + "   Name: " + Name;
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            Terminal objAsPart = obj as Terminal;
            if (objAsPart == null) return false;
            else return Equals(objAsPart);
        }
        public int SortByNameAscending(string name1, string name2)
        {
            return name1.CompareTo(name2);
        }


        // Default comparer for Part type. 
        public int CompareTo(Terminal comparePart)
        {
            // A null value means that this object is greater. 
            if (comparePart == null)
                return 1;

            else
                return this.ID.CompareTo(comparePart.ID);
        }
        public override int GetHashCode()
        {
            return ID;
        }
        public bool Equals(Terminal other)
        {
            if (other == null) return false;
            return (this.ID.Equals(other.ID));
        }

    }

    public class Terminals
    {
        private List<Terminal> Members = new List<Terminal>();
        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            lock (_syncLock)
            {
                foreach (Terminal member in Members)
                {
                    if (member.ID == id)
                        return true;
                }
            }
            return false;
        }

        public void Add(Terminal terminal)
        {
            lock (_syncLock)
            {
                if (terminal.ID < 0)
                    return;

                if (!Contains(terminal.ID))
                    Members.Add(terminal);
            }
        }

        public void Add(int id, string name)
        {
            lock (_syncLock)
            {
                Terminal member = new Terminal();
                member.ID = id;
                member.Name = name;

                Add(member);
            }
        }

        public void Update(Terminal terminal)
        {
            lock (_syncLock)
            {
                Remove(terminal.ID);
                Add(terminal);

                Members.Sort();
            }
        }

        public List<Terminal> GetTerminals()
        {
            lock (_syncLock)
            {
                return Members;
            }
        }

        public Terminal GetTerminal(int id)
        {
            lock (_syncLock)
            {
                foreach (Terminal member in Members)
                {
                    if (member.ID == id)
                        return member;
                }
                return null;
            }
        }

        public int Count
        {
            get { return Members.Count; }
        }

        //https://msdn.microsoft.com/en-us/library/w56d4y5z(v=vs.110).aspx
        public void Sort()
        {
            lock (_syncLock)
            {
                Members.Sort();
            }

            //// This shows calling the Sort(Comparison(T) overload using  
            //// an anonymous method for the Comparison delegate.  
            //// This method treats null as the lesser of two values.
            //parts.Sort(delegate(Part x, Part y)
            //{
            //    if (x.PartName == null && y.PartName == null) return 0;
            //    else if (x.PartName == null) return -1;
            //    else if (y.PartName == null) return 1;
            //    else return x.PartName.CompareTo(y.PartName);
            //});
        }


        public bool Remove(int id)
        {
            lock (_syncLock)
            {
                foreach (Terminal item in Members)
                {
                    if (item.ID == id)
                    {
                        return Members.Remove(item);
                    }
                }
                return false;
            }
        }

        public void Clear()
        {
            lock (_syncLock)
            {
                Members.Clear();
            }
        }

    }



}

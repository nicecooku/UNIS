using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace unis.datamodel
{
    public class User : IEquatable<User>, IComparable<User>
    {
        /// <summary>
        /// 사용자 id (출입증 번호)
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 사용자 이름
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 사용자 고유번호(주민번호, 사원번호 등)
        /// </summary>
        public string Unique { get; set; }
        /// <summary>
        /// 종류(0:사원, 1:방문객)
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 최초등록일 (YYYYMMDDHHMMSS)
        /// </summary>
        public string RegDate { get; set; }
        /// <summary>
        /// 기간설정 옵션(0:기간설정 없음, 1:사용기간 설정, 2:제한기간 설정)
        /// </summary>
        public int OptDateLimit { get; set; }
        /// <summary>
        /// 출입 기간(YYYYMMDDYYYYMMDD), OptDateLimit에 따라 의미 변경됨
        /// </summary>
        public string DateLimit { get; set; }
        /// <summary>
        /// 인증수단(인증수단 참조)
        /// </summary>
        public int AccessType { get; set; }
        /// <summary>
        /// 인증수단 확장
        /// </summary>
        public int AuthValue { get; set; }
        /// <summary>
        /// 사용자 비밀번호
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 1:N 지문인증 가능여주 (0:불가, 1:가능)
        /// </summary>
        public int Identify { get; set; }
        /// <summary>
        /// Verify 인증 Level (default : 0, 1 … 9) 
        /// </summary>
        public int VerifyLevel { get; set; }
        /// <summary>
        /// 출입 통제 그룹 코드
        /// </summary>
        public string AccessGroup { get; set; }
        /// <summary>
        /// 사용자의 현재 안티패스백 위치
        /// </summary>
        public string PassbackStatus { get; set; }
        /// <summary>
        /// 최종 안티패스백 적용시각(YYYYMMDDHHmmSS)
        /// </summary>
        public string PassbackTime { get; set; }
        /// <summary>
        /// 개별 공지 메시지 사용 여부(0:미사용, 1:사용)
        /// </summary>
        public int IsNotice { get; set; }
        /// <summary>
        /// 개별 공지 메시지
        /// </summary>
        public string Notice { get; set; }
        /// <summary>
        /// 단말기에 보관하여 인증 시 표시하는 String
        /// </summary>
        public string UserMessage { get; set; }
        /// <summary>
        /// 블랙리스트 플래그(0:일반, 1:블랙리스트)
        /// </summary>
        public int Blacklist { get; set; }
        /// <summary>
        /// 원격접속 비밀번호 (Remote Manager, 웹, 모바일)
        /// </summary>
        public string RemotePW { get; set; }
        /// <summary>
        /// 비밀번호 틀린 횟수
        /// </summary>
        public int WrongCount { get; set; }
        /// <summary>
        /// 원격접속 잠김( 0: 원격접속 가능, 1: 원격접속 불가능)
        /// </summary>
        public int LogonLocked { get; set; }
        /// <summary>
        /// 로그온한 날짜시간 (YYYYMMDDHHMMSS)
        /// </summary>
        public string LogonDateTime { get; set; }
        /// <summary>
        /// 비밀번호 수정 날짜시간 (YYYYMMDDHHMMSS)
        /// </summary>
        public string UdatePassword { get; set; }
        /// <summary>
        /// 로그온시 비밀번호 변경
        /// ‘Y’ : 비밀번호 변경 필요
        /// ‘N’ : 변경 필요없음
        /// </summary>
        public string MustChgPwd { get; set; }

        public UserVoipInfo UserVoip { get; set; }

        /// <summary>
        /// 안티패스백 제외지정(1:제외, 그외 적용)
        /// </summary>
        public int ExceptPassback { get; set; }
        public int DataCheck { get; set; }
        public int Partition { get; set; }
        public int FaceIdentify { get; set; }

        public byte[] DuressFinger { get; set; }

        /// <summary>
        /// 지문 카운트
        /// </summary>
        public int FingerCount { get; set; }
        /// <summary>
        /// 카드 카운트
        /// </summary>
        public int CardCount { get; set; }
        /// <summary>
        /// 얼굴 카운트
        /// </summary>
        public int FaceCount { get; set; }
        /// <summary>
        /// 단말기 또는 서버에서 사용자 등록 여부 0:단말기, 1:서버
        /// </summary>
        public int RegServer { get; set; }


        //      public Employee emp { get; set; }
        //      public Visitor visitor { get; set; }

        public void Release()
        {
            ID = 0;
            Name = "";
            Unique = "";
            Type = 0;
            RegDate = "";
            OptDateLimit = 0;
            DateLimit = "";
            AccessType = 0;
            AuthValue = 0;
            Password = "";
            Identify = 0;
            VerifyLevel = 0;
            AccessGroup = "";
            PassbackStatus = "";
            PassbackTime = "";
            IsNotice = 0;
            Notice = "";
            UserMessage = "";
            Blacklist = 0;
            RemotePW = "";
            WrongCount = 0;
            LogonLocked = 0;
            LogonDateTime = "";
            UdatePassword = "";
            MustChgPwd = "";
            UserVoip = new UserVoipInfo();
            ExceptPassback = 0;
            DataCheck = 0;
            Partition = 0;
            FaceIdentify = 0;
            DuressFinger = null;
            FingerCount = 0;
            CardCount = 0;
            FaceCount = 0;
            RegServer = 0;                
        }

        public override string ToString()
        {
            return "ID: " + ID + "   Name: " + Name;
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            User objAsPart = obj as User;
            if (objAsPart == null) return false;
            else return Equals(objAsPart);
        }
        public int SortByNameAscending(string name1, string name2)
        {
            return name1.CompareTo(name2);
        }


        // Default comparer for Part type. 
        public int CompareTo(User comparePart)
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
        public bool Equals(User other)
        {
            if (other == null) return false;
            return (this.ID.Equals(other.ID));
        }


    }

    public class Users
    {

        private List<User> Members;// = new List<User>();

        public Users()
        {
            Members = new List<User>();
        }
        public Users(int nCount) //사용자 수 알면 이걸라해주는게 속도 빠름
        {
            Members = new List<User>(nCount);
        }

        //private List<User> m_empList = new List<User>();
        //private List<User> m_visitList = new List<User>();
        //private List<User> m_blackList = new List<User>();

        private readonly object _synLock = new object();

        public bool Contains(int id)
        {
            //int nCount1 = Members.Count;
            //for (int i = 0; i < nCount1; i++)
            //{
            //    if (Members[i].ID == id)
            //        return true;
            //}

            int nCount = (from usr in Members where usr.ID == id select usr).Count();
            if (nCount > 0) return true;
            return false;
        }

        public bool Contains(string unique)
        {
            //int nCount = Members.Count;
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].Unique == unique)
            //        return true;
            //}

            int nCount = (from usr in Members where usr.Unique == unique select usr).Count();
            if (nCount > 0) return true;
            return false;
        }

        public bool Contains(int id, string unique)
        {
            //int nCount = Members.Count;
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].ID == id && Members[i].Unique == unique)
            //        return true;
            //}

            int nCount = (from usr in Members where usr.ID == id && usr.Unique == unique select usr).Count();
            if (nCount > 0) return true;
            return false;
        }

        public void Add(User user)
        {
            if (user == null || user.ID < 0)
                return;

            //user.Name = user.Name.Replace("\0", "");
            //user.Unique = user.Unique.Replace("\0", "");

            lock (_synLock)
            {
                //if (!Contains(user.ID))
                //{
                    Members.Add(user);
                //}
            }
        }

        public void Add(int id, string name, string unique)
        {
            User member = new User();
            member.ID = id;
            member.Name = name;
            member.Unique = unique;

            Add(member);
        }

        public void Update(User user)
        {
            if (user == null || user.ID < 0)
                return;

            //List<User> UserArr = (from usr in Members where usr.ID == user.ID select usr);

            Remove(user.ID);
            Add(user);

            Members.Sort();
        }

        public List<User> GetUsers()
        {
            return Members;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blacklist">0:일반, 1:블랙리스트</param>
        /// <returns></returns>
        public List<User> GetUsers(int blacklist)
        {
            //Users us = new Users();
            //int nCount = Members.Count;
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].Blacklist == blacklist)
            //        us.Add(Members[i]);
            //}

            lock (_synLock)
            {
                List<User> queryList = (from usr in Members where usr.Blacklist == blacklist select usr).ToList();
                return queryList;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">0:사원, 1:방문객, 그외 모두</param>
        /// <param name="blacklist">0:모두, 1:일반, 2:블랙리스트</param>
        /// <returns></returns>
        public List<User> GetUsers(int type, int blacklist, int AuthValue = 0)
        {
            //Users us = new Users();
            //int nCount = Members.Count;
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].Type == type && (blacklist == 0 ? true : Members[i].Blacklist == blacklist - 1))
            //        us.Add(Members[i]);
            //}

            lock (_synLock)
            {
                List<User> queryList;
                if (AuthValue == 0)
                {
                    if (blacklist == 0) // 모두
                    {
                        if (type > 2) // 사원, 방문객 모두
                            queryList = (from usr in Members select usr).ToList();
                        else
                            queryList = (from usr in Members where usr.Type == type select usr).ToList();
                    }
                    else
                    {
                        if (type > 2) // 사원, 방문객 모두
                            queryList = (from usr in Members where usr.Blacklist == blacklist - 1 select usr).ToList();
                        else
                            queryList = (from usr in Members where usr.Type == type && usr.Blacklist == blacklist - 1 select usr).ToList();
                    }
                }
                else
                {
                    if (blacklist == 0) // 모두
                    {
                        if (type > 2) // 사원, 방문객 모두
                            queryList = (from usr in Members where (usr.AuthValue == AuthValue || usr.AuthValue == AuthValue + 128 || usr.AuthValue == AuthValue + 64 || usr.AuthValue == AuthValue + 128 + 64) select usr).ToList();
                        else
                            queryList = (from usr in Members where usr.Type == type && (usr.AuthValue == AuthValue || usr.AuthValue == AuthValue + 128 || usr.AuthValue == AuthValue + 64 || usr.AuthValue == AuthValue + 128 + 64) select usr).ToList();
                    }
                    else
                    {
                        if (type > 2) // 사원, 방문객 모두
                            queryList = (from usr in Members where usr.Blacklist == blacklist - 1 && (usr.AuthValue == AuthValue || usr.AuthValue == AuthValue + 128 || usr.AuthValue == AuthValue + 64 || usr.AuthValue == AuthValue + 128 + 64) select usr).ToList();
                        else
                            queryList = (from usr in Members where usr.Type == type && usr.Blacklist == blacklist - 1 && (usr.AuthValue == AuthValue || usr.AuthValue == AuthValue + 128 || usr.AuthValue == AuthValue + 64 || usr.AuthValue == AuthValue + 128 + 64) select usr).ToList();
                    }
                }


                return queryList;
            }
        }

        public List<User> GetUsers(int type, string location)
        {
            lock (_synLock)
            {
                List<User> queryList;
                if (type == 0 || type == 1)
                    queryList = (from usr in Members where usr.Type == type && usr.PassbackStatus == location select usr).ToList();
                else
                    queryList = (from usr in Members where usr.PassbackStatus == location select usr).ToList();
                return queryList;
            }
        }

        public User GetUser(int id)
        {
            //int nCount = Members.Count;
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].ID == id)
            //        return Members[i];
            //}

            lock (_synLock)
            {
                User[] collection = (from usr in Members where usr.ID == id select usr).ToArray();
                User[] usrArr = (User[])collection.Clone();
                foreach (User item in usrArr)
                {
                    return item;
                }
                return null;
            }
        }

        public int Count()
        {
            return Members.Count;
        }

        public bool Remove(int id)
        {
            lock (_synLock)
            {
                int nCount = Members.Count;
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].ID == id)
                        return Members.Remove(Members[i]);
                }
            }
            //foreach (User item in Members)
            //{
            //    if (item.ID == id)
            //    {
            //        return Members.Remove(item);
            //    }
            //}
            return false;
        }

        public bool Remove(int id, string unique)
        {
            lock (_synLock)
            {
                int nCount = Members.Count;
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].ID == id && Members[i].Unique == unique)
                        return Members.Remove(Members[i]);
                }
            }
            //foreach (User item in Members)
            //{
            //    if (item.ID == id && item.Unique == unique)
            //    {
            //        return Members.Remove(item);
            //    }
            //}
            return false;
        }

        public bool RemoveForEmployees()
        {
            lock (_synLock)
            {
                List<User> tempList = new List<User>();

                int nCount = Members.Count;
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].Type == 1)
                        tempList.Add(Members[i]);
                }
                //List<User> tempList = new List<User>();
                //foreach (User item in Members)
                //{
                //    if (item.Type == 1)
                //    {
                //        tempList.Add(item);
                //    }
                //}

                Members = tempList;
            }
            return true;
        }

        public bool RemoveForVisitors()
        {
            lock (_synLock)
            {
                List<User> tempList = new List<User>();
                int nCount = Members.Count;
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].Type == 0)
                        tempList.Add(Members[i]);
                }

                //List<User> tempList = new List<User>();
                //foreach (User item in Members)
                //{
                //    if (item.Type == 0)
                //    {
                //        tempList.Add(item);
                //    }
                //}

                Members = tempList;
            }
            return true;
        }

        public void Sort()
        {
            lock (_synLock)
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

        public void Clear()
        {
            lock (_synLock)
            {
                Members.Clear();
            }
        }

        public enum UserType
        {
            Employee,
            Visitor
        }
    }
}

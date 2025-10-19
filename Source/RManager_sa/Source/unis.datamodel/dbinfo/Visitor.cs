using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 방문객 정보
    /// </summary>
    public class Visitor
    {
        /// <summary>
        /// 사용자 id (인증 ID)
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 방문객 고유번호
        /// </summary>
        public string Unique { get; set; }
        /// <summary>
        /// 방문대상 사업장 코드
        /// </summary>
        public string Office { get; set; }
        /// <summary>
        /// 방문대상 부서 코드
        /// </summary>
        public string Post { get; set; }
        /// <summary>
        /// 방문할 대상(사원 , 장소, 사원번호 대치 사용가능)
        /// </summary>
        public string Target { get; set; }
        /// <summary>
        /// 방문할 목적
        /// </summary>
        public string Goal { get; set; }
        /// <summary>
        /// 방문자 회사 명칭
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        /// 방문자 소속 정보(부서, 직위등)
        /// </summary>
        public string Info { get; set; }
        /// <summary>
        /// 전화 번호
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 메일 주소
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 거주지 주소
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 기타 사항
        /// </summary>
        public string Remark { get; set; }

    }

    /// <summary>
    /// 방문객 리스트
    /// </summary>
    public class Visitors
    {
        private List<Visitor> Members; // = new List<Visitor>();
        
        public Visitors()
        {
            Members = new List<Visitor>();
        }
        public Visitors(int nCount) //사용자 수 알면 이걸로 해주는게 속도 빠름
        {
            Members = new List<Visitor>(nCount);
        }

        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            int nCount = Members.Count();
            for (int i = 0; i < nCount; i++)
            {
                if (Members[i].ID == id)
                    return true;
            }
            //foreach (Visitor member in Members)
            //{
            //    if (member.ID == id)
            //        return true;
            //}
            return false;
        }

        public void Add(Visitor visitor)
        {
            lock (_syncLock)
            {
                if (visitor.ID < 0)
                    return;

                if (!Contains(visitor.ID))
                    Members.Add(visitor);
                else
                {

                }
            }
        }

        public void Update(Visitor visitor)
        {
            lock (_syncLock)
            {
                Remove(visitor.ID);
                Add(visitor);
            }
        }

        public List<Visitor> GetVisitors()
        {
            return Members;
        }

        //public Visitors GetVisitorList()
        //{
        //    Visitors visitor = new Visitors();
        //    foreach (Visitor member in Members)
        //    {
        //        visitor.Add(member);
        //    }
        //    return visitor;            
        //}

        public Visitor GetVisitor(int id)
        {
            lock (_syncLock)
            {
                int nCount = Members.Count();
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].ID == id)
                        return Members[i];
                }
            }
            //foreach (Visitor member in Members)
            //{
            //    if (member.ID == id)
            //        return member;
            //}
            return null;
        }

        public int Count
        { 
            get { return Members.Count; }            
        }

        public bool Remove(int id)
        {
            lock (_syncLock)
            {
                int nCount = Members.Count();
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].ID == id)
                    {
                        return Members.Remove(Members[i]);
                    }
                }
            }
            //foreach (Visitor item in Members)
            //{
            //    if (item.ID == id)
            //    {
            //        return Members.Remove(item);
            //    }
            //}
            return false;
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

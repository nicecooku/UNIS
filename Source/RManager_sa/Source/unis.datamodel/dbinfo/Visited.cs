using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 내방자 정보
    /// </summary>
    public class Visited
    {
        /// <summary>
        /// 사용자 이름
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 사용자 고유 번호(주민번호, 사원번호 등)
        /// </summary>
        public string Unique { get; set; }
        /// <summary>
        /// 최초 등록일 (yyyyMMddHHmmss)
        /// </summary>
        public string RegDate { get; set; }
        /// <summary>
        /// 최종 방문일 (yyyyMMdd)
        /// </summary>
        public string LastDate { get; set; }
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
    /// 내방자 리스트
    /// </summary>
    public class Visiteds
    {
        private List<Visited> Members = new List<Visited>();

        public bool Contains(string unique)
        {
            foreach (Visited member in Members)
            {
                if (member.Unique == unique)
                    return true;
            }
            return false;
        }

        public void Add(Visited vt)
        {
            if (string.IsNullOrEmpty(vt.Unique))
                return;

            if (!Contains(vt.Unique))
                Members.Add(vt);
        }

        public void Update(Visited vt)
        {
            Remove(vt.Unique);
            Add(vt);
        }

        public List<Visited> GetVisitors()
        {
            return Members;
        }

        public Visited GetVisitor(string unique)
        {
            foreach (Visited member in Members)
            {
                if (member.Unique == unique)
                    return member;
            }
            return null;
        }

        public int Count()
        {
            return Members.Count;
        }

        public bool Remove(string unique)
        {
            foreach (Visited item in Members)
            {
                if (item.Unique == unique)
                {
                    return Members.Remove(item);
                }
            }
            return false;
        }

        public void Clear()
        {
            Members.Clear();
        }
    }
}

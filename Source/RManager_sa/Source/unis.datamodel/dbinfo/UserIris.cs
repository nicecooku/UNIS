using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 홍채 정보
    /// </summary>
    public class UserIris
    {
        /// <summary>
        /// 사용자 ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 홍채 이미지
        /// </summary>
        public byte[] Iris { get; set; }
        /// <summary>
        /// 홍채 이미지 길이
        /// </summary>
        public int IrisLen { get; set; }

        public UserIris()
        {
            Iris = new byte[80000];
        }
    }

    /// <summary>
    /// 사용자 홍채 리스트
    /// </summary>
    public class UserIrises
    {
        private List<UserIris> Members = new List<UserIris>();
        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            //foreach (UserIris member in Members)
            //{
            //    if (member.ID == id)
            //        return true;
            //}
            int nCount = (from uf in Members where uf.ID == id select uf).Count();
            if (nCount > 0)
                return true;
            return false;
        }

        public void Add(UserIris uf)
        {
            lock (_syncLock)
            {
                if (uf == null || uf.ID < 0)
                    return;

                if (!Contains(uf.ID))
                    Members.Add(uf);
            }
        }

        public void Update(UserIris uf)
        {
            lock (_syncLock)
            {
                Remove(uf.ID);
                Add(uf);
            }
        }

        public List<UserIris> GetUserIrises()
        {
            lock (_syncLock)
            {
                return Members;
            }
        }

        public UserIris GetUserIris(int id)
        {
            //foreach (UserIris member in Members)
            //{
            //    if (member.ID == id)
            //        return member;
            //}
            lock (_syncLock)
            {
                var collection = from uf in Members where uf.ID == id select uf;
                foreach (var item in collection)
                {
                    return (UserIris)item;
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
            lock (_syncLock)
            {
                foreach (UserIris item in Members)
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

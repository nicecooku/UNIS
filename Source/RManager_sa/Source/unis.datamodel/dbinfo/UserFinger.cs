using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class UserFinger
    {
        /// <summary>
        /// 사용자 ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 지문 정보 형태 (TextFIR WideChar Flag)
        /// </summary>
        public int IsWideChar { get; set; }
        /// <summary>
        /// 지문 정보
        /// </summary>
        //public byte[] TextFIR { get; set; }
        public string strTextFIR { get; set; }
        //public int TextFirSize { get; set; }

        public UserFinger()
        {
            //TextFIR = new byte[20000];
            strTextFIR = "";
        }      
    }

    public class UserFingers
    {
        private List<UserFinger> Members = new List<UserFinger>();
        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            //foreach (UserFinger member in Members)
            //{
            //    if (member.ID == id)
            //        return true;
            //}
            int nCount = (from ufg in Members where ufg.ID == id select ufg).Count();
            if (nCount > 0)
                return true;
            return false;
        }

        public void Add(UserFinger uf)
        {
            lock (_syncLock)
            {
                if (uf == null || uf.ID < 0)
                    return;

                if (!Contains(uf.ID))
                    Members.Add(uf);
            }
        }

        public void Update(UserFinger uf)
        {
            lock (_syncLock)
            {
                Remove(uf.ID);
                Add(uf);
            }
        }

        public List<UserFinger> GetUserFingers()
        {
            return Members;
        }

        public UserFinger GetUserFinger(int id)
        {
            //foreach (UserFinger member in Members)
            //{
            //    if (member.ID == id)
            //        return member;
            //}

            lock (_syncLock)
            {
                var collection = from ufg in Members where ufg.ID == id select ufg;
                foreach (var item in collection)
                {
                    return (UserFinger)item;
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
                foreach (UserFinger item in Members)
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

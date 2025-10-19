using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 얼굴 정보
    /// </summary>
    public class UserFace
    {
        /// <summary>
        /// 사용자 ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 얼굴 이미지
        /// </summary>
        public byte[] Face { get; set; }
        /// <summary>
        /// 얼굴 이미지 길이
        /// </summary>
        public int FaceLen { get; set; }

        public UserFace()
        {
            Face = new byte[80000];
        }
    }

    /// <summary>
    /// 사용자 얼굴 리스트
    /// </summary>
    public class UserFaces
    {
        private List<UserFace> Members = new List<UserFace>();
        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            //foreach (UserFace member in Members)
            //{
            //    if (member.ID == id)
            //        return true;
            //}
            int nCount = (from uf in Members where uf.ID == id select uf).Count();
            if (nCount > 0)
                return true;
            return false;
        }

        public void Add(UserFace uf)
        {
            lock (_syncLock)
            {
                if (uf == null || uf.ID < 0)
                    return;

                if (!Contains(uf.ID))
                    Members.Add(uf);
            }
        }

        public void Update(UserFace uf)
        {
            lock (_syncLock)
            {
                Remove(uf.ID);
                Add(uf);
            }
        }

        public List<UserFace> GetUserFaces()
        {
            lock (_syncLock)
            {
                return Members;
            }
        }

        public UserFace GetUserFace(int id)
        {
            //foreach (UserFace member in Members)
            //{
            //    if (member.ID == id)
            //        return member;
            //}
            lock (_syncLock)
            {
                var collection = from uf in Members where uf.ID == id select uf;
                foreach (var item in collection)
                {
                    return (UserFace)item;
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
                foreach (UserFace item in Members)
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

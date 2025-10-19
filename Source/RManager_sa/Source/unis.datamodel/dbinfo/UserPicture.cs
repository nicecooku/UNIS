using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 사용자 이미지 정보
    /// </summary>
    public class UserPicture
    {
        /// <summary>
        /// 사용자 ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 사용자 사진 이미지
        /// </summary>
        public byte[] Picture { get; set; }

        public UserPicture()
        {
            Picture = new byte[30000];
        }

        public Image GetImage()
        {
            byte[] bArrPicture = Picture;
            int i = 0;
            byte[] bArrLen = new byte[4];
            for (i = 0; i < 4; i++)
            {
                bArrLen[i] = bArrPicture[i + 4];
            }
            int nLen = BitConverter.ToInt32(bArrLen, 0);
            //byte[] bimgArr = new byte[up.Picture.Length - 8];
            byte[] bimgArr = new byte[nLen];

            for (i = 0; i < bimgArr.Length; i++)
            {
                bimgArr[i] = bArrPicture[i + 8];
            }
            MemoryStream ms = new MemoryStream(bimgArr);
            Bitmap nimg = new Bitmap(ms);
            return nimg;
        }
    }

    public class UserPictures
    {
        private List<UserPicture> Members = new List<UserPicture>();
        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            //foreach (UserPicture member in Members)
            //{
            //    if (member.ID == id)
            //        return true;
            //}
            int nCount = (from upt in Members where upt.ID == id select upt).Count();
            if (nCount > 0)
                return true;
            return false;
        }

        public void Add(UserPicture up)
        {
            lock (_syncLock)
            {
                if (up == null || up.ID < 0)
                    return;

                if (!Contains(up.ID))
                    Members.Add(up);
            }
        }

        public void Update(UserPicture up)
        {
            lock (_syncLock)
            {
                Remove(up.ID);
                Add(up);
            }
        }

        public List<UserPicture> GetUserPictures()
        {
            return Members;
        }

        public UserPicture GetUserPicture(int id)
        {
            //foreach (UserPicture member in Members)
            //{
            //    if (member.ID == id)
            //        return member;
            //}

            lock (_syncLock)
            {
                var collection = from upt in Members where upt.ID == id select upt;
                foreach (var item in collection)
                {
                    return (UserPicture)item;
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
                foreach (UserPicture item in Members)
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

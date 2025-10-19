using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 사용자 카드번호 정보
    /// </summary>
    public class UserMobileKey
    {
        /// <summary>
        /// 휴대폰번호
        /// </summary>
        public string MobilePhone { get; set; }

        /// <summary>
        /// 사용자 ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 국가코드
        /// </summary>
        public string CountryCode { get; set; }

        /// <summary>
        /// 키타입 : 0: 임시키, 1: 일반키  (cs 는 일반키만 사용함)
        /// </summary>
        public int KeyType { get; set; }

        /// <summary>
        /// 출입기간
        /// </summary>
        public string period { get; set; }

        /// <summary>
        /// 발급차수
        /// </summary>
        public int IssueCount { get; set; }

        /// <summary>
        /// 키번호
        /// </summary>
        public string KeyNo { get; set; }

        /// <summary>
        /// 즉시 발급 여부
        /// </summary>
        public int NowIssue { get; set; }

        /// <summary>
        /// UUID (KeyCode)
        /// </summary>
        public byte[] UUID  { get; set; }
    }

    public class UserMobileKeys
    {
        private List<UserMobileKey> Members = new List<UserMobileKey>();

        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            foreach (UserMobileKey member in Members)
            {
                if (member.ID == id)
                    return true;
            }

            return false;
        }

        public bool Contains(string phonenum)
        {
            foreach (UserMobileKey member in Members)
            {
                if (member.MobilePhone == phonenum)
                    return true;
            }
            //int nCount = (from usrCard in Members where usrCard.CardNum == card select usrCard).Count();
            //if (nCount > 0)
            //    return true;

            return false;
        }

        public bool Contains(int id, string PhoneNumber)
        {
            foreach (UserMobileKey member in Members)
            {
                if (member.ID == id && member.MobilePhone == PhoneNumber)
                    return true;
            }
            return false;
        }

        public void Add(UserMobileKey imkey)
        {
            lock (_syncLock)
            {
                if (string.IsNullOrEmpty(imkey.MobilePhone))
                    return;
                if (imkey.ID < 1)
                    return;

                if (!Contains(imkey.ID, imkey.MobilePhone))
                {
                    imkey.MobilePhone = imkey.MobilePhone.Replace("\0", "");
                    Members.Add(imkey);
                }
            }
        }

        public void Add(List<UserMobileKey> imkey)
        {
            lock (_syncLock)
            {
                if (imkey == null || imkey.Count == 0)
                    return;

                foreach (UserMobileKey ukey in imkey)
                {
                    if (string.IsNullOrEmpty(ukey.MobilePhone))
                        return;
                    if (ukey.ID < 1)
                        return;
                    if (!Contains(ukey.ID, ukey.MobilePhone))
                    {
                        ukey.MobilePhone = ukey.MobilePhone.Replace("\0", "");
                        Members.Add(ukey);
                    }
                }
            }
        }

        public void Adds(UserMobileKeys umks)
        {
            lock (_syncLock)
            {
                foreach (UserMobileKey ukey in umks.GetUserMobileKeys())
                {
                    if (string.IsNullOrEmpty(ukey.MobilePhone))
                        return;
                    if (ukey.ID < 1)
                        return;
                    if (!Contains(ukey.ID, ukey.MobilePhone))
                    {
                        ukey.MobilePhone = ukey.MobilePhone.Replace("\0", "");
                        Members.Add(ukey);
                    }
                }
            }
        }

        public void Update(UserMobileKey umk)
        {
            lock (_syncLock)
            {
                Remove(umk.ID, umk.MobilePhone);
                Add(umk);
            }
        }

        public void Updates(int id, UserMobileKeys umks)
        {
            Updates(id, umks.GetUserMobileKeys());
            //Remove(id);
            //foreach (UserCard uc in ucs.GetUserCards())
            //{
            //    Add(uc);
            //}
        }
        public void Updates(int id, List<UserMobileKey> umk)
        {
            Remove(id);
            foreach (UserMobileKey imkey in umk)
            {
                Add(imkey);
            }
        }

        public List<UserMobileKey> GetUserMobileKeys()
        {
            lock (_syncLock)
            {
                return Members;
            }
        }

        public List<UserMobileKey> GetUserMobileKeyList(int id)
        {
            lock (_syncLock)
            {
                List<UserMobileKey> empList = (from usrImkey in Members where usrImkey.ID == id select usrImkey).ToList();

                return empList;
            }
        }


        public UserMobileKeys GetUserMobileKeys(int id)
        {
            lock (_syncLock)
            {
                UserMobileKeys usrImkeys = new UserMobileKeys();

                foreach (UserMobileKey member in Members)
                {
                    if (member.ID == id)
                        usrImkeys.Add(member);
                }
                return usrImkeys;
            }
        }



        public int Count()
        {
            return Members.Count;
        }

        //public int Count(int id)
        //{
        //    lock (_syncLock)
        //    {
        //        List<UserCard> empList = (from  in Members where usrCard.ID == id select usrCard).ToList();

        //        return empList.Count;
        //    }
        //    return 0;
        //}

        public bool Remove(int id)
        {
            lock (_syncLock)
            {
                bool isTrue;
                do
                {
                    isTrue = false;
                    foreach (UserMobileKey item in Members)
                    {
                        if (item.ID == id)
                        {
                            isTrue = Members.Remove(item);
                            break;
                        }
                    }
                } while (isTrue);

            }
 
            return false;
        }


        public bool Remove(int id, string phonenum)
        {
            lock (_syncLock)
            {
                foreach (UserMobileKey item in Members)
                {
                    if (item.ID == id && item.MobilePhone == phonenum)
                    {
                        Members.Remove(item);
                    }
                }
                return true;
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

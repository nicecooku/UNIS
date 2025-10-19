using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 사용자 카드번호 정보
    /// </summary>
    public class UserCard
    {
        /// <summary>
        /// 카드 번호
        /// </summary>
        public string CardNum { get; set; }
        /// <summary>
        /// 사용자 ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 카드 Index * 특별히 카드를 구분할 필요가 있을 때 사용
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 동기화 Data 유효성 (0:무시)
        /// </summary>
        public int CheckData { get; set; }
    }

    public class UserCards
    {
        private List<UserCard> Members = new List<UserCard>();

        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            foreach (UserCard member in Members)
            {
                if (member.ID == id)
                    return true;
            }
            //int nCount = (from usrCard in Members where usrCard.ID == id select usrCard).Count();
            //if (nCount > 0)
            //    return true;

            return false;
        }

        public bool Contains(string card)
        {
            foreach (UserCard member in Members)
            {
                if (member.CardNum == card)
                    return true;
            }
            //int nCount = (from usrCard in Members where usrCard.CardNum == card select usrCard).Count();
            //if (nCount > 0)
            //    return true;

            return false;
        }

        public bool Contains(int id, string card)
        {
            foreach (UserCard member in Members)
            {
                if (member.ID == id && member.CardNum == card)
                    return true;
            }
            //int nCount = (from usrCard in Members where usrCard.CardNum == card && usrCard.ID == id select usrCard).Count();
            //if (nCount > 0)
            //    return true;
            return false;
        }

        public void Add(UserCard uc)
        {
            lock (_syncLock)
            {
                if (string.IsNullOrEmpty(uc.CardNum))
                    return;
                if (uc.ID < 1)
                    return;

                if (!Contains(uc.ID, uc.CardNum))
                {
                    uc.CardNum = uc.CardNum.Replace("\0", "");
                    Members.Add(uc);
                }
            }
        }

        public void Add(List<UserCard> ucs)
        {
            lock (_syncLock)
            {
                if (ucs == null || ucs.Count == 0)
                    return;

                foreach (UserCard uc in ucs)
                {
                    if (string.IsNullOrEmpty(uc.CardNum))
                        return;
                    if (uc.ID < 1)
                        return;
                    if (!Contains(uc.ID, uc.CardNum))
                    {
                        uc.CardNum = uc.CardNum.Replace("\0", "");
                        Members.Add(uc);
                    }
                }
            }
        }

        public void Adds(UserCards ucs)
        {
            lock (_syncLock)
            {
                foreach (UserCard uc in ucs.GetUserCards())
                {
                    if (string.IsNullOrEmpty(uc.CardNum))
                        return;
                    if (uc.ID < 1)
                        return;
                    if (!Contains(uc.ID, uc.CardNum))
                    {
                        uc.CardNum = uc.CardNum.Replace("\0", "");
                        Members.Add(uc);
                    }
                }
            }
        }

        public void Update(UserCard uc)
        {
            lock (_syncLock)
            {
                Remove(uc.ID, uc.CardNum);
                Add(uc);
            }
        }

        public void Updates(int id, UserCards ucs)
        {
            Updates(id, ucs.GetUserCards());
            //Remove(id);
            //foreach (UserCard uc in ucs.GetUserCards())
            //{
            //    Add(uc);
            //}
        }
        public void Updates(int id, List<UserCard> ucs)
        {
            Remove(id);
            foreach (UserCard uc in ucs)
            {
                Add(uc);
            }
        }

        public List<UserCard> GetUserCards()
        {
            lock (_syncLock)
            {
                return Members;
            }
        }

        public List<UserCard> GetUserCardList(int id)
        {
            //List<UserCard> ucs = new List<UserCard>();

            //foreach (UserCard member in Members)
            //{
            //    if (member.ID == id)
            //        ucs.Add(member);
            //}
            lock (_syncLock)
            {
                List<UserCard> empList = (from usrCard in Members where usrCard.ID == id select usrCard).ToList();

                return empList;
            }
        }


        public UserCards GetUserCards(int id)
        {
            lock (_syncLock)
            {
                UserCards usrCards = new UserCards();

                foreach (UserCard member in Members)
                {
                    if (member.ID == id)
                        usrCards.Add(member);
                }
                return usrCards;
            }
        }



        public int Count()
        {
            return Members.Count;
        }

        public int Count(int id)
        {
            lock (_syncLock)
            {
                List<UserCard> empList = (from usrCard in Members where usrCard.ID == id select usrCard).ToList();

                return empList.Count;
            }
            return 0;
        }

        public bool Remove(int id)
        {
            lock (_syncLock)
            {
                bool isTrue;
                do
                {
                    isTrue = false;
                    foreach (UserCard item in Members)
                    {
                        if (item.ID == id)
                        {
                            isTrue = Members.Remove(item);
                            break;
                        }
                    }
                } while (isTrue);

            }

            //foreach (UserCard item in Members)
            //{
            //    if (item.ID == id)
            //    {
            //        return Members.Remove(item);
            //    }
            //}
            return false;

            //List<UserCard> cardList = new List<UserCard>();

            //foreach (UserCard item in Members)
            //{
            //    if (item.ID != id)
            //    {
            //        cardList.Add(item);
            //    }
            //}
            //Members = cardList;
            //return true;
        }


        public bool Remove(int id, string card)
        {
            lock (_syncLock)
            {
                foreach (UserCard item in Members)
                {
                    if (item.ID == id && item.CardNum == card)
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

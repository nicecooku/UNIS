using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Net.Sockets;
using WebSockets.Server.WebSocket;
using WebSockets.Common;
using System.IO;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Runtime.Serialization.Json;
using System.Runtime.Serialization;
using unis.socket;
using unis.datamodel;
using unis.common;

namespace BEManager
{
    internal class QEMWebSocketService : WebSocketService
    {
        private readonly IWebSocketLogger _logger;


        public QEMWebSocketService(Stream stream, TcpClient tcpClient, string header, IWebSocketLogger logger)
            : base(stream, tcpClient, header, true, logger)
        {
            _logger = logger;
        }

        protected override void OnTextFrame(string text)
        {
            string response = "";

            if (text.IndexOf("uid") != -1 && text.IndexOf("name") != -1)
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(AddUserInfo));
                MemoryStream ms = new MemoryStream(System.Text.ASCIIEncoding.ASCII.GetBytes(text));
                AddUserInfo usr = (AddUserInfo)serializer.ReadObject(ms);

                string strID = usr.UID;
                string strName = usr.Name;

                if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strName))
                {
                    _logger.RegUser(Convert.ToInt32(strID), strName);
                    response = "Success";
                }
                else
                {
                    response = "Fail";
                }

                _logger.Information(this.GetType(), response);

            }
            else if (text.IndexOf("action") != -1)
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(UserActionInfo));
                MemoryStream ms = new MemoryStream(System.Text.ASCIIEncoding.ASCII.GetBytes(text));
                UserActionInfo delUsr = (UserActionInfo)serializer.ReadObject(ms);

                if (delUsr.Action == "3")
                {
                    int uid = Convert.ToInt32(delUsr.UID);
                    DBFunction dbFunction = new DBFunction();
                    bool isSuccess = dbFunction.DBDeleteEmploye(uid);
                    if (isSuccess)
                    {
                        SystemConfig.UserInfo.Remove(uid);
                        SystemConfig.EmployeeInfo.Remove(uid);
                        //SystemConfig.UserCardInfo.Remove(uid);
                        //SystemConfig.UserFingerInfo.Remove(uid);
                        //SystemConfig.UserPictureInfo.Remove(uid);
                        //SystemConfig.UserFaceInfo.Remove(uid);                                


                        dbFunction.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, uid, "****", "");

                        Global.BioAPI_fastSearch.RemoveUser((uint)uid);

                        _logger.Information(this.GetType(), string.Format("[DELETE] Success UID:{0}", uid));
                        response = "Success";
                    }
                    else
                    {
                        _logger.Information(this.GetType(), string.Format("[DELETE] Fail UID:{0}", uid));
                        response = "Fail";
                    }
                }
                else if (delUsr.Action == "1" || delUsr.Action == "2")
                {

                    string strID = delUsr.UID;
                    string strName = "";

                    if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strName))
                    {
                        _logger.RegUser(Convert.ToInt32(strID), strName);
                        response = "Success";
                    }
                    else
                    {
                        response = "Fail";
                    }

                    _logger.Information(this.GetType(), response);
                }
            }
            else
            {
                response = "Fail";
            }

            base.Send(response); // 결과 전송       

        }



    }

    [DataContract]
    public class AddUserInfo // 사용자 추가
    {
        [DataMember(Name = "uid", IsRequired = true)]
        public string UID;
        [DataMember(Name = "name", IsRequired = true)]
        public string Name;

    }

    [DataContract]
    public class UserActionInfo // 사용자 삭제 이벤트 받음
    {
        [DataMember(Name = "action", IsRequired = true)]
        public string Action;
        [DataMember(Name = "uid", IsRequired = true)]
        public string UID;

    }
}

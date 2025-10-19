using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class MailConfig
    {
        public int nMailFlag { get; set; }
        public int nMailPort { get; set; }
        public int nDisconnect { get; set; }
        public int nCoverOpen { get; set; }
        public int nDoorPick { get; set; }
        public int nNotClose { get; set; }
        public int nLockError { get; set; }
        public int nEmergency { get; set; }
        public int nExternal { get; set; }
        public int nBlacklist { get; set; }
        public int nCounterError { get; set; }
        public int nTailGateError { get; set; }
        public int nMailSecurity { get; set; }
        public int nNoPermission { get; set; }

        public int nDuress { get; set; }
        //public int nACUAlarm { get; set; }
        public int nMatchingFail { get; set; }

        public int nAttachPicture { get; set; }
        public int nSecurity { get; set; }
        public string sMailServer { get; set; }
        public string sMailID { get; set; }
        public string sMailPWD { get; set; }
        public string sMailSender { get; set; }
        public string sMailFROM { get; set; }
        public string sMailTO { get; set; }
        public string sMailCC { get; set; }
        public string sMailBCC { get; set; }

        private ACUAlarmInfo ACUAlarmField;

        public ACUAlarmInfo ACUAlarm
        {
            get
            {
                return ACUAlarmField;
            }
            set
            {
                ACUAlarmField = value;
            }
        }

        public MailConfig()
        {
            ACUAlarmField = new ACUAlarmInfo();
        }
    }
}

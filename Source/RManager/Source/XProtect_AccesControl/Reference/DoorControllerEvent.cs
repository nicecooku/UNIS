using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XProtect_AccesControl.Reference
{
    public partial class DoorControllerEvent : BaseEvent
    {
        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private /*System.Guid*/int DoorIdField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private /*System.Guid*/int UserIdField;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public /*System.Guid*/int DoorId
        {
            get
            {
                return this.DoorIdField;
            }
            set
            {
                if ((this.DoorIdField.Equals(value) != true))
                {
                    this.DoorIdField = value;
                    this.RaisePropertyChanged("DoorId");
                }
            }
        }

        [System.Runtime.Serialization.DataMemberAttribute()]
        public /*System.Guid*/int UserId
        {
            get
            {
                return this.UserIdField;
            }
            set
            {
                if ((this.UserIdField.Equals(value) != true))
                {
                    this.UserIdField = value;
                    this.RaisePropertyChanged("UserId");
                }
            }
        }
    }
}

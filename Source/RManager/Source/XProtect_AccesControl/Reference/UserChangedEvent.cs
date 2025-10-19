using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XProtect_AccesControl.Reference
{
    public partial class UserChangedEvent : BaseEvent
    {

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private /*System.Guid*/int UserIdField;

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

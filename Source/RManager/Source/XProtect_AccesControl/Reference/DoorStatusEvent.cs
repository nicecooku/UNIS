using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XProtect_AccesControl.Reference
{
    public partial class DoorStatusEvent : BaseEvent
    {
        //VideoOS.Platform.Data.BaseEvent

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private DoorStatus StatusField;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public DoorStatus Status
        {
            get
            {
                return this.StatusField;
            }
            set
            {
                if ((object.ReferenceEquals(this.StatusField, value) != true))
                {
                    this.StatusField = value;
                    this.RaisePropertyChanged("Status");
                }
            }
        }
    }
}

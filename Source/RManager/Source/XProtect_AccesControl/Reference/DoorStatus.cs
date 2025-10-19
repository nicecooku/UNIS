using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XProtect_AccesControl.Reference
{
    public class DoorStatus
    {
        [System.NonSerializedAttribute()]
        private System.Runtime.Serialization.ExtensionDataObject extensionDataField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private /*System.Guid*/int DoorIdField;

        //[System.Runtime.Serialization.OptionalFieldAttribute()]
        //private bool IsLockedField;

        //[System.Runtime.Serialization.OptionalFieldAttribute()]
        //private bool IsOpenField;


        public bool AccessPoint { get; set; }
        public bool Command { get; set; }
        public bool Controller { get; set; }
        public bool ControllerConnected { get; set; }
        public bool ControllerDisconnected { get; set; }
        public bool ControllerUnknown { get; set; }
        public bool Door { get; set; }
        public bool DoorClosed { get; set; }
        public bool DoorClosedLocked { get; set; }
        public bool DoorClosedUnlocked { get; set; }
        public bool DoorError { get; set; }
        public bool DoorOpen { get; set; }
        public bool DoorOpenLocked { get; set; }
        public bool DoorOpenUnlocked { get; set; }
        public bool DoorUnknown { get; set; }
        public bool None { get; set; }
        public bool Server { get; set; }
        public bool ServerConnected { get; set; }
        public bool ServerDisconnected { get; set; }
        public bool ServerUnknown { get; set; }

        //public bool IsOpen { get; set; }
        //public bool IsLock { get; set; }
        //public bool IsUnlock { get; set; }
        //public bool IsClosed { get; set; }
        //public bool ServerConnected { get; set; }




        [global::System.ComponentModel.BrowsableAttribute(false)]
        public System.Runtime.Serialization.ExtensionDataObject ExtensionData
        {
            get
            {
                return this.extensionDataField;
            }
            set
            {
                this.extensionDataField = value;
            }
        }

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

        //[System.Runtime.Serialization.DataMemberAttribute()]
        //public bool IsLocked
        //{
        //    get
        //    {
        //        return this.IsLockedField;
        //    }
        //    set
        //    {
        //        if ((this.IsLockedField.Equals(value) != true))
        //        {
        //            this.IsLockedField = value;
        //            this.RaisePropertyChanged("IsLocked");
        //        }
        //    }
        //}

        //[System.Runtime.Serialization.DataMemberAttribute()]
        //public bool IsOpen
        //{
        //    get
        //    {
        //        return this.IsOpenField;
        //    }
        //    set
        //    {
        //        if ((this.IsOpenField.Equals(value) != true))
        //        {
        //            this.IsOpenField = value;
        //            this.RaisePropertyChanged("IsOpen");
        //        }
        //    }
        //}

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void RaisePropertyChanged(string propertyName)
        {
            System.ComponentModel.PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
            if ((propertyChanged != null))
            {
                propertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
            }
        }
    }
}

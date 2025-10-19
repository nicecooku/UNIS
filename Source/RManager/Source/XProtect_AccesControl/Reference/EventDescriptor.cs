using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XProtect_AccesControl.Reference
{
    public partial class EventDescriptor : object, System.Runtime.Serialization.IExtensibleDataObject, System.ComponentModel.INotifyPropertyChanged
    {

        [System.NonSerializedAttribute()]
        private System.Runtime.Serialization.ExtensionDataObject extensionDataField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private /*System.Guid*/ string EventIdField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private string EventNameField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private string SourceTypeField;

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
        public /*System.Guid*/ string EventId
        {
            get
            {
                return this.EventIdField;
            }
            set
            {
                //if ((this.EventIdField.Equals(value) != true))
                if ((object.ReferenceEquals(this.EventIdField, value) != true))
                {
                    this.EventIdField = value;
                    this.RaisePropertyChanged("EventId");
                }
            }
        }

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string EventName
        {
            get
            {
                return this.EventNameField;
            }
            set
            {
                if ((object.ReferenceEquals(this.EventNameField, value) != true))
                {
                    this.EventNameField = value;
                    this.RaisePropertyChanged("EventName");
                }
            }
        }

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string SourceType
        {
            get
            {
                return this.SourceTypeField;
            }
            set
            {
                if ((object.ReferenceEquals(this.SourceTypeField, value) != true))
                {
                    this.SourceTypeField = value;
                    this.RaisePropertyChanged("SourceType");
                }
            }
        }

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

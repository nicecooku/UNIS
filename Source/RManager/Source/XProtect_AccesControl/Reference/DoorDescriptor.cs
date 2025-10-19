using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XProtect_AccesControl.Reference
{
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.CodeDom.Compiler.GeneratedCodeAttribute("System.Runtime.Serialization", "4.0.0.0")]
    [System.Runtime.Serialization.DataContractAttribute(Name = "DoorDescriptor", Namespace = "http://schemas.datacontract.org/2004/07/DemoACServerApplication")]
    [System.SerializableAttribute()]
    public partial class DoorDescriptor : object, System.Runtime.Serialization.IExtensibleDataObject, System.ComponentModel.INotifyPropertyChanged
    {

        [System.NonSerializedAttribute()]
        private System.Runtime.Serialization.ExtensionDataObject extensionDataField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private /*System.Guid*/int DoorIdField;

        [System.Runtime.Serialization.OptionalFieldAttribute()]
        private string DoorNameField;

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

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string DoorName
        {
            get
            {
                return this.DoorNameField;
            }
            set
            {
                if ((object.ReferenceEquals(this.DoorNameField, value) != true))
                {
                    this.DoorNameField = value;
                    this.RaisePropertyChanged("DoorName");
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

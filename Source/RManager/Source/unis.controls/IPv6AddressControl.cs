using System;
using System.Windows.Forms;


using unis.controls.text;


namespace unis.controls
{
    public class IPv6AddressControl : FlexFieldControl
    {
        public IPv6AddressControl()
        {
            // the format of this control is 'ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff'

            // set FieldCount first
            //
            FieldCount = 8;

            // every field is 4 digits max
            //
            SetMaxLength(4);

            // every separator is ':'...
            //
            SetSeparatorText(":");

            // except for the first and last separators
            //
            SetSeparatorText(0, String.Empty);
            SetSeparatorText(FieldCount, String.Empty);

            // the value format is hexadecimal
            //
            SetValueFormat(ValueFormat.Hexadecimal);

            // use leading zeros for every field
            //
            SetLeadingZeros(true);

            // use lowercase only
            //
            SetCasing(CharacterCasing.Lower);

            // add ':' key to cede focus for every field
            //
            KeyEventArgs e = new KeyEventArgs(Keys.OemSemicolon);
            AddCedeFocusKey(e);

            // this should be the last thing
            //
            Size = MinimumSize;
        }
    }
}

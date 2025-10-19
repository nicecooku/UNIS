using System;
using System.Windows.Forms;

using unis.controls.text;


namespace unis.controls
{
    public class StartEndTimeControl : FlexFieldControl
    {
        public StartEndTimeControl()
        {
            // the format of this control is '(999) 999-9999'

            // set FieldCount first
            //
            FieldCount = 4;

            // every field is 3 digits max...
            //
            SetMaxLength(2);

            // except for the last field
            //
            //SetMaxLength( FieldCount - 1, 4 );

            // first separator is '('...
            //
            //SetSeparatorText( 0, ":" );

            // second separator is ')'...
            //
            //SetSeparatorText( 1, "~ " );

            // third separator is '-'...
            //
            //SetSeparatorText( 2, ":" );

            SetSeparatorText(":");
            SetSeparatorText(FieldCount - 2, "~");

            SetSeparatorText(0, String.Empty);

            // and the last is ''
            //
            SetSeparatorText(FieldCount, String.Empty);
            SetLeadingZeros(true);

            //SetValueFormat(ValueFormat.Hexadecimal);

            SetRange(0, 0, 23);
            SetRange(1, 0, 59);
            SetRange(2, 0, 23);
            SetRange(3, 0, 59);

            // the ')' key is the same as the '0' key so it cannot be added as a
            // cede focus key to the first field

            // add '-' keys to cede focus to the second field
            //
            KeyEventArgs e = new KeyEventArgs(Keys.OemPeriod);
            AddCedeFocusKey(e);
            e = new KeyEventArgs(Keys.Decimal);
            AddCedeFocusKey(e);

            // this should be the last thing
            //
            Size = MinimumSize;

        }
    }
}

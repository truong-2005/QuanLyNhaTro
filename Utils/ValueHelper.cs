using System;

namespace PhanMemQuanLyNhaTro.UI.Utils
{
    public static class ValueHelper
    {
        // int? -> int, nếu null thì trả defaultValue
        public static int ToInt(int? value, int defaultValue = 0)
            => value ?? defaultValue;

        // object -> int (ComboBox.SelectedValue, DataGridView cell)
        public static int ToInt(object? value, int defaultValue = 0)
        {
            if (value == null || value == DBNull.Value) return defaultValue;
            return Convert.ToInt32(value);
        }
    }
}

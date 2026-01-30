using System;

namespace PhanMemQuanLyNhaTro.Utils
{
    public static class Guard
    {
        public static string TrimOrEmpty(string? s)
            => (s ?? string.Empty).Trim();

        public static bool IsBlank(string? s)
            => string.IsNullOrWhiteSpace(s);

        // Giúp fix lỗi int? -> int nhanh
        public static int IntOrZero(int? v) => v ?? 0;

        // Convert SelectedValue / CellValue kiểu object -> int
        public static int ToInt(object? value, int fallback = 0)
        {
            if (value == null || value == DBNull.Value) return fallback;
            return Convert.ToInt32(value);
        }
    }
}

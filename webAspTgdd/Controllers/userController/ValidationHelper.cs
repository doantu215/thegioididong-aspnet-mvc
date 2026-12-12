using System.Text.RegularExpressions;

namespace webAspTgdd.Helpers
{
    public static class ValidationHelper
    {
        /// <summary>
        /// Kiểm tra Email hợp lệ (Phải có @ và dấu chấm)
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Regex đảm bảo có @, có dấu chấm ở domain (VD: test@gmail.com)
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>
        /// Kiểm tra Số điện thoại Việt Nam (Đúng 10 số, đầu số hợp lệ)
        /// </summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Loại bỏ khoảng trắng
            phone = phone.Trim();

            // Đầu số: 03, 05, 07, 08, 09 (Viettel, Mobi, Vina...)
            // Theo sau là 8 chữ số (Tổng 10 số)
            return Regex.IsMatch(phone, @"^(03|05|07|08|09)[0-9]{8}$");
        }
    }
}
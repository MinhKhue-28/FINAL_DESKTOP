using System;
using System.Security.Cryptography;

namespace FINAL_DESKTOP.Common
{
    // Băm và kiểm tra mật khẩu, dùng chung cho Đăng nhập, Đăng kí và Đổi mật khẩu
    // Trong DB chỉ lưu chuỗi băm dạng PBKDF2-SHA256$600000$salt$mã băm, không lưu mật khẩu thật
    internal static class MatKhau
    {
        // So mật khẩu người dùng gõ với chuỗi băm trong DB: băm lại bằng đúng salt cũ rồi so từng byte
        internal static bool KiemTraMatKhau(string matKhau, string hash)
        {
            string[] phan = hash.Split('$');
            if (phan.Length != 4 || phan[0] != "PBKDF2-SHA256" || phan[1] != "600000")
                throw new FormatException("Sai định dạng MatKhauHash.");

            byte[] salt = Convert.FromBase64String(phan[2]);
            byte[] daLuu = Convert.FromBase64String(phan[3]);
            if (salt.Length != 16 || daLuu.Length != 32)
                throw new FormatException("Sai độ dài MatKhauHash.");

            using (var bam = new Rfc2898DeriveBytes(matKhau, salt, 600000, HashAlgorithmName.SHA256))
            {
                byte[] vuaBam = bam.GetBytes(32);
                // So hết 32 byte rồi mới kết luận, không dừng ở byte sai đầu tiên
                int khac = 0;
                for (int i = 0; i < 32; i++)
                    khac |= vuaBam[i] ^ daLuu[i];
                return khac == 0;
            }
        }

        // Tạo chuỗi băm mới cho mật khẩu: lấy salt ngẫu nhiên 16 byte, băm 600000 vòng
        internal static string BamMatKhau(string matKhau)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var bam = new Rfc2898DeriveBytes(matKhau, salt, 600000, HashAlgorithmName.SHA256))
            {
                return "PBKDF2-SHA256$600000$" + Convert.ToBase64String(salt)
                    + "$" + Convert.ToBase64String(bam.GetBytes(32));
            }
        }
    }
}

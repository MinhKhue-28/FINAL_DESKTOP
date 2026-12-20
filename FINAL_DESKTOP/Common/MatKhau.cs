using System;
using System.Security.Cryptography;

namespace FINAL_DESKTOP.Common
{
    internal static class MatKhau
    {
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
                int khac = 0;
                for (int i = 0; i < 32; i++)
                    khac |= vuaBam[i] ^ daLuu[i];
                return khac == 0;
            }
        }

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

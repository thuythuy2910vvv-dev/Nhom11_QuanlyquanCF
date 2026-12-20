using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Nhom11_QuanlyquanCF.Class
{
    internal class Matkhauhelper
    {
        public static class MatKhauHelper
        {
            // Trả về SHA-256 dạng 64 ký tự hex in hoa
            public static string Bam(string matKhau)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                    StringBuilder sb = new StringBuilder();
                    foreach (byte b in hash)
                        sb.Append(b.ToString("X2"));
                    return sb.ToString();
                }
            }
        }
    }
}

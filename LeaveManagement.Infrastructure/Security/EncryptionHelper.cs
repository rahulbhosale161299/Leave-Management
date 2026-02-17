using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Infrastructure.Security.Interfaces;

namespace LeaveManagement.Infrastructure.Security
{
    public class EncryptionHelper : IEncryptionHelper
    {
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("LeaveManagementSalt1234");

        public string Encrypt(string plainText, string password)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            using var keyDerivation = new Rfc2898DeriveBytes(password, Salt, 10000, HashAlgorithmName.SHA256);
            using var aes = Aes.Create();

            aes.Key = keyDerivation.GetBytes(32);
            aes.IV = keyDerivation.GetBytes(16);

            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);

            cs.Write(plainBytes, 0, plainBytes.Length);
            cs.FlushFinalBlock();

            return Convert.ToBase64String(ms.ToArray());
        }

        public string Decrypt(string cipherText, string password)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using var keyDerivation = new Rfc2898DeriveBytes(password, Salt, 10000, HashAlgorithmName.SHA256);
            using var aes = Aes.Create();

            aes.Key = keyDerivation.GetBytes(32);
            aes.IV = keyDerivation.GetBytes(16);

            using var ms = new MemoryStream(cipherBytes);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }
    }
}

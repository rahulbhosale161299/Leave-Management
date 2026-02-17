using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Infrastructure.Security.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LeaveManagement.Infrastructure.Security
{
    public class ConnectionStringEncryptor : IConnectionStringEncryptor
    {
        private readonly IEncryptionHelper _encryptionHelper;
        private readonly string _encryptionKey;
        private const string Prefix = "encrypted:";

        public ConnectionStringEncryptor(IConfiguration configuration, IEncryptionHelper encryptionHelper)
        {
            _encryptionHelper = encryptionHelper;
            _encryptionKey = configuration["Encryption:Key"]
                ?? throw new InvalidOperationException("Encryption key not configured");
        }

        public string EncryptConnectionString(string connectionString)
        {
            var encrypted = _encryptionHelper.Encrypt(connectionString, _encryptionKey);
            return $"{Prefix}{encrypted}";
        }

        public string DecryptConnectionString(string encryptedConnectionString)
        {
            if (string.IsNullOrEmpty(encryptedConnectionString))
                return encryptedConnectionString;

            if (!encryptedConnectionString.StartsWith(Prefix))
                return encryptedConnectionString;

            var encrypted = encryptedConnectionString[Prefix.Length..];
            return _encryptionHelper.Decrypt(encrypted, _encryptionKey);
        }

        public string GetDecryptedConnectionString(IConfiguration configuration, string name = "DefaultConnection")
        {
            var connectionString = configuration.GetConnectionString(name);
            return DecryptConnectionString(connectionString);
        }
    }
}

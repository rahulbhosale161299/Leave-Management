using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace LeaveManagement.Infrastructure.Security.Interfaces
{
    public interface IConnectionStringEncryptor
    {
        string EncryptConnectionString(string connectionString);
        string DecryptConnectionString(string encryptedConnectionString);
        string GetDecryptedConnectionString(IConfiguration configuration, string name = "DefaultConnection");
    }
}

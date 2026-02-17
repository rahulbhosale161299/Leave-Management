using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Infrastructure.Security.Interfaces
{
    public interface IEncryptionHelper
    {
        string Encrypt(string plainText, string password);
        string Decrypt(string cipherText, string password);
    }
}

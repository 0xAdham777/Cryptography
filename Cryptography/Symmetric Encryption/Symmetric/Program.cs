using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Symmetric
{
    internal class Program
    {

        static string Encrypt(string plainText, string Key)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = new byte[aes.BlockSize / 8];
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                        {

                            swEncrypt.Write(plainText);
                        }
                        return Convert.ToBase64String(msEncrypt.ToArray());
                    }
                }
            }
        }
        static string Decrypt(string cipherText, string Key)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = new byte[aes.BlockSize / 8];
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var msdecrypt = new System.IO.MemoryStream(Convert.FromBase64String(cipherText)))
                {
                    using (var csdecrypt = new CryptoStream(msdecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srdecrypt = new System.IO.StreamReader(csdecrypt))
                        {
                            return srdecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }



        static void Main(string[] args)
        {

            string OriginalData = "Good Bay";
            string Key = "1234567890123456";

            string encryptedData = Encrypt(OriginalData, Key);
            string decryptedData = Decrypt(encryptedData, Key);

            Console.WriteLine($"OriginalData: {OriginalData}");
            Console.WriteLine($"encryptedData: {encryptedData}");
            Console.WriteLine($"decryptedData: {decryptedData}");
            Console.ReadKey();

        }
    }
}

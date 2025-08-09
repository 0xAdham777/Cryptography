using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hashing
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string data = "Hello";
            string hashData = ComputeHash(data);

            Console.WriteLine($"Original:{data}");
            Console.WriteLine($"hashed:{hashData}");
            
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.ReadKey();
        }
        static string ComputeHash(string input)
        {
            using (SHA256 sHA256 = SHA256.Create())
            {
                Byte[] hashBytes = sHA256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }



    }
}


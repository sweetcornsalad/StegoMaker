using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace databaseutils_test
{
    internal class Program2
    {
        static void Main()
        {
            string obfuscatorPath = "C:\\Users\\ethan\\OneDrive\\Desktop\\blob.bmp";
            string secretPath = "C:\\Users\\ethan\\OneDrive\\Desktop\\secret.txt";

            ISteg test = new F5();

            test.Encode(secretPath, obfuscatorPath);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace databaseutils_test
{
    internal interface ISteg
    {
        bool Encode(string secretFilePath, string obfuscatorFilePath);
        string Decode(string stegoPath);
    }
}



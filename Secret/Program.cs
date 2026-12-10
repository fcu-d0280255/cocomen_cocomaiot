using Binodata.Web.Common.SymmetryEncryption;
using System;


namespace Secret
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine( EncryptionTools.barCode.Decrypto( args[0] )  );
        }
    }
}

using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace ProjectBasics.Helpers
{
    public static class SifrelemeYardimcisi
    {
        public static string SifreHashle(string sifre, out string tuz)
        {
            // 128 bit (16 byte) rastgele bir tuz oluşturur.
            byte[] tuzBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tuzBytes);
            }
            tuz = Convert.ToBase64String(tuzBytes);

            // Rfc2898DeriveBytes algoritmasını kullanarak şifreyi hashler.
            string hashedSifre = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: sifre,
                salt: tuzBytes,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32));

            return hashedSifre;
        }
        public static bool SifreDogrula(string girilenSifre, string sakliSifreHash, string sakliSifreTuzu)
        {
            // Tuz değerini Base64 string'den byte dizisine çevirir.
            byte[] tuzBytes = Convert.FromBase64String(sakliSifreTuzu);

            // Girilen şifreyi, veritabanındaki tuz ile hashler.
            string girilenSifreHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: girilenSifre,
                salt: tuzBytes,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32));

            // Hashlenmiş şifreleri karşılaştırır.
            return girilenSifreHash == sakliSifreHash;
        }
    }
}

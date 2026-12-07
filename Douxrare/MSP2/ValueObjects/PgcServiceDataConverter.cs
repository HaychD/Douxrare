using Douxrare.Extensions;
using System.Security.Cryptography;

namespace Douxrare.MSP2.ValueObjects
{
    public static class PgcServiceDataConverter
    {
        public static string GenerateSignatureFromBson(byte[] bsonData)
        {
            if (TokenInfo.byteSalt == null)
                return "3";

            string text;

            using(HMACSHA256 hmacsha = new HMACSHA256(TokenInfo.byteSalt))
                text = Base64.Encode(hmacsha.ComputeHash(bsonData));

            return "3" + text;
        }
    }
}

using Newtonsoft.Json.Bson;
using Newtonsoft.Json;
using System;
using System.IO;

namespace Douxrare.Extensions
{
    public static class Bson
    {
        public static byte[] ToBson<TNominalType>(this TNominalType obj)
        {
            byte[] array;
            using(MemoryStream memoryStream = new MemoryStream())
            {
                using(BsonDataWriter bsonWriter = new BsonDataWriter(memoryStream))
                {
                    new JsonSerializer().Serialize(bsonWriter, obj);
                    array = memoryStream.ToArray();
                }
            }
            return array;
        }

        public static T BsonConvert<T>(this string obj)
        {
            return Convert.FromBase64String(obj).BsonConvert<T>();
        }

        public static T BsonConvert<T>(this byte[] obj)
        {
            T t;
            using(MemoryStream memoryStream = new MemoryStream(obj))
            {
                using(BsonDataReader bsonReader = new BsonDataReader(memoryStream))
                {
                    t = new JsonSerializer().Deserialize<T>(bsonReader);
                }
            }
            return t;
        }
    }
}

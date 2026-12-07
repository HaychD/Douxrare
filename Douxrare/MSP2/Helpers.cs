using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Drawing;
using Newtonsoft.Json;
using Douxrare.MSP2.ValueObjects;
using System.Linq;

namespace Douxrare.MSP2
{
    public static class Helpers
    {

        public static T MapToClass<T>(this JToken itemData, params JsonConverter[] converters)
            => JsonConvert.DeserializeObject<T>(itemData.ToString(), converters);

        public static void SyncInventoryData(this AvatarItem[] avatarItems, in JToken[] itemList)
        {
            if(avatarItems is null || itemList is null || avatarItems?.Length != itemList?.Length)
            {
                File.WriteAllText("itemInventorySearch_DEBUG.json", JsonConvert.SerializeObject(avatarItems, Formatting.Indented));
                File.WriteAllText("itemInventory_DEBUG.json", itemList.ToString());
                throw new Exception($"Avatar items are either null or their lengths don't match.\n\nItems1Len => {avatarItems.Length}\nItems2Len => {itemList.Length}\n\nComparison files have been generated to send to the developer.");
            }

            for(int i = 0; i < avatarItems.Length; i++)
            {
                avatarItems[i].InventoryId = itemList[i]["id"].Value<string>();

                if((bool)(itemList[i].Value<JObject>()?.ContainsKey("additionalData")) && (bool)(itemList[i]["additionalData"].Value<JObject>()?.ContainsKey("NebulaData")))
                    // Has colors, sync with lookuplist
                    avatarItems[i].colors = new JArray(itemList[i]["additionalData"]["NebulaData"]["Colors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim()))));
            }
        }

        public static byte[] GetBytesFromImage(Image imageIn)
        {
            using(var ms = new MemoryStream())
            {
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        public static dynamic HexToRgba(string hex)
        {
            if (hex.StartsWith("#"))
                hex = hex.Substring(1);

            if (hex.Length != 6 && hex.Length != 8)
                throw new ArgumentException($"Invalid hex color code. => {hex}");

            int r = Convert.ToInt32(hex.Substring(0, 2), 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);
            int a = hex.Length == 8 ? Convert.ToInt32(hex.Substring(6, 2), 16) : 255;

            float rFloat = r / 255f;
            float gFloat = g / 255f;
            float bFloat = b / 255f;
            float aFloat = a / 255f;

            return new { r = rFloat, g = gFloat, b = bFloat, a = aFloat };
        }

        public static string RgbaToHex(float r, float g, float b, float a)
        {
            r = Clamp(r, 0f, 1f);
            g = Clamp(g, 0f, 1f);
            b = Clamp(b, 0f, 1f);
            a = Clamp(a, 0f, 1f);

            int rInt = (int)(r * 255);
            int gInt = (int)(g * 255);
            int bInt = (int)(b * 255);
            int aInt = (int)(a * 255);

            string hexR = rInt.ToString("X2");
            string hexG = gInt.ToString("X2");
            string hexB = bInt.ToString("X2");
            string hexA = aInt.ToString("X2");

            return a < 1.0f ? $"#{hexR}{hexG}{hexB}{hexA}" : $"#{hexR}{hexG}{hexB}";
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;

            return value;
        }

    }
}

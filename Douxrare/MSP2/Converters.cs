using Douxrare.MSP2.ValueObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Douxrare.MSP2
{
    public static class Converters
    {

        public class ItemLookupConverter : JsonConverter<AvatarItem>
        {
            public override AvatarItem ReadJson(JsonReader reader, Type objectType, AvatarItem existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                JObject obj = JObject.Load(reader);
                AvatarItem item;
                bool hasAdditionalData = obj.ContainsKey("additionalData");
                string itemType = !hasAdditionalData || !obj["additionalData"].Value<JObject>().ContainsKey("MSP2Data") ? "unknown" : (!obj["additionalData"]["MSP2Data"].Value<JObject>().ContainsKey("Type") ? (obj["additionalData"]["MSP2Data"].Value<JObject>().ContainsKey("AvatarProperty") ? obj["additionalData"]["MSP2Data"]["AvatarProperty"].Value<string>() : "unknown") : obj["additionalData"]["MSP2Data"]["Type"].Value<string>());

                switch(itemType.ToLower())
                {
                    case "skincolor":
                        item = new AvatarSkinColor()
                        {
                            ItemId = obj["id"].Value<string>(),
                            colors = null
                        };
                        break;
                    case "nailcolor":
                        item = new AvatarNailColor()
                        {
                            ItemId= obj["id"].Value<string>(),
                            colors = null
                        };
                        break;
                    case "eyes":
                        item = new AvatarEyesItem()
                        {
                            ItemId = obj["id"].Value<string>(),
                            Asset = obj["graphicsResourceIdentifier"].Value<string>()
                        };
                        break;
                    case "accessory":
                    case "accessories":
                    case "mouth":
                    case "nose":
                        item = new AvatarSizableItem()
                        {
                            ItemId = obj["id"].Value<string>(),
                            Asset = obj["graphicsResourceIdentifier"].Value<string>()
                        };
                        break;
                    default:
                        item = new AvatarItem()
                        {
                            ItemId = obj["id"].Value<string>(),
                            Asset = obj["graphicsResourceIdentifier"].Value<string>()
                        };
                        break;
                }

                // Deserialize Types. Only add the 1 for now.
                item.Types.Add(itemType);

                // Deserialize colors properly using object type names
                // Default is for anything thats a normal AvatarItem if its valid
                switch(item.CLN)
                {
                    case "AvatarSkinColor":
                        (item as AvatarSkinColor).SkinColor = string.IsNullOrEmpty(obj["additionalData"]["NebulaData"]["DefaultColors"].Value<string>()) ? obj["additionalData"]["MSP2Data"]["Colors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim()))).FirstOrDefault()
                        : obj["additionalData"]["NebulaData"]["DefaultColors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim()))).FirstOrDefault();
                        break;
                    case "AvatarNailColor":
                        (item as AvatarNailColor).NailColor = string.IsNullOrEmpty(obj["additionalData"]["NebulaData"]["DefaultColors"].Value<string>()) ? obj["additionalData"]["MSP2Data"]["Colors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim()))).FirstOrDefault()
                        : obj["additionalData"]["NebulaData"]["DefaultColors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim()))).FirstOrDefault();
                        break;
                    default:
                        if(hasAdditionalData && obj["additionalData"]["NebulaData"].Value<JObject>().ContainsKey("DefaultColors"))
                            item.colors = string.IsNullOrEmpty(obj["additionalData"]["NebulaData"]["DefaultColors"].Value<string>()) ? (obj["additionalData"]["MSP2Data"].Value<JObject>().ContainsKey("Colors") ? new JArray(obj["additionalData"]["MSP2Data"]["Colors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim())))) : new JArray())
                            : new JArray(obj["additionalData"]["NebulaData"]["DefaultColors"].Value<string>().Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color.Trim()))));
                        break;
                }

                // Deserialize TagIds
                foreach(var tag in obj["tags"].Value<JArray>())
                    item.TagIds.Add(tag["id"].Value<string>());

                return item;
            }

            public override void WriteJson(JsonWriter writer, AvatarItem value, JsonSerializer serializer)
            {
                throw new NotImplementedException();
            }
        }

        public class AvatarJsonConverter
        {
            public string Serialize(Avatar avatar, bool indented = false)
            {
                try
                {
                    var itemArray = avatar?.items != null
                ? avatar.items.Select(items =>
                {
                    if (!(items is null))
                    {
                        var json = JToken.Parse(JsonConvert.SerializeObject(items));
                        json["CLN"].Parent.Remove();

                        return new
                        {
                            Key = items.CLN,
                            Json = json.ToString(0)
                        };
                    }

                    return default;
                }).ToArray()
                : new object[0];

                    var skinColorJson = JToken.Parse(JsonConvert.SerializeObject(avatar?.skinColor));
                    var nailColorJson = JToken.Parse(JsonConvert.SerializeObject(avatar?.nailColor));

                    if (skinColorJson.Type != JTokenType.Null)
                        skinColorJson["CLN"].Parent.Remove();

                    if (nailColorJson.Type != JTokenType.Null)
                        nailColorJson["CLN"].Parent.Remove();

                    var avatarObject = new
                    {
                        avatar?.gender,
                        skinColor = avatar?.skinColor == null ? null : new { Key = avatar?.skinColor?.CLN, Json = skinColorJson.ToString(0) },
                        nailColor = avatar?.nailColor == null ? null : new { Key = avatar?.nailColor?.CLN, Json = nailColorJson.ToString(0) },
                        items = itemArray,
                    };

                    string jsonContent = JsonConvert.SerializeObject(avatarObject, indented ? Formatting.Indented : Formatting.None);
                    return JsonConvert.SerializeObject(new { Key = "Avatar", Json = jsonContent }, indented ? Formatting.Indented : Formatting.None);
                }
                catch(Exception z) { MessageBox.Show(z.Message, "Error W/Serialization", MessageBoxButtons.OK, MessageBoxIcon.Error); return null; }
            }
        }

    }
}

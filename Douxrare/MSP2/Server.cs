using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Specialized;
using Douxrare.MSP2.ValueObjects;
using Douxrare.Extensions;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;

namespace Douxrare.MSP2
{
    public static class Server
    {

        private enum ContentTypes
        {
            None,
            AppBson,
            AppJson,
            AppJsonList,
            AppFormUrlEncoded
        }

        //public static readonly string ItemCacheDirectory = $@"{Directory.GetCurrentDirectory()}\ItemCache";
        //private static List<string> ItemCacheData = Directory.Exists(ItemCacheDirectory) ? new List<string>(Directory.GetFiles(ItemCacheDirectory, "*.json").Select(x => new FileInfo(x).Name.Replace(".json", string.Empty))) : new List<string>();
        private static readonly Dictionary<string, string> EndpointServices = new Dictionary<string, string>();
        private static readonly List<string> NonEuServers = new List<string>()
        {
            "US",
            "CA",
            "AU",
            "NZ"
        };

        private static string PlayerName = "";
        private static string PlayerGender = "";
        private static string CountryServer = "";
        private static string GameId = "";
        private static TokenInfo PlayerTokenData = new TokenInfo();

        private static string LoginId = "";
        private static string ProfileId = "";
        private static string AvatarId = "";
        private static string AvatarFaceId = "";
        private static string AvatarFullId = "";
        private static string AvatarRawId = "";

        #region GetPrivateDataFunctions
        public static string GetPlayerName()
            => PlayerName;

        public static string GetPlayerGender()
            => !PlayerGender.Equals("Boy") && !PlayerGender.Equals("Girl") ? "Boy" : PlayerGender;

        public static string SetPlayerGender(string gender)
            => PlayerGender = !gender.Equals("Boy") && !gender.Equals("Girl") ? "Boy" : gender;

        public static string GetCountryServer()
            => CountryServer;

        public static TokenInfo GetPlayerTokenData()
            => PlayerTokenData;

        public static string GetLoginId()
            => LoginId;

        public static string GetProfileId()
            => ProfileId;

        public static string GetAvatarId()
            => AvatarId;

        public static string GetAvatarFaceUrl()
            => $"{GetUgcCdn()}/{AvatarFaceId}";

        public static string GetAvatarFullUrl()
            => $"{GetUgcCdn()}/{AvatarFullId}";

        public static string GetAvatarRawUrl()
            => $"{GetUgcCdn()}/{AvatarRawId}";
        #endregion

        #region InitializerFunctions
        private static WebClient InitClientRequest(ContentTypes contentType = ContentTypes.None, bool needsAuth = false)
        {
            using(var wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.UserAgent] = @"Mozilla/5.0 (Windows NT 6.3; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/109.0.0.0 Safari/537.36 OPR/95.0.0.0";
                wc.Headers[HttpRequestHeader.Referer] = "https://moviestarplanet2.com/";
                wc.Headers.Add("Origin", "https://moviestarplanet2.com/");

                if(needsAuth && !(PlayerTokenData is null))
                    wc.Headers[HttpRequestHeader.Authorization] = $"{PlayerTokenData.TokenType} {PlayerTokenData.AccessToken}";

                switch(contentType)
                {
                    case ContentTypes.AppFormUrlEncoded:
                        wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        break;
                    case ContentTypes.AppBson:
                        wc.Headers[HttpRequestHeader.ContentType] = "application/bson";
                        wc.Headers[HttpRequestHeader.AcceptEncoding] = "gzip, deflate, br, zstd";
                        break;
                    case ContentTypes.AppJson:
                        wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                        break;
                    case ContentTypes.AppJsonList:
                        wc.Headers[HttpRequestHeader.ContentType] = "application/json-list";
                        break;
                }

                return wc;
            }
        }

        public static bool EndpointsAvailable()
            => EndpointServices.Count > 0;

        public static async Task InitEndpoints(string server)
            => await Task.Run(async () =>
            {
                if(EndpointServices.Count == 0)
                    using(var wc = InitClientRequest())
                    {
                        wc.Headers[HttpRequestHeader.Host] = "disco.mspapis.com";
                        var discoRes = await wc.DownloadStringTaskAsync($"https://disco.mspapis.com/disco/v1/services/msp2/{(NonEuServers.Contains(server) ? "us" : "eu")}");

                        if(!(discoRes is null))
                        {
                            CountryServer = server;
                            var servicesArr = JObject.Parse(discoRes)["Services"].Value<JArray>();

                            foreach(var service in servicesArr)
                                EndpointServices[service["Id"].Value<string>()] = service["Endpoint"].Value<string>();

                            await GetGameIdAsync();
                        }
                    }
            });

        private static async Task GetGameIdAsync()
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest())
                    {
                        var gameDataRes = await wc.DownloadStringTaskAsync($"{GetGameMetaData()}/v1/games");

                        if(!(gameDataRes is null))
                            GameId = JArray.Parse(gameDataRes).Where(game => game["abbreviation"].Value<string>() == "MSP2").Select(game => game["gameId"].Value<string>()).FirstOrDefault();
                    }
                }
                catch (Exception) { }
            });
        #endregion

        #region GetEndpointFunctions
        public static string GetProfileGeneratedContent()
            => EndpointServices["profilegeneratedcontent"];

        public static string GetLoginIdentity()
            => EndpointServices["loginidentity"];

        public static string GetProfileIdentity()
            => EndpointServices["profileidentity"];

        public static string GetEdgeProfile()
            => EndpointServices["edgeprofile"];

        public static string GetEdgeRelationships()
            => EndpointServices["edgerelationships"];

        public static string GetUgcCdn()
            => EndpointServices["ugccdn"];

        public static string GetCuratedContentItemTemplates()
            => EndpointServices["curatedcontentitemtemplates"];

        public static string GetGameMetaData()
            => EndpointServices["gamemetadata"];

        public static string GetProfileInventory()
            => EndpointServices["profileinventory"];

        public static string GetProfileAttributes()
            => EndpointServices["profileattributes"];

        public static string GetBlindCdn()
            => EndpointServices["msp2-content-blind-cdn"];

        public static string GetAllEndpointKeys()
            => JsonConvert.SerializeObject(EndpointServices.Keys);
        #endregion

        #region ApiFunctions
        public static async Task<string> GetProfileIdAsync()
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(needsAuth: true))
                    {
                        var profileRes = await wc.DownloadStringTaskAsync($"{GetProfileIdentity()}/v1/logins/{LoginId}/profiles?&pageSize=1&page=1&filter=region:{CountryServer}");

                        if(!(profileRes is null))
                            return JArray.Parse(profileRes)[0]["id"].Value<string>();
                    }

                    return null;
                }
                catch (Exception) { return null; }
            });

        public static async Task<string> GetPlayerGenderAsync()
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(needsAuth: true))
                    {
                        var profileAttrRes = await wc.DownloadStringTaskAsync($"{GetProfileAttributes()}/v1/profiles/{ProfileId}/games/{GameId}/attributes");

                        if(!(profileAttrRes is null))
                            return JObject.Parse(profileAttrRes)["additionalData"]["Gender"].Value<string>();
                    }

                    return null;
                }
                catch(Exception) { return null; }
            });

        public static async Task<JObject> GetAvatarDataAsync(string profileId = null)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppJson, true))
                    {
                        var avatarRes = await wc.UploadDataTaskAsync($"{GetEdgeProfile()}/graphql", "POST", Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new { query = @"
            query GetProfile($profileId: String!, $gameId:String!) {
               profile(profileId: $profileId) {
                    name

                    avatar(gameId: $gameId) {
					  id
                      full
                      face
                    }}}", variables = JsonConvert.SerializeObject(new { profileId = profileId ?? ProfileId, gameId = GameId }) })));

                        if(!(avatarRes is null))
                            return JObject.Parse(Encoding.UTF8.GetString(avatarRes))["data"]["profile"].Value<JObject>();
                    }

                    return null;
                }
                catch(Exception) { return null; }
            });

        public static async Task<bool> LoginConnectAsync(string actorName, string actorPassword)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppFormUrlEncoded))
                    {
                        var loginRes = await wc.UploadValuesTaskAsync($"{GetLoginIdentity()}/connect/token", "POST", new NameValueCollection
                        {
                            { "client_id", "unity.client" },
                            { "client_secret", "secret" },
                            { "grant_type", "password" },
                            { "scope", "openid nebula offline_access" },
                            { "username", $"{CountryServer}|{actorName}" },
                            { "password", actorPassword },
                            { "acr_values", $"gameId:{GameId}" }
                        });

                        if(!(loginRes is null))
                        {
                            PlayerTokenData = TokenInfo.Parse(Encoding.UTF8.GetString(loginRes));
                            LoginId = JObject.Parse(PlayerTokenData.AccessToken.Split('.')[1].Base64DecodeEx())["loginId"].Value<string>();
                            ProfileId = await GetProfileIdAsync();
                            var avatarData = await GetAvatarDataAsync();

                            if(avatarData is null || !await RefreshTokenAsync())
                                return false;

                            PlayerName = avatarData["name"].Value<string>();
                            PlayerGender = await GetPlayerGenderAsync();

                            AvatarId = avatarData["avatar"]["id"].Value<string>();
                            AvatarFaceId = avatarData["avatar"]["face"].Value<string>();
                            AvatarFullId = avatarData["avatar"]["full"].Value<string>();
                            AvatarRawId = "";
                        }
                    }

                    return !(PlayerTokenData is null) && !(LoginId is null) && !(ProfileId is null) && !(AvatarId is null);
                }
                catch(Exception) { return false; }
            });

        public static async Task<bool> RefreshTokenAsync()
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppFormUrlEncoded))
                    {
                        wc.Headers[HttpRequestHeader.Authorization] = "Basic dW5pdHkuY2xpZW50OnNlY3JldA==";
                        var tokenRes = await wc.UploadValuesTaskAsync($"{GetLoginIdentity()}/connect/token", "POST", new NameValueCollection
                        {
                            { "grant_type", "refresh_token" },
                            { "refresh_token", PlayerTokenData.RefreshToken },
                            { "acr_values", $"gameId:{GameId} profileId:{ProfileId}" }
                        });

                        if(!(tokenRes is null))
                        {
                            PlayerTokenData = TokenInfo.Parse(Encoding.UTF8.GetString(tokenRes));
                            return true;
                        }
                    }

                    return false;
                }
                catch (Exception) { return false; }
            });

        public static async Task<JArray> GetCuratedItemsDataAsync(params string[] itemIds)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppJsonList, true))
                    {
                        var itemRes = await wc.DownloadStringTaskAsync($"{GetCuratedContentItemTemplates()}/v2/item-templates/{string.Join(",", itemIds)}");

                        if(!(itemRes is null))
                            if(itemIds.Length == 1)
                                return new JArray(JObject.Parse(itemRes));
                            else
                                return JArray.Parse(itemRes);
                    }

                    return null;
                }
                catch(Exception) { return null; }
            });

        public static async Task<JArray> GetCuratedItemsDataAsync(params int[] itemIds)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppJsonList, true))
                    {
                        var itemRes = await wc.DownloadStringTaskAsync($"{GetCuratedContentItemTemplates()}/v2/item-templates/{string.Join(",", itemIds)}");

                        if(!(itemRes is null))
                            if(itemIds.Length == 1)
                                return new JArray(JObject.Parse(itemRes));
                            else
                                return JArray.Parse(itemRes);
                    }

                    return null;
                }
                catch (Exception) { return null; }
            });

        public static async Task<JArray> GetCuratedItemsDataLookupAsync(params string[] itemAssets)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppJsonList, true))
                    {
                        var itemRes = await wc.DownloadStringTaskAsync($"{GetCuratedContentItemTemplates()}/v2/item-templates/lookup/{string.Join(",", itemAssets)}");

                        if(!(itemRes is null))
                            if(itemAssets.Length == 1)
                                return new JArray(JObject.Parse(itemRes));
                            else
                                return JArray.Parse(itemRes);
                    }

                    return null;
                }
                catch (Exception) { return null; }
            });

        public static async Task<JArray> GetPlayerItemsAsync(string profileId = null)
            => await Task.Run(async () =>
            {
                using(var wc = InitClientRequest(ContentTypes.AppJson, true))
                {
                    JArray itemsArr = new JArray();
                    int pageNum = 1;

                    while(true)
                    {
                        try
                        {
                            var itemsRes = await wc.DownloadStringTaskAsync($"{GetProfileInventory()}/v1/profiles/{(profileId ?? ProfileId)}/games/{GameId}/inventory/items?page={pageNum}&pageSize=100");
                            itemsArr.Merge(JArray.Parse(itemsRes));
                            pageNum++;
                            await Task.Delay(500);
                        }
                        catch (Exception) { break; }
                    }

                    return itemsArr;
                }
            });

        public static async Task<JArray> GetPlayerItemsByInventoryIdsAsync(string profileId = null, params string[] inventoryIds)
            => await Task.Run(async () =>
            {
                using(var wc = InitClientRequest(ContentTypes.AppJson, true))
                {
                    var itemsRes = await wc.DownloadStringTaskAsync($"{GetProfileInventory()}/v1/profiles/{profileId ?? ProfileId}/games/{GameId}/inventory/items?inventoryIds={string.Join(",", inventoryIds)}");
                    return JArray.Parse(itemsRes);
                }
            });

        public static async Task<byte[]> GetRawUgcDataAsync(string avatarId = null, string profileUri = null)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest(ContentTypes.AppJson, true))
                    {
                        if(!(profileUri is null))
                        {
                            wc.Headers.Remove(HttpRequestHeader.ContentType);
                            return await wc.DownloadDataTaskAsync($"{GetUgcCdn()}/{profileUri}");
                        }

                        if(!string.IsNullOrEmpty(AvatarRawId) && avatarId is null)
                        {
                            wc.Headers.Remove(HttpRequestHeader.ContentType);
                            return await wc.DownloadDataTaskAsync(GetAvatarRawUrl());
                        }

                        var pgcRes = await wc.DownloadStringTaskAsync($"{GetProfileGeneratedContent()}/v2/profiles/content/{avatarId ?? AvatarId}");

                        if(!(pgcRes is null))
                        {
                            // Get raw ugc data using same request
                            wc.Headers.Remove(HttpRequestHeader.ContentType);
                            var resourceArr = JObject.Parse(pgcRes)["resources"].Value<JArray>();

                            foreach(var resource in resourceArr)
                                switch(resource["type"].Value<string>().ToLower())
                                {
                                    case "rawdata":
                                    case "pgcv1":
                                        if(avatarId is null)
                                            AvatarRawId = resource["id"].Value<string>();

                                        return await wc.DownloadDataTaskAsync(avatarId is null ? GetAvatarRawUrl() : $"{GetUgcCdn()}/{resource["id"].Value<string>()}");
                                }
                        }
                    }

                    return null;
                }
                catch(Exception) { return null; }
            });

        public static async Task<Image> GetAvatarProfileSmallAsync(string profileUri = null)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest())
                    {
                        var faceBytes = await wc.DownloadDataTaskAsync($"{(profileUri is null ? GetAvatarFaceUrl() : $"{GetUgcCdn()}/{profileUri}")}");

                        if(!(faceBytes is null))
                            return Image.FromStream(new MemoryStream(faceBytes));
                    }

                    return null;
                }
                catch(Exception) { return null; }
            });

        public static async Task<byte[]> GetAvatarProfileSmallBytesAsync(string profileUri = null)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest())
                    {
                        var faceBytes = await wc.DownloadDataTaskAsync($"{(profileUri is null ? GetAvatarFaceUrl() : $"{GetUgcCdn()}/{profileUri}")}");

                        if(!(faceBytes is null))
                            return faceBytes;
                    }

                    return null;
                }
                catch (Exception) { return null; }
            });

        public static async Task<Image> GetAvatarProfileFullAsync(string profileUri = null)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest())
                    {
                        var fullBytes = await wc.DownloadDataTaskAsync($"{(profileUri is null ? GetAvatarFullUrl() : $"{GetUgcCdn()}/{profileUri}")}");

                        if(!(fullBytes is null))
                            return Image.FromStream(new MemoryStream(fullBytes));
                    }

                    return null;
                }
                catch (Exception) { return null; }
            });

        public static async Task<byte[]> GetAvatarProfileFullBytesAsync(string profileUri = null)
            => await Task.Run(async () =>
            {
                try
                {
                    using(var wc = InitClientRequest())
                    {
                        var fullBytes = await wc.DownloadDataTaskAsync($"{(profileUri is null ? GetAvatarFullUrl() : $"{GetUgcCdn()}/{profileUri}")}");

                        if(!(fullBytes is null))
                            return fullBytes;
                    }

                    return null;
                }
                catch (Exception) { return null; }
            });

        public static async Task<bool> UpdateAvatarDataAsync(string json, Image face = null, Image full = null)
            => await Task.Run(async () =>
            {
                try
                {
                    var avatarUploadData = new AvatarSnapshotCreationData
                    {
                        Type = "avatar",
                        Resources = new List<PgcUploadingResource>
                        {
                            new PgcUploadingResource(face is null ? await GetAvatarProfileSmallBytesAsync() : Helpers.GetBytesFromImage(face), "png", "face"),
                            new PgcUploadingResource(full is null ? await GetAvatarProfileFullBytesAsync() : Helpers.GetBytesFromImage(full), "png", "full"),
                            new PgcUploadingResource(new PgcData { Content = new UGCData { Content = json }.ToBson() }.ToBson(), "", "PgcV1")
                        }
                    }.ToBson();

                    using(var wc = InitClientRequest(ContentTypes.AppBson, true))
                    {
                        wc.Headers.Add("signature", PgcServiceDataConverter.GenerateSignatureFromBson(avatarUploadData));
                        var avatarRes = await wc.UploadDataTaskAsync($"{GetProfileGeneratedContent()}/v2/profiles/{ProfileId}/games/{GameId}/avatars/{AvatarId}", "PUT", avatarUploadData);

                        if(avatarRes is null)
                            return false;

                        var resourceArr = JObject.Parse(Encoding.UTF8.GetString(avatarRes))["resources"].Value<JArray>();

                        foreach(var resource in resourceArr)
                            switch(resource["type"].Value<string>().ToLower())
                            {
                                case "face":
                                case "full":
                                    AvatarFullId = resource["id"].Value<string>();
                                    break;
                                case "rawdata":
                                case "pgcv1":
                                    AvatarRawId = resource["id"].Value<string>();
                                    break;
                                default:
                                    //MessageBox.Show($"Found another type => {resource["type"].Value<string>()}");
                                    break;
                            }
                    }

                    return true;
                }
                catch(Exception) { return false; }
            });

        public static async Task<bool> UpdateAvatarRawDataAsync(byte[] data, Image face = null, Image full = null)
            => await Task.Run(async () =>
            {
                try
                {
                    var avatarUploadData = new AvatarSnapshotCreationData
                    {
                        Type = "avatar",
                        Resources = new List<PgcUploadingResource>
                        {
                            new PgcUploadingResource(face is null ? await GetAvatarProfileSmallBytesAsync() : Helpers.GetBytesFromImage(face), "png", "face"),
                            new PgcUploadingResource(full is null ? await GetAvatarProfileFullBytesAsync() : Helpers.GetBytesFromImage(full), "png", "full"),
                            new PgcUploadingResource(data, "", "rawData")
                        }
                    }.ToBson();

                    using(var wc = InitClientRequest(ContentTypes.AppBson, true))
                    {
                        wc.Headers.Add("signature", PgcServiceDataConverter.GenerateSignatureFromBson(avatarUploadData));
                        var avatarRes = await wc.UploadDataTaskAsync($"{GetProfileGeneratedContent()}/v2/profiles/{ProfileId}/games/{GameId}/avatars/{AvatarId}", "PUT", avatarUploadData);

                        if(avatarRes is null)
                            return false;

                        var resourceArr = JObject.Parse(Encoding.UTF8.GetString(avatarRes))["resources"].Value<JArray>();

                        foreach(var resource in resourceArr)
                            switch(resource["type"].Value<string>().ToLower())
                            {
                                case "face":
                                case "full":
                                    AvatarFullId = resource["id"].Value<string>();
                                    break;
                                case "rawdata":
                                case "pgcv1":
                                    AvatarRawId = resource["id"].Value<string>();
                                    break;
                                default:
                                    //MessageBox.Show($"Found another type => {resource["type"].Value<string>()}");
                                    break;
                            }
                    }

                    return true;
                }
                catch (Exception) { return false; }
            });

        public static async Task<bool> UpdateAvatarDataAsync(string json, byte[] faceBytes = null, byte[] fullBytes = null)
            => await Task.Run(async () =>
            {
                try
                {
                    var avatarUploadData = new AvatarSnapshotCreationData
                    {
                        Type = "avatar",
                        Resources = new List<PgcUploadingResource>
                        {
                            new PgcUploadingResource(faceBytes ?? await GetAvatarProfileSmallBytesAsync(), "png", "face"),
                            new PgcUploadingResource(fullBytes ?? await GetAvatarProfileFullBytesAsync(), "png", "full"),
                            new PgcUploadingResource(new PgcData { Content = new UGCData { Content = json }.ToBson() }.ToBson(), "", "PgcV1")
                        }
                    }.ToBson();

                    using(var wc = InitClientRequest(ContentTypes.AppBson, true))
                    {
                        wc.Headers.Add("signature", PgcServiceDataConverter.GenerateSignatureFromBson(avatarUploadData));
                        var avatarRes = await wc.UploadDataTaskAsync($"{GetProfileGeneratedContent()}/v2/profiles/{ProfileId}/games/{GameId}/avatars/{AvatarId}", "PUT", avatarUploadData);

                        if(avatarRes is null)
                            return false;

                        var resourceArr = JObject.Parse(Encoding.UTF8.GetString(avatarRes))["resources"].Value<JArray>();

                        foreach(var resource in resourceArr)
                            switch(resource["type"].Value<string>().ToLower())
                            {
                                case "face":
                                case "full":
                                    AvatarFullId = resource["id"].Value<string>();
                                    break;
                                case "rawdata":
                                case "pgcv1":
                                    AvatarRawId = resource["id"].Value<string>();
                                    break;
                                default:
                                    //MessageBox.Show($"Found another type => {resource["type"].Value<string>()}");
                                    break;
                            }
                    }

                    return true;
                }
                catch (Exception) { return false; }
            });

        public static async Task<bool> UpdateAvatarRawDataAsync(byte[] data, byte[] faceBytes = null, byte[] fullBytes = null)
            => await Task.Run(async () =>
            {
                try
                {
                    var avatarUploadData = new AvatarSnapshotCreationData
                    {
                        Type = "avatar",
                        Resources = new List<PgcUploadingResource>
                        {
                            new PgcUploadingResource(faceBytes ?? await GetAvatarProfileSmallBytesAsync(), "png", "face"),
                            new PgcUploadingResource(fullBytes ?? await GetAvatarProfileFullBytesAsync(), "png", "full"),
                            new PgcUploadingResource(data, "", "rawData")
                        }
                    }.ToBson();

                    using(var wc = InitClientRequest(ContentTypes.AppBson, true))
                    {
                        wc.Headers.Add("signature", PgcServiceDataConverter.GenerateSignatureFromBson(avatarUploadData));
                        var avatarRes = await wc.UploadDataTaskAsync($"{GetProfileGeneratedContent()}/v2/profiles/{ProfileId}/games/{GameId}/avatars/{AvatarId}", "PUT", avatarUploadData);

                        if(avatarRes is null)
                            return false;

                        var resourceArr = JObject.Parse(Encoding.UTF8.GetString(avatarRes))["resources"].Value<JArray>();

                        foreach(var resource in resourceArr)
                            switch(resource["type"].Value<string>().ToLower())
                            {
                                case "face":
                                case "full":
                                    AvatarFullId = resource["id"].Value<string>();
                                    break;
                                case "rawdata":
                                case "pgcv1":
                                    AvatarRawId = resource["id"].Value<string>();
                                    break;
                                default:
                                    //MessageBox.Show($"Found another type => {resource["type"].Value<string>()}");
                                    break;
                            }
                    }

                    return true;
                }
                catch (Exception) { return false; }
            });

        public static async Task<byte[]> GetAssetPreviewBytesAsync(string assetName)
            => await Task.Run(async () =>
            {
                try
                {
                    using (var wc = InitClientRequest())
                        return await wc.DownloadDataTaskAsync($"{GetBlindCdn()}/addressables/webgl/snapshots/369/hd/{assetName}.bundle");
                }
                catch (Exception) { return null; }
            });

        public static async Task<string> GetProfileIdByUserAsync(string actorName)
            => await Task.Run(async () =>
            {
                try
                {
                    using (var wc = InitClientRequest(ContentTypes.AppJson, true))
                    {
                        var avatarRes = await wc.UploadDataTaskAsync($"{GetEdgeRelationships()}/graphql", "POST", Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new { query = @"query GetProfileSearch($region: String!, $startsWith: String!, $pageSize: Int, $currentPage: Int, $preferredGameId: String!) { findProfiles(region: $region, nameBeginsWith: $startsWith, pageSize: $pageSize, page: $currentPage) { totalCount nodes { id avatar(preferredGameId: $preferredGameId) { gameId face full } } } }", variables = JsonConvert.SerializeObject(new { region = CountryServer, startsWith = actorName, pageSize = 1, currentPage = 1, preferredGameId = GameId }) })));

                        if(!(avatarRes is null))
                        {
                            var avatarResJson = JObject.Parse(Encoding.UTF8.GetString(avatarRes));
                            return avatarResJson["data"]["findProfiles"]["totalCount"].Value<int>() > 0 ? avatarResJson["data"]["findProfiles"]["nodes"][0]["id"].Value<string>() : "N/A";
                        }

                        return null;
                    }
                }
                catch (Exception) { return null; }
            });
        #endregion 

    }
}

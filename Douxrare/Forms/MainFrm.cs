using Douxrare.MSP2;
using Douxrare.MSP2.ValueObjects;
using Guna.UI2.WinForms;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace Douxrare.Forms
{
    public partial class MainFrm : Form
    {

        private Avatar _playerAvatar;
        private AvatarItem[] _avatarItemsWearing = new AvatarItem[] { };
        private readonly Converters.AvatarJsonConverter _avatarSerializer = new Converters.AvatarJsonConverter();

        public MainFrm()
        {
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        private void MainFrm_FormClosing(object sender, FormClosingEventArgs e)
            => Process.GetCurrentProcess().Kill();

        private void SetToggle(Control ctrl, string msg)
            => toolTip1.SetToolTip(ctrl, msg);

        private async void btnLogin_Click(object sender, EventArgs e)
            => await Task.Run(async () =>
            {
                if(btnLogin.Text == "Login")
                {
                    if(string.IsNullOrEmpty(userTxt.Text) || string.IsNullOrEmpty(passTxt.Text))
                    {
                        GunaMsg.Icon = MessageDialogIcon.Error;
                        GunaMsg.Buttons = MessageDialogButtons.OK;
                        GunaMsg.Show("Please check that all information provided is valid!", "Uh Oh!");
                        return;
                    }

                    btnLogin.Text = "Logging In ...";
                    userTxt.ReadOnly = true;
                    passTxt.ReadOnly = true;

                    if(!await Server.LoginConnectAsync(userTxt.Text, passTxt.Text))
                    {
                        btnLogin.Text = "Login";
                        userTxt.ReadOnly = false;
                        passTxt.ReadOnly = false;

                        GunaMsg.Icon = MessageDialogIcon.Error;
                        GunaMsg.Buttons = MessageDialogButtons.OK;
                        GunaMsg.Show("Details you entered might be incorrect, please try again!", "Error!");
                        return;
                    }

                    GunaMsg.Icon = MessageDialogIcon.Information;
                    GunaMsg.Buttons = MessageDialogButtons.OK;
                    GunaMsg.Show($"You've been logged into the tool, Welcome {Server.GetPlayerName()}! :D", "Success!");

                    btnLogin.Text = "Retrieving Items ...";
                    var rawUgcBytes = await Server.GetRawUgcDataAsync();

                    if(!(rawUgcBytes is null))
                    {
                        var items = await Server.GetPlayerItemsAsync();

                        if(items?.Count > 0)
                        {
                            var ugcDataBin = Encoding.UTF8.GetString(rawUgcBytes);
                            var itemsWearing = items.Where(itemData => ugcDataBin.Contains(itemData["id"].Value<string>()) && ugcDataBin.Contains(itemData["itemId"].Value<string>())).ToArray();
                            var invenLookup = (await Server.GetCuratedItemsDataAsync(itemsWearing.Select(itemData => itemData["itemId"].Value<string>()).ToArray()))
                                ?.MapToClass<AvatarItem[]>(new Converters.ItemLookupConverter());

                            // For a later time...
                            /*if(items.Count > 1000)
                            {
                                var itemsBak = new JArray();
                                var arrayMerger = new JArray();
                                var iPrev = 0;

                                for(var i = 0; i <= items.Count - 1; i++)
                                {
                                    itemsBak.Add(items[i]);

                                    if(i >= 1000 || (i - iPrev) >= 1000)
                                    {
                                        iPrev = i;
                                        arrayMerger.Merge((await Server.GetCuratedItemsDataAsync(itemsBak.Select(itemData => itemData["itemId"].Value<string>()).ToArray())) ?? default);
                                        itemsBak.Clear();
                                    }
                                }

                                invenLookup = arrayMerger.MapToClass<AvatarItem[]>(new Converters.ItemLookupConverter());
                            }
                            else
                                invenLookup = (await Server.GetCuratedItemsDataAsync(items.Select(itemData => itemData["itemId"].Value<string>()).ToArray()))
                                ?.MapToClass<AvatarItem[]>(new Converters.ItemLookupConverter());*/

                            if(invenLookup?.Length > 0)
                            {
                                invenLookup.SyncInventoryData(in itemsWearing);
                                _playerAvatar = new Avatar() { gender = Server.GetPlayerGender(), items = invenLookup.Where(item => !(item is AvatarSkinColor) && !(item is AvatarNailColor)).ToArray(), skinColor = (AvatarSkinColor)invenLookup.FirstOrDefault(item => item is AvatarSkinColor), nailColor = (AvatarNailColor)invenLookup.FirstOrDefault(item => item is AvatarNailColor) };
                                _avatarItemsWearing = invenLookup;
                                //System.IO.File.WriteAllText("avatarBuilder.json", avatarSerializer.Serialize(playerAvatar));
                                //GunaMsg.Show($"Detected you wearing {itemsWearing.Length}/{items.Count} of your items.", "Done!");
                                btnLogin.Text = "Logout";
                                itemBox.Enabled = true;
                                return;
                            }

                            /*GunaMsg.Icon = MessageDialogIcon.Warning;
                            GunaMsg.Buttons = MessageDialogButtons.OK;
                            GunaMsg.Show("Unable to detect any items you're wearing at this time plus unable to search items.", "Hmm!");

                            btnLogin.Text = "Login";
                            userTxt.ReadOnly = false;
                            passTxt.ReadOnly = false;*/
                            _playerAvatar = new Avatar() { gender = Server.GetPlayerGender() };
                            btnLogin.Text = "Logout";
                            itemBox.Enabled = true;
                            return;
                        }
                    }
                }
                
                if(btnLogin.Text == "Logout")
                {
                    btnLogin.Text = "Login";
                    userTxt.ReadOnly = false;
                    passTxt.ReadOnly = false;
                    itemBox.Enabled = false;
                }
            });

        private async void applyBtn_Click(object sender, EventArgs e)
            => await Task.Run(async () =>
            {
                if(applyBtn.Text == "Apply Items")
                {
                    itemIdsTxt.Text = itemIdsTxt.Text.Trim().Replace(" ", string.Empty);
                    var itemsSplit = itemIdsTxt.Text.Split('|');

                    if(itemsSplit.Length == 1 && !itemIdsTxt.Text.Contains(":") && itemIdsTxt.Text != string.Empty)
                    {
                        // Handle usernames here
                        GunaMsg.Icon = MessageDialogIcon.Question;
                        GunaMsg.Buttons = MessageDialogButtons.YesNo;

                        if(GunaMsg.Show($"You're attempting to copy the avatar of '{itemIdsTxt.Text}' on {Server.GetCountryServer()} server. Are you sure you wanna continue?", "Confirmation") == DialogResult.Yes)
                        {
                            itemIdsTxt.ReadOnly = true;
                            applyBtn.Text = "Checking ...";
                            var actorProfileId = await Server.GetProfileIdByUserAsync(itemIdsTxt.Text);

                            if(!(actorProfileId is null))
                            {
                                var actorAvatarData = await Server.GetAvatarDataAsync(actorProfileId);

                                if(!(actorAvatarData is null))
                                {
                                    applyBtn.Text = "Retrieving ...";
                                    var ugcData = await Server.GetRawUgcDataAsync(actorAvatarData["avatar"]["id"].Value<string>());

                                    if(!(ugcData is null))
                                    {
                                        applyBtn.Text = "Applying ...";

                                        if(await Server.UpdateAvatarRawDataAsync(ugcData, faceBytes: null, fullBytes: null))
                                        {
                                            applyBtn.Text = "Apply Items";
                                            itemIdsTxt.ReadOnly = false;

                                            GunaMsg.Icon = MessageDialogIcon.Information;
                                            GunaMsg.Buttons = MessageDialogButtons.OK;
                                            GunaMsg.Show("Successfully updated your avatar's look! You may relog to see the changes :D", "Success!");
                                            return;
                                        }

                                        applyBtn.Text = "Apply Items";
                                        itemIdsTxt.ReadOnly = false;

                                        GunaMsg.Icon = MessageDialogIcon.Error;
                                        GunaMsg.Buttons = MessageDialogButtons.OK;
                                        GunaMsg.Show($"There was a problem applying the item data for '{actorAvatarData["name"].Value<string>()}' D: please try again or contact the developer for help", "Uh Oh!");
                                        return;
                                    }
                                }
                            }

                            applyBtn.Text = "Apply Items";
                            itemIdsTxt.ReadOnly = false;

                            GunaMsg.Icon = MessageDialogIcon.Error;
                            GunaMsg.Buttons = MessageDialogButtons.OK;
                            GunaMsg.Show($"Unable to search data for '{itemIdsTxt.Text}' on {Server.GetCountryServer()} server. Please make sure everything is correct and try again", "Uh Oh!");
                        }

                        return;
                    }

                    if(string.IsNullOrEmpty(itemIdsTxt.Text) || string.IsNullOrWhiteSpace(itemIdsTxt.Text) || !itemIdsTxt.Text.Contains(":") || !itemIdsTxt.Text.Contains("#")
                    || itemsSplit.Where(item => !Regex.IsMatch(item, @"\b\d+:\#(?:[0-9A-Fa-f]{6}|[0-9A-Fa-f]{3})(?:,\#(?:[0-9A-Fa-f]{6}|[0-9A-Fa-f]{3}))*(:-?\d*\.\d+|:\d*\.\d+)?\b")).Any())
                    {
                        GunaMsg.Icon = MessageDialogIcon.Error;
                        GunaMsg.Buttons = MessageDialogButtons.OK;
                        GunaMsg.Show("Please ensure items are formatted correctly!\n(E.g. - 2212:#DDDDDD,#FFFFFF ... or 2212:#DEF for default colors)\n\nOptionally, can add more colons (:) to the end of your colors following a float value between -1.0 and 2.0 to adjust item size:spacing:angle", "Uh Oh!");
                        return;
                    }

                    GunaMsg.Icon = MessageDialogIcon.Question;
                    GunaMsg.Buttons = MessageDialogButtons.YesNo;

                    if(GunaMsg.Show("Note that any items you currently have softed will be removed, leaving the official items you were wearing before using the tool, and the items you're softing now. Do you still wish to continue?", "Confirmation") == DialogResult.Yes)
                    {
                        itemIdsTxt.ReadOnly = true;
                        applyBtn.Text = "Checking ...";
                        var itemsLookup = (await Server.GetCuratedItemsDataAsync(itemsSplit.Select(itemData => itemData.Split(':')[0]).ToArray()))
                        ?.MapToClass<AvatarItem[]>(new Converters.ItemLookupConverter())?.Where(item => item?.Types?[0]?.ToString() != "unknown")?.ToArray();

                        if(itemsLookup?.Length <= 0)
                        {
                            applyBtn.Text = "Apply Items";
                            itemIdsTxt.ReadOnly = false;
                            GunaMsg.Icon = MessageDialogIcon.Error;
                            GunaMsg.Buttons = MessageDialogButtons.OK;
                            GunaMsg.Show("Please ensure items are formatted correctly!\n(E.g. - 2212:#DDDDDD,#FFFFFF ... or 2212:#DEF for default colors)\n\nOptionally, can add more colons (:) to the end of your colors following a float value between -1.0 and 2.0 to adjust item size:spacing:angle", "Uh Oh!");
                            return;
                        }

                        // Apply colors if there are any custom ones
                        foreach(var itemList in itemsLookup)
                            foreach(var itemData in itemsSplit)
                            {
                                var itemDataSplit = itemData.Split(':');
                                var itemId = itemDataSplit[0];
                                var colorList = itemDataSplit[1];
                                var (itemSize, itemSpace, itemAngle) = (0.0f, 0.0f, 0.0f);

                                if(!float.TryParse(itemDataSplit.Length < 3 ? "0.0" : itemDataSplit[2], out itemSize))
                                    itemSize = 0.0f;

                                if(!float.TryParse(itemDataSplit.Length < 4 ? "0.0" : itemDataSplit[3], out itemSpace))
                                    itemSpace = 0.0f;

                                if(!float.TryParse(itemDataSplit.Length < 5 ? "0.0" : itemDataSplit[4], out itemAngle))
                                    itemAngle = 0.0f;

                                if(itemList.ItemId.Equals(itemId))
                                {
                                    switch(itemList.CLN)
                                    {
                                        case "AvatarSkinColor":
                                            if(!colorList.Equals("#DEF"))
                                                (itemList as AvatarSkinColor).SkinColor = colorList.Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color))).FirstOrDefault();
                                            break;
                                        case "AvatarNailColor":
                                            if(!colorList.Equals("#DEF"))
                                                (itemList as AvatarNailColor).NailColor = colorList.Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color))).FirstOrDefault();
                                            break;
                                        case "AvatarEyesItem":
                                            if(!colorList.Equals("#DEF"))
                                                (itemList as AvatarEyesItem).colors = new JArray(colorList.Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color))));

                                            (itemList as AvatarEyesItem).size = itemSize > 2.0f ? 2.0f : (itemSize < -2.0f ? -2.0f : itemSize);
                                            (itemList as AvatarEyesItem).spacing = itemSpace > 2.0f ? 2.0f : (itemSpace < -2.0f ? -2.0f : itemSpace);
                                            (itemList as AvatarEyesItem).angle = itemAngle > 2.0f ? 2.0f : (itemAngle < -2.0f ? -2.0f : itemAngle);
                                            break;
                                        case "AvatarSizableItem":
                                            if(!colorList.Equals("#DEF"))
                                                (itemList as AvatarSizableItem).colors = new JArray(colorList.Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color))));
                                            
                                            (itemList as AvatarSizableItem).size = itemSize > 2.0f ? 2.0f : (itemSize < -2.0f ? -2.0f : itemSize);
                                            break;
                                        default:
                                            if(!colorList.Equals("#DEF"))
                                                itemList.colors = new JArray(colorList.Split(',').Select(color => JObject.FromObject(Helpers.HexToRgba(color))));
                                            break;
                                    }

                                    // Need to ensure no items overlap from the current wearing list. Find the item type that matches the soft item's type and remove.
                                    // Can likely be made better, will figure it out later...
                                    _playerAvatar.items = _playerAvatar.items.Where(item => !item.Types[0].ToString().Equals(itemList.Types[0].ToString())).ToArray();
                                }
                            }

                        _playerAvatar.skinColor = (AvatarSkinColor)itemsLookup.FirstOrDefault(item => item is AvatarSkinColor) ?? _playerAvatar.skinColor;
                        _playerAvatar.nailColor = (AvatarNailColor)itemsLookup.FirstOrDefault(item => item is AvatarNailColor) ?? _playerAvatar.nailColor;
                        _playerAvatar.items = _playerAvatar.items.Union(itemsLookup.Where(item => !(item is AvatarSkinColor) && !(item is AvatarNailColor))).ToArray();

                        applyBtn.Text = "Applying ...";
                        var updatedAvatar = await Server.UpdateAvatarDataAsync(_avatarSerializer.Serialize(_playerAvatar), faceBytes: null, fullBytes: null);

                        applyBtn.Text = "Apply Items";
                        itemIdsTxt.ReadOnly = false;

                        if(!updatedAvatar)
                        {
                            GunaMsg.Icon = MessageDialogIcon.Error;
                            GunaMsg.Buttons = MessageDialogButtons.OK;
                            GunaMsg.Show("There was a problem with updating your avatar... please try again!", "Error!");
                            return;
                        }

                        GunaMsg.Icon = MessageDialogIcon.Information;
                        GunaMsg.Buttons = MessageDialogButtons.OK;
                        GunaMsg.Show("Successfully updated your avatar's look! You may relog to see the changes :D", "Success!");
                    }
                }
            });

        private async void resetBtn_Click(object sender, EventArgs e)
        {
            if(resetBtn.Text == "Reset Avatar")
            {
                GunaMsg.Icon = MessageDialogIcon.Question;
                GunaMsg.Buttons = MessageDialogButtons.YesNo;

                if(GunaMsg.Show("Are you sure you'd like to reset your avatar to what it was wearing when you initially logged into the tool?", "Confirmation") == DialogResult.Yes)
                {
                    _playerAvatar.skinColor = (AvatarSkinColor)_avatarItemsWearing.FirstOrDefault(item => item is AvatarSkinColor);
                    _playerAvatar.nailColor = (AvatarNailColor)_avatarItemsWearing.FirstOrDefault(item => item is AvatarNailColor);
                    _playerAvatar.items = _avatarItemsWearing.Where(item => !(item is AvatarSkinColor) && !(item is AvatarNailColor)).ToArray();
                    resetBtn.Text = "Resetting ...";

                    if(!await Server.UpdateAvatarDataAsync(_avatarSerializer.Serialize(_playerAvatar), faceBytes: null, fullBytes: null))
                    {
                        resetBtn.Text = "Reset Avatar";
                        GunaMsg.Icon = MessageDialogIcon.Error;
                        GunaMsg.Buttons = MessageDialogButtons.OK;
                        GunaMsg.Show("There was an unknown problem that occurred when attempting to reset your avatar D:", "Uh Oh!");
                    }

                    resetBtn.Text = "Reset Avatar";
                    GunaMsg.Icon = MessageDialogIcon.Information;
                    GunaMsg.Buttons = MessageDialogButtons.OK;
                    GunaMsg.Show("Successfully reset your avatar :D you may relog to see the changes.", "Done!");
                }
            }
        }

        private void genderToggle_CheckedChanged(object sender, EventArgs e)
        {
            switch(Server.GetPlayerGender())
            {
                case "Boy":
                    Server.SetPlayerGender("Girl");
                    _playerAvatar.gender = "Girl";
                    toolTip1.SetToolTip(genderToggle, "Girl");
                    return;
                case "Girl":
                    Server.SetPlayerGender("Boy");
                    _playerAvatar.gender = "Boy";
                    toolTip1.SetToolTip(genderToggle, "Boy");
                    return;
                default:
                    Server.SetPlayerGender("Boy");
                    _playerAvatar.gender = "Boy";
                    toolTip1.SetToolTip(genderToggle, "Boy");
                    return;
            }
        }
    }
}
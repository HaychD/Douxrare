using Newtonsoft.Json.Linq;
using System;

namespace Douxrare.MSP2.ValueObjects
{
    public class AvatarItem
    {

        public AvatarItem()
        {
            InventoryId = Guid.NewGuid().ToString();
            colors = new JArray();
            Types = new JArray();
            TagIds = new JArray();
            CLN = "AvatarItem";
        }

        public JArray colors { get; set; }
        public string ItemId { get; set; }
        public string InventoryId { get; set; }
        public string Asset { get; set; }
        public JArray Types { get; set; }
        public JArray TagIds { get; set; }
        public string CLN { get; set; }

    }
}

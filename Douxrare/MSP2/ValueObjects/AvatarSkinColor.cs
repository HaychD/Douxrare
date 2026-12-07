using Newtonsoft.Json.Linq;

namespace Douxrare.MSP2.ValueObjects
{
    public class AvatarSkinColor : AvatarItem
    {

        public AvatarSkinColor() : base()
        {
            colors = null;
            Asset = null;
            CLN = "AvatarSkinColor";
        }

        public JObject SkinColor { get; set; }

    }
}

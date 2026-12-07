using Newtonsoft.Json.Linq;

namespace Douxrare.MSP2.ValueObjects
{
    public class AvatarNailColor : AvatarItem
    {

        public AvatarNailColor() : base()
        {
            colors = null;
            Asset = null;
            CLN = "AvatarNailColor";
        }

        public JObject NailColor { get; set; }

    }
}

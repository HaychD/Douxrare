
namespace Douxrare.MSP2.ValueObjects
{
    public class Avatar
    {

        public Avatar() { }

        public string gender { get; set; }
        public AvatarSkinColor skinColor { get; set; }
        public AvatarNailColor nailColor { get; set; }
        public AvatarItem[] items { get; set; }

    }
}

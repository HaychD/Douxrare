
namespace Douxrare.MSP2.ValueObjects
{
    public class AvatarEyesItem : AvatarItem
    {

        public AvatarEyesItem() : base() => CLN = "AvatarEyesItem";

        public float size { get; set; }
        public float spacing { get; set; }
        public float angle { get; set; }

    }
}

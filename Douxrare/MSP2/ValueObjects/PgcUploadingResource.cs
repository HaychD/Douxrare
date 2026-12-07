
namespace Douxrare
{
    public class PgcUploadingResource
    {
        public PgcUploadingResource(byte[] data, string extension, string resourceType)
        {
            this.data = data;
            this.extension = extension;
            this.resourceType = resourceType;
        }

        public byte[] data { get; set; }

        public string extension { get; set; }

        public string resourceType { get; set; }
    }
}

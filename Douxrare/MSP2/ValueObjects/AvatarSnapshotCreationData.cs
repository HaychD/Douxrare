using System.Collections.Generic;

namespace Douxrare
{
    public class AvatarSnapshotCreationData
    {
        public AvatarSnapshotCreationData()
        {
        }

        public string Type { get; set; }
        public List<PgcUploadingResource> Resources { get; set; }
    }
}

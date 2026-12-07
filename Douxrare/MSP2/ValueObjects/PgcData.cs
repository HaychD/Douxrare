using System.Collections.Generic;

namespace Douxrare
{
    public class PgcData
    {
        public PgcData()
        {
            Version = 3;
            InternalDataType = "PgcV1";
            Texts = new string[] { "" };
            AdditionalData = null;
        }

        public byte[] Content { get; set; }

        public string InternalDataType { get; set; }

        public string[] Texts { get; set; }

        public int Version { get; set; }

        public Dictionary<string, string> AdditionalData { get; set; }
	}
}

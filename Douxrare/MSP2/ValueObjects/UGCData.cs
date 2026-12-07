using System;

namespace Douxrare
{
    [Serializable]
    public class UGCData
    {
        public UGCData()
        {
            Texts = Array.Empty<string>();
            Content = null;
        }

        public int Version { get; set; } = 3;

        public string[] Texts { get; set; }

        public string Content { get; set; }
    }
}

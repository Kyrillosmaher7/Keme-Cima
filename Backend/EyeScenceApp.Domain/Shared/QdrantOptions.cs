using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Domain.Shared
{
    public sealed class QdrantOptions
    {
        public const string SectionName = "Qdrant";

        public string Endpoint { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;

        public string CollectionName { get; set; }

        public uint VectorSize { get; set; } = 768;
    }
}

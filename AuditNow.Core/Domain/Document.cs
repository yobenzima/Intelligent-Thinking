using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Document : BaseEntity
    {
        
        public int FileId { get; set; }
        public string ForEntityType { get; set; } = null!;
        public int ForEntityId { get; set; }
        public string Name { get; set; } = null!;
        public string Extension { get; set; } = null!;
        public int Size { get; set; }
        public DateTime DocumentTS { get; set; }
        public string? DataBytes { get; set; }
        public long SyncTS { get; set; }
    }
}

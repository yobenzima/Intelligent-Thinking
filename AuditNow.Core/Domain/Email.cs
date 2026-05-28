using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Email : BaseEntity
    {
        public string FileName { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Tag { get; set; }
        public string Domain { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}

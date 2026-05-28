using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Phone : BaseEntity
    {        
        public string FileName { get; set; } = null!;
        public string? Region { get; set; }
        public string? Area { get; set; }
        public string Number { get; set; } = null!;
        public string? Extension { get; set; }
        public long? SyncTS { get; set; }
    }
}

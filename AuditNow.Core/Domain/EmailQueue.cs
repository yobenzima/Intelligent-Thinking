using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class EmailQueue : BaseEntity
    {
        public string ForEntityType { get; set; } = null!;
        public int ForEntityId { get; set; }
        public DateTime QueueTS { get; set; }
        public DateTime ProcessTS { get; set; }
        public string FromAddress { get; set; } = null!;
        public string? ReplyToAddress { get; set; }
        public string? ToAddress { get; set; }
        public string? CcAddress { get; set; }
        public string? BccAddress { get; set; }
        public string Subject { get; set; } = null!;
        public string BodyText { get; set; } = null!;
        public string BodyHtml { get; set; } = null!;
        public int StatusId { get; set; }
        public long SyncTS { get; set; }
    }
}

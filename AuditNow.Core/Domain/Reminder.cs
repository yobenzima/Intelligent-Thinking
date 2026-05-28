using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Reminder : BaseEntity
    {
        public string ForEntityType { get; set; } = null!;
        public int ForEntityId { get; set; }
        public DateTime ReminderDate { get; set; }         
        public DateTime DueDate { get; set; }
        public int ReasonId { get; set; }
        public int StatusId { get; set; }
        public long SyncTS { get; set; }
    }
}

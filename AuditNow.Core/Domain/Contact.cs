using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Contact : BaseEntity
    {        
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int AttachmentId { get; set; }
        public int SalutationId { get; set; }
        public string? FixedPhone { get; set; }
        public int LocationId { get; set; }
        public int DepartmentId { get; set; }
        public string? MobilePhone { get; set; }
        public string? EmailAddress { get; set; }
        public string? Designation { get; set; }
        public string? Notes { get; set; }        
        public long SyncTS { get; set; }
    }
}

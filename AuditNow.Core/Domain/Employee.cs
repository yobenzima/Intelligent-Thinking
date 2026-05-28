using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Employee : BaseSubEntity
    {
        public string? Code { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? SiteId { get; set; }
        public int? DepartmentId { get; set; }
        public int? SalutationId { get; set; }
        public int EmployeeDesignationId { get; set; }
        public string? Phone { get; set; }
        public string? Extension { get; set; }
        public string? Mobile { get; set; }
        public string? EmailAddress { get; set; }
        public Boolean? DenyGateRelease { get; set; }
        public string? Notes { get; set; }
    }
}

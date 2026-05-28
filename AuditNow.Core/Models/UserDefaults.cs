using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserDefaults : BaseEntity
{
    [Required]
    public int UserDefaultID { get; set; }
    public int? UserID { get; set; }
    public int? AccountID { get; set; }
    public int? SiteID { get; set; }
    public int? DepartmentID { get; set; }
    public int? LocationID { get; set; }
    public int? QuestionCategoryID { get; set; }
    public int? AffectedPartyID { get; set; }
    public int? IncidentSourceID { get; set; }
    public int? IncidentTypeID { get; set; }
    public int? NonConTypeID { get; set; }
    public int? ProductGroupID { get; set; }
    public int? ProductID { get; set; }
    public int? ComponentID { get; set; }
    [MaxLength(50)]
    public string? Reference { get; set; }
    public int? IncidentTitleID { get; set; }
    [MaxLength(200)]
    public string? IncidentTitle { get; set; }
    [MaxLength(200)]
    public string? ProblemDescription { get; set; }
    [MaxLength(200)]
    public string? Comments { get; set; }
    [MaxLength(200)]
    public string? Actions { get; set; }
    [MaxLength(1000)]
    public string? LoggedByID { get; set; }
    [MaxLength(1000)]
    public string? AssignedToID { get; set; }
    public int? PriorityID { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    [MaxLength(3)]
    public string? Impact { get; set; }
    [MaxLength(200)]
    public string? Justification { get; set; }
    public DateTime? LastUpdated { get; set; }
    public bool? IsActive { get; set; }
}
 
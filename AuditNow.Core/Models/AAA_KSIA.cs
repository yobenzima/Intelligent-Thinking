using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AAA_KSIA : BaseEntity
{

    [MaxLength(255)]
    public string? Company { get; set; }
    [MaxLength(255)]
    public string? Airport { get; set; }
    [MaxLength(255)]
    public string? Department { get; set; }
    [MaxLength(255)]
    public string? CompanyName { get; set; }
    [MaxLength(255)]
    public string? Name { get; set; }
    [MaxLength(255)]
    public string? Landline { get; set; }
    [MaxLength(255)]
    public string? Mobile { get; set; }
    [MaxLength(255)]
    public string? EmailAddress { get; set; }
    public string? Codes { get; set; }
    [MaxLength(255)]
    public string? F10 { get; set; }
    [MaxLength(255)]
    public string? F11 { get; set; }
    [MaxLength(255)]
    public string? F12 { get; set; }
    [MaxLength(255)]
    public string? F13 { get; set; }
    [MaxLength(255)]
    public string? F14 { get; set; }
    [MaxLength(255)]
    public string? F15 { get; set; }
    [MaxLength(255)]
    public string? F16 { get; set; }
    [MaxLength(255)]
    public string? F17 { get; set; }
    [MaxLength(255)]
    public string? F18 { get; set; }
    [MaxLength(255)]
    public string? F19 { get; set; }
    [MaxLength(255)]
    public string? F20 { get; set; }
}
 
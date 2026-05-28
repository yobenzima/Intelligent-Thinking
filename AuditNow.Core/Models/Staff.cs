using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models;

public class Staff
{
    [Key]
    public int UserID { get; set; }
    [Required]
    [MaxLength(25)]
    public string? FirstName { get; set; } 
    [Required]
    [MaxLength(25)]
    public string? LastName { get; set; } 
    [Required]
    [MaxLength(12)]
    public string? Salutation { get; set; } 
    [MaxLength(75)]
    public string? JobTitle { get; set; }
    [Required]
    [MaxLength(100)]
    public string? Email { get; set; } 
    [MaxLength(10)]
    public string? Sex { get; set; }
    [MaxLength(100)]
    public string? Race { get; set; }
    [MaxLength(100)]
    public string? NationalID { get; set; }
    public DateTime? DateOfBirth { get; set; }
    [MaxLength(100)]
    public string? EmployeeNumber { get; set; }
    public DateTime? StartDate { get; set; }
    [MaxLength(100)]
    public string? Sol { get; set; }
    [MaxLength(300)]
    public string? PayPoint { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 
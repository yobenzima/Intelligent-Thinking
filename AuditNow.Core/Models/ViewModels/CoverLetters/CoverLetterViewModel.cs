using System;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels.CoverLetters;

public class CoverLetterViewModel
{
    [Key]
    public int CoverLetterID { get; set; }
    public string? CoverLetterName { get; set; }
    public string? CoverLetterText { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? LastUpdated { get; set; }
    public bool Active { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Fields
{
    [Key]
    public int field_id { get; set; }
    [Required]
    [MaxLength(50)]
    public string? form_name { get; set; }
    [Required]
    public int profile_id { get; set; }
    [Required]
    [MaxLength(8000)]
    public string field_text { get; set; }
    public int? field_fore_colour { get; set; }
    public int? field_back_colour { get; set; }
    [MaxLength(50)]
    public string? field_font { get; set; }
    public int? field_font_size { get; set; }
    [MaxLength(15)]
    public string? field_font_style { get; set; }
    public int? field_top { get; set; }
    public int? field_left { get; set; }
    public int? field_height { get; set; }
    public int? field_width { get; set; }
    public string? field_updated { get; set; }
    [Required]
    [MaxLength(50)]
    public string? updated_by { get; set; }
}
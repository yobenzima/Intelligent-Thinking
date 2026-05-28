using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Profile
{
    [Key]
    [Column("Profile_ID")]
    public int ProfileID { get; set; }
    [Column("profile_name")]
    public string? ProfileName { get; set; }
    [Column("profile_comments")]
    public string? ProfileComments { get; set; }
    [Column("profile_date")]
    public DateTime ProfileDate { get; set; }
    [Column("updated_by")]
    public string? UpdatedBy { get; set; }
}
 
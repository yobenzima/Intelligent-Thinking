using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Message
{
    [Key]
    public int MessageID { get; set; }
    [MaxLength(50)]
    public string? Form_Name { get; set; }
    public int? Profile_ID { get; set; }
    public int? Message_Code { get; set; }
    [MaxLength(8000)]
    public string? MessageDescription { get; set; }
    public DateTime? Last_Updated { get; set; }
    [MaxLength(25)]
    public string? Updated_By { get; set; }
}
 
using AuditNow.CrossCutting.Identity.Identity.User;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Models;

public class RefreshToken
{
    [Key]
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Token { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsUsed { get; set; }
    public bool IsRevoked { get; set; }

    // Navigation property to the user
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser? User { get; set; }
}

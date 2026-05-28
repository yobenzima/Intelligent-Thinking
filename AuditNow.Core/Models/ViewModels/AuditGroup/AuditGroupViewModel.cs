using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;

namespace AuditNow.Core.Models.ViewModels.AuditGroup
{
    public record AuditGroupViewModel
    {
        [Key]
        public int AuditGroupID { get; set; }
        public string? AuditGroup { get; set; }
        public string? Comments { get; set; }
        public DateTime LastUpdated { get; set; }
        public string? UpdatedBy { get; set; }
        public bool Active { get; set; }
    }
}


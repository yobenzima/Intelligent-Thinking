using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axios.Core.Domain;

public class EmployeeAssetRegistry : BaseSubEntity
{
    public int EmployeeId { get; set; }
    public int AssetId { get; set; }
    public DateTime DateIssued { get; set; }
    public int IssueStatusId { get; set; }
    public DateTime? DateReturned { get; set; }
    public int? ReturnStatusId { get; set; }
    public string? Notes { get; set; }
}

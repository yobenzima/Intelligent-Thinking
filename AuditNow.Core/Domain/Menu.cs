using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Menu : BaseEntity
    {
        public int? ParentId { get; set; }
        public string Name { get; set; } = null!;
        public string? SortIndex { get; set; }
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public string? ToolTip { get; set; }
    }
}

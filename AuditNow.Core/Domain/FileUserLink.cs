using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class FileUserLink : BaseSubEntity
    {
        public int FileId { get; set; }
        public int UserId { get; set; }        
    }
}

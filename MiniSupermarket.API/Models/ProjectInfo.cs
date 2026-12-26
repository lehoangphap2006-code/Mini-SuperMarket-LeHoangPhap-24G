using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    [Table("ProjectInfo")]
    public sealed class ProjectInfo
    {
        [Key]
        public int ProjectInfoId { get; set; }

        [Required]
        [StringLength(250)]
        public string ProjectTitle { get; set; } = string.Empty;
    }
}

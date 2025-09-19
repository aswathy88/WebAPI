using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class JobEntity
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public DateTime ClosingDate { get; set; }
    }
}

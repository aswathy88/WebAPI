namespace WebAPI.Models
{
    public class UpdateJobEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int LocationId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime? ClosingDate { get; set; }
    }
}

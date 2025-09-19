namespace WebAPI.Models
{
    public class JobDetailEntity
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public LocationEntity Location { get; set; }
        public DepartmentEntity Department { get; set; }
        public DateTime PostedDate { get; set; }
        public DateTime? ClosingDate { get; set; }
    }
    public class LocationEntity { public int Id { get; set; } public string Title { get; set; } public string City { get; set; } public string State { get; set; } public string Country { get; set; } public string Zip { get; set; } }
    public class DepartmentEntity { public int Id { get; set; } public string Title { get; set; } }
}

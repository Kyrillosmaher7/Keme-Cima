namespace EyeScenceApp.Domain.Entities
{

    public class Role
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }

        public Department? Department { get; set; }

        public ICollection<WorksOn> WorksOn { get; set; } = new List<WorksOn>();
    }
    
}


using System.Data.Entity;

namespace EntityFrameworkCodeFirst
{
    public class StudentContext : DbContext
    {
        public StudentContext() : base("StudentDatabase")
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}
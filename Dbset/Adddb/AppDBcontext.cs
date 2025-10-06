using Api_2.model.Employee;
using Microsoft.EntityFrameworkCore;

namespace Api_2.Dbset.Adddb
{
    public class AppDBcontext : DbContext
    {
        public AppDBcontext(DbContextOptions<AppDBcontext> options) : base(options) 
        {
        
        
        }
        public DbSet <Employee> Employees { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface IDepartmentRepo : IRepository<Department>
    {
        Task<Department> GetByIdWithDetailsAsync(int Id);
    }


    public class DepartmentRepo : GenericRepository<Department>, IDepartmentRepo
    {

        public DepartmentRepo(StudentDBContext _context) : base(_context)
        {

        }

        public async Task<Department> GetByIdWithDetailsAsync(int Id)
        {
            var dept = await dbSet.
                                      Include(d => d.Students)
                                        .FirstOrDefaultAsync(d => d.DeptId == Id);
            return dept;
        }

    }
}

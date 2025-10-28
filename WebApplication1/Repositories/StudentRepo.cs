using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface IStudentRepo:IRepository<Student>
    {
        Task<Student> GetByIdWithDetailsAsync(int Id);
    }


    public class StudentRepo : GenericRepository<Student>, IStudentRepo {

        public StudentRepo(StudentDBContext _context) :base( _context)
        {
            
        }

        public async Task<Student> GetByIdWithDetailsAsync(int Id)
        {
            var student = await dbSet.
                                        Include(s => s.Department)
                                        .FirstOrDefaultAsync(s => s.Ssn == Id);
            return student;
        }
    }
}

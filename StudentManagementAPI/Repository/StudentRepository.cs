using Microsoft.EntityFrameworkCore;

namespace StudentManagementAPI.Repository
{
    public class StudentRepository: IStudentRepository
    {

        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetById(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> Add(Student student)
        {
            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<Student> Update(Student student)
        {
            _context.Entry(student).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.Students.FindAsync(id);

            if (data == null)
                return false;

            _context.Students.Remove(data);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}

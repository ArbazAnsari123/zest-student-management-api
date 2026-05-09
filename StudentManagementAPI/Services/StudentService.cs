using StudentManagementAPI.Repository;

namespace StudentManagementAPI.Services
{
    public class StudentService: IStudentService
    {

        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<Student> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Student> Add(Student student)
        {
            return await _repository.Add(student);
        }

        public async Task<Student> Update(Student student)
        {
            return await _repository.Update(student);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}

using LoginAuth.Models;
using LoginAuth.Repositories;

namespace LoginAuth.Services
{
    public class EmployeeService:IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public List<Employee> GetEmployees() => _repo.GetAll();
        //public Employee GetEmployeeId(int id) => _repo.GetById(id);
        //public void Create(Employee emp) => _repo.Add(emp);

        //public void Update(Employee emp) => _repo.Update(emp);
        //public void Delete(int id) => _repo.Delete(id);


    }
}

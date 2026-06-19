using LoginAuth.Models;

namespace LoginAuth.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();
        //Employee GetEmployee(int id);
        //void Create(Employee emp);
        //void Update(Employee emp);
        //void Delete(int id);
    }
}

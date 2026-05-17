using WebAPIEmp.Models;
namespace WebAPIEmp.Repository
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        void Add(Employee emp);
        void Update(Employee emp);
        void Delete(int id);



    }
}

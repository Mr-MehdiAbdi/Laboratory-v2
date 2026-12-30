using DomainModel.UserManagement.Models;

namespace ServiceContract.UserManagement
{
    public interface IEmployeeRepository
    {
        int Add(Employee employee);
        void Remove(int employeeId);
        void Update(Employee employee);
        Employee GetById(int employeeId);
        List<Employee> GetAll();
    }
}

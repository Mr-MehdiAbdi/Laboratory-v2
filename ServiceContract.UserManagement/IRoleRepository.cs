using DomainModel.UserManagement.Models;
using System.Collections.Generic;

namespace ServiceContract.UserManagement
{
    public interface IRoleRepository
    {
        int Add(Role role);
        void Remove(int roleId);
        void Update(Role role);
        Role GetById(int roleId);
        List<Role> GetAll();
    }
}

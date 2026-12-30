using DomainModel.UserManagement.Models;
using System.Collections.Generic;

namespace ServiceContract.UserManagement
{
    public interface IUserRepository
    {
        int Add(User user);
        void Remove(int userId);
        void Update(User user);
        User GetById(int userId);
        List<User> GetAll();
    }
}

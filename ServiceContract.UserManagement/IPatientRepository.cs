using DomainModel.UserManagement.Models;
using System.Collections.Generic;

namespace ServiceContract.UserManagement
{
    public interface IPatientRepository
    {
        int Add(Patient patient);
        void Remove(int patientId);
        void Update(Patient patient);
        Patient GetById(int patientId);
        List<Patient> GetAll();
    }
}

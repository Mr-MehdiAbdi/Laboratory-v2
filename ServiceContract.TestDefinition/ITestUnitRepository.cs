using DomainModel.TestDefinition.Models;
using System.Collections.Generic;

namespace ServiceContract.TestDefinition
{
    public interface ITestUnitRepository
    {
        int Add(TestUnit testUnit);
        void Remove(int testUnitId);
        void Update(TestUnit testUnit);
        TestUnit GetById(int testUnitId);
        List<TestUnit> GetAll();
    }
}

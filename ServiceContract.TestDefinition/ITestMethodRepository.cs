using DomainModel.TestDefinition.Models;
using System.Collections.Generic;

namespace ServiceContract.TestDefinition
{
    public interface ITestMethodRepository
    {
        int Add(TestMethod testMethod);
        void Remove(int testMethodId);
        void Update(TestMethod testMethod);
        TestMethod GetById(int testMethodId);
        List<TestMethod> GetAll();
    }
}

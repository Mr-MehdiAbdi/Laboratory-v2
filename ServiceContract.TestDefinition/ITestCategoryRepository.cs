using DomainModel.TestDefinition.Models;
using System.Collections.Generic;

namespace ServiceContract.TestDefinition
{
    public interface ITestCategoryRepository
    {
        int Add(TestCategory testCategory);
        void Remove(int testCategoryId);
        void Update(TestCategory testCategory);
        TestCategory GetById(int testCategoryId);
        List<TestCategory> GetAll();
    }
}

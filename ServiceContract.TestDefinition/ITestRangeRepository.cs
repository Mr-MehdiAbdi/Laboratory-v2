using DomainModel.TestDefinition.Models;
using System.Collections.Generic;

namespace ServiceContract.TestDefinition
{
    public interface ITestRangeRepository
    {
        int Add(TestRange testRange);
        void Remove(int testRangeId);
        void Update(TestRange testRange);
        TestRange GetById(int testRangeId);
        List<TestRange> GetAll();
    }
}

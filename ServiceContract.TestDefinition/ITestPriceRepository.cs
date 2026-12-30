using DomainModel.TestDefinition.Models;
using System.Collections.Generic;

namespace ServiceContract.TestDefinition
{
    public interface ITestPriceRepository
    {
        int Add(TestPrice testPrice);
        void Remove(int testPriceId);
        void Update(TestPrice testPrice);
        TestPrice GetById(int testPriceId);
        List<TestPrice> GetAll();
    }
}

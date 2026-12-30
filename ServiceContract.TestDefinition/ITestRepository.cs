using DomainModel.TestDefinition.Models;

namespace ServiceContract.TestDefinition
{
    public interface ITestRepository
    {
        int Add(Test test);
        void Remove(int testId);
        void Update(Test test);
        Test GetById(int testId);
        List<Test> GetAll();
    }
}

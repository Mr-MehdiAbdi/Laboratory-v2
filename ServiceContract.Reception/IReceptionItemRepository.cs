using DomainModel.Reception.Models;

namespace ServiceContract.Reception
{
    public interface IReceptionItemRepository
    {
        int Add(ReceptionItem receptionItem);
        void Remove(int  receptionItemId);
        void Update(ReceptionItem receptionItem);
        ReceptionItem GetById(int receptionItemId);
        List<ReceptionItem> GetAll();

    }
}

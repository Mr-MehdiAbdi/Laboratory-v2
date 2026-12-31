using DomainModel.Reception.Models;
using ServiceContract.Reception;

namespace DataAccess.Reception.Repositories
{
    public class ReceptionItemRepository : IReceptionItemRepository
    {
        private readonly LabratoaryReceptionContext db;
        public ReceptionItemRepository(LabratoaryReceptionContext _db)
        {
            this.db = _db;
        }
        public int Add(ReceptionItem receptionItem)
        {
            db.ReceptionItems.Add(receptionItem);
            db.SaveChanges();
            return receptionItem.ReceptionItemId;
        }

        public List<ReceptionItem> GetAll()
        {
           return db.ReceptionItems.ToList();
        }

        public ReceptionItem Get(int receptionItemId) => db.ReceptionItems.
            FirstOrDefault(x => x.ReceptionItemId == receptionItemId);
     

        public void Remove(int receptionItemId)
        {
            var receptionItem = db.ReceptionItems.Find(receptionItemId);
            if(receptionItem is not null)
            {
                db.ReceptionItems.Remove(receptionItem);
                db.SaveChanges();
            }
        }

        public void Update(ReceptionItem receptionItem)
        {
            var oldVersion=db.ReceptionItems.Find(receptionItem.ReceptionItemId);
            if( oldVersion is not null)
            {
                oldVersion.TestId=receptionItem.TestId;
                oldVersion.TestName= receptionItem.TestName;
                oldVersion.Amount = receptionItem.Amount;
                oldVersion.TestAnswerNumber = receptionItem.TestAnswerNumber;
                oldVersion.TestAnswerIsEmergency = receptionItem.TestAnswerIsEmergency;
                oldVersion.TestAnswerDescription= receptionItem.TestAnswerDescription;
                oldVersion.EmployeeId = receptionItem.EmployeeId;

                db.SaveChanges();
            }
        }
    }
}

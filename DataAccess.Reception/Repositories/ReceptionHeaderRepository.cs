
using DomainModel.Reception.Models;
using ServiceContract.Reception;

namespace DataAccess.Reception.Repositories;


public class ReceptionHeaderRepository : IReceptionHeaderRepository
{
    private readonly LabratoaryReceptionContext db;
    public ReceptionHeaderRepository(LabratoaryReceptionContext _db)
        {
            this.db = _db;
        }
    public int Add(ReceptionHeader receptionHeader)
    {
        db.ReceptionHeaders.Add(receptionHeader);
        db.SaveChanges();
        return receptionHeader.ReceptionHeaderId;
    }

    public List<ReceptionHeader> GetAll()
    {
        return db.ReceptionHeaders.ToList();
    }

    public ReceptionHeader Get(int receptionHeaderId) => db.ReceptionHeaders.
        FirstOrDefault(x => x.ReceptionHeaderId == receptionHeaderId);

    public void Remove(int receptionHeaderId)
    {
        var receptionHeader = db.ReceptionHeaders.FirstOrDefault(x => x.ReceptionHeaderId == receptionHeaderId);
        if(receptionHeader != null)
        {
            db.ReceptionHeaders.Remove(receptionHeader);
            db.SaveChanges();
        }
        
    }

    public void Update(ReceptionHeader receptionHeader)
    {
       var oldVersion=db.ReceptionHeaders.FirstOrDefault(x=>x.ReceptionHeaderId == receptionHeader.ReceptionHeaderId);
        if(oldVersion != null)
        {
            oldVersion.EmployeeReceptorId = receptionHeader.EmployeeReceptorId;
            oldVersion.PatientId = receptionHeader.PatientId;
            oldVersion.DoctorName= receptionHeader.DoctorName;
            oldVersion.TotalAmount = receptionHeader.TotalAmount;
            oldVersion.TotalPaid = receptionHeader.TotalPaid;
            oldVersion.TotalRemained = receptionHeader.TotalAmount-oldVersion.TotalPaid;
            db.SaveChanges() ;
        }
    }
}

using DomainModel.Reception.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContract.Reception
{
    public interface IReceptionHeaderRepository
    {
        int Add(ReceptionHeader receptionHeader);
        void Remove(int receptionHeaderId);
        void Update(ReceptionHeader receptionHeader);
        ReceptionHeader Get(int receptionHeaderId);
        List<ReceptionHeader> GetAll();

    }
}

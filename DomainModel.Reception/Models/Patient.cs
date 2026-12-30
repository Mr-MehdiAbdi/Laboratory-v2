
#nullable disable
using System;
using System.Collections.Generic;

namespace DomainModel.UserManagement.Models;

public partial class Patient
{
    public int PatientId { get; set; }

    public string NationalCode { get; set; }

    public DateTime BirthDate { get; set; }

    public string Address { get; set; }

    public int IsuranceTypeId { get; set; }

    public int UserId { get; set; }

    public virtual User User { get; set; }
}
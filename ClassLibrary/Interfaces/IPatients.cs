using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
    public interface IPatients
    {
        Task <bool> RegisterForMembership(PatientInfoDetail pObj);
        Task<bool> CancelMembership(int registrationId);
        Task<bool> UpdateEmail(int registrationId, string email);

        Task<List<PatientInfoDetail>> ViewPatients();
        Task<PatientInfoDetail> GetPatientById(int Id);
    }
}

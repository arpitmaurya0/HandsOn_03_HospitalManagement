using ClassLibrary.Interfaces;
using ClassLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BusinessLogic
{
    public class PatientBl : IPatients
    {

        public readonly Appdb _db;
        public PatientBl(Appdb db)
        {
            _db = db;
        }

        public async Task <bool> RegisterForMembership(PatientInfoDetail pObj)
        {
            if(pObj == null)
            {
                return false;
            }
            _db.Patients.AddAsync(pObj);
            _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelMembership(int registrationId)
        {
            var res = await _db.Patients.FindAsync(registrationId);
            if(res == null)
            {
                return false;
            }
            _db.Patients.Remove(res);
            _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateEmail(int registrationId, string email)
        {
            var res = await _db.Patients.FindAsync(registrationId);
            if(res == null)
            {
                return false;
            }
            res.Email = email;
            _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<PatientInfoDetail>> ViewPatients()
        {
            return await _db.Patients.AsNoTracking().ToListAsync();
        }

        public async Task<PatientInfoDetail> GetPatientById(int id)
        {
            return await _db.Patients.FindAsync(id);
             
        }
    }
}

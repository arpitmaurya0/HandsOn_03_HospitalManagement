using ClassLibrary.Interfaces;
using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace HandsOn_HospitalManagement.Controllers
{
    public class PatientController : Controller
    {

        public IPatients _ipatient;
        public PatientController(IPatients ipatient)
        {
            _ipatient = ipatient;
        }


        [HttpGet]
        public async Task<IActionResult> RegisterForMembership()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForMembership(PatientInfoDetail pObj)
        {
            if (ModelState.IsValid)
            {
                await _ipatient.RegisterForMembership(pObj);
                return RedirectToAction("ViewAllPatient");

            }
            else
            {
                return View(pObj);
            }
            
        }

        [HttpGet]
        public async Task<IActionResult> ViewAllPatient()
        {
            var res = await _ipatient.ViewPatients();
            return View(res);
        }


        [HttpGet]
        public async Task<IActionResult> CancelMembership(int Id)
        {
            var res = await _ipatient.GetPatientById(Id);
            return View(res);
        }

        [HttpPost,ActionName("CancelMembership")]
        public async Task<IActionResult> ConfirmCancelMembership(int Id)
        {
            var res = await _ipatient.CancelMembership(Id);
            if(res == true)
            {
                return RedirectToAction("ViewAllPatient");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateEmailId(int Id)
        {
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmailId(int Id, string EmailId)
        {
            if (ModelState.IsValid)
            {
                var res = await _ipatient.UpdateEmail(Id, EmailId);
                if(res == true)
                {
                    return RedirectToAction("ViewAllPatient");
                }
            }
            return View();
        }

        public async Task<IActionResult> PatientNotFound()
        {
            return View();
        }

    }
}


using Microsoft.AspNetCore.Mvc;

namespace PetCare.web.Controllers
{
    public class VeterinarianController : Controller
    {
        public IActionResult Dashboard() => View();

        public IActionResult MyAppointments() => View();

        public IActionResult PetMedicalProfile() => View();

        public IActionResult MedicalRecordManagement() => View();

        public IActionResult TreatmentsPrescriptions() => View();

        public IActionResult VaccinationManagement() => View();

        public IActionResult MedicineAvailability() => View();

        public IActionResult MySchedule() => View();
    }
}

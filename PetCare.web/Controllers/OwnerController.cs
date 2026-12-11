using Microsoft.AspNetCore.Mvc;

namespace PetCare.web.Controllers
{
    public class OwnerController : Controller
    {
        public IActionResult Dashboard() => View();

        public IActionResult MyPets() => View();

        public IActionResult PetDetails() => View();

        public IActionResult BookAppointment() => View();

        public IActionResult MyAppointments() => View();

        public IActionResult MedicalHistory() => View();

        public IActionResult VaccinationRecords() => View();

        public IActionResult MyReports() => View();

        public IActionResult MyProfile() => View();
    }
}
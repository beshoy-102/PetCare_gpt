
using Microsoft.AspNetCore.Mvc;

namespace PetCare.web.Controllers
{
    public class InventoryController : Controller
    {
        public IActionResult Dashboard() => View();

        public IActionResult MedicationManagement()
        {
            ViewBag.ActiveTab = "Medication";
            return View("InventoryItems");
        }

        public IActionResult VaccineManagement()
        {
            ViewBag.ActiveTab = "Vaccine";
            return View("InventoryItems");
        }

        public IActionResult StockManagement() => View();

        public IActionResult LowStockExpiryAlerts() => View();
    }
}

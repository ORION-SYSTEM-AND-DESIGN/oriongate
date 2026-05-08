using Microsoft.AspNetCore.Mvc;

namespace OrionGateBO.Controllers
{
    public class TxnController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
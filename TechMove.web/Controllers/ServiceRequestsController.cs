using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;

namespace TechMove.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ICurrencyService _currencyService;

        public ServiceRequestsController(
            AppDbContext db,
            ICurrencyService currencyService)
        {
            _db = db;
            _currencyService = currencyService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _db.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c!.Client)
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Create()
        {
            var activeContracts = await _db.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();

            ViewBag.Contracts = new SelectList(
                activeContracts, "Id", "ServiceLevel");

            var rate = await _currencyService.GetUsdToZarRateAsync();
            ViewBag.ExchangeRate = rate;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var contract = await _db.Contracts.FindAsync(request.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "Contract not found.");
            }
            else if (contract.Status == ContractStatus.Expired ||
                     contract.Status == ContractStatus.OnHold)
            {
                ModelState.AddModelError("",
                    $"Cannot create a service request against a " +
                    $"{contract.Status} contract. Only Active contracts allowed.");
            }

            if (ModelState.IsValid)
            {
                var rate = await _currencyService.GetUsdToZarRateAsync();
                request.CostZAR = _currencyService.ConvertUsdToZar(
                    request.CostUSD, rate);

                _db.ServiceRequests.Add(request);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var activeContracts = await _db.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();

            ViewBag.Contracts = new SelectList(
                activeContracts, "Id", "ServiceLevel");
            ViewBag.ExchangeRate = await _currencyService.GetUsdToZarRateAsync();

            return View(request);
        }
    }
}
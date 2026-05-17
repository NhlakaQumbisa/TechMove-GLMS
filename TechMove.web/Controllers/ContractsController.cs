using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;

namespace TechMove.Web.Controllers
{
    public class ContractsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IFileService _fileService;

        public ContractsController(AppDbContext db, IFileService fileService)
        {
            _db = db;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(
            DateTime? startDate,
            DateTime? endDate,
            string? status)
        {
            var query = _db.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            if (!string.IsNullOrEmpty(status) &&
                Enum.TryParse<ContractStatus>(status, out var statusEnum))
                query = query.Where(c => c.Status == statusEnum);

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            ViewBag.StatusOptions = Enum.GetNames(typeof(ContractStatus));

            return View(await query.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Clients = new SelectList(_db.Clients, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Contract contract,
            IFormFile? signedAgreement)
        {
            if (ModelState.IsValid)
            {
                if (signedAgreement != null)
                {
                    if (!_fileService.IsValidPdf(signedAgreement))
                    {
                        ModelState.AddModelError("",
                            "Only PDF files are allowed.");
                        ViewBag.Clients = new SelectList(_db.Clients, "Id", "Name");
                        return View(contract);
                    }
                    contract.SignedAgreementPath =
                        await _fileService.SaveFileAsync(signedAgreement);
                }

                _db.Contracts.Add(contract);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = new SelectList(_db.Clients, "Id", "Name");
            return View(contract);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _db.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _db.Contracts.FindAsync(id);
            if (contract == null) return NotFound();
            ViewBag.Clients = new SelectList(_db.Clients, "Id", "Name");
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract)
        {
            if (id != contract.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _db.Update(contract);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = new SelectList(_db.Clients, "Id", "Name");
            return View(contract);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _db.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null) return NotFound();
            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _db.Contracts.FindAsync(id);
            if (contract != null) _db.Contracts.Remove(contract);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
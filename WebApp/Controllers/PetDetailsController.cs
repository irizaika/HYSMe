using Contracts.Models;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services;
using WebApp.Services.Interfaces;

namespace WebApp.Controllers
{
    public class PetDetailsController : Controller
    {
        private readonly IPetService _petService;

        public PetDetailsController(IPetService petService)
        {
            _petService = petService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id, string? returnUrl)
        {
            var response = await _petService.GetPetByIdAsync(id);

            if (response?.IsSuccess != true || response.Data == null)
                return NotFound();

            ViewBag.ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Index", "Pets"); ;

            var petViewModel = MapperHelper.MapToEntity(response.Data);

            var model = new PetDetailsViewModel()
            {
                Pet = petViewModel,
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            };

            return View(model);
        }
    }
}

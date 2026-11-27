using Microsoft.AspNetCore.Mvc;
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

            ViewBag.ReturnUrl = returnUrl;

            var model = MapperHelper.MapToEntity(response.Data);

            return View(model);
        }
    }
}

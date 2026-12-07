namespace StudentWeb.Controllers
{
    using StudentWeb.ViewModels.Material;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;
    using StudentWeb.Services.Interfaces;
    public class MaterialsController : BaseController
        {
            private readonly IMaterialService materialService;

            public MaterialsController(IMaterialService materialService)
            {
                this.materialService = materialService;
            }

            public async Task<IActionResult> Index()
            {
                var materials = await materialService.GetAllMaterialsAsync();

                return View(materials);
            }

            public async Task<IActionResult> Details(Guid id)
            {
                var material = await materialService.GetMaterialByIdAsync(id);

                if (material == null)
                {
                    return NotFound();
                }

                return View(material);
            }

            [HttpGet]
            public IActionResult Create()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(CreateMaterialViewModel model)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userId, out Guid uploaderId))
                {
                    return Forbid();
                }

                await materialService.AddMaterialAsync(model, uploaderId);

                return RedirectToAction(nameof(Index));
            }

        
            [HttpGet]
            public async Task<IActionResult> Edit(Guid id)
            {
                var material = await materialService.GetMaterialByIdAsync(id);

                if (material == null)
                {
                    return NotFound();
                }

                var model = new EditMaterialViewModel
                {
                    Id = material.Id,
                    Title = material.Title,
                    Description = material.Description,
                    Category = material.Category
                };

                ViewBag.CurrentFileName = material.FileName;

                return View(model);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(EditMaterialViewModel model)
            {
                if (!ModelState.IsValid)
                {
                    var material = await materialService.GetMaterialByIdAsync(model.Id);

                    ViewBag.CurrentFileName = material?.FileName;

                    return View(model);
                }

                await materialService.EditMaterialAsync(model);

                return RedirectToAction(nameof(Index));
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Delete(Guid id)
            {
                await materialService.DeleteMaterialAsync(id);

                return RedirectToAction(nameof(Index));
            }

    }
}

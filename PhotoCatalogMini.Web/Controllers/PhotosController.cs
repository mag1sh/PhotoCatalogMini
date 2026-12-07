using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PhotoCatalogMini.Data;
using PhotoCatalogMini.Services.Contracts;
using PhotoCatalogMini.Services.DTOs.Photos;
using PhotoCatalogMini.Web.ViewModels.Photos;
using System.Dynamic;
using System.Threading.Tasks;
using System.Xml;

namespace PhotoCatalogMini.Web.Controllers
{
    public class PhotosController : Controller
    {
        private readonly IPhotoService _photoService;
        private readonly IMapper _mapper;

        public PhotosController(IPhotoService photoService, IMapper mapper)
        {
            _photoService = photoService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new PhotoIndexViewModel
            {
                Photos = await _photoService.GetAll()
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreatePhotoViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePhotoViewModel model)
        {
            var categories = ParseCategories(model.Categories);
            ValidateCategories(categories);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<CreatePhotoDTO>(model);
            dto.Title = dto.Title.Trim();
            dto.PhotographerName = dto.PhotographerName.Trim();
            dto.Location = dto.Location.Trim();
            dto.Description = dto.Description.Trim();
            dto.Categories = categories;

            if (await _photoService.ExistsAsync(dto.Title, dto.PhotographerName))
            {
                ModelState.AddModelError(string.Empty, "Снимка с това заглавие от същия фотограф вече съществува.");
                return View(model);
            }

            await _photoService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _photoService.GetByIdAsync(id);
            if (dto == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<EditPhotoViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditPhotoViewModel model)
        {
            var categories = ParseCategories(model.Categories);
            ValidateCategories(categories);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<PhotoEditDto>(model);
            dto.Title = dto.Title.Trim();
            dto.PhotographerName = dto.PhotographerName.Trim();
            dto.Location = dto.Location.Trim();
            dto.Description = dto.Description.Trim();
            dto.Categories = categories;

            if (await _photoService.ExistsAsync(dto.Title, dto.PhotographerName, dto.PhotoId))
            {
                ModelState.AddModelError(string.Empty, "Снимка с това заглавие от същия фотограф вече съществува.");
                return View(model);
            }

            var updated = await _photoService.UpdateAsync(dto);
            if (!updated)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var dto = await _photoService.GetByIdAsync(id);
            if (dto == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<DeletePhotoViewModel>(dto);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var deleted = await _photoService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        private static List<string> ParseCategories(string? input)
        {
            var result = new List<string>();
            
            if(string.IsNullOrWhiteSpace(input))
            {
                return result;
            }

            foreach (var part in input.Split(','))
            {
                var name = part.Trim();
                if(name.Length > 0 && !result.Contains(name,StringComparer.OrdinalIgnoreCase))
                {
                    result.Add(name);
                }
            }
            
            return result;
        }

        private void ValidateCategories(List<string> categories)
        {
            if(categories.Count == 0)
            {
                ModelState.AddModelError("Categories", "Въведете поне една категория.");
            }
            else if(categories.Any(c => c.Length > 50))
            {
                ModelState.AddModelError("Categories", "Всяка категория може да е до 50 символа.");
            }
        }
    }
}
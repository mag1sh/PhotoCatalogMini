using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PhotoCatalogMini.Data;
using PhotoCatalogMini.Services.Contracts;
using PhotoCatalogMini.Services.DTOs.Photos;
using PhotoCatalogMini.Web.ViewModels.Photos;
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
            var categories = new List<string>();

            if(!string.IsNullOrWhiteSpace(model.Categories))
            {
                foreach(var part in model.Categories.Split(','))
                {
                    var name = part.Trim();
                    if(name.Length > 0 && !categories.Contains(name, StringComparer.OrdinalIgnoreCase))
                    {
                        categories.Add(name);
                    }
                }
            }

            if(categories.Count == 0)
            {
                ModelState.AddModelError(nameof(model.Categories), "Въведете поне една категория.");
            }
            else if(categories.Any(c => c.Length > 50))
            {
                ModelState.AddModelError(nameof(model.Categories), "Всяка категория може да е до 50 символа.");
            }

            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<CreatePhotoDto>(model);
            dto.Title = dto.Title.Trim();
            dto.PhotographerName = dto.PhotographerName.Trim();
            dto.Location = dto.Location.Trim();
            dto.Description = dto.Description.Trim();
            dto.Categories = categories;

            if(await _photoService.ExistsAsync(dto.Title, dto.PhotographerName))
            {
                ModelState.AddModelError(string.Empty, "Снимка с това заглавие от същия фотограф вече съществува.");
                return View(model);
            }

            await _photoService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PhotoCatalogMini.Data;
using PhotoCatalogMini.Data.Entities;
using PhotoCatalogMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using PhotoCatalogMini.Services.DTOs.Photos;
using System.ComponentModel.Design;

namespace PhotoCatalogMini.Services
{
    public class PhotoService : IPhotoService
    {
        private readonly PhotoCatalogDbContext _context;

        public PhotoService(PhotoCatalogDbContext context)
        {
            _context = context;
        }

        public async Task<List<PhotoListDto>> GetAll()    
        {
            return await _context.Photos
                .OrderBy(p => p.Title)
                .Select(p => new PhotoListDto
                {
                    PhotoId = p.PhotoId,
                    Title = p.Title,
                    PhotographerName = p.Photographer.Name,
                    Categories = p.PhotoCategories.Select(pc => pc.Category.Name).ToList(),
                    Location = p.Location,
                    Description = p.Description
                })
                .ToListAsync();
        }

        public async Task CreateAsync(CreatePhotoDto dto)
        {
            var photographer = await GetOrCreatePhotographerAsync(dto.PhotographerName);

            var photo = new Photo
            {
                PhotoId = Guid.NewGuid(),
                Title = dto.Title,
                Location = dto.Location,
                Description = dto.Description,
                PhotographerId = photographer.PhotographerId,
                Photographer = photographer
            };

            foreach (var name in dto.Categories)
            {
                var category = await GetOrCreateCategoryAsync(name);
                photo.PhotoCategories.Add(new PhotoCategory
                {
                    PhotoId = photo.PhotoId,
                    CategoryId = category.CategoryId,
                    Category = category
                });
            }
            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();
        }

       
        public async Task<PhotoEditDto?> GetByIdAsync(Guid id)
        {
            return await _context.Photos
                .Where(p => p.PhotoId == id)
                .Select(p => new PhotoEditDto
                {
                    PhotoId = p.PhotoId,
                    Title = p.Title,
                    PhotographerName = p.Photographer.Name,
                    Categories = p.PhotoCategories.Select(c => c.Category.Name).ToList(),
                    Location = p.Location,
                    Description = p.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(PhotoEditDto dto)
        {
            var photo = await _context.Photos
                .Include(p => p.PhotoCategories)
                .ThenInclude(c => c.Category)
                .FirstOrDefaultAsync(p => p.PhotoId == dto.PhotoId);
            if (photo is null)
            {
                return false;
            }
            var photographer = await GetOrCreatePhotographerAsync(dto.PhotographerName);

            photo.Title = dto.Title;
            photo.Location = dto.Location;
            photo.Description = dto.Description;
            photo.Photographer = photographer;
            
            var toRemove = photo.PhotoCategories.Where(c => !dto.Categories.Contains(c.Category.Name, StringComparer.OrdinalIgnoreCase)).ToList();
            _context.PhotoCategories.RemoveRange(toRemove);

            foreach (var name in dto.Categories)
            {
                var alreadyLinked = photo.PhotoCategories.Any(c => string.Equals(c.Category.Name, name, StringComparison.OrdinalIgnoreCase));
                if (alreadyLinked)
                {
                    continue;
                }

                var category = await GetOrCreateCategoryAsync(name);
                photo.PhotoCategories.Add(new PhotoCategory
                {
                    PhotoId = photo.PhotoId,
                    CategoryId = category.CategoryId,
                    Category = category
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var photo = await _context.Photos.Include(p => p.PhotoCategories).FirstOrDefaultAsync(p => p.PhotoId == id);
            if (photo is null)
            {
                return false;
            }
            _context.Photos.Remove(photo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(string title, string photographerName, Guid? excludeId = null)
        {
            return await _context.Photos
                                 .AnyAsync(p => p.Title == title && p.Photographer.Name == photographerName && (excludeId == null || p.PhotoId!=excludeId));
        }

        private async Task<Photographer> GetOrCreatePhotographerAsync(string name)
        {
            var photographer = await _context.Photographers.FirstOrDefaultAsync(p => p.Name == name);

            if (photographer is null)
            {
                photographer = new Photographer
                {
                    PhotographerId = Guid.NewGuid(),
                    Name = name
                };
                _context.Photographers.Add(photographer);
            }
            return photographer;
        }

        private async Task<Category> GetOrCreateCategoryAsync(string name)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (category is null)
            {
                category = new Category
                {
                    CategoryId = Guid.NewGuid(),
                    Name = name
                };
                _context.Categories.Add(category);
            }
            return category;
        }
    }
}
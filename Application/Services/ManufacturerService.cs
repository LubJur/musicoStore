using Application.Abstractions;
using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Domain.Models;
using Mapster;

namespace Application.Services
{
    public class ManufacturerService(IRepository<Manufacturer> repository) : IManufacturerService
    {
        public async Task<ManufacturerDto?> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
            return model?.Adapt<ManufacturerDto>();
        }

        public async Task<List<ManufacturerDto>> GetAllAsync()
        {
            var models = await repository.GetAllAsync();
            return models.Adapt<List<ManufacturerDto>>();
        }

        public async Task<ManufacturerDto?> CreateAsync(ManufacturerBaseDto dto)
        {
            var model = dto.Adapt<Manufacturer>();

            var entity = await repository.Add(model);
            await repository.SaveAsync();

            return entity.Entity.Adapt<ManufacturerDto>();
        }

        public async Task<bool> UpdateAsync(int id, ManufacturerBaseDto dto)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return false;

            dto.Adapt(found);
            await repository.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return false;

            repository.Delete(found);
            await repository.SaveAsync();

            return true;
        }
    }
}

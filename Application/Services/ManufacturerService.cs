using Application.Abstractions;
using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Domain.Models;
using Mapster;

namespace Application.Services
{
    public class ManufacturerService : IManufacturerService
    {
        private readonly IRepository<Manufacturer> _repository;

        public ManufacturerService(IRepository<Manufacturer> repository)
        {
            _repository = repository;
        }

        public async Task<ManufacturerDto?> GetByIdAsync(int id)
        {
            var model = await _repository.GetById(id);
            return model?.Adapt<ManufacturerDto>();
        }

        public async Task<List<ManufacturerDto>> GetAllAsync()
        {
            var models = await _repository.GetAllAsync();
            return models.Adapt<List<ManufacturerDto>>();
        }

        public async Task<ManufacturerDto?> CreateAsync(ManufacturerBaseDto dto)
        {
            var model = dto.Adapt<Manufacturer>();

            var entity = await _repository.Add(model);
            await _repository.SaveAsync();

            return entity.Entity.Adapt<ManufacturerDto>();
        }

        public async Task<bool> UpdateAsync(int id, ManufacturerBaseDto dto)
        {
            var found = await _repository.GetById(id);
            if (found == null)
                return false;

            dto.Adapt(found);
            await _repository.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var found = await _repository.GetById(id);
            if (found == null)
                return false;

            _repository.Delete(found);
            await _repository.SaveAsync();

            return true;
        }
    }
}

using Application.Abstractions;
using Application.DTOs;
using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Mapster;

namespace Application.Services
{
    public class ManufacturerService(IRepository<Manufacturer> repository) : IManufacturerService
    {
        public async Task<ServiceResult<ManufacturerDto>> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
            return model != null
                ? ServiceResult<ManufacturerDto>.Ok(model.Adapt<ManufacturerDto>())
                : ServiceResult<ManufacturerDto>.Fail(ServiceErrorType.NotFound, "Manufacturer not found");
        }

        public async Task<ServiceResult<ArrayResponseDto<ManufacturerDto>>> GetAllAsync()
        {
            var models = await repository.GetAllAsync();
            return ServiceResult<ArrayResponseDto<ManufacturerDto>>.Ok(
                new ArrayResponseDto<ManufacturerDto>(models.Adapt<List<ManufacturerDto>>()));
        }

        public async Task<ServiceResult<ManufacturerDto>> CreateAsync(ManufacturerBaseDto dto)
        {
            var model = dto.Adapt<Manufacturer>();

            var entity = await repository.Add(model);
            await repository.SaveAsync();

            return ServiceResult<ManufacturerDto>.Ok(entity.Entity.Adapt<ManufacturerDto>());
        }

        public async Task<ServiceResult<object>> UpdateAsync(int id, ManufacturerBaseDto dto)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Manufacturer not found");

            dto.Adapt(found);
            await repository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }

        public async Task<ServiceResult<object>> DeleteAsync(int id)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Manufacturer not found");

            repository.Delete(found);
            await repository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }
    }
}
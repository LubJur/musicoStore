using Application.DTOs;
using Application.DTOs.Manufacturer;
using Application.Services.Result;
using ManufacturerDto = Application.DTOs.Manufacturer.ManufacturerDto;

namespace Application.Services.Interfaces
{
    public interface IManufacturerService
    {
        public Task<ServiceResult<ManufacturerDto>> GetByIdAsync(int id);

        public Task<ServiceResult<ArrayResponseDto<ManufacturerDto>>> GetAllAsync();

        public Task<ServiceResult<ManufacturerDto>> CreateAsync(ManufacturerBaseDto dDto);

        public Task<ServiceResult<object>> UpdateAsync(int id, ManufacturerBaseDto dto);

        public Task<ServiceResult<object>> DeleteAsync(int id);
    }
}

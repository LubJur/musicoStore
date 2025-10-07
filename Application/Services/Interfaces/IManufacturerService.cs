using Application.DTOs;

namespace Application.Services.Interfaces
{
    public interface IManufacturerService
    {
        public Task<ManufacturerDto?> GetByIdAsync(int id);

        public Task<List<ManufacturerDto>> GetAllAsync();

        public Task<ManufacturerDto?> CreateAsync(ManufacturerDto dDto);

        public Task<bool> UpdateAsync(int id, ManufacturerDto dto);

        public Task<bool> DeleteAsync(int id);
    }
}

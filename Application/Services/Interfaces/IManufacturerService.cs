using Application.DTOs.Manufacturer;

namespace Application.Services.Interfaces
{
    public interface IManufacturerService
    {
        public Task<ManufacturerDto?> GetByIdAsync(int id);

        public Task<List<ManufacturerDto>> GetAllAsync();

        public Task<ManufacturerDto?> CreateAsync(ManufacturerBaseDto dDto);

        public Task<bool> UpdateAsync(int id, ManufacturerBaseDto dto);

        public Task<bool> DeleteAsync(int id);
    }
}

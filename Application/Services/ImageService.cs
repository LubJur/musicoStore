using Application.Abstractions;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Application.Services;

public class ImageService(
    IRepository<Product> productRepository,
    IConfiguration configuration) : IImageService
{
    private readonly string _baseDirectoryPath = configuration["ProductImagePath"] ?? "../DataAccessLayer/ImageStorage";
    private readonly HashSet<string> _allowedTypes = ["jpg", "jpeg", "png", "webp"];

    public async Task<ServiceResult<byte[]>> GetByPathAsync(string path)
    {
        var imagePath = Path.Combine(_baseDirectoryPath, path);

        if (!imagePath.StartsWith(_baseDirectoryPath))
            return ServiceResult<byte[]>.Fail(ServiceErrorType.BadRequest, "Path outside of allowed directory");

        byte[] image;
        try
        {
            image = await File.ReadAllBytesAsync(imagePath);
        }
        catch (Exception)
        {
            return ServiceResult<byte[]>.Fail(ServiceErrorType.BadRequest, "Image not found");
        }

        return image.Length == 0
            ? ServiceResult<byte[]>.Fail(ServiceErrorType.InternalError, "Image file empty")
            : ServiceResult<byte[]>.Ok(image);
    }

    public async Task<ServiceResult<string>> SaveImageAsync(int productId, IFormFile file)
    {
        var product = await productRepository.GetById(productId);
        if (product == null)
            return ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "Product not found");

        if (file.Length == 0)
            return ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "Empty file");

        string? type = ExtractImageFiletype(file);
        if (type == null || !_allowedTypes.Contains(type))
            return ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "File type not allowed");

        var fileName = Guid.NewGuid() + "." + type;
        var imagePath = Path.Combine(_baseDirectoryPath, fileName);
        
        try
        {
            await using var stream = File.Create(imagePath);
            await file.CopyToAsync(stream);
        }
        catch (Exception)
        {
            return ServiceResult<string>.Fail(ServiceErrorType.InternalError, "Image with that name exists");
        }

        product.ImagePath = fileName;
        await productRepository.SaveAsync();

        return ServiceResult<string>.Ok(fileName);
    }

    private string? ExtractImageFiletype(IFormFile file)
    {
        var contentType = file.ContentType;
        if (contentType == null)
            return null;
        var typeSplit = contentType.Split('/');
        if (typeSplit.Length != 2 || typeSplit[0] != "image")
            return null;
        return typeSplit[1];
    }
}
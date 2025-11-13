using Application.Abstractions;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Application.Services;

public class ImageService(IRepository<Product> productRepository, string baseDirectoryPath = "../DataAccessLayer/ImageStorage") : IImageService
{
    private readonly HashSet<string> _allowedTypes = ["jpg", "jpeg", "png", "webp"];
    
    public async Task<ServiceResult<byte[]>> GetByPathAsync(string path)
    {
        var imagePath = Path.Combine(baseDirectoryPath, path);
        
        if (!imagePath.StartsWith(baseDirectoryPath))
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
        
        return image.Length == 0 ? 
            ServiceResult<byte[]>.Fail(ServiceErrorType.InternalError, "Image file empty") : 
            ServiceResult<byte[]>.Ok(image);
    }

    public async Task<ServiceResult<string>> SaveImageAsync(int productId, IFormFile file)
    {
        var product = await productRepository.GetById(productId);
        if (product == null)
            return ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "Product not found");
        
        if (file.Length == 0)
            return ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "Empty file");

        if (!IsAllowedType(file))
            return  ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "File type not allowed");
        
        var fileName = Path.GetRandomFileName();
        var imagePath = Path.Combine(baseDirectoryPath, fileName);
        //TODO: negenerovat radsej ako guid? toto je take divne, tiez by sa mali detekovat aku ma priponu a podla toho vybrat koniec
        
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

        return  ServiceResult<string>.Ok(fileName);
    }

    private bool IsAllowedType(IFormFile file)
    {
        var contentType = file.ContentType;
        if (contentType == null)
            return false;
        var typeSplitted = contentType.Split('/');
        return typeSplitted.Length == 2
               && typeSplitted.First() == "image"
               && _allowedTypes.Contains(typeSplitted[1]);
    }
}
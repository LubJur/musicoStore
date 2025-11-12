using Application.Services.Interfaces;
using Application.Services.Result;
using Microsoft.AspNetCore.Http;

namespace Application.Services;

public class ImageService(string baseDirectoryPath = "../DataAccessLayer/ImageStorage") : IImageService
{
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
        if (file.Length == 0)
            return ServiceResult<string>.Fail(ServiceErrorType.BadRequest, "Empty file");
        //TODO: ulozit ten string do productu s tou id
        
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

        return  ServiceResult<string>.Ok(fileName);
    } 
}
using Application.Services.Interfaces;
using Application.Services.Result;

namespace Application.Services;

public class ImageService : IImageService
{
    public async Task<ServiceResult<byte[]>> GetByPathAsync(string path)
    {
        var baseDirectory = "../DataAccessLayer/ImageStorage";
        var imagePath = Path.Combine(baseDirectory, path);
        
        if (!imagePath.StartsWith(baseDirectory))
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
        
        if (image.Length == 0)
            return ServiceResult<byte[]>.Fail(ServiceErrorType.InternalError, "Image file empty");
        
        return ServiceResult<byte[]>.Ok(image);
    }
}
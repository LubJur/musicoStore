using System.Net.Mime;
using Application.Services.Result;

namespace Application.Services.Interfaces;

public interface IImageService
{
    public Task<ServiceResult<byte[]>> GetByPathAsync(string path);
}
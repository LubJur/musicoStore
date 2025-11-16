using System.Net.Mime;
using Application.Services.Result;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Interfaces;

public interface IImageService
{
    public Task<ServiceResult<byte[]>> GetByPathAsync(string path);
    public Task<ServiceResult<string>> SaveImageAsync(int productId, IFormFile file);
}
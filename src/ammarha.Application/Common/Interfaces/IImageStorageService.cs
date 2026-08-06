namespace ammarha.Application.Common.Interfaces
{
    public interface IImageStorageService
    {
        Task<string> UploadImageAsync(
            byte[] content, 
            string fileName, 
            string contentType, 
            string folderName, 
            CancellationToken cancellationToken = default);
    }
}

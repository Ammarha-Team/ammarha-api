using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Entities;
using MediatR;

namespace ammarha.Application.Features.Technicians.Commands.AddPortfolioImage
{
    public class AddPortfolioImageHandler : IRequestHandler<AddPortfolioImageCommand, Result<AddPortfolioImageResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageStorageService _imageStorageService;
        private readonly ICurrentUserService _currentUserService;
        public AddPortfolioImageHandler(IUnitOfWork unitOfWork, IImageStorageService imageStorageService, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _imageStorageService = imageStorageService;
            _currentUserService = currentUserService;
        }
        public async Task<Result<AddPortfolioImageResponse>> Handle(AddPortfolioImageCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
                return Result<AddPortfolioImageResponse>.Failure(new List<Error> { new Error("Unauthenticated", "User is not authenticated", ErrorType.Unauthorized) });

            var technician = await _unitOfWork.TechnicianRepository.GetByUserIdAsync(userId);
            if(technician is null)
                return Result<AddPortfolioImageResponse>.Failure(new List<Error> { new Error("Not.Found", "Technician not authenticated", ErrorType.NotFound) });

            var extension = Path.GetExtension(request.Image.FileName);

            var fileName = $"{Guid.NewGuid()}{extension}";

            var imageUrl = await _imageStorageService.UploadImageAsync(request.Image.Content, fileName, request.Image.ContentType, $"technicians/{technician.Id}/portfolio");

            var portfolio = new TechnicianPortfolio
            {
                TechnicianId = technician.Id,
                ImageUrl = imageUrl,
                Title = request.Image.Title,
                Description = request.Image.Description,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.TechnicianPortfolioRepository.AddAsync(portfolio);
            await _unitOfWork.SaveAsync();

            var response = new AddPortfolioImageResponse(
                portfolio.Id,
                portfolio.ImageUrl,
                portfolio.Title,
                portfolio.Description);

            return Result<AddPortfolioImageResponse>.Success(response);
        }
    }
}

using LibraryService.DTOs; 

namespace LibraryService.Services
{
    public interface IUserServiceClient
    {
        Task<string> GetUserRoleAsync(Guid userId);
    }
}
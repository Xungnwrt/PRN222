using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.BusinessLogic.Interfaces;

public interface IAccountService
{
    Task<(bool Success, string? RoleName, SystemAccount? Account, string? Error)> AuthenticateAsync(string email, string password);
    Task<List<SystemAccount>> SearchAsync(string? keyword);
    Task<SystemAccount?> GetByIdAsync(short id);
    Task<(bool Success, string? Error)> CreateAsync(SystemAccount account);
    Task<(bool Success, string? Error)> UpdateAsync(SystemAccount account);
    Task<(bool Success, string? Error)> DeleteAsync(short id);
    Task<(bool Success, string? Error)> UpdateProfileAsync(short id, string name, string? newPassword);
}

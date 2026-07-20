using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.DataAccess.Repositories;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Models.Options;
using Microsoft.Extensions.Options;

namespace FUNewsManagement.BusinessLogic.Services;

public class AccountService : IAccountService
{
    private readonly ISystemAccountRepository _accountRepository;
    private readonly AdminAccountOptions _admin;

    public AccountService(
        ISystemAccountRepository accountRepository,
        IOptions<AdminAccountOptions> adminOptions)
    {
        _accountRepository = accountRepository;
        _admin = adminOptions.Value;
    }

    public async Task<(bool Success, string? RoleName, SystemAccount? Account, string? Error)> AuthenticateAsync(
        string email,
        string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (false, null, null, "Email và mật khẩu không được để trống.");
        }

        email = email.Trim();

        // Admin lấy từ appsettings (không lưu DB) — theo Assignment 01/02
        if (string.Equals(email, _admin.Email, StringComparison.OrdinalIgnoreCase)
            && password == _admin.Password)
        {
            return (true, AppRoles.Admin, null, null);
        }

        var account = await _accountRepository.GetByEmailAsync(email);
        if (account is null || account.AccountPassword != password)
        {
            return (false, null, null, "Email hoặc mật khẩu không đúng.");
        }

        if (!account.IsActive)
        {
            return (false, null, null, "Tài khoản đã bị vô hiệu hóa.");
        }

        var role = AppRoles.FromAccountRole(account.AccountRole);
        return (true, role, account, null);
    }

    public Task<List<SystemAccount>> SearchAsync(string? keyword)
        => _accountRepository.GetAllAsync(keyword);

    public Task<SystemAccount?> GetByIdAsync(short id)
        => _accountRepository.GetByIdAsync(id);

    public async Task<(bool Success, string? Error)> CreateAsync(SystemAccount account)
    {
        if (string.IsNullOrWhiteSpace(account.AccountName)
            || string.IsNullOrWhiteSpace(account.AccountEmail)
            || string.IsNullOrWhiteSpace(account.AccountPassword))
        {
            return (false, "Vui lòng nhập đầy đủ Name, Email, Password.");
        }

        if (account.AccountRole is not (1 or 2 or 3))
        {
            return (false, "Role không hợp lệ (1=Staff, 2=Lecturer, 3=Editor).");
        }

        if (string.Equals(account.AccountEmail, _admin.Email, StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Email trùng với tài khoản Admin hệ thống.");
        }

        if (await _accountRepository.EmailExistsAsync(account.AccountEmail))
        {
            return (false, "Email đã tồn tại.");
        }

        account.AccountEmail = account.AccountEmail.Trim();
        account.AccountName = account.AccountName.Trim();
        account.CreatedDate = DateTime.UtcNow;
        account.IsActive = true;

        await _accountRepository.AddAsync(account);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(SystemAccount account)
    {
        var existing = await _accountRepository.GetByIdAsync(account.AccountID);
        if (existing is null)
        {
            return (false, "Không tìm thấy tài khoản.");
        }

        if (string.IsNullOrWhiteSpace(account.AccountName)
            || string.IsNullOrWhiteSpace(account.AccountEmail))
        {
            return (false, "Name và Email không được để trống.");
        }

        if (account.AccountRole is not (1 or 2 or 3))
        {
            return (false, "Role không hợp lệ.");
        }

        if (string.Equals(account.AccountEmail, _admin.Email, StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Email trùng với tài khoản Admin hệ thống.");
        }

        if (await _accountRepository.EmailExistsAsync(account.AccountEmail, account.AccountID))
        {
            return (false, "Email đã được dùng bởi tài khoản khác.");
        }

        existing.AccountName = account.AccountName.Trim();
        existing.AccountEmail = account.AccountEmail.Trim();
        existing.AccountRole = account.AccountRole;
        existing.IsActive = account.IsActive;

        if (!string.IsNullOrWhiteSpace(account.AccountPassword))
        {
            existing.AccountPassword = account.AccountPassword;
        }

        await _accountRepository.UpdateAsync(existing);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(short id)
    {
        var existing = await _accountRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return (false, "Không tìm thấy tài khoản.");
        }

        if (await _accountRepository.HasCreatedArticlesAsync(id))
        {
            return (false, "Không thể xóa: tài khoản đã tạo bài viết. Hãy vô hiệu hóa thay vì xóa.");
        }

        await _accountRepository.DeleteAsync(existing);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateProfileAsync(short id, string name, string? newPassword)
    {
        var existing = await _accountRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return (false, "Không tìm thấy tài khoản.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return (false, "Tên không được để trống.");
        }

        existing.AccountName = name.Trim();
        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            existing.AccountPassword = newPassword;
        }

        await _accountRepository.UpdateAsync(existing);
        return (true, null);
    }
}

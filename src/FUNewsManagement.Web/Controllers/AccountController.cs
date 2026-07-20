using System.Security.Claims;
using FUNewsManagement.BusinessLogic.Interfaces;
using FUNewsManagement.Models.Constants;
using FUNewsManagement.Models.Entities;
using FUNewsManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagement.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, roleName, account, error) = await _accountService.AuthenticateAsync(model.Email, model.Password);
        if (!success || roleName is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Đăng nhập thất bại.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, model.Email.Trim()),
            new(ClaimTypes.Role, roleName),
            new(ClaimTypes.Name, account?.AccountName ?? "Administrator"),
            new("AccountId", account?.AccountID.ToString() ?? "0")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [Authorize(Roles = $"{AppRoles.Staff},{AppRoles.Editor},{AppRoles.Lecturer}")]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var accountId = GetCurrentAccountId();
        if (accountId <= 0)
        {
            return RedirectToAction(nameof(Login));
        }

        var account = await _accountService.GetByIdAsync(accountId);
        if (account is null)
        {
            return NotFound();
        }

        return View(new ProfileViewModel
        {
            AccountID = account.AccountID,
            AccountName = account.AccountName,
            AccountEmail = account.AccountEmail,
            RoleName = AppRoles.FromAccountRole(account.AccountRole)
        });
    }

    [Authorize(Roles = $"{AppRoles.Staff},{AppRoles.Editor},{AppRoles.Lecturer}")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        var accountId = GetCurrentAccountId();
        if (accountId <= 0 || accountId != model.AccountID)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error) = await _accountService.UpdateProfileAsync(model.AccountID, model.AccountName, model.NewPassword);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Cập nhật thất bại.");
            return View(model);
        }

        TempData["Success"] = "Cập nhật hồ sơ thành công.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var accounts = await _accountService.SearchAsync(search);
        ViewBag.Search = search;
        return View(accounts);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new AccountFormViewModel { IsEdit = false, AccountRole = 1, IsActive = true });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AccountFormViewModel model)
    {
        model.IsEdit = false;
        if (string.IsNullOrWhiteSpace(model.AccountPassword))
        {
            ModelState.AddModelError(nameof(model.AccountPassword), "Mật khẩu bắt buộc khi tạo mới.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var entity = new SystemAccount
        {
            AccountName = model.AccountName,
            AccountEmail = model.AccountEmail,
            AccountRole = model.AccountRole,
            AccountPassword = model.AccountPassword!,
            IsActive = model.IsActive
        };

        var (success, error) = await _accountService.CreateAsync(entity);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Tạo thất bại.");
            return View("Form", model);
        }

        TempData["Success"] = "Tạo tài khoản thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public async Task<IActionResult> Edit(short id)
    {
        var account = await _accountService.GetByIdAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        return View("Form", new AccountFormViewModel
        {
            AccountID = account.AccountID,
            AccountName = account.AccountName,
            AccountEmail = account.AccountEmail,
            AccountRole = account.AccountRole,
            IsActive = account.IsActive,
            IsEdit = true
        });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AccountFormViewModel model)
    {
        model.IsEdit = true;
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var entity = new SystemAccount
        {
            AccountID = model.AccountID,
            AccountName = model.AccountName,
            AccountEmail = model.AccountEmail,
            AccountRole = model.AccountRole,
            AccountPassword = model.AccountPassword ?? string.Empty,
            IsActive = model.IsActive
        };

        var (success, error) = await _accountService.UpdateAsync(entity);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Cập nhật thất bại.");
            return View("Form", model);
        }

        TempData["Success"] = "Cập nhật tài khoản thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short id)
    {
        var (success, error) = await _accountService.DeleteAsync(id);
        TempData[success ? "Success" : "Error"] = success ? "Đã xóa tài khoản." : error;
        return RedirectToAction(nameof(Index));
    }

    private short GetCurrentAccountId()
    {
        var value = User.FindFirstValue("AccountId");
        return short.TryParse(value, out var id) ? id : (short)0;
    }
}

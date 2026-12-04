// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Data;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Authentication;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

public class SelectAppModel(SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<PlatformSystem> Systems { get; private set; } = Array.Empty<PlatformSystem>();
    public string ReturnUrl { get; private set; } = "/";

    public IActionResult OnGet(string? returnUrl = null)
    {
        PrepareChoices(returnUrl);
        return Page();
    }

    public async Task<IActionResult> OnPostChooseAsync(string? app, string? returnUrl = null)
    {
        var accountDestination = PrepareChoices(returnUrl);
        var selected = Systems.FirstOrDefault(system => string.Equals(system.AppDb, app, StringComparison.OrdinalIgnoreCase));
        if (selected == null)
        {
            ModelState.AddModelError(string.Empty, "Select an available application.");
            return Page();
        }

        var sql = new SqlConnectionStringBuilder
        {
            DataSource = ConfigHelper.GetConfig("ServerIP"),
            InitialCatalog = selected.AppDb,
            UserID = ConfigHelper.GetConfig("DbUserName"),
            Password = ConfigHelper.GetConfig("DbPassword"),
            Encrypt = false
        };
        var entityConnection = new EntityConnectionStringBuilder
        {
            Provider = "System.Data.SqlClient",
            ProviderConnectionString = new SqlConnectionStringBuilder(sql.ConnectionString)
            {
                MultipleActiveResultSets = true
            }.ConnectionString,
            Metadata = "res://*/BuilderModel.csdl|res://*/BuilderModel.ssdl|res://*/BuilderModel.msl"
        };

        await signInManager.SignOutAsync();
        HttpContext.Session.Clear();
        HttpContext.Session.SetString("System", selected.AppDb);
        HttpContext.Session.SetString("WorkspaceDisplayName", selected.AppName);
        HttpContext.Session.SetString("ConnectionString", entityConnection.ConnectionString);
        HttpContext.Session.SetString(WorkspaceSqlConnection.SessionKey, WorkspaceSqlConnection.Format(sql));
        if (accountDestination) return LocalRedirect(ReturnUrl);
        return RedirectToPage("./Login", new { returnUrl = ReturnUrl });
    }

    private bool PrepareChoices(string? returnUrl)
    {
        var destination = returnUrl ?? HttpContext.Session.GetString("ReturnUrl");
        var accountDestination = AccountWorkspace.IsAccountContinuation(Url, destination);
        ReturnUrl = accountDestination ? destination! : EntityProfileSession.NormalizeReturnUrl(Url, destination);
        var application = accountDestination ? AccountWorkspace.ApplicationIn(ReturnUrl) : null;
        var systems = Helper.GetPlatformSystem();
        Systems = string.IsNullOrWhiteSpace(application) ? systems :
            systems.Where(system => string.Equals(system.AppDb, application, StringComparison.OrdinalIgnoreCase)).ToList();
        return accountDestination;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        if (!EntityProfileSession.HasWorkspace(HttpContext.Session))
            return RedirectToPage("./SelectApp", new { returnUrl = ReturnUrl });

        if (ModelState.IsValid)
        {
            if (User.Identity?.IsAuthenticated == true)
                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            EntityProfileSession.ClearIdentity(HttpContext.Session);
            var result = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
                return RedirectToAction("ContinueSignIn", "Account", new { area = "", returnUrl = ReturnUrl });
            if (result.RequiresTwoFactor)
                return RedirectToPage("./LoginWith2fa", new { returnUrl = ReturnUrl, rememberMe = Input.RememberMe });
            if (result.IsLockedOut)
                return RedirectToPage("./Lockout");
        }

        TempData["ErrorMessage"] = "Invalid login attempt.";
        return RedirectToPage("./Login", new { returnUrl = ReturnUrl });
    }

    public class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}

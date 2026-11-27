// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using BSAB_RegulatGen;
using ThePlatformCore.ViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThePlatformCore.Data;
using Microsoft.EntityFrameworkCore;
using NPOI.HSSF.Record;
using System.Data;
using Microsoft.AspNetCore.Http;

namespace ThePlatformCore.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        public BSABEntities _db;
        public LoginModel(SignInManager<IdentityUser> signInManager, ILogger<LoginModel> logger, ApplicationDbContext _context)
        {
            
            _signInManager = signInManager;
            this._context = _context;
            
            _logger = logger;
            //_db = new BSABEntities("name=BSABEntities");
           
            

        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string ErrorMessage { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }

            public List<SelectListItem> Options { get; set; }

            public void OnGet()
            {
                List<BSAB_RegulatGen.PlatformSystem> sys = BSAB_RegulatGen.Helper.GetPlatformSystem();
                Options = new List<SelectListItem>();
                foreach (var s in sys)
                {
                    SelectListItem i = new SelectListItem(s.AppDb, s.AppName);
                    Options.Add(i);
                }

                
                
            }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;

             
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (HttpContext.Session != null)
            {
                if (HttpContext.Session.GetString("ConnectionStringIdentity") != null)
                {
                    _context.Database.SetConnectionString(HttpContext.Session.GetString("ConnectionStringIdentity"));

                }
                if (HttpContext.Session.GetString("ConnectionString") != null)
                {
                    _db = new BSABEntities(HttpContext.Session.GetString("ConnectionString"));

                }
            }
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    
                    var u = _db.users.Single(f => f.username == Input.Email);

                    _logger.LogInformation("User logged in.");
                    HttpContext.Session.SetInt32("CURRENT_USER_ID", Convert.ToInt32(u.id) );
                    if (u.is_admin ==  true)
                    {
                        HttpContext.Session.SetString("USER_IS_ADMIN", "1");
                    }
                    else
                    {
                        HttpContext.Session.SetString("USER_IS_ADMIN", "0");
                    }

                    HttpContext.Session.SetString("CURRENT_USERNAME", Input.Email);
                    if (u.roles != null)
                    {
						HttpContext.Session.SetString("CURRENT_USER_ROLES", u.roles);
                    }
                    else
                    {
						HttpContext.Session.SetString("CURRENT_USER_ROLES", "");
					}

                    var settings = BSAB_RegulatGen.DatabaseHelp.GetQueryDatatable("SELECT TOP 1 * FROM system_setting", HttpContext.Session.GetString("ConnectionStringIdentity")).Rows;
                    var users = BSAB_RegulatGen.DatabaseHelp.GetQueryDatatable("SELECT TOP 1 * FROM users WHERE id = '"+u.id.ToString() +"'", HttpContext.Session.GetString("ConnectionStringIdentity")).Rows;

                    var setting = settings[0];
                    if (setting != null)
                    {
                        foreach (DataColumn c in setting.Table.Columns)
                        {
                            HttpContext.Session.SetString("SYSTEM_SETTING_"+c.ColumnName.ToUpper(), setting[c.ColumnName].ToString());
                        }
                    }
                    var user = users[0];
                    if (user != null)
                    {
                        foreach (DataColumn c in user.Table.Columns)
                        {
                            HttpContext.Session.SetString("USER_" + c.ColumnName.ToUpper(), user[c.ColumnName].ToString());
                        }
                    }

                    var uprofile = _db.user_profiles.Where(f => f.user == u.id).ToList();
                    if (uprofile != null)
                    {
                        if (uprofile.Count == 0)
                        {
                            return LocalRedirect(returnUrl);

                        }
                        else
                        {
                            if (uprofile.Count == 1)
                            {


                                HttpContext.Session.SetString("CURRENT_USER_PROFILE_ID", uprofile[0].id.ToString());
                                HttpContext.Session.SetString("CURRENT_USER_ENTITY_ID", uprofile[0].entity.ToString());
                                var entityID = uprofile[0].entity;
                                var entity = _db.entities.Single(f => f.id == entityID);
                                HttpContext.Session.SetString("CURRENT_USER_ENTITY_PROFILE_TYPE", entity.profile_type);

                                if (uprofile[0].profile_completed == true)
                                {
                                    return LocalRedirect(returnUrl);
                                }
                                else
                                {
                                    return LocalRedirect("~/identity/Account/CompleteSetup");
                                }
                               
                            }
                            else
                            {

                                HttpContext.Session.SetString("ReturnUrl", returnUrl);
                                return LocalRedirect("~/Account/SelectProfile");
                            }
                        }
                    }
                    else
                    {
                        return LocalRedirect(returnUrl);
                    }
                    
                    
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using ThePlatformCore.Data;
using Microsoft.EntityFrameworkCore;

namespace ThePlatformCore.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        public BSABEntities _db;
        public ApplicationDbContext _context;
        public RegisterModel(
            UserManager<IdentityUser> userManager,
            IUserStore<IdentityUser> userStore,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender, ApplicationDbContext _context)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            this._context = _context;
           // _db = new BSABEntities();   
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
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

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
            [Display(Name = "Email")]
            public string Email { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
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
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = CreateUser();

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");
                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var newUser = new BSAB_RegulatGen.user();
                    newUser.username = Input.Email;
                    newUser.email_address = Input.Email;
                    newUser.status = "Not Confirmed";
                    newUser.last_login = DateTime.Now;
                    newUser.login_attempts = 0;
                    newUser.is_admin = false;
                    newUser.is_sync = false;
                    newUser.is_deleted = false;
                    newUser.date_created = DateTime.Now;
                    newUser.token = code;

                    _db.users.Add(newUser);
                    _db.SaveChanges();

                    //Dictionary<string, string> data = new Dictionary<string, string>();
                    //data.Add("user", newUser.id.ToString());
                    //data.Add("account_description", "User Account for " + newUser.email_address);
                    //data.Add("balance", "0.0");
                    //data.Add("commission", "0.0");
                    //data.Add("activation_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    //data.Add("points", "0");
                    //data.Add("account_status", "Active");
                    //data.Add("account_type", "Basic Account");

                    //var mp = _db.modules.Single(f => f.slug == "accounts").module_pages.SingleOrDefault(f => f.page_type_id == 1);
                    //Helper.CreateModulePageDataAPI(mp, "", "", data, null, null);
                    var lastAccount = "1";


                    //var account = (Convert.ToInt64(lastAccount) + 1).ToString();
                    //var query = "INSERT INTO accounts ([account_number],[user],[account_description],[balance],[commission],[activation_date],[points],[account_status],[account_type]) VALUES(CONVERT(int,(SELECT TOP 1 account_number FROM accounts ORDER BY id DESC)) + 1,"+newUser.id.ToString()+",'User Account for " + Input.Email + "',0,0,GETDATE(),0,'Active','Basic Account')";
                    //Helper.ExecuteInsertQuery(query);

                   
                    var entity =  Helper.ExecuteInsertQuery("INSERT INTO entities ([profile_type],[entity_name],[email_address],[entity_group],[balance],[commission],[activation_date],[points],[account_status],[account_type]) VALUES('Individual','" + Input.Email+ "','"+ Input.Email + "',1,0.0,0.0,GETDATE(),0,'Active','Basic User Account')", sessions);
                    var userProfile = Helper.ExecuteInsertQuery("INSERT INTO user_profiles ([user],[entity],[profile_completed]) VALUES(" + newUser.id.ToString() +",(SELECT id FROM entities WHERE profile_type = 'Individual' AND entity_name = '" + Input.Email + "'),0)",sessions);


                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");






                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<IdentityUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'. " +
                    $"Ensure that '{nameof(IdentityUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<IdentityUser>)_userStore;
        }
    }
}

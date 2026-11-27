// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using ThePlatformCore.Data;
using Microsoft.EntityFrameworkCore;
using BSAB_RegulatGen;
using System.Data;

namespace ThePlatformCore.Areas.Identity.Pages.Account
{
    public class CompleteSetupModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;
        public BSABEntities _db;

        public DataRow profile { get; set; }
        public module entityModule { get; set; }
        public module_pages completeEntityPage { get; set; }

        public string entityForm { get; set; }  
        public CompleteSetupModel(UserManager<IdentityUser> userManager, ApplicationDbContext _context)
        {
            _userManager = userManager;
            this._context = _context;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string StatusMessage { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {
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
            if (HttpContext.Session.GetString("CURRENT_USERNAME") == null)
            {
                HttpContext.Session.SetString("ReturnUrl", "/Account/CompleteSetup");
                return LocalRedirect("~/Account/Login");
            }

            //var user = await _userManager.FindByIdAsync(HttpContext.Session.GetString("CURRENT_USERNAME"));
            //if (user == null)
            //{
            //    return NotFound($"Unable to load user with ID '{HttpContext.Session.GetString("CURRENT_USERNAME")}'.");
            //}

            entityModule = _db.modules.SingleOrDefault(f => f.slug == "entities");
            entityModule.data_source = Helper.GetDataSessionConnectionString(sessions);
            completeEntityPage = entityModule.module_pages.Single(f => f.name == "Complete Setup for Individual");
           

            profile = DatabaseHelp.GetQueryDataRow("SELECT * FROM entities WHERE email_address = '" + HttpContext.Session.GetString("CURRENT_USERNAME") + "'", Helper.GetDataSessionConnectionString(sessions), sessions);


            entityForm = BuilderHelper.Form2html(completeEntityPage, "Entity_"+ profile["id"].ToString(), "/Home", null, sessions, profile, null, null, false, null, null, false, false, "/PostAjax/","", true, false, false, false);

            return Page();
        }
    }
}

using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ThePlatformCore.ViewModel
{
    public class OnboardingViewModel
    {
        public long ProfileId { get; set; }

        [Required]
        [Display(Name = "Profile type")]
        public string ProfileType { get; set; } = "Individual";

        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public bool HasExtendedProfile { get; set; }
        public string ReturnUrl { get; set; } = "/Home";
        public string? Email { get; set; }

        [Display(Name = "First name")]
        public string? FirstName { get; set; }

        public string? Title { get; set; }

        [Display(Name = "Last name")]
        public string? LastName { get; set; }

        [Display(Name = "Mobile number")]
        public string? MobileNumber { get; set; }

        [Display(Name = "Identification number")]
        public string? IdNumber { get; set; }

        [Display(Name = "Passport number")]
        public string? PassportNumber { get; set; }

        [Display(Name = "Entity name")]
        public string? EntityName { get; set; }

        [Display(Name = "Registered name")]
        public string? RegisteredName { get; set; }

        [Display(Name = "Company registration number")]
        public string? CompanyRegistrationNumber { get; set; }

        [Display(Name = "VAT registration number")]
        public string? VatRegistrationNumber { get; set; }

        [Display(Name = "Company type")]
        public string? CompanyType { get; set; }

        public string? Position { get; set; }
        public string? Telephone { get; set; }
        public string? Website { get; set; }

        [Display(Name = "Postal address")]
        public string? PostalAddress { get; set; }

        [Display(Name = "Physical address")]
        public string? PhysicalAddress { get; set; }

        public long? Country { get; set; }

        public long? Region { get; set; }

        public long? Constituency { get; set; }

        [Display(Name = "City / town")]
        public long? CityTown { get; set; }

        public string? Geolocation { get; set; }
        public List<string> IndividualTypes { get; set; } = new();
        public List<string> ProfileTags { get; set; } = new();
        public List<string> InterestTags { get; set; } = new();
        public string PreferredLanguage { get; set; } = "English";
        public string PreferredContactMethod { get; set; } = "Email";
        public string NotificationDigest { get; set; } = "Immediate";
        public string PreferredPortalLanding { get; set; } = "Home";
        public bool NotificationEmail { get; set; } = true;
        public bool NotificationSms { get; set; }
        public bool NotificationPush { get; set; } = true;
        public bool NotificationMarketing { get; set; }
        public string PrivacyProfileVisibility { get; set; } = "Private";
        public bool PrivacyDiscoverable { get; set; } = true;
        public bool PrivacyShowContactDetails { get; set; }
        public bool PrivacyAllowMessages { get; set; } = true;
        public bool PrivacyPersonalizedServices { get; set; } = true;

        public List<SelectListItem> Countries { get; set; } = new();
        public List<SelectListItem> Regions { get; set; } = new();
        public List<EntityLookupOption> Constituencies { get; set; } = new();
        public List<EntityLookupOption> CityTowns { get; set; } = new();
    }

    public sealed class EntityLookupOption
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public long? ParentId { get; set; }
    }
}

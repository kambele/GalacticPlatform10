using BSAB_Regulat;
using System.Data;

namespace ThePlatformCore.ViewModel
{
    public class ModuleViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string ReturnUrl { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }  
        public system_menus Menu { get; set; }
        public module Module { get; set; }
        public module_pages Page { get; set; }
        public DataTable DataTable { get; set; }
        public Dictionary<string,object> Session { get; set; }
        public Dictionary<string,string> Form { get; set; }
        public BSABEntities Db { get; set; }
        public BSAB_Regulat.user AppUser { get; set; }
        public BSAB_Regulat.entity Entity { get; set; }
        public BSAB_Regulat.user_profiles User_Profiles { get; set; }
        public List<Profile> Profiles { get; set; }
        public List<BSAB_Regulat.FormValue> Hiddens { get; set; }
        public system_reports Report { get; set; }
        public List<system_reports> Reports { get; set; }
        public ModuleViewModel() { }
    }

    public class Profile
    {
        public user_profiles UserProfile { get; set;}
        public entity Entity { get; set;}
        public user User { get; set;}

        public Profile() { }
    }

}

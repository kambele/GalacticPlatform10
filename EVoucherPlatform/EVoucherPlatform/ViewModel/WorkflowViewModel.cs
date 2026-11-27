using BSAB_RegulatGen;
using System.Data;

namespace ThePlatformCore.ViewModel
{
    public class WorkflowViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string ReturnUrl { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }  
        public system_menus Menu { get; set; }
        public module Module { get; set; }
        public module WorkflowModule { get; set; }
        public module_pages Page { get; set; }
        public DataTable DataTable { get; set; }
        public DataRow DataRow { get; set; }
        public Dictionary<string,object> Session { get; set; }
        public Dictionary<string,string> Form { get; set; }
        public BSABEntities Db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public BSAB_RegulatGen.entity Entity { get; set; }
        public BSAB_RegulatGen.user_profiles User_Profiles { get; set; }
        public List<Profile> Profiles { get; set; }
        public List<BSAB_RegulatGen.FormValue> Hiddens { get; set; }
        public system_reports Report { get; set; }
        public List<system_reports> Reports { get; set; }
        public List<PlatformSystem> platformSystems { get; set; }

        public DataTable AuditTrails { get; set; }
        public WorkflowViewModel() { }
    }



}

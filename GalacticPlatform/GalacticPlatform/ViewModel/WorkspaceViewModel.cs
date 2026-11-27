using BSAB_RegulatGen;
using Newtonsoft.Json;
using System.Data;

namespace ThePlatformCore.ViewModel
{
    public class WorkspaceViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string ReturnUrl { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public system_menus Menu { get; set; }
        public module Module { get; set; }
        public module InvoiceModule { get; set; }
        public module_pages WorkspaceAddPage { get; set; }
        public module_pages WorkspaceEditPage { get; set; }
        public system_reports Report { get; set; }
        public List<system_reports> Reports { get; set; }
        public DataTable DataTable { get; set; }
        public List<Invoice> Invoices { get; set; }
        public List<Invoice> Outvoices { get; set; }
        public Dictionary<string, object> Session { get; set; }
        public Dictionary<string, string> Form { get; set; }
        public BSABEntities Db { get; set; }
        public BSABEntities SystemDb { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public BSAB_RegulatGen.entity Entity { get; set; }
        public BSAB_RegulatGen.user_profiles User_Profiles { get; set; }
        public List<Profile> Profiles { get; set; }
        public List<BSAB_RegulatGen.FormValue> Hiddens { get; set; }
        public List<Workspace> Workspaces { get; set; }
        public Workspace Workspace { get; set; }
        public WorkspaceViewModel() { }


        
    }
	

	public class FilterModule
    {
        public module Module { get; set; }
		public module_items ModuleItem { get; set; }
		public bool IsMain  { get; set; }
        public module ForeginModule { get; set; }
        public module_items ForeignModuleItem { get; set; }
        public FilterModule() { }
    }


    public class WorkspaceFilter
    {
        public string Name { get; set;}
        public string ItemName { get; set;}
        public string ModuleName { get; set;}

        public bool IsMainModule { get; set; }  

        public Guid ModuleID { get; set; }
         
        public Guid ModuleItemID { get; set; }
        public string ColumnName    { get; set; }
        public string ForeignColumnName    { get; set; }

        public String ForeignItemID { get; set; }

        public string FilterValue { get; set; }

       public WorkspaceFilter()
        {

        }
    }

}

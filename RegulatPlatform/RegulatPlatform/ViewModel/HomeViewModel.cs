using BSAB_RegulatGen;
using System.Data;

namespace ThePlatformCore.ViewModel
{
    public class HomeViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string ReturnUrl { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public system_menus Menu { get; set; }
        public module Module { get; set; }
        public module InvoiceModule { get; set; }
        public module_pages InvoiceModulePage { get; set; }
        public module_pages InvoiceChangePage { get; set; }
        public module_pages InvoiceEnterPaymentPage { get; set; }
        public module_pages InvoicePayEWalletPage { get; set; }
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
        public List<PointOfSale> PointOfSale { get; set; }
        public List<BSAB_RegulatGen.FormValue> Hiddens { get; set; }
        public HomeViewModel() { }
    }
    public class PointOfSale
    {
        public string Name { get; set; }
        public string Description { get; set; } 
        public int Id { get; set; } 

    }

    

    public class Invoice
    {
        public string Id { get; set; }
        public string InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public string Amount { get; set; }
        public string Status { get; set; }
        public string Date { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string PaymentMethod { get; set; }
        public string StatusTheme { get; set; }
        public entity BillFrom { get; set; }
        public entity BillTo { get; set; }
        public DataRow InvoiceRow { get; set; }
        public Guid ParentModuleID { get; set; }
        public module ParentModule { get; set; }
        public module_pages ParentModulePage { get; set; }
        public long ParentDataID { get; set; }
        public DataRow ParentDataRow { get; set; }
        public Invoice() { }

        public void Init()
        {
            if (this.Status == "Unpaid")
            {
                this.StatusTheme = "danger";
            }
            else if(this.Status == "Paid"){
                this.StatusTheme = "success";
            }
            else if (this.Status == "Partial")
            {
                this.StatusTheme = "secondary";
            }
            else if (this.Status == "Cancelled")
            {
                this.StatusTheme = "warning";
            }
            else if (this.Status == "Checking")
            {
                this.StatusTheme = "info";
            }
        }
    }
}

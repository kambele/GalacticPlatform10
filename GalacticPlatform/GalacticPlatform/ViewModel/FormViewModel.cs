using BSAB_RegulatGen;
using System.Data;

namespace ThePlatformCore.ViewModel
{
    public class FormViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string ReturnUrl { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public module Module { get; set; }
        public Dictionary<string, module> FormModules { get; set; }
        public module_pages Page { get; set; }
        public form FormItem { get; set; }
        public entity Entity { get; set; }
        public FormSubmission Submission { get; set; }
        public List<FormSubmission> Submissions { get; set; }
        public List<FormDesignPack> Forms { get; set; }

        public FormDesignPack FormDesignPack { get; set; }
        public DataTable DataTable { get; set; }
        public DataRow FormDataRow { get; set; }
        public Dictionary<string, object> Session { get; set; }
        public Dictionary<string, string> Form { get; set; }
        public BSABEntities Db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public Profile CurrentProfile { get; set; }
        public List<BSAB_RegulatGen.FormValue> Hiddens { get; set; }
        public FormViewModel() {
            Forms = new List<FormDesignPack>();
        }
    }


    public class FormDesignPack
    {
        public form FormSet { get; set; }
        public entity Entity { get; set; }
        public List<FormSetDesignPack> Forms { get; set; }
        public FormDesignPack() { 
            Forms = new List<FormSetDesignPack>();   
        }
    }

    public class FormSetDesignPack
    {
        public form Form { get; set; }
        public List<module_pages> Modules { get; set; }
        public List<return_forms> ReturnForms { get; set; }

        public FormSetDesignPack()
        {
            Modules = new List<module_pages>();
            ReturnForms = new List<return_forms>();
        }
    }



    public class FormSubmission{

        public form_submissions form_Submissions { get; set; }  
        public form_submission_versions form_Submission_Versions { get; set; }
        public form_status form_Status { get; set; }
        public entity Entity { get; set; }
        public form Form { get; set; }
        public user Creator { get; set; }
        public FormSet FormSet { get; set; }    
        public module_pages ApprovalPage { get; set; }    
        public DataRow ApprovalData { get; set; }
        public FormSubmission() { }

        
    }

    public class FormSet
    {

        public string StatusName { get; set; }
        public string StatusTheme { get; set; } 
        public form Form { get; set; }

        public entity Entity { get; set; }

        public List<FormSetItem> FormList { get; set; }

        public FormSubmission FormSubmission { get; set; }  
        public FormSet() { 
            FormList = new List<FormSetItem>();
        }

        public void init()
        {
            var total = 0;
            var valid = 0;
            var draft = 0;
            var noData = 0;
            foreach (var fs in FormList)
            {
                foreach (var fss in fs.FormSections)
                {
                    total++;
                    if (fss.StatusName == "Valid")
                    {
                        valid++;
                    }
                    if (fss.StatusName == "Draft")
                    {
                        draft++;
                    }
                    if (fss.StatusName == "No Data")
                    {
                        noData++;
                    }
                    
                }
            }
            if (FormSubmission.form_Submissions.status != 4 && FormSubmission.form_Submissions.status != 5 && FormSubmission.form_Submissions.status != 6)
            {
                if (total == valid)
                {
                    StatusName = "Valid";
                    StatusTheme = "success";
                    FormSubmission.form_Submissions.status = 3;
                }
                if (valid > 0 && total > valid)
                {
                    StatusName = "In Draft";
                    StatusTheme = "secondary";
                    FormSubmission.form_Submissions.status = 2;
                }
                if (noData == total)
                {
                    StatusName = "No Data";
                    StatusTheme = "warning";
                    FormSubmission.form_Submissions.status = 1;
                }
            }

            
        }
    }

    public class FormSetItem
    {
        public form Form { get; set; }

        public form_status Status { get; set; }
        public entity entity { get; set; }

        public List<FormSection> FormSections { get; set; }

        public FormSetItem()
        {
            FormSections = new List<FormSection>();
        }
    }

    public class FormSection
    {

        public string StatusName { get; set; }
        public string StatusTheme { get; set; }
        public string DateModified { get; set; }

        public form FormSectionForm { get; set; }
        public module_pages FormSectionPage { get; set; }
        public form_submission_data FormSectionData { get; set; }

        public DataRow FormDataRow { get; set; }

        public FormSection() {
            DateModified = string.Empty;
        }

        public void init()
        {
            var total = 0;
            var filled = 0;
            if (FormDataRow != null)
            {
                if (FormDataRow["date_updated"] != null && FormDataRow["date_updated"] !="")
                {
                    try
                    {
                        DateModified = DateTime.Parse(FormDataRow["date_updated"].ToString()).ToString("dd MMM yyyy") + " at " + DateTime.Parse(FormDataRow["date_updated"].ToString()).ToString("HH:mm");
                    }
                    catch(Exception) { }
                   
                }

                foreach (var i in FormSectionPage.module_page_items.Where(f => f.is_show == true))
                {
                    total = total + 1;

                    if (i.is_required )
                    {
                        try
                        {
                            if (FormDataRow[i.module_items.database_column] != null && FormDataRow[i.module_items.database_column].ToString() != "")
                            {
                                filled = filled + 1;
                            }
                        }
                        catch (Exception e)
                        {

                        }
                        
                    }
                    else
                    {
                        filled = filled + 1;
                    }
                }
            }

            if (total == filled)
            {
                StatusName = "Valid";
                StatusTheme = "success";
            }

            if ( filled < total && filled > 0)
            {
                StatusName = "Draft";
                StatusTheme = "secondary";
            }
            if (filled == 0)
            {
                StatusName = "No Data";
                StatusTheme = "warning";
            }
        }
    }

}
